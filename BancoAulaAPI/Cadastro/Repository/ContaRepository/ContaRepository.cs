using BancoAula.Api.Data;
using Microsoft.EntityFrameworkCore;
namespace BancoAula.Api.Modules.Cadastro.Repositories;

public class ContaRepository : IContaRepository
{
    private readonly BancoContext _context;
    public ContaRepository(BancoContext context) => _context = context;

    public Task<List<Conta>> ListarAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        var query = _context.Set<Conta>().AsNoTracking().AsQueryable();

        if (clienteId.HasValue) query = query.Where(c => c.ClienteId == clienteId.Value);
        if (agenciaId.HasValue) query = query.Where(c => c.AgenciaId == agenciaId.Value);
        if (tipo.HasValue)      query = query.Where(c => c.Tipo == tipo.Value);
        if (ativa.HasValue)     query = query.Where(c => c.Ativa == ativa.Value);

        return query.OrderBy(c => c.Numero).ToListAsync();
    }

    public Task<Conta> ObterPorIdAsync(int id)
        => _context.Set<Conta>().FirstOrDefaultAsync(c => c.Id == id);

    public Task<Conta> ObterDetalheAsync(int id)
        => _context.Set<Conta>()
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Agencia)
            .FirstOrDefaultAsync(c => c.Id == id);

    public Task<bool> NumeroExisteAsync(int numero)
        => _context.Set<Conta>().AnyAsync(c => c.Numero == numero);

    public async Task AdicionarAsync(Conta conta)
    {
        _context.Set<Conta>().Add(conta);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Atualiza os dados de uma conta existente no contexto da entidade.
    /// </summary>
    /// <param name="conta">Conta a ser atualizada.</param>
    /// <returns>Uma tarefa que representa a operação assíncrona de atualização.</returns>
    public Task AtualizarAsync(Conta conta) => _context.SaveChangesAsync();
}