using System.ComponentModel.DataAnnotations;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

namespace Arna.Aluminium.Extrusion.Web.ViewModels.CoreViewModel.QualityManagement;

public class ProductionQualityCheckViewModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }

    [Required(ErrorMessage = "Check No is required.")]
    [StringLength(50, ErrorMessage = "Check No cannot exceed 50 characters.")]
    public string CheckNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Subject Type is required.")]
    [StringLength(20, ErrorMessage = "Subject Type cannot exceed 20 characters.")]
    public string SubjectType { get; set; } = "WIP";

    public int? QualityPlanCheckpointId { get; set; }
    public int? ProductionBatchId { get; set; }
    public int? ProductionOperationId { get; set; }
    public int? WIPBatchId { get; set; }
    public int? AgeingBatchItemId { get; set; }
    public int? SurfaceTreatmentOrderId { get; set; }
    public int? SurfaceTreatmentItemId { get; set; }
    public int? ReworkResultId { get; set; }
    public int? DieTrialId { get; set; }

    [Range(0.0001, double.MaxValue, ErrorMessage = "Inspected quantity must be greater than zero.")]
    public decimal? InspectedQuantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Inspected weight cannot be negative.")]
    public decimal? InspectedWeight { get; set; }

    public int? UomId { get; set; }
    public int? InspectorUserId { get; set; }
    public DateTime CheckDate { get; set; } = DateTime.UtcNow;
    public DateTime? InspectedDate { get; set; }

    [StringLength(20, ErrorMessage = "Overall result cannot exceed 20 characters.")]
    public string? OverallResult { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Status is required.")]
    public int StatusId { get; set; }

    public bool IsConditionalApproval { get; set; }

    [StringLength(1000, ErrorMessage = "Remarks cannot exceed 1000 characters.")]
    public string? Remarks { get; set; }

    public Guid RequestKey { get; set; } = Guid.NewGuid();
    public byte[]? RowVersion { get; set; }
    public bool IsActive { get; set; } = true;

    public static ProductionQualityCheckViewModel FromDto(ProductionQualityCheckRecordDto dto) => new()
    {
        Id = dto.Id, CompanyId = dto.CompanyId, BranchId = dto.BranchId, PlantId = dto.PlantId,
        CheckNo = dto.CheckNo, SubjectType = dto.SubjectType, QualityPlanCheckpointId = dto.QualityPlanCheckpointId,
        ProductionBatchId = dto.ProductionBatchId, ProductionOperationId = dto.ProductionOperationId,
        WIPBatchId = dto.WIPBatchId, AgeingBatchItemId = dto.AgeingBatchItemId,
        SurfaceTreatmentOrderId = dto.SurfaceTreatmentOrderId, SurfaceTreatmentItemId = dto.SurfaceTreatmentItemId,
        ReworkResultId = dto.ReworkResultId, DieTrialId = dto.DieTrialId,
        InspectedQuantity = dto.InspectedQuantity, InspectedWeight = dto.InspectedWeight, UomId = dto.UomId,
        InspectorUserId = dto.InspectorUserId, CheckDate = dto.CheckDate, InspectedDate = dto.InspectedDate,
        OverallResult = dto.OverallResult, StatusId = dto.StatusId, IsConditionalApproval = dto.IsConditionalApproval,
        Remarks = dto.Remarks, RequestKey = dto.RequestKey, RowVersion = dto.RowVersion, IsActive = dto.IsActive
    };

    public ProductionQualityCheckRecordDto ToDto() => new()
    {
        Id = Id, CompanyId = CompanyId, BranchId = BranchId, PlantId = PlantId,
        CheckNo = CheckNo, SubjectType = SubjectType, QualityPlanCheckpointId = QualityPlanCheckpointId,
        ProductionBatchId = ProductionBatchId, ProductionOperationId = ProductionOperationId,
        WIPBatchId = WIPBatchId, AgeingBatchItemId = AgeingBatchItemId,
        SurfaceTreatmentOrderId = SurfaceTreatmentOrderId, SurfaceTreatmentItemId = SurfaceTreatmentItemId,
        ReworkResultId = ReworkResultId, DieTrialId = DieTrialId,
        InspectedQuantity = InspectedQuantity, InspectedWeight = InspectedWeight, UomId = UomId,
        InspectorUserId = InspectorUserId, CheckDate = CheckDate, InspectedDate = InspectedDate,
        OverallResult = OverallResult, StatusId = StatusId, IsConditionalApproval = IsConditionalApproval,
        Remarks = Remarks, RequestKey = RequestKey, RowVersion = RowVersion, IsActive = IsActive
    };
}
