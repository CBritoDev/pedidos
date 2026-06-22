using ApiPedidos.Contracts;
using ApiPedidos.Extensions;
using ApiPedidos.Infrastructure.Data;
using ApiPedidos.Infrastructure.Repositories;
using ApiPedidos.Middlewares;
using ApiPedidos.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//Colocando SeriLog para registrar erros desde a criação do app, assumindo papel de logs
builder.Host.UseSerilog((context, configuration) =>
    configuration.WriteTo.Console()
                 .WriteTo.File("logs/api-pedidos-.txt", rollingInterval : RollingInterval.Day)
);

// Add services to the container.

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddIdentity<IdentityUser, IdentityRole>() // Ativa usuários e perfis
    .AddEntityFrameworkStores<AppDbContext>() 
    .AddErrorDescriber<IdentityMensagensPortugues>()// Diz para o Identity salvar os dados no nosso banco
    .AddDefaultTokenProviders();

var chaveSecreta = builder.Configuration["JwtSettings:Secret"];

builder.Services.AddAuthentication(options =>
{
    // Dizemos que o padrão de autenticação da API é o JWT (Bearer)
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false, // Em APIs simples, não validamos quem emitiu
        ValidateAudience = false, // Nem para quem foi emitido
        ValidateLifetime = true, // Validamos se o crachá não passou da data de validade
        ValidateIssuerSigningKey = true, // Validamos a assinatura (O MAIS IMPORTANTE)
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(chaveSecreta!))
    };
})
.AddGoogle(googleOptions =>
{
    googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
    googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IStatusRepository, StatusRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();


builder.Services.AddMemoryCache(); // para guardar itens na memória do servidor e evitar consultas desnecessárias

var redisConnectionString = builder.Configuration.GetConnectionString("Redis");

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConnectionString;
    options.InstanceName = "ApiPedidos_";
});

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>(); // utilizado para interceptar erros e não deixar com erro feio na tela e de forma insegura,vazar informações
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
