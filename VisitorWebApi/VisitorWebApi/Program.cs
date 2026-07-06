using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using System.Text.Json;
using VisitorRequestWebAPI.Data.Interfaces;
using VisitorRequestWebAPI.Data.Repositories;
using VisitorWebApi.Data;
using VisitorWebApi.Data.Repositories;
using VisitorWebApi.Utilities.services;

var builder = WebApplication.CreateBuilder(args);


builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration.ReadFrom.Configuration(context.Configuration);
});

builder.Services.AddScoped<DbConnectionFactory>();

builder.Services.AddScoped<
    ILoginRepository,
    LoginRepository>();

builder.Services.AddScoped<
    IVisitorRepository,
    VisitorRepository>();

builder.Services.AddScoped<TokenService>();


builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme
    )

    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =

            new TokenValidationParameters
            {
                ValidateIssuer = true,

                ValidateAudience = true,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                ValidIssuer =
                    builder.Configuration["Jwt:Issuer"],

                ValidAudience =
                    builder.Configuration["Jwt:Audience"],

                IssuerSigningKey =

                    new SymmetricSecurityKey(

                        Encoding.UTF8.GetBytes(

                            builder.Configuration["Jwt:Key"]
                        )
                    )
            };
    });

builder.Services.AddAuthorization();



builder.Services.AddControllers()

    .AddJsonOptions(opts =>

        opts.JsonSerializerOptions
            .PropertyNamingPolicy =

                JsonNamingPolicy.CamelCase
    );



builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();



builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AllowAll",

        policy =>

            policy.AllowAnyOrigin()

                  .AllowAnyMethod()

                  .AllowAnyHeader()
    );
});

var app = builder.Build();



Log.Information("Application Started");

Log.Error("Test Error Log");



if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();