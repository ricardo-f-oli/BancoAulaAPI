public abstract class Conta
{
    protected Conta() { }
    protected Conta(TipoConta tipo, int clienteId, int agenciaId, int numero)
    {
        Tipo = tipo;
        ClienteId = clienteId;
        AgenciaId = agenciaId;
        Numero = numero;
    }
    public int Id {get; private set; }
    public TipoConta Tipo {get; private set;}
    public int Numero {get; private set;}
    public decimal Saldo {get; private set; }
    public bool Ativa {get; private set;} = true;
    
    
    public int ClienteId {get; set;}
    public Cliente? Cliente {get; set;}
    public int AgenciaId {get; set;}
    public Agencia? Agencia {get; set;}
    // public List<Transacao> Transacoes {get; set;} = new();
    // public List<Emprestimo> Emprestimos {get; set;} = new();
    // public List<Cartao> Cartoes {get; set;} = new();

    public void Depositar(Decimal valor)
    {
        if(valor <=0)
            //throw nova tratamento de excecao
        if(!Ativa)
            //throw nova tratamento de excecao
        Saldo += valor;   
    }

    public void Sacar(Decimal valor)
    {
        if(valor <=0)
            //throw nova tratamento de excecao
        if(!Ativa)
            //throw nova tratamento de excecao
        if(valor > Saldo)
            //throw nova tratamento de excecao
        Saldo -= valor;
    }

    public void Encerrar()
    {
        if(!Ativa)
            //throw nova tratamento de excecao
        if(Saldo != 0)
            //throw nova tratamento de excecao
        Ativa = false;
    }

}