using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core.MeltingAndCasting;

public interface ICastingChemicalCompositionService
{
    Task<List<CastingChemicalCompositionRecordDto>> GetAllAsync(int companyId = 0, int branchId = 0, int plantId = 0);
    Task<Result<CastingChemicalCompositionRecordDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CastingChemicalCompositionRecordDto dto);
    Task<Result<int>> UpdateAsync(int id, CastingChemicalCompositionRecordDto dto);
    Task<Result<int>> DeleteAsync(int id);
}