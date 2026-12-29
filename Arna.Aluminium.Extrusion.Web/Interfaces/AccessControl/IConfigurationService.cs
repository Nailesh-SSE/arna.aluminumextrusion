using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;

public interface IConfigurationService
{
    Task<List<ConfigurationDto>> GetConfigurationsAsync(int? branchId = null);
    Task<ConfigurationDto?> GetConfigurationByIdAsync(int id);
    Task<List<ConfigurationDto>> GetByKeyNameAsync(string configKey, string configName, int? branchId = null);
    Task<bool> CheckDuplicateAsync(int id, int? branchId, string configKey, string configValue);
    Task<string[]> SearchKeysAsync(string search);
    Task<string[]> SearchNamesAsync(string search);
    Task<int> CreateAsync(CreateConfigurationDto model);
    Task<bool> UpdateAsync(UpdateConfigurationDto model);
    Task<bool> DeleteAsync(int id);
}
