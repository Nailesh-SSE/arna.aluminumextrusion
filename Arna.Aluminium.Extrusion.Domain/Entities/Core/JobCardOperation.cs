using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class JobCardOperation : BaseEntity
{
    public int JobCardId { get; set; }
    public int ProductionOperationId { get; set; }
    public int StatusId { get; set; }
}
