using Modaresen.Domain.Common;
using Modaresen.Domain.Enums;

namespace Modaresen.Domain.Entities;

/// <summary>
/// The unit the marketplace actually sells: one teacher, one subject, one grade, one area, one mode.
/// </summary>
public class TeacherPrice
{
    public Guid Id { get; private set; }
    public Guid TeacherId { get; private set; }
    public int SubjectId { get; private set; }
    public int GradeId { get; private set; }
    public int AreaId { get; private set; }
    public SessionMode Mode { get; private set; }
    public decimal PricePerHour { get; private set; }

    public Subject? Subject { get; private set; }
    public Grade? Grade { get; private set; }
    public Area? Area { get; private set; }

    private TeacherPrice() { }

    internal TeacherPrice(Guid teacherId, int subjectId, int gradeId, int areaId, SessionMode mode, decimal pricePerHour)
    {
        if (pricePerHour <= 0) throw new DomainException("price must be greater than zero");
        Id = Guid.NewGuid();
        TeacherId = teacherId;
        SubjectId = subjectId;
        GradeId = gradeId;
        AreaId = areaId;
        Mode = mode;
        PricePerHour = pricePerHour;
    }

    internal void ChangePrice(decimal pricePerHour)
    {
        if (pricePerHour <= 0) throw new DomainException("price must be greater than zero");
        PricePerHour = pricePerHour;
    }
}
