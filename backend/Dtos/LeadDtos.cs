using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public record BrokerDto(Guid Id, string Name);

public record LeadDto(Guid Id, string ContactName, string ContactPhone, string? ContactEmail,
    string? Requirement, decimal? Budget, string? Source, string Status, Guid? AssignedTo,
    string? AssigneeName, Guid? CustomerId, DateTimeOffset? ConvertedAt, DateTimeOffset CreatedAt);

public record LeadFilter(string? Q, string? Status, Guid? AssignedTo, bool Unassigned = false,
    int Page = 1, int PageSize = 50);

public record LeadSummaryDto(IReadOnlyDictionary<string, int> ByStatus, int Total, int Converted);

public record ChangeLeadStatusRequest([Required] string Status);

public record AssignLeadRequest(Guid? BrokerId);

public record ConvertLeadResponse(Guid CustomerId, bool ExistingCustomer);
