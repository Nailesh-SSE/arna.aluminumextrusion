namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.PackingAndFinishedGoods;

public class PackingSpecificationMaterialViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int PackingSpecificationId { get; set; }
    public int PackingMaterialId { get; set; }
    public int SequenceNo { get; set; }
    public decimal QuantityPerBundle { get; set; }
    public int UomId { get; set; }
    public bool IsMandatory { get; set; }
    public string? MaterialInstruction { get; set; }
    public bool IsActive { get; set; } = true;
}