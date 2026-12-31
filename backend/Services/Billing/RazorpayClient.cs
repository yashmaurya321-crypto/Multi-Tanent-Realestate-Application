using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace backend.Services.Billing;

public record RazorpaySubscription(string Id, string Status, string PlanId, string? CustomerId,
    DateTimeOffset? StartAt, DateTimeOffset? CurrentEnd)
{
    public bool IsTerminal => Status is "cancelled" or "completed" or "expired";

    public static RazorpaySubscription From(JsonElement e) => new(
        e.GetProperty("id").GetString()!,
        e.GetProperty("status").GetString()!,
        e.GetProperty("plan_id").GetString()!,
        Text(e, "customer_id"),
        Time(e, "start_at"),
        Time(e, "current_end"));

    private static string? Text(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    internal static DateTimeOffset? Time(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number
            ? DateTimeOffset.FromUnixTimeSeconds(v.GetInt64()) : null;
}

public record RazorpayPayment(string Id, long AmountPaise, string Status, DateTimeOffset PaidAt)
{
    public static RazorpayPayment From(JsonElement e) => new(
        e.GetProperty("id").GetString()!,
        e.GetProperty("amount").GetInt64(),
        e.GetProperty("status").GetString()!,
        RazorpaySubscription.Time(e, "created_at") ?? DateTimeOffset.UtcNow);
}

public interface IRazorpayClient
{
    string KeyId { get; }
    string? PlanId(string code, string cycle);
    (string Code, string Cycle)? PlanFor(string planId);
    Task<RazorpaySubscription> CreateAsync(string planId, int totalCount, DateTimeOffset? startAt, Guid tenantId);
    Task<RazorpaySubscription> GetAsync(string id);
    Task<RazorpayPayment> GetPaymentAsync(string id);
    Task<List<RazorpayPayment>> InvoicePaymentsAsync(string subscriptionId);
    Task CancelAsync(string id, bool atCycleEnd);
    bool IsCheckoutSignatureValid(string paymentId, string subscriptionId, string signature);
    bool IsWebhookSignatureValid(byte[] body, string signature);
}

public class RazorpayClient(IConfiguration config, IHttpClientFactory http, ILogger<RazorpayClient> log)
    : IRazorpayClient
{
    private static readonly string[] Cycles = ["monthly", "yearly"];

    public string KeyId => Required("KeyId");

    private string Required(string name) => config[$"Razorpay:{name}"]?.Trim() is { Length: > 0 } value
        ? value
        : throw new BusinessRuleException("Online payments are not set up yet.", 503);

    public string? PlanId(string code, string cycle) =>
        config[$"Razorpay:Plans:{code}:{cycle}"] is { Length: > 0 } id ? id : null;

    public (string Code, string Cycle)? PlanFor(string planId)
    {
        foreach (var plan in config.GetSection("Razorpay:Plans").GetChildren())
            foreach (var cycle in Cycles)
                if (plan[cycle] == planId) return (plan.Key, cycle);
        return null;
    }

    public async Task<RazorpaySubscription> CreateAsync(
        string planId, int totalCount, DateTimeOffset? startAt, Guid tenantId)
    {
        var body = new Dictionary<string, object>
        {
            ["plan_id"] = planId,
            ["total_count"] = totalCount,
            ["customer_notify"] = 1,
            ["notes"] = new { tenant_id = tenantId },
        };
        if (startAt is { } at) body["start_at"] = at.ToUnixTimeSeconds();
        return RazorpaySubscription.From(await SendAsync(HttpMethod.Post, "subscriptions", body));
    }

    public async Task<RazorpaySubscription> GetAsync(string id) =>
        RazorpaySubscription.From(await SendAsync(HttpMethod.Get, $"subscriptions/{Uri.EscapeDataString(id)}"));

    public async Task<RazorpayPayment> GetPaymentAsync(string id) =>
        RazorpayPayment.From(await SendAsync(HttpMethod.Get, $"payments/{Uri.EscapeDataString(id)}"));

    public async Task<List<RazorpayPayment>> InvoicePaymentsAsync(string subscriptionId)
    {
        var result = await SendAsync(HttpMethod.Get,
            $"invoices?subscription_id={Uri.EscapeDataString(subscriptionId)}");
        return result.GetProperty("items").EnumerateArray()
            .Where(i => i.GetProperty("status").GetString() == "paid"
                && i.TryGetProperty("payment_id", out var id) && id.ValueKind == JsonValueKind.String)
            .Select(i => new RazorpayPayment(i.GetProperty("payment_id").GetString()!,
                i.GetProperty("amount").GetInt64(), "captured",
                RazorpaySubscription.Time(i, "paid_at") ?? DateTimeOffset.UtcNow))
            .ToList();
    }

    public Task CancelAsync(string id, bool atCycleEnd) => SendAsync(HttpMethod.Post,
        $"subscriptions/{Uri.EscapeDataString(id)}/cancel", new { cancel_at_cycle_end = atCycleEnd ? 1 : 0 });

    private async Task<JsonElement> SendAsync(HttpMethod method, string path, object? body = null)
    {
        using var request = new HttpRequestMessage(method, $"https://api.razorpay.com/v1/{path}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic",
            Convert.ToBase64String(Encoding.UTF8.GetBytes($"{KeyId}:{Required("KeySecret")}")));
        if (body is not null) request.Content = JsonContent.Create(body);

        using var response = await http.CreateClient().SendAsync(request);
        var text = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            log.LogError("Razorpay {Method} {Path} failed: {Status} {Body}", method, path, response.StatusCode, text);
            throw new BusinessRuleException("The payment provider could not process this. Please try again.", 502);
        }
        using var json = JsonDocument.Parse(text);
        return json.RootElement.Clone();
    }

    public bool IsCheckoutSignatureValid(string paymentId, string subscriptionId, string signature) =>
        Matches(Required("KeySecret"), Encoding.UTF8.GetBytes($"{paymentId}|{subscriptionId}"), signature);

    public bool IsWebhookSignatureValid(byte[] body, string signature) =>
        Matches(Required("WebhookSecret"), body, signature);

    private static bool Matches(string secret, byte[] data, string signature)
    {
        var expected = Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), data))
            .ToLowerInvariant();
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(signature ?? ""));
    }
}
