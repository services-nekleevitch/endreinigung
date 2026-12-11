using System.Text;
using EndReinigung.Models;
using EndReinigung.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace EndReinigung.Controllers
{
    [Route("calculator")]
    public class CalculatorController : Controller
    {
        private readonly IEmailService _emailService;
        private readonly SmtpSettings _smtp;
        private readonly ILogger<CalculatorController> _logger;

        public CalculatorController(
            IEmailService emailService,
            IOptions<SmtpSettings> smtpOptions,
            ILogger<CalculatorController> logger)
        {
            _emailService = emailService;
            _smtp = smtpOptions.Value;
            _logger = logger;
        }

        [HttpPost("book")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book([FromForm] BookingViewModel model)
        {
            // Form posts go to /calculator/book (German route); the language is taken from the page the user came from.
            var en = IsEnglishReferer();

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(kv => kv.Value?.Errors.Count > 0)
                    .ToDictionary(kv => kv.Key, kv => kv.Value!.Errors.Select(e => e.ErrorMessage).ToArray());
                _logger.LogWarning(
                    "Booking rejected (validation) for {FirstName} {LastName} <{Email}> service={Service} {Property}/{Rooms} ZIP {Zip} date={CleaningDate}: {Errors}",
                    model.FirstName, model.LastName, model.Email, model.Service, model.PropertyType, model.RoomSize, model.ZipCode,
                    model.CleaningDate?.ToString("yyyy-MM-dd"),
                    string.Join("; ", errors.Select(e => $"{e.Key}=[{string.Join(", ", e.Value)}]")));
                return BadRequest(new { ok = false, errors });
            }

            // Authoritative server price — never trust client value for anything sensitive.
            var authoritativePrice = PriceCalculator.Compute(model);
            if (authoritativePrice <= 0m)
            {
                _logger.LogWarning(
                    "Booking rejected (no price) for <{Email}> service={Service} {Property}/{Rooms} — PriceCalculator returned {Price}",
                    model.Email, model.Service, model.PropertyType, model.RoomSize, authoritativePrice);
                return BadRequest(new { ok = false, errors = new { RoomSize = new[] { en ? "Invalid apartment size." : "Ungültige Wohnungsgrösse." } } });
            }

            var bookingNumber = $"ZR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";

            _logger.LogInformation(
                "Booking {BookingNumber}: {FirstName} {LastName} <{Email}> {Property}/{Rooms} ZIP {Zip} -> CHF {Price}",
                bookingNumber, model.FirstName, model.LastName, model.Email, model.PropertyType, model.RoomSize,
                model.ZipCode, authoritativePrice);

            // DB persistence is disabled for now; rely entirely on email until re-enabled.
            // Ops notification to info@
            var opsRecipient = !string.IsNullOrWhiteSpace(_smtp.RecipientEmail) ? _smtp.RecipientEmail : _smtp.SenderEmail;
            if (!string.IsNullOrWhiteSpace(opsRecipient))
            {
                var servicePrefix = model.Service == "baureinigung" ? "Baureinigung — " : "";
                var subject = $"{servicePrefix}Buchung {bookingNumber} — {model.FirstName} {model.LastName} — CHF {authoritativePrice:N0}";
                var body = BuildOpsNotificationEmail(model, authoritativePrice, bookingNumber);
                try
                {
                    await _emailService.SendContactEmailAsync(opsRecipient, subject, body, model.Email);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ops notification email failed for {BookingNumber} — customer <{Email}> was shown an error and the booking is LOST unless retried", bookingNumber, model.Email);
                    return StatusCode(500, new { ok = false, error = en ? "Your booking could not be sent. Please try again." : "Buchung konnte nicht gesendet werden. Bitte versuchen Sie es erneut." });
                }
            }
            else
            {
                _logger.LogError("Calculator booking: no recipient email configured.");
                return StatusCode(500, new { ok = false, error = "Email configuration missing." });
            }

            // Customer confirmation — best-effort
            if (!string.IsNullOrWhiteSpace(model.Email))
            {
                var custSubject = en
                    ? $"Your booking confirmation {bookingNumber} — Zürich Endreinigung"
                    : $"Ihre Buchungsbestätigung {bookingNumber} — Zürich Endreinigung";
                var custBody = BuildCustomerConfirmationEmail(model, authoritativePrice, bookingNumber, en);
                try
                {
                    await _emailService.SendContactEmailAsync(model.Email, custSubject, custBody);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Customer confirmation email failed for {BookingNumber} (customer address {Email})", bookingNumber, model.Email);
                    // Do not fail the booking — ops already got their copy.
                }
            }

            _logger.LogInformation("Booking {BookingNumber} completed successfully", bookingNumber);

            return Ok(new
            {
                ok = true,
                bookingId = bookingNumber,
                total = authoritativePrice,
                cleaningDate = model.CleaningDate?.ToString("yyyy-MM-dd"),
            });
        }

        private bool IsEnglishReferer()
        {
            var referer = Request.Headers.Referer.ToString();
            return Uri.TryCreate(referer, UriKind.Absolute, out var uri) && LocalizedRoutes.IsEnglishPath(uri.AbsolutePath);
        }

        private static string BuildOpsNotificationEmail(BookingViewModel m, decimal total, string bookingId)
        {
            var sb = new StringBuilder();
            sb.Append($"<h2 style=\"font-family:sans-serif;\">Neue Buchung {Enc(bookingId)}</h2>");
            sb.Append("<h3 style=\"font-family:sans-serif;\">Objekt</h3>");
            sb.Append("<table style=\"border-collapse:collapse;font-family:sans-serif;font-size:14px;\">");
            Row(sb, "Objekttyp", m.PropertyType == "house" ? "Haus" : "Wohnung");
            Row(sb, "Grösse", $"{m.RoomSize} Zimmer");
            Row(sb, "PLZ", m.ZipCode);
            sb.Append("</table>");

            sb.Append("<h3 style=\"font-family:sans-serif;margin-top:16px;\">Extras</h3>");
            sb.Append("<table style=\"border-collapse:collapse;font-family:sans-serif;font-size:14px;\">");
            if (m.Basement) Row(sb, "Estrich", $"+CHF {PriceCalculator.PriceBasement:N0}");
            if (m.Bauschutt) Row(sb, "Bauschutt-Entsorgung", $"+CHF {BaureinigungPricing.PriceBauschutt:N0}");
            if (m.Fassade) Row(sb, "Fassadenreinigung", $"+CHF {BaureinigungPricing.PriceFassade:N0}");
            if (m.Balcony > 0) Row(sb, $"Extra Balkon / Terrasse ({m.Balcony}×)", $"+CHF {m.Balcony * PriceCalculator.PriceBalcony:N0}");
            if (m.UtilityBalcony > 0) Row(sb, $"Nebenbalkon ({m.UtilityBalcony}×)", $"+CHF {m.UtilityBalcony * PriceCalculator.PriceUtilityBalcony:N0}");
            if (m.Bath > 0) Row(sb, $"Anzahl Badezimmer ({m.Bath}×)", $"+CHF {m.Bath * PriceCalculator.PriceBath:N0}");
            if (m.Wc > 0) Row(sb, $"Separates WC ({m.Wc}×)", $"+CHF {m.Wc * PriceCalculator.PriceWc:N0}");
            if (m.Carpet > 0) Row(sb, $"Teppich Shampoo-Reinigung ({m.Carpet} Zimmer)", $"+CHF {m.Carpet * PriceCalculator.PriceCarpet:N0}");
            if (m.BalconyPressure > 0) Row(sb, $"Balkon / Terrasse Hochdruckreinigung ({m.BalconyPressure}×)", $"+CHF {m.BalconyPressure * PriceCalculator.PriceBalconyPressure:N0}");
            if (m.GaragePressure > 0) Row(sb, $"Garage / Carport Hochdruckreinigung ({m.GaragePressure}×)", $"+CHF {m.GaragePressure * PriceCalculator.PriceGaragePressure:N0}");
            sb.Append("</table>");

            sb.Append("<h3 style=\"font-family:sans-serif;margin-top:16px;\">Termine</h3>");
            sb.Append("<table style=\"border-collapse:collapse;font-family:sans-serif;font-size:14px;\">");
            Row(sb, "Reinigungstermin", m.CleaningDate?.ToString("dd.MM.yyyy") ?? "-");
            if (m.Service != "baureinigung")
            {
                if (m.HandoverDateNotFixed)
                {
                    Row(sb, "Übergabe", "Datum noch nicht fix");
                }
                else
                {
                    Row(sb, "Übergabetermin", m.HandoverDate?.ToString("dd.MM.yyyy") ?? "-");
                    Row(sb, "Übergabezeit", m.HandoverTime ?? "-");
                }
            }
            sb.Append("</table>");

            sb.Append("<h3 style=\"font-family:sans-serif;margin-top:16px;\">Kundendaten</h3>");
            sb.Append("<table style=\"border-collapse:collapse;font-family:sans-serif;font-size:14px;\">");
            Row(sb, "Name", Enc($"{m.FirstName} {m.LastName}"));
            Row(sb, "E-Mail", Enc(m.Email));
            Row(sb, "Telefon", Enc(m.Phone));
            Row(sb, "Adresse", Enc($"{m.CustomerStreet}, {m.CustomerPlz} {m.CustomerCity}"));
            var objStreet = m.SameAsCustomer ? m.CustomerStreet : m.ObjectStreet;
            var objPlz = m.SameAsCustomer ? m.CustomerPlz : m.ObjectPlz;
            var objCity = m.SameAsCustomer ? m.CustomerCity : m.ObjectCity;
            Row(sb, "Objektadresse", Enc($"{objStreet}, {objPlz} {objCity}"));
            Row(sb, "Zahlungsmethode", Enc(m.PaymentMethod));
            if (!string.IsNullOrWhiteSpace(m.Notes))
            {
                Row(sb, "Anmerkungen", Enc(m.Notes).Replace("\n", "<br>"));
            }
            sb.Append("</table>");

            sb.Append($"<h3 style=\"font-family:sans-serif;margin-top:16px;color:#0a7a2f;\">Total: CHF {total:N0}</h3>");
            if (total != m.QuotedTotal)
            {
                sb.Append($"<p style=\"color:#b45309;font-family:sans-serif;font-size:13px;\">Hinweis: Clientpreis ({m.QuotedTotal:N0}) weicht vom Serverpreis ab.</p>");
            }
            return sb.ToString();
        }

        private static string BuildCustomerConfirmationEmail(BookingViewModel m, decimal total, string bookingNumber, bool en)
        {
            string T(string de, string enText) => en ? enText : de;
            var propertyLabel = m.PropertyType == "house" ? T("Haus", "House") : T("Wohnung", "Apartment");
            var cleaningDate = m.CleaningDate?.ToString("dd.MM.yyyy") ?? T("wird bestätigt", "to be confirmed");

            var sb = new StringBuilder();
            sb.Append("<div style=\"font-family:-apple-system,Segoe UI,Roboto,sans-serif;max-width:560px;margin:0 auto;color:#1a1a1a;\">");
            sb.Append("<div style=\"background:linear-gradient(135deg,#1e4a8a,#2a66b8);padding:28px 32px;color:white;border-radius:8px 8px 0 0;\">");
            sb.Append("<h1 style=\"margin:0;font-size:22px;font-weight:700;\">" + T("Vielen Dank für Ihre Buchung!", "Thank you for your booking!") + "</h1>");
            sb.Append($"<p style=\"margin:8px 0 0;opacity:0.9;font-size:14px;\">{T("Buchungsnummer", "Booking number")}: <strong>{Enc(bookingNumber)}</strong></p>");
            sb.Append("</div>");

            sb.Append("<div style=\"padding:28px 32px;background:#ffffff;border:1px solid #e5e7eb;border-top:none;\">");
            sb.Append($"<p>{T("Hallo", "Hello")} {Enc(m.FirstName)} {Enc(m.LastName)},</p>");
            sb.Append("<p>" + T("wir haben Ihre Anfrage erhalten. Ein Mitarbeiter meldet sich innerhalb von 24 Stunden mit der Terminbestätigung bei Ihnen.", "we have received your request. A team member will contact you within 24 hours to confirm your appointment.") + "</p>");

            sb.Append("<h2 style=\"font-size:16px;margin:24px 0 12px;color:#1e4a8a;\">" + T("Ihre Buchung im Überblick", "Your booking at a glance") + "</h2>");
            sb.Append("<table style=\"border-collapse:collapse;width:100%;font-size:14px;\">");
            Row(sb, T("Objekt", "Property"), $"{propertyLabel} • {Enc(m.RoomSize)} " + T("Zimmer", "rooms"));
            Row(sb, T("Adresse", "Address"), Enc($"{m.CustomerStreet}, {m.CustomerPlz} {m.CustomerCity}"));
            Row(sb, T("Reinigungstermin", "Cleaning date"), cleaningDate);
            if (!m.HandoverDateNotFixed && m.HandoverDate.HasValue)
            {
                var handover = m.HandoverDate.Value.ToString("dd.MM.yyyy");
                if (!string.IsNullOrWhiteSpace(m.HandoverTime)) handover += $", {Enc(m.HandoverTime)}";
                Row(sb, T("Übergabe", "Handover"), handover);
            }
            Row(sb, T("Zahlungsart", "Payment method"), PaymentLabel(m.PaymentMethod, en));
            sb.Append("</table>");

            var hasExtras = m.Basement || m.Bauschutt || m.Fassade
                            || m.Balcony > 0 || m.UtilityBalcony > 0 || m.Bath > 0 || m.Wc > 0
                            || m.Carpet > 0 || m.BalconyPressure > 0 || m.GaragePressure > 0;
            if (hasExtras)
            {
                sb.Append("<h2 style=\"font-size:16px;margin:24px 0 12px;color:#1e4a8a;\">" + T("Gewählte Extras", "Selected extras") + "</h2>");
                sb.Append("<table style=\"border-collapse:collapse;width:100%;font-size:14px;\">");
                if (m.Basement) Row(sb, T("Estrich", "Attic / loft"), $"CHF {PriceCalculator.PriceBasement:N0}");
                if (m.Bauschutt) Row(sb, T("Bauschutt-Entsorgung", "Construction debris disposal"), $"CHF {BaureinigungPricing.PriceBauschutt:N0}");
                if (m.Fassade) Row(sb, T("Fassadenreinigung", "Facade cleaning"), $"CHF {BaureinigungPricing.PriceFassade:N0}");
                if (m.Balcony > 0) Row(sb, T($"Extra Balkon / Terrasse ({m.Balcony}×)", $"Extra balcony / terrace ({m.Balcony}×)"), $"CHF {m.Balcony * PriceCalculator.PriceBalcony:N0}");
                if (m.UtilityBalcony > 0) Row(sb, T($"Nebenbalkon ({m.UtilityBalcony}×)", $"Secondary balcony ({m.UtilityBalcony}×)"), $"CHF {m.UtilityBalcony * PriceCalculator.PriceUtilityBalcony:N0}");
                if (m.Bath > 0) Row(sb, T($"Zusätzliche Badezimmer ({m.Bath}×)", $"Additional bathrooms ({m.Bath}×)"), $"CHF {m.Bath * PriceCalculator.PriceBath:N0}");
                if (m.Wc > 0) Row(sb, T($"Separates WC ({m.Wc}×)", $"Separate WC ({m.Wc}×)"), $"CHF {m.Wc * PriceCalculator.PriceWc:N0}");
                if (m.Carpet > 0) Row(sb, T($"Teppich-Shampoo ({m.Carpet} Zimmer)", $"Carpet shampooing ({m.Carpet} rooms)"), $"CHF {m.Carpet * PriceCalculator.PriceCarpet:N0}");
                if (m.BalconyPressure > 0) Row(sb, T($"Balkon Hochdruckreinigung ({m.BalconyPressure}×)", $"Balcony pressure washing ({m.BalconyPressure}×)"), $"CHF {m.BalconyPressure * PriceCalculator.PriceBalconyPressure:N0}");
                if (m.GaragePressure > 0) Row(sb, T($"Garage Hochdruckreinigung ({m.GaragePressure}×)", $"Garage pressure washing ({m.GaragePressure}×)"), $"CHF {m.GaragePressure * PriceCalculator.PriceGaragePressure:N0}");
                sb.Append("</table>");
            }

            sb.Append("<div style=\"margin-top:24px;padding:16px;background:#ecfdf5;border-left:4px solid #0a7a2f;border-radius:4px;\">");
            sb.Append($"<div style=\"font-size:13px;color:#065f2b;margin-bottom:4px;\">{T("Fixpreis inkl. Abnahmegarantie", "Fixed price incl. handover guarantee")}</div>");
            sb.Append($"<div style=\"font-size:24px;font-weight:700;color:#065f2b;\">CHF {total:N0}</div>");
            sb.Append("</div>");

            sb.Append("<h2 style=\"font-size:16px;margin:24px 0 12px;color:#1e4a8a;\">" + T("Was passiert jetzt?", "What happens next?") + "</h2>");
            sb.Append("<ol style=\"padding-left:20px;margin:0;font-size:14px;line-height:1.6;\">");
            sb.Append("<li>" + T("Wir prüfen Ihre Anfrage und melden uns innerhalb von 24 h mit der Terminbestätigung.", "We review your request and contact you within 24 hours to confirm the appointment.") + "</li>");
            sb.Append("<li>" + T("Am Reinigungstag erscheint unser Team pünktlich vor Ort.", "On the cleaning day our team arrives on time.") + "</li>");
            sb.Append("<li>" + T("Bei der Übergabe sind wir persönlich dabei — und reinigen bei Beanstandungen kostenlos nach.", "We attend the handover in person — and re-clean free of charge if anything is objected to.") + "</li>");
            sb.Append("</ol>");

            sb.Append("<div style=\"margin-top:28px;padding-top:20px;border-top:1px solid #e5e7eb;font-size:13px;color:#6b7280;\">");
            sb.Append("<p style=\"margin:0 0 8px;\"><strong>" + T("Fragen?", "Questions?") + "</strong> " + T("Antworten Sie einfach auf diese E-Mail oder rufen Sie uns an:", "Simply reply to this email or call us:") + "</p>");
            sb.Append("<p style=\"margin:0;\">📞 <a href=\"tel:+41765017738\" style=\"color:#1e4a8a;text-decoration:none;\">+41 76 501 77 38</a> &nbsp;·&nbsp; ✉️ <a href=\"mailto:info@zurich-endreinigung.ch\" style=\"color:#1e4a8a;text-decoration:none;\">info@zurich-endreinigung.ch</a></p>");
            sb.Append("</div>");

            sb.Append("<p style=\"margin-top:24px;font-size:13px;color:#6b7280;\">" + T("Herzliche Grüsse<br><strong>Ihr Team von Zürich Endreinigung</strong>", "Kind regards<br><strong>Your Zürich Endreinigung team</strong>") + "</p>");
            sb.Append("</div></div>");
            return sb.ToString();
        }

        private static string PaymentLabel(string method, bool en = false) => method switch
        {
            // Customers pay after the cleaning has been approved (AGB § 4).
            "twint" => en ? "TWINT, after approval" : "TWINT, nach der Abnahme",
            "bank" => en ? "Bank transfer, after approval" : "Banküberweisung, nach der Abnahme",
            "cash" => en ? "Cash, after approval" : "Barzahlung, nach der Abnahme",
            _ => method ?? "-"
        };

        private static void Row(StringBuilder sb, string label, string value)
        {
            sb.Append("<tr><td style=\"padding:4px 14px 4px 0;font-weight:bold;vertical-align:top;\">");
            sb.Append(Enc(label));
            sb.Append("</td><td style=\"padding:4px 0;\">");
            sb.Append(value);
            sb.Append("</td></tr>");
        }

        private static string Enc(string s) => System.Net.WebUtility.HtmlEncode(s ?? "");
    }
}
