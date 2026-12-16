using System.Net;
using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using TicketBookingApp.Data;
using TicketBookingApp.Data.Interfaces;

namespace TicketBookingApp.Data.Services
{
    public class SmtpEmailService(IConfiguration config, ILogger<SmtpEmailService> logger)
        : IEmailSender<ApplicationUser>, IEmailService
    {
        public string? LastError { get; private set; }

        public async Task SendConfirmationLinkAsync(ApplicationUser user, string email, string confirmationLink)
            => await TrySendAsync(email, "Подтверждение аккаунта",
                $"Подтвердите аккаунт: <a href=\"{confirmationLink}\">перейти по ссылке</a>");

        public async Task SendPasswordResetLinkAsync(ApplicationUser user, string email, string resetLink)
            => await TrySendAsync(email, "Сброс пароля",
                $"Сбросьте пароль: <a href=\"{resetLink}\">перейти по ссылке</a>");

        public async Task SendPasswordResetCodeAsync(ApplicationUser user, string email, string resetCode)
            => await TrySendAsync(email, "Код сброса пароля", $"Ваш код: {resetCode}");

        public async Task SendBookingConfirmationAsync(string toEmail, string userName, Booking booking)
            => await TrySendAsync(toEmail, "Подтверждение брони билетов", BuildBookingBody(userName, booking));

        public async Task<bool> TrySendAsync(string to, string subject, string html)
        {
            LastError = null;
            try
            {
                await SendAsync(to, subject, html);
                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                logger.LogError(ex, "SMTP: сбой отправки на {To}", to);
                return false;
            }
        }

        async Task SendAsync(string to, string subject, string html)
        {
            var smtp = config.GetSection("Smtp");
            if (string.IsNullOrWhiteSpace(smtp["Host"]))
            {
                logger.LogInformation("DEV-EMAIL → {To}: {Html}", to, html);
                LastError = "SMTP не настроен (пустой Smtp:Host) — письмо только в логе.";
                throw new InvalidOperationException(LastError);
            }

            using var client = new SmtpClient(smtp["Host"], int.Parse(smtp["Port"] ?? "587"))
            {
                Credentials = new NetworkCredential(smtp["User"], smtp["Password"]),
                EnableSsl = bool.Parse(smtp["EnableSsl"] ?? "true"),
                Timeout = 15000
            };
            using var msg = new MailMessage(smtp["From"] ?? smtp["User"]!, to, subject, html) { IsBodyHtml = true };
            await client.SendMailAsync(msg);
        }

        static string BuildBookingBody(string userName, Booking b) =>
            $"<h2>Спасибо, {userName}!</h2>" +
            $"<p>Ваша бронь <b>№{b.ConfirmationCode}</b> на событие «{b.Event?.Title}» подтверждена.</p>" +
            $"<p>Билетов: {b.Tickets.Count}. Итого: {b.TotalPrice:N0} руб.</p>" +
            $"<p>Места: {string.Join("; ", b.Tickets.Select(t => t.SeatNumber))}</p>" +
            $"<p>Дата события: {b.Event?.StartsAt:dd.MM.yyyy HH:mm}</p>";
    }
}