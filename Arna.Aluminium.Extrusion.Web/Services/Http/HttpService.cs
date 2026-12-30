using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Services.AccessControl;
using Microsoft.Extensions.Logging;

namespace Arna.Aluminium.Extrusion.Web.Services.Http;

public sealed class HttpApiException : InvalidOperationException
{
    public string? ErrorCode { get; }
    public HttpStatusCode StatusCode { get; }

    public HttpApiException(string message, string? errorCode, HttpStatusCode statusCode)
        : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
}

public sealed class HttpService
{
    private readonly HttpClient _httpClient;
    private readonly UserSessionStateService _session;
    private readonly ILogger<HttpService> _logger;

    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public HttpService(HttpClient httpClient, UserSessionStateService session, ILogger<HttpService> logger)
    {
        _httpClient = httpClient;
        _session = session;
        _logger = logger;
    }

    // ------------------------------------------------------------------ GET
    public async Task<T?> GetAsync<T>(string url, CancellationToken ct = default)
    {
        try
        {
            using var request = BuildRequest(HttpMethod.Get, url);
            using var response = await _httpClient.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("GET {Url} returned HTTP {StatusCode}", url, (int)response.StatusCode);
                return default;
            }
            return await response.Content.ReadFromJsonAsync<T>(_jsonOptions, ct);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GET {Url} failed", url);
            throw;
        }
    }

    public async Task<HttpResponseMessage> GetRawAsync(string url, CancellationToken ct = default)
    {
        using var request = BuildRequest(HttpMethod.Get, url);
        // Caller owns the response — do NOT wrap in using here
        return await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
    }

    // ------------------------------------------------------------------ POST
    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string url, TRequest body, CancellationToken ct = default)
    {
        using var request = BuildJsonRequest(HttpMethod.Post, url, body);
        using var response = await _httpClient.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            await ThrowErrorAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<TResponse>(_jsonOptions, ct);
    }

    public async Task<HttpResponseMessage> PostAsync<TRequest>(string url, TRequest body, CancellationToken ct = default)
    {
        using var request = BuildJsonRequest(HttpMethod.Post, url, body);
        return await _httpClient.SendAsync(request, ct);
    }

    public async Task<Result> PostResultAsync<TRequest>(string url, TRequest body, CancellationToken ct = default)
    {
        try
        {
            return await PostAsync<TRequest, Result>(url, body, ct) ?? Result.Failure("Request failed.");
        }
        catch (HttpApiException ex)
        {
            return Result.Failure(ex.Message, ex.ErrorCode);
        }
        catch (Exception ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    public async Task<Result<T>> PostResultAsync<TRequest, T>(string url, TRequest body, CancellationToken ct = default)
    {
        try
        {
            return await PostAsync<TRequest, Result<T>>(url, body, ct) ?? Result<T>.Failure("Request failed.");
        }
        catch (HttpApiException ex)
        {
            return Result<T>.Failure(ex.Message, ex.ErrorCode);
        }
        catch (Exception ex)
        {
            return Result<T>.Failure(ex.Message);
        }
    }

    // ------------------------------------------------------------------ PUT
    public async Task<TResponse?> PutAsync<TRequest, TResponse>(string url, TRequest body, CancellationToken ct = default)
    {
        using var request = BuildJsonRequest(HttpMethod.Put, url, body);
        using var response = await _httpClient.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            await ThrowErrorAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<TResponse>(_jsonOptions, ct);
    }

    public async Task<Result<T>> PutResultAsync<TRequest, T>(string url, TRequest body, CancellationToken ct = default)
    {
        try
        {
            using var request = BuildJsonRequest(HttpMethod.Put, url, body);
            using var response = await _httpClient.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
                await ThrowErrorAsync(response, ct);

            var payload = await response.Content.ReadFromJsonAsync<Result<T>>(_jsonOptions, ct);
            return payload ?? Result<T>.Success(default!);
        }
        catch (HttpApiException ex)
        {
            return Result<T>.Failure(ex.Message, ex.ErrorCode);
        }
        catch (Exception ex)
        {
            return Result<T>.Failure(ex.Message);
        }
    }

    // ------------------------------------------------------------------ DELETE
    public async Task<bool> DeleteAsync(string url, CancellationToken ct = default)
    {
        using var request = BuildRequest(HttpMethod.Delete, url);
        using var response = await _httpClient.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
            await ThrowErrorAsync(response, ct);
        return response.IsSuccessStatusCode;
    }

    public async Task<Result<T>> DeleteResultAsync<T>(string url, CancellationToken ct = default)
    {
        try
        {
            using var request = BuildRequest(HttpMethod.Delete, url);
            using var response = await _httpClient.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
                await ThrowErrorAsync(response, ct);

            var payload = await response.Content.ReadFromJsonAsync<Result<T>>(_jsonOptions, ct);
            return payload ?? Result<T>.Success(default!);
        }
        catch (HttpApiException ex)
        {
            return Result<T>.Failure(ex.Message, ex.ErrorCode);
        }
        catch (Exception ex)
        {
            return Result<T>.Failure(ex.Message);
        }
    }

    // ------------------------------------------------------------------ Helpers

    /// <summary>Builds a request with auth headers injected at the message level (thread-safe).</summary>
    private HttpRequestMessage BuildRequest(HttpMethod method, string url)
    {
        var request = new HttpRequestMessage(method, url);
        ApplyAuthHeaders(request.Headers);
        return request;
    }

    /// <summary>Builds a JSON-body request with auth headers injected at the message level.</summary>
    private HttpRequestMessage BuildJsonRequest<T>(HttpMethod method, string url, T body)
    {
        var json = JsonSerializer.Serialize(body, _jsonOptions);
        var request = new HttpRequestMessage(method, url)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        ApplyAuthHeaders(request.Headers);
        return request;
    }

    /// <summary>
    /// Sets auth headers directly on the per-request <see cref="HttpRequestHeaders"/>.
    /// Never touches <see cref="HttpClient.DefaultRequestHeaders"/>, which is shared across
    /// all Blazor circuits and would cause header bleed between concurrent users.
    /// </summary>
    private void ApplyAuthHeaders(HttpRequestHeaders headers)
    {
        if (!_session.IsLoggedIn) return;
        if (!string.IsNullOrEmpty(_session.AccessToken))
            headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.AccessToken);

        headers.TryAddWithoutValidation("X-User-Role-Id", _session.RoleId.ToString());
        headers.TryAddWithoutValidation("X-User-Id", _session.UserId.ToString());
        headers.TryAddWithoutValidation("X-Branch-Id", _session.BranchId.ToString());
        headers.TryAddWithoutValidation("X-Access-Scope", ((int)_session.AccessScope).ToString());
        if (_session.CompanyId.HasValue && _session.CompanyId.Value > 0)
        {
            headers.TryAddWithoutValidation("X-Company-Id", _session.CompanyId.Value.ToString());
        }
        if (_session.AllowedBranchIds != null && _session.AllowedBranchIds.Count > 0)
        {
            headers.TryAddWithoutValidation("X-Allowed-Branch-Ids", string.Join(",", _session.AllowedBranchIds));
        }
        if (_session.PlantId.HasValue)
        {
            headers.TryAddWithoutValidation("X-Plant-Id", _session.PlantId.Value.ToString());
        }
        if (_session.AllowedPlantIds != null && _session.AllowedPlantIds.Count > 0)
        {
            headers.TryAddWithoutValidation("X-Allowed-Plant-Ids", string.Join(",", _session.AllowedPlantIds));
        }
        headers.TryAddWithoutValidation("X-Is-Global", _session.IsGlobal ? "true" : "false");
    }

    private static async Task ThrowErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        string? errorMessage = null;
        string? errorCode = null;
        try
        {
            var content = await response.Content.ReadAsStringAsync(ct);
            if (!string.IsNullOrWhiteSpace(content))
            {
                using var doc = JsonDocument.Parse(content);
                var root = doc.RootElement;
                if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty("errorCode", out var codeProp) && codeProp.ValueKind == JsonValueKind.String)
                        errorCode = codeProp.GetString();

                    if (root.TryGetProperty("errors", out var errProp))
                    {
                        if (errProp.ValueKind == JsonValueKind.Array && errProp.GetArrayLength() > 0)
                        {
                            errorMessage = errProp[0].GetString();
                        }
                        else if (errProp.ValueKind == JsonValueKind.Object)
                        {
                            errorMessage = errProp.EnumerateObject()
                                .Where(p => p.Value.ValueKind == JsonValueKind.Array && p.Value.GetArrayLength() > 0)
                                .Select(p => p.Value[0].GetString())
                                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m));
                        }
                    }

                    if (string.IsNullOrWhiteSpace(errorMessage) &&
                        root.TryGetProperty("message", out var msgProp) &&
                        msgProp.ValueKind == JsonValueKind.String)
                    {
                        errorMessage = msgProp.GetString();
                    }

                    if (string.IsNullOrWhiteSpace(errorMessage) &&
                        root.TryGetProperty("title", out var titleProp) &&
                        titleProp.ValueKind == JsonValueKind.String)
                    {
                        errorMessage = titleProp.GetString();
                    }
                }
            }
        }
        catch { /* best-effort parse — fall through to generic message */ }

        if (string.IsNullOrWhiteSpace(errorMessage))
            errorMessage = $"Request failed with status {(int)response.StatusCode} ({response.ReasonPhrase})";

        throw new HttpApiException(errorMessage, errorCode, response.StatusCode);
    }
}
