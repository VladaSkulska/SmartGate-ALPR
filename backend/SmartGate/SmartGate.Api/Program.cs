using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Microsoft.EntityFrameworkCore;
using SmartGate.Api.Data;
using SmartGate.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

builder.Services.AddRazorPages();
builder.Services.AddWebEncoders(o => o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));
builder.Services.AddControllers()
    .AddJsonOptions(o =>
        o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(o => o
    .UseNpgsql(builder.Configuration.GetConnectionString("Default"))
    .UseSnakeCaseNamingConvention());

if (builder.Configuration.GetValue<bool>("MlService:UseMock"))
    builder.Services.AddSingleton<IMlClient, MockMlClient>();
else
    builder.Services.AddHttpClient<IMlClient, HttpMlClient>(c =>
    {
        c.BaseAddress = new Uri(builder.Configuration["MlService:BaseUrl"]!);
        c.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue("MlService:TimeoutSeconds", 10));
    });

builder.Services.AddSingleton<PlateNormalizer>();
builder.Services.AddSingleton<ImageStorage>();
builder.Services.AddScoped<AccessService>();
builder.Services.AddScoped<RecognitionService>();
builder.Services.AddScoped<WhitelistService>();
builder.Services.AddScoped<EventService>();
builder.Services.AddScoped<EvaluationService>();

var app = builder.Build();

// Warm-up: open the DB connection and build the EF Core model at startup, so this one-time
// cost isn't counted in the processing time of the first real check.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        await db.WhitelistPlates.AnyAsync();
        await db.AccessEvents.AnyAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Database warm-up failed; is PostgreSQL running?");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();

app.UseAuthorization();

app.UseStaticFiles();
app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();
app.MapControllers();

app.Run();
