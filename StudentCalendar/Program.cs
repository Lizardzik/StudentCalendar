using Microsoft.EntityFrameworkCore;
using StudentCalendar.Application.Interfaces;
using StudentCalendar.Application.Services;
using StudentCalendar.Components;
using StudentCalendar.Infrastructure.Desktop;
using StudentCalendar.Infrastructure.Persistence;
using StudentCalendar.Infrastructure.Storage;

Directory.SetCurrentDirectory(AppContext.BaseDirectory);
TaskbarOverlayInterop.SetProcessAppId("StudentCalendar.DesktopApp");

const string appUrl = "http://localhost:5050";

using Mutex singleInstanceMutex = new(true, "StudentCalendarSingleInstanceMutex", out bool isNewInstance);
using EventWaitHandle toggleWindowSignal = new(false, EventResetMode.AutoReset, "StudentCalendarToggleWindowEvent");

if (!isNewInstance)
{
    toggleWindowSignal.Set();
    return;
}

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddSingleton<WindowsTaskbarNotificationService>();
builder.Services.AddSingleton<ITaskbarNotificationService>(sp =>
    sp.GetRequiredService<WindowsTaskbarNotificationService>());

builder.Services.AddSingleton<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<ICalendarImportParser, IcsCalendarImportParser>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IExamService, ExamService>();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IDeadlineAlertService, DeadlineAlertService>();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options =>
    {
        options.DetailedErrors = builder.Environment.IsDevelopment();
    });
WebApplication app = builder.Build();

app.UseDeveloperExceptionPage();
app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
    DefaultContentType = "application/octet-stream"
});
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
    WindowsTaskbarNotificationService notificationService =
        app.Services.GetRequiredService<WindowsTaskbarNotificationService>();
    DesktopWindowHost.RunWindow(appUrl, toggleWindowSignal, notificationService);
    await app.StopAsync();
}