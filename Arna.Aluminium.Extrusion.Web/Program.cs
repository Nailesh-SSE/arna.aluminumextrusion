using Arna.Aluminium.Extrusion.Web.Components;
using Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;
using Arna.Aluminium.Extrusion.Web.Interfaces.Core;
using Arna.Aluminium.Extrusion.Web.Services.AccessControl;
using Arna.Aluminium.Extrusion.Web.Services.Common;
using Arna.Aluminium.Extrusion.Web.Services.Core;
using Arna.Aluminium.Extrusion.Web.Services.Http;

var builder = WebApplication.CreateBuilder(args);

// Add Razor components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddHubOptions(options =>
    {
        // Increase SignalR message limit above default 32 KB so large payloads never drop the circuit
        options.MaximumReceiveMessageSize = 512 * 1024;
    });

// Add Blazor Bootstrap
builder.Services.AddBlazorBootstrap();

// Base API Configuration & HttpClient
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5135";
builder.Services.AddHttpClient("ExtrusionApi", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddScoped(sp =>
{
    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
    return httpClientFactory.CreateClient("ExtrusionApi");
});

// Register Http Service
builder.Services.AddScoped<HttpService>();
builder.Services.AddScoped<IFileUploadHelper, FileUploadHelper>();

// Register Access Control Services
builder.Services.AddScoped<IBranchService, BranchService>();
builder.Services.AddScoped<IStateService, StateService>();
builder.Services.AddScoped<IPlantService, PlantService>();
builder.Services.AddScoped<IConfigurationService, ConfigurationService>();
builder.Services.AddScoped<IFormService, FormService>();
builder.Services.AddScoped<IFormBusinessRulesService, FormBusinessRulesService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IUsersInRoleService, UsersInRoleService>();

// Register Core Masters Services
builder.Services.AddScoped<IMachineTypeService, MachineTypeService>();
builder.Services.AddScoped<IStatusMasterService, StatusMasterService>();
builder.Services.AddScoped<IUomService, UomService>();
builder.Services.AddScoped<IReasonCodeService, ReasonCodeService>();
builder.Services.AddScoped<IProcessMasterService, ProcessMasterService>();
builder.Services.AddScoped<IMachineService, MachineService>();
builder.Services.AddScoped<IMachineProcessMappingService, MachineProcessMappingService>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddScoped<IWarehouseLocationService, WarehouseLocationService>();
builder.Services.AddScoped<IProcessRouteMasterService, ProcessRouteMasterService>();
builder.Services.AddScoped<IProcessRouteStepService, ProcessRouteStepService>();

// Register Module 2 Product & Technical Master Services
builder.Services.AddScoped<IAlloyService, AlloyService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IDieMasterService, DieMasterService>();
builder.Services.AddScoped<IDieBluePrintsService, DieBluePrintsService>();
builder.Services.AddScoped<IDiePreparationService, DiePreparationService>();
builder.Services.AddScoped<IDieTrialService, DieTrialService>();
builder.Services.AddScoped<IFinishMasterService, FinishMasterService>();
builder.Services.AddScoped<IItemMasterService, ItemMasterService>();
builder.Services.AddScoped<IPackingTypeService, PackingTypeService>();
builder.Services.AddScoped<IProfileMasterService, ProfileMasterService>();
builder.Services.AddScoped<ITemperService, TemperService>();
builder.Services.AddScoped<ITreatmentMasterService, TreatmentMasterService>();

// Register Module 03 & 04 Services
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ISalesOrderService, SalesOrderService>();
builder.Services.AddScoped<ITechnicalFeasibilityService, TechnicalFeasibilityService>();
builder.Services.AddScoped<IBillOfMaterialService, BillOfMaterialService>();

// Register Module 05 Inventory, Inward & Production Order Services
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IProductionOrderService, ProductionOrderService>();
builder.Services.AddScoped<IGoodsReceiptService, GoodsReceiptService>();
builder.Services.AddScoped<IRawMaterialLotService, RawMaterialLotService>();
builder.Services.AddScoped<IStockBalanceService, StockBalanceService>();
builder.Services.AddScoped<IMaterialRequestService, MaterialRequestService>();
builder.Services.AddScoped<IMaterialIssueService, MaterialIssueService>();
builder.Services.AddScoped<IMaterialReservationService, MaterialReservationService>();
builder.Services.AddScoped<IEntityRemarkService, EntityRemarkService>();
builder.Services.AddScoped<IQualityCheckService, QualityCheckService>();
builder.Services.AddScoped<IInwardReturnService, InwardReturnService>();

// Register Module 07 Production Execution Services
builder.Services.AddScoped<IProductionOperationService, ProductionOperationService>();
builder.Services.AddScoped<IJobCardService, JobCardService>();
builder.Services.AddScoped<IBilletHeatingChargeService, BilletHeatingChargeService>();
builder.Services.AddScoped<IExtrusionRunService, ExtrusionRunService>();
builder.Services.AddScoped<ICoolingLogService, CoolingLogService>();
builder.Services.AddScoped<IStretchingLogService, StretchingLogService>();
builder.Services.AddScoped<IProductionBatchService, ProductionBatchService>();
builder.Services.AddScoped<ICuttingLogService, CuttingLogService>();
builder.Services.AddScoped<IProductionOutputService, ProductionOutputService>();
builder.Services.AddScoped<IProductionRejectionService, ProductionRejectionService>();

// Modules 08-13 Downstream Production Services
builder.Services.AddScoped<IWipAndTraceabilityService, WipAndTraceabilityService>();
builder.Services.AddScoped<IHeatTreatmentAndAgeingService, HeatTreatmentAndAgeingService>();
builder.Services.AddScoped<IQualityManagementService, QualityManagementService>();
builder.Services.AddScoped<ISurfaceTreatmentAndFinishingService, SurfaceTreatmentAndFinishingService>();
builder.Services.AddScoped<IPackingAndFinishedGoodsService, PackingAndFinishedGoodsService>();
builder.Services.AddScoped<IMeltingAndCastingService, MeltingAndCastingService>();
Arna.Aluminium.Extrusion.Web.Extensions.DownstreamModuleServicesExtensions.AddDownstreamTableServices(builder.Services);

// Session State & Persistence
builder.Services.AddScoped<UserSessionStateService>();
builder.Services.AddScoped<SessionPersistenceService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
