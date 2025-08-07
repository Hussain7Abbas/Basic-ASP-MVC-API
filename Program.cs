using Scalar.AspNetCore;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using MyFirstApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ===============================
// ======= 🔥 Services 🔥 =======
// ===============================

// === DB Context ===
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// === Identity services ===
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Identity options
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequiredUniqueChars = 1;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
});

// === JWT ===
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new Exception("🚨 Jwt: Key is not set");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? throw new Exception("🚨 Jwt: Issuer is not set");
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
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddScoped<TokenService>();

// === controllers ===
builder.Services.AddControllers();

// === OpenAPI ===
builder.Services.AddOpenApi();

// ===============================
// ======= 🔥 Build App 🔥 =======
// ===============================
var app = builder.Build();

/// ===============================
/// ====== 🔥 Middlewares 🔥 ======
/// ===============================

// === Authentication ===
app.UseAuthentication();
app.UseAuthorization();

// === Seed roles ===
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    await DbInitializer.SeedRoles(roleManager);
}

// === Scalar UI ===
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "My First API";
    });
}

// === HTTPS ===
app.UseHttpsRedirection();

// === Controllers ===
app.MapControllers();

// === Error handling ===
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}
app.Map("/error", (HttpContext httpContext) =>
{
    var exceptionHandler = httpContext.Features.Get<IExceptionHandlerFeature>();
    var exception = exceptionHandler?.Error;
    return Results.Problem(title: exception?.Message);
});

app.Run();