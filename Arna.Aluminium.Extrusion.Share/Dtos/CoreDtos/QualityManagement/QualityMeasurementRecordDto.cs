namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public class QualityMeasurementRecordDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int BranchId { get; set; }
    public int PlantId { get; set; }
    public int QualityInspectionResultId { get; set; }
    public string MeasurementPoint { get; set; } = string.Empty;
    public int ReadingSequence { get; set; }
    public decimal Value { get; set; }
    public DateTime MeasuredAt { get; set; }
    public int MeasuredByUserId { get; set; }
    public bool IsActive { get; set; } = true;
}