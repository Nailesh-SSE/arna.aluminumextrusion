using Arna.Aluminium.Extrusion.Application.Common.Interfaces;
using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Arna.Aluminium.Extrusion.Infrastructure.Interceptors;

public sealed class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IDateTimeProvider _dateTimeProvider;

    public AuditSaveChangesInterceptor(ICurrentUserService currentUserService, IDateTimeProvider dateTimeProvider)
    {
        _currentUserService = currentUserService;
        _dateTimeProvider = dateTimeProvider;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        StampAuditFields(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        StampAuditFields(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void StampAuditFields(DbContext? context)
    {
        if (context == null)
        {
            return;
        }

        var utcNow = _dateTimeProvider.UtcNow;
        var currentUserId = _currentUserService.UserId;

        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.CreatedBy <= 0)
                {
                    entry.Entity.CreatedBy = currentUserId > 0 ? currentUserId : 1;
                }

                if (entry.Entity.CreatedOn == default || entry.Entity.CreatedOn.Kind != DateTimeKind.Utc)
                {
                    entry.Entity.CreatedOn = utcNow;
                }

                entry.Entity.UpdatedBy ??= entry.Entity.CreatedBy;
                if (!entry.Entity.UpdatedOn.HasValue || entry.Entity.UpdatedOn.Value.Kind != DateTimeKind.Utc)
                {
                    entry.Entity.UpdatedOn = utcNow;
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                if ((!entry.Entity.UpdatedBy.HasValue || entry.Entity.UpdatedBy.Value <= 0) && currentUserId > 0)
                {
                    entry.Entity.UpdatedBy = currentUserId;
                }
                else if (!entry.Entity.UpdatedBy.HasValue || entry.Entity.UpdatedBy.Value <= 0)
                {
                    entry.Entity.UpdatedBy = 1;
                }

                if (!entry.Entity.UpdatedOn.HasValue || entry.Entity.UpdatedOn.Value.Kind != DateTimeKind.Utc)
                {
                    entry.Entity.UpdatedOn = utcNow;
                }
            }
        }
    }
}
