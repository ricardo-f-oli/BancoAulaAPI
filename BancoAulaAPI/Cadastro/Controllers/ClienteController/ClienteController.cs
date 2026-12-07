using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/clientes")]
public class ClienteController : ControllerBase
{
    private readonly IClienteService _service;
    public ClienteController(IClienteService clienteService)
    {
        _service = clienteService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ClienteResponseDto>>> ListarClientes()
    => Ok(await _service.ListarClientes());
    [HttpGet("{id}")]
    public async Task<ActionResult<ClienteResponseDto>> ObterCliente(int id)
    => Ok(await _service.ObterClienteAsync(id));

    [HttpPost]
    public async Task<ActionResult<ClienteResponseDto>> CriarCliente(ClienteRequestDto dto)
    {
        var cliente = await _service.CriarClienteAsync(dto);
        return CreatedAtAction(nameof(ObterCliente), new { id = cliente.Id }, cliente);
    }
    [HttpPut("{id}")]
    public async Task<ActionResult<ClienteResponseDto>> AtualizarCliente(int id, ClienteRequestDto dto)
    {
        var cliente = await _service.AtualizarClienteAsync(id, dto);
        return Ok(cliente);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> ExcluirCliente(int id)
    {
        await _service.ExcluirClienteAsync(id);
        return NoContent();
    }
}