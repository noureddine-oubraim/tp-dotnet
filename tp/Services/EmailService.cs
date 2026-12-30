using System.Globalization;   // format des montants ($)
using System.Net;            // WebUtility.HtmlEncode, NetworkCredential
using System.Net.Mail;       // MailMessage, SmtpClient
using System.Text;           // StringBuilder
using tp.Models;

namespace tp.Services;

// Envoi des emails de la boutique.
// DRY : une seule méthode SendAsync pour tous les emails, et le tableau de commande construit une seule fois.
// - Si "Email:EmailJsPublicKey" est rempli : envoi réel via l'API web d'EmailJS (HTTPS, port 443, jamais bloqué),
//   qui envoie l'email depuis ton compte Gmail.
// - Sinon : l'email est écrit en fichier .eml dans App_Data/Emails (pour tester sans envoyer).
public class EmailService
{
    private readonly HttpClient _http;          // pour appeler l'API EmailJS (fourni par AddHttpClient)
    private readonly IConfiguration _config;    // lit la section "Email" de appsettings.json
    private readonly IWebHostEnvironment _env;  // donne le dossier du projet (pour App_Data/Emails)

    public EmailService(HttpClient http, IConfiguration config, IWebHostEnvironment env)
    {
        _http = http;
        _config = config;
        _env = env;
    }

    // Appelée après la création de la commande : un email au client, un email à l'administrateur.
    public async Task SendOrderEmailsAsync(Order order)
    {
        string orderTable = BuildOrderTable(order);                 // tableau HTML de la commande (construit une seule fois)
        string name = WebUtility.HtmlEncode(order.CustomerName);    // HtmlEncode : évite d'injecter du HTML dans l'email
        string email = WebUtility.HtmlEncode(order.CustomerEmail);

        // 1) Email de confirmation au client
        await SendAsync(
            order.CustomerEmail,
            $"Confirmation de votre commande {order.Number}",
            $"<p>Bonjour {name},</p><p>Merci pour votre achat ! Voici votre commande :</p>{orderTable}");

        // 2) Email de notification à l'admin
        await SendAsync(
            _config["Email:AdminEmail"]!,
            $"Nouvelle commande {order.Number}",
            $"<p>Nouvelle commande de <strong>{name}</strong> ({email}).</p>{orderTable}");
    }

    // Méthode unique d'envoi : choisit le moyen d'envoi selon la configuration.
    public async Task SendAsync(string to, string subject, string htmlContent)
    {
        string html = Layout(subject, htmlContent);   // ajoute l'en-tête "RpMovie" et le style commun

        // EmailJS en priorité (HTTPS, fiable) ; Gmail SMTP seulement si EmailJS n'est pas configuré.
        if (!string.IsNullOrWhiteSpace(_config["Email:EmailJsPublicKey"]))
        {
            await SendWithEmailJsAsync(to, subject, html);   // 1er choix : EmailJS
        }
        else if (!string.IsNullOrWhiteSpace(_config["Email:Password"]))
        {
            await SendWithSmtpAsync(to, subject, html);      // 2e choix : SMTP (si un mot de passe est configuré)
        }
        else
        {
            SaveAsFile(to, subject, html);                   // sinon : fichier .eml (mode test)
        }
    }

    // Envoi réel via Gmail SMTP (port 587 + STARTTLS) avec un "mot de passe d'application" Google (16 caractères).
    private async Task SendWithSmtpAsync(string to, string subject, string html)
    {
        var from = new MailAddress(_config["Email:From"]!, _config["Email:FromName"]);   // expéditeur
        // using : libère automatiquement les ressources à la fin
        using var mail = new MailMessage(from, new MailAddress(to)) { Subject = subject, Body = html, IsBodyHtml = true };
        using var client = new SmtpClient(_config["Email:Host"], int.Parse(_config["Email:Port"] ?? "587"))
        {
            EnableSsl = true,                // connexion chiffrée
            UseDefaultCredentials = false,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            // Le mot de passe d'application s'affiche avec des espaces : on les retire.
            Credentials = new NetworkCredential(_config["Email:UserName"], _config["Email:Password"]!.Replace(" ", ""))
        };
        await client.SendMailAsync(mail);   // envoi
    }

    // Envoi réel : une simple requête HTTP POST vers l'API d'EmailJS (https://www.emailjs.com/docs/rest-api/send/).
    // Le modèle (template) EmailJS utilise les variables {{to_email}}, {{subject}} et {{{html}}}.
    private async Task SendWithEmailJsAsync(string to, string subject, string html)
    {
        // Corps JSON attendu par EmailJS (objet anonyme converti en JSON)
        var body = new
        {
            service_id = _config["Email:EmailJsServiceId"],
            template_id = _config["Email:EmailJsTemplateId"],
            user_id = _config["Email:EmailJsPublicKey"],
            accessToken = _config["Email:EmailJsPrivateKey"],
            template_params = new   // variables utilisées dans le modèle d'email EmailJS
            {
                to_email = to,
                subject = subject,
                html = html
            }
        };

        // Requête POST en HTTPS avec le JSON
        HttpResponseMessage response = await _http.PostAsJsonAsync("https://api.emailjs.com/api/v1.0/email/send", body);

        if (!response.IsSuccessStatusCode)   // EmailJS a refusé : on lève une exception (attrapée dans Checkout)
        {
            string details = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException($"EmailJS a refusé l'email (code {(int)response.StatusCode}) : {details}");
        }
    }

    // Mode test : l'email est écrit en fichier .eml (double-clic pour l'ouvrir dans Outlook).
    private void SaveAsFile(string to, string subject, string html)
    {
        string folder = Path.Combine(_env.ContentRootPath, "App_Data", "Emails");   // dossier de destination
        Directory.CreateDirectory(folder);                                             // le crée s'il n'existe pas

        using var mail = new MailMessage(_config["Email:From"]!, to, subject, html) { IsBodyHtml = true };
        using var client = new SmtpClient
        {
            DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,   // au lieu d'envoyer : écrit un fichier
            PickupDirectoryLocation = folder
        };
        client.Send(mail);   // crée le fichier .eml
    }

    // Mise en page commune à tous les emails.
    private static string Layout(string title, string content)
    {
        return $"""
            <div style="font-family:Segoe UI,Arial,sans-serif;background:#f4f5f7;padding:24px">
              <div style="max-width:600px;margin:auto;background:#ffffff;border-radius:8px;overflow:hidden">
                <div style="background:#191919;color:#ffffff;padding:16px 24px;font-size:20px;font-weight:bold">RpMovie</div>
                <div style="padding:24px;color:#191919">
                  <h2 style="margin-top:0">{WebUtility.HtmlEncode(title)}</h2>
                  {content}
                </div>
              </div>
            </div>
            """;
    }

    // Construit le tableau HTML de la commande (une ligne par film + le total).
    private static string BuildOrderTable(Order order)
    {
        var money = CultureInfo.GetCultureInfo("en-US");   // montants au format $
        var rows = new StringBuilder();                    // StringBuilder : concaténation efficace

        foreach (var line in order.Lines)   // une ligne <tr> par film
        {
            rows.Append($"<tr><td style=\"padding:6px\">{WebUtility.HtmlEncode(line.Title)}</td>" +
                        $"<td style=\"padding:6px;text-align:center\">{line.Quantity}</td>" +
                        $"<td style=\"padding:6px;text-align:right\">{line.LineTotal.ToString("C", money)}</td></tr>");
        }

        return $"""
            <p><strong>Commande :</strong> {order.Number}</p>
            <table style="width:100%;border-collapse:collapse">
              <tr style="background:#f4f5f7"><th style="padding:6px;text-align:left">Film</th><th>Qté</th><th style="padding:6px;text-align:right">Total</th></tr>
              {rows}
              <tr><td colspan="2" style="padding:6px;text-align:right"><strong>Total</strong></td>
                  <td style="padding:6px;text-align:right"><strong>{order.Total.ToString("C", money)}</strong></td></tr>
            </table>
            """;
    }
}
