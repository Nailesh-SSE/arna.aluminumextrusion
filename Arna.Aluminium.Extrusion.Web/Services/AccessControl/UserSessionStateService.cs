using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Enums;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;
using System.Text.Json;

namespace Arna.Aluminium.Extrusion.Web.Services.AccessControl;

public class UserSessionStateService
{
    public bool IsLoggedIn { get; private set; }
    public string AccessToken { get; private set; } = string.Empty;
    public int UserId { get; private set; }
    public string UserName { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public int RoleId { get; private set; }
    public string RoleName { get; private set; } = string.Empty;
    public int BranchId { get; private set; } = 1;
    public string BranchName { get; private set; } = string.Empty;
    public bool IsDisplayMachine { get; private set; }

    /// <summary>
    /// Indicates whether the logged in user is a system-wide Global Administrator.
    /// </summary>
    public bool IsGlobal { get; private set; } = false;

    /// <summary>Company assignment for Company-level users.</summary>
    public int? CompanyId { get; private set; }
    public string CompanyName { get; private set; } = string.Empty;
    public List<int> AllowedBranchIds { get; private set; } = new();

    /// <summary>
    /// Available branches for Global Administrators or Company users to switch across dynamically.
    /// </summary>
    public List<BranchDto> AvailableBranches { get; private set; } = new();

    // Plant-related access state
    public AccessScope AccessScope { get; private set; } = AccessScope.Branch;
    public int? PlantId { get; private set; }
    public string PlantCode { get; private set; } = string.Empty;
    public string PlantName { get; private set; } = string.Empty;
    public string? PlantIds { get; private set; }
    public List<int> AllowedPlantIds { get; private set; } = new();
    public List<string> AllowedPlantNames { get; private set; } = new();
    public List<PlantDto> UserPlants { get; private set; } = new();
    public string PlantNamesDisplay { get; private set; } = string.Empty;
    public bool CanManageMultiplePlants { get; private set; } = false;

    public bool IsCompanyScoped => !IsGlobal && AccessScope == AccessScope.Company && CompanyId.HasValue && CompanyId.Value > 0;
    public bool IsBranchScoped => AccessScope == AccessScope.Branch;
    public bool IsPlantScoped => AccessScope == AccessScope.Plant;

    public bool CanSwitchBranches => IsGlobal || (IsCompanyScoped && AvailableBranches.Count > 1);

    public bool HasPlantAccess(int plantId)
    {
        if (!IsLoggedIn) return false;
        if (IsGlobal) return true;
        if (plantId <= 0) return false;
        return AllowedPlantIds.Contains(plantId);
    }

    public Dictionary<string, List<string>> Permissions { get; private set; } =
        new(StringComparer.OrdinalIgnoreCase);

    public List<UserMenuFormDto> MenuForms { get; private set; } = new();

    public event Action? OnChange;

    public bool IsSuperAdmin =>
        IsGlobal ||
        RoleId == 1 ||
        string.Equals(RoleName, "SuperAdmin", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(UserName, "admin", StringComparison.OrdinalIgnoreCase);

    public bool IsBranchSuperAdmin =>
        !IsGlobal && string.Equals(RoleName, "Branch SuperAdmin", StringComparison.OrdinalIgnoreCase);

    public bool IsAdminRole =>
        string.Equals(RoleName, "Admin", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Checks if the current logged-in user has the required permission/role to approve or reject Sales Orders.
    /// Evaluates administrative roles or edit rights on /salesorder.
    /// </summary>
    public bool CanApproveSalesOrder =>
        IsLoggedIn && (
            IsSuperAdmin ||
            IsBranchSuperAdmin ||
            IsAdminRole ||
            CanEdit("/salesorder") ||
            string.Equals(RoleName, "Sales Manager", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(RoleName, "Order Approver", StringComparison.OrdinalIgnoreCase)
        );

    /// <summary>
    /// Checks if the current logged-in user has the required permission/role to conduct, approve, or reject Technical Feasibility Reviews.
    /// Evaluates permissions on /technicalreview or dedicated Technical Reviewer / engineering roles.
    /// </summary>
    public bool CanReviewTechnicalFeasibility =>
        IsLoggedIn && (
            IsSuperAdmin ||
            IsBranchSuperAdmin ||
            IsAdminRole ||
            CanCreate("/technicalreview") ||
            CanEdit("/technicalreview") ||
            string.Equals(RoleName, "Technical Reviewer", StringComparison.OrdinalIgnoreCase)
        );

    /// <summary>
    /// Company field is displayed to Global Administrators and Company-scoped users.
    /// </summary>
    public bool ShouldDisplayCompanyField => IsGlobal || IsCompanyScoped;

    /// <summary>
    /// Branch field is ONLY displayed to Global Super Admins who manage all branches and their plants.
    /// Non-global users have their BranchId automatically populated from session and cannot edit or change it.
    /// </summary>
    public bool ShouldDisplayBranchField => IsGlobal || IsCompanyScoped;

    /// <summary>
    /// Plant field is only displayed to users who manage the branch or manage multiple plants:
    /// Global Super Admin, Branch Super Admin, or Admin/Users who manage more than 1 plant.
    /// Users who manage only 1 plant do NOT see this field (automatically retrieved from session).
    /// </summary>
    public bool ShouldDisplayPlantField =>
        IsGlobal ||
        IsCompanyScoped ||
        IsBranchSuperAdmin ||
        CanManageMultiplePlants;

    public bool CanManageRole(int targetRoleId)
    {
        if (targetRoleId == 1) return IsGlobal;
        return true;
    }

    /// <summary>
    /// Protected administrative routes strictly restricted to Global Administrators.
    /// </summary>
    public static readonly HashSet<string> GlobalOnlyRoutes = new(StringComparer.OrdinalIgnoreCase)
    {
        "company", "/company", "head-office", "/head-office",
        "branch", "/branch", "branches", "/branches",
        "forms", "/forms", "form", "/form",
        "userinrole", "/userinrole", "usersinrole", "/usersinrole", "user-in-role", "/user-in-role", "users-in-role", "/users-in-role",
        "formbusinessrules", "/formbusinessrules", "form-business-rules", "/form-business-rules",
        "formpermission", "/formpermission", "form-permission", "/form-permission",
        "configuration", "/configuration", "configurations", "/configurations"
    };

    public bool IsGlobalOnlyRoute(string? route)
    {
        if (string.IsNullOrWhiteSpace(route)) return false;
        if (IsGlobal) return false;
        var clean = route.Trim().TrimStart('/').ToLowerInvariant();
        return GlobalOnlyRoutes.Contains(clean) || GlobalOnlyRoutes.Contains("/" + clean);
    }

    public void InitializeSession(
        LoginResponseDto loginResponse,
        Dictionary<string, List<string>> permissions,
        List<UserMenuFormDto> menuForms)
    {
        IsLoggedIn = true;
        AccessToken = loginResponse.AccessToken;
        UserId = loginResponse.UserId;
        UserName = loginResponse.UserName;
        FirstName = loginResponse.FirstName;
        LastName = loginResponse.LastName;
        RoleId = loginResponse.RoleId;
        RoleName = loginResponse.RoleName;
        BranchId = loginResponse.BranchId > 0 ? loginResponse.BranchId : 0;
        BranchName = !string.IsNullOrEmpty(loginResponse.BranchName) ? loginResponse.BranchName : string.Empty;
        IsDisplayMachine = loginResponse.IsDisplayMachine;
        IsGlobal = loginResponse.IsGlobal;
        CompanyId = loginResponse.CompanyId;
        CompanyName = loginResponse.CompanyName ?? string.Empty;
        AllowedBranchIds = loginResponse.AllowedBranchIds ?? new List<int>();
        AvailableBranches = loginResponse.AvailableBranches ?? new List<BranchDto>();

        // Plant properties
        AccessScope = loginResponse.AccessScope;
        PlantId = loginResponse.PlantId;
        PlantCode = loginResponse.PlantCode ?? string.Empty;
        PlantName = loginResponse.PlantName ?? string.Empty;
        PlantIds = loginResponse.PlantIds;
        AllowedPlantIds = loginResponse.AllowedPlantIds ?? new List<int>();
        AllowedPlantNames = loginResponse.AllowedPlantNames ?? new List<string>();
        UserPlants = loginResponse.UserPlants ?? new List<PlantDto>();
        PlantNamesDisplay = !string.IsNullOrEmpty(loginResponse.PlantNamesDisplay) ? loginResponse.PlantNamesDisplay : "Branch Wide";
        CanManageMultiplePlants = loginResponse.CanManageMultiplePlants;

        // Ensure single-plant users always have their PlantId locked
        if (AllowedPlantIds.Count == 1 && (!PlantId.HasValue || PlantId.Value <= 0))
        {
            PlantId = AllowedPlantIds[0];
            PlantName = AllowedPlantNames.FirstOrDefault() ?? string.Empty;
            PlantCode = UserPlants.FirstOrDefault()?.PlantCode ?? string.Empty;
        }

        Permissions = permissions ?? new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        MenuForms = menuForms ?? new List<UserMenuFormDto>();

        NotifyStateChanged();
    }

    public void RestoreFromSnapshot(SessionSnapshot snapshot)
    {
        if (snapshot == null || snapshot.UserId <= 0) return;

        IsLoggedIn = true;
        AccessToken = snapshot.AccessToken;
        UserId = snapshot.UserId;
        UserName = snapshot.UserName ?? string.Empty;
        FirstName = snapshot.FirstName ?? string.Empty;
        LastName = snapshot.LastName ?? string.Empty;
        RoleId = snapshot.RoleId;
        RoleName = snapshot.RoleName ?? string.Empty;
        BranchId = snapshot.BranchId > 0 ? snapshot.BranchId : 0;
        BranchName = snapshot.BranchName ?? string.Empty;
        IsDisplayMachine = snapshot.IsDisplayMachine;
        IsGlobal = snapshot.IsGlobal;
        CompanyId = snapshot.CompanyId;
        CompanyName = snapshot.CompanyName ?? string.Empty;
        AllowedBranchIds = snapshot.AllowedBranchIds ?? new List<int>();
        AvailableBranches = snapshot.AvailableBranches ?? new List<BranchDto>();

        // Plant properties
        AccessScope = snapshot.AccessScope;
        PlantId = snapshot.PlantId;
        PlantCode = snapshot.PlantCode ?? string.Empty;
        PlantName = snapshot.PlantName ?? string.Empty;
        PlantIds = snapshot.PlantIds;
        AllowedPlantIds = snapshot.AllowedPlantIds ?? new List<int>();
        AllowedPlantNames = snapshot.AllowedPlantNames ?? new List<string>();
        UserPlants = snapshot.UserPlants ?? new List<PlantDto>();
        PlantNamesDisplay = !string.IsNullOrEmpty(snapshot.PlantNamesDisplay) ? snapshot.PlantNamesDisplay : "Branch Wide";
        CanManageMultiplePlants = snapshot.CanManageMultiplePlants;

        // Ensure single-plant users always have their PlantId locked
        if (AllowedPlantIds.Count == 1 && (!PlantId.HasValue || PlantId.Value <= 0))
        {
            PlantId = AllowedPlantIds[0];
            PlantName = AllowedPlantNames.FirstOrDefault() ?? string.Empty;
            PlantCode = UserPlants.FirstOrDefault()?.PlantCode ?? string.Empty;
        }

        Permissions = snapshot.Permissions ?? new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        MenuForms = snapshot.MenuForms ?? new List<UserMenuFormDto>();

        NotifyStateChanged();
    }

    public SessionSnapshot ToSnapshot()
    {
        return new SessionSnapshot
        {
            AccessToken = AccessToken,
            UserId = UserId,
            UserName = UserName,
            FirstName = FirstName,
            LastName = LastName,
            RoleId = RoleId,
            RoleName = RoleName,
            BranchId = BranchId,
            BranchName = BranchName,
            IsDisplayMachine = IsDisplayMachine,
            IsGlobal = IsGlobal,
            CompanyId = CompanyId,
            CompanyName = CompanyName,
            AllowedBranchIds = AllowedBranchIds,
            AvailableBranches = AvailableBranches,
            Permissions = Permissions,
            MenuForms = MenuForms,
            AccessScope = AccessScope,
            PlantId = PlantId,
            PlantCode = PlantCode,
            PlantName = PlantName,
            PlantIds = PlantIds,
            AllowedPlantIds = AllowedPlantIds,
            AllowedPlantNames = AllowedPlantNames,
            UserPlants = UserPlants,
            PlantNamesDisplay = PlantNamesDisplay,
            CanManageMultiplePlants = CanManageMultiplePlants
        };
    }

    /// <summary>
    /// Dynamically switches the active branch for Global Administrators, reloading the branch's plants and menus.
    /// </summary>
    public async Task ChangeBranchAsync(
        int newBranchId,
        IPlantService plantService,
        IFormService formService,
        IPermissionService permissionService,
        SessionPersistenceService sessionPersistence)
    {
        if (!IsGlobal && !(IsCompanyScoped && AllowedBranchIds.Contains(newBranchId))) return;
        if (newBranchId <= 0 || BranchId == newBranchId) return;

        var targetBranch = AvailableBranches.FirstOrDefault(c => c.Id == newBranchId);
        BranchId = newBranchId;
        BranchName = targetBranch?.BranchName ?? "Selected Branch";

        // Load plants for the newly selected branch
        var plants = await plantService.GetPlantsByBranchAsync(newBranchId) ?? new List<PlantDto>();
        UserPlants = plants;
        AllowedPlantIds = plants.Select(p => p.Id).ToList();
        AllowedPlantNames = plants.Select(p => p.PlantName).ToList();

        var primary = plants.FirstOrDefault();
        PlantId = primary?.Id;
        PlantCode = primary?.PlantCode ?? string.Empty;
        PlantName = primary?.PlantName ?? string.Empty;
        PlantNamesDisplay = primary != null ? primary.PlantName : (plants.Any() ? "All Plants" : "No Plants Assigned");

        // Refresh menu forms and permissions for the new branch
        await RefreshMenuFormsAsync(formService, permissionService, sessionPersistence);
        await sessionPersistence.SaveAsync(ToSnapshot());
        NotifyStateChanged();
    }

    /// <summary>
    /// Atomically updates Company (Global only), Branch, and Plant scope from the centered scope-selector modal.
    /// Supports 0 / null for "All Companies", "All Branches", and "All Plants" within the caller's authorised scope.
    /// </summary>
    public async Task ChangeScopeAsync(
        int? newCompanyId,
        string? newCompanyName,
        int newBranchId,
        int newPlantId,
        IPlantService plantService,
        IFormService formService,
        IPermissionService permissionService,
        SessionPersistenceService sessionPersistence,
        IReadOnlyCollection<int>? companyBranchIds = null)
    {
        if (!IsGlobal && !(IsCompanyScoped && (newBranchId <= 0 || AllowedBranchIds.Contains(newBranchId))))
            return;

        bool branchChanged = BranchId != newBranchId;

        if (IsGlobal)
        {
            CompanyId = newCompanyId > 0 ? newCompanyId : null;
            CompanyName = newCompanyId > 0 ? (newCompanyName ?? string.Empty) : string.Empty;
            AllowedBranchIds = newCompanyId > 0 && companyBranchIds != null
                ? companyBranchIds.Where(id => id > 0).Distinct().ToList()
                : new List<int>();
        }
        else if (IsCompanyScoped && companyBranchIds != null && companyBranchIds.Any())
        {
            AllowedBranchIds = companyBranchIds.Where(id => id > 0).Distinct().ToList();
        }

        if (newBranchId > 0)
        {
            var targetBranch = AvailableBranches.FirstOrDefault(c => c.Id == newBranchId);
            BranchId = newBranchId;
            BranchName = targetBranch?.BranchName ?? BranchName;

            var plants = await plantService.GetPlantsByBranchAsync(newBranchId) ?? new List<PlantDto>();
            UserPlants = plants;
            AllowedPlantIds = plants.Select(p => p.Id).ToList();
            AllowedPlantNames = plants.Select(p => p.PlantName).ToList();

            var selectedPlant = plants.FirstOrDefault(p => p.Id == newPlantId);
            if (selectedPlant != null)
            {
                PlantId = selectedPlant.Id;
                PlantCode = selectedPlant.PlantCode;
                PlantName = selectedPlant.PlantName;
                PlantNamesDisplay = selectedPlant.PlantName;
            }
            else
            {
                PlantId = null;
                PlantCode = string.Empty;
                PlantName = string.Empty;
                PlantNamesDisplay = plants.Any() ? "All Plants" : "No Plants Assigned";
            }
        }
        else
        {
            // All Branches selected (within selected Company for Global/Company user, or All Companies for Global user)
            BranchId = 0;
            BranchName = "All Branches";
            PlantId = null;
            PlantCode = string.Empty;
            PlantName = string.Empty;
            PlantNamesDisplay = "All Plants";

            if (IsGlobal)
            {
                UserPlants = new List<PlantDto>();
                AllowedPlantIds = new List<int>();
                AllowedPlantNames = new List<string>();
            }
            else if (IsCompanyScoped && AllowedBranchIds.Any())
            {
                // Populate all authorised plants across the company's branches so AllowedPlantIds never stays pinned to the previous branch
                var allPlants = new List<PlantDto>();
                foreach (var bid in AllowedBranchIds)
                {
                    var bp = await plantService.GetPlantsByBranchAsync(bid) ?? new List<PlantDto>();
                    allPlants.AddRange(bp);
                }
                UserPlants = allPlants.GroupBy(p => p.Id).Select(g => g.First()).OrderBy(p => p.PlantName).ToList();
                AllowedPlantIds = UserPlants.Select(p => p.Id).ToList();
                AllowedPlantNames = UserPlants.Select(p => p.PlantName).ToList();
            }
        }

        if (branchChanged)
        {
            await RefreshMenuFormsAsync(formService, permissionService, sessionPersistence);
        }

        await sessionPersistence.SaveAsync(ToSnapshot());
        NotifyStateChanged();
    }

    /// <summary>
    /// Dynamically switches the active plant context. Passing 0 selects "All Plants" for multi-plant / branch-wide users.
    /// </summary>
    public async Task ChangePlantAsync(int newPlantId, SessionPersistenceService sessionPersistence)
    {
        if (newPlantId <= 0)
        {
            if (AllowedPlantIds.Count == 1 && !IsGlobal && !IsCompanyScoped && !IsBranchSuperAdmin)
                return;

            PlantId = null;
            PlantCode = string.Empty;
            PlantName = string.Empty;
            PlantNamesDisplay = "All Plants";
            await sessionPersistence.SaveAsync(ToSnapshot());
            NotifyStateChanged();
            return;
        }

        var plant = UserPlants.FirstOrDefault(p => p.Id == newPlantId);
        if (plant == null) return;

        PlantId = plant.Id;
        PlantCode = plant.PlantCode;
        PlantName = plant.PlantName;
        PlantNamesDisplay = plant.PlantName;

        await sessionPersistence.SaveAsync(ToSnapshot());
        NotifyStateChanged();
    }

    private static bool IsDashboardOrRoot(string? route)
    {
        if (string.IsNullOrWhiteSpace(route)) return true;
        var clean = route.Trim().TrimStart('/').ToLowerInvariant();
        return clean == "" || clean == "home" || clean == "admin" || clean == "dashboard";
    }

    public bool CanView(string formNameOrRoute)
    {
        if (!IsLoggedIn) return false;
        if (IsSuperAdmin) return true;
        if (IsGlobalOnlyRoute(formNameOrRoute) && !IsGlobal) return false;
        if (IsDashboardOrRoot(formNameOrRoute)) return true;
        return HasRule(formNameOrRoute, "VIEW") || HasRule(formNameOrRoute, "SHOWINMENU");
    }

    public bool CanShowInMenu(string formNameOrRoute)
    {
        if (!IsLoggedIn) return false;
        if (IsSuperAdmin) return true;
        if (IsGlobalOnlyRoute(formNameOrRoute) && !IsGlobal) return false;
        if (IsDashboardOrRoot(formNameOrRoute)) return true;
        return HasRule(formNameOrRoute, "SHOWINMENU") || HasRule(formNameOrRoute, "VIEW");
    }

    public bool CanCreate(string formNameOrRoute)
    {
        if (!IsLoggedIn) return false;
        if (IsSuperAdmin) return true;
        if (IsGlobalOnlyRoute(formNameOrRoute) && !IsGlobal) return false;
        return HasRule(formNameOrRoute, "ADD") || HasRule(formNameOrRoute, "CREATE");
    }

    public bool CanEdit(string formNameOrRoute)
    {
        if (!IsLoggedIn) return false;
        if (IsSuperAdmin) return true;
        if (IsGlobalOnlyRoute(formNameOrRoute) && !IsGlobal) return false;
        return HasRule(formNameOrRoute, "EDIT") || HasRule(formNameOrRoute, "UPDATE");
    }

    public bool CanDelete(string formNameOrRoute)
    {
        if (!IsLoggedIn) return false;
        if (IsSuperAdmin) return true;
        if (IsGlobalOnlyRoute(formNameOrRoute) && !IsGlobal) return false;
        return HasRule(formNameOrRoute, "DELETE");
    }

    public bool CanApproveReject(string formNameOrRoute)
    {
        if (!IsLoggedIn) return false;
        if (IsSuperAdmin || IsAdminRole || IsBranchSuperAdmin) return true;
        if (IsGlobalOnlyRoute(formNameOrRoute) && !IsGlobal) return false;
        return HasRule(formNameOrRoute, "APPROVE_REJECT") || HasRule(formNameOrRoute, "APPROVE") || CanEdit(formNameOrRoute);
    }

    public bool CanRelease(string formNameOrRoute)
    {
        if (!IsLoggedIn) return false;
        if (IsSuperAdmin || IsAdminRole || IsBranchSuperAdmin) return true;
        if (IsGlobalOnlyRoute(formNameOrRoute) && !IsGlobal) return false;
        return HasRule(formNameOrRoute, "RELEASE") || CanEdit(formNameOrRoute);
    }

    public bool CanPost(string formNameOrRoute)
    {
        if (!IsLoggedIn) return false;
        if (IsSuperAdmin || IsAdminRole || IsBranchSuperAdmin) return true;
        if (IsGlobalOnlyRoute(formNameOrRoute) && !IsGlobal) return false;
        return HasRule(formNameOrRoute, "POST") || CanEdit(formNameOrRoute);
    }

    public string GetLandingUrl()
    {
        if (CanView("admin") || CanShowInMenu("admin") || CanView("/admin") || IsSuperAdmin)
        {
            return "/home";
        }

        var firstPermitted = MenuForms
            .Where(f => !string.IsNullOrWhiteSpace(f.FormUrl)
                        && f.FormUrl != "#"
                        && f.ShowInMenu
                        && !IsGlobalOnlyRoute(f.FormUrl)
                        && (CanView(f.FormUrl) || CanShowInMenu(f.FormUrl)
                            || CanView(f.FormCode) || CanShowInMenu(f.FormCode)))
            .OrderBy(f => f.DisplayIndex)
            .FirstOrDefault();

        return firstPermitted?.FormUrl ?? "/home";
    }

    public bool HasRule(string formNameOrRoute, string ruleCode)
    {
        if (!IsLoggedIn) return false;
        if (IsSuperAdmin) return true;
        if (IsGlobalOnlyRoute(formNameOrRoute) && !IsGlobal) return false;
        if (string.IsNullOrWhiteSpace(formNameOrRoute)) return false;
        if (IsDashboardOrRoot(formNameOrRoute) && (ruleCode.Equals("VIEW", StringComparison.OrdinalIgnoreCase) || ruleCode.Equals("SHOWINMENU", StringComparison.OrdinalIgnoreCase))) return true;

        string searchKey = NormalizeFormKey(formNameOrRoute);

        return Permissions.Any(kvp =>
            IsKeyMatch(NormalizeFormKey(kvp.Key), searchKey) &&
            kvp.Value.Any(r => r.Equals(ruleCode, StringComparison.OrdinalIgnoreCase)));
    }

    public async Task RefreshMenuFormsAsync(
        IFormService formService,
        IPermissionService permissionService,
        SessionPersistenceService sessionPersistence)
    {
        if (!IsLoggedIn) return;

        try
        {
            var allowedForms = await formService.GetMenuFormsByRoleAsync(RoleId, BranchId) ?? new List<FormDto>();
            var newMenuForms = allowedForms.Select(f => new UserMenuFormDto
            {
                Id = f.Id,
                FormCode = f.FormCode,
                FormName = f.FormName,
                FormUrl = f.FormUrl,
                Icon = f.MenuIconClass ?? "bi bi-app",
                ParentId = f.ParentId,
                DisplayIndex = f.DisplayIndex,
                ShowInMenu = f.ShowInMenu
            }).ToList();

            var newPermissions = await permissionService.GetGroupedRolePermissionsAsync(RoleId)
                ?? new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

            MenuForms = newMenuForms;
            Permissions = newPermissions;

            await sessionPersistence.SaveAsync(ToSnapshot());
            NotifyStateChanged();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error refreshing menu forms: {ex.Message}");
        }
    }

    public void Logout()
    {
        IsLoggedIn = false;
        AccessToken = string.Empty;
        UserId = 0;
        UserName = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
        RoleId = 0;
        RoleName = string.Empty;
        BranchId = 0;
        BranchName = string.Empty;
        IsDisplayMachine = false;
        IsGlobal = false;
        CompanyId = null;
        CompanyName = string.Empty;
        AllowedBranchIds = new List<int>();
        AvailableBranches = new List<BranchDto>();
        AccessScope = AccessScope.Branch;
        PlantId = null;
        PlantCode = string.Empty;
        PlantName = string.Empty;
        PlantIds = null;
        AllowedPlantIds = new List<int>();
        AllowedPlantNames = new List<string>();
        UserPlants = new List<PlantDto>();
        PlantNamesDisplay = string.Empty;
        CanManageMultiplePlants = false;
        Permissions = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        MenuForms = new List<UserMenuFormDto>();
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();

    private static readonly Dictionary<string, string> RouteCanonicalAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["dies"] = "diemaster",
        ["die"] = "diemaster",
        ["finishes"] = "finish",
        ["finishmaster"] = "finish",
        ["treatmentmaster"] = "treatment",
        ["treatments"] = "treatment",
        ["processmaster"] = "process",
        ["processes"] = "process",
        ["proc"] = "process",
        ["machinetype"] = "mtype",
        ["machinetypes"] = "mtype",
        ["warehouselocation"] = "whloc",
        ["warehouselocations"] = "whloc",
        ["packingtype"] = "packtype",
        ["packingtypes"] = "packtype",
        ["reasoncode"] = "reason",
        ["reasoncodes"] = "reason",
        ["statusmaster"] = "status",
        ["statuses"] = "status",
        ["technicalreview"] = "techreview",
        ["technicalreviews"] = "techreview",
        ["qualitycheck"] = "qacheck",
        ["qualitychecks"] = "qacheck",
        ["qachecks"] = "qacheck",
        ["productionqualitycheck"] = "finishqualitycheck",
        ["billofmaterial"] = "bom",
        ["itemmaster"] = "item",
        ["profilemaster"] = "profile",
        ["inwardreturns"] = "inwardreturn",
        ["dieblueprint"] = "dieblueprints",
        ["usersinrole"] = "userinrole",
        ["userroles"] = "userinrole",
        ["usersroles"] = "userinrole"
    };

    private static string Canonicalize(string key)
    {
        if (RouteCanonicalAliases.TryGetValue(key, out var canonical))
            return canonical;
        return key;
    }

    private static string NormalizeFormKey(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        return input.Trim().TrimStart('/').Replace("-", "").Replace(" ", "").Replace("_", "").ToLower();
    }

    private static bool IsKeyMatch(string k1, string k2)
    {
        if (string.Equals(k1, k2, StringComparison.OrdinalIgnoreCase)) return true;

        var c1 = Canonicalize(k1);
        var c2 = Canonicalize(k2);
        if (string.Equals(c1, c2, StringComparison.OrdinalIgnoreCase)) return true;

        string s1 = StripSinglePluralSuffix(c1);
        string s2 = StripSinglePluralSuffix(c2);
        if (string.Equals(s1, s2, StringComparison.OrdinalIgnoreCase)) return true;

        if (c1.EndsWith("ies", StringComparison.OrdinalIgnoreCase) && c2.EndsWith("y", StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(c1[..^3], c2[..^1], StringComparison.OrdinalIgnoreCase)) return true;
        }
        if (c2.EndsWith("ies", StringComparison.OrdinalIgnoreCase) && c1.EndsWith("y", StringComparison.OrdinalIgnoreCase))
        {
            if (string.Equals(c2[..^3], c1[..^1], StringComparison.OrdinalIgnoreCase)) return true;
        }

        return false;
    }

    private static string StripSinglePluralSuffix(string key)
    {
        if (string.IsNullOrEmpty(key) || key.Length <= 1) return key;
        if (key.EndsWith("ss", StringComparison.OrdinalIgnoreCase)) return key;
        if (key.EndsWith('s') || key.EndsWith('S'))
            return key[..^1];
        return key;
    }
}

public class SessionPersistenceService
{
    private const string SessionKey = "arna_extrusion_session";
    private readonly ProtectedSessionStorage _protectedStorage;

    public SessionPersistenceService(ProtectedSessionStorage protectedStorage)
    {
        _protectedStorage = protectedStorage;
    }

    public async Task SaveAsync(SessionSnapshot snapshot)
    {
        try
        {
            // Persist a compact, Data-Protection encrypted & signed snapshot without large MenuForms/Permissions
            // so clients cannot tamper with IsGlobal/RoleId/BranchId/PlantId in DevTools and payloads stay tiny.
            var compact = new SessionSnapshot
            {
                AccessToken = snapshot.AccessToken,
                UserId = snapshot.UserId,
                UserName = snapshot.UserName,
                FirstName = snapshot.FirstName,
                LastName = snapshot.LastName,
                RoleId = snapshot.RoleId,
                RoleName = snapshot.RoleName,
                BranchId = snapshot.BranchId,
                BranchName = snapshot.BranchName,
                IsDisplayMachine = snapshot.IsDisplayMachine,
                IsGlobal = snapshot.IsGlobal,
                CompanyId = snapshot.CompanyId,
                CompanyName = snapshot.CompanyName,
                AllowedBranchIds = snapshot.AllowedBranchIds,
                AvailableBranches = snapshot.AvailableBranches,
                AccessScope = snapshot.AccessScope,
                PlantId = snapshot.PlantId,
                PlantCode = snapshot.PlantCode,
                PlantName = snapshot.PlantName,
                PlantIds = snapshot.PlantIds,
                AllowedPlantIds = snapshot.AllowedPlantIds,
                AllowedPlantNames = snapshot.AllowedPlantNames,
                UserPlants = snapshot.UserPlants,
                PlantNamesDisplay = snapshot.PlantNamesDisplay,
                CanManageMultiplePlants = snapshot.CanManageMultiplePlants,
                Permissions = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase),
                MenuForms = new List<UserMenuFormDto>()
            };

            await _protectedStorage.SetAsync(SessionKey, compact);
        }
        catch
        {
            // JS interop may fail during prerender
        }
    }

    public async Task<SessionSnapshot?> LoadAsync()
    {
        try
        {
            var result = await _protectedStorage.GetAsync<SessionSnapshot>(SessionKey);
            return result.Success ? result.Value : null;
        }
        catch
        {
            // Tampered or legacy plaintext entry: clear and require fresh sign-in
            await ClearAsync();
            return null;
        }
    }

    public async Task ClearAsync()
    {
        try
        {
            await _protectedStorage.DeleteAsync(SessionKey);
        }
        catch
        {
        }
    }
}
