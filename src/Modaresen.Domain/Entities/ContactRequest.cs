using System;
using Modaresen.Domain.Common;
using Modaresen.Domain.Enums;

namespace Modaresen.Domain.Entities;

public class ContactRequest : IConcurrencyGuarded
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

	public DateTimeOffset? StudentConfirmedAt { get; private set; }

	public DateTimeOffset? TeacherConfirmedAt { get; private set; }

	public DateTimeOffset? ConfirmedAt { get; private set; }

	public bool StudentConfirmed => StudentConfirmedAt.HasValue;

	public bool TeacherConfirmed => TeacherConfirmedAt.HasValue;

	public DateTimeOffset? ClosedAt { get; private set; }

	public Guid RowVersion { get; set; } = Guid.NewGuid();


	public bool IsOpen
	{
		get
		{
			ContactRequestStatus status = Status;
			if ((uint)(status - 1) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public bool TeacherPhoneIsVisible
	{
		get
		{
			ContactRequestStatus status = Status;
			if ((uint)(status - 2) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	private ContactRequest()
	{
	}

	public static ContactRequest Send(Guid teacherId, Guid studentUserId, string studentName, int subjectId, int gradeId, int areaId, SessionMode mode)
	{
		if (teacherId == Guid.Empty)
		{
			throw new DomainException("teacher is required");
		}
		if (studentUserId == Guid.Empty)
		{
			throw new DomainException("student is required");
		}
		if (string.IsNullOrWhiteSpace(studentName))
		{
			throw new DomainException("student name is required");
		}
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

	public void Accept()
	{
		if (Status != ContactRequestStatus.PendingTeacher)
		{
			throw new DomainException("only a pending request can be accepted");
		}
		Status = ContactRequestStatus.Accepted;
		AcceptedAt = DateTimeOffset.UtcNow;
	}

	public void Decline()
	{
		if (Status != ContactRequestStatus.PendingTeacher)
		{
			throw new DomainException("only a pending request can be declined");
		}
		Status = ContactRequestStatus.Declined;
		ClosedAt = DateTimeOffset.UtcNow;
	}

	/// <summary>
	/// Both sides confirm the lesson happened. The request only becomes Confirmed when the
	/// second side confirms, which is what unlocks the review.
	/// </summary>
	public void ConfirmByStudent()
	{
		if (Status != ContactRequestStatus.Accepted)
		{
			throw new DomainException("only an accepted request can be confirmed");
		}
		if (StudentConfirmedAt.HasValue)
		{
			throw new DomainException("the student already confirmed this lesson");
		}
		StudentConfirmedAt = DateTimeOffset.UtcNow;
		CompleteIfBothConfirmed();
	}

	public void ConfirmByTeacher()
	{
		if (Status != ContactRequestStatus.Accepted)
		{
			throw new DomainException("only an accepted request can be confirmed");
		}
		if (TeacherConfirmedAt.HasValue)
		{
			throw new DomainException("the teacher already confirmed this lesson");
		}
		TeacherConfirmedAt = DateTimeOffset.UtcNow;
		CompleteIfBothConfirmed();
	}

	private void CompleteIfBothConfirmed()
	{
		if (StudentConfirmedAt.HasValue && TeacherConfirmedAt.HasValue)
		{
			Status = ContactRequestStatus.Confirmed;
			ConfirmedAt = DateTimeOffset.UtcNow;
		}
	}

	public void Cancel()
	{
		if (Status == ContactRequestStatus.Confirmed)
		{
			throw new DomainException("a confirmed interaction cannot be cancelled");
		}
		Status = ContactRequestStatus.Cancelled;
		ClosedAt = DateTimeOffset.UtcNow;
	}
}
