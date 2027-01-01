namespace Arna.Aluminium.Extrusion.Share.Constants;

public sealed record RemarkEntityDefinition(
    string ModuleName,
    string EntityName,
    string DisplayName,
    string ViewRouteTemplate);

/// <summary>
/// Canonical registry of modules, entities, and remark types supported by the centralised EntityRemark log.
/// </summary>
public static class RemarkRegistry
{
    public static class Types
    {
        public const string General = "GENERAL";
        public const string Approval = "APPROVAL";
        public const string Rejection = "REJECTION";
        public const string Correction = "CORRECTION";
        public const string Hold = "HOLD";
        public const string System = "SYSTEM";

        public static readonly IReadOnlyList<string> All =
        [
            General, Approval, Rejection, Correction, Hold, System
        ];

        public static readonly IReadOnlyList<string> UserSelectable =
        [
            General, Approval, Rejection, Correction, Hold
        ];

        public static string Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return General;
            var upper = value.Trim().ToUpperInvariant();
            return All.Contains(upper) ? upper : string.Empty;
        }
    }

    public static class Entities
    {
        public const string SalesOrder = "SalesOrder";
        public const string TechnicalFeasibilityReview = "TechnicalFeasibilityReview";
        public const string MaterialRequest = "MaterialRequest";
        public const string MaterialIssue = "MaterialIssue";
        public const string ProductionOrder = "ProductionOrder";
        public const string JobCard = "JobCard";
        public const string Supplier = "Supplier";
        public const string DieBluePrints = "DieBluePrints";
        public const string DieTrial = "DieTrial";
        public const string RawMaterialLot = "RawMaterialLot";
        public const string GoodsReceipt = "GoodsReceipt";
        public const string InwardReturn = "InwardReturn";
        public const string BilletHeatingCharge = "BilletHeatingCharge";
        public const string CoolingLog = "CoolingLog";
        public const string CuttingLog = "CuttingLog";
        public const string ProductionRejection = "ProductionRejection";
        public const string QualityCheck = "QualityCheck";
        public const string ProductionQualityCheck = "ProductionQualityCheck";
        public const string BillOfMaterial = "BillOfMaterial";
        public const string ExtrusionRun = "ExtrusionRun";
    }

    public static class Modules
    {
        public const string SalesOrder = "SalesOrder";
        public const string TechnicalFeasibilityReview = "TechnicalFeasibilityReview";
        public const string MaterialRequest = "MaterialRequest";
        public const string MaterialIssue = "MaterialIssue";
        public const string ProductionOrder = "ProductionOrder";
        public const string JobCard = "JobCard";
        public const string Supplier = "Supplier";
        public const string DieBluePrints = "DieBluePrints";
        public const string DieTrial = "DieTrial";
        public const string RawMaterialLot = "RawMaterialLot";
        public const string GoodsReceipt = "GoodsReceipt";
        public const string InwardReturn = "InwardReturn";
        public const string BilletHeatingCharge = "BilletHeatingCharge";
        public const string CoolingLog = "CoolingLog";
        public const string CuttingLog = "CuttingLog";
        public const string ProductionRejection = "ProductionRejection";
        public const string InwardQualityCheck = "InwardQualityCheck";
        public const string FinishQualityCheck = "FinishQualityCheck";
        public const string BillOfMaterial = "BillOfMaterial";
        public const string ExtrusionRun = "ExtrusionRun";
    }

    public static readonly IReadOnlyList<RemarkEntityDefinition> Definitions =
    [
        new(Modules.SalesOrder, Entities.SalesOrder, "Sales Order", "/salesorder/view/{0}"),
        new(Modules.TechnicalFeasibilityReview, Entities.TechnicalFeasibilityReview, "Technical Review", "/techreview/view/{0}"),
        new(Modules.MaterialRequest, Entities.MaterialRequest, "Material Request", "/materialrequest/view/{0}"),
        new(Modules.MaterialIssue, Entities.MaterialIssue, "Material Issue", "/materialissue/view/{0}"),
        new(Modules.ProductionOrder, Entities.ProductionOrder, "Production Order", "/productionorder/view/{0}"),
        new(Modules.JobCard, Entities.JobCard, "Job Card", "/jobcard/view/{0}"),
        new(Modules.Supplier, Entities.Supplier, "Supplier", "/supplier/view/{0}"),
        new(Modules.DieBluePrints, Entities.DieBluePrints, "Die Blueprint", "/dieblueprints/view/{0}"),
        new(Modules.DieTrial, Entities.DieTrial, "Die Trial", "/dietrial/view/{0}"),
        new(Modules.RawMaterialLot, Entities.RawMaterialLot, "Raw Material Lot", "/lotmaterial"),
        new(Modules.GoodsReceipt, Entities.GoodsReceipt, "Goods Receipt", "/goodsinward/view/{0}"),
        new(Modules.InwardReturn, Entities.InwardReturn, "Inward Return", "/inwardreturn/view/{0}"),
        new(Modules.BilletHeatingCharge, Entities.BilletHeatingCharge, "Billet Heating Charge", "/billetheating/view/{0}"),
        new(Modules.CoolingLog, Entities.CoolingLog, "Cooling Log", "/coolinglog/view/{0}"),
        new(Modules.CuttingLog, Entities.CuttingLog, "Cutting Log", "/cuttinglog/view/{0}"),
        new(Modules.ProductionRejection, Entities.ProductionRejection, "Production Rejection", "/productionoutput"),
        new(Modules.InwardQualityCheck, Entities.QualityCheck, "Inward Quality Check", "/qacheck/view/{0}"),
        new(Modules.FinishQualityCheck, Entities.ProductionQualityCheck, "Finish Quality Check", "/finish-quality-check/view/{0}"),
        new(Modules.BillOfMaterial, Entities.BillOfMaterial, "Bill of Material", "/bom/view/{0}"),
        new(Modules.ExtrusionRun, Entities.ExtrusionRun, "Extrusion Run", "/extrusionrun/view/{0}")
    ];

    private static readonly Dictionary<string, RemarkEntityDefinition> ByEntity =
        Definitions.ToDictionary(d => d.EntityName, StringComparer.OrdinalIgnoreCase);

    private static readonly Dictionary<string, RemarkEntityDefinition> ByModule =
        Definitions.ToDictionary(d => d.ModuleName, StringComparer.OrdinalIgnoreCase);

    public static RemarkEntityDefinition? FindByEntity(string? entityName)
    {
        if (string.IsNullOrWhiteSpace(entityName)) return null;
        return ByEntity.TryGetValue(entityName.Trim(), out var def) ? def : null;
    }

    public static RemarkEntityDefinition? FindByModule(string? moduleName)
    {
        if (string.IsNullOrWhiteSpace(moduleName)) return null;
        return ByModule.TryGetValue(moduleName.Trim(), out var def) ? def : null;
    }

    public static RemarkEntityDefinition? Resolve(string? moduleName, string? entityName)
    {
        var byEntity = FindByEntity(entityName);
        if (byEntity != null)
        {
            if (string.IsNullOrWhiteSpace(moduleName) ||
                string.Equals(byEntity.ModuleName, moduleName.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return byEntity;
            }
        }
        return null;
    }

    public static string? BuildViewUrl(string? moduleName, string? entityName, int entityId)
    {
        if (entityId <= 0) return null;
        var def = FindByEntity(entityName) ?? FindByModule(moduleName);
        if (def == null) return null;
        return def.ViewRouteTemplate.Contains("{0}")
            ? string.Format(def.ViewRouteTemplate, entityId)
            : def.ViewRouteTemplate;
    }
}
