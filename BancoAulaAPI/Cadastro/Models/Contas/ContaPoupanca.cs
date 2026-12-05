public class ContaPoupanca : Conta
{
    protected ContaPoupanca() { }
    public ContaPoupanca(int clienteId, int agenciaId, int numero) 
    : base(TipoConta.Poupanca, clienteId, agenciaId, numero) {}
}