using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer; // 🌟 ADDED IMPORT
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens; // 🌟 ADDED IMPORT
using MockBankingApplication.Banking.Data;
using MockBankingApplication.Banking.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddDbContext<BankDbContext>(options =>
    options.UseSqlite("Data Source=banking.db"));

// REGISTER THE BANKING SERVICE HERE:
builder.Services.AddScoped<IAccountService, AccountService>();

// 1. DEFINE THE CORS POLICY
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 2. 🌟 FIXED: REGISTER JWT AUTHENTICATION SERVICES IN THE CONTAINER
var secretKey = "SuperSecretBackingApplicationKeyOfDoom!";
var keyBytes = Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // Set to true in production
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateIssuer = false,   // Set to true if you specify an issuer in Auth
        ValidateAudience = false, // Set to true if you specify an audience in Auth
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// ACTIVATE CORS FIRST
app.UseCors("AngularFrontend");

// 3. 🌟 MIDDLEWARE HANDLERS (Order Matters!)
app.UseAuthentication(); // Reads, validates, and unpacks the incoming token into Claims
app.UseAuthorization();  // Evaluates permissions / [Authorize] tags

app.MapControllers();

app.Run();