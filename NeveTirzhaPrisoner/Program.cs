using Microsoft.EntityFrameworkCore;
using NeveTirzahPrison;
using NeveTirzhaPrisoner.Core;
using NeveTirzhaPrisoner.Core.Repositories;
using NeveTirzhaPrisoner.Core.Services;
using NeveTirzhaPrisoner.Data.Repositories;
using NeveTirzhaPrisoner.Service;

var builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsDevelopment())
{
    throw new InvalidOperationException(
        "This unauthenticated management demo can only run in the Development environment. " +
        "Do not use it to store real resident or staff records.");
}

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPrisonerService, PrisonerService>();
builder.Services.AddScoped<IPrisonerRepository, PrisonerRepository>();
builder.Services.AddScoped<IPrisonerGuardService, PrisonGuardService>();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddScoped<IPrisonerGuardRepository, PrisonerGuardRepository>();
builder.Services.AddScoped<IRehabilitationProgramsService, RehabilitationProgramsService>();
builder.Services.AddScoped<IRehabilitationProgramsRepository, RehabilitationProgramsRepository>();
builder.Services.AddScoped<IResidentFileService, ResidentFileService>();
builder.Services.AddScoped<IResidentFileRepository, ResidentFileRepository>();
builder.Services.AddScoped<IDisciplineReportService, DisciplineReportService>();
builder.Services.AddScoped<IDisciplineReportRepository, DisciplineReportRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DataContext>();
    dbContext.Database.EnsureCreated();
    dbContext.Database.ExecuteSqlRaw(@"
        CREATE TABLE IF NOT EXISTS ResidentFileRecords (
            PrisonerId INTEGER NOT NULL PRIMARY KEY,
            ProfileJson TEXT NOT NULL,
            UpdatedAtUtc TEXT NOT NULL,
            FOREIGN KEY (PrisonerId) REFERENCES prisoners (Id) ON DELETE CASCADE
        );
        CREATE TABLE IF NOT EXISTS DisciplineReports (
            Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
            PrisonerId INTEGER NOT NULL,
            StaffId INTEGER NULL,
            ReportNumber TEXT NOT NULL,
            IncidentDate TEXT NOT NULL,
            IssueDate TEXT NOT NULL,
            ReviewStatus TEXT NOT NULL,
            ReportJson TEXT NOT NULL,
            CreatedAtUtc TEXT NOT NULL,
            UpdatedAtUtc TEXT NOT NULL,
            FOREIGN KEY (PrisonerId) REFERENCES prisoners (Id) ON DELETE CASCADE,
            FOREIGN KEY (StaffId) REFERENCES prisonGuards (Id) ON DELETE SET NULL
        );
        CREATE UNIQUE INDEX IF NOT EXISTS IX_DisciplineReports_ReportNumber
            ON DisciplineReports (ReportNumber);
    ");
}

// Configure the HTTP request pipeline.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "swagger";
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "NeveTirzhaPrisoner API V1");
});

app.UseAuthorization();
app.MapControllers();

app.Run();
