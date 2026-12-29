using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.PackingAndFinishedGoods;

public interface IBarcodeLabelService
{
    Task<List<BarcodeLabelRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<BarcodeLabelRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(BarcodeLabelRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, BarcodeLabelRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}