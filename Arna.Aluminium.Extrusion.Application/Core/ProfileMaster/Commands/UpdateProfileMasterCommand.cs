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

public class UpdateProfileMasterCommand : IRequest<Result>
{
    public UpdateProfileMasterDto Dto { get; set; } = new();

    public UpdateProfileMasterCommand() { }
    public UpdateProfileMasterCommand(UpdateProfileMasterDto dto) => Dto = dto;
}

public class UpdateProfileMasterCommandHandler : IRequestHandler<UpdateProfileMasterCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateProfileMasterCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Result> Handle(UpdateProfileMasterCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.ProfileMaster
            .FirstOrDefaultAsync(p => p.Id == request.Dto.Id && (request.Dto.BranchId <= 0 || p.BranchId == request.Dto.BranchId) && !p.IsDelete, cancellationToken);

        if (entity == null)
            return Result.Failure("Profile not found.");

        var item = await _context.ItemMaster.AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == request.Dto.ItemId && !i.IsDelete, cancellationToken);
        if (item == null || item.BranchId != request.Dto.BranchId)
            return Result.Failure("Selected item does not belong to the selected branch.");
        if (item.ItemType != "PROFILE")
            return Result.Failure("Selected item must have ItemType = 'PROFILE'.");

        var alloy = await _context.Alloy.AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == request.Dto.AlloyId && !a.IsDelete, cancellationToken);
        if (alloy == null || alloy.BranchId != request.Dto.BranchId)
            return Result.Failure("Selected alloy does not belong to the selected branch.");

        if (request.Dto.TemperId.HasValue && request.Dto.TemperId.Value > 0)
        {
            var temper = await _context.Temper.AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == request.Dto.TemperId.Value && !t.IsDelete, cancellationToken);
            if (temper == null || temper.BranchId != request.Dto.BranchId)
                return Result.Failure("Selected temper does not belong to the selected branch.");
        }

        if (request.Dto.NominalWeightPerMeterKg.HasValue && request.Dto.NominalWeightPerMeterKg.Value < 0)
            return Result.Failure("Nominal weight per meter cannot be negative.");

        if (request.Dto.StandardLengthMm.HasValue && request.Dto.StandardLengthMm.Value <= 0)
            return Result.Failure("Standard length must be greater than zero.");

        var exists = await _context.ProfileMaster
            .AnyAsync(p => p.BranchId == request.Dto.BranchId &&
                           p.ProfileCode.ToLower() == request.Dto.ProfileCode.Trim().ToLower() &&
                           p.Id != request.Dto.Id &&
                           !p.IsDelete, cancellationToken);

        if (exists)
            return Result.Failure("Another profile with this code already exists for the branch.");

        // Validate active dimensions
        var activeDims = request.Dto.Dimensions.Where(d => !d.IsDelete).ToList();
        var duplicateDimCodes = activeDims
            .GroupBy(d => d.DimensionCode.Trim().ToLower())
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateDimCodes.Any())
            return Result.Failure($"Duplicate dimension code '{duplicateDimCodes.First()}' found. Dimension codes must be unique per profile.");

        foreach (var dim in activeDims)
        {
            if (dim.NominalValue <= 0)
                return Result.Failure($"Nominal value for dimension '{dim.DimensionCode}' must be greater than zero.");

            if (dim.InspectionOrder <= 0)
                return Result.Failure($"Inspection order for dimension '{dim.DimensionCode}' must be greater than zero.");

            if (dim.Tolerance != null && !dim.Tolerance.IsDelete)
            {
                if (dim.Tolerance.LowerTolerance.HasValue && dim.Tolerance.LowerTolerance.Value > 0)
                    return Result.Failure($"Lower tolerance for dimension '{dim.DimensionCode}' must be less than or equal to 0.");

                if (dim.Tolerance.UpperTolerance.HasValue && dim.Tolerance.UpperTolerance.Value < 0)
                    return Result.Failure($"Upper tolerance for dimension '{dim.DimensionCode}' must be greater than or equal to 0.");

                if (dim.Tolerance.LowerTolerance.HasValue && dim.Tolerance.UpperTolerance.HasValue &&
                    dim.Tolerance.LowerTolerance.Value > dim.Tolerance.UpperTolerance.Value)
                    return Result.Failure($"Lower tolerance cannot exceed upper tolerance for dimension '{dim.DimensionCode}'.");
            }
        }

        // Validate active plant mappings
        var activePlantMappings = request.Dto.PlantMappings.Where(p => !p.IsDelete).ToList();
        var duplicatePlants = activePlantMappings
            .GroupBy(p => p.PlantId)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicatePlants.Any())
            return Result.Failure("Duplicate plant mappings submitted. Each plant can only be mapped once per profile.");

        var plantIds = activePlantMappings.Select(p => p.PlantId).Distinct().ToList();
        var validPlants = await _context.Plant.AsNoTracking()
            .Where(p => plantIds.Contains(p.Id) && p.BranchId == request.Dto.BranchId && !p.IsDelete)
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        if (validPlants.Count != plantIds.Count)
            return Result.Failure("One or more selected plants do not belong to the selected branch.");

        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            entity.BranchId = request.Dto.BranchId;
            entity.ItemId = request.Dto.ItemId;
            entity.ProfileCode = request.Dto.ProfileCode.Trim().ToUpper();
            entity.ProfileName = request.Dto.ProfileName.Trim();
            entity.DrawingNumber = request.Dto.DrawingNumber?.Trim();
            entity.DrawingImage = request.Dto.DrawingImage?.Trim();
            entity.AlloyId = request.Dto.AlloyId;
            entity.TemperId = request.Dto.TemperId > 0 ? request.Dto.TemperId : null;
            entity.NominalWeightPerMeterKg = request.Dto.NominalWeightPerMeterKg;
            entity.StandardLengthMm = request.Dto.StandardLengthMm;
            entity.IsCustomProfile = request.Dto.IsCustomProfile;
            entity.IsActive = request.Dto.IsActive;
            entity.UpdatedBy = request.Dto.UpdatedBy > 0 ? request.Dto.UpdatedBy : 1;
            entity.UpdatedOn = DateTime.Now;

            // Reconcile Dimensions
            var existingDims = await _context.ProfileDimension
                .Where(d => d.ProfileId == entity.Id && !d.IsDelete)
                .ToListAsync(cancellationToken);

            var existingDimIds = existingDims.Select(d => d.Id).ToList();
            var existingTolerances = await _context.ProfileTolerance
                .Where(t => existingDimIds.Contains(t.ProfileDimensionId) && !t.IsDelete)
                .ToListAsync(cancellationToken);

            // 1. Soft-delete removed dimensions
            foreach (var existingDim in existingDims)
            {
                var submitted = request.Dto.Dimensions.FirstOrDefault(d => d.Id == existingDim.Id);
                if (submitted == null || submitted.IsDelete)
                {
                    existingDim.IsDelete = true;
                    existingDim.IsActive = false;
                    existingDim.UpdatedOn = DateTime.Now;
                    existingDim.UpdatedBy = entity.UpdatedBy;

                    var tol = existingTolerances.FirstOrDefault(t => t.ProfileDimensionId == existingDim.Id);
                    if (tol != null)
                    {
                        tol.IsDelete = true;
                        tol.IsActive = false;
                        tol.UpdatedOn = DateTime.Now;
                        tol.UpdatedBy = entity.UpdatedBy;
                    }
                }
            }

            // 2. Update existing dimensions
            foreach (var submittedDim in request.Dto.Dimensions.Where(d => d.Id > 0 && !d.IsDelete))
            {
                var existingDim = existingDims.FirstOrDefault(d => d.Id == submittedDim.Id);
                if (existingDim != null)
                {
                    existingDim.DimensionCode = submittedDim.DimensionCode.Trim().ToUpper();
                    existingDim.DimensionName = submittedDim.DimensionName.Trim();
                    existingDim.NominalValue = submittedDim.NominalValue;
                    existingDim.UomId = submittedDim.UomId;
                    existingDim.InspectionOrder = submittedDim.InspectionOrder > 0 ? submittedDim.InspectionOrder : 1;
                    existingDim.IsCritical = submittedDim.IsCritical;
                    existingDim.IsActive = submittedDim.IsActive;
                    existingDim.UpdatedOn = DateTime.Now;
                    existingDim.UpdatedBy = entity.UpdatedBy;

                    // Reconcile Tolerance for this dimension
                    var existingTol = existingTolerances.FirstOrDefault(t => t.ProfileDimensionId == existingDim.Id);
                    if (submittedDim.Tolerance != null && !submittedDim.Tolerance.IsDelete)
                    {
                        if (existingTol != null)
                        {
                            existingTol.LowerTolerance = submittedDim.Tolerance.LowerTolerance;
                            existingTol.UpperTolerance = submittedDim.Tolerance.UpperTolerance;
                            existingTol.ToleranceStandard = submittedDim.Tolerance.ToleranceStandard?.Trim();
                            existingTol.IsActive = submittedDim.Tolerance.IsActive;
                            existingTol.UpdatedOn = DateTime.Now;
                            existingTol.UpdatedBy = entity.UpdatedBy;
                        }
                        else
                        {
                            _context.ProfileTolerance.Add(new Domain.Entities.Core.ProfileTolerance
                            {
                                ProfileDimensionId = existingDim.Id,
                                LowerTolerance = submittedDim.Tolerance.LowerTolerance,
                                UpperTolerance = submittedDim.Tolerance.UpperTolerance,
                                ToleranceStandard = submittedDim.Tolerance.ToleranceStandard?.Trim(),
                                IsActive = submittedDim.Tolerance.IsActive,
                                IsDelete = false,
                                CreatedBy = entity.UpdatedBy ?? 1,
                                CreatedOn = DateTime.Now,
                                UpdatedBy = entity.UpdatedBy,
                                UpdatedOn = DateTime.Now
                            });
                        }
                    }
                    else if (existingTol != null && submittedDim.Tolerance?.IsDelete == true)
                    {
                        existingTol.IsDelete = true;
                        existingTol.IsActive = false;
                        existingTol.UpdatedOn = DateTime.Now;
                        existingTol.UpdatedBy = entity.UpdatedBy;
                    }
                }
            }

            // 3. Insert newly added dimensions
            foreach (var newDim in request.Dto.Dimensions.Where(d => d.Id <= 0 && !d.IsDelete))
            {
                var dimEntity = new Domain.Entities.Core.ProfileDimension
                {
                    ProfileId = entity.Id,
                    DimensionCode = newDim.DimensionCode.Trim().ToUpper(),
                    DimensionName = newDim.DimensionName.Trim(),
                    NominalValue = newDim.NominalValue,
                    UomId = newDim.UomId,
                    InspectionOrder = newDim.InspectionOrder > 0 ? newDim.InspectionOrder : 1,
                    IsCritical = newDim.IsCritical,
                    IsActive = newDim.IsActive,
                    IsDelete = false,
                    CreatedBy = entity.UpdatedBy ?? 1,
                    CreatedOn = DateTime.Now,
                    UpdatedBy = entity.UpdatedBy,
                    UpdatedOn = DateTime.Now
                };

                _context.ProfileDimension.Add(dimEntity);
                await _context.SaveChangesAsync(cancellationToken);

                if (newDim.Tolerance != null && !newDim.Tolerance.IsDelete)
                {
                    _context.ProfileTolerance.Add(new Domain.Entities.Core.ProfileTolerance
                    {
                        ProfileDimensionId = dimEntity.Id,
                        LowerTolerance = newDim.Tolerance.LowerTolerance,
                        UpperTolerance = newDim.Tolerance.UpperTolerance,
                        ToleranceStandard = newDim.Tolerance.ToleranceStandard?.Trim(),
                        IsActive = newDim.Tolerance.IsActive,
                        IsDelete = false,
                        CreatedBy = entity.UpdatedBy ?? 1,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = entity.UpdatedBy,
                        UpdatedOn = DateTime.Now
                    });
                }
            }

            // Reconcile Plant Mappings
            var existingMappings = await _context.ProfilePlantMapping
                .Where(m => m.ProfileId == entity.Id && !m.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var existing in existingMappings)
            {
                var submitted = request.Dto.PlantMappings.FirstOrDefault(m => m.PlantId == existing.PlantId);
                if (submitted == null || submitted.IsDelete)
                {
                    existing.IsDelete = true;
                    existing.IsActive = false;
                    existing.UpdatedOn = DateTime.Now;
                    existing.UpdatedBy = entity.UpdatedBy;
                }
                else
                {
                    existing.DefaultProcessRouteId = submitted.DefaultProcessRouteId > 0 ? submitted.DefaultProcessRouteId : null;
                    existing.IsActive = submitted.IsActive;
                    existing.UpdatedOn = DateTime.Now;
                    existing.UpdatedBy = entity.UpdatedBy;
                }
            }

            foreach (var submitted in activePlantMappings)
            {
                if (!existingMappings.Any(e => e.PlantId == submitted.PlantId))
                {
                    _context.ProfilePlantMapping.Add(new Domain.Entities.Core.ProfilePlantMapping
                    {
                        ProfileId = entity.Id,
                        PlantId = submitted.PlantId,
                        DefaultProcessRouteId = submitted.DefaultProcessRouteId > 0 ? submitted.DefaultProcessRouteId : null,
                        IsActive = submitted.IsActive,
                        IsDelete = false,
                        CreatedBy = entity.UpdatedBy ?? 1,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = entity.UpdatedBy,
                        UpdatedOn = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result.Success("Profile and specifications updated successfully.");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result.Failure($"Failed to update profile: {ex.Message}");
        }
    }
}
