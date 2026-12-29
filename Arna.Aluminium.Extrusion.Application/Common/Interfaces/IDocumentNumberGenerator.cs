using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Common.Interfaces;

public interface IDocumentNumberGenerator
{
    /// <summary>
    /// Atomically allocates the next sequential document number for the given branch, plant, prefix, and optional period key (e.g. yyyyMM or yyyyMMdd).
    /// Returns formatted string such as PREFIX-202612-0001.
    /// </summary>
    Task<string> NextAsync(int branchId, int plantId, string prefix, string? periodKey = null, int padding = 4, CancellationToken cancellationToken = default);
}
