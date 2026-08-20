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

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(FuncionarioOutputDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FuncionarioOutputDto>> GetById(int id)
    {
        try
        {
            var funcionario = await funcionarioService.GetByIdAsync(id);

            return Ok(funcionario);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, FuncionarioInputDto dto)
    {
        try
        {
            await funcionarioService.UpdateAsync(id, dto);

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await funcionarioService.DeleteAsync(id);

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(FuncionarioOutputDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<FuncionarioOutputDto>> Create(FuncionarioInputDto dto)
    {
        var funcionario = await funcionarioService.CreateAsync(dto);
        return StatusCode(StatusCodes.Status201Created, funcionario);
    }
}
