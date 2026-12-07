public class AgenciaService: IAgenciaService
{
    private readonly IAgenciaRepository _repo;
    public AgenciaService(IAgenciaRepository repo)
    {
        _repo = repo;
    }
    public async Task<AgenciaResponseDto> ObterPorIdAsync(int id)
    {
        var agencia = await _repo.ObterPorIdAsync(id);
        if (agencia == null)
            throw new KeyNotFoundException($"Agência com ID {id} não encontrada.");

        return agencia.ToResponse();
    }
    public async Task<List<AgenciaResponseDto>> ListarAsync()
    {
        var agencias = await _repo.ListarAsync();
        return agencias.Select(a => a.ToResponse()).ToList();
    }
    public async Task<AgenciaResponseDto> CriarAsync(AgenciaRequestDto agenciaRequestDto)
    {
        var agencia = new Agencia
        {
            Nome = agenciaRequestDto.Nome.Trim(),
            Cidade = agenciaRequestDto.Cidade?.Trim()
        };

        await _repo.AdicionarAsync(agencia);
        return agencia.ToResponse();
    }

    public async Task<AgenciaResponseDto> AtualizarAsync(int id, AgenciaRequestDto agenciaRequestDto)
    {
        var agencia = await _repo.ObterPorIdAsync(id);
        if (agencia == null)
            throw new KeyNotFoundException($"Agência com ID {id} não encontrada.");

        agencia.Nome = agenciaRequestDto.Nome.Trim();
        agencia.Cidade = agenciaRequestDto.Cidade?.Trim();

        await _repo.AtualizarAsync(agencia);
        return agencia.ToResponse();
    }
    public async Task<bool> RemoverAsync(int id)
    {
        var agencia = await _repo.ObterPorIdAsync(id);
        if (agencia == null)
            throw new KeyNotFoundException($"Agência com ID {id} não encontrada.");

        if (await _repo.PossuiContasAsync(id))
            throw new InvalidOperationException($"Não é possível remover a agência com ID {id} porque ela possui contas associadas.");

        await _repo.RemoverAsync(agencia);
        return true;
    }
}