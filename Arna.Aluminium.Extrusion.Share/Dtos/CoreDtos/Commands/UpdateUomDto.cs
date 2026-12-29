namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class UpdateUomDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string UomCode { get; set; } = string.Empty;
    public string UomName { get; set; } = string.Empty;
    public string UomCategory { get; set; } = string.Empty;
    public bool IsBaseUnit { get; set; }
    public decimal ConversionFactorToBase { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
