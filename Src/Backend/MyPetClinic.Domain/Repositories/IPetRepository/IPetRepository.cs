using MyPetClinic.Domain.Entities;

namespace MyPetClinic.Domain.Repositories;

public interface IPetRepository
{
    Task<bool> Existe(Guid petId);

    Task Adicionar(Pet pet);

    Task<Pet?> BuscarporId (Guid id);

    Task<List<Pet>> ListarTodos();

    Task Deletar(Pet pet);
}