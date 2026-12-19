using backend.Data;
using backend.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("ConnectionStrings:Default не настроена");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// DI: сервис регистрируется здесь, контроллер получает его через конструктор.
// Для EF Core — Scoped: контекст живёт в пределах одного HTTP-запроса.
builder.Services.AddScoped<ITicketService, TicketService>();

var app = builder.Build();

// Swagger только в режиме Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// /health: только "процесс жив", без данных заявки
app.MapGet("/health", () => Results.Ok("ok"));

// /info: имя приложения, среда и учебная пометка
app.MapGet("/info", (IWebHostEnvironment env) => Results.Ok(new
{
    name = "Reconstruction Monitoring API",
    environment = env.EnvironmentName,
    version = "ЛР10"
}));

app.Run();