using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/contas")]
public class ContaController : ControllerBase
{
    private readonly IContaService _contaService;

    public ContaController(IContaService contaService)
    {
        _contaService = contaService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ContaResponseDto>>> Listar(
        [FromQuery] int? clienteId ,
        [FromQuery] int? agenciaId,
        [FromQuery] TipoConta? tipo,
        [FromQuery] bool? ativa)
    {
        var contas = await _contaService.ListarAsync(clienteId, agenciaId, tipo, ativa);
        return Ok(contas);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ContaDetalheDto>> Obter(int id)
    {
        var conta = await _contaService.ObterAsync(id);
        if (conta == null)
        {
            return NotFound();
        }
        return Ok(conta);
    }

    [HttpPost]
    public async Task<ActionResult<ContaResponseDto>> AbrirConta(AbrirContaDto contaCreateDto)
    {
        var createdConta = await _contaService.AbrirAsync(contaCreateDto);
        return CreatedAtAction(nameof(Obter), new { id = createdConta.Id }, createdConta);
    }

    [HttpPatch("{id:int}/encerrar")]
    public async Task<IActionResult> EncerrarConta(int id)
    {
        return await _contaService.EncerrarContaAsync(id) ? NoContent() : NotFound();
    }
}