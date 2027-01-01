using Microsoft.Extensions.Configuration;
using Modaresen.Application.Abstractions;

namespace Modaresen.Infrastructure;

public class FeatureFlags : IFeatureFlags
{
	private readonly IConfiguration _configuration;

	public FeatureFlags(IConfiguration configuration)
	{
		_configuration = configuration;
	}

	/// <summary>Features:Featured:Enabled, off unless the server configuration turns it on.</summary>
	public bool FeaturedEnabled =>
		bool.TryParse(_configuration["Features:Featured:Enabled"], out var enabled) && enabled;
}
