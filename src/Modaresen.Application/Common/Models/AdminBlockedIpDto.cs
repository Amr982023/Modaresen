using System;

namespace Modaresen.Application.Common.Models;

public record AdminBlockedIpDto(Guid Id, string IpAddress, string Reason, string CreatedBy, DateTimeOffset CreatedAt);
