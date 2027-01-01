namespace Modaresen.Application.Abstractions;

/// <summary>
/// Switches that decide whether a finished feature is on. The featured package ships off:
/// nothing is charged and no price is shown until the admin turns it on.
/// </summary>
public interface IFeatureFlags
{
	bool FeaturedEnabled { get; }
}
