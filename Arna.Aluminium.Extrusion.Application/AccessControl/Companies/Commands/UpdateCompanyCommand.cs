using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Commands;

public record UpdateCompanyCommand(UpdateCompanyDto Dto) : IRequest<Result>;

public class UpdateCompanyCommandHandler : IRequestHandler<UpdateCompanyCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateCompanyCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var entity = await _context.Company
            .FirstOrDefaultAsync(h => h.Id == dto.Id && !h.IsDelete, cancellationToken);
        if (entity == null)
            return Result.Failure("Company not found.");

        var code = dto.CompanyCode.Trim().ToUpperInvariant();
        var name = dto.CompanyName.Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            return Result.Failure("Company code and name are required.");

        if (string.IsNullOrWhiteSpace(dto.Description) ||
            string.IsNullOrWhiteSpace(dto.City) ||
            string.IsNullOrWhiteSpace(dto.Country) ||
            string.IsNullOrWhiteSpace(dto.Pincode) ||
            string.IsNullOrWhiteSpace(dto.ContactPerson) ||
            string.IsNullOrWhiteSpace(dto.PhoneNo) ||
            string.IsNullOrWhiteSpace(dto.Email))
        {
            return Result.Failure("Description, City, Country, PinCode, Contact Person, Phone Number, and Email are required.");
        }

        bool codeExists = await _context.Company.AsNoTracking()
            .AnyAsync(h => !h.IsDelete && h.Id != dto.Id && h.CompanyCode == code, cancellationToken);
        if (codeExists)
            return Result.Failure($"Company code '{code}' already exists.");

        entity.CompanyCode = code;
        entity.CompanyName = name;
        entity.Description = dto.Description.Trim();
        entity.Address1 = dto.Address1?.Trim() ?? string.Empty;
        entity.Address2 = dto.Address2?.Trim() ?? string.Empty;
        entity.City = dto.City.Trim();
        entity.StateId = dto.StateId > 0 ? dto.StateId : null;
        entity.Country = dto.Country.Trim();
        entity.Pincode = dto.Pincode.Trim();
        entity.ContactPerson = dto.ContactPerson.Trim();
        entity.PhoneNo = dto.PhoneNo.Trim();
        entity.Email = dto.Email.Trim();
        entity.GSTNo = dto.GSTNo?.Trim() ?? string.Empty;
        entity.IsActive = dto.IsActive;
        entity.UpdatedBy = dto.UpdatedBy > 0 ? dto.UpdatedBy : 1;
        entity.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Company updated successfully.");
    }
}
