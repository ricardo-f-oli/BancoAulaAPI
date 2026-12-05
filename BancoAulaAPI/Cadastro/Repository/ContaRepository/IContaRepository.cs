public interface IContaRepository
{
    Task<List<Conta>> ListarAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa);
    Task<Conta> ObterDetalheAsync(int id);
    Task<Conta> ObterPorIdAsync(int id);
    Task<bool> NumeroExisteAsync(int id);
    Task AdicionarAsync(Conta conta);
    Task AtualizarAsync(Conta conta);
}