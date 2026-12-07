using BancoAula.Api.Data;
using Microsoft.EntityFrameworkCore;
namespace BancoAula.Api.Modules.Cadastro.Repositories;
public class AgenciaRepository : IAgenciaRepository
{
    private readonly BancoContext _context;

    public AgenciaRepository(BancoContext context)
    {
        _context = context;
    }

    public async Task<Agencia?> ObterPorIdAsync(int id)
    {
        return await _context.Set<Agencia>().FindAsync(id);
    }

    public async Task<List<Agencia>> ListarAsync()
    {
        return await _context.Set<Agencia>().ToListAsync();
    }

    public async Task AdicionarAsync(Agencia agencia)
    {
        _context.Set<Agencia>().Add(agencia);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Agencia agencia)
    {
        _context.Entry(agencia).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Agencia agencia)
    {
        _context.Set<Agencia>().Remove(agencia);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> PossuiContasAsync(int agenciaId)
    {
        return await _context.Set<Conta>().AnyAsync(c => c.AgenciaId == agenciaId);
    }
}