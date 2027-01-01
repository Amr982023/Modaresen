namespace Modaresen.Application.Common.Models;

public record AdminFeePeriodDto(string Period, int Charged, int Paid, int Unpaid, decimal Collected, decimal Outstanding);
