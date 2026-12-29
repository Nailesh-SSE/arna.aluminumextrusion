using Arna.Aluminium.Extrusion.Application.Common.Interfaces;

namespace Arna.Aluminium.Extrusion.Infrastructure.Services;

public sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
