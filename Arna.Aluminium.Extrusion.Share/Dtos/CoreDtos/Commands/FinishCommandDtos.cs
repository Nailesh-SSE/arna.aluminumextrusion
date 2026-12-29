using System.Collections.Generic;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class CreateFinishTreatmentMappingDto
{
    public int? Id { get; set; }
    public int SequenceNo { get; set; }
    public int TreatmentMasterId { get; set; }
    public string? StepDescription { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateFinishTreatmentMappingDto
{
    public int Id { get; set; }
    public int FinishMasterId { get; set; }
    public int SequenceNo { get; set; }
    public int TreatmentMasterId { get; set; }
    public string? StepDescription { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDelete { get; set; } = false;
}

public class CreateFinishMasterDto
{
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string FinishCode { get; set; } = string.Empty;
    public string FinishName { get; set; } = string.Empty;
    public string FinishCategory { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public List<CreateFinishTreatmentMappingDto> TreatmentSteps { get; set; } = new();
}

public class UpdateFinishMasterDto
{
    public int Id { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string FinishCode { get; set; } = string.Empty;
    public string FinishName { get; set; } = string.Empty;
    public string FinishCategory { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public int UpdatedBy { get; set; }
    public List<UpdateFinishTreatmentMappingDto> TreatmentSteps { get; set; } = new();
}
