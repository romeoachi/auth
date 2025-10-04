using InexaAuth.Infrastructure.Persistence;
using InexaAuth.Shareds.Apis.Filters.Actions;
using InexaAuth.Shareds.Apis.Swaggers;
using InexaAuth.Shareds.Configurations;
using InexaAuth.Shareds.Loggins.ServicesRegistrations;
using InexaAuth.Shareds.Services.Encryption;
using InexaAuth.Shareds.Settings;
using InexaAuth.Shareds.Middlewares;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);
var configuation = builder.Configuration;

builder.AddConfigurations();
builder.AddSerilogConfiguration();


var allowedOrigines = configuation.GetSection("AllowedOrigins").Value!;
builder.Services.ConfigureCors(allowedOrigines);


// Add services
builder.Services.AddAuthDatabaseSettings(configuation);

// Services Redis
builder.Services.AddRedisSettings(builder.Configuration);

// Services Redis
builder.Services.AddDapperSettings(builder.Configuration);


// Hsts : Production et Test/Staging
builder.AddAddHstsSettings();

builder.Services.AddControllers(options =>
{
	options.Filters.Add<ResponseWrapperFilter>(order: 0);
}).AddJsonOptions();

builder.Services.AddHttpContextAccessor();
builder.Services.AddServiceVersioning();
builder.Services.AddEndpointsApiExplorer();


// Encryption
builder.Services.AddSingleton<IEncryptionService, AesGcmEncryptionService>();

// MassTransit (RabbitMQ)
builder.Services.AddMassTransit(x =>
{
	x.UsingRabbitMq((context, cfg) =>
	{
		cfg.Host(builder.Configuration["RabbitMQ:Host"], h =>
		{
			h.Username(builder.Configuration["RabbitMQ:Username"]);
			h.Password(builder.Configuration["RabbitMQ:Password"]);
		});
	});
});

// Dapper: pas de service DI nécessaire, utilisable directement via IDbConnection injecté
// Swagger avec wrapper + exemples
builder.Services.AddSwaggerResponseWrapper();

var app = builder.Build();

app.UseAppMiddleware();

// Seed DB & create root admin
//app.UseSeeData();

app.Run();
