using BancoAulaAPI.Cadastro.DTOs.ContaDtos;
using BancoAulaAPI.Cadastro.Models;

public static class Mapeamentos
{
    public static ContaResponseDto toResponse(this Conta c)
        => new(c.Id, c.Tipo, c.Numero, c.Saldo, c.Ativa, c.ClienteId, c.AgenciaId);

    public static ContaDetalheDto toDetalhe(this Conta c)
        => new(c.Id, c.Tipo, c.Numero, c.Saldo, c.Ativa);

    //cliente response dto e agencia response dto
}