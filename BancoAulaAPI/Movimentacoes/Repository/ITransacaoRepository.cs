public interface ITransacaoRepository
{
    Task AdicionarAsync (Transacao transacao);
    Task AdicionarAsync(IEnumerable<Transacao> transacoes);
    Task<List<Transacao>> ListarPorContaAsync(
        int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo
    );
}