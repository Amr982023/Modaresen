namespace Modaresen.Domain.Entities;

public class TeacherArea
{
    public Guid TeacherId { get; private set; }
    public int AreaId { get; private set; }
    public Area? Area { get; private set; }

    private TeacherArea() { }

    internal TeacherArea(Guid teacherId, int areaId)
    {
        TeacherId = teacherId;
        AreaId = areaId;
    }
}
