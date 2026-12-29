using AccessControlForms = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.Forms;
using AccessControlRules = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.FormBusinessRules;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Forms.Commands;

public class CreateFormCommand : IRequest<Result<int>>
{
    public CreateFormsDto Dto { get; set; } = new();

    public CreateFormCommand() { }
    public CreateFormCommand(CreateFormsDto dto) => Dto = dto;
}

public class CreateFormCommandHandler : IRequestHandler<CreateFormCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateFormCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateFormCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.Forms.AnyAsync(f => f.FormCode == request.Dto.FormCode && !f.IsDelete, cancellationToken);
        if (exists)
            return Result<int>.Failure("Form with this Form Code already exists.");

        var entity = new AccessControlForms
        {
            FormCode = request.Dto.FormCode,
            FormName = request.Dto.FormName,
            ParentId = request.Dto.ParentId,
            FormUrl = request.Dto.FormUrl ?? string.Empty,
            MenuIconClass = request.Dto.MenuIconClass ?? string.Empty,
            ShowInMenu = request.Dto.ShowInMenu,
            IsAddEdit = request.Dto.IsAddEdit,
            IsView = request.Dto.IsView,
            DisplayIndex = request.Dto.DisplayIndex,
            IsActive = request.Dto.IsActive,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        _context.Forms.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        // Also add standard business rules for this form if not already existing
        var standardRules = new[] { "VIEW", "ADD", "EDIT", "DELETE", "SHOWINMENU" };
        foreach (var ruleCode in standardRules)
        {
            _context.FormBusinessRules.Add(new AccessControlRules
            {
                FormId = entity.Id,
                Rules = $"{ruleCode} {entity.FormName}",
                RulesCode = ruleCode,
                RulesValue = true,
                IsActive = true,
                CreatedBy = 1,
                CreatedOn = DateTime.Now,
                UpdatedBy = 1,
                UpdatedOn = DateTime.Now
            });
        }
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(entity.Id, "Form created successfully.");
    }
}
