namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.MeltingAndCasting;

public class MeltingProcessLogViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int MeltingBatchId { get; set; }
    public int ProcessId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int UserId { get; set; }
    public bool IsActive { get; set; } = true;
}