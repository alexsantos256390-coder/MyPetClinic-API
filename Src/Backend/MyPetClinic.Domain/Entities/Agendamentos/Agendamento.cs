namespace MyPetClinic.Domain.Entities.Agendamentos;

using MyPetClinic.Shared.Exceptions;
using MyPetClinic.Shared;
using MyPetClinic.Exceptions;
using MyPetClinic.Domain.Enums;

public class Agendamento
{
    public Guid Id { get; private set; }

    public Guid PetId { get; private set; }

    public DateTime DataHora { get; private set; }

    public string Descricao { get; private set; }

    public TipoAtendimento TipoAtendimento { get; private set; }

   
    public Agendamento(Guid petId, DateTime dataHora, string descricao, TipoAtendimento tipoAtendimento)
    {
        if (dataHora < DateTime.Now)
            throw new DomainException(ResourceMenssagemExceptions.SchedulePast);

        Id = Guid.NewGuid();
        PetId = petId;
        DataHora = dataHora;
        Descricao = descricao;
        TipoAtendimento = tipoAtendimento; 
    }

    
    private Agendamento() { }
}