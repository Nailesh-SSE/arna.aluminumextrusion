using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IInwardReturnService
{
    Task<List<InwardReturnDto>> GetAllAsync(int branchId = 0, int plantId = 0, string? returnType = null, string? statusCode = null);
    Task<InwardReturnDto?> GetByIdAsync(int id);
    Task<Result<InwardReturnDto>> CreateAsync(CreateInwardReturnDto model);
    Task<Result> ApproveAsync(ApproveInwardReturnDto model);
    Task<Result> DispatchAsync(DispatchInwardReturnDto model);
    Task<Result> MarkReplacedAsync(MarkInwardReturnReplacedDto model);
    Task<Result> CancelAsync(CancelInwardReturnDto model);
}

