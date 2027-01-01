using System;

namespace Modaresen.Domain.Entities;

public class AdminAuditEntry
{
	public Guid Id { get; private set; }

	public string AdminEmail { get; private set; } = string.Empty;


	public string Action { get; private set; } = string.Empty;


	public string EntityType { get; private set; } = string.Empty;


	public string EntityId { get; private set; } = string.Empty;


	public string Detail { get; private set; } = string.Empty;


	public DateTimeOffset CreatedAt { get; private set; }

	private AdminAuditEntry()
	{
	}

	public static AdminAuditEntry Create(string adminEmail, string action, string entityType, string entityId, string detail)
	{
		return new AdminAuditEntry
		{
			Id = Guid.NewGuid(),
			AdminEmail = (adminEmail ?? string.Empty),
			Action = (action ?? string.Empty),
			EntityType = (entityType ?? string.Empty),
			EntityId = (entityId ?? string.Empty),
			Detail = (detail ?? string.Empty),
			CreatedAt = DateTimeOffset.UtcNow
		};
	}
}
