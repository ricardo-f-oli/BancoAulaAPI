public record ContaResponseDto()
{
    public int Id {get; init; }
    public TipoConta Tipo {get; init; }
    public int Numero {get; init; }
    public decimal Saldo {get; init; }
    public bool Ativa {get; init; }
    public int ClienteId {get; init; }
    public int AgenciaId {get; init; }
}