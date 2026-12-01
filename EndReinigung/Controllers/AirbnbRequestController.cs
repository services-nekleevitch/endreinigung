using System.ComponentModel.DataAnnotations;
using System.Text;
using EndReinigung.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using EndReinigung.Models;

namespace EndReinigung.Controllers
{
    /// <summary>
    /// Receives the Airbnb request form (Lovable's AirbnbRequestForm writes to Supabase table airbnb_requests;
    /// here the request is e-mailed to the same recipient as the contact form).
    /// </summary>
    [Route("airbnb-request")]
    public class AirbnbRequestController : Controller
    {
        private readonly IEmailService _emailService;
        private readonly SmtpSettings _smtp;
        private readonly ILogger<AirbnbRequestController> _logger;

        public AirbnbRequestController(IEmailService emailService, IOptions<SmtpSettings> smtpOptions, ILogger<AirbnbRequestController> logger)
        {
            _emailService = emailService;
            _smtp = smtpOptions.Value;
            _logger = logger;
        }

        public class AirbnbRequestModel
        {
            [Required, StringLength(100)] public string Name { get; set; } = "";
            [Required, EmailAddress, StringLength(255)] public string Email { get; set; } = "";
            [StringLength(30)] public string? Phone { get; set; }
            [StringLength(300)] public string? Address { get; set; }
            [StringLength(400)] public string? Message { get; set; }
            public string? ReturnUrl { get; set; }
        }

        [HttpPost("send")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(AirbnbRequestModel model)
        {
            var returnUrl = string.IsNullOrWhiteSpace(model.ReturnUrl) || !Url.IsLocalUrl(model.ReturnUrl) ? "/airbnb-reinigung-zuerich" : model.ReturnUrl;
            var target = returnUrl + "#airbnb-anfrage";

            if (!ModelState.IsValid)
            {
                TempData["Airbnb.Status"] = "invalid";
                return Redirect(target);
            }

            var recipient = !string.IsNullOrWhiteSpace(_smtp.RecipientEmail) ? _smtp.RecipientEmail : _smtp.SenderEmail;
            if (string.IsNullOrWhiteSpace(recipient))
            {
                _logger.LogError("Airbnb request: no recipient email configured.");
                TempData["Airbnb.Status"] = "error";
                return Redirect(target);
            }

            try
            {
                await _emailService.SendContactEmailAsync(recipient, $"Neue Airbnb-Anfrage von {model.Name}", BuildBody(model), model.Email);
                TempData["Airbnb.Status"] = "success";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Airbnb request email send failed for <{Email}>", model.Email);
                TempData["Airbnb.Status"] = "error";
            }
            return Redirect(target);
        }

        private static string BuildBody(AirbnbRequestModel m)
        {
            static string Enc(string? s) => System.Net.WebUtility.HtmlEncode(s ?? "-");
            var sb = new StringBuilder();
            sb.Append("<h2 style=\"font-family:sans-serif;\">Neue Airbnb-Anfrage von der Website</h2>");
            sb.Append("<table style=\"border-collapse:collapse;font-family:sans-serif;font-size:14px;\">");
            void Row(string l, string v) => sb.Append("<tr><td style=\"padding:6px 14px;font-weight:bold;vertical-align:top;\">").Append(l).Append("</td><td style=\"padding:6px 14px;\">").Append(v).Append("</td></tr>");
            Row("Name", Enc(m.Name));
            Row("E-Mail", Enc(m.Email));
            Row("Telefon", Enc(string.IsNullOrWhiteSpace(m.Phone) ? null : m.Phone));
            Row("Adresse der Liegenschaft", Enc(string.IsNullOrWhiteSpace(m.Address) ? null : m.Address));
            Row("Nachricht", Enc(string.IsNullOrWhiteSpace(m.Message) ? null : m.Message).Replace("\n", "<br>"));
            sb.Append("</table>");
            return sb.ToString();
        }
    }
}
