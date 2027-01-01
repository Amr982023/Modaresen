using System;

namespace Modaresen.Domain.Common;

public interface IConcurrencyGuarded
{
	Guid RowVersion { get; set; }
}
