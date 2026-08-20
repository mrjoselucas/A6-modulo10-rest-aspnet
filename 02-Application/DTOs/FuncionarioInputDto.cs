using System.ComponentModel.DataAnnotations;

namespace FuncionariosApi.Application.DTOs;

public class FuncionarioInputDto
{
    [Required]
    public string Nome { get; set; } = string.Empty;

    [Required]
    public string Cargo { get; set; } = string.Empty;

    [Range(typeof(decimal),"0.01","79228162514264337593543950335",ParseLimitsInInvariantCulture = true)]
    public decimal Salario { get; set; }

    [Required]
    public string Departamento { get; set; } = string.Empty;
}
