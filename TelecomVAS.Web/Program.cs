using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TelecomVAS.Web.Middleware;
using TelecomVAS.Web.Security;

var builder = WebApplication.CreateBuilder(args);

// Basic console logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// MVC
builder.Services.AddControllersWithViews();

// Antiforgery for MVC forms (used later in Admin UI)
builder.Services.AddAntiforgery(o => o.HeaderName = "X-CSRF-TOKEN");

// JWT options binding
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

// Cookie + JWT authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath = "/admin/account/login";
    options.AccessDeniedPath = "/admin/account/login";
    options.Cookie.Name = "telecomvas.mvauth";
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    var issuer = builder.Configuration["Jwt:Issuer"] ?? "TelecomVAS";
    var audience = builder.Configuration["Jwt:Audience"] ?? "TelecomVAS.Api";
    var signingKey = builder.Configuration["Jwt:SigningKey"] ?? "dev-signing-key-change-me";

    options.RequireHttpsMetadata = false; // enable true in prod
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey))
    };
});

// Simple roles
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
    options.AddPolicy("OperatorOrAdmin", p => p.RequireRole("Admin", "Operator"));
});

// Rate limiting config
builder.Services.Configure<RateLimitOptions>(builder.Configuration.GetSection("RateLimiting"));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Simple fixed-window rate limiting for two endpoints
app.UseMiddleware<RateLimitMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

// Area route for Admin (views will come in Phase 8)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Default MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Temporary root placeholder
app.MapGet("/", () => Results.Text("TelecomVAS.Subscriptions.MVP running. Go to /admin for UI (after Phase 8)."));

app.Run();