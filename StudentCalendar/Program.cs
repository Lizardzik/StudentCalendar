using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Application.Services;
using StudentCalendar.Components;
using StudentCalendar.Infrastructure.Desktop;
using StudentCalendar.Infrastructure.Persistence;
using StudentCalendar.Infrastructure.Storage;

const string appUrl = "http://localhost:5050";

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddSingleton<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<ICalendarImportParser, IcsCalendarImportParser>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IExamService, ExamService>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

WebApplication app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

if (app.Environment.IsDevelopment())
{
    app.Run();
}
else
{
    await app.StartAsync();
    DesktopWindowHost.RunWindow(appUrl);
    await app.StopAsync();
}