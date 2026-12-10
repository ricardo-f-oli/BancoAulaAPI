using System.ComponentModel.DataAnnotations;
public class TransferenciaRequestDto
{
    [Range(1, int.MaxValue)] public int ContaOrigemId { get; set; }
    [Range(1, int.MaxValue)] public int ContaDestinoId { get; set; }
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal Valor { get; set; }
}