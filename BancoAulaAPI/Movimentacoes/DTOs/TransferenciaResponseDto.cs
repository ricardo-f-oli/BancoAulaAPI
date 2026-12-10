public record TransferenciaResponseDto(
    decimal valor,
    TransacaoDto enviada,
    TransacaoDto recebida,
    decimal saldoOrigem,
    decimal saldoDestino
);