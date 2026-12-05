public record ContaDetalheDto()
{
    public int Id {get; init; }
    public TipoConta Tipo {get; init; }
    public int Numero {get; init; }
    public decimal Saldo {get; init; }
    public bool Ativa {get; init; }
    // public ClienteResponseDto ClienteId {get; init; }
    // public AgenciaResponseDto AgenciaId {get; init; }
}