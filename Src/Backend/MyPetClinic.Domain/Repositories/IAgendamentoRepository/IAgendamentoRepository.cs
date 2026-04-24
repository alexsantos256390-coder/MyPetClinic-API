using MyPetClinic.Domain.Entities.Agendamentos;

namespace MyPetClinic.Domain.Repositories;

public interface IAgendamentoRepository
{
    Task Adicionar(Agendamento agendamento);
    Task<bool> ExistePorData(DateTime data);
}