namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public record TransferReceiptTaskDto(int TransferId, string TransferNumber, int OperationId, decimal OutstandingQuantity, int UomId);
