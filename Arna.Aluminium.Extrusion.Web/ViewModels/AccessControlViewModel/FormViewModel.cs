using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.AccessControlViewModel;

public class FormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Form Code is required")]
    public string FormCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Form Name is required")]
    public string FormName { get; set; } = string.Empty;

    public int? ParentId { get; set; }
    public int? ParentFormId { get => ParentId; set => ParentId = value; }
    public string? ParentFormName { get; set; }

    [Required(ErrorMessage = "Route URL is required")]
    public string FormUrl { get; set; } = string.Empty;
    public string RouteUrl { get => FormUrl; set => FormUrl = value; }

    [Required(ErrorMessage = "Icon is required")]
    public string MenuIconClass { get; set; } = "bi bi-app";
    public string Icon { get => MenuIconClass; set => MenuIconClass = value; }
    public bool ShowInMenu { get; set; } = true;
    public bool IsAddEdit { get; set; }
    public bool IsView { get; set; }

    [Required(ErrorMessage = "Display Order is required")]
    [Range(0, int.MaxValue, ErrorMessage = "Display Order must be 0 or greater")]
    public int DisplayIndex { get; set; } = 1;
    public int DisplayOrder { get => DisplayIndex; set => DisplayIndex = value; }
    public bool IsActive { get; set; } = true;
}
