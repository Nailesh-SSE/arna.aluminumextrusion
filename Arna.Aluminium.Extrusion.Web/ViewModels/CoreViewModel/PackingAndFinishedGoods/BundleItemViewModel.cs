namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.PackingAndFinishedGoods;

public class BundleItemViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int BundleId { get; set; }
    public int PieceNo { get; set; }
    public decimal? LengthMm { get; set; }
    public decimal? Weight { get; set; }
    public int? QualityStatusId { get; set; }
    public int SourceWIPBatchId { get; set; }
    public bool IsActive { get; set; } = true;
}