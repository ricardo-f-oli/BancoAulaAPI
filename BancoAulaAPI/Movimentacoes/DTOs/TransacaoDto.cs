public class TransacaoDto
{
    public int Id { get; set; }
    public string Descricao { get; set; }
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataHora { get; set; }
    public int ContaId { get; set; }

    public TransacaoDto(int id, string descricao, TipoTransacao tipo, decimal valor, DateTime dataHora, int contaId)
    {
        Id = id;
        Descricao = descricao;
        Tipo = tipo;
        Valor = valor;
        DataHora = dataHora;
        ContaId = contaId;
    }
}