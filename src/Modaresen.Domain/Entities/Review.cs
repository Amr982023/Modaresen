using System;
using Modaresen.Domain.Common;
using Modaresen.Domain.Enums;

namespace Modaresen.Domain.Entities;

public class Review : IConcurrencyGuarded
{
	public Guid Id { get; private set; }

	public Guid TeacherId { get; private set; }

	public Guid ContactRequestId { get; private set; }

	public Guid StudentUserId { get; private set; }

	public int Score { get; private set; }

	public string Text { get; private set; } = string.Empty;


	public DateTimeOffset CreatedAt { get; private set; }

	public Guid RowVersion { get; set; } = Guid.NewGuid();


	private Review()
	{
	}

	public static Review CreateFromConfirmedInteraction(ContactRequest request, int score, string text)
	{
		if (request.Status != ContactRequestStatus.Confirmed)
		{
			throw new DomainException("a review needs a confirmed interaction from both sides");
		}
		if ((score < 1 || score > 5) ? true : false)
		{
			throw new DomainException("score must be between 1 and 5");
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new DomainException("review text is required");
		}
		return new Review
		{
			Id = Guid.NewGuid(),
			TeacherId = request.TeacherId,
			ContactRequestId = request.Id,
			StudentUserId = request.StudentUserId,
			Score = score,
			Text = text.Trim(),
			CreatedAt = DateTimeOffset.UtcNow
		};
	}
}
