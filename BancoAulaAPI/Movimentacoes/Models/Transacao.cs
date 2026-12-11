public class Transacao
{
    protected Transacao() {}

    public Transacao(Conta conta, TipoTransacao tipo, decimal valor, DateTime dataHora, int contaId,  string descricao)
    {
        Conta = conta;
        Tipo = tipo;
        Valor = valor;
        DataHora = dataHora;
        ContaId = contaId;
        Descricao = descricao;
    }
    public int Id {get; set;}
    public string Descricao {get; set;}
    public TipoTransacao Tipo {get; set;}
    public decimal Valor {get; set;}
    public DateTime DataHora {get; set;}
    public int ContaId {get; set;}
    public Conta? Conta {get; set;}
}