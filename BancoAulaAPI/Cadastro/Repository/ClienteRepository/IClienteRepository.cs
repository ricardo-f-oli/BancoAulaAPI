public interface IClienteRepository
{
    Task<List<Cliente>> ListarAsync();
    Task<Cliente?> OperPorIdAsync(int id);
    Task<bool> CpfExisteAsync(string cpf, int? ignorarId = null);
    Task AdicionarAsync(Cliente cliente);
    Task AtualizarAsync(Cliente cliente);
    Task RemoverAsync(Cliente cliente);
    Task<bool> PossuiContasAsync(int clienteId);
}