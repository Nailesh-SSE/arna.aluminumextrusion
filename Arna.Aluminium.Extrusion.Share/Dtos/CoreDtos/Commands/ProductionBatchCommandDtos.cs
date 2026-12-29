namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateProductionBatchDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOrderItemId { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public int? AlloyId { get; set; }
    public int? TargetTemperId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public int StatusId { get; set; }
    public int ItemId { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
}

public class UpdateProductionBatchDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ProductionOrderItemId { get; set; }
    public string BatchNo { get; set; } = string.Empty;
    public int? ProfileId { get; set; }
    public int? AlloyId { get; set; }
    public int? TargetTemperId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public int StatusId { get; set; }
    public int ItemId { get; set; }
    public decimal? RequiredLengthMm { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
}
