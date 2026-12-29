namespace Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

public class ChangePasswordDto
{
    public int UserId { get; set; }
    public string OldPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
