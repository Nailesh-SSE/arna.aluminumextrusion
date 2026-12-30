using Arna.Aluminium.Extrusion.Domain.Entities.Common;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class MachineProcessMapping : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int MachineId { get; set; }
    public int ProcessId { get; set; }
    public bool IsDefaultProcess { get; set; } = false;
}
