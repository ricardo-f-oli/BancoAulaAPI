
public static class Mapeamentos
{
    public static ContaResponseDto ToResponse(this Conta c)
        => new(c.Id, c.Numero, c.Tipo, c.Saldo, c.Ativa, c.ClienteId, c.AgenciaId);

    public static ContaDetalheDto ToDetalhe(this Conta c)
        => new(c.Id, c.Numero, c.Tipo, c.Saldo, c.Ativa, c.Cliente.ToResponse(), c.Agencia.ToResponse());
    public static ClienteResponseDto ToResponse(this Cliente c)
        => new(c.Id, c.Nome, c.Cpf, c.Email, c.Cidade);
    public static AgenciaResponseDto ToResponse(this Agencia a)
        => new(a.Id, a.Nome, a.Cidade);

    //cliente response dto e agencia response dto
}