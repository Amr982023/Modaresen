using Modaresen.Domain.Enums;

namespace Modaresen.Domain.Entities;

public class VerificationRecord
{
    public Guid Id { get; private set; }
    public Guid TeacherId { get; private set; }
    public VerificationKind Kind { get; private set; }
    public string Detail { get; private set; } = string.Empty;
    public bool IsVerified { get; private set; }
    public DateTimeOffset VerifiedAt { get; private set; }

    private VerificationRecord() { }

    internal void SetVerified(bool verified)
    {
        IsVerified = verified;
        VerifiedAt = verified ? DateTimeOffset.UtcNow : default;
    }

    internal VerificationRecord(Guid teacherId, VerificationKind kind, string detail)
    {
        Id = Guid.NewGuid();
        TeacherId = teacherId;
        Kind = kind;
        Detail = detail;
        IsVerified = true;
        VerifiedAt = DateTimeOffset.UtcNow;
    }
}
