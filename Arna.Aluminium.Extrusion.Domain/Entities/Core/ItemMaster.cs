using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ItemMaster : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int UomId { get; set; }
    public int? CategoryId { get; set; }
    public string ItemType { get; set; } = "RAW_MATERIAL";
    public bool IsLotTracked { get; set; } = false;
}
