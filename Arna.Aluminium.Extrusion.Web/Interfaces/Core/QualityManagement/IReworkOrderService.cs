using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.QualityManagement;

public interface IReworkOrderService
{
    Task<List<ReworkOrderRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<ReworkOrderRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(ReworkOrderRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, ReworkOrderRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}