using SquadsMaster.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────────────────────────────────────────

builder.Services.AddControllersWithViews();
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
});   // for API controllers

builder.Services.AddSingleton<ResponseStore>();
builder.Services.AddSingleton<LobbyAliasStore>();
builder.Services.AddScoped<ParticipantFileService>();
builder.Services.AddHostedService<StaleResponseCleanupService>();

// ── App ───────────────────────────────────────────────────────────────────────

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ── Routes ────────────────────────────────────────────────────────────────────

// Public participant form
app.MapControllerRoute("join", "join/{code}", new { controller = "Participant", action = "Join" });

// API endpoints (ResponseController, DistributeController, ScheduleController)
app.MapControllers();

// MVC views
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

app.Run();