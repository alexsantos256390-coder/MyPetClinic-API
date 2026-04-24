using MyPetClinic.Application.PetUsecases;
using MyPetClinic.Domain.Repositories;

namespace MyPetClinic.Application.UseCases;

public class ListarPetsUseCase
{
    private readonly IPetRepository _petRepository;

    public ListarPetsUseCase(IPetRepository petRepository)
    {
        _petRepository = petRepository;
    }

    public async Task<List<PetResponse>> Execute()
    {
        var pets = await _petRepository.ListarTodos();

        return pets.Select(p => new PetResponse
        {
            Id = p.Id,
            Name = p.Name,
            Tipo = p.Tipo.ToString(),

            Agendamentos = p.Agendamentos.Select(a => new AgendamentoResponse
            {
                DataHora = a.DataHora,
                TipoAtendimento = a.TipoAtendimento.ToString()
            }).ToList()
        }).ToList();
    }
}