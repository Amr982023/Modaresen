namespace Modaresen.Application.Common.Models;

public record AdminPriceDto(int SubjectId, string Subject, int GradeId, string Grade, int AreaId, string Area, string Mode, decimal PricePerHour);
