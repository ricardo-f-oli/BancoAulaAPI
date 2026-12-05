using System.ComponentModel.DataAnnotations;
public record AbrirContaDto()
{
    [Required]
    public TipoConta? Tipo {get; init; }
    [Range(1, int.MaxValue)]
    public int ClienteId {get; init; }
    [Range(1, int.MaxValue)]
    public int AgenciaId {get; init; }
    [Range(1, int.MaxValue)]
    public int Numero {get; init; }
}