using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IPackingVerificationService
{
    Task<List<PackingVerificationRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<PackingVerificationRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(PackingVerificationRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, PackingVerificationRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}