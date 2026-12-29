using System.ComponentModel.DataAnnotations;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Common;

public abstract class BaseEntity
{
    [Key]
    public int Id { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDelete { get; set; } = false;

    public int CreatedBy { get; set; } = 1;

    public DateTime CreatedOn { get; set; } = DateTime.Now;

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
