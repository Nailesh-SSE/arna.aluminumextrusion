namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class QualityParameterMasterDto
{
    public int Id { get; set; }
    public string ParameterCode { get; set; } = string.Empty;
    public string ParameterName { get; set; } = string.Empty;
    public string ParameterType { get; set; } = "NUMERIC";
    public int? DefaultUomId { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CreateQualityParameterDto
{
    public string ParameterCode { get; set; } = string.Empty;
    public string ParameterName { get; set; } = string.Empty;
    public string ParameterType { get; set; } = "NUMERIC";
    public int? DefaultUomId { get; set; }
    public string? Description { get; set; }
}

public class QualityPlanDto
{
    public int Id { get; set; }
    public string QualityPlanCode { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public int? CustomerId { get; set; }
    public int VersionNo { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
}

public class CreateQualityPlanDto
{
    public string QualityPlanCode { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public int? CustomerId { get; set; }
    public int VersionNo { get; set; } = 1;
    public DateOnly EffectiveFrom { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateOnly? EffectiveTo { get; set; }
    public bool ActivateImmediately { get; set; } = false;
}

public class QualityReleaseDto
{
    public int Id { get; set; }
    public string ReleaseNo { get; set; } = string.Empty;
    public int QualityCheckId { get; set; }
    public int ProductionBatchId { get; set; }
    public int WIPBatchId { get; set; }
    public decimal ReleasedQuantity { get; set; }
    public decimal ReleasedWeight { get; set; }
    public int UomId { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int StatusId { get; set; }
}

public class NonConformanceDto
{
    public int Id { get; set; }
    public string NCRNo { get; set; } = string.Empty;
    public int? ProductionBatchId { get; set; }
    public int? WIPBatchId { get; set; }
    public int? QualityCheckId { get; set; }
    public int ReasonCodeId { get; set; }
    public string Severity { get; set; } = string.Empty;
    public string? Disposition { get; set; }
    public decimal? AffectedQuantity { get; set; }
    public decimal? AffectedWeight { get; set; }
    public int StatusId { get; set; }
}

public class ReworkOrderDto
{
    public int Id { get; set; }
    public string ReworkNo { get; set; } = string.Empty;
    public int NonConformanceId { get; set; }
    public int ProductionBatchId { get; set; }
    public int SourceWIPBatchId { get; set; }
    public int ReworkProcessId { get; set; }
    public decimal PlannedQuantity { get; set; }
    public decimal PlannedWeight { get; set; }
    public int StatusId { get; set; }
}

public class CreateQualityReleaseSplitDto
{
    public int QualityCheckId { get; set; }
    public int WIPBatchId { get; set; }
    public decimal ApprovedQuantity { get; set; }
    public decimal ApprovedWeight { get; set; }
    public decimal HeldQuantity { get; set; }
    public decimal HeldWeight { get; set; }
    public decimal FailedQuantity { get; set; }
    public decimal FailedWeight { get; set; }
    public int? FailReasonCodeId { get; set; }
    public string FailSeverity { get; set; } = "MAJOR";
}

public class CreateReworkOrderDto
{
    public int NonConformanceId { get; set; }
    public int SourceWIPBatchId { get; set; }
    public int ReworkProcessId { get; set; }
    public decimal PlannedQuantity { get; set; }
    public decimal PlannedWeight { get; set; }
}

public class CompleteReworkOrderDto
{
    public int ReworkOrderId { get; set; }
    public decimal GoodQuantity { get; set; }
    public decimal GoodWeight { get; set; }
    public decimal RejectedQuantity { get; set; }
    public decimal RejectedWeight { get; set; }
    public int? RejectionReasonCodeId { get; set; }
}
