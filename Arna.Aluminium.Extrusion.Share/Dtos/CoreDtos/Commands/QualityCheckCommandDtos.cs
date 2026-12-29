using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class QualityCheckParameterInputDto
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Parameter name is required.")]
    [StringLength(120, MinimumLength = 1, ErrorMessage = "Parameter name cannot exceed 120 characters.")]
    public string ParameterName { get; set; } = string.Empty;

    [StringLength(120)]
    public string? ExpectedSpec { get; set; }

    [StringLength(120)]
    public string? MeasuredValue { get; set; }

    public bool IsPassed { get; set; } = true;

    [StringLength(300)]
    public string? Remarks { get; set; }
}

public class QualityCheckItemInspectionDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Invalid quality check item.")]
    public int QualityCheckItemId { get; set; }

    [Range(0, 10000000.0, ErrorMessage = "Sampled quantity cannot be negative.")]
    public decimal SampledQuantity { get; set; }

    [Range(0, 10000000.0, ErrorMessage = "Accepted quantity cannot be negative.")]
    public decimal AcceptedQuantity { get; set; }

    [Range(0, 10000000.0, ErrorMessage = "Rejected quantity cannot be negative.")]
    public decimal RejectedQuantity { get; set; }

    [Range(0, 10000000.0, ErrorMessage = "Accepted weight cannot be negative.")]
    public decimal? AcceptedWeightKg { get; set; }

    [Range(0, 10000000.0, ErrorMessage = "Rejected weight cannot be negative.")]
    public decimal? RejectedWeightKg { get; set; }

    public int? ReasonCodeId { get; set; }

    [StringLength(40)]
    public string Disposition { get; set; } = "PENDING";

    [StringLength(500)]
    public string? Remarks { get; set; }

    public List<QualityCheckParameterInputDto> Parameters { get; set; } = new();
}

public class SaveQualityCheckDraftDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Invalid quality check identifier.")]
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Branch is required.")]
    public int BranchId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Plant is required.")]
    public int PlantId { get; set; }

    public int? InspectorUserId { get; set; }
    public DateTime? InspectedDate { get; set; }
    public bool IsConditionalApproval { get; set; }

    [StringLength(100)]
    public string? CertificateNo { get; set; }

    public string? AttachmentData { get; set; }

    [StringLength(500)]
    public string? Remarks { get; set; }

    public int UpdatedBy { get; set; } = 1;
    public List<QualityCheckItemInspectionDto> Items { get; set; } = new();
}

public class CompleteQualityCheckDto : SaveQualityCheckDraftDto
{
    public bool AutoReleaseAcceptedToStock { get; set; } = true;
    public bool AutoCreateReturnForRejected { get; set; } = true;
}

public class ReleaseQualityLinesDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Invalid quality check identifier.")]
    public int QualityCheckId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Branch is required.")]
    public int BranchId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Plant is required.")]
    public int PlantId { get; set; }

    public List<int> QualityCheckItemIds { get; set; } = new();
    public int ReleasedByUserId { get; set; } = 1;
}
