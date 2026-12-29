namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class UpdateFormBusinessRulesDto
{
    public int Id { get; set; }
    public int FormId { get; set; }
    public string Rules { get; set; } = string.Empty;
    public string RulesCode { get; set; } = string.Empty;
    public bool RulesValue { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public int? UpdatedBy { get; set; }
}
