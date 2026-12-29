using Arna.Aluminium.Extrusion.Domain.Entities.Core;
using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Arna.Aluminium.Extrusion.Share.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Arna.Aluminium.Extrusion.Application.Core.ProfileMaster.Commands;

public class CreateProfileMasterCommand : IRequest<Result<int>>
{
    public CreateProfileMasterDto Dto { get; set; } = new();

    public CreateProfileMasterCommand() { }
    public CreateProfileMasterCommand(CreateProfileMasterDto dto) => Dto = dto;
}

public class CreateProfileMasterCommandHandler : IRequestHandler<CreateProfileMasterCommand, Result<int>>
{
    private readonly IApplicationDbContext _context;

    public CreateProfileMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result<int>> Handle(CreateProfileMasterCommand request, CancellationToken cancellationToken)
    {
        var branch = await _context.Branch.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Dto.BranchId && !c.IsDelete, cancellationToken);
        if (branch == null)
            return Result<int>.Failure("Selected branch does not exist.");

        var item = await _context.ItemMaster.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == request.Dto.ItemId && !i.IsDelete, cancellationToken);
        if (item == null || item.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected item does not belong to the selected branch.");
        if (item.ItemType != "PROFILE")
            return Result<int>.Failure("Selected item must have ItemType = 'PROFILE'.");

        var alloy = await _context.Alloy.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == request.Dto.AlloyId && !a.IsDelete, cancellationToken);
        if (alloy == null || alloy.BranchId != request.Dto.BranchId)
            return Result<int>.Failure("Selected alloy does not belong to the selected branch.");

        if (request.Dto.TemperId.HasValue && request.Dto.TemperId.Value > 0)
        {
            var temper = await _context.Temper.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == request.Dto.TemperId.Value && !t.IsDelete, cancellationToken);
            if (temper == null || temper.BranchId != request.Dto.BranchId)
                return Result<int>.Failure("Selected temper does not belong to the selected branch.");
        }

        if (request.Dto.NominalWeightPerMeterKg.HasValue && request.Dto.NominalWeightPerMeterKg.Value < 0)
            return Result<int>.Failure("Nominal weight per meter cannot be negative.");

        if (request.Dto.StandardLengthMm.HasValue && request.Dto.StandardLengthMm.Value <= 0)
            return Result<int>.Failure("Standard length must be greater than zero.");

        var exists = await _context.ProfileMaster
            .AnyAsync(p => p.BranchId == request.Dto.BranchId &&
                           p.ProfileCode.ToLower() == request.Dto.ProfileCode.Trim().ToLower() &&
                           !p.IsDelete, cancellationToken);

        if (exists)
            return Result<int>.Failure("A profile with this code already exists for the branch.");

        // Validate Dimensions
        if (request.Dto.Dimensions != null && request.Dto.Dimensions.Any())
        {
            var duplicateDimCodes = request.Dto.Dimensions
                .GroupBy(d => d.DimensionCode.Trim().ToLower())
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateDimCodes.Any())
                return Result<int>.Failure($"Duplicate dimension code '{duplicateDimCodes.First()}' found. Dimension codes must be unique per profile.");

            foreach (var dim in request.Dto.Dimensions)
            {
                if (dim.NominalValue <= 0)
                    return Result<int>.Failure($"Nominal value for dimension '{dim.DimensionCode}' must be greater than zero.");

                if (dim.InspectionOrder <= 0)
                    return Result<int>.Failure($"Inspection order for dimension '{dim.DimensionCode}' must be greater than zero.");

                if (dim.Tolerance != null)
                {
                    if (dim.Tolerance.LowerTolerance.HasValue && dim.Tolerance.LowerTolerance.Value > 0)
                        return Result<int>.Failure($"Lower tolerance for dimension '{dim.DimensionCode}' must be less than or equal to 0.");

                    if (dim.Tolerance.UpperTolerance.HasValue && dim.Tolerance.UpperTolerance.Value < 0)
                        return Result<int>.Failure($"Upper tolerance for dimension '{dim.DimensionCode}' must be greater than or equal to 0.");

                    if (dim.Tolerance.LowerTolerance.HasValue && dim.Tolerance.UpperTolerance.HasValue &&
                        dim.Tolerance.LowerTolerance.Value > dim.Tolerance.UpperTolerance.Value)
                        return Result<int>.Failure($"Lower tolerance cannot exceed upper tolerance for dimension '{dim.DimensionCode}'.");
                }
            }
        }

        // Validate Plant Mappings
        if (request.Dto.PlantMappings != null && request.Dto.PlantMappings.Any())
        {
            var duplicatePlants = request.Dto.PlantMappings
                .GroupBy(p => p.PlantId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicatePlants.Any())
                return Result<int>.Failure("Duplicate plant mappings submitted. Each plant can only be mapped once per profile.");

            var plantIds = request.Dto.PlantMappings.Select(p => p.PlantId).Distinct().ToList();
            var validPlants = await _context.Plant.AsNoTracking()
                .Where(p => plantIds.Contains(p.Id) && p.BranchId == request.Dto.BranchId && !p.IsDelete)
                .Select(p => p.Id)
                .ToListAsync(cancellationToken);

            if (validPlants.Count != plantIds.Count)
                return Result<int>.Failure("One or more selected plants do not belong to the selected branch.");
        }

        var entity = new Domain.Entities.Core.ProfileMaster
        {
            BranchId = request.Dto.BranchId,
            ItemId = request.Dto.ItemId,
            ProfileCode = request.Dto.ProfileCode.Trim().ToUpper(),
            ProfileName = request.Dto.ProfileName.Trim(),
            DrawingNumber = request.Dto.DrawingNumber?.Trim(),
            DrawingImage = request.Dto.DrawingImage?.Trim(),
            AlloyId = request.Dto.AlloyId,
            TemperId = request.Dto.TemperId > 0 ? request.Dto.TemperId : null,
            NominalWeightPerMeterKg = request.Dto.NominalWeightPerMeterKg,
            StandardLengthMm = request.Dto.StandardLengthMm,
            IsCustomProfile = request.Dto.IsCustomProfile,
            IsActive = request.Dto.IsActive,
            IsDelete = false,
            CreatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            CreatedOn = DateTime.Now,
            UpdatedBy = request.Dto.CreatedBy > 0 ? request.Dto.CreatedBy : 1,
            UpdatedOn = DateTime.Now
        };

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            _context.ProfileMaster.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            // Add Dimensions and Tolerances
            if (request.Dto.Dimensions != null && request.Dto.Dimensions.Any())
            {
                foreach (var dimDto in request.Dto.Dimensions)
                {
                    var dimEntity = new Domain.Entities.Core.ProfileDimension
                    {
                        ProfileId = entity.Id,
                        DimensionCode = dimDto.DimensionCode.Trim().ToUpper(),
                        DimensionName = dimDto.DimensionName.Trim(),
                        NominalValue = dimDto.NominalValue,
                        UomId = dimDto.UomId,
                        InspectionOrder = dimDto.InspectionOrder > 0 ? dimDto.InspectionOrder : 1,
                        IsCritical = dimDto.IsCritical,
                        IsActive = dimDto.IsActive,
                        IsDelete = false,
                        CreatedBy = entity.CreatedBy,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = entity.CreatedBy,
                        UpdatedOn = DateTime.Now
                    };

                    _context.ProfileDimension.Add(dimEntity);
                    await _context.SaveChangesAsync(cancellationToken);

                    if (dimDto.Tolerance != null)
                    {
                        var tolEntity = new Domain.Entities.Core.ProfileTolerance
                        {
                            ProfileDimensionId = dimEntity.Id,
                            LowerTolerance = dimDto.Tolerance.LowerTolerance,
                            UpperTolerance = dimDto.Tolerance.UpperTolerance,
                            ToleranceStandard = dimDto.Tolerance.ToleranceStandard?.Trim(),
                            IsActive = dimDto.Tolerance.IsActive,
                            IsDelete = false,
                            CreatedBy = entity.CreatedBy,
                            CreatedOn = DateTime.Now,
                            UpdatedBy = entity.CreatedBy,
                            UpdatedOn = DateTime.Now
                        };
                        _context.ProfileTolerance.Add(tolEntity);
                    }
                }
            }

            // Add Plant Mappings
            if (request.Dto.PlantMappings != null && request.Dto.PlantMappings.Any())
            {
                var mappings = request.Dto.PlantMappings.Select(p => new Domain.Entities.Core.ProfilePlantMapping
                {
                    ProfileId = entity.Id,
                    PlantId = p.PlantId,
                    DefaultProcessRouteId = p.DefaultProcessRouteId > 0 ? p.DefaultProcessRouteId : null,
                    IsActive = p.IsActive,
                    IsDelete = false,
                    CreatedBy = entity.CreatedBy,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = entity.CreatedBy,
                    UpdatedOn = DateTime.Now
                }).ToList();

                _context.ProfilePlantMapping.AddRange(mappings);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<int>.Success(entity.Id, "Profile created successfully with dimensions and plant availability.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<int>.Failure($"Failed to create profile: {ex.Message}");
        }
    }
}
