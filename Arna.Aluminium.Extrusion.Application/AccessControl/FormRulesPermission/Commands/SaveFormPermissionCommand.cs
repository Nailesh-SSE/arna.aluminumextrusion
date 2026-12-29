using AccessControlPermission = Arna.Aluminium.Extrusion.Domain.Entities.AccessControl.FormRulesPermission;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.FormRulesPermission.Commands;

public class SaveFormPermissionCommand : IRequest<Result>
{
    public SaveFormPermissionDto Dto { get; set; } = new();

    public SaveFormPermissionCommand() { }
    public SaveFormPermissionCommand(SaveFormPermissionDto dto) => Dto = dto;
}

public class SaveFormPermissionCommandHandler : IRequestHandler<SaveFormPermissionCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public SaveFormPermissionCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(SaveFormPermissionCommand request, CancellationToken cancellationToken)
    {
        var roleId = request.Dto.RoleId;
        var sessionId = request.Dto.SessionId > 0 ? request.Dto.SessionId : 1;

        var allForms = await _context.Forms.AsNoTracking().ToListAsync(cancellationToken);
        var allRules = await _context.FormBusinessRules.AsNoTracking().ToListAsync(cancellationToken);

        var existingPermissions = await _context.FormRulesPermission
            .Where(p => p.RoleId == roleId)
            .ToListAsync(cancellationToken);

        foreach (var formEntry in request.Dto.FormRules)
        {
            int formId = 0;
            if (int.TryParse(formEntry.Key, out int parsedFormId))
            {
                formId = parsedFormId;
            }
            else
            {
                var matchedForm = allForms.FirstOrDefault(f =>
                    string.Equals(f.FormName, formEntry.Key, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(f.FormCode, formEntry.Key, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(f.FormUrl, formEntry.Key, StringComparison.OrdinalIgnoreCase));
                if (matchedForm != null)
                    formId = matchedForm.Id;
            }

            if (formId <= 0) continue;

            foreach (var ruleEntry in formEntry.Value)
            {
                int ruleId = 0;
                if (int.TryParse(ruleEntry.Key, out int parsedRuleId))
                {
                    ruleId = parsedRuleId;
                }
                else
                {
                    var matchedRule = allRules.FirstOrDefault(r =>
                        r.FormId == formId &&
                        string.Equals(r.RulesCode, ruleEntry.Key, StringComparison.OrdinalIgnoreCase));
                    if (matchedRule != null)
                        ruleId = matchedRule.Id;
                }

                if (ruleId <= 0) continue;

                bool isAllowed = ruleEntry.Value;

                var existing = existingPermissions.FirstOrDefault(p => p.FormId == formId && p.FormRulesId == ruleId);
                if (existing != null)
                {
                    existing.IsAllowRules = isAllowed;
                    existing.IsActive = true;
                    existing.IsDelete = false;
                    existing.UpdatedBy = sessionId;
                    existing.UpdatedOn = DateTime.Now;
                }
                else
                {
                    _context.FormRulesPermission.Add(new AccessControlPermission
                    {
                        RoleId = roleId,
                        FormId = formId,
                        FormRulesId = ruleId,
                        IsAllowRules = isAllowed,
                        IsActive = true,
                        IsDelete = false,
                        CreatedBy = sessionId,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = sessionId,
                        UpdatedOn = DateTime.Now
                    });
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Permissions saved successfully.");
    }
}
