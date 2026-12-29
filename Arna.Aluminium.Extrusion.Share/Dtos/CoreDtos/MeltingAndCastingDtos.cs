namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class MeltingBatchDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string HeatNo { get; set; } = string.Empty;
    public int MachineId { get; set; }
    public int TargetAlloyId { get; set; }
    public decimal TotalInputWeight { get; set; }
    public decimal TotalOutputWeight { get; set; }
    public decimal RejectedWeight { get; set; }
    public int StatusId { get; set; }
    public string StatusCode { get; set; } = string.Empty;
}

public class CreateMeltingBatchDto
{
    public string HeatNo { get; set; } = string.Empty;
    public int MachineId { get; set; }
    public int TargetAlloyId { get; set; }
    public decimal TotalInputWeight { get; set; }
}

public class RecordMeltingChemistryDto
{
    public int MeltingBatchId { get; set; }
    public string SampleNo { get; set; } = string.Empty;
    public string ChemicalKey { get; set; } = string.Empty;
    public decimal ChemicalValue { get; set; }
    public int? UomId { get; set; }
    public decimal? LowerLimit { get; set; }
    public decimal? UpperLimit { get; set; }
}

public class CastingBatchDto
{
    public int Id { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public int MachineId { get; set; }
    public int AlloyId { get; set; }
    public int BilletCastMasterId { get; set; }
    public decimal? Weight { get; set; }
    public decimal? LossWeight { get; set; }
    public int? OutputLotId { get; set; }
    public int StatusId { get; set; }
}

public class CreateCastingBatchDto
{
    public int MachineId { get; set; }
    public int AlloyId { get; set; }
    public int BilletCastMasterId { get; set; }
    public int OutputUomId { get; set; }
    public int? WarehouseLocationId { get; set; }
    public List<HeatAllocationDto> HeatAllocations { get; set; } = new();
}

public class HeatAllocationDto
{
    public int MeltingBatchId { get; set; }
    public decimal Weight { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
}

public class CompleteCastingBatchDto
{
    public int CastingBatchId { get; set; }
    public decimal GoodWeight { get; set; }
    public decimal RejectedWeight { get; set; }
    public decimal LossWeight { get; set; }
    public int? RejectionReasonCodeId { get; set; }
    public int? BilletItemId { get; set; }
    public bool PostDirectlyToLot { get; set; } = true;
}

public class HomogenizationBatchDto
{
    public int Id { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public int FurnaceMachineProcessId { get; set; }
    public decimal TargetTemperature { get; set; }
    public int TargetSoakTimeMinutes { get; set; }
    public int StatusId { get; set; }
}

public class CompleteHomogenizationItemDto
{
    public int HomogenizationBatchItemId { get; set; }
    public int BilletItemId { get; set; }
    public decimal OutputWeight { get; set; }
    public decimal LossWeight { get; set; }
}
