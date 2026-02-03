using CompanyEmployees.Extensions;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.HttpOverrides;
using LoggerService;
using NLog;
using Contracts;
using CompanyEmployees;
using CompanyEmployees.Presentation.ActionFilters;
using Microsoft.AspNetCore.Mvc;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

LogManager.Setup().LoadConfigurationFromFile(string.Concat(Directory.GetCurrentDirectory(), $"/nlog.config"));
builder.Services.ConfigureSwagger();

builder.Services.ConfigureVersioning();
builder.Services.ConfigureCors();
//builder.Services.ConfigureIISIntegration();
builder.Services.ConfigureLoggerService();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.ConfigureSqlContext(builder.Configuration);
builder.Services.ConfigureRpositoryManager();
builder.Services.ConfigureServiceManager();


builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true; //This snippet ensures that the program does not use the default implementation that the [ApiController] attribute provides for validating an empty request.
});



builder.Services.AddScoped<ValidationFilterAttribute>();
//builder.Services.ConfigureResponseCaching();
builder.Services.AddAuthentication();
builder.Services.ConfigureUserIdentity();
builder.Services.ConfigureJwT(builder.Configuration);
builder.Services.AddJwtConfiguration(builder.Configuration);
//builder.Services.ConfigureRoleIdentity();

builder.Services.ConfigureGlobalRateLimiter();
builder.Services.ConfigureOutputCaching();  
builder.Services.AddControllers(options =>
{
    options.RespectBrowserAcceptHeader = true;
    options.ReturnHttpNotAcceptable = true;
    options.CacheProfiles.Add("defaultCache", new CacheProfile { Duration = 45 });
    options.CacheProfiles.Add("120SecondsCacheProfile", new CacheProfile { Duration = 120 });
}).AddXmlDataContractSerializerFormatters()
  .AddApplicationPart(typeof(CompanyEmployees.Presentation.AssemblyReference).Assembly);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Code Maze Api v1");
    c.SwaggerEndpoint("/swagger/v2/swagger.json", "Code Maze Api v2");
});

// Configure the HTTP request pipeline.
/*var logger = app.Services.GetRequiredService<ILoggerManager>();
app.ConfigureExceptionHandler(logger);*/ 

app.UseExceptionHandler(opts => { });
if(app.Environment.IsProduction())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.All
});

app.UseRateLimiter();
app.UseCors("CorsPolicy");
//app.UseResponseCaching();
app.UseOutputCache();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
