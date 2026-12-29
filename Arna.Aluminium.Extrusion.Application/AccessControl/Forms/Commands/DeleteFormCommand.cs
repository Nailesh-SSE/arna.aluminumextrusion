using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Commands;

public class DeleteFormCommand : IRequest<Result>
{
    public int Id { get; set; }
    public int DeletedBy { get; set; } = 1;

    public DeleteFormCommand() { }
    public DeleteFormCommand(int id, int deletedBy = 1)
    {
        Id = id;
        DeletedBy = deletedBy;
    }
}

public class DeleteFormCommandHandler : IRequestHandler<DeleteFormCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public DeleteFormCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(DeleteFormCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Forms.FindAsync(new object[] { request.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("Form not found.");

        var hasChildren = await _context.Forms.AnyAsync(f => f.ParentId == request.Id && !f.IsDelete, cancellationToken);
        if (hasChildren)
            return Result.Failure("Cannot delete a form that has sub-forms. Please delete or reassign sub-forms first.");

        entity.IsDelete = true;
        entity.IsActive = false;
        entity.UpdatedBy = request.DeletedBy > 0 ? request.DeletedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Form deleted successfully.");
    }
}
