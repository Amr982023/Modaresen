namespace Modaresen.Application.Common.Models;

public record PriceDto(int SubjectId, string SubjectName, int GradeId, string GradeName, int AreaId, string AreaName, string Mode, decimal PricePerHour);
