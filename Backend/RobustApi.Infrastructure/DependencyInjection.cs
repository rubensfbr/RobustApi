using FluentMigrator.Runner;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using RobustApi.Domain.Interfaces.Repositories;
using RobustApi.Domain.Interfaces.Security.Tokens;
using RobustApi.Domain.Interfaces.Services.LoggedUser;
using RobustApi.Infrastructure.Data;
using RobustApi.Infrastructure.Repositories;
using RobustApi.Infrastructure.Security.Tokens.Access;
using RobustApi.Infrastructure.Services.LoggedUser;
using System.Reflection;
using System.Text;

namespace RobustApi.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            AddDbContext(services, configuration);

            AddFluentMigrator(services, configuration);

            AddAuthentication(services, configuration);

            AddTokens(services, configuration);

            AddRepository(services);

            services.AddScoped<ILoggedUser, LoggedUser>();

            return services;
        }
        private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(dbContextOptions =>
            {
                dbContextOptions.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
        }

        private static void AddFluentMigrator(IServiceCollection services, IConfiguration configuration)
        {
            services.AddFluentMigratorCore().ConfigureRunner(options =>
            {
                options
                .AddSqlServer()
                .WithGlobalConnectionString(configuration.GetConnectionString("DefaultConnection"))
                .ScanIn(Assembly.Load("RobustApi.Infrastructure")).For.All();
            });
        }

        private static void AddRepository(IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
        }

        private static void AddTokens(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IAccessTokenGenerator, JwtTokenGenerator>();
        }

        // Validator Token JWT
        private static void AddAuthentication(IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("JwtSettings");
            var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false; // Em produção, mude para true
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(secretKey),
                    ValidateIssuer = false,
                   // ValidIssuer = jwtSettings["Issuer"],
                    ValidateAudience = false,
                    // ValidAudience = jwtSettings["Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero // Remove o atraso de 5min na expiração
                };
            });

            services.AddAuthorization();
        }
    }
}
