public class ClienteService: IClienteService
{
    private readonly IClienteRepository _repo;
    public ClienteService(IClienteRepository repo)
    {
        _repo = repo;
    }
    public async Task<List<ClienteResponseDto>> ListarAsync()
    {
        var clientes = await _repo.ListarAsync();
        return clientes.Select(c => c.ToResponse()).ToList();
    }
    public async Task<ClienteResponseDto> ObterPorIdAsync(int id)
    {
        var cliente = await _repo.ObterPorIdAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException($"Cliente com ID {id} não encontrado.");

        return cliente.ToResponse();
    }

    public async Task<ClienteResponseDto> CriarAsync(ClienteRequestDto clienteRequestDto)
    {
        if (await _repo.CpfExisteAsync(clienteRequestDto.Cpf))
            throw new InvalidOperationException($"CPF {clienteRequestDto.Cpf} já está em uso.");
        var cpf = NormalizarCpf(clienteRequestDto.Cpf);
        if (await _repo.CpfExisteAsync(cpf))
            throw new InvalidOperationException($"CPF {cpf} já está em uso por outro cliente.");
        var cliente = new Cliente
        {
            Nome = clienteRequestDto.Nome.Trim(),
            Cpf = cpf,
            Email = clienteRequestDto.Email?.Trim(),
            Cidade = clienteRequestDto.Cidade?.Trim()
        };

        await _repo.AdicionarAsync(cliente);
        return cliente.ToResponse();
    }
    public async Task<ClienteResponseDto> AtualizarAsync(int id, ClienteRequestDto clienteRequestDto)
    {
        var cliente = await _repo.ObterPorIdAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException($"Cliente com ID {id} não encontrado.");
        var cpf = NormalizarCpf(clienteRequestDto.Cpf);
        if (await _repo.CpfExisteAsync(cpf, ignorarId: null))
            throw new InvalidOperationException($"CPF {cpf} já está em uso por outro cliente.");

        cliente.Nome = clienteRequestDto.Nome.Trim();
        cliente.Cpf = cpf;
        cliente.Email = clienteRequestDto.Email?.Trim();
        cliente.Cidade = clienteRequestDto.Cidade?.Trim();

        await _repo.AtualizarAsync(cliente);
        return cliente.ToResponse();
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var cliente = await _repo.ObterPorIdAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException($"Cliente com ID {id} não encontrado.");

        if (await _repo.PossuiContasAsync(id))
            throw new InvalidOperationException($"Não é possível remover o cliente com ID {id} porque ele possui contas associadas.");

        await _repo.RemoverAsync(cliente);
        return true;
    }

    private static string NormalizarCpf(string cpf)
    {
        var digitos = new string(cpf.Where(char.IsDigit).ToArray());
        if (digitos.Length != 11)
            throw new ArgumentException($"CPF {cpf} inválido. Deve conter 11 dígitos.");
        return $"{digitos.Substring(0, 3)}.{digitos.Substring(3, 3)}.{digitos.Substring(6, 3)}-{digitos.Substring(9, 2)}";
    }
}