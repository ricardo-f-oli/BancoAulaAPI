public record ClienteResponseDto(
    int Id,
    string Nome,
    string Cpf,
    string? Email,
    string? Cidade);