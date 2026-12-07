public interface IAgenciaRepository
{
    Task<Agencia?> ObterPorIdAsync(int id);
    Task<List<Agencia>> ListarAsync();
    Task AdicionarAsync(Agencia agencia);
    Task AtualizarAsync(Agencia agencia);
    Task RemoverAsync(Agencia agencia);

    Task<bool> PossuiContasAsync(int agenciaId);
}