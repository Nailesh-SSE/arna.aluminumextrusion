namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class FormDto
{
    public int Id { get; set; }
    public string FormCode { get; set; } = string.Empty;
    public string FormName { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public string? ParentFormName { get; set; }
    public string FormUrl { get; set; } = string.Empty;
    public string? MenuIconClass { get; set; }
    public bool ShowInMenu { get; set; }
    public bool IsAddEdit { get; set; }
    public bool IsView { get; set; }
    public int DisplayIndex { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
