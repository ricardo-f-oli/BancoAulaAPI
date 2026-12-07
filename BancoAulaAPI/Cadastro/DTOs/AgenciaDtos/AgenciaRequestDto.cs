using System.ComponentModel.DataAnnotations;
public record AgenciaRequestDto
{
    [Required, StringLength(100)]
    public string Nome { get; init; } = "";
    [StringLength(50)]
    public string? Cidade { get; init; }
}