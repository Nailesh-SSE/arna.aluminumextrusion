namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class UpdateFormsDto
{
    public int Id { get; set; }
    public string FormCode { get; set; } = string.Empty;
    public string FormName { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public string FormUrl { get; set; } = string.Empty;
    public string MenuIconClass { get; set; } = string.Empty;
    public bool ShowInMenu { get; set; }
    public bool IsAddEdit { get; set; }
    public bool IsView { get; set; }
    public int DisplayIndex { get; set; }
    public int UpdatedBy { get; set; }
    public bool IsActive { get; set; } = true;
}
