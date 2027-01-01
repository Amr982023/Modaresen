using Modaresen.Domain.Common;
using Modaresen.Domain.Enums;

namespace Modaresen.Domain.Entities;

/// <summary>
/// A tutor. Verification is a fact about documents we checked, never a quality claim,
/// and there is no price on the teacher: price lives on <see cref="TeacherPrice"/>.
/// </summary>
public class Teacher
{
    private readonly List<TeacherPrice> _prices = new();
    private readonly List<VerificationRecord> _verifications = new();
    private readonly List<TeacherArea> _areas = new();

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
    public bool IsAvailableNow { get; private set; }
    public bool IsActive { get; private set; } = true;
    /// <summary>Soft delete: the row stays, the teacher disappears from the site and from the dashboard lists.</summary>
    public bool IsDeleted { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>Average of reviews that came from confirmed interactions only.</summary>
    public double RatingAverage { get; private set; }
    public int ReviewCount { get; private set; }
    public int ConfirmedSessions { get; private set; }

    public IReadOnlyCollection<TeacherPrice> Prices => _prices;
    public IReadOnlyCollection<VerificationRecord> Verifications => _verifications;
    public IReadOnlyCollection<TeacherArea> Areas => _areas;

    private Teacher() { }

    public Teacher(string slug, string name, string headline, int homeAreaId)
    {
        if (string.IsNullOrWhiteSpace(slug)) throw new DomainException("slug is required");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("name is required");
        Id = Guid.NewGuid();
        Slug = slug;
        Name = name;
        Headline = headline;
        HomeAreaId = homeAreaId;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>True only when every verification kind has been checked.</summary>
    public bool IsVerified =>
        Enum.GetValues<VerificationKind>().All(k => _verifications.Any(v => v.Kind == k && v.IsVerified));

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
        if (_verifications.Any(v => v.Kind == kind)) return;
        _verifications.Add(new VerificationRecord(Id, kind, detail));
    }

    /// <summary>Price is set per subject + grade + area + mode, and replaced when it changes.</summary>
    public void SetPrice(int subjectId, int gradeId, int areaId, SessionMode mode, decimal pricePerHour)
    {
        if (pricePerHour <= 0) throw new DomainException("price must be greater than zero");

        var existing = _prices.FirstOrDefault(p =>
            p.SubjectId == subjectId && p.GradeId == gradeId && p.AreaId == areaId && p.Mode == mode);

        if (existing is null)
        {
            _prices.Add(new TeacherPrice(Id, subjectId, gradeId, areaId, mode, pricePerHour));
            return;
        }

        existing.ChangePrice(pricePerHour);
    }

    public void AddArea(int areaId)
    {
        if (_areas.Any(a => a.AreaId == areaId)) return;
        _areas.Add(new TeacherArea(Id, areaId));
    }

    /// <summary>Called when a review is published, so the aggregate stays consistent.</summary>
    public void ApplyReview(int score)
    {
        if (score is < 1 or > 5) throw new DomainException("score must be between 1 and 5");
        RatingAverage = ((RatingAverage * ReviewCount) + score) / (ReviewCount + 1);
        ReviewCount++;
    }

    public void RegisterConfirmedSession() => ConfirmedSessions++;

    // ---- dashboard operations -------------------------------------------------

    public void Show() => IsActive = true;

    public void Hide() => IsActive = false;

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

    /// <summary>Editable fields an operator may change. Slug stays put so links keep working.</summary>
    public void UpdateAdmin(string name, string headline, string bio, int yearsExperience, bool availableNow, int homeAreaId)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("name is required");
        if (yearsExperience < 0) throw new DomainException("years of experience cannot be negative");

        Name = name.Trim();
        Headline = headline?.Trim() ?? string.Empty;
        Bio = bio ?? string.Empty;
        YearsExperience = yearsExperience;
        IsAvailableNow = availableNow;
        HomeAreaId = homeAreaId;
    }

    /// <summary>Verify or revoke one kind of evidence. Verification is a fact, never a quality claim.</summary>
    public void SetVerification(VerificationKind kind, bool verified, string detail = "")
    {
        var existing = _verifications.FirstOrDefault(v => v.Kind == kind);
        if (existing is null)
        {
            if (!verified) return;
            _verifications.Add(new VerificationRecord(Id, kind, detail));
            return;
        }

        existing.SetVerified(verified);
    }

    public void VerifyAll(string detail)
    {
        foreach (var kind in Enum.GetValues<VerificationKind>())
        {
            var existing = _verifications.FirstOrDefault(v => v.Kind == kind);
            if (existing is null) _verifications.Add(new VerificationRecord(Id, kind, detail));
            else existing.SetVerified(true);
        }
    }

    /// <summary>Called after a review is removed, so the aggregate matches what is left.</summary>
    public void RecalculateRating(double average, int count)
    {
        RatingAverage = count == 0 ? 0 : Math.Round(average, 2);
        ReviewCount = Math.Max(0, count);
    }

    public void ChangeSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) throw new DomainException("slug is required");
        Slug = slug.Trim();
    }
}
