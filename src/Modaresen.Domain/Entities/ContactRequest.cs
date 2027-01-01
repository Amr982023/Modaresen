using Modaresen.Domain.Common;
using Modaresen.Domain.Enums;

namespace Modaresen.Domain.Entities;

/// <summary>
/// A request from a student to a teacher. The teacher accepts, then the student confirms the
/// lesson happened. Only a confirmed request can carry a review, and the teacher's phone is
/// revealed to the student only after acceptance.
/// </summary>
public class ContactRequest
{
    public Guid Id { get; private set; }
    public Guid TeacherId { get; private set; }
    public Guid StudentUserId { get; private set; }
    public string StudentName { get; private set; } = string.Empty;
    public int SubjectId { get; private set; }
    public int GradeId { get; private set; }
    public int AreaId { get; private set; }
    public SessionMode Mode { get; private set; }
    public ContactRequestStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? AcceptedAt { get; private set; }
    public DateTimeOffset? ConfirmedAt { get; private set; }
    public DateTimeOffset? ClosedAt { get; private set; }

    private ContactRequest() { }

    public static ContactRequest Send(
        Guid teacherId,
        Guid studentUserId,
        string studentName,
        int subjectId,
        int gradeId,
        int areaId,
        SessionMode mode)
    {
        if (teacherId == Guid.Empty) throw new DomainException("teacher is required");
        if (studentUserId == Guid.Empty) throw new DomainException("student is required");
        if (string.IsNullOrWhiteSpace(studentName)) throw new DomainException("student name is required");

        return new ContactRequest
        {
            Id = Guid.NewGuid(),
            TeacherId = teacherId,
            StudentUserId = studentUserId,
            StudentName = studentName.Trim(),
            SubjectId = subjectId,
            GradeId = gradeId,
            AreaId = areaId,
            Mode = mode,
            Status = ContactRequestStatus.PendingTeacher,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public bool IsOpen => Status is ContactRequestStatus.PendingTeacher or ContactRequestStatus.Accepted;

    public void Accept()
    {
        if (Status != ContactRequestStatus.PendingTeacher)
            throw new DomainException("only a pending request can be accepted");

        Status = ContactRequestStatus.Accepted;
        AcceptedAt = DateTimeOffset.UtcNow;
    }

    public void Decline()
    {
        if (Status != ContactRequestStatus.PendingTeacher)
            throw new DomainException("only a pending request can be declined");

        Status = ContactRequestStatus.Declined;
        ClosedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>The student confirms the lesson happened. The teacher cannot do this for them.</summary>
    public void ConfirmByStudent()
    {
        if (Status != ContactRequestStatus.Accepted)
            throw new DomainException("only an accepted request can be confirmed");

        Status = ContactRequestStatus.Confirmed;
        ConfirmedAt = DateTimeOffset.UtcNow;
    }

    public void Cancel()
    {
        if (Status == ContactRequestStatus.Confirmed)
            throw new DomainException("a confirmed interaction cannot be cancelled");

        Status = ContactRequestStatus.Cancelled;
        ClosedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>The teacher's number is only visible once the teacher has accepted.</summary>
    public bool TeacherPhoneIsVisible =>
        Status is ContactRequestStatus.Accepted or ContactRequestStatus.Confirmed;
}
