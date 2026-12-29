using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.Supplier.Queries;

public record GetSupplierByIdQuery(int Id) : IRequest<SupplierDto?>;

public class GetSupplierByIdQueryHandler : IRequestHandler<GetSupplierByIdQuery, SupplierDto?>
{
    private readonly IApplicationDbContext _context;

    public GetSupplierByIdQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<SupplierDto?> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
    {
        var query = from s in _context.Supplier.AsNoTracking()
                    join c in _context.Branch.AsNoTracking() on s.BranchId equals c.Id into cGroup
                    from c in cGroup.DefaultIfEmpty()
                    where s.Id == request.Id && !s.IsDelete && s.IsActive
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

        return await query.FirstOrDefaultAsync(cancellationToken);
    }
}

