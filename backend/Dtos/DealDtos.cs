using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public record DealDto(Guid Id, Guid LeadId, Guid PropertyId, Guid? AssignedTo, string Status, decimal Amount,
    decimal AgencyCommission, decimal? BrokerCommission, bool CommissionPaid, DateTimeOffset? ClosedAt,
    DateTimeOffset CreatedAt, string? LeadName, string? PropertyTitle, string? AssigneeName, decimal Received);

public record DealFilter(string? Status, int Page = 1, int PageSize = 20);
public record DealStatusRequest([Required] string Status);
public record CommissionPaidRequest(bool Paid);

public record BrokerCommissionDto(Guid? BrokerId, string? BrokerName, int Deals, decimal Sales,
    decimal AgencyCommission, decimal Earned, decimal Unpaid);
