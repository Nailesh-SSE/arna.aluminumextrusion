using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class WIPTransfer : BaseEntity
{
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string TransferNo { get; set; } = string.Empty;
    public int SourceWIPBatchId { get; set; }
    public int FromProductionOperationId { get; set; }
    public int ToProductionOperationId { get; set; }
    public int? FromLocationId { get; set; }
    public int? ToLocationId { get; set; }
    public decimal TransferQuantity { get; set; }
    public int UomId { get; set; }
    public decimal TransferWeight { get; set; }
    public DateTime? TransferDateTime { get; set; }
    public int? TransferredByUserId { get; set; }
    public int StatusId { get; set; }
    public int? ReasonCodeId { get; set; }
    public Guid RequestKey { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
