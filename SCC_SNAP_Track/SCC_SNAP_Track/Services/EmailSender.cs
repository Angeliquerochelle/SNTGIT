using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace SCC_SNAP_Track.Services;

public class EmailSender(IConfiguration config)
{

    public async Task SendPasswordChangedConfirmationAsync(string toEmail)
    {
        var host = config["Smtp:Host"] ?? throw new InvalidOperationException("Smtp:Host is not configured.");
        var port = int.Parse(config["Smtp:Port"] ?? "587");
        var user = config["Smtp:User"] ?? throw new InvalidOperationException("Smtp:User is not configured.");
        var pass = config["Smtp:Pass"] ?? throw new InvalidOperationException("Smtp:Pass is not configured.");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("SNAP Track — SCC", user));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = "SNAP Track — Your Password Was Changed";

        message.Body = new TextPart("html")
        {
            Text = $"""
            <!DOCTYPE html>
            <html lang="en">
            <body style="margin:0;padding:0;background:#f3f4f6;font-family:'Segoe UI',Arial,sans-serif;">
              <table width="100%" cellpadding="0" cellspacing="0" style="background:#f3f4f6;padding:40px 0;">
                <tr>
                  <td align="center">
                    <table width="480" cellpadding="0" cellspacing="0"
                           style="background:#ffffff;border-radius:12px;overflow:hidden;
                                  box-shadow:0 2px 8px rgba(0,0,0,0.08);">
                      <tr>
                        <td style="background:#1d4ed8;padding:28px 32px;text-align:center;">
                          <p style="margin:0;color:#ffffff;font-size:0.75rem;
                                    letter-spacing:2px;text-transform:uppercase;
                                    font-weight:600;">
                            Southern Christian College
                          </p>
                          <h1 style="margin:4px 0 0;color:#ffffff;font-size:1.5rem;
                                     font-weight:700;letter-spacing:1px;">
                            SNAP TRACK
                          </h1>
                          <p style="margin:4px 0 0;color:#bfdbfe;font-size:0.8rem;">
                            OJT Monitoring System
                          </p>
                        </td>
                      </tr>
                      <tr>
                        <td style="padding:36px 32px 28px;">
                          <p style="margin:0 0 8px;color:#111827;font-size:1rem;font-weight:600;">
                            Password Changed Successfully
                          </p>
                          <p style="margin:0 0 24px;color:#6b7280;font-size:0.9rem;line-height:1.6;">
                            This is a confirmation that the password for your SNAP Track
                            account was just changed. If you made this change, no further
                            action is needed.
                          </p>
                          <p style="margin:0 0 0;color:#b91c1c;font-size:0.9rem;
                                    line-height:1.6;background:#fef2f2;border:1px solid #fecaca;
                                    border-radius:8px;padding:16px;">
                            <strong>Didn't make this change?</strong> Please contact the SNAP Track
                            administrator immediately, as your account may be compromised.
                          </p>
                        </td>
                      </tr>
                      <tr>
                        <td style="background:#f9fafb;padding:16px 32px;
                                   text-align:center;border-top:1px solid #e5e7eb;">
                          <p style="margin:0;color:#9ca3af;font-size:0.75rem;">
                            © 2025 Southern Christian College &nbsp;·&nbsp; SNAP Track
                          </p>
                        </td>
                      </tr>
                    </table>
                  </td>
                </tr>
              </table>
            </body>
            </html>
            """
        };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(user, pass);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }

    public async Task SendPasswordResetAsync(string toEmail, string resetLink)
    {
        var host = config["Smtp:Host"] ?? throw new InvalidOperationException("Smtp:Host is not configured.");
        var port = int.Parse(config["Smtp:Port"] ?? "587");
        var user = config["Smtp:User"] ?? throw new InvalidOperationException("Smtp:User is not configured.");
        var pass = config["Smtp:Pass"] ?? throw new InvalidOperationException("Smtp:Pass is not configured.");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("SNAP Track — SCC", user));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = "SNAP Track — Reset Your Password";

        message.Body = new TextPart("html")
        {
            Text = $"""
                <!DOCTYPE html>
                <html lang="en">
                <body style="margin:0;padding:0;background:#f3f4f6;font-family:'Segoe UI',Arial,sans-serif;">
                  <table width="100%" cellpadding="0" cellspacing="0" style="background:#f3f4f6;padding:40px 0;">
                    <tr>
                      <td align="center">
                        <table width="480" cellpadding="0" cellspacing="0"
                               style="background:#ffffff;border-radius:12px;overflow:hidden;
                                      box-shadow:0 2px 8px rgba(0,0,0,0.08);">
                          <tr>
                            <td style="background:#1d4ed8;padding:28px 32px;text-align:center;">
                              <p style="margin:0;color:#ffffff;font-size:0.75rem;
                                        letter-spacing:2px;text-transform:uppercase;
                                        font-weight:600;">
                                Southern Christian College
                              </p>
                              <h1 style="margin:4px 0 0;color:#ffffff;font-size:1.5rem;
                                         font-weight:700;letter-spacing:1px;">
                                SNAP TRACK
                              </h1>
                              <p style="margin:4px 0 0;color:#bfdbfe;font-size:0.8rem;">
                                OJT Monitoring System
                              </p>
                            </td>
                          </tr>
                          <tr>
                            <td style="padding:36px 32px 28px;">
                              <p style="margin:0 0 8px;color:#111827;font-size:1rem;font-weight:600;">
                                Reset Your Password
                              </p>
                              <p style="margin:0 0 24px;color:#6b7280;font-size:0.9rem;line-height:1.6;">
                                We received a request to reset your SNAP Track password.
                                Click the button below to choose a new one. This link is
                                valid for <strong>30 minutes</strong> and can only be used once.
                              </p>
                              <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                  <td align="center" style="padding:8px 0 4px;">
                                    <a href="{resetLink}"
                                       style="display:inline-block;background:#1d4ed8;color:#ffffff;
                                              text-decoration:none;font-weight:600;font-size:0.95rem;
                                              padding:14px 32px;border-radius:8px;">
                                      Reset Password
                                    </a>
                                  </td>
                                </tr>
                              </table>
                              <p style="margin:20px 0 0;color:#9ca3af;font-size:0.78rem;line-height:1.6;word-break:break-all;">
                                Or copy and paste this link into your browser:<br/>
                                <a href="{resetLink}" style="color:#1d4ed8;">{resetLink}</a>
                              </p>
                              <p style="margin:24px 0 0;color:#9ca3af;font-size:0.8rem;
                                        line-height:1.6;border-top:1px solid #f3f4f6;
                                        padding-top:20px;">
                                If you did not request a password reset, you can safely ignore
                                this email — your password will remain unchanged.
                              </p>
                            </td>
                          </tr>
                          <tr>
                            <td style="background:#f9fafb;padding:16px 32px;
                                       text-align:center;border-top:1px solid #e5e7eb;">
                              <p style="margin:0;color:#9ca3af;font-size:0.75rem;">
                                © 2025 Southern Christian College &nbsp;·&nbsp; SNAP Track
                              </p>
                            </td>
                          </tr>
                        </table>
                      </td>
                    </tr>
                  </table>
                </body>
                </html>
                """
        };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(user, pass);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }

    public async Task SendOtpAsync(string toEmail, string otp)
    {
        var host = config["Smtp:Host"] ?? throw new InvalidOperationException("Smtp:Host is not configured.");
        var port = int.Parse(config["Smtp:Port"] ?? "587");
        var user = config["Smtp:User"] ?? throw new InvalidOperationException("Smtp:User is not configured.");
        var pass = config["Smtp:Pass"] ?? throw new InvalidOperationException("Smtp:Pass is not configured.");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("SNAP Track — SCC", user));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = "SNAP Track — Email Verification Code";

        message.Body = new TextPart("html")
        {
            Text = $"""
                <!DOCTYPE html>
                <html lang="en">
                <body style="margin:0;padding:0;background:#f3f4f6;font-family:'Segoe UI',Arial,sans-serif;">
                  <table width="100%" cellpadding="0" cellspacing="0" style="background:#f3f4f6;padding:40px 0;">
                    <tr>
                      <td align="center">
                        <table width="480" cellpadding="0" cellspacing="0"
                               style="background:#ffffff;border-radius:12px;overflow:hidden;
                                      box-shadow:0 2px 8px rgba(0,0,0,0.08);">

                          <!-- Header -->
                          <tr>
                            <td style="background:#1d4ed8;padding:28px 32px;text-align:center;">
                              <p style="margin:0;color:#ffffff;font-size:0.75rem;
                                        letter-spacing:2px;text-transform:uppercase;
                                        font-weight:600;">
                                Southern Christian College
                              </p>
                              <h1 style="margin:4px 0 0;color:#ffffff;font-size:1.5rem;
                                         font-weight:700;letter-spacing:1px;">
                                SNAP TRACK
                              </h1>
                              <p style="margin:4px 0 0;color:#bfdbfe;font-size:0.8rem;">
                                OJT Monitoring System
                              </p>
                            </td>
                          </tr>

                          <!-- Body -->
                          <tr>
                            <td style="padding:36px 32px 28px;">
                              <p style="margin:0 0 8px;color:#111827;font-size:1rem;font-weight:600;">
                                Email Verification
                              </p>
                              <p style="margin:0 0 24px;color:#6b7280;font-size:0.9rem;line-height:1.6;">
                                Thank you for registering with SNAP Track. Please use the
                                verification code below to activate your account.
                                This code is valid for <strong>60 seconds</strong>.
                              </p>

                              <!-- OTP Box -->
                              <table width="100%" cellpadding="0" cellspacing="0">
                                <tr>
                                  <td align="center"
                                      style="background:#eff6ff;border:2px dashed #93c5fd;
                                             border-radius:8px;padding:20px;">
                                    <p style="margin:0 0 4px;color:#1d4ed8;font-size:0.75rem;
                                              font-weight:600;letter-spacing:2px;
                                              text-transform:uppercase;">
                                      Verification Code
                                    </p>
                                    <p style="margin:0;color:#1d4ed8;font-size:2.5rem;
                                              font-weight:700;letter-spacing:12px;">
                                      {otp}
                                    </p>
                                  </td>
                                </tr>
                              </table>

                              <p style="margin:24px 0 0;color:#9ca3af;font-size:0.8rem;
                                        line-height:1.6;border-top:1px solid #f3f4f6;
                                        padding-top:20px;">
                                If you did not register on SNAP Track, you can safely ignore
                                this email. Do not share this code with anyone.
                              </p>
                            </td>
                          </tr>

                          <!-- Footer -->
                          <tr>
                            <td style="background:#f9fafb;padding:16px 32px;
                                       text-align:center;border-top:1px solid #e5e7eb;">
                              <p style="margin:0;color:#9ca3af;font-size:0.75rem;">
                                © 2025 Southern Christian College &nbsp;·&nbsp; SNAP Track
                              </p>
                            </td>
                          </tr>

                        </table>
                      </td>
                    </tr>
                  </table>
                </body>
                </html>
                """
        };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(host, port, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(user, pass);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }
}