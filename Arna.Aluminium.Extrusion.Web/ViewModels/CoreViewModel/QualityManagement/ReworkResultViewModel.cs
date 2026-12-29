namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.QualityManagement;

public class ReworkResultViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ReworkOrderId { get; set; }
    public DateTime CompletionDate { get; set; }
    public decimal GoodQuantity { get; set; }
    public decimal RejectedQuantity { get; set; }
    public int CompletedByUserId { get; set; }
    public decimal GoodWeight { get; set; }
    public decimal RejectedWeight { get; set; }
    public int? OutputWIPBatchId { get; set; }
    public int? ProductionRejectionId { get; set; }
    public bool IsActive { get; set; } = true;
}