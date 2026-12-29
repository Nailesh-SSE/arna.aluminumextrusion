using System;

namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class SalesOrderReadyForPlanningDto
{
    public int SalesOrderId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerPONo { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? RequiredDeliveryDate { get; set; }

    public int SalesOrderItemId { get; set; }
    public int LineNo { get; set; }
    public int ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;

    public int? ProfileId { get; set; }
    public string? ProfileCode { get; set; }
    public string? ProfileName { get; set; }

    public int? AlloyId { get; set; }
    public string? AlloyCode { get; set; }

    public int? TemperId { get; set; }
    public string? TemperCode { get; set; }

    public decimal? RequiredLengthMm { get; set; }
    public decimal OrderQuantity { get; set; }
    public int UomId { get; set; }
    public string UomCode { get; set; } = string.Empty;

    public int TechnicalReviewId { get; set; }
    public string ReviewNo { get; set; } = string.Empty;
    public string TechnicalReviewStatusCode { get; set; } = string.Empty;
    public DateTime? TechnicalReviewDate { get; set; }

    public int? RequiredDieId { get; set; }
    public string? RequiredDieCode { get; set; }

    public int? RequiredBOMId { get; set; }
    public string? RequiredBOMCode { get; set; }

    public int? RequiredProcessRouteId { get; set; }
    public string? RequiredProcessRouteCode { get; set; }
}

