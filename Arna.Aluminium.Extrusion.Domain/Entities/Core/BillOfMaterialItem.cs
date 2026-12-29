using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class BillOfMaterialItem : BaseEntity
{
    public int BillOfMaterialId { get; set; }
    public int LineNo { get; set; }
    public int ComponentItemId { get; set; }
    public int? AlloyId { get; set; }
    public decimal QuantityPerBase { get; set; }
    public int UomId { get; set; }
    public decimal ScrapPercent { get; set; } = 0m;
    public int? IssueStageProcessId { get; set; }
    public bool IsRequired { get; set; } = true;
    public string? Remarks { get; set; }
}
