using System.ComponentModel.DataAnnotations;
public class OperacaoRequestDto
{
    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal Valor {get; set;}
    [StringLength(100)]
    public string? Descricao {get; set;}
    
}