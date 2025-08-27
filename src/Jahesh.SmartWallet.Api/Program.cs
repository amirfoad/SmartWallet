using Jahesh.SmartWallet.Api.Authentication;
using Jahesh.SmartWallet.Api.Helper;
using Jahesh.SmartWallet.Api.Helper.Filters;
using Jahesh.SmartWallet.Application;
using Jahesh.SmartWallet.Domain;
using Jahesh.SmartWallet.Infrastructure;
using Jahesh.SmartWallet.Persistence;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddControllers(opt =>
{
    opt.Filters.Add(new ProducesAttribute("application/json"));
    opt.Filters.Add(typeof(BadRequestResultFilterAttribute));
    opt.Filters.Add(typeof(NotFoundResultAttribute));
    opt.Filters.Add(typeof(TransactionFilterAttribute));
});
builder.Services.ConfigureApiVersioning();

builder.Services.AddHttpContextAccessor();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGenWithBasicAuth();
builder.Services.ConfigureSwagger();

builder.Services.AddApplication()
    .AddBasicAuthentication(builder.Configuration)
    .AddInfrastructure()
    .AddDomainServices()
    .AddPersistence(builder.Configuration);
builder.Services.AddScoped<ExceptionHandlingMiddleware>();
//configure logging
builder.ConfigureLogging(builder.Configuration);

//configure cors
var myAllowSpecificOrigins = "_allowAll";
builder.Services.AddCors(options =>
    options.AddPolicy(myAllowSpecificOrigins,
        p =>
        {
            p.AllowAnyOrigin();
            p.AllowAnyMethod();
            p.AllowAnyHeader();
        }));

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}

app.UseSwaggerAndUI();
app.UseStaticFiles();

//configure logging
app.UseHttpLogging();

//Cors
app.UseCors(myAllowSpecificOrigins);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();