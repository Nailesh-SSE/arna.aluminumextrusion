namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class CreateFormBusinessRulesDto
{
    public int FormId { get; set; }
    public string Rules { get; set; } = string.Empty;
    public string RulesCode { get; set; } = string.Empty;
    public bool RulesValue { get; set; } = true;
    public int CreatedBy { get; set; }
    public bool IsActive { get; set; } = true;
}
