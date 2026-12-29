namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class StateDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string CountryCode { get; set; } = "India";
    public string CountryName { get => CountryCode; set => CountryCode = value; }
    public string StateCode { get; set; } = string.Empty;
    public string StateName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
