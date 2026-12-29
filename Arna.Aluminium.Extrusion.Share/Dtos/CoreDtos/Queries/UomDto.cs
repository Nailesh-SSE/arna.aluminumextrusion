namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class UomDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string UomCode { get; set; } = string.Empty;
    public string UomName { get; set; } = string.Empty;
    public string UomCategory { get; set; } = string.Empty;
    public bool IsBaseUnit { get; set; }
    public decimal ConversionFactorToBase { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
