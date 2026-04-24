using MyPetClinic.Domain.Repositories;
using MyPetClinic.Exceptions;
using MyPetClinic.Shared.Exceptions;

namespace MyPetClinic.Application.UseCases;

public class DeletarPetUseCase
{
    private readonly IPetRepository _petRepository;

    public DeletarPetUseCase(IPetRepository petRepository)
    {
        _petRepository = petRepository;
    }

    public async Task Execute(Guid petId)
    {
        var pet = await _petRepository.BuscarporId(petId);

        if (pet is null)
            throw new DomainException(ResourceMenssagemExceptions.PetNotFound);

        await _petRepository.Deletar(pet);
    }
}