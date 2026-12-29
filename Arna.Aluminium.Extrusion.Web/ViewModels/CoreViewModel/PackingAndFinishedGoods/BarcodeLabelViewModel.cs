namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.PackingAndFinishedGoods;

public class BarcodeLabelViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string BarcodeType { get; set; } = string.Empty;
    public string BarcodeValue { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string LabelType { get; set; } = string.Empty;
    public DateTime? PrintedOn { get; set; }
    public string PrintStatus { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public string? EntityReferenceNo { get; set; }
    public bool IsActive { get; set; } = true;
}