using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Supplier.Queries;

public record GetAllSuppliersQuery(int BranchId = 0) : IRequest<List<SupplierDto>>;

public class GetAllSuppliersQueryHandler : IRequestHandler<GetAllSuppliersQuery, List<SupplierDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAllSuppliersQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<List<SupplierDto>> Handle(GetAllSuppliersQuery request, CancellationToken cancellationToken)
    {
        var query = from s in _context.Supplier.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on s.BranchId equals c.Id into cGroup
                    from c in cGroup.DefaultIfEmpty()
                    where !s.IsDelete && s.IsActive
                          && (request.BranchId <= 0 || s.BranchId == request.BranchId)
                    orderby s.SupplierName
                    select new SupplierDto
                    {
                        Id = s.Id,
                        BranchId = s.BranchId,
                        BranchName = c != null ? c.Name : string.Empty,
                        SupplierCode = s.SupplierCode,
                        SupplierName = s.SupplierName,
                        ContactPerson = s.ContactPerson,
                        Email = s.Email,
                        Phone = s.Phone,
                        Address = s.Address,
                        GstNumber = s.GstNumber,
                        PanNumber = s.PanNumber,
                        PaymentTerms = s.PaymentTerms,
                        Remarks = s.Remarks,
                        IsActive = s.IsActive,
                        CreatedOn = s.CreatedOn
                    };

        return await query.ToListAsync(cancellationToken);
    }
}

