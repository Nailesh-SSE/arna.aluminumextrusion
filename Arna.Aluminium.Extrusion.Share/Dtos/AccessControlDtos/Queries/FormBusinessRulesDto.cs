namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class FormBusinessRulesDto
{
    public int Id { get; set; }
    public int FormId { get; set; }
    public string FormName { get; set; } = string.Empty;
    public string Rules { get; set; } = string.Empty;
    public string RulesCode { get; set; } = string.Empty;
    public bool RulesValue { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
