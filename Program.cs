using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PaathGridSelfBackend.Helpers;
using PaathGridSelfBackend.Interfaces;
using PaathGridSelfBackend.Interfaces.MasterSetup;
using PaathGridSelfBackend.Repositories;
using PaathGridSelfBackend.Repositories.MasterSetup;
using PaathGridSelfBackend.Services;
using PaathGridSelfBackend.Services.MasterSetup;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ══════════════════════════════════════════════════════════════
//  DATABASE
// ══════════════════════════════════════════════════════════════
builder.Services.AddDbContext<AdminDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ITenantService, TenantService>();

// ✅ FIXED — reads SchoolCode directly, never throws
builder.Services.AddScoped<TenantDbContext>(provider =>
{
    var http = provider.GetRequiredService<IHttpContextAccessor>();
    var config = provider.GetRequiredService<IConfiguration>();

    var schoolCode = http.HttpContext?.User?.FindFirst("SchoolCode")?.Value;

    var connStr = string.IsNullOrWhiteSpace(schoolCode)
        ? config.GetConnectionString("DefaultConnection")!
        : $"{config.GetConnectionString("TenantBase")}Database={schoolCode};";

    return new TenantDbContext(
        new DbContextOptionsBuilder<TenantDbContext>()
            .UseSqlServer(connStr)
            .Options);
});

// ══════════════════════════════════════════════════════════════
//  JWT AUTHENTICATION
// ══════════════════════════════════════════════════════════════
var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new Exception("Jwt:Secret is required in appsettings.json");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSecret)),
        ClockSkew = TimeSpan.Zero
    };

    options.Events = new JwtBearerEvents
    {
        OnChallenge = ctx =>
        {
            ctx.HandleResponse();
            ctx.Response.StatusCode = 401;
            ctx.Response.ContentType = "application/json";
            return ctx.Response.WriteAsync(
                "{\"success\":false,\"message\":\"Unauthorized. Please login.\"}");
        },
        OnForbidden = ctx =>
        {
            ctx.Response.StatusCode = 403;
            ctx.Response.ContentType = "application/json";
            return ctx.Response.WriteAsync(
                "{\"success\":false,\"message\":\"Forbidden. You don't have permission.\"}");
        }
    };
});

builder.Services.AddAuthorization();

// ══════════════════════════════════════════════════════════════
//  CORS
// ══════════════════════════════════════════════════════════════
builder.Services.AddCors(options =>
{
    options.AddPolicy("PaathGridPolicy", policy =>
        policy.WithOrigins(
            "http://localhost:3000",
            "http://localhost:4200",
            "https://paathgrid.com")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

// ══════════════════════════════════════════════════════════════
//  SWAGGER
// ══════════════════════════════════════════════════════════════
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PaathGrid API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token below."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ══════════════════════════════════════════════════════════════
//  CONTROLLERS
// ══════════════════════════════════════════════════════════════
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// ══════════════════════════════════════════════════════════════
//  DEPENDENCY INJECTION
// ══════════════════════════════════════════════════════════════

// ── MasterSetup ──
builder.Services.AddScoped<IGenderRepository, GenderRepository>();
builder.Services.AddScoped<IGenderService, GenderService>();
builder.Services.AddScoped<IBloodGroupRepository, BloodGroupRepository>();
builder.Services.AddScoped<IBloodGroupService, BloodGroupService>();
builder.Services.AddScoped<ISalutionRepository, SalutionRepository>();
builder.Services.AddScoped<ISalutionService, SalutionService>();

// ── PaathGrid Admin ──
builder.Services.AddScoped<ISchoolRepository, SchoolRepository>();
builder.Services.AddScoped<ISchoolService, SchoolService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// ══════════════════════════════════════════════════════════════
//  BUILD
// ══════════════════════════════════════════════════════════════
var app = builder.Build();

// ── Auto-migrate Admin DB only on startup ──
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AdminDbContext>();
    db.Database.Migrate();
}

// ══════════════════════════════════════════════════════════════
//  MIDDLEWARE PIPELINE
// ══════════════════════════════════════════════════════════════
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PaathGrid V1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors("PaathGridPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<MustChangePasswordMiddleware>();

app.MapControllers();

app.MapGet("/", () => Results.Redirect("/swagger"))
   .ExcludeFromDescription();

app.Run();