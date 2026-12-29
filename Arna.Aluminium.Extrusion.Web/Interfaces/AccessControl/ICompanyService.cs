using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.AccessControl;

public interface ICompanyService
{
    Task<List<CompanyDto>> GetAllAsync();
    Task<CompanyDto?> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(CreateCompanyDto dto);
    Task<Result> UpdateAsync(UpdateCompanyDto dto);
    Task<Result> DeleteAsync(int id);
}
