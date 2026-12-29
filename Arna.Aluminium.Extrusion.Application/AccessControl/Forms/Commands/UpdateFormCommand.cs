using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Commands;

public class UpdateFormCommand : IRequest<Result>
{
    public UpdateFormsDto Dto { get; set; } = new();

    public UpdateFormCommand() { }
    public UpdateFormCommand(UpdateFormsDto dto) => Dto = dto;
}

public class UpdateFormCommandHandler : IRequestHandler<UpdateFormCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateFormCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateFormCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Forms.FindAsync(new object[] { request.Dto.Id }, cancellationToken);
        if (entity == null || entity.IsDelete)
            return Result.Failure("Form not found.");

        var exists = await _context.Forms.AnyAsync(f => f.FormCode == request.Dto.FormCode && f.Id != request.Dto.Id && !f.IsDelete, cancellationToken);
        if (exists)
            return Result.Failure("Form with this Form Code already exists.");

        entity.FormCode = request.Dto.FormCode;
        entity.FormName = request.Dto.FormName;
        entity.ParentId = request.Dto.ParentId;
        entity.FormUrl = request.Dto.FormUrl ?? string.Empty;
        entity.MenuIconClass = request.Dto.MenuIconClass ?? string.Empty;
        entity.ShowInMenu = request.Dto.ShowInMenu;
        entity.IsAddEdit = request.Dto.IsAddEdit;
        entity.IsView = request.Dto.IsView;
        entity.DisplayIndex = request.Dto.DisplayIndex;
        entity.IsActive = request.Dto.IsActive;
        entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.Now;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Form updated successfully.");
    }
}
