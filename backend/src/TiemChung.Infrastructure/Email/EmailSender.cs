using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using TiemChung.Application.Common.Interfaces;

namespace TiemChung.Infrastructure.Email;

public class SmtpOptions
{
    public const string Section = "Smtp";

    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string User { get; set; } = "";
    /// <summary>Gmail: dùng App Password, đặt bằng user-secrets.</summary>
    public string Password { get; set; } = "";
    public string From { get; set; } = "";

    public bool DaCauHinh => !string.IsNullOrEmpty(User) && !string.IsNullOrEmpty(Password);
}

/// <summary>Gửi email qua SMTP. Chưa cấu hình SMTP thì chỉ ghi nội dung ra log (môi trường phát triển).</summary>
public class EmailSender(IOptions<SmtpOptions> options, ILogger<EmailSender> logger) : IEmailSender
{
    private readonly SmtpOptions _opt = options.Value;

    public bool DaCauHinh => _opt.DaCauHinh;

    public async Task GuiAsync(string den, string tieuDe, string noiDung, CancellationToken ct = default)
    {
        if (!_opt.DaCauHinh)
        {
            logger.LogWarning("[EMAIL – chưa cấu hình SMTP] Tới: {Den} | {TieuDe}\n{NoiDung}", den, tieuDe, noiDung);
            return;
        }

        var msg = new MimeMessage();
        msg.From.Add(MailboxAddress.Parse(string.IsNullOrEmpty(_opt.From) ? _opt.User : _opt.From));
        msg.To.Add(MailboxAddress.Parse(den));
        msg.Subject = tieuDe;
        msg.Body = new TextPart("plain") { Text = noiDung };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_opt.Host, _opt.Port, SecureSocketOptions.StartTls, ct);
        await smtp.AuthenticateAsync(_opt.User, _opt.Password, ct);
        await smtp.SendAsync(msg, ct);
        await smtp.DisconnectAsync(true, ct);
    }
}
