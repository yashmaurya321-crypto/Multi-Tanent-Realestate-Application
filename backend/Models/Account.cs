namespace backend.Models;

public class Profile
{
    public Guid Id { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string Role { get; set; } = "user";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string? RazorpayCustomerId { get; set; }
    public string? RazorpaySubscriptionId { get; set; }
    public string? RazorpayPlanId { get; set; }
    public string SubscriptionStatus { get; set; } = "trial";
    public DateTimeOffset TrialEndsAt { get; set; }
    public DateTimeOffset? CurrentPeriodEnd { get; set; }
    public DateTimeOffset? SuspendedAt { get; set; }
    public string? PlanCode { get; set; }
    public string? BillingCycle { get; set; }
    public bool CancelAtPeriodEnd { get; set; }
    public string? PendingSubscriptionId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class Organization
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Name { get; set; } = "";
    public string? City { get; set; }
    public string? Phone { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class Member
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid? OrganizationId { get; set; }
    public Guid UserId { get; set; }
    public string Role { get; set; } = "employee";
    public decimal CommissionPct { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Plan
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public long? MonthlyPaise { get; set; }
    public long? YearlyPaise { get; set; }
    public int? MaxUsers { get; set; }
    public int? MaxListings { get; set; }
    public int? MaxOrganizations { get; set; }
    public bool BrokerCommissions { get; set; }
    public bool Reports { get; set; }
}

public class BillingPayment
{
    public string RazorpayPaymentId { get; set; } = "";
    public Guid TenantId { get; set; }
    public long AmountPaise { get; set; }
    public string Status { get; set; } = "";
    public DateTimeOffset PaidAt { get; set; }
}
