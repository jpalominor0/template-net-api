
var builder = WebApplication.CreateBuilder(args);

builder.AddLogging();
builder.AddServiceDefaults();

Secrets.Init(x =>
{
    x.BannerDatabaseConecctionString = EncryptionLibrary.StringEncryptor.Decrypt(builder.Configuration.GetConnectionString("BannerConnection"));
    x.UcciDatabaseConecctionString = EncryptionLibrary.StringEncryptor.Decrypt(builder.Configuration.GetConnectionString("UcciConnection"));
    x.ADServer = EncryptionLibrary.StringEncryptor.Decrypt(builder.Configuration.GetValue<string>("ActiveDirectory:ADServer"));
    x.ADPath = EncryptionLibrary.StringEncryptor.Decrypt(builder.Configuration.GetValue<string>("ActiveDirectory:ADPath"));
    x.ADPassword = EncryptionLibrary.StringEncryptor.Decrypt(builder.Configuration.GetValue<string>("ActiveDirectory:ADPassword"));
    x.ADUser = EncryptionLibrary.StringEncryptor.Decrypt(builder.Configuration.GetValue<string>("ActiveDirectory:ADUser"));
    x.GmailAdminEmail = EncryptionLibrary.StringEncryptor.Decrypt(builder.Configuration.GetValue<string>("GmailAdminEmail"));
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<HandleHttpRequest>();

builder.Services.AddInfraestructureService(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddSwagger();
builder.Services.AddCors(options =>
{
    var corsOriginsAllowed = builder.Configuration.GetSection("alloworigins").Get<List<string>>();
    var origins = corsOriginsAllowed != null ? corsOriginsAllowed.ToArray() : ["*"];
    options.AddPolicy("CorsPolicy",
        builder => builder
        .WithOrigins().AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader());
});



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
Constants.IsInDevelopment = Convert.ToBoolean(builder.Configuration["IsInDevelopment"]);
app.UsePathBase(builder.Configuration["Information:PathBase"] ?? "/");

app.UseSwaggerDocumentation();
app.UseAuthorization();
app.UseMiddleware<ExceptionMiddleware>();

app.MapNivel();
app.MapCuentaCorrienteBanner();
app.MapUbigeo();
app.UseCors("CorsPolicy");

try
{
    Log.Logger = LogginConfiguration.AddLoggerConfiguration(app);
    Serilog.Debugging.SelfLog.Enable(msg =>
    {
        Debug.Print(msg);
    });
    if (Constants.IsInDevelopment)
    {
        Serilog.Debugging.SelfLog.Enable(msg =>
        {
            Debug.Print(msg);
        });
    }
    Log.Logger.Information("Iniciando App");
    app.Run();
}
catch (Exception ex)
{
    Log.Logger.Error("Error iniciando App: " + ex.ToString());
    Log.Fatal(ex, "Application start-up failed");
}
finally
{
    Log.CloseAndFlush();
}


