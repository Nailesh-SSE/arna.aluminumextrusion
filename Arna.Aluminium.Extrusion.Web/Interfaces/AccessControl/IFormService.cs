using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;

public interface IFormService
{
    Task<List<FormDto>> GetFormsAsync();
    Task<List<FormDto>> GetMenuFormsByRoleAsync(int roleId, int branchId = 0);
    Task<FormDto?> GetFormByIdAsync(int id);
    Task<List<FormDto>> GetByParentIdAsync(int parentId);
    Task<FormDto?> CheckFormCodeAsync(string formCode);
    Task<int> CreateAsync(CreateFormsDto model);
    Task<bool> UpdateAsync(UpdateFormsDto model);
    Task<bool> DeleteAsync(int id);
}
