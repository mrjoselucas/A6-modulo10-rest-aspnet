using FuncionariosApi.Domain.Entities;
using FuncionariosApi.Domain.Interfaces;
using FuncionariosApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FuncionariosApi.Infrastructure.Repositories;

public class FuncionarioRepository : IFuncionarioRepository
{
    private readonly AppDbContext _context;

    public FuncionarioRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Funcionario>> GetAllAsync()
    {
        return await _context.Funcionarios.ToListAsync();
    }

    public async Task<Funcionario?> GetByIdAsync(int id)
    {
        return await _context.Funcionarios.FindAsync(id);
    }

    public async Task AddAsync(Funcionario funcionario)
    {
        await _context.Funcionarios.AddAsync(funcionario);
    }

    public void Update(Funcionario funcionario)
    {
        _context.Funcionarios.Update(funcionario);
    }

    public void Delete(Funcionario funcionario)
    {
        _context.Funcionarios.Remove(funcionario);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}