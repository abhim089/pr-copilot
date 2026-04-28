using PRCopilot.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Allow reading from .env file in development
builder.Configuration.AddEnvironmentVariables();

// Register HttpClient factory
builder.Services.AddHttpClient("nvidia");
builder.Services.AddHttpClient("github");

// Core services
builder.Services.AddSingleton<SafetyGuardService>();
builder.Services.AddScoped<NvidiaLlmService>();
builder.Services.AddScoped<GitHubService>();

// Feature services
builder.Services.AddScoped<TriageService>();
builder.Services.AddScoped<BugService>();
builder.Services.AddScoped<PRCopilot.API.Services.CodebaseService>();
builder.Services.AddScoped<PrReviewService>();
builder.Services.AddScoped<ContributorService>();
builder.Services.AddScoped<ReleaseNotesService>();
builder.Services.AddScoped<OnboardingService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "PR Copilot API", Version = "v2" });
});

// CORS — allow Angular dev server and nginx container
builder.Services.AddCors(opts =>
    opts.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4200", "http://localhost:80", "http://localhost")
              .AllowAnyHeader()
              .AllowAnyMethod()));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PR Copilot API v2");
    c.RoutePrefix = "swagger";
});

app.UseCors();
app.MapControllers();

app.Run();
