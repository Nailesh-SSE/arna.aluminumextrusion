namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class RoleRightsResponseDto
{
    public bool View { get; set; }
    public bool Add { get; set; }
    public bool Edit { get; set; }
    public bool Delete { get; set; }
    public bool EditWeight { get; set; }
    public bool ReadWeight { get; set; }
    public bool PrintPdf { get; set; }
    public bool PrintPrn { get; set; }
    public bool IsDisplayMachine { get; set; }
    public bool IsApprovalPermission { get; set; }
    public bool IsQualityCheckpoint { get; set; }
    public bool IsFirstVerification { get; set; }
    public bool IsSecondVerification { get; set; }
}
