namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class AgeingPlanDto
{
    public int Id { get; set; }
    public string PlanNo { get; set; } = string.Empty;
    public string AgeingType { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public int? TemperId { get; set; }
    public int? MachineProcessMappingId { get; set; }
    public decimal? TargetTemperature { get; set; }
    public int? SoakTimeMinutes { get; set; }
    public DateOnly PlanDate { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}

public class CreateAgeingPlanDto
{
    public string AgeingType { get; set; } = "ARTIFICIAL"; // NATURAL | ARTIFICIAL
    public int? ProfileId { get; set; }
    public int? TemperId { get; set; }
    public int? MachineProcessMappingId { get; set; }
    public decimal? TargetTemperature { get; set; }
    public int? SoakTimeMinutes { get; set; }
    public DateOnly PlanDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public decimal? RampRate { get; set; }
    public string? CoolingMethod { get; set; }
    public List<CreateAgeingPlanItemDto> Items { get; set; } = new();
}

public class CreateAgeingPlanItemDto
{
    public int SourceWIPBatchId { get; set; }
    public decimal PlannedQuantity { get; set; }
    public decimal PlannedWeight { get; set; }
    public int? TemperId { get; set; }
}

public class AgeingBatchDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public int AgeingPlanId { get; set; }
    public int? FurnaceId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal? TargetTemperature { get; set; }
    public decimal? ActualPeakTemperature { get; set; }
    public int? ActualSoakTimeMinutes { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}

public class CreateAgeingBatchDto
{
    public int AgeingPlanId { get; set; }
    public int? FurnaceId { get; set; }
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public DateTime? EndTime { get; set; }
    public decimal? TargetTemperature { get; set; }
    public int? TargetSoakTimeMinutes { get; set; }
    public List<CreateAgeingBatchItemDto> Items { get; set; } = new();
}

public class CreateAgeingBatchItemDto
{
    public int AgeingPlanItemId { get; set; }
    public decimal ChargeQuantity { get; set; }
    public decimal ChargeWeight { get; set; }
}

public class CompleteAgeingBatchDto
{
    public int AgeingBatchId { get; set; }
    public DateTime EndTime { get; set; } = DateTime.UtcNow;
    public decimal? ActualPeakTemperature { get; set; }
    public int? ActualSoakTimeMinutes { get; set; }
    public List<CompleteAgeingBatchItemDto> Items { get; set; } = new();
}

public class CompleteAgeingBatchItemDto
{
    public int AgeingBatchItemId { get; set; }
    public decimal OutputQuantity { get; set; }
    public decimal OutputWeight { get; set; }
    public decimal RejectedQuantity { get; set; }
    public decimal RejectedWeight { get; set; }
    public int? RejectionReasonCodeId { get; set; }
}

public class RecordAgeingTemperatureDto
{
    public int AgeingBatchId { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    public int ZoneNo { get; set; } = 1;
    public decimal Temperature { get; set; }
    public decimal? TargetTemperature { get; set; }
}
