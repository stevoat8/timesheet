using TimeSheet.Api.Services;
using TimeSheet.Persistence;

var builder = WebApplication.CreateBuilder(args);

var dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "Data");
Directory.CreateDirectory(dataDirectory);

var connectionString = builder.Configuration.GetConnectionString("TimeSheet")
                       ?? $"Data Source={Path.Combine(dataDirectory, "timesheet.db")}";

builder.Services.AddControllers();
builder.Services.AddPersistence(connectionString);
builder.Services.AddScoped<IMonthlyStatisticsCalculator, MonthlyStatisticsCalculator>();
builder.Services.AddScoped<IMonthlyTimesheetService, MonthlyTimesheetService>();
builder.Services.AddScoped<IWorkdayService, WorkdayService>();
builder.Services.AddScoped<IWeeklyScheduleService, WeeklyScheduleService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

await app.Services.ApplyMigrationsAsync();

app.Run();
