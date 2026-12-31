using System.ComponentModel.DataAnnotations;
using backend.Models;

namespace backend.Dtos;

public record CheckoutRequest(
    [Required] string Plan,
    [Required, RegularExpression("monthly|yearly")] string Cycle);
public record CheckoutDto(string KeyId, string SubscriptionId, string PlanName, DateTimeOffset? StartsAt);
public record VerifyPaymentRequest(
    [Required] string PaymentId, [Required] string SubscriptionId, [Required] string Signature);
public record BillingPaymentDto(string Id, long AmountPaise, string Status, DateTimeOffset PaidAt);
public record BillingDto(string CurrentPlan, string? SubscribedPlan, string? Cycle, string Status,
    DateTimeOffset TrialEndsAt, DateTimeOffset? CurrentPeriodEnd, bool CancelAtPeriodEnd,
    int Users, int Listings, int Organizations, List<Plan> Plans, List<BillingPaymentDto> Payments);
