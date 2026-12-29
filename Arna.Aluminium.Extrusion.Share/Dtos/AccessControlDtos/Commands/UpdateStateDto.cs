namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class UpdateStateDto
{
    public int Id { get; set; }
    public int BranchId { get; set; } = 1;
    public string CountryCode { get; set; } = "India";
    public string CountryName { get => CountryCode; set => CountryCode = value; }
    public string StateCode { get; set; } = string.Empty;
    public string StateName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int? UpdatedBy { get; set; }
}
