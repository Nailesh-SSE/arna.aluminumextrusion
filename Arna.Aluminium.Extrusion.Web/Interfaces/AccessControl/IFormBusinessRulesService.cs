using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;

public interface IFormBusinessRulesService
{
    Task<List<FormBusinessRulesDto>> GetAllAsync(int formId = 0);
    Task<FormBusinessRulesDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateFormBusinessRulesDto model);
    Task<bool> UpdateAsync(UpdateFormBusinessRulesDto model);
    Task<bool> DeleteAsync(int id);
}
