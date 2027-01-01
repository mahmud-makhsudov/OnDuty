using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using OnDuty.Persistence.Users;

namespace OnDuty.Api.Authentication;

public static class AuthenticationSetup
{
    public static IServiceCollection AddCookieSignIn(this IServiceCollection services, bool isDevelopment)
    {
        services.AddIdentityCore<AppUser>().AddSignInManager();
        services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();

        services.AddScoped<IAuthorizationHandler, RestaurantAccessHandler>();
        services.AddAuthorizationBuilder().AddPolicy(RestaurantAccessRequirement.PolicyName, policy => policy
            .RequireAuthenticatedUser()
            .AddRequirements(new RestaurantAccessRequirement()));

        services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = isDevelopment ? "OnDuty" : "__Host-OnDuty";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.SecurePolicy = isDevelopment ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
            options.ExpireTimeSpan = TimeSpan.FromDays(30);
            options.SlidingExpiration = true;
            options.Events.OnRedirectToLogin = context => Answer(context, StatusCodes.Status401Unauthorized);
            options.Events.OnRedirectToAccessDenied = context => Answer(context, StatusCodes.Status403Forbidden);
        });

        services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.FromMinutes(5));

        return services;
    }

    private static Task Answer(RedirectContext<CookieAuthenticationOptions> context, int statusCode)
    {
        context.Response.StatusCode = statusCode;

        return Task.CompletedTask;
    }
}
