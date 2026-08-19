using FuncionariosApi.Application.DTOs;
using FuncionariosApi.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FuncionariosApi.Presentation.Controllers;

[ApiController]
[Route("api/funcionarios")]
public class FuncionariosController(IFuncionarioService funcionarioService) : ControllerBase
{
   
    [HttpPost]
    [ProducesResponseType(typeof(FuncionarioOutputDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<FuncionarioOutputDto>> Create(FuncionarioInputDto dto)
    {
        var funcionario = await funcionarioService.CreateAsync(dto);
        return StatusCode(StatusCodes.Status201Created, funcionario);
    }
}
