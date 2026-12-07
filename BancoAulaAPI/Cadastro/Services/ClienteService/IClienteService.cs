public interface IClienteService
{
    Task<ClienteResponseDto> ObterPorIdAsync(int id);
    Task<List<ClienteResponseDto>> ListarAsync();
    Task<ClienteResponseDto> CriarAsync(ClienteRequestDto clienteRequestDto);
    Task<ClienteResponseDto> AtualizarAsync(int id, ClienteRequestDto clienteRequestDto);
    Task<bool> RemoverAsync(int id);
}