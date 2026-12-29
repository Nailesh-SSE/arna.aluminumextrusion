namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class BatchGenealogyRecordDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int ParentBatchId { get; set; }
    public int ChildBatchId { get; set; }
    public string GenealogyType { get; set; } = string.Empty;
    public int ProductionOperationId { get; set; }
    public decimal Quantity { get; set; }
    public int UomId { get; set; }
    public decimal Weight { get; set; }
    public DateTime TransactionDateTime { get; set; }
    public int PerformedByUserId { get; set; }
    public Guid EventKey { get; set; }
    public bool IsActive { get; set; } = true;
}