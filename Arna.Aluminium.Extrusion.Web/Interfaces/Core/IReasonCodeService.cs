using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IReasonCodeService
{
    Task<List<ReasonCodeDto>> GetAllAsync(int branchId = 0, int plantId = 0, string? reasonType = null);
    Task<ReasonCodeDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateReasonCodeDto model);
    Task<bool> UpdateAsync(UpdateReasonCodeDto model);
    Task<bool> DeleteAsync(int id);
}
