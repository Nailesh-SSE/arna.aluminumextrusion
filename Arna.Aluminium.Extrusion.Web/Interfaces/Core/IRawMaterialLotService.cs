using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Web.Interfaces.Core;

public interface IRawMaterialLotService
{
    Task<List<RawMaterialLotDto>> GetAllAsync(int branchId = 0, int plantId = 0);
    Task<RawMaterialLotDto?> GetByIdAsync(int id);
}

