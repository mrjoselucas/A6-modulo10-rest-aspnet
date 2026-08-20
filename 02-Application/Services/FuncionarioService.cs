using FuncionariosApi.Application.DTOs;
using FuncionariosApi.Application.Interfaces;
using FuncionariosApi.Domain.Entities;
using FuncionariosApi.Domain.Interfaces;

namespace FuncionariosApi.Application.Services;

public class FuncionarioService(IFuncionarioRepository funcionarioRepository) : IFuncionarioService
{
    public async Task<FuncionarioOutputDto> CreateAsync(FuncionarioInputDto dto)
    {
        var funcionario = new Funcionario
        {
            Nome = dto.Nome,
            Cargo = dto.Cargo,
            Salario = dto.Salario,
            Departamento = dto.Departamento
        };

        await funcionarioRepository.AddAsync(funcionario);
        await funcionarioRepository.SaveChangesAsync();

        return ToOutputDto(funcionario);
    }

    public async Task<IEnumerable<FuncionarioOutputDto>> GetAllAsync()
    {
        var funcionarios = await funcionarioRepository.GetAllAsync();

        return funcionarios.Select(ToOutputDto);
    }

    public async Task<FuncionarioOutputDto> GetByIdAsync(int id)
    {
        var funcionario = await funcionarioRepository.GetByIdAsync(id);

        if (funcionario is null)
        {
            throw new KeyNotFoundException("Funcionário não encontrado.");
        }

        return ToOutputDto(funcionario);
    }

    public async Task UpdateAsync(int id, FuncionarioInputDto dto)
    {
        var funcionario = await funcionarioRepository.GetByIdAsync(id);

        if (funcionario is null)
        {
            throw new KeyNotFoundException("Funcionário não encontrado.");
        }

        funcionario.Nome = dto.Nome;
        funcionario.Cargo = dto.Cargo;
        funcionario.Salario = dto.Salario;
        funcionario.Departamento = dto.Departamento;

        funcionarioRepository.Update(funcionario);
        await funcionarioRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var funcionario = await funcionarioRepository.GetByIdAsync(id);

        if (funcionario is null)
        {
            throw new KeyNotFoundException("Funcionário não encontrado.");
        }

        funcionarioRepository.Delete(funcionario);
        await funcionarioRepository.SaveChangesAsync();
    }

    private static FuncionarioOutputDto ToOutputDto(Funcionario funcionario) => new()
    {
        Id = funcionario.Id,
        Nome = funcionario.Nome,
        Cargo = funcionario.Cargo,
        Salario = funcionario.Salario,
        Departamento = funcionario.Departamento,
        Ativo = funcionario.Ativo
    };
}
