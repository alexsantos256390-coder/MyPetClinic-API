using Microsoft.EntityFrameworkCore;
using MyPetClinic.Domain.Entities.Agendamentos;
using MyPetClinic.Domain.Repositories;
using MyPetClinic.Infrastructure.Data;

namespace MyPetClinic.Infrastructure.Repositories;

public class AgendamentoRepository : IAgendamentoRepository
{
    private readonly MyPetClinicDbContext _context;

    public AgendamentoRepository(MyPetClinicDbContext context)
    {
        _context = context;
    }

    public async Task Adicionar(Agendamento agendamento)
    {
        await _context.Agendamentos.AddAsync(agendamento);
        await _context.SaveChangesAsync();
    }
    public async Task<bool> ExistePorData(DateTime data)
    {
        return await _context.Agendamentos.AnyAsync(a => a.DataHora == data);
    }

}