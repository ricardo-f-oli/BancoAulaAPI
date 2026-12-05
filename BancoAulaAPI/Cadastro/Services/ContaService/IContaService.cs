public interface IContaService
{
    Task<IEnumerable<ContaResponseDto>> ListarAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa);
    Task<ContaDetalheDto> ObterAsync(int id);
    Task<ContaResponseDto> AbrirAsync(AbrirContaDto contaCreateDto);
    Task<bool> EncerrarContaAsync(int id);
}