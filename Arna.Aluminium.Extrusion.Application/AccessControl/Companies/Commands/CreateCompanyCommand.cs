using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.AccessControl;
using Arna.Aluminium.Extrusion.Share.Dtos.AccessControlDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Arna.Aluminium.Extrusion.Application.AccessControl.Companies.Commands;

public record CreateCompanyCommand(CreateCompanyDto Dto) : IRequest<Result<int>>;

public class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateCompanyCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var code = dto.CompanyCode.Trim().ToUpperInvariant();
        var name = dto.CompanyName.Trim();

        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            return Result<int>.Failure("Company code and name are required.");

        if (string.IsNullOrWhiteSpace(dto.Description) ||
            string.IsNullOrWhiteSpace(dto.City) ||
            string.IsNullOrWhiteSpace(dto.Country) ||
            string.IsNullOrWhiteSpace(dto.Pincode) ||
            string.IsNullOrWhiteSpace(dto.ContactPerson) ||
            string.IsNullOrWhiteSpace(dto.PhoneNo) ||
            string.IsNullOrWhiteSpace(dto.Email))
        {
            return Result<int>.Failure("Description, City, Country, PinCode, Contact Person, Phone Number, and Email are required.");
        }

        bool codeExists = await _context.Company.AsNoTracking()
            .AnyAsync(h => !h.IsDelete && h.CompanyCode == code, cancellationToken);
        if (codeExists)
            return Result<int>.Failure($"Company code '{code}' already exists.");

        var entity = new Company
        {
            CompanyCode = code,
            CompanyName = name,
            Description = dto.Description.Trim(),
            Address1 = dto.Address1?.Trim() ?? string.Empty,
            Address2 = dto.Address2?.Trim() ?? string.Empty,
            City = dto.City.Trim(),
            StateId = dto.StateId > 0 ? dto.StateId : null,
            Country = dto.Country.Trim(),
            Pincode = dto.Pincode.Trim(),
            ContactPerson = dto.ContactPerson.Trim(),
            PhoneNo = dto.PhoneNo.Trim(),
            Email = dto.Email.Trim(),
            GSTNo = dto.GSTNo?.Trim() ?? string.Empty,
            IsActive = dto.IsActive,
            IsDelete = false,
            CreatedBy = dto.CreatedBy > 0 ? dto.CreatedBy : 1,
            CreatedOn = DateTime.UtcNow,
            UpdatedBy = dto.CreatedBy > 0 ? dto.CreatedBy : 1,
            UpdatedOn = DateTime.UtcNow
        };

        await _context.Company.AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(entity.Id, "Company created successfully.");
    }
}
