using BancoAula.Api.Data;
using Microsoft.EntityFrameworkCore;
namespace BancoAula.Api.Modules.Cadastro.Repositories;
public class ClienteRepository : IClienteRepository
{
    private readonly BancoContext _context;
    public ClienteRepository(BancoContext context)
    {
        _context = context;
    }

    public Task<List<Cliente>> ListarAsync()
        => _context.Set<Cliente>().AsNoTracking().ToListAsync();
    public Task<Cliente?> ObterPorIdAsync(int id)
        => _context.Set<Cliente>().FirstOrDefaultAsync(c => c.Id == id);
    public Task<bool> CpfExisteAsync(string cpf, int? ignorarId = null)
        => _context.Set<Cliente>().AnyAsync(c => c.Cpf == cpf && (!ignorarId.HasValue || c.Id != ignorarId.Value));
    public async Task AdicionarAsync(Cliente cliente)
    {
        _context.Set<Cliente>().Add(cliente);
        await _context.SaveChangesAsync();
    }
    public async Task AtualizarAsync(Cliente cliente)
    {
        _context.Entry(cliente).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }
    public async Task RemoverAsync(Cliente cliente)
    {
        _context.Set<Cliente>().Remove(cliente);
        await _context.SaveChangesAsync();
    }
    public Task<bool> PossuiContasAsync(int clienteId)
        => _context.Set<Conta>().AnyAsync(c => c.ClienteId == clienteId);

}