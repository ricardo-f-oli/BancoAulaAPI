public record ExtratoResponseDto(
    int ContaId,
    int Numero, 
    decimal SaldoAtual,
    List<TransacaoDto> Transacoes
);