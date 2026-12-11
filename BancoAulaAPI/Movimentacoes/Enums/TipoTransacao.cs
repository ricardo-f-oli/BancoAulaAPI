using System.Text.Json.Serialization;
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TipoTransacao
{
    Deposito,
    Saque,
    TransferenciaEnviada,
    TransferenciaRecebida,
    Emprestimo, 
    PagamentoParcela,
    PagamentoFatura
}