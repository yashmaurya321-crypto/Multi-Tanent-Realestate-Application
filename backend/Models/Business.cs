using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public abstract class OrgEntity
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
}

public class Property : OrgEntity
{
    [Required, StringLength(200)]
    public string Title { get; set; } = "";
    [RegularExpression("residential|commercial")]
    public string Category { get; set; } = "residential";
    [RegularExpression("sale|rent")]
    public string ListingType { get; set; } = "sale";
    [RegularExpression("available|on_hold|sold|rented")]
    public string Status { get; set; } = "available";
    [Range(1.0, 999_999_999_999.0)]
    public decimal Price { get; set; }
    [Required, StringLength(100)]
    public string City { get; set; } = "";
    public string? Address { get; set; }
    [Range(1.0, 99_999_999.0)]
    public decimal? AreaSqft { get; set; }
    [Range(0, 100)]
    public short? Bedrooms { get; set; }
    public string? Description { get; set; }
    public string[] Amenities { get; set; } = [];
    public string[] Images { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; }
}

public class Customer : OrgEntity
{
    [Required, StringLength(120)]
    public string Name { get; set; } = "";
    [Required, RegularExpression(@"^\+?[0-9 \-]{7,20}$", ErrorMessage = "Enter a valid phone number.")]
    public string Phone { get; set; } = "";
    [EmailAddress, StringLength(254)]
    public string? Email { get; set; }
    [StringLength(2000)]
    public string? Preferences { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class Lead : OrgEntity
{
    [Required, StringLength(120)]
    public string ContactName { get; set; } = "";
    [Required, RegularExpression(@"^\+?[0-9 \-]{7,20}$", ErrorMessage = "Enter a valid phone number.")]
    public string ContactPhone { get; set; } = "";
    [EmailAddress, StringLength(254)]
    public string? ContactEmail { get; set; }
    public Guid? CustomerId { get; set; }
    public DateTimeOffset? ConvertedAt { get; set; }
    public Guid? AssignedTo { get; set; }
    public string Status { get; set; } = "new";
    [StringLength(2000)]
    public string? Requirement { get; set; }
    [Range(0.0, 999_999_999_999.0)]
    public decimal? Budget { get; set; }
    [StringLength(100)]
    public string? Source { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class Interaction : OrgEntity
{
    public Guid CustomerId { get; set; }
    [Required, StringLength(4000)]
    public string Notes { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
}

public class SiteVisit : OrgEntity
{
    public Guid LeadId { get; set; }
    public Guid PropertyId { get; set; }
    public Guid? AssignedTo { get; set; }
    public DateTimeOffset ScheduledAt { get; set; }
    public string Status { get; set; } = "scheduled";
    [StringLength(2000)]
    public string? Feedback { get; set; }
    public DateTimeOffset? ReminderSentAt { get; set; }
}

public class Deal : OrgEntity
{
    public Guid LeadId { get; set; }
    public Guid PropertyId { get; set; }
    public Guid? AssignedTo { get; set; }
    public string Status { get; set; } = "negotiation";
    public decimal Amount { get; set; }
    public decimal AgencyCommission { get; set; }
    public decimal? BrokerCommission { get; set; }
    public bool CommissionPaid { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class DealPayment : OrgEntity
{
    public Guid DealId { get; set; }
    public decimal Amount { get; set; }
    public string? Method { get; set; }
    public DateTimeOffset PaidAt { get; set; }
}
