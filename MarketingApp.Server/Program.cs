using MarketingApp.Server.Data;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------
// Services
// ------------------------------------------------------------

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core (SQLite for MVP dev; swap provider later for Azure SQL)
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// CORS
// - In Development: allow typical localhost ports for the WASM dev server
// - In Production: lock this down to your real domain(s)
builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientCors", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy
                .SetIsOriginAllowed(origin =>
                {
                    // Allow localhost dev origins (both http/https, any port)
                    // Example: https://localhost:5173, http://localhost:5000, etc.
                    if (Uri.TryCreate(origin, UriKind.Absolute, out var uri))
                        return uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase);

                    return false;
                })
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
        else
        {
            // TODO: Replace with your production client URL(s)
            // Example: https://marketingapp.yourdomain.com
            var allowedOrigins = builder.Configuration
                .GetSection("Cors:AllowedOrigins")
                .Get<string[]>() ?? Array.Empty<string>();

            policy
                .WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
});

// If running behind a proxy (Azure App Service), forwarded headers help with scheme/https
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto;
});

// ------------------------------------------------------------
// App pipeline
// ------------------------------------------------------------

var app = builder.Build();

app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // Production hardening
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// CORS before endpoints
app.UseCors("ClientCors");

// Static files + SPA fallback
// In production, publish/copy the WASM client build into Server's wwwroot.
// Then these lines serve the client UI from the Server.
app.UseDefaultFiles(); // serves index.html by default
app.UseStaticFiles();

app.MapControllers();

// Optional simple error endpoint for production (so /error exists)
app.MapGet("/error", () => Results.Problem("An unexpected error occurred."));

// SPA fallback: if a route isn't an API route or static file, serve the client app.
app.MapFallbackToFile("index.html");

app.Run();
