using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.Http;
using System.Net.Http.Json;

namespace Arna.Aluminium.Extrusion.Web.Services.AccessControl;

public class UserService : IUserService
{
    private readonly HttpService _http;
    private const string BaseUrl = "api/users";

    public UserService(HttpService http) => _http = http;

    public async Task<List<UserDto>> GetUsersAsync(int branchId = 0)
    {
        var url = branchId > 0 ? $"{BaseUrl}?branchId={branchId}" : BaseUrl;
        return await _http.GetAsync<List<UserDto>>(url) ?? new List<UserDto>();
    }

    public async Task<UserDto?> GetUserByIdAsync(int id) =>
        await _http.GetAsync<UserDto>($"{BaseUrl}/{id}");

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
    {
        var response = await _http.PostAsync($"{BaseUrl}/login", dto);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<LoginResponseDto>();
    }

    public async Task<bool> ChangePasswordAsync(ChangePasswordDto dto)
    {
        var res = await _http.PostAsync<ChangePasswordDto, Result>($"{BaseUrl}/change-password", dto);
        return res?.IsSuccess ?? false;
    }

    public async Task<int> CreateAsync(CreateUserDto model)
    {
        var res = await _http.PostAsync<CreateUserDto, Result<int>>($"{BaseUrl}/create", model);
        return res?.Data ?? 0;
    }

    public async Task<bool> UpdateAsync(UpdateUserDto model)
    {
        var res = await _http.PostAsync<UpdateUserDto, Result>($"{BaseUrl}/update", model);
        return res?.IsSuccess ?? false;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var res = await _http.PostAsync<object, Result>($"{BaseUrl}/delete/{id}", new { });
        return res?.IsSuccess ?? false;
    }
}
