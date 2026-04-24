using Microsoft.EntityFrameworkCore;
using MyPetClinic.Domain.Entities;
using MyPetClinic.Domain.Repositories;
using MyPetClinic.Infrastructure.Data;

namespace MyPetClinic.Infrastructure.Repositories;

public class PetRepository :IPetRepository
{
    private readonly MyPetClinicDbContext _context;

    public PetRepository(MyPetClinicDbContext context)
    {
        _context = context;
    }

    public async Task Adicionar(Pet pet)
    {
        await _context.Pets.AddAsync(pet);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Pet>> ListarTodos()
    {
        return await _context.Pets
             .Include(p => p.Agendamentos) 
             .ToListAsync();

    }

    public async Task<Pet?> BuscarporId(Guid id)
    {
        return await _context.Pets.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> Existe(Guid petId)
    {
        return await _context.Pets.AnyAsync(p => p.Id == petId);
    }

    public async Task Deletar(Pet pet)
    {
        _context.Pets.Remove(pet);
        await _context.SaveChangesAsync();
    }
}