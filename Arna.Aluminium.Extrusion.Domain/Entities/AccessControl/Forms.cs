using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;

public class Forms : BaseEntity
{
    public string FormCode { get; set; } = string.Empty;
    public string FormName { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public string FormUrl { get; set; } = string.Empty;
    public string MenuIconClass { get; set; } = string.Empty;
    public bool ShowInMenu { get; set; } = true;
    public bool IsAddEdit { get; set; }
    public bool IsView { get; set; }
    public int DisplayIndex { get; set; }
}

