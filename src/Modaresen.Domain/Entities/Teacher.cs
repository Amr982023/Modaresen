using System;
using System.Collections.Generic;
using System.Linq;
using Modaresen.Domain.Common;
using Modaresen.Domain.Enums;

namespace Modaresen.Domain.Entities;

public class Teacher : IConcurrencyGuarded
{
	private readonly List<TeacherPrice> _prices = new List<TeacherPrice>();

	private readonly List<VerificationRecord> _verifications = new List<VerificationRecord>();

	private readonly List<TeacherArea> _areas = new List<TeacherArea>();

	private readonly List<TeacherVideo> _videos = new List<TeacherVideo>();

	public Guid Id { get; private set; }

	public string Slug { get; private set; } = string.Empty;


	public string Name { get; private set; } = string.Empty;


	public string Headline { get; private set; } = string.Empty;


	public string PhotoUrl { get; private set; } = string.Empty;


	public string CoverUrl { get; private set; } = string.Empty;


	public string Bio { get; private set; } = string.Empty;


	public int HomeAreaId { get; private set; }

	public Area? HomeArea { get; private set; }

	public int YearsExperience { get; private set; }

	public string PhoneNumber { get; private set; } = string.Empty;


	public PhoneVisibility PhoneVisibility { get; private set; }

	public PublicationStatus PublicationStatus { get; private set; }

	public string RejectionReason { get; private set; } = string.Empty;


	public DateTimeOffset? ReviewedAt { get; private set; }

	public string ReviewedBy { get; private set; } = string.Empty;


	public bool IsAvailableNow { get; private set; }

	public bool IsActive { get; private set; } = true;


	public bool IsDeleted { get; private set; }

	public Guid RowVersion { get; set; } = Guid.NewGuid();


	public DateTimeOffset CreatedAt { get; private set; }

	public double RatingAverage { get; private set; }

	public int ReviewCount { get; private set; }

	public int ConfirmedSessions { get; private set; }

	public IReadOnlyCollection<TeacherPrice> Prices => _prices;

	public IReadOnlyCollection<VerificationRecord> Verifications => _verifications;

	public IReadOnlyCollection<TeacherArea> Areas => _areas;

	public IReadOnlyCollection<TeacherVideo> Videos => _videos;

	public bool IsVerified => Enum.GetValues<VerificationKind>().All((VerificationKind k) => _verifications.Any((VerificationRecord v) => v.Kind == k && v.IsVerified));

	public bool ShowsPhonePublicly
	{
		get
		{
			if (PhoneVisibility == PhoneVisibility.Public)
			{
				return !string.IsNullOrWhiteSpace(PhoneNumber);
			}
			return false;
		}
	}

	public bool IsPubliclyVisible
	{
		get
		{
			if (IsActive && !IsDeleted)
			{
				return PublicationStatus == PublicationStatus.Approved;
			}
			return false;
		}
	}

	private Teacher()
	{
	}

	public Teacher(string slug, string name, string headline, int homeAreaId)
	{
		if (string.IsNullOrWhiteSpace(slug))
		{
			throw new DomainException("slug is required");
		}
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new DomainException("name is required");
		}
		Id = Guid.NewGuid();
		Slug = slug;
		Name = name;
		Headline = headline;
		HomeAreaId = homeAreaId;
		CreatedAt = DateTimeOffset.UtcNow;
	}

	public void UpdateProfile(string headline, string bio, int yearsExperience, bool availableNow)
	{
		Headline = headline;
		Bio = bio;
		YearsExperience = yearsExperience;
		IsAvailableNow = availableNow;
	}

	public void SetMedia(string photoUrl, string coverUrl)
	{
		PhotoUrl = photoUrl;
		CoverUrl = coverUrl;
	}

	public void AddVerification(VerificationKind kind, string detail)
	{
		if (!_verifications.Any((VerificationRecord v) => v.Kind == kind))
		{
			_verifications.Add(new VerificationRecord(Id, kind, detail));
		}
	}

	public void SetPrice(int subjectId, int gradeId, int areaId, SessionMode mode, decimal pricePerHour)
	{
		if (pricePerHour <= 0m)
		{
			throw new DomainException("price must be greater than zero");
		}
		TeacherPrice teacherPrice = _prices.FirstOrDefault((TeacherPrice p) => p.SubjectId == subjectId && p.GradeId == gradeId && p.AreaId == areaId && p.Mode == mode);
		if (teacherPrice == null)
		{
			_prices.Add(new TeacherPrice(Id, subjectId, gradeId, areaId, mode, pricePerHour));
		}
		else
		{
			teacherPrice.ChangePrice(pricePerHour);
		}
	}

	public void AddArea(int areaId)
	{
		if (!_areas.Any((TeacherArea a) => a.AreaId == areaId))
		{
			_areas.Add(new TeacherArea(Id, areaId));
		}
	}

	public void ApplyReview(int score)
	{
		if ((score < 1 || score > 5) ? true : false)
		{
			throw new DomainException("score must be between 1 and 5");
		}
		RatingAverage = (RatingAverage * (double)ReviewCount + (double)score) / (double)(ReviewCount + 1);
		ReviewCount++;
	}

	public void RegisterConfirmedSession()
	{
		ConfirmedSessions++;
	}

	public void Show()
	{
		IsActive = true;
	}

	public void Hide()
	{
		IsActive = false;
	}

	public void SoftDelete()
	{
		IsDeleted = true;
		IsActive = false;
	}

	public void Restore()
	{
		IsDeleted = false;
		IsActive = true;
	}

	public void UpdateAdmin(string name, string headline, string bio, int yearsExperience, bool availableNow, int homeAreaId)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new DomainException("name is required");
		}
		if (yearsExperience < 0)
		{
			throw new DomainException("years of experience cannot be negative");
		}
		Name = name.Trim();
		Headline = headline?.Trim() ?? string.Empty;
		Bio = bio ?? string.Empty;
		YearsExperience = yearsExperience;
		IsAvailableNow = availableNow;
		HomeAreaId = homeAreaId;
	}

	public void SetVerification(VerificationKind kind, bool verified, string detail = "")
	{
		VerificationRecord verificationRecord = _verifications.FirstOrDefault((VerificationRecord v) => v.Kind == kind);
		if (verificationRecord == null)
		{
			if (verified)
			{
				_verifications.Add(new VerificationRecord(Id, kind, detail));
			}
		}
		else
		{
			verificationRecord.SetVerified(verified);
		}
	}

	public void VerifyAll(string detail)
	{
		VerificationKind[] values = Enum.GetValues<VerificationKind>();
		foreach (VerificationKind kind in values)
		{
			VerificationRecord verificationRecord = _verifications.FirstOrDefault((VerificationRecord v) => v.Kind == kind);
			if (verificationRecord == null)
			{
				_verifications.Add(new VerificationRecord(Id, kind, detail));
			}
			else
			{
				verificationRecord.SetVerified(verified: true);
			}
		}
	}

	public void RecalculateRating(double average, int count)
	{
		RatingAverage = ((count == 0) ? 0.0 : Math.Round(average, 2));
		ReviewCount = Math.Max(0, count);
	}

	public void SetPhone(string phoneNumber)
	{
		PhoneNumber = (phoneNumber ?? string.Empty).Trim();
	}

	public void SetPhoneVisibility(PhoneVisibility visibility)
	{
		PhoneVisibility = visibility;
	}

	public void SubmitForReview()
	{
		PublicationStatus = PublicationStatus.PendingReview;
		RejectionReason = string.Empty;
		ReviewedAt = null;
		ReviewedBy = string.Empty;
	}

	public void Approve(string reviewedBy)
	{
		PublicationStatus = PublicationStatus.Approved;
		RejectionReason = string.Empty;
		ReviewedAt = DateTimeOffset.UtcNow;
		ReviewedBy = reviewedBy ?? string.Empty;
		IsActive = true;
	}

	public void Reject(string reason, string reviewedBy)
	{
		if (string.IsNullOrWhiteSpace(reason))
		{
			throw new DomainException("a rejection needs a reason");
		}
		PublicationStatus = PublicationStatus.Rejected;
		RejectionReason = reason.Trim();
		ReviewedAt = DateTimeOffset.UtcNow;
		ReviewedBy = reviewedBy ?? string.Empty;
		IsActive = false;
	}

	public void Suspend(string reviewedBy)
	{
		PublicationStatus = PublicationStatus.Suspended;
		ReviewedAt = DateTimeOffset.UtcNow;
		ReviewedBy = reviewedBy ?? string.Empty;
		IsActive = false;
	}

	public void AddVideo(string videoId, string title)
	{
		string videoId2 = videoId;
		if (_videos.Count >= 6)
		{
			throw new DomainException($"a profile can carry at most {6} videos");
		}
		if (!_videos.Any((TeacherVideo v) => v.VideoId == videoId2))
		{
			_videos.Add(new TeacherVideo(Id, videoId2, title, _videos.Count));
		}
	}

	public void RemoveVideo(Guid videoId)
	{
		TeacherVideo teacherVideo = _videos.FirstOrDefault((TeacherVideo v) => v.Id == videoId);
		if (teacherVideo == null)
		{
			throw new DomainException("video not found");
		}
		_videos.Remove(teacherVideo);
	}

	/// <summary>
	/// What a signed-in teacher may change about their own profile. The name stays with the
	/// platform record, and publication status stays with the admin review.
	/// </summary>
	public void UpdateOwnProfile(string headline, string bio, int yearsExperience, bool availableNow, int homeAreaId)
	{
		if (yearsExperience < 0)
		{
			throw new DomainException("سنوات الخبرة لا تكون سالبة");
		}
		if (homeAreaId <= 0)
		{
			throw new DomainException("اختار المنطقة");
		}
		Headline = headline?.Trim() ?? string.Empty;
		Bio = bio ?? string.Empty;
		YearsExperience = yearsExperience;
		IsAvailableNow = availableNow;
		HomeAreaId = homeAreaId;
	}

	public void SetPhoto(string photoUrl)
	{
		PhotoUrl = (photoUrl ?? string.Empty).Trim();
	}

	public void RemovePrice(int subjectId, int gradeId, int areaId, SessionMode mode)
	{
		TeacherPrice existing = _prices.FirstOrDefault((TeacherPrice p) => p.SubjectId == subjectId && p.GradeId == gradeId && p.AreaId == areaId && p.Mode == mode);
		if (existing == null)
		{
			throw new DomainException("السعر غير موجود");
		}
		_prices.Remove(existing);
	}

	public void ChangeSlug(string slug)
	{
		if (string.IsNullOrWhiteSpace(slug))
		{
			throw new DomainException("slug is required");
		}
		Slug = slug.Trim();
	}
}
