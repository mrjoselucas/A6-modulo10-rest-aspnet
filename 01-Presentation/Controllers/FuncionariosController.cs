using FuncionariosApi.Application.DTOs;
using FuncionariosApi.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FuncionariosApi.Presentation.Controllers;

[ApiController]
[Route("api/funcionarios")]
public class FuncionariosController(IFuncionarioService funcionarioService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(
        typeof(IEnumerable<FuncionarioOutputDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<FuncionarioOutputDto>>> GetAll()
    {
        var funcionarios = await funcionarioService.GetAllAsync();

        return Ok(funcionarios);
    }

    [HttpPost]
    [ProducesResponseType(typeof(FuncionarioOutputDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<FuncionarioOutputDto>> Create(FuncionarioInputDto dto)
    {
        var funcionario = await funcionarioService.CreateAsync(dto);
        return StatusCode(StatusCodes.Status201Created, funcionario);
    }
}
