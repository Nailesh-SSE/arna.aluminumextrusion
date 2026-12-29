namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.SurfaceTreatmentAndFinishing;

public class SurfaceTreatmentOrderViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int? SalesOrderId { get; set; }
    public int FinishMasterId { get; set; }
    public int TreatmentMasterId { get; set; }
    public int? VendorSupplierId { get; set; }
    public int StatusId { get; set; }
    public int ProductionOperationId { get; set; }
    public DateOnly? RequiredDate { get; set; }
    public int? OperatorUserId { get; set; }
    public bool IsOutsourced { get; set; }
    public Guid RequestKey { get; set; }
    public bool IsActive { get; set; } = true;
}