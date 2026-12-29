namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.PackingAndFinishedGoods;

public class PackingSpecificationViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string PackingSpecificationCode { get; set; } = string.Empty;
    public string PackingSpecificationName { get; set; } = string.Empty;
    public int? CustomerId { get; set; }
    public int? ItemId { get; set; }
    public int? ProfileId { get; set; }
    public int PackingTypeId { get; set; }
    public string PackingBasis { get; set; } = string.Empty;
    public decimal BundleQuantity { get; set; }
    public int BundleQuantityUomId { get; set; }
    public bool LabelRequired { get; set; }
    public string? LabelInstruction { get; set; }
    public string? SpecialInstruction { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public bool IsDefault { get; set; }
    public int StatusId { get; set; }
    public bool IsActive { get; set; } = true;
}