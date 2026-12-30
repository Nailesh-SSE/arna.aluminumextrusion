using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ProfileMaster : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int ItemId { get; set; }
    public string ProfileCode { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public string? DrawingNumber { get; set; }
    public string? DrawingImage { get; set; }
    public int AlloyId { get; set; }
    public int? TemperId { get; set; }
    public decimal? NominalWeightPerMeterKg { get; set; }
    public decimal? StandardLengthMm { get; set; }
    public bool IsCustomProfile { get; set; } = false;
}
