using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class MaterialReservation : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int MaterialRequestItemId { get; set; }
    public int? RawMaterialLotId { get; set; }
    public int WarehouseId { get; set; }
    public decimal ReservedQuantity { get; set; }
    public decimal? ReservedWeightKg { get; set; }
    public int StatusId { get; set; }
}

