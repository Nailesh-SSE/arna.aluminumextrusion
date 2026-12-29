using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.AccessControlViewModel;

public class ConfigurationViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Config Key is required")]
    public string Configkey { get; set; } = string.Empty;
    public string ConfigKey { get => Configkey; set => Configkey = value; }

    public string ConfigName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Config Value is required")]
    public string ConfigValue { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public int? BranchId { get; set; }
    public string? BranchName { get; set; }
    public bool IsActive { get; set; } = true;
}
