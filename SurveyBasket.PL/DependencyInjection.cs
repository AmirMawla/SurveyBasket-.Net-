using FluentValidation;
using Hangfire;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ServiceProvider_BLL.Authentication;
using ServiceProvider_BLL.Authentication.Filters;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using SurveyBasket.BLL.Authentication;
using SurveyBasket.BLL.Errors;
using SurveyBasket.Services;
using SurveyBasket.Settings;
using System;
using System.Reflection;
using System.Text;

namespace SurveyBasket.PL;

public static class DependencyInjection
{
    public static IServiceCollection AddDependency(this IServiceCollection services, IConfiguration configuration)
    {
        // Add connect for database
        services.AddDbContext<AppDbContext>(options =>
            options.UseLazyLoadingProxies().UseSqlServer(configuration.GetConnectionString("ConnectionString")));



        // use hybrid cache 
        services.AddHybridCache();
        //add inject for mapster
        var mapping = TypeAdapterConfig.GlobalSettings;
        mapping.Scan(AppDomain.CurrentDomain.GetAssemblies());
        services.AddSingleton<IMapper>(new Mapper(mapping));

        // add unit of work inject
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IEmailSender, EmailRepository>();

        //inject mail settings
        services.AddHttpContextAccessor();
        services.Configure<MailSettings>(configuration.GetSection(nameof(MailSettings)));

        // Register controllers and enable FluentValidation auto-validation for MVC pipeline
        services.AddControllers();
        services.AddFluentValidationAutoValidation();

        // Register all validators from all currently loaded assemblies (helps discover validators in other projects)
        services.AddValidatorsFromAssemblies(AppDomain.CurrentDomain.GetAssemblies());

        //inject for identity && auth
        services.AddIdentity<ApplicationUser, ApplicationRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();
        services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

        services.AddSingleton<IJwtProvider, JwtProvider>();

        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        var JwtSettings = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
          .AddJwtBearer(o =>
          {
              o.SaveToken = true;
              o.TokenValidationParameters = new TokenValidationParameters
              {
                  ValidateIssuerSigningKey = true,
                  ValidateIssuer = true,
                  ValidateAudience = true,
                  ValidateLifetime = true,
                  IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtSettings?.Key!)),
                  ValidIssuer = JwtSettings?.Issuer,
                  ValidAudience = JwtSettings?.Audience
              };
          });

        // Add Cors
        services.AddCors(options => options.AddPolicy("AllowAll", (builder =>
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader()
        )));

        // Add Exception handling
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();


        // identity options
        services.Configure<IdentityOptions>(options =>
        {
            options.Password.RequiredLength = 8;
            // options.SignIn.RequireConfirmedEmail = true;
            options.User.RequireUniqueEmail = true;
        });


        // Hangfire configuration
        services.AddHangfire(config => config
           .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
           .UseSimpleAssemblyNameTypeSerializer()
           .UseRecommendedSerializerSettings()
           .UseSqlServerStorage(configuration.GetConnectionString("HangfireConnectionString")));

        services.AddHangfireServer();

        return services;
    }
}
