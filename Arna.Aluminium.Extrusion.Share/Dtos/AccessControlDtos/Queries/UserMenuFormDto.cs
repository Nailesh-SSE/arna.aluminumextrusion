namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class UserMenuFormDto
{
    public int Id { get; set; }
    public string FormCode { get; set; } = string.Empty;
    public string FormName { get; set; } = string.Empty;
    public string FormUrl { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public int DisplayIndex { get; set; }
    public bool ShowInMenu { get; set; }
}
