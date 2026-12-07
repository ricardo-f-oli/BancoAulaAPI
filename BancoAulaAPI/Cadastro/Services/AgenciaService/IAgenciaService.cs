public interface IAgenciaService
{
    Task<AgenciaResponseDto> GetByIdAsync(int id);
    Task<List<AgenciaResponseDto>> GetAllAsync();
    Task<AgenciaResponseDto> CreateAsync(AgenciaRequestDto agenciaRequestDto);
    Task<AgenciaResponseDto> UpdateAsync(int id, AgenciaRequestDto agenciaRequestDto);
    Task<bool> DeleteAsync(int id);
}