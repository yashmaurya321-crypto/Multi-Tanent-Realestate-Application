namespace backend.Dtos;

public record DashboardDto(int? Properties, int? AvailableProperties, int? ActiveLeads, int? CompletedDeals,
    int? MonthlyDeals, decimal? MonthlySales, decimal? Revenue, decimal? MonthlyRevenue,
    Dictionary<string, int>? LeadsByStatus, DateTimeOffset? TrialEndsAt, DateTimeOffset? CurrentPeriodEnd);

public record MonthStatsDto(string Month, int Deals, decimal Sales, decimal Revenue, int Leads);

public record BrokerPerformanceDto(Guid BrokerId, string Name, int Leads, int Won, int Visits,
    int Deals, decimal Sales, decimal AgencyCommission, decimal Earned, decimal Unpaid);

public record AnalyticsDto(List<MonthStatsDto> Months, List<BrokerPerformanceDto> Brokers);
