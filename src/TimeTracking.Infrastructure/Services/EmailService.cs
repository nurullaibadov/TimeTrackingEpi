using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using TimeTracking.Application.Interfaces.Services;
namespace TimeTracking.Infrastructure.Services;
public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    public EmailService(IConfiguration config) { _config=config; }
    private async Task SendAsync(string toEmail, string toName, string subject, string html)
    {
        var msg=new MimeMessage();
        msg.From.Add(new MailboxAddress(_config["Email:SenderName"],"noreply@timetracker.com"));
        msg.To.Add(new MailboxAddress(toName,toEmail));
        msg.Subject=subject;
        msg.Body=new BodyBuilder{HtmlBody=html}.ToMessageBody();
        using var client=new SmtpClient();
        await client.ConnectAsync(_config["Email:SmtpHost"],int.Parse(_config["Email:SmtpPort"]??"587"),SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(_config["Email:Username"],_config["Email:Password"]);
        await client.SendAsync(msg);
        await client.DisconnectAsync(true);
    }
    public Task SendWelcomeEmailAsync(string email, string firstName) => SendAsync(email,firstName,"Welcome to TimeTracker",$"<h2>Welcome, {firstName}!</h2><p>Your account is ready.</p>");
    public Task SendPasswordResetEmailAsync(string email, string token, string firstName) { var url=$"{_config["AppSettings:FrontendUrl"]}/reset-password?token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(email)}"; return SendAsync(email,firstName,"Reset Password",$"<p>Hi {firstName}, <a href='{url}'>click here</a> to reset. Expires in 1 hour.</p>"); }
    public Task SendEmailVerificationAsync(string email, string token, string firstName) { var url=$"{_config["AppSettings:FrontendUrl"]}/verify-email?token={Uri.EscapeDataString(token)}&email={Uri.EscapeDataString(email)}"; return SendAsync(email,firstName,"Verify Email",$"<p>Hi {firstName}, <a href='{url}'>verify here</a>.</p>"); }
    public Task SendTimeEntryApprovedEmailAsync(string email, string desc) => SendAsync(email,"","Time Entry Approved",$"<p>Your entry <b>{desc}</b> was approved.</p>");
    public Task SendTimeEntryRejectedEmailAsync(string email, string desc, string reason) => SendAsync(email,"","Time Entry Rejected",$"<p>Your entry <b>{desc}</b> was rejected. Reason: {reason}</p>");
}
