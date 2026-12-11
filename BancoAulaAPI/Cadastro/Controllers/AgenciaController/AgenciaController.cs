using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/agencias")]
public class AgenciaController : ControllerBase
{
    private readonly IAgenciaService _service;
    public AgenciaController(IAgenciaService agenciaService)
    {
        _service = agenciaService;
    }    

    [HttpGet]
    public async Task<ActionResult<List<AgenciaResponseDto>>> ListarAgencias()
    => Ok(await _service.ListarAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<AgenciaResponseDto>> ObterAgencia(int id)
    => Ok(await _service.ObterPorIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<AgenciaResponseDto>> CriarAgencia(AgenciaRequestDto dto)
    {
        var agencia = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterAgencia), new { id = agencia.Id }, agencia);
    }
    [HttpPut("{id}")]
    public async Task<ActionResult<AgenciaResponseDto>> AtualizarAgencia(int id, AgenciaRequestDto dto)
    {
        var agencia = await _service.AtualizarAsync(id, dto);
        return Ok(agencia);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> ExcluirAgencia(int id)
    {
        await _service.RemoverAsync(id);
        return NoContent();
    }
}