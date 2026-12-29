using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Configuration.Commands;

public class DeleteConfigurationCommand : IRequest<Result>
{
    public int Id { get; set; }
    public int DeletedBy { get; set; } = 1;

    public DeleteConfigurationCommand() { }
    public DeleteConfigurationCommand(int id, int deletedBy = 1)
    {
        Id = id;
        DeletedBy = deletedBy;
    }
}

public class DeleteConfigurationCommandHandler : IRequestHandler<DeleteConfigurationCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteConfigurationCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteConfigurationCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Configuration.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("Configuration not found.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Configuration deleted successfully.");
    }
}
