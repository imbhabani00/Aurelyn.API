using System.Globalization;
using System.Net;

namespace Aurelyn.Application.Services
{
    public class InvitationEmail
    {
        public string FirstName { get; set; } = "";
        public string? LastName { get; set; }
        public string InvitedEmail { get; set; } = "";
        public string RoleName { get; set; } = "";
        public string InviterName { get; set; } = "";
        public string InviterEmail { get; set; } = "";
        public string InviterRole { get; set; } = "";
        public string Link { get; set; } = "";
        public DateTime ExpiresAt { get; set; }   // UTC
        public int ExpiryHours { get; set; }
    }

    public static class InvitationEmailTemplate
    {
        private static string E(string? value) => WebUtility.HtmlEncode(value ?? "");

        private static string Expiry(InvitationEmail m) =>
            m.ExpiresAt.ToString("dd MMMM yyyy 'at' hh:mm tt 'UTC'", CultureInfo.InvariantCulture);

        public static string Subject(InvitationEmail m) =>
            $"{m.InviterName} invited you to Aurelyn Care";

        public static string Text(InvitationEmail m) =>
            $"Hello {m.FirstName},\n\n" +
            $"{m.InviterName} ({m.InviterRole}, {m.InviterEmail}) has invited you to join Aurelyn Care as {m.RoleName}.\n\n" +
            $"Set your password for {m.InvitedEmail}: {m.Link}\n\n" +
            $"This invitation expires on {Expiry(m)}. If you were not expecting it, ignore this email.";

        public static string Html(InvitationEmail m)
        {
            const string paragraph = "margin:0 0 18px;color:#c4c9ee;font-size:16px;line-height:1.8;";
            const string strong = "color:#ffffff;font-weight:bold;";
            const string accent = "color:#aaa0ff;font-weight:bold;";

            return $@"<!DOCTYPE html>
<html lang=""en"">
<head>
<meta charset=""utf-8"">
<meta name=""viewport"" content=""width=device-width, initial-scale=1"">
<meta name=""color-scheme"" content=""dark"">
</head>
<body style=""margin:0;padding:0;background:#090d19;font-family:'Segoe UI',Arial,sans-serif;"">
<div style=""display:none;max-height:0;overflow:hidden;"">Your Aurelyn Care account is waiting for you.</div>
<table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" bgcolor=""#090d19"">
<tr><td align=""center"" style=""padding:36px 14px;"">
<table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" bgcolor=""#151f35"" style=""max-width:560px;background:#151f35;border:1px solid #2f3d63;border-radius:20px;overflow:hidden;"">

  <tr><td align=""center"" bgcolor=""#6558e8"" style=""background:#6558e8;background-image:linear-gradient(135deg,#5549dc,#8b7cff);padding:38px 28px;"">
    <div style=""color:#e4e1ff;font-size:15px;font-weight:bold;"">Aurelyn Care</div>
    <h1 style=""margin:14px 0 6px;color:#ffffff;font-size:28px;line-height:1.3;"">Welcome, {E(m.FirstName)}</h1>
    <div style=""color:#e4e1ff;font-size:15px;"">Your health, our priority</div>
  </td></tr>

  <tr><td style=""padding:34px 34px 10px;"">
    <p style=""{paragraph}"">Hello {E(m.FirstName)},</p>
    <p style=""{paragraph}"">
      We’re delighted to have you. <span style=""{strong}"">{E(m.InviterName)}</span>, our {E(m.InviterRole)}, has invited you to join
      Aurelyn Care as <span style=""{accent}"">{E(m.RoleName)}</span>.
    </p>
    <p style=""{paragraph}"">
      Your account is ready for <span style=""{strong}"">{E(m.InvitedEmail)}</span>. All that’s left is to choose a password,
      and you can start using the portal.
    </p>
  </td></tr>

  <tr><td align=""center"" style=""padding:8px 34px 30px;"">
    <table role=""presentation"" cellpadding=""0"" cellspacing=""0"">
      <tr><td bgcolor=""#7568f6"" style=""border-radius:30px;"">
        <a href=""{E(m.Link)}"" style=""display:inline-block;padding:15px 42px;color:#ffffff;font-size:16px;font-weight:bold;text-decoration:none;"">Set your password</a>
      </td></tr>
    </table>
  </td></tr>

  <tr><td style=""padding:0 34px 30px;"">
    <p style=""{paragraph}"">
      For your security, this invitation expires on <span style=""{strong}"">{E(Expiry(m))}</span>. Please don’t forward this email.
      If you have any questions, reply to reach {E(m.InviterName)} at
      <a href=""mailto:{E(m.InviterEmail)}"" style=""color:#aaa0ff;"">{E(m.InviterEmail)}</a>.
    </p>
    <p style=""margin:0;color:#c4c9ee;font-size:16px;line-height:1.8;"">Warm regards,<br><span style=""{strong}"">The Aurelyn Care team</span></p>
  </td></tr>

  <tr><td align=""center"" style=""padding:18px 28px;border-top:1px solid #2a3654;color:#8b91b8;font-size:12px;line-height:1.7;"">
    If you weren’t expecting this invitation, you can safely ignore it.<br>
    &copy; {DateTime.UtcNow.Year} Aurelyn Care
  </td></tr>
</table>
</td></tr>
</table>
</body>
</html>";
        }
    }
}