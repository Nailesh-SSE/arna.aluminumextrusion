namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class PackingOrderRecordDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string PackingOrderNo { get; set; } = string.Empty;
    public int? SalesOrderId { get; set; }
    public int ProductionOrderId { get; set; }
    public int StatusId { get; set; }
    public DateOnly? PlannedDate { get; set; }
    public Guid RequestKey { get; set; }
    public bool IsActive { get; set; } = true;
}