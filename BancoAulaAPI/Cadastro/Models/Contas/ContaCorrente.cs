public class ContaCorrente : Conta
{
    protected ContaCorrente() { }
    public ContaCorrente(int clienteId, int agenciaId, int numero) 
    : base(TipoConta.Corrente, clienteId, agenciaId, numero) {}
}