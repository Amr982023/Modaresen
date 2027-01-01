using System.Text.RegularExpressions;

namespace Modaresen.Domain.Common;

public static class YouTubeLink
{
	private static readonly Regex IdPattern = new Regex("^[A-Za-z0-9_-]{11}$", RegexOptions.Compiled);

	private static readonly Regex[] Patterns = new Regex[5]
	{
		new Regex("youtu\\.be/([A-Za-z0-9_-]{11})", RegexOptions.IgnoreCase | RegexOptions.Compiled),
		new Regex("[?&]v=([A-Za-z0-9_-]{11})", RegexOptions.IgnoreCase | RegexOptions.Compiled),
		new Regex("youtube\\.com/shorts/([A-Za-z0-9_-]{11})", RegexOptions.IgnoreCase | RegexOptions.Compiled),
		new Regex("youtube\\.com/embed/([A-Za-z0-9_-]{11})", RegexOptions.IgnoreCase | RegexOptions.Compiled),
		new Regex("youtube\\.com/live/([A-Za-z0-9_-]{11})", RegexOptions.IgnoreCase | RegexOptions.Compiled)
	};

	public static bool TryParse(string? url, out string videoId)
	{
		videoId = string.Empty;
		if (string.IsNullOrWhiteSpace(url))
		{
			return false;
		}
		string text = url.Trim();
		if (IdPattern.IsMatch(text))
		{
			videoId = text;
			return true;
		}
		Regex[] patterns = Patterns;
		for (int i = 0; i < patterns.Length; i++)
		{
			Match match = patterns[i].Match(text);
			if (match.Success)
			{
				videoId = match.Groups[1].Value;
				return true;
			}
		}
		return false;
	}
}
