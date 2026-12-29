using System;
using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class FinishTreatmentMappingDto
{
    public int Id { get; set; }
    public int FinishMasterId { get; set; }
    public int SequenceNo { get; set; }
    public int TreatmentMasterId { get; set; }
    public string TreatmentCode { get; set; } = string.Empty;
    public string TreatmentName { get; set; } = string.Empty;
    public string? StepDescription { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
}

public class FinishMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public string FinishCode { get; set; } = string.Empty;
    public string FinishName { get; set; } = string.Empty;
    public string FinishCategory { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public int TreatmentStepCount { get; set; }
    public List<FinishTreatmentMappingDto> TreatmentSteps { get; set; } = new();
}
