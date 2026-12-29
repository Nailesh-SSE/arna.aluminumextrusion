using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Queries;

public record CheckUserByNameQuery(string UserName) : IRequest<UserDto?>;

public class CheckUserByNameQueryHandler : IRequestHandler<CheckUserByNameQuery, UserDto?>
{
    private readonly IApplicationDbContext _context;

    public CheckUserByNameQueryHandler(IApplicationDbContext context) => _context = context;

    public async Task<UserDto?> Handle(CheckUserByNameQuery request, CancellationToken cancellationToken)
    {
        var u = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserName == request.UserName && !x.IsDelete && x.IsActive, cancellationToken);
        if (u == null) return null;

        return new UserDto
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            UserName = u.UserName,
            EmailId = u.EmailId,
            ContactNo = u.ContactNo,
            IsLoginAllowed = u.IsLoginAllowed,
            IsActive = u.IsActive
        };
    }
}
