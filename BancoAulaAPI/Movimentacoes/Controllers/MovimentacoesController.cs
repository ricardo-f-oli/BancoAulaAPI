using Microsoft.AspNetCore.Mvc;
public class MovimentacoesController : ControllerBase
{
    private readonly IOperacoesBancarias _service;
    public MovimentacoesController(IOperacoesBancarias operacoesBancarias)
    {
        _service = operacoesBancarias;
    }

    [HttpPost("~/api/contas/{contaId:int}/depositos")]
    public async Task<ActionResult<OperacaoResponseDto>> Depositar(int contaId, OperacaoRequestDto dto)
    {
        var resultado = await _service.DepositarAsync(contaId, dto);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }

    [HttpPost("~/api/contas/{contaId:int}/saques")]
    public async Task<ActionResult<OperacaoResponseDto>> Sacar(int contaId, OperacaoRequestDto dto)
    {
        var resultado = await _service.SacarAsync(contaId, dto);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }

    [HttpPost("~/api/transferencias")]
    public async Task<ActionResult<TransferenciaResponseDto>> Transferir(TransferenciaRequestDto dto)
    {
        var resultado = await _service.TransferirAsync(dto);
        return StatusCode(StatusCodes.Status201Created, resultado);
    }

    [HttpGet("~/api/contas/{contaId:int}/extrato")]
    public async Task<ActionResult<ExtratoResponseDto>> Extrato
    (int contaId,
    [FromQuery] DateTime? de,
    [FromQuery] DateTime? ate,
    [FromQuery] TipoTransacao? tipo)
    => Ok(await _service.ExtratoAsync(contaId, de, ate, tipo));
}