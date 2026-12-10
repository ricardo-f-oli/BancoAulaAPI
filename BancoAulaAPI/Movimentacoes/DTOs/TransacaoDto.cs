public record TransacaoDto(
    int Id,
    string Descricao,
    TipoTransacao Tipo,
    decimal Valor,
    DateTime DataHora,
    int ContaId
);