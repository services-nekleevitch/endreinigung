using System.ComponentModel.DataAnnotations;
using System.Text;
using EndReinigung.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using EndReinigung.Models;

namespace EndReinigung.Controllers
{
    /// <summary>
    /// Receives the "Angebot Anfordern" form of the town pages (Lovable components/AngebotForm.tsx writes to
    /// Supabase table airbnb_requests with the service label; here the request is e-mailed like the contact form).
    /// </summary>
    [Route("angebot-request")]
    public class AngebotRequestController : Controller
    {
        private readonly IEmailService _emailService;
        private readonly SmtpSettings _smtp;
        private readonly ILogger<AngebotRequestController> _logger;

        public AngebotRequestController(IEmailService emailService, IOptions<SmtpSettings> smtpOptions, ILogger<AngebotRequestController> logger)
        {
            _emailService = emailService;
            _smtp = smtpOptions.Value;
            _logger = logger;
        }

        public class AngebotRequestModel
        {
            [Required, StringLength(100)] public string Name { get; set; } = "";
            [Required, StringLength(30, MinimumLength = 6)] public string Phone { get; set; } = "";
            [Required, EmailAddress, StringLength(255)] public string Email { get; set; } = "";
            [Required, Range(10, 500)] public int? Area { get; set; }
            [Required, StringLength(300, MinimumLength = 3)] public string Address { get; set; } = "";
            [StringLength(400)] public string? Message { get; set; }
            [StringLength(120)] public string? Service { get; set; }
            public string? ReturnUrl { get; set; }
        }

        [HttpPost("send")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(AngebotRequestModel model)
        {
            var returnUrl = string.IsNullOrWhiteSpace(model.ReturnUrl) || !Url.IsLocalUrl(model.ReturnUrl) ? "/" : model.ReturnUrl;
            var target = returnUrl + "#angebot";

            if (!ModelState.IsValid)
            {
                TempData["Angebot.Status"] = "invalid";
                return Redirect(target);
            }

            var recipient = !string.IsNullOrWhiteSpace(_smtp.RecipientEmail) ? _smtp.RecipientEmail : _smtp.SenderEmail;
            if (string.IsNullOrWhiteSpace(recipient))
            {
                _logger.LogError("Angebot request: no recipient email configured.");
                TempData["Angebot.Status"] = "error";
                return Redirect(target);
            }

            try
            {
                var service = string.IsNullOrWhiteSpace(model.Service) ? "Angebot" : model.Service;
                await _emailService.SendContactEmailAsync(recipient, $"Neue Anfrage ({service}) von {model.Name}", BuildBody(model, service), model.Email);
                TempData["Angebot.Status"] = "success";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Angebot request email send failed for <{Email}>", model.Email);
                TempData["Angebot.Status"] = "error";
            }
            return Redirect(target);
        }

        private static string BuildBody(AngebotRequestModel m, string service)
        {
            static string Enc(string? s) => System.Net.WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(s) ? "-" : s);
            var sb = new StringBuilder();
            sb.Append("<h2 style=\"font-family:sans-serif;\">Neue Angebotsanfrage von der Website</h2>");
            sb.Append("<table style=\"border-collapse:collapse;font-family:sans-serif;font-size:14px;\">");
            void Row(string l, string v) => sb.Append("<tr><td style=\"padding:6px 14px;font-weight:bold;vertical-align:top;\">").Append(l).Append("</td><td style=\"padding:6px 14px;\">").Append(v).Append("</td></tr>");
            Row("Leistung", Enc(service));
            Row("Name", Enc(m.Name));
            Row("Telefon", Enc(m.Phone));
            Row("E-Mail", Enc(m.Email));
            Row("Objektgrösse", Enc(m.Area?.ToString() + " m²"));
            Row("Objektadresse", Enc(m.Address));
            Row("Nachricht", Enc(m.Message).Replace("\n", "<br>"));
            sb.Append("</table>");
            return sb.ToString();
        }
    }
}
