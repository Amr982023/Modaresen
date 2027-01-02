using System.Net;

namespace Modaresen.Application.Features.StudentAccounts.Commands;

public static class EmailTemplates
{
	/// <summary>A plain notification: a heading, one paragraph, and a link back to the site.</summary>
	public static string Notice(string displayName, string heading, string body, string linkText, string linkUrl)
	{
		return $"<div dir=\"rtl\" style=\"font-family:Tahoma,Arial,sans-serif;line-height:1.9;color:#0E2438\">\n  <h2 style=\"color:#0A2A43\">أهلا\u064b {WebUtility.HtmlEncode(displayName)}</h2>\n  <h3 style=\"color:#0A2A43\">{WebUtility.HtmlEncode(heading)}</h3>\n  <p>{WebUtility.HtmlEncode(body)}</p>\n  <p style=\"margin:22px 0\">\n    <a href=\"{linkUrl}\" style=\"background:#0B9E8A;color:#fff;padding:12px 22px;border-radius:10px;text-decoration:none;font-weight:bold\">{WebUtility.HtmlEncode(linkText)}</a>\n  </p>\n  <p style=\"color:#516372;font-size:13px\">وصلتك الرسالة دي لأن فيه حساب على مدرسين بورسعيد بالبريد ده.</p>\n</div>";
	}

	public static string ResetPassword(string displayName, string token, string role)
	{
		return $"<div dir=\"rtl\" style=\"font-family:Tahoma,Arial,sans-serif;line-height:1.9;color:#0E2438\">\n  <h2 style=\"color:#0A2A43\">أهلا\u064b {WebUtility.HtmlEncode(displayName)}</h2>\n  <p>وصلنا طلب إنك تغيّر كلمة السر. اضغط على الزرار ده واختار كلمة سر جديدة.</p>\n  <p style=\"margin:22px 0\">\n    <a href=\"https://modaresen-app.vercel.app/reset?token={token}&role={role}\"\n       style=\"background:#0B9E8A;color:#fff;padding:12px 22px;border-radius:10px;text-decoration:none;font-weight:bold\">\n      اختيار كلمة سر جديدة\n    </a>\n  </p>\n  <p style=\"color:#516372;font-size:13px\">الرابط صالح لمدة ساعة. لو مش انت اللي طلبت التغيير، تجاهل الرسالة وكلمة سرك هتفضل زي ما هي.</p>\n</div>";
	}

	public static string Verify(string displayName, string token)
	{
		return $"<div dir=\"rtl\" style=\"font-family:Tahoma,Arial,sans-serif;line-height:1.9;color:#0E2438\">\n  <h2 style=\"color:#0A2A43\">أهلا\u064b {WebUtility.HtmlEncode(displayName)}</h2>\n  <p>اضغط على الزرار ده علشان تأكد بريدك وتقدر تبعت طلبات وتكتب تقييمات على مدرسين بورسعيد.</p>\n  <p style=\"margin:22px 0\">\n    <a href=\"https://modaresen-app.vercel.app/verify?token={token}\"\n       style=\"background:#0B9E8A;color:#fff;padding:12px 22px;border-radius:10px;text-decoration:none;font-weight:bold\">\n      تأكيد البريد\n    </a>\n  </p>\n  <p style=\"color:#516372;font-size:13px\">الرابط صالح لمدة يومين. لو مش انت اللي عملت الحساب، تجاهل الرسالة.</p>\n</div>";
	}
}
