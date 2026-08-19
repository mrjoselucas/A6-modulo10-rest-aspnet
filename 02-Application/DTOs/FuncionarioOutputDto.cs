namespace FuncionariosApi.Application.DTOs;

public class FuncionarioOutputDto
{
    public int Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Cargo { get; init; } = string.Empty;
    public decimal Salario { get; init; }
    public string Departamento { get; init; } = string.Empty;
    public bool Ativo { get; init; }
}
