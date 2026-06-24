using D365.MockApi.Exceptions;
using D365.MockApi.Hubs;
using D365.MockApi.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddConsole();

var aiConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"];
if (!string.IsNullOrWhiteSpace(aiConnectionString))
    builder.Services.AddApplicationInsightsTelemetry();

builder.Services.AddSignalR();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Keep PascalCase to match D365 OData field naming
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

builder.Services.AddSingleton<IMockStateService, MockStateService>();
builder.Services.AddSingleton<IJournalStorageService, JournalStorageService>();
builder.Services.AddSingleton<IMockRequestLogger, NdjsonFileLogger>();
builder.Services.AddSingleton<ITokenService, MockTokenService>();
builder.Services.AddSingleton<IJournalService, D365MockJournalService>();

builder.Services.AddExceptionHandler<MockFailureExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "D365 Mock API",
        Version = "v1",
        Description = """
            Lokal mock for Dynamics 365 Finance &amp; Operations GL journal OData-endepunkter.

            **Ingen credentials valideres** — token-endepunktet aksepterer hva som helst og returnerer en dummy JWT.

            Simulerte feil styres via `/api/mock-state` (`FailAllCalls` / `FailNextCall`).
            Felt markert *TODO: Verify* i responsene skal oppdateres mot ekte D365 (Iterasjon 2).
            """
    });

    var xmlPath = Path.Combine(AppContext.BaseDirectory, "D365MockApi.xml");
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Token fra /oauth2/v2.0/token. Valideres ikke — en hvilken som helst verdi aksepteres."
    });
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();

// Swagger always on — not gated by environment
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "D365 Mock API v1");
    c.RoutePrefix = "swagger";
    c.DocumentTitle = "D365 Mock API";
});

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));
app.MapHub<MockStateHub>("/hubs/mock-state");
app.MapControllers();

app.Run();
