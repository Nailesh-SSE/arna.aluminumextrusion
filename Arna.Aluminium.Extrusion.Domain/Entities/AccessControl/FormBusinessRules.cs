using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;

public class FormBusinessRules : BaseEntity
{
    public int FormId { get; set; }
    public string Rules { get; set; } = string.Empty;
    public string RulesCode { get; set; } = string.Empty;
    public bool RulesValue { get; set; } = true;
}

