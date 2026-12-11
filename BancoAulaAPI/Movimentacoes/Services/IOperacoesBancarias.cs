public interface IOperacoesBancarias
{
    Task<OperacaoResponseDto> DepositarAsync(int contaId, OperacaoRequestDto dto);
    Task<OperacaoResponseDto> SacarAsync(int contaId, OperacaoRequestDto dto);
    Task<TransferenciaResponseDto> TransferirAsync(TransferenciaRequestDto dto);
    Task<ExtratoResponseDto> ExtratoAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo);
}