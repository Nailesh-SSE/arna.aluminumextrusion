using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.AccessControlViewModel;

public class FormBusinessRulesViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Form selection is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a form")]
    public int FormId { get; set; }

    public string FormName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Rule Description is required")]
    public string Rules { get; set; } = string.Empty;
    public string RuleName { get => Rules; set => Rules = value; }

    [Required(ErrorMessage = "Rule Code is required")]
    public string RulesCode { get; set; } = string.Empty;
    public string RuleCode { get => RulesCode; set => RulesCode = value; }

    public string Description { get; set; } = string.Empty;
    public bool RulesValue { get; set; } = true;
    public bool IsActive { get; set; } = true;
}
