using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace backend.Auth;

public static class SupabaseAuth
{
    public static void AddSupabaseAuth(this IServiceCollection services, IConfiguration config)
    {
        var url = config["Supabase:Url"]?.TrimEnd('/')
            ?? throw new InvalidOperationException("Supabase:Url is not configured");
        var secret = config["Supabase:JwtSecret"];
        var issuer = $"{url}/auth/v1";

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
        {
            o.MapInboundClaims = false;
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = issuer,
                ValidAudience = "authenticated",
                ClockSkew = TimeSpan.FromSeconds(30)
            };

            if (!string.IsNullOrEmpty(secret))
                o.TokenValidationParameters.IssuerSigningKey =
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

            o.ConfigurationManager = new ConfigurationManager<OpenIdConnectConfiguration>(
                    $"{issuer}/.well-known/jwks.json", new JwksRetriever(), new HttpDocumentRetriever());

            o.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = context =>
                {
                    context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>()
                        .CreateLogger("SupabaseAuth")
                        .LogWarning("Token rejected: {Reason}", context.Exception.Message);
                    return Task.CompletedTask;
                }
            };
        });
        services.AddAuthorization(o => o.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireClaim("role", "authenticated")
            .Build());
    }

    private sealed class JwksRetriever : IConfigurationRetriever<OpenIdConnectConfiguration>
    {
        public async Task<OpenIdConnectConfiguration> GetConfigurationAsync(
            string address, IDocumentRetriever retriever, CancellationToken ct)
        {
            var json = await retriever.GetDocumentAsync(address, ct);
            var result = new OpenIdConnectConfiguration();
            foreach (var key in new JsonWebKeySet(json).GetSigningKeys())
                result.SigningKeys.Add(key);
            return result;
        }
    }
}
