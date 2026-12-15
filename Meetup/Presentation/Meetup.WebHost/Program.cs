using FluentValidation;
using FluentValidation.AspNetCore;
using Meetup.Application.Services.Abstractions;
using Meetup.Application.Services.Implementations;
using Meetup.Application.Services.Mapping;
using Meetup.Infrastructure.EntityFramework;
using Meetup.WebHost.Helpers;
using Meetup.WebHost.Mapping;
using Meetup.WebHost.Middlewares;
using Repositories.Implementations;

var builder = WebApplication.CreateBuilder(args);

// 1. Получаем строку подключения
var dbConnectionString = builder.Configuration.GetConnectionString("ApplicationDbContext")
    ?? throw new InvalidOperationException("Connection string is not configured.");

// 2. Подключаем Инфраструктуру (DbContext + Репозитории) одной строкой!
builder.Services.AddInfrastructure(dbConnectionString);

// 3. AutoMapper (подключаем профили из Application и WebHost)
builder.Services.AddAutoMapper(typeof(ApplicationProfile), typeof(PresentationProfile));

// 4. Application-сервисы (Организаторы, Участники, Мероприятия, Типы)
builder.Services.AddScoped<IOrganizerApplicationService, OrganizerApplicationService>();
builder.Services.AddScoped<IAttendeeApplicationService, AttendeeApplicationService>();
builder.Services.AddScoped<IEventApplicationService, EventApplicationService>();
builder.Services.AddScoped<IEventTypeApplicationService, EventTypeApplicationService>();

// 5. FluentValidation (включаем валидацию запросов)
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddFluentValidationAutoValidation();

// 6. Контроллеры и Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => {
    // Опционально: скрываем HealthCheck из Swagger, если он не нужен
    // c.DocInclusionPredicate((docName, apiDesc) => !apiDesc.RelativePath!.Contains("Health"));
});

var app = builder.Build();

// 7. Middleware для перехвата ошибок (должен идти ДО MapControllers!)
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

// 8. Автоматическое применение миграций при запуске (через твой Helper)
app.MigrateDatabase<ApplicationDbContext>();

app.Run();