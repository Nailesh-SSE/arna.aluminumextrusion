namespace Arna.Aluminium.Extrusion.Application.Common.Interfaces;

/// <summary>
/// Provides standardized UTC timestamps across the application.
/// </summary>
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
