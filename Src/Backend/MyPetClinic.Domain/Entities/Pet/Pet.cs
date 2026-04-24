namespace MyPetClinic.Domain.Entities;

using MyPetClinic.Domain.Enums;
using MyPetClinic.Exceptions;
using MyPetClinic.Shared;
using MyPetClinic.Shared.Exceptions;
using MyPetClinic.Domain.Entities.Agendamentos;

public class Pet
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public TipoPet Tipo { get; private set; }

  
    public List<Agendamento> Agendamentos { get; private set; } = new();

    private Pet() { }

    public Pet(string nome, TipoPet tipo)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException(ResourceMenssagemExceptions.PetNameRequired);

        Id = Guid.NewGuid();
        Name = nome;
        Tipo = tipo;
    }
}