using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ProductionQualityCheckRecordDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }

    [Required(ErrorMessage = "Check No is required.")]
    [StringLength(50, ErrorMessage = "Check No cannot exceed 50 characters.")]
    public string CheckNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Subject Type is required.")]
    [StringLength(20, ErrorMessage = "Subject Type cannot exceed 20 characters.")]
    public string SubjectType { get; set; } = "WIP";

    public int? QualityPlanCheckpointId { get; set; }
    public int? ProductionBatchId { get; set; }
    public int? ProductionOperationId { get; set; }
    public int? WIPBatchId { get; set; }
    public int? AgeingBatchItemId { get; set; }
    public int? SurfaceTreatmentOrderId { get; set; }
    public int? SurfaceTreatmentItemId { get; set; }
    public int? ReworkResultId { get; set; }
    public int? DieTrialId { get; set; }

    [Range(0.0001, double.MaxValue, ErrorMessage = "Inspected quantity must be greater than zero.")]
    public decimal? InspectedQuantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Inspected weight cannot be negative.")]
    public decimal? InspectedWeight { get; set; }

    public int? UomId { get; set; }
    public int? InspectorUserId { get; set; }
    public DateTime CheckDate { get; set; } = DateTime.UtcNow;
    public DateTime? InspectedDate { get; set; }

    [StringLength(20, ErrorMessage = "Overall result cannot exceed 20 characters.")]
    public string? OverallResult { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Status is required.")]
    public int StatusId { get; set; }

    public bool IsConditionalApproval { get; set; }

    [StringLength(1000, ErrorMessage = "Remarks cannot exceed 1000 characters.")]
    public string? Remarks { get; set; }

    public Guid RequestKey { get; set; } = Guid.NewGuid();
    public byte[]? RowVersion { get; set; }
    public bool IsActive { get; set; } = true;
}
