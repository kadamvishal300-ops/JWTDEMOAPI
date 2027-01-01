using JWTDEMO.Application;
using JWTDEMO.Application.Security;
using JWTDEMO.Infrastructure;
using JWTDEMO.Infrastructure.Security;
using Microsoft.IdentityModel.Tokens;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddApplication();
        builder.Services.AddInfrastructure(builder.Configuration);
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        var jwtsettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
        builder.Services.AddSingleton<JwtSettings>(jwtsettings);
        builder.Services.AddOpenApi();
        builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        builder.Services.AddAuthentication("Bearer")
            .AddJwtBearer("Bearer", options => 
            {
                var key = Encoding.UTF8.GetBytes(jwtsettings.Secret);
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtsettings.Issuer,

                    ValidateAudience = true,
                    ValidAudience = jwtsettings.Audience,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),

                    ValidateLifetime = true,
                };
            });

        builder.Services.AddAuthorization();
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}