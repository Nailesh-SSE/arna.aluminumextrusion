namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class UpdateBranchDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNo { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string Address2 { get; set; } = string.Empty;
    public int? StateId { get; set; }
    public string City { get; set; } = string.Empty;
    public string Pincode { get; set; } = string.Empty;
    public string GSTNo { get; set; } = string.Empty;
    public string Logo { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public bool IsActive { get; set; } = true;
    public int? UpdatedBy { get; set; }
}
