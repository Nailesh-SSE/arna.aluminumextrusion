using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface ITechnicalFeasibilityService
{
    Task<List<TechnicalFeasibilityReviewDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<TechnicalFeasibilityReviewDto?> GetByIdAsync(int id);
    Task<TechnicalFeasibilityReviewDto?> GetByOrderItemIdAsync(int salesOrderItemId);
    Task<int> CreateAsync(CreateTechnicalFeasibilityReviewDto model);
    Task<bool> UpdateAsync(UpdateTechnicalFeasibilityReviewDto model);
    Task<bool> DeleteAsync(int id);
}
