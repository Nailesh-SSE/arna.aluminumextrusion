namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.QualityManagement;

public class QualityReleaseViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionBatchId { get; set; }
    public string ReleaseNo { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
    public int ReleasedByUserId { get; set; }
    public decimal ReleasedQuantity { get; set; }
    public decimal ReleasedWeight { get; set; }
    public int StatusId { get; set; }
    public int QualityCheckId { get; set; }
    public int WIPBatchId { get; set; }
    public int UomId { get; set; }
    public bool IsActive { get; set; } = true;
}