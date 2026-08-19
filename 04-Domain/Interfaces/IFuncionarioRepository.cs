using FuncionariosApi.Domain.Entities;

namespace FuncionariosApi.Domain.Interfaces;

public interface IFuncionarioRepository
{
    Task<IEnumerable<Funcionario>> GetAllAsync();
    Task<Funcionario?> GetByIdAsync(int id);
    Task AddAsync(Funcionario funcionario);
    void Update(Funcionario funcionario);
    void Delete(Funcionario funcionario);
    Task SaveChangesAsync();
}
