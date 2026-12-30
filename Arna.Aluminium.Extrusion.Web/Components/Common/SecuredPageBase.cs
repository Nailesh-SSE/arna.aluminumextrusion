using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.AccessControl;
using Microsoft.AspNetCore.Components;

namespace Arna.Aluminium.Extrusion.Web.Components.Common;

public abstract class SecuredPageBase : ComponentBase, IDisposable
{
    [Inject] public NavigationManager NavigationManager { get; set; } = default!;
    [Inject] public UserSessionStateService UserSessionState { get; set; } = default!;
    [Inject] public SessionPersistenceService SessionPersistence { get; set; } = default!;
    [Inject] public IFormService AuthFormService { get; set; } = default!;
    [Inject] public IPermissionService AuthPermissionService { get; set; } = default!;

    public bool HasAccess { get; protected set; }
    public bool IsCheckingAuth { get; protected set; } = true;
    protected bool IsDisposed { get; private set; }

    protected virtual string PageRoute
    {
        get
        {
            if (NavigationManager == null) return string.Empty;
            var relative = NavigationManager.ToBaseRelativePath(NavigationManager.Uri);
            if (string.IsNullOrWhiteSpace(relative)) return "/";
            var firstSegment = relative.Split('?', '#')[0].Trim('/').Split('/')[0];
            return "/" + firstSegment;
        }
    }

    protected virtual string PagePermissionKey => PageRoute;

    protected bool CanView(string? route = null) => UserSessionState.CanView(route ?? PagePermissionKey);
    protected bool CanCreate(string? route = null) => UserSessionState.CanCreate(route ?? PagePermissionKey);
    protected bool CanEdit(string? route = null) => UserSessionState.CanEdit(route ?? PagePermissionKey);
    protected bool CanDelete(string? route = null) => UserSessionState.CanDelete(route ?? PagePermissionKey);
    protected bool HasRule(string route, string rule) => UserSessionState.HasRule(route, rule);

    protected bool CanShowInMenu(string? route = null) => UserSessionState.CanShowInMenu(route ?? PagePermissionKey);
    protected bool CanShowInMenuPage => CanShowInMenu();
    protected bool CanViewPage => CanView();
    protected bool CanCreatePage => CanCreate();
    protected bool CanEditPage => CanEdit();
    protected bool CanDeletePage => CanDelete();
    protected bool CanApproveReject(string? route = null) => UserSessionState.CanApproveReject(route ?? PagePermissionKey);
    protected bool CanRelease(string? route = null) => UserSessionState.CanRelease(route ?? PagePermissionKey);
    protected bool CanPost(string? route = null) => UserSessionState.CanPost(route ?? PagePermissionKey);
    protected bool CanApproveRejectPage => CanApproveReject();
    protected bool CanReleasePage => CanRelease();
    protected bool CanPostPage => CanPost();

    protected bool IsLoggedIn => UserSessionState.IsLoggedIn;
    protected int CurrentUserId => UserSessionState.UserId;
    protected int CurrentRoleId => UserSessionState.RoleId;
    protected int? CurrentCompanyId => UserSessionState.CompanyId;
    protected int CurrentBranchId => UserSessionState.BranchId;
    protected int? CurrentPlantId => UserSessionState.PlantId;
    protected string CurrentPlantName => UserSessionState.PlantName;
    protected Share.Enums.AccessScope CurrentAccessScope => UserSessionState.AccessScope;
    protected List<int> AllowedPlantIds => UserSessionState.AllowedPlantIds;
    protected bool CanManageMultiplePlants => UserSessionState.CanManageMultiplePlants;
    protected bool ShouldDisplayCompanyField => UserSessionState.ShouldDisplayCompanyField;
    protected bool ShouldDisplayBranchField => UserSessionState.ShouldDisplayBranchField;
    protected bool ShouldDisplayPlantField => UserSessionState.ShouldDisplayPlantField;
    protected bool IsBranchSuperAdmin => UserSessionState.IsBranchSuperAdmin;
    protected bool IsAdminRole => UserSessionState.IsAdminRole;
    protected bool CanApproveSalesOrder => UserSessionState.CanApproveSalesOrder;
    protected bool CanReviewTechnicalFeasibility => UserSessionState.CanReviewTechnicalFeasibility;

    public const int SuperAdminRoleId = 1;
    protected bool IsSuperAdmin(int roleId) => roleId == SuperAdminRoleId;
    protected bool CanManageRole(int roleId) => IsSuperAdmin(CurrentRoleId) || !IsSuperAdmin(roleId);

    protected virtual bool CheckCurrentPageAccess(int? id = null)
    {
        if (!UserSessionState.IsLoggedIn) return false;

        if (UserSessionState.IsSuperAdmin) return true;

        var route = PageRoute.ToLowerInvariant();
        if (UserSessionState.IsGlobalOnlyRoute(route) && !UserSessionState.IsGlobal)
            return false;

        if (route == "/access-denied" || route == "/" || route == "/home" || route == "/admin" || route == "/dashboard") return true;

        if (NavigationManager == null) return CanViewPage || CanShowInMenuPage;

        var relative = NavigationManager.ToBaseRelativePath(NavigationManager.Uri).ToLowerInvariant();
        var segments = relative.Split('?', '#')[0].Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Split('?', '#')[0])
            .ToArray();

        if (segments.Any(s => s == "view"))
            return CanViewPage || CanShowInMenuPage;

        if (segments.Any(s => s == "add" || s == "create"))
            return CanCreatePage;

        if (segments.Any(s => s == "edit") || (id.HasValue && id.Value > 0))
            return CanEditPage;

        if (segments.Any(s => s == "delete"))
            return CanDeletePage;

        return CanViewPage || CanShowInMenuPage;
    }

    protected override async Task OnInitializedAsync()
    {
        if (UserSessionState != null)
        {
            UserSessionState.OnChange += HandleScopeStateChanged;
        }

        await EnsureAuthenticatedAsync();
        if (HasAccess)
        {
            await OnPageInitializedAsync();
        }
    }

    private async void HandleScopeStateChanged()
    {
        try
        {
            if (HasAccess && !IsDisposed)
            {
                await InvokeAsync(async () =>
                {
                    await OnScopeChangedAsync();
                    StateHasChanged();
                });
            }
        }
        catch
        {
            // Circuit may have disconnected
        }
    }

    /// <summary>
    /// Invoked automatically whenever the user changes active branch or plant from the header.
    /// Defaults to reloading the page data via OnPageInitializedAsync.
    /// </summary>
    protected virtual Task OnScopeChangedAsync() => OnPageInitializedAsync();

    protected override async Task OnParametersSetAsync()
    {
        await base.OnParametersSetAsync();
        if (UserSessionState?.IsLoggedIn == true)
        {
            if (!CheckCurrentPageAccess())
            {
                HasAccess = false;
                NavigationManager.NavigateTo("/access-denied", forceLoad: false);
                return;
            }
            HasAccess = true;
            IsCheckingAuth = false;
        }
        await OnParametersSetAuthorizedAsync();
    }

    protected virtual Task OnParametersSetAuthorizedAsync() => Task.CompletedTask;

    protected async Task<bool> EnsureAuthenticatedAsync(int? id = null)
    {
        IsCheckingAuth = true;
        try
        {
            if (!UserSessionState.IsLoggedIn)
            {
                var snapshot = await SessionPersistence.LoadAsync();
                if (snapshot != null && snapshot.UserId > 0)
                {
                    UserSessionState.RestoreFromSnapshot(snapshot);
                }
            }

            if (!UserSessionState.IsLoggedIn)
            {
                HasAccess = false;
                NavigationManager.NavigateTo("/login", forceLoad: true);
                return false;
            }

            // Reload Permissions & MenuForms after F5 refresh on a compact sessionStorage snapshot
            if (!UserSessionState.IsSuperAdmin &&
                (UserSessionState.Permissions == null || UserSessionState.Permissions.Count == 0 ||
                 UserSessionState.MenuForms == null || UserSessionState.MenuForms.Count == 0))
            {
                await UserSessionState.RefreshMenuFormsAsync(AuthFormService, AuthPermissionService, SessionPersistence);
            }

            if (!string.IsNullOrEmpty(PageRoute) && !CheckCurrentPageAccess(id))
            {
                HasAccess = false;
                NavigationManager.NavigateTo("/access-denied", forceLoad: false);
                return false;
            }

            HasAccess = true;
            return true;
        }
        finally
        {
            IsCheckingAuth = false;
        }
    }

    protected virtual Task OnPageInitializedAsync() => Task.CompletedTask;

    public virtual void Dispose()
    {
        IsDisposed = true;
        if (UserSessionState != null)
        {
            UserSessionState.OnChange -= HandleScopeStateChanged;
        }
    }
}
