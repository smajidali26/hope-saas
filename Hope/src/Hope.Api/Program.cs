using Hope.Application;
using Hope.Infrastructure;
using Hope.Core.Configuration;
using Hope.Application.Common.Interfaces;
using Serilog;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;
using System.Text.Json;
using Hangfire;
using Hangfire.Dashboard;
using StackExchange.Profiling;
using System.Threading.RateLimiting;
using OpenTelemetry.Metrics;

// Configure Serilog early
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

// Helper method for rate limiting
static string GetClientIpAddress(HttpContext httpContext)
{
    var ipAddress = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
    if (string.IsNullOrEmpty(ipAddress))
    {
        ipAddress = httpContext.Request.Headers["X-Real-IP"].FirstOrDefault();
    }
    if (string.IsNullOrEmpty(ipAddress))
    {
        ipAddress = httpContext.Connection.RemoteIpAddress?.ToString();
    }
    return ipAddress ?? "Unknown";
}

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Configure Serilog
    builder.Host.UseSerilog((context, configuration) =>
        configuration.ReadFrom.Configuration(context.Configuration));

    // Add HTTP context accessor for getting client IP and other request info
    builder.Services.AddHttpContextAccessor();

    // Add services to the container
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.WriteIndented = true;
        });

    builder.Services.AddEndpointsApiExplorer();

    // Configure options from Hope.Core.Configuration
    builder.Services.Configure<ApiOptions>(builder.Configuration.GetSection(ApiOptions.Section));
    builder.Services.Configure<SecurityOptions>(builder.Configuration.GetSection(SecurityOptions.Section));
    builder.Services.Configure<PerformanceOptions>(builder.Configuration.GetSection(PerformanceOptions.Section));
    builder.Services.Configure<BackgroundJobOptions>(builder.Configuration.GetSection(BackgroundJobOptions.Section));
    builder.Services.Configure<OpenTelemetryOptions>(builder.Configuration.GetSection(OpenTelemetryOptions.Section));
    builder.Services.Configure<ApplicationOptions>(builder.Configuration.GetSection(ApplicationOptions.Section));
    builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.Section));

    // Configure Swagger with enhanced options
    var apiOptions = builder.Configuration.GetSection(ApiOptions.Section).Get<ApiOptions>() ?? new();
    if (apiOptions.EnableSwagger)
    {
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Hope SaaS Platform API",
                Version = "v1",
                Description = "A comprehensive hotel management SaaS platform API",
                Contact = new Microsoft.OpenApi.Models.OpenApiContact
                {
                    Name = "Hope Development Team",
                    Email = "dev@hopesaas.com"
                }
            });

            // Include XML comments
            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                c.IncludeXmlComments(xmlPath);
            }

            // Add JWT authentication to Swagger
            c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
                Name = "Authorization",
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
    }

    // Add CORS
    var securityOptions = builder.Configuration.GetSection(SecurityOptions.Section).Get<SecurityOptions>() ?? new();
    if (securityOptions.EnableCors)
    {
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins(securityOptions.AllowedOrigins)
                      .AllowAnyMethod()
                      .AllowAnyHeader()
                      .AllowCredentials();
            });
        });
    }

    // Add application layers
    builder.Services.AddApplication();

    try
    {
        builder.Services.AddInfrastructure(builder.Configuration);
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Infrastructure configuration failed: {Error}", ex.Message);
        throw;
    }

    // Add performance monitoring
    var performanceOptions = builder.Configuration.GetSection(PerformanceOptions.Section).Get<PerformanceOptions>() ?? new();
    if (performanceOptions.EnableMiniProfiler)
    {
        builder.Services.AddMiniProfiler(options =>
        {
            options.RouteBasePath = "/profiler";
            options.PopupRenderPosition = RenderPosition.BottomLeft;
            options.PopupShowTimeWithChildren = true;
        });
    }

    // Add rate limiting using .NET 9 built-in functionality
    if (securityOptions.EnableRateLimiting)
    {
        builder.Services.AddRateLimiter(options =>
        {
            // Global rate limiter
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
                httpContext => RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.User.Identity?.Name ?? httpContext.Request.Headers.Host.ToString(),
                    factory: partition => new FixedWindowRateLimiterOptions
                    {
                        AutoReplenishment = true,
                        PermitLimit = securityOptions.RateLimitRequests,
                        Window = securityOptions.RateLimitWindow
                    }));

            // Authentication endpoints rate limiter - more restrictive
            options.AddPolicy("AuthPolicy", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: GetClientIpAddress(httpContext),
                    factory: partition => new FixedWindowRateLimiterOptions
                    {
                        AutoReplenishment = true,
                        PermitLimit = 5, // 5 requests per window
                        Window = TimeSpan.FromMinutes(1) // 1 minute window
                    }));

            // Rejected request handling
            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.StatusCode = 429;
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers.RetryAfter = 
                        ((int)retryAfter.TotalSeconds).ToString();
                }

                await context.HttpContext.Response.WriteAsync(
                    JsonSerializer.Serialize(new
                    {
                        error = "Too many requests",
                        message = "Rate limit exceeded. Please try again later.",
                        retryAfter = retryAfter.TotalSeconds
                    }), token);
            };
        });
    }

    // Add response compression
    if (apiOptions.EnableCompression)
    {
        builder.Services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
        });
    }

    // Add response caching
    if (apiOptions.EnableResponseCaching)
    {
        builder.Services.AddResponseCaching();
    }

    var app = builder.Build();

    // Configure the HTTP request pipeline
    app.UseSerilogRequestLogging();

    // Add security headers
    app.Use(async (context, next) =>
    {
        context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
        context.Response.Headers.Append("X-Frame-Options", "DENY");
        context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
        context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
        await next();
    });

    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
        
        if (apiOptions.EnableSwagger)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Hope SaaS Platform API v1");
                c.RoutePrefix = "swagger";
                c.DocumentTitle = "Hope SaaS Platform API Documentation";
                c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
                c.DisplayRequestDuration();
            });
        }

        // Enable MiniProfiler in development
        if (performanceOptions.EnableMiniProfiler)
        {
            app.UseMiniProfiler();
        }
    }
    else
    {
        app.UseExceptionHandler("/Error");
        app.UseHsts();
    }

    // Add compression
    if (apiOptions.EnableCompression)
    {
        app.UseResponseCompression();
    }

    // Add caching
    if (apiOptions.EnableResponseCaching)
    {
        app.UseResponseCaching();
    }

    app.UseHttpsRedirection();

    // Add CORS
    if (securityOptions.EnableCors)
    {
        app.UseCors();
    }

    // Add rate limiting
    if (securityOptions.EnableRateLimiting)
    {
        app.UseRateLimiter();
    }

    app.UseAuthentication();
    app.UseAuthorization();

    // Add health checks
    var applicationOptions = builder.Configuration.GetSection(ApplicationOptions.Section).Get<ApplicationOptions>() ?? new();
    if (applicationOptions.EnableHealthChecks)
    {
        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
            ResultStatusCodes =
            {
                [Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Healthy] = StatusCodes.Status200OK,
                [Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded] = StatusCodes.Status200OK,
                [Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
            }
        });

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false,
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });
    }

    // Add Hangfire Dashboard (if enabled)
    var backgroundJobOptions = builder.Configuration.GetSection(BackgroundJobOptions.Section).Get<BackgroundJobOptions>() ?? new();
    if (backgroundJobOptions.EnableHangfire && backgroundJobOptions.EnableDashboard)
    {
        app.UseHangfireDashboard(backgroundJobOptions.DashboardPath, new DashboardOptions
        {
            Authorization = new[] { new HangfireAuthorizationFilter() }
        });
    }

    // Add telemetry endpoints
    var telemetryOptions = builder.Configuration.GetSection(OpenTelemetryOptions.Section).Get<OpenTelemetryOptions>() ?? new();
    // Note: Prometheus endpoint mapping requires additional NuGet package
    // if (telemetryOptions.EnablePrometheusExporter)
    // {
    //     app.MapPrometheusScrapingEndpoint(telemetryOptions.PrometheusEndpoint);
    // }

    app.MapControllers();

    // Application info endpoint
    app.MapGet("/", () => new
    {
        Application = applicationOptions.Name,
        Version = applicationOptions.Version,
        Environment = app.Environment.EnvironmentName,
        Timestamp = DateTime.UtcNow,
        Status = "Running",
        SuperAdminCredentials = app.Environment.IsDevelopment() ? new
        {
            Email = "admin@hopesaas.com",
            Password = "HopeSaaS@2024!",
            Note = "Default super admin credentials for development"
        } : null,
        Links = new
        {
            Health = "/health",
            HealthReady = "/health/ready",
            HealthLive = "/health/live",
            Swagger = apiOptions.EnableSwagger ? "/swagger" : null,
            Profiler = performanceOptions.EnableMiniProfiler ? "/profiler/results-index" : null,
            HangfireDashboard = backgroundJobOptions.EnableHangfire && backgroundJobOptions.EnableDashboard ? backgroundJobOptions.DashboardPath : null,
            Metrics = telemetryOptions.EnablePrometheusExporter ? telemetryOptions.PrometheusEndpoint : null,
            Telemetry = "/api/telemetry/dashboard"
        }
    })
    .WithName("ApplicationInfo")
    .WithTags("System")
    .Produces<object>();

    // Version endpoint
    app.MapGet("/version", () => new
    {
        Version = applicationOptions.Version,
        BuildDate = DateTime.UtcNow.ToString("yyyy-MM-dd"),
        Environment = app.Environment.EnvironmentName,
        Framework = ".NET 9",
        Platform = Environment.OSVersion.Platform.ToString()
    })
    .WithName("Version")
    .WithTags("System")
    .Produces<object>();

    Log.Information("Starting Hope SaaS Platform API...");
    Log.Information("Environment: {Environment}", app.Environment.EnvironmentName);
    Log.Information("Configuration loaded successfully");
    
    if (app.Environment.IsDevelopment())
    {
        Log.Information("Development endpoints available:");
        if (apiOptions.EnableSwagger)
            Log.Information("- Swagger UI: /swagger");
        if (performanceOptions.EnableMiniProfiler)
            Log.Information("- MiniProfiler: /profiler/results-index");
        if (backgroundJobOptions.EnableHangfire && backgroundJobOptions.EnableDashboard)
            Log.Information("- Hangfire Dashboard: {DashboardPath}", backgroundJobOptions.DashboardPath);
        if (telemetryOptions.EnablePrometheusExporter)
            Log.Information("- Prometheus Metrics: {MetricsEndpoint}", telemetryOptions.PrometheusEndpoint);
        Log.Information("- Telemetry Dashboard: /api/telemetry/dashboard");
        Log.Information("- Health Checks: /health");
    }

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}

// Supporting classes for Hangfire authorization
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        // In development, allow all access
        // In production, implement proper authorization
        var httpContext = context.GetHttpContext();
        return httpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment();
    }
}
