using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IQualityCheckService
{
    Task<List<QualityCheckDto>> GetAllAsync(int branchId = 0, int plantId = 0, string? checkType = null, string? statusCode = null);
    Task<QualityCheckDto?> GetByIdAsync(int id);
    Task<Result> SaveDraftAsync(SaveQualityCheckDraftDto model);
    Task<Result> ReleaseLinesAsync(ReleaseQualityLinesDto model);
    Task<Result<QualityCheckDto>> CompleteAsync(CompleteQualityCheckDto model);
}

