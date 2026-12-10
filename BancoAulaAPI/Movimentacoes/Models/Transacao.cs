public class Transacao
{
    protected Transacao() {}

    public Transacao(Conta conta, string descricao, TipoTransacao tipo, decimal valor, DateTime dataHora, int contaId)
    {
        Conta = conta;
        Descricao = descricao;
        Tipo = tipo;
        Valor = valor;
        DataHora = dataHora;
        ContaId = contaId;
    }
    public int Id {get; set;}
    public string Descricao {get; set;}
    public TipoTransacao Tipo {get; set;}
    public decimal Valor {get; set;}
    public DateTime DataHora {get; set;}
    public int ContaId {get; set;}
    public Conta? Conta {get; set;}
}