using BancoAula.Api.Data;
using Microsoft.EntityFrameworkCore;

public class TransacaoRepository : ITransacaoRepository
{
    private readonly BancoContext _context;
    public TransacaoRepository(BancoContext context) => _context = context;

    public async Task AdicionarAsync(Transacao transacao)
    {
        _context.Set<Transacao>().Add(transacao);
        await _context.SaveChangesAsync();
    }

    public async Task AdicionarAsync(IEnumerable<Transacao> transacoes)
    {
        _context.Set<Transacao>().AddRange(transacoes);
        await _context.SaveChangesAsync();
    }

    public Task<List<Transacao>> ListarPorContaAsync(
        int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo)
    {
        var query = _context.Set<Transacao>().AsNoTracking()
        .Where(t => t.ContaId == contaId);
        if (de.HasValue)
        {
            var inicio = de.Value.Date;
            query = query.Where(t => t.DataHora >= inicio);
        }
        if (ate.HasValue)
        {
            var fim = ate.Value.Date.AddDays(1);
            query = query.Where(t => t.DataHora < fim);
        }
        if(tipo.HasValue)
            query = query.Where(t => t.Tipo == tipo.Value);

        return query.OrderByDescending(t => t.DataHora)
        .ThenByDescending(t => t.Id)
        .ToListAsync();      
    }

}