public interface IAgenciaService
{
    Task<AgenciaResponseDto> ObterPorIdAsync(int id);
    Task<List<AgenciaResponseDto>> ListarAsync();
    Task<AgenciaResponseDto> CriarAsync(AgenciaRequestDto agenciaRequestDto);
    Task<AgenciaResponseDto> AtualizarAsync(int id, AgenciaRequestDto agenciaRequestDto);
    Task<bool> RemoverAsync(int id);
}