namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateTreatmentMasterDto
{
    public int BranchId { get; set; }
    public string TreatmentCode { get; set; } = string.Empty;
    public string TreatmentName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateTreatmentMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string TreatmentCode { get; set; } = string.Empty;
    public string TreatmentName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
