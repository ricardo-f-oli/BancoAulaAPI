public record ContaDetalheDto(int Id, int Numero, TipoConta Tipo, decimal Saldo, 
bool Ativa,ClienteResponseDto Cliente, AgenciaResponseDto Agencia);