namespace backend.Services.Reminders
{
    public static class ReminderRegistration
    {
        public static IServiceCollection AddVisitReminders(this IServiceCollection services, IConfiguration config)
        {
            var smtp = config.GetSection("Smtp").Get<SmtpOptions>();
            if (string.IsNullOrWhiteSpace(smtp?.Host)) return services;

            services.AddSingleton(smtp);
            services.AddScoped<IVisitReminderStore, VisitReminderStore>();
            services.AddScoped<IReminderSender, SmtpReminderSender>();
            services.AddHostedService<VisitReminderWorker>();
            return services;
        }
    }
}
