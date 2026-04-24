using MyPetClinic.Domain.Entities;
using MyPetClinic.Domain.Entities.Agendamentos;
using MyPetClinic.Domain.Enums;
using MyPetClinic.Domain.Repositories;
using MyPetClinic.Exceptions;
using MyPetClinic.Shared.Exceptions;

namespace MyPetClinic.Application.UseCases;

public class CriarPetUseCase
{
    private readonly IPetRepository _petRepository;
    private readonly IAgendamentoRepository _agendamentoRepository;

    public CriarPetUseCase(
        IPetRepository petRepository,
        IAgendamentoRepository agendamentoRepository)
    {
        _petRepository = petRepository;
        _agendamentoRepository = agendamentoRepository;
    }

    public async Task<Guid> Execute(
        string nome,
        TipoPet tipo,
        DateTime data,
        TipoAtendimento tipoAtendimento)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new DomainException(ResourceMenssagemExceptions.PetNameRequired);

        if (data < DateTime.Now)
            throw new DomainException(ResourceMenssagemExceptions.Pastpet);

        var existeHorario = await _agendamentoRepository.ExistePorData(data);

        if (existeHorario)
            throw new DomainException(ResourceMenssagemExceptions.There_alreadytimetable);

            var pet = new Pet(nome, tipo);

        var agendamento = new Agendamento(
            pet.Id,
            data,
            tipoAtendimento.ToString(),
            tipoAtendimento
        );

        await _petRepository.Adicionar(pet);
        await _agendamentoRepository.Adicionar(agendamento);

        return pet.Id;
    }
}