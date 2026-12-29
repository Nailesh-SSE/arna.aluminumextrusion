using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface IMeltingChemicalCompositionService
{
    Task<List<MeltingChemicalCompositionRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<MeltingChemicalCompositionRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(MeltingChemicalCompositionRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, MeltingChemicalCompositionRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}