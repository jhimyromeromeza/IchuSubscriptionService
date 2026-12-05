using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SubscriptionApiService.Shared.Domain.Repositories;
using SubscriptionApiService.Shared.Infrastructure.Persistence.EFC.Configuration;
using SubscriptionApiService.Shared.Infrastructure.Persistence.EFC.Repositories;
using SubscriptionApiService.Subscriptions.Application.ACL;
using SubscriptionApiService.Subscriptions.Application.Internal.CommandServices;
using SubscriptionApiService.Subscriptions.Application.Internal.OutBoundServices;
using SubscriptionApiService.Subscriptions.Application.Internal.QueryServices;
using SubscriptionApiService.Subscriptions.Domain.Repositories;
using SubscriptionApiService.Subscriptions.Domain.Services.Commands;
using SubscriptionApiService.Subscriptions.Domain.Services.Queries;
using SubscriptionApiService.Subscriptions.Infrastructure.Messaging.RabbitMQ;
using SubscriptionApiService.Subscriptions.Infrastructure.Niubiz;
using SubscriptionApiService.Subscriptions.Infrastructure.Persistence.EFC.Repositories;
using SubscriptionApiService.Subscriptions.Infrastructure.Plans;
using SubscriptionApiService.Subscriptions.Interfaces.ACL;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Service Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
});

//configuration authentication
var secret = builder.Configuration["TokenSettings:Secret"]!;
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(secret)
            ),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = false,
            
            ClockSkew = TimeSpan.Zero
        };
        
        // Obtener el JWT desde la cookie
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies["access_token"];

                return Task.CompletedTask;
            }
        };
        
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddHttpContextAccessor();

// add HttpClient Plans
builder.Services.AddHttpClient<IPlansClient, PlansClient>(
    client =>
    {
        client.BaseAddress = new Uri(
            builder.Configuration["Services:Plans"]!
        );
    }
);

//add HttpClient Niubiz
builder.Services.AddHttpClient<INiubizService, NiubizService>();

//RabbitMQ
builder.Services.AddHostedService<UserRegisteredConsumer>();
// TokenSettings Configuration

//builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));
builder.Services.AddScoped<IPaymentSimulator, PaymentSimulator>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


builder.Services.AddHttpContextAccessor();


// Service Subscription
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<ISubscriptionCommandService, SubscriptionCommandServiceImpl>();
builder.Services.AddScoped<ISubscriptionsContextFacade, SubscriptionsContextFacade>();
builder.Services.AddScoped<ISubscriptionQueryService, SubscriptionQueryServiceImpl>();

// Add Databases Services
builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();
    }
    else if (builder.Environment.IsProduction())
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
            .LogTo(Console.WriteLine, LogLevel.Error);
        
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});


var app = builder.Build();

// Verify if the database exists and create it if it doesn't
using var scope = app.Services.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
context.Database.EnsureCreated();

// Swagger en todos los entornos
app.UseSwagger();

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "IAM API v1");
    options.RoutePrefix = "swagger";
});

app.UseCors("AngularPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();

//app.UseMiddleware<RequestAuthorizationMiddleware>();
app.MapControllers();

app.Run();