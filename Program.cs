using System.Text; // REQUIRED FOR Encoding.UTF8
using Microsoft.AspNetCore.Authentication.JwtBearer; // REQUIRED FOR JWT BEARER
using Microsoft.EntityFrameworkCore; // CRITICAL FIX 1: Required for .UseSqlServer()
using Microsoft.IdentityModel.Tokens; // REQUIRED FOR TOKEN VALIDATION PARAMETERS
using MovieReviewAPI.Data;
using MovieReviewAPI.Repositories.Implementations;
using MovieReviewAPI.Repositories.Interfaces;
using MovieReviewAPI.Services.Implementations;
using MovieReviewAPI.Services.Interfaces;

namespace MovieReviewAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Fetch your renamed connection string from appsettings.json
            var connectionString = builder.Configuration.GetConnectionString("MovieReviewDbConnection")
                ?? throw new InvalidOperationException("Connection string 'MovieReviewDbConnection' not found.");

            // 2. Register AppDbContext inside the Dependency Injection (DI) container
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(connectionString);

                // SUPPRESSION FIX: Tells EF Core not to crash when it detects pending changes
                options.ConfigureWarnings(warnings =>
                    warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
            });

            // 3. Extract JWT configuration settings
            var jwtKey = builder.Configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Secret Key is missing from configuration.");
            var jwtIssuer = builder.Configuration["Jwt:Issuer"];
            var jwtAudience = builder.Configuration["Jwt:Audience"];

            // 4. ADD JWT AUTHENTICATION SERVICES TO THE CONTAINER
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                    ValidateIssuer = true,
                    ValidIssuer = jwtIssuer,
                    ValidateAudience = true,
                    ValidAudience = jwtAudience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero // Removes the default 5-minute authentication delay window
                };
            });


            // Native .NET 9 OpenAPI document generator with JWT security support
            builder.Services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    // 1. Define the Bearer Authentication Scheme requirements
                    var scheme = new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                        Name = "Authorization",
                        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                        Scheme = "Bearer",
                        BearerFormat = "JWT",
                        Description = "Enter your JWT token. Syntax: [Just the token string - do not type Bearer]"
                    };

                    document.Components ??= new Microsoft.OpenApi.Models.OpenApiComponents();
                    document.Components.SecuritySchemes.Add("Bearer", scheme);

                    // 2. Apply this authorization constraint globally across all Swagger endpoint test panels
                    var requirement = new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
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
                    };

                    document.SecurityRequirements.Add(requirement);
                    return Task.CompletedTask;
                });
            });

            // Add services to the container.
            builder.Services.AddControllers();

            // Native .NET 9 OpenAPI document generator (Replaces AddSwaggerGen)
            builder.Services.AddOpenApi();

            // Register Services 
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IMovieService, MovieService>();
            builder.Services.AddScoped<IRatingService, RatingService>();
            builder.Services.AddScoped<IReviewService, ReviewService>();


            // Register Repositories
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IMovieRepository, MovieRepository>();
            builder.Services.AddScoped<IRatingRepository, RatingRepository>();
            builder.Services.AddScoped<IReviewRepository, ReviewRepository>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                // Map the raw native JSON file endpoint to /openapi/v1.json
                app.MapOpenApi();

                // Serve the interactive Swagger UI 
                app.UseSwaggerUI(options =>
                {
                    // Point the UI directly to the native .NET 9 JSON endpoint
                    options.SwaggerEndpoint("/openapi/v1.json", "MovieReviewAPI v1");

                    // Ensures Swagger UI asset files route cleanly at /swagger
                    options.RoutePrefix = "swagger";
                });
            }

            // Force HTTPS traffic routing protocols
            app.UseHttpsRedirection();

            // 5. ENFORCE SECURITY MIDDLEWARE (ORDER IS CRITICAL HERE)
            app.UseAuthentication(); // Checks who the user is using the incoming token
            app.UseAuthorization();  // Evaluates permissions after identity is proved

            app.MapControllers();

            app.Run();
        }
    }
}
