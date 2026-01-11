using Amazon.Lambda.Core;
using Amazon.SimpleEmail;
using Amazon.SimpleEmail.Model;
using System.Net.Http;
using System.Text.Json;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

[assembly: LambdaSerializer(
    typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace WeekendEventsLambdaNew;

public class Function
{
    private static readonly HttpClient httpClient = new HttpClient();

    public async Task<object> FunctionHandler(object input, ILambdaContext context)
    {
        var apiKey = Environment.GetEnvironmentVariable("TICKETMASTER_API_KEY");
        var fromEmail = Environment.GetEnvironmentVariable("EMAIL_FROM");
        var toEmail = Environment.GetEnvironmentVariable("EMAIL_TO");
        var region = Environment.GetEnvironmentVariable("AWS_REGION");

        if (string.IsNullOrWhiteSpace(apiKey) ||
            string.IsNullOrWhiteSpace(fromEmail) ||
            string.IsNullOrWhiteSpace(toEmail) ||
            string.IsNullOrWhiteSpace(region))
        {
            return new { error = "Missing required environment variables" };
        }

        // 1. Call Ticketmaster API (working URL)
        string url =
            "https://app.ticketmaster.com/discovery/v2/events" +
            "?apikey=" + apiKey +
            "&locale=*";

        context.Logger.LogLine("Calling Ticketmaster API");

        var response = await httpClient.GetAsync(url);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            context.Logger.LogLine($"Ticketmaster failed: {response.StatusCode}");
            return new { error = "Ticketmaster API failed" };
        }

        using var document = JsonDocument.Parse(body);

        var events = new List<(string Name, string Date, string Url)>();

        if (document.RootElement.TryGetProperty("_embedded", out var embedded) &&
            embedded.TryGetProperty("events", out var eventsArray))
        {
            foreach (var e in eventsArray.EnumerateArray())
            {
                events.Add((
                    Name: e.GetProperty("name").GetString() ?? "N/A",
                    Date: e.GetProperty("dates")
                            .GetProperty("start")
                            .GetProperty("localDate")
                            .GetString() ?? "N/A",
                    Url: e.GetProperty("url").GetString() ?? ""
                ));
            }
        }

        // 2. Build email content
        var emailBody = "🎟️ Ticketmaster Events Update\n\n";

        foreach (var ev in events.Take(10))
        {
            emailBody +=
                $"• {ev.Name}\n" +
                $"  Date: {ev.Date}\n" +
                $"  Link: {ev.Url}\n\n";
        }

        // 3. Send email via SES (UNCHANGED)
        await SendEmailAsync(
            subject: "🎫 Ticketmaster Events",
            body: emailBody,
            from: fromEmail,
            to: toEmail,
            region: region,
            context: context
        );

        // 4. Build WhatsApp message (shorter)
        var whatsappMessage = "🎟️ Ticketmaster Events\n\n";

        foreach (var ev in events.Take(5))
        {
            whatsappMessage +=
                $"• {ev.Name}\n" +
                $"📅 {ev.Date}\n" +
                $"🔗 {ev.Url}\n\n";
        }

        // 5. Send WhatsApp via Twilio
        SendWhatsAppMessage(whatsappMessage, context);

        return new
        {
            message = "Email and WhatsApp sent successfully",
            total_events = events.Count
        };
    }

    // ================= EMAIL (SES) =================
    private static async Task SendEmailAsync(
        string subject,
        string body,
        string from,
        string to,
        string region,
        ILambdaContext context)
    {
        using var client =
            new AmazonSimpleEmailServiceClient(
                Amazon.RegionEndpoint.GetBySystemName(region));

        var request = new SendEmailRequest
        {
            Source = from,
            Destination = new Destination
            {
                ToAddresses = new List<string> { to }
            },
            Message = new Message
            {
                Subject = new Content(subject),
                Body = new Body
                {
                    Text = new Content(body)
                }
            }
        };

        await client.SendEmailAsync(request);
        context.Logger.LogLine("Email sent via SES");
    }

    // ================= WHATSAPP (TWILIO) =================
    private static void SendWhatsAppMessage(string message, ILambdaContext context)
    {
        var accountSid = Environment.GetEnvironmentVariable("TWILIO_ACCOUNT_SID");
        var authToken = Environment.GetEnvironmentVariable("TWILIO_AUTH_TOKEN");
        var from = Environment.GetEnvironmentVariable("TWILIO_WHATSAPP_FROM");
        var to = Environment.GetEnvironmentVariable("TWILIO_WHATSAPP_TO");

        if (string.IsNullOrWhiteSpace(accountSid) ||
            string.IsNullOrWhiteSpace(authToken) ||
            string.IsNullOrWhiteSpace(from) ||
            string.IsNullOrWhiteSpace(to))
        {
            context.Logger.LogLine("Twilio environment variables missing");
            return;
        }

        TwilioClient.Init(accountSid, authToken);

        var msg = MessageResource.Create(
            from: new Twilio.Types.PhoneNumber(from),
            to: new Twilio.Types.PhoneNumber(to),
            body: message
        );

        context.Logger.LogLine($"WhatsApp sent successfully. SID: {msg.Sid}");
    }
}
