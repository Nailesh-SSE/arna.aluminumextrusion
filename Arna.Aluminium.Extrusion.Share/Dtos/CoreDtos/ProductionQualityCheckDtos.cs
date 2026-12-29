using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class ProductionQualityCheckDto
{
    public int Id { get; set; }
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string CheckNo { get; set; } = string.Empty;
    public string CheckType { get; set; } = "FINISH_QA";
    public string SubjectType { get; set; } = "WIP"; // WIP | AGEING | FINISH | REWORK | DIE
    public int? QualityPlanCheckpointId { get; set; }
    public int? ProductionBatchId { get; set; }
    public int? ProductionOperationId { get; set; }
    public int? WIPBatchId { get; set; }
    public int? AgeingBatchItemId { get; set; }
    public int? SurfaceTreatmentOrderId { get; set; }
    public int? SurfaceTreatmentItemId { get; set; }
    public int? ReworkResultId { get; set; }
    public int? DieTrialId { get; set; }
    public decimal? InspectedQuantity { get; set; }
    public decimal? InspectedWeight { get; set; }
    public int? UomId { get; set; }
    public int? InspectorUserId { get; set; }
    public DateTime CheckDate { get; set; }
    public DateTime? InspectedDate { get; set; }
    public string? OverallResult { get; set; } // PASS | FAIL | HOLD | CONDITIONAL
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public string? Remarks { get; set; }
    public Guid? RequestKey { get; set; }
}

public class SaveProductionQualityCheckDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Subject Type is required.")]
    [StringLength(20, ErrorMessage = "Subject Type cannot exceed 20 characters.")]
    public string SubjectType { get; set; } = "WIP"; // WIP | AGEING | FINISH | REWORK | DIE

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

    [StringLength(1000, ErrorMessage = "Remarks cannot exceed 1000 characters.")]
    public string? Remarks { get; set; }

    public Guid RequestKey { get; set; } = Guid.NewGuid();
}

public class CompleteProductionQualityCheckDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Valid Quality Check Id is required.")]
    public int QualityCheckId { get; set; }

    [Required(ErrorMessage = "Overall result is required.")]
    [StringLength(20, ErrorMessage = "Overall result cannot exceed 20 characters.")]
    public string OverallResult { get; set; } = "PASS"; // PASS | FAIL | HOLD | CONDITIONAL

    [Range(0.0001, double.MaxValue, ErrorMessage = "Inspected quantity must be greater than zero.")]
    public decimal? InspectedQuantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Inspected weight cannot be negative.")]
    public decimal? InspectedWeight { get; set; }

    [StringLength(1000, ErrorMessage = "Remarks cannot exceed 1000 characters.")]
    public string? Remarks { get; set; }
}
