public class ContaSalario : Conta
{
    protected ContaSalario() { }
    public ContaSalario(int clienteId, int agenciaId, int numero) 
    : base(TipoConta.Salario, clienteId, agenciaId, numero) {}
}