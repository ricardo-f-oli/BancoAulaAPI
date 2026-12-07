public interface IClienteService
{
    Task<ClienteResponseDto> GetByIdAsync(int id);
    Task<IEnumerable<ClienteResponseDto>> GetAllAsync();
    Task<ClienteResponseDto> CreateAsync(ClienteRequestDto clienteRequestDto);
    Task<ClienteResponseDto> UpdateAsync(int id, ClienteRequestDto clienteRequestDto);
    Task<bool> DeleteAsync(int id);
}