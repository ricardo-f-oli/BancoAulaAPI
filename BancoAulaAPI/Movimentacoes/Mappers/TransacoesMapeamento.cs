public static class TransacoesMapeamento
{
    public static TransacaoDto ToResponse(this Transacao t) 
    => new(t.Id, t.Descricao, t.Tipo, t.Valor, t.DataHora, t.ContaId);
}