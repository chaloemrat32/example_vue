using System.Reflection;
using Example.Application.Interfaces.Services;
using Example.Application.UserProfiles;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Example.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            services.AddScoped<IUserProfileService, UserProfileService>();
            return services;
        }
    }
}