using FuncionariosApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FuncionariosApi.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Funcionario> Funcionarios { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Funcionario>()
            .Property(funcionario => funcionario.Salario)
            .HasPrecision(18, 2);
    }
}