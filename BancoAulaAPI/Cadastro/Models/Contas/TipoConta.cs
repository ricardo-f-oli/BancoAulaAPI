using System.Text.Json.Serialization;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TipoConta
{
    Corrente,
    Poupanca,
    Salario
}