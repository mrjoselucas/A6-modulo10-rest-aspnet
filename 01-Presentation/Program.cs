using FuncionariosApi.Application.Interfaces;
using FuncionariosApi.Application.Services;
using FuncionariosApi.Domain.Interfaces;
using FuncionariosApi.Infrastructure.Data;
using FuncionariosApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
builder.Services.AddScoped<IFuncionarioService, FuncionarioService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();