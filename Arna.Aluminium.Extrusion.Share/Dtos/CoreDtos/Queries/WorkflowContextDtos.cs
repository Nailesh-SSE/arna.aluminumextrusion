using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class JobCardBilletContextDto
{
    public int JobCardId { get; set; }
    public string JobCardNo { get; set; } = string.Empty;
    public int ProductionOrderId { get; set; }
    public string ProductionOrderNo { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public string ProfileCode { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public int? AlloyId { get; set; }
    public string AlloyCode { get; set; } = string.Empty;
    public int? BilletItemId { get; set; }
    public string BilletItemCode { get; set; } = string.Empty;
    public string BilletItemName { get; set; } = string.Empty;
    public decimal? BilletDiameterMm { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public decimal PlannedQuantity { get; set; }
    public int? UomId { get; set; }
    public int? MaterialRequestId { get; set; }
    public int? SuggestedLotId { get; set; }
    public int? IssuedMaterialIssueId { get; set; }
    public string IssuedMaterialIssueNo { get; set; } = string.Empty;
    public bool HasRemainingUnheatedBillet { get; set; }
    public string PendingMaterialSummary { get; set; } = string.Empty;
}

public class HeatingContextDto
{
    public int MaterialIssueId { get; set; }
    public string IssueNo { get; set; } = string.Empty;
    public int? ProductionOrderId { get; set; }
    public string ProductionOrderNo { get; set; } = string.Empty;
    public string JobCardNo { get; set; } = string.Empty;
    public int? HeatingOperationId { get; set; }
    public List<HeatingIssueItemContextDto> Items { get; set; } = new();
}

public class HeatingIssueItemContextDto
{
    public int MaterialIssueItemId { get; set; }
    public int? RawMaterialLotId { get; set; }
    public string LotNumber { get; set; } = string.Empty;
    public string AlloyCode { get; set; } = string.Empty;
    public decimal? DiameterMm { get; set; }
    public decimal? CutLengthMm { get; set; }
    public decimal IssuedQuantity { get; set; }
    public decimal? IssuedWeightKg { get; set; }
    public decimal AlreadyAllocatedQuantity { get; set; }
    public decimal RemainingQuantity { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;
}

public class ExtrusionContextDto
{
    public int ProductionOperationId { get; set; }
    public int ProductionOrderId { get; set; }
    public string ProductionOrderNo { get; set; } = string.Empty;
    public string JobCardNo { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public string AlloyCode { get; set; } = string.Empty;
    public int? PressMachineId { get; set; }
    public int? DieId { get; set; }
    public decimal? PressBilletDiameter { get; set; }
    public decimal? BilletLengthMm { get; set; }
    public List<EligibleHeatingItemDto> HeatingItems { get; set; } = new();
}

public class EligibleHeatingItemDto
{
    public int BilletHeatingChargeItemId { get; set; }
    public int BilletHeatingChargeId { get; set; }
    public string ChargeNo { get; set; } = string.Empty;
    public string LotNumber { get; set; } = string.Empty;
    public decimal HeatedQuantity { get; set; }
    public decimal AlreadyExtrudedWeight { get; set; }
    public decimal RemainingQuantity { get; set; }
}

public class CoolingContextDto
{
    public int ExtrusionRunId { get; set; }
    public string RunNo { get; set; } = string.Empty;
    public int? CoolingOperationId { get; set; }
    public string JobCardNo { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public string AlloyCode { get; set; } = string.Empty;
    public decimal? PressExitTemperature { get; set; }
    public decimal TotalExtrudedWeight { get; set; }
    public decimal RejectedWeight { get; set; }
    public decimal AlreadyCooledWeight { get; set; }
    public decimal RemainingWeight { get; set; }
    public List<EligibleExtrusionItemDto> Items { get; set; } = new();
}

public class EligibleExtrusionItemDto
{
    public int ExtrusionRunItemId { get; set; }
    public int SequenceNo { get; set; }
    public decimal OutputWeight { get; set; }
}

public class StretchingContextDto
{
    public int ExtrusionRunId { get; set; }
    public string RunNo { get; set; } = string.Empty;
    public int? StretchingOperationId { get; set; }
    public string CoolingLogSummary { get; set; } = string.Empty;
    public string JobCardNo { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public string AlloyCode { get; set; } = string.Empty;
    public decimal TotalCooledWeight { get; set; }
    public decimal RejectedWeight { get; set; }
    public decimal AlreadyStretchedWeight { get; set; }
    public decimal RemainingWeight { get; set; }
}

public class CuttingContextDto
{
    public int ProductionOperationId { get; set; }
    public int ProductionOrderId { get; set; }
    public string JobCardNo { get; set; } = string.Empty;
    public string StretchingLogSummary { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public string AlloyCode { get; set; } = string.Empty;
    public decimal? RequiredLengthMm { get; set; }
    public List<EligibleCuttingBatchDto> Batches { get; set; } = new();
}

public class EligibleCuttingBatchDto
{
    public int ProductionBatchId { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public decimal TotalBatchWeight { get; set; }
    public decimal AlreadyCutWeight { get; set; }
    public decimal RejectedWeight { get; set; }
    public decimal RemainingWeight { get; set; }
}

public class OutputRejectionContextDto
{
    public int ProductionOperationId { get; set; }
    public int ProductionBatchId { get; set; }
    public string CuttingLogSummary { get; set; } = string.Empty;
    public string JobCardNo { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
    public string AlloyCode { get; set; } = string.Empty;
    public int? UomId { get; set; }
    public decimal TotalCutPieces { get; set; }
    public decimal TotalCutWeight { get; set; }
    public decimal AlreadyOutputPieces { get; set; }
    public decimal AlreadyRejectedPieces { get; set; }
    public decimal RemainingPieces { get; set; }
    public decimal AlreadyOutputWeight { get; set; }
    public decimal AlreadyRejectedWeight { get; set; }
    public decimal RemainingWeight { get; set; }
}
