using Microsoft.AspNetCore.Mvc;
using MyPetClinic.Application.PetUsecases;
using MyPetClinic.Application.UseCases;

namespace MyPetClinic.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PetController : ControllerBase
{
    private readonly CriarPetUseCase _criarPetUseCase;
    private readonly ListarPetsUseCase _listarPetsUseCase;
    private readonly DeletarPetUseCase _deletarPetUseCase;

    public PetController(
        CriarPetUseCase criarPetUseCase,
        ListarPetsUseCase listarPetsUseCase,
        DeletarPetUseCase deletarPetUseCase)
    {
        _criarPetUseCase = criarPetUseCase;
        _listarPetsUseCase = listarPetsUseCase;
        _deletarPetUseCase = deletarPetUseCase;
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarPetRequest request)
    {
        var id = await _criarPetUseCase.Execute(
            request.Nome,
            request.tipo,
            request.Data,
            request.TipoAtendimento
        );

        return CreatedAtAction(nameof(Listar), new { id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var pets = await _listarPetsUseCase.Execute();

        return Ok(pets);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(Guid id)
    {
        await _deletarPetUseCase.Execute(id);

        return NoContent();
    }
}