namespace Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;

public record ProductionRegisterDto(int Id, string DocumentNumber, int StatusId, bool IsActive, DateTime CreatedOn);
