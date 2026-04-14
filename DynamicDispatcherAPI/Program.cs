
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using FluentValidation;
using DynamicApiLibrary;
using DynamicDispatcherApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

// Services
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddSingleton<IRegisterServices, RegisterServices>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderValidator>();
builder.Services.AddScoped<ITenantResolver, TenantResolver>();
builder.Services.AddScoped<TenantContext>();
builder.Services.AddDynamicApiLibrary();

// Auth (simplified placeholders)
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//.AddJwtBearer("AzureAD", o =>
//{
//    o.Authority = "https://login.microsoftonline.com/common/v2.0";
//    o.Audience = "api://your-api";
//})
//.AddJwtBearer("Google", o =>
//{
//    o.Authority = "https://accounts.google.com";
//    o.TokenValidationParameters = new TokenValidationParameters
//    {
//        ValidateIssuer = true,
//        ValidIssuers = new[] { "https://accounts.google.com", "accounts.google.com" }
//    };
//});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.DocumentFilter<DynamicApiDocumentFilter>();
});

var app = builder.Build();

// Register actions for services
var registerServices = app.Services.GetRequiredService<IRegisterServices>();
registerServices.RegisterOrderActions();

app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<TenantMiddleware>();

//app.UseAuthentication();
//app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
