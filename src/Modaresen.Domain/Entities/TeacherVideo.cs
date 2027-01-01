using System;
using Modaresen.Domain.Common;

namespace Modaresen.Domain.Entities;

public class TeacherVideo
{
	public const int MaxPerTeacher = 6;

	public Guid Id { get; private set; }

	public Guid TeacherId { get; private set; }

	public string VideoId { get; private set; } = string.Empty;


	public string Title { get; private set; } = string.Empty;


	public int Position { get; private set; }

	public DateTimeOffset CreatedAt { get; private set; }

	private TeacherVideo()
	{
	}

	internal TeacherVideo(Guid teacherId, string videoId, string title, int position)
	{
		if (string.IsNullOrWhiteSpace(videoId))
		{
			throw new DomainException("video id is required");
		}
		Id = Guid.NewGuid();
		TeacherId = teacherId;
		VideoId = videoId.Trim();
		Title = (title ?? string.Empty).Trim();
		Position = position;
		CreatedAt = DateTimeOffset.UtcNow;
	}
}
