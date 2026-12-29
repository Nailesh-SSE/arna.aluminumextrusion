using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class ExtrusionRunItem : BaseEntity
{
    public int ExtrusionRunId { get; set; }
    public int BilletHeatingChargeItemId { get; set; }
    public int SequenceNo { get; set; }
    public decimal? InputWeight { get; set; }
    public decimal? OutputWeight { get; set; }
    public decimal? ButtScrapWeight { get; set; }
    public int StatusId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string? Remarks { get; set; }
}
