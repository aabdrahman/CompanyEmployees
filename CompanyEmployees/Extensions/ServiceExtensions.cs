using Asp.Versioning;
using CompanyEmployees.Presentation.Controllers;
using Contracts;
using Entities.Models;
using LoggerService;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Repository;
using Service;
using Service.Contracts;
using System.Security.Cryptography;
using System.Threading.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Entities.ConfigurationModels;
using Microsoft.OpenApi.Models;

namespace CompanyEmployees.Extensions;

public static class ServiceExtensions
{
    public static void ConfigureCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicy", optBuilder =>
            {
                optBuilder.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader()
                .WithExposedHeaders("X-Pagination");
            });
        });

        services.AddCors(options =>
        {
            options.AddPolicy("reservedOptions", optBuilder =>
            {
                optBuilder.WithOrigins("", "")
                  .WithMethods("GET", "POST")
                  .WithHeaders("accept", "content-type");
            });
        });
    }

    public static void ConfigureVersioning(this IServiceCollection services)
    {
        services.AddApiVersioning(options =>
        {
            options.ReportApiVersions = true;
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.DefaultApiVersion = new ApiVersion(1, 0);
            options.ApiVersionReader = new HeaderApiVersionReader("api-version");
        }).AddMvc(opt =>
        {
            opt.Conventions.Controller<CompaniesController>().HasApiVersion(new ApiVersion(1.0));
            opt.Conventions.Controller<CompaniesV2Controller>().HasApiVersion(new ApiVersion(2.0));
        });
    }

    public static void ConfigureIISIntegration(this IServiceCollection services)
    {
        services.Configure<IISOptions>(options =>
        {

        });
    }

    //Registering the logger service
    public static void ConfigureLoggerService(this IServiceCollection services)
    {
        services.AddSingleton<ILoggerManager, LoggerManager>();

    }

    //Registering the repository manager
    public static void ConfigureRpositoryManager(this IServiceCollection services)
    {
        services.AddScoped<IRepositoryManager, RepositoryManager>();
    }

    public static void ConfigureServiceManager(this IServiceCollection services)
    {
        services.AddScoped<IServiceManager, ServiceManager>();
    }

    public static void ConfigureSqlContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<RepositoryContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("sqlServerConnectionString"));
        });
    }

    public static void ConfigureOutputCaching(this IServiceCollection servicces)
    {
        servicces.AddOutputCache(options =>
        {
            options.AddBasePolicy(x => x.Expire(TimeSpan.FromSeconds(10)));
            options.AddPolicy("defaultOutputCache", x => x.Expire(TimeSpan.FromSeconds(30)), excludeDefaultPolicy: true);
            options.AddPolicy("queryStringsConfig", x => x.Expire(TimeSpan.FromSeconds(15)).SetVaryByQuery("paramA"), excludeDefaultPolicy: true);
        });
    }

    public static void ConfigureGlobalRateLimiter(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>

                RateLimitPartition.GetFixedWindowLimiter("globalRateLimiter", partition => new FixedWindowRateLimiterOptions
                {
                    AutoReplenishment = true,
                    PermitLimit = 4,
                    QueueLimit = 2,
                    Window = TimeSpan.FromSeconds(60),
                    QueueProcessingOrder = 0
                }));
        //options.RejectionStatusCode = 429;

        options.AddPolicy("specificPolicy", config =>
            RateLimitPartition.GetFixedWindowLimiter("specificLimiter", pt =>

                new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 3,
                    QueueLimit = 1,
                    Window = TimeSpan.FromSeconds(15),
                    AutoReplenishment = true
                }));

            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.StatusCode = 429;

                var lease = context.Lease;

                if (lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    await context.HttpContext.Response.WriteAsync($"Too many requests, retry after: {retryAfter.TotalSeconds} seconds", token);
                else
                    await context.HttpContext.Response.WriteAsync("Too many requests, retry later.", token);
            };
        });
    }

    public static void ConfigureResponseCaching(this IServiceCollection services)
    {
        services.AddResponseCaching();
        //services.AddOutputCache();
    }

    public static void ConfigureUserIdentity(this IServiceCollection services)
    {
        var builder = services.AddIdentity<User, Role>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequiredLength = 10;
            options.Password.RequireNonAlphanumeric = false;
            options.User.RequireUniqueEmail = true;

        }).AddEntityFrameworkStores<RepositoryContext>()
          .AddDefaultTokenProviders();
    }

    public static void ConfigureJwT(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtConfiguration = new JwtConfiguration();

        configuration.Bind(jwtConfiguration.Section, jwtConfiguration);
        
        //var jwtSettings = configuration.GetSection("JwTSettings");
        var secretKey = configuration["JwT-Secrets"];

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(o =>
        {
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ValidIssuer = jwtConfiguration.ValidIssuer,
                ValidAudience = jwtConfiguration.ValidAudience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
            };
        });
    }

    public static void AddJwtConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtConfiguration>(configuration.GetSection("JwTSettings"));

        services.Configure<JwtConfiguration>("", configuration.GetSection(""));
    }

    public static void ConfigureSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(o =>
        {
            o.SwaggerDoc("v1", new OpenApiInfo 
            {
                Title = "Code Maze Api", 
                Version = "v1",
                Description = "CompanyEmployee Api By CodeMaze",
                TermsOfService = new Uri("https://example.com/terms"),
                Contact = new OpenApiContact
                {
                    Name = "John Doe",
                    Email = "John.Doe@gmail.com",
                    Url = new Uri("https://twitter.com/johndoe")
                },
                License = new OpenApiLicense
                {
                    Name = "CompanyEmployees API LICX",
                    Url = new Uri("https://example.com/license")
                }
            });
            o.SwaggerDoc("v2", new OpenApiInfo { Title = "Code Mazze Api", Version = "v2" });

            o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme() 
            { 
                Description = "Place to enter JWT Token",
                In = ParameterLocation.Header,
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT"
            });

            o.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        },
                        Name = "Bearer",
                    },
                    new List<string>()                                                                                             
                }

            });

        });
    }

    //public static void ConfigureRoleIdentity(this IServiceCollection services)
    //{
    //    var builder = services.AddIdentity<Role, IdentityRole>(options =>
    //    {

    //    }).AddEntityFrameworkStores<RepositoryContext>()
    //        .AddDefaultTokenProviders();
    //}

    //public static void ConfigureValidationAttribute(this IServiceCollection services)
    //{
    //    services.AddScoped<ValidationFilterAttribute>();
    //}
}
