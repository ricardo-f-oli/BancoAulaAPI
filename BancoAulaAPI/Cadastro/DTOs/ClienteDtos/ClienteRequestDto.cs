using System.ComponentModel.DataAnnotations;
public record ClienteRequestDto
{
    [Required, StringLength(100)]
    public string Nome { get; init; } = "";
    [Required, StringLength(14)]
    public string Cpf { get; init; } = "";
    [EmailAddress, StringLength(100)]
    public string? Email { get; init; }
    [StringLength(50)]
    public string? Cidade { get; init; }
}