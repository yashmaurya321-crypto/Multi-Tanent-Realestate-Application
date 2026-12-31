using backend.Models;
using backend.Services.Billing;
using backend.Services.Reports;

namespace backend.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddHttpClient();
        services.AddHttpContextAccessor();
        services.AddScoped<IFileStorage, SupabaseStorage>();

        services.AddScoped(typeof(ICrudService<>), typeof(CrudService<>));
        services.AddScoped<ICrudService<Lead>, LeadService>();
        services.AddScoped<ICrudService<SiteVisit>, SiteVisitService>();
        services.AddScoped<ICrudService<Property>, PropertyCrudService>();

        services.AddScoped<ICrudService<Deal>, DealService>();
        services.AddScoped<ICrudService<DealPayment>, DealPaymentService>();
        services.AddScoped<IDealQueryService, DealQueryService>();
        services.AddScoped<IDealStatusService, DealStatusService>();

        services.AddScoped<IPropertySearchService, PropertySearchService>();
        services.AddScoped<IPropertyImageService, PropertyImageService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IBrokerDirectory, BrokerDirectory>();
        services.AddScoped<ILeadQueryService, LeadQueryService>();
        services.AddScoped<ILeadWorkflowService, LeadWorkflowService>();
        services.AddScoped<ILeadConversionService, LeadConversionService>();
        services.AddScoped<IVisitRules, VisitRules>();
        services.AddScoped<ISiteVisitQueryService, SiteVisitQueryService>();
        services.AddScoped<ISiteVisitStatusService, SiteVisitStatusService>();
        services.AddScoped<ITeamService, TeamService>();
        services.AddScoped<IInvitationService, InvitationService>();
        services.AddScoped<IMyInvitationService, MyInvitationService>();
        services.AddScoped<IOnboardingService, OnboardingService>();
        services.AddScoped<IPlatformService, PlatformService>();
        services.AddSingleton<IRazorpayClient, RazorpayClient>();
        services.AddScoped<IBillingService, BillingService>();
        services.AddScoped<IReportService, ReportService>();
        return services;
    }
}
