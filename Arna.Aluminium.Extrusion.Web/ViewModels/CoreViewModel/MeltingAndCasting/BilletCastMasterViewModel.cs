namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.MeltingAndCasting;

public class BilletCastMasterViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string BilletCode { get; set; } = string.Empty;
    public int AlloyId { get; set; }
    public decimal DiameterMm { get; set; }
    public decimal? StandardLengthMm { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}