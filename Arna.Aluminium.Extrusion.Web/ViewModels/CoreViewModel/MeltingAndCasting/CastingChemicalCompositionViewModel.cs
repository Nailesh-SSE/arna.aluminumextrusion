namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.MeltingAndCasting;

public class CastingChemicalCompositionViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int CastingBatchId { get; set; }
    public string SampleNo { get; set; } = string.Empty;
    public string ChemicalKey { get; set; } = string.Empty;
    public decimal ChemicalValue { get; set; }
    public bool IsWithinSpecification { get; set; }
    public int UomId { get; set; }
    public decimal? LowerLimit { get; set; }
    public decimal? UpperLimit { get; set; }
    public int TestedByUserId { get; set; }
    public DateTime TestedOn { get; set; }
    public bool IsActive { get; set; } = true;
}