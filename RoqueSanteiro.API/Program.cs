using Microsoft.EntityFrameworkCore;
using RoqueSanteiro.Application.Services;
using RoqueSanteiro.Domain.Interfaces;
using RoqueSanteiro.Infrastructure.Data;
using RoqueSanteiro.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔥 DEPENDENCY INJECTION
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<ISupermercadoRepository, SupermercadoRepository>();
builder.Services.AddScoped<IPrecoRepository, PrecoRepository>();
builder.Services.AddScoped<ProdutoService>();
builder.Services.AddScoped<SupermercadoService>();
builder.Services.AddScoped<PrecoService>();


// 🔥 DB CONTEXT
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
