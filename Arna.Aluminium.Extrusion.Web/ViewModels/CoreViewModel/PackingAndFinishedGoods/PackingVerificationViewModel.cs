namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.PackingAndFinishedGoods;

public class PackingVerificationViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int BundleId { get; set; }
    public int VerifiedByUserId { get; set; }
    public DateTime VerifiedOn { get; set; }
    public string ResultStatus { get; set; } = string.Empty;
    public decimal? VerifiedQuantity { get; set; }
    public decimal? VerifiedWeight { get; set; }
    public bool IsActive { get; set; } = true;
}