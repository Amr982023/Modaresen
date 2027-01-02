using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Modaresen.Application.Abstractions;

namespace Modaresen.Infrastructure.Storage;

/// <summary>
/// Stores verification documents on the server's own disk, outside the folder the site serves.
/// The folder comes from Storage:DocumentsRoot, and defaults to a sibling of the app folder.
/// </summary>
public class DiskDocumentStorage : IDocumentStorage
{
	private readonly string _root;

	private readonly ILogger<DiskDocumentStorage> _logger;

	public bool IsAvailable { get; }

	public DiskDocumentStorage(IConfiguration configuration, ILogger<DiskDocumentStorage> logger)
	{
		_logger = logger;
		string configured = configuration["Storage:DocumentsRoot"] ?? string.Empty;
		_root = string.IsNullOrWhiteSpace(configured)
			? Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "modaresen-documents"))
			: Path.GetFullPath(configured);
		try
		{
			Directory.CreateDirectory(_root);
			IsAvailable = true;
			_logger.LogInformation("document storage ready");
		}
		catch (Exception ex)
		{
			IsAvailable = false;
			_logger.LogError(ex, "document storage could not be created");
		}
	}

	public async Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!IsAvailable)
		{
			throw new IOException("document storage is not available");
		}
		string name = Guid.NewGuid().ToString("N") + extension;
		string path = Path.Combine(_root, name);
		using FileStream target = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
		await content.CopyToAsync(target, cancellationToken);
		return name;
	}

	public async Task<byte[]?> ReadAsync(string storedName, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (!IsAvailable || string.IsNullOrWhiteSpace(storedName))
		{
			return null;
		}
		string name = Path.GetFileName(storedName);
		string path = Path.Combine(_root, name);
		if (!File.Exists(path))
		{
			return null;
		}
		return await File.ReadAllBytesAsync(path, cancellationToken);
	}
}
