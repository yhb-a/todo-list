using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using todo_list.DbContext;
using todo_list.Services;
using todo_list.Services.Auth;

var builder = WebApplication.CreateBuilder(args);

// 1 - CONFIGURATION / SERVICE REGISTRATION

// - Add controller services to the DI container
builder.Services.AddControllers();

// - Add OpenAPI / Swagger services
builder.Services.AddOpenApi();

// - Configure Entity Framework Core with PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options => {
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// - Configure JWT authentication
// - This is still configuration, no requests have been processed yet
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // - Configure how incoming JWT tokens should be validated
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // - Ensure the token was issued by a trusted issuer
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],

            // - Ensure the token is intended for this API
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            // - Ensure the token has not expired
            ValidateLifetime = true,

            // - Ensure the token signature is valid
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });


// Configure Services for Dependency Injection

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();


// 2 - BUILD THE APP / CREATE THE PIPELINE
var app = builder.Build();


// 3 - MIDDLEWARE / REQUEST PIPELINE


// - In development, use OpenAPI endpoints
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// - Redirect HTTP requests to HTTPS
app.UseHttpsRedirection();

// - Middleware: authenticate the user using JWT tokens
// - This runs for every incoming request and populates HttpContext.User
app.UseAuthentication(); // MUST come before UseAuthorization

// - Middleware: enforce authorization policies (like [Authorize])
app.UseAuthorization();

// - Map controller endpoints (routes requests to controller actions)
app.MapControllers();

// - Run the application (starts listening for HTTP requests)
app.Run();
