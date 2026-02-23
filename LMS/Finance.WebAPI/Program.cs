using Finance.Application;
using Finance.Infra;
using Galaxy.ApiUtility;
using Galaxy.Application;
using Galaxy.Application.Mapper;
using Galaxy.Domain.Models;
using Galaxy.Infra;
using Galaxy.Infra.Middleware;
using Galaxy.MultiTenant;
using Galaxy.MultiTenant.DbPlugin;
using Galaxy.Utility;
using Galaxy.Workflow.Runtime.Application;
using Galaxy.Workflow.Template.Application;
using ITGAcc.Integration.Application;
using ITGAccounts.S2SLogic;
using LMS.Persistence;
using LMS.S2SLogic;
using LMS.Utility;
using LoanMasterModule.Application;
using LoanMasterModule.Infra;
using Master.Application;
using Master.Infra;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);
builder.Services.RegisterS2SLogic();

// Add services to the container.

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthorizationPolicy();
builder.Services.AddJwtAuthentication();
builder.Services.AddScoped<BaseRequestProfile>();
builder.Services.AddScoped<JsonToken>();
builder.Services.AddScoped<BaseRequestProfileMiddleware>();
builder.Services.AddScoped<AppMessageResolver>();
builder.Services.AddScoped<JsonTokenMiddleware>();


builder.Services.AddScoped<ITenantProvider, MultiTenantDbPlugIn>(p =>
    new MultiTenantDbPlugIn(p.GetRequiredService<BaseRequestProfile>(),
        builder.Configuration.GetConfigurationFromDataBaseSettings("DBProvider"),
        builder.Configuration.GetDecryptedConnectionString(),
        p.GetRequiredService<IMemoryCache>())
);
var conn = builder.Configuration.GetDecryptedConnectionString();
var tt = builder.Configuration.GetConfigurationFromDataBaseSettings("DBProvider");



//var val = builder.Configuration.GetValue<TimeSpan>("TableCaching:CacheExpirationTime");
// Register caching for commonly used tables
builder.Services.RegisterTableCaching(builder.Configuration.GetConfigurationFromTableCaching("Tables"),
builder.Configuration.GetValue<TimeSpan>("TableCaching:CacheExpirationTime"));

// Register database context and services
builder.Services.AddDbContext<LmsDbContext>(optionsBuilder => optionsBuilder.EnableSensitiveDataLogging());
builder.Services.AddScoped<IQueryable<User>>(x => x.GetRequiredService<LmsDbContext>().Set<User>().Cast<User>());
builder.Services.AddScoped<ITGDbContext>(provider => provider.GetRequiredService<LmsDbContext>());

builder.Services.RegisterFinanceInfra();
builder.Services.RegisterDependentInfra();
builder.Services.RegisterFinanceServices();
builder.Services.RegisterBaseApplicationServices();
builder.Services.RegisterBaseAccountsServices();
builder.Services.RegisterAccountsS2SLogic();
//builder.Services.RegisterAdminDependencies();
builder.Services.RegisterMasterServices();
builder.Services.AddScoped<IMasterUow, MasterUow>();       // change this 2 Uow's in future and make it more clean code
builder.Services.AddScoped<ILoanApplicationUow, LoanApplicationUow>();  // a service should not depend on other solution folder's infra

// ------------------------------------------------------
// Workflow & Ledger Services
// ------------------------------------------------------
builder.Services.RegisterWorkFlowUtilityServices();
builder.Services.RegisterWorkflowTemplateServices();
builder.Services.RegisterWorkflowRuntimeServices();  ///
builder.Services.RegisterLedgerUtilityServices();


// ------------------------------------------------------
// Ref No, S2S, Accounts
// ------------------------------------------------------
builder.Services.RegisterRefNoUtilityServices();
builder.Services.RegisterBaseAccountsServices();
builder.Services.RegisterAccountsS2SLogic();


// ------------------------------------------------------
// External HTTP Clients
// ------------------------------------------------------
//builder.Services.AddHttpClient<FinanceTemplateService>();

builder.Services.AddControllers().AddJsonOptions(options => {
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.IgnoreReadOnlyProperties = true;
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());

});
builder.Logging.AddConsole(options => {
    options.LogToStandardErrorThreshold = LogLevel.Debug;
});

// Configure API behavior for better error handling
builder.Services.Configure<ApiBehaviorOptions>(options => {
    options.SuppressModelStateInvalidFilter = true;
});


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerServices();
builder.Services.AddSwaggerGen(options => {
    options.UseAllOfToExtendReferenceSchemas();
    options.EnableAnnotations();

    // Ensure Swagger correctly detects nullability
    options.SupportNonNullableReferenceTypes();
});


// Configure hosting mechanism
if (builder.Configuration.GetConfigurationFromAppSettings("HostingMechanism") == "Kestrel")
{
    builder.WebHost.UseKestrel(options => {
        options.Limits.MaxRequestBodySize = long.MaxValue;
        options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(10);
        options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(10);

        var portString = builder.Configuration.GetConfigurationFromAppSettings("ListeningPort");
        options.ListenAnyIP(int.TryParse(portString, out var parsedPort) ? parsedPort : 9850);
    });
}
else
{
    builder.WebHost.UseIISIntegration();
}
builder.Services.AddGlobalExceptionHandler();
var app = builder.Build();
app.UseExceptionHandler();
app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

// Enable Swagger UI in Development
var Enviroment = builder.Configuration.GetConfigurationFromAppSettings("Environment");
if (string.Equals(Enviroment, "Development"))
{
    app.UseSwagger();
    app.UseSwaggerUI(c => {
        c.SwaggerEndpoint(builder.Configuration.GetConfigurationFromAppSettings("SwaggerPath"), "API V1");
    });
}
// Configure the HTTP request pipeline.

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<JsonTokenMiddleware>();
app.UseMiddleware<BaseRequestProfileMiddleware>();

app.MapControllers();
app.Run();


