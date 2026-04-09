using Microsoft.EntityFrameworkCore;
using PaymentContext.Api.Data;
using PaymentContext.Api.Repositories;
using PaymentContext.Api.Services;
using PaymentContext.Domain.Repositories;
using PaymentContext.Domain.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Banco de dados SQLite
builder.Services.AddDbContext<DataContext>(opt =>
    opt.UseSqlite("Data Source=payment.db"));

// Injeção de Dependência
builder.Services.AddTransient<IStudentRepostory, StudentRepository>();
builder.Services.AddTransient<IEmailService, EmailService>();

var app = builder.Build();

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();