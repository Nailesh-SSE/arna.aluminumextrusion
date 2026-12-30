using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class DocumentSequence
{
    public int Id { get; set; }
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }

    [Required]
    [MaxLength(20)]
    public string Prefix { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string PeriodKey { get; set; } = string.Empty;

    public int LastNumber { get; set; }

    [Timestamp]
    public byte[]? RowVersion { get; set; }
}
