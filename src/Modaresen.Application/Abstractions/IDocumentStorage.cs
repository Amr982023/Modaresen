using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Modaresen.Application.Abstractions;

/// <summary>Keeps the uploaded files somewhere the web server does not serve directly.</summary>
public interface IDocumentStorage
{
	bool IsAvailable { get; }

	/// <summary>Writes the file under a random name and returns that name.</summary>
	Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken = default(CancellationToken));

	Task<byte[]?> ReadAsync(string storedName, CancellationToken cancellationToken = default(CancellationToken));
}
