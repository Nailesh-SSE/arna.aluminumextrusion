using Arna.Aluminium.Extrusion.Domain.Entities.Common;
using System;

namespace Arna.Aluminium.Extrusion.Domain.Entities.Core;

public class TechnicalFeasibilityReview : BaseEntity
{
    public int? CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int SalesOrderItemId { get; set; }
    public string ReviewNo { get; set; } = string.Empty;
    public int ReviewedByEmployeeId { get; set; }
    public DateTime ReviewDate { get; set; } = DateTime.UtcNow;
    public int StatusId { get; set; }
    public string? TechnicalReport { get; set; }
    public int? RequiredAlloyId { get; set; }
    public int? RequiredTemperId { get; set; }
    public int? RequiredDieId { get; set; }
    public int? RequiredBOMId { get; set; }
    public int? RequiredProcessRouteId { get; set; }
    public int? RequiredFinishMasterId { get; set; }
    public bool NewCustomProfileRequired { get; set; } = false;
    public bool NewCustomDieRequired { get; set; } = false;
    public string? Remarks { get; set; }
    public string? ReportDocumentPath { get; set; }
}
