using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Users.Commands;

public class UpdateUserPasswordCommand : IRequest<Result>
{
    public ChangePasswordDto Dto { get; set; } = new();

    public UpdateUserPasswordCommand() { }
    public UpdateUserPasswordCommand(ChangePasswordDto dto) => Dto = dto;
}

public class UpdateUserPasswordCommandHandler : IRequestHandler<UpdateUserPasswordCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserPasswordCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateUserPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users.FindAsync(new object[] { request.Dto.UserId }, cancellationToken);
        if (user == null || user.IsDelete)
            return Result.Failure("User not found.");

        if (user.Password != request.Dto.OldPassword)
            return Result.Failure("Incorrect current password.");

        user.Password = request.Dto.NewPassword;
        user.UpdatedBy = request.Dto.UserId;
        user.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Password updated successfully.");
    }
}
