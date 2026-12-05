public class ContaService : IContaService
{
    private readonly IContaRepository _contaRepository;
    // private readonly IClienteRepository _clienteRepository;
    // private readonly IAgenciaRepository _agenciaRepository;
    public ContaService(IContaRepository contaRepository)
    {
        _contaRepository = contaRepository;
        // _clienteRepository = clienteRepository;
        // _agenciaRepository = agenciaRepository;
    }

    public async Task<IEnumerable<ContaResponseDto>> ListarAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        var contas = await _contaRepository.ListarAsync(clienteId, agenciaId, tipo, ativa);
        return contas.Select(c => c.toResponse()).ToList();
    }
    public async Task<ContaDetalheDto> ObterAsync(int id)
    {
        var conta = await _contaRepository.ObterDetalheAsync(id) ?? throw new KeyNotFoundException($"Conta com id {id} não encontrada.") /*To do criar middleware e tratar*/;
        return conta.toDetalhe();
    }

    public async Task<ContaResponseDto> AbrirAsync(AbrirContaDto dto)
    {
        var tipo = dto.Tipo!.Value;
        if(!Enum.IsDefined(tipo))
            throw new ArgumentException("Tipo de conta inválido.");
        // Todo: Criar cliente repository e agencia repository para validar se o cliente e a agencia existem antes de criar a conta
        // if(await _contaRepository.ExisteContaComNumeroAsync(dto.Numero))
        //     throw new ArgumentException($"Já existe uma conta com o número {dto.Numero}.");
        // if(await _clienteRepository.ExisteContaComClienteIdAsync(dto.ClienteId))
        //     throw new ArgumentException($"O cliente com id {dto.ClienteId} já possui uma conta.");
        // if(await _agenciaRepository.ExisteContaComAgenciaIdAsync(dto.AgenciaId))
        //     throw new ArgumentException($"A agência com id {dto.AgenciaId} já possui uma conta.");

        Conta conta = dto.Tipo switch
        {
            TipoConta.Corrente => new ContaCorrente(dto.ClienteId, dto.AgenciaId, dto.Numero),
            TipoConta.Poupanca => new ContaPoupanca(dto.ClienteId, dto.AgenciaId, dto.Numero),
            TipoConta.Salario => new ContaSalario(dto.ClienteId, dto.AgenciaId, dto.Numero),
            _ => throw new ArgumentException("Tipo de conta inválido.")
        };
        await _contaRepository.AdicionarAsync(conta);
        return conta.toResponse();
    }   

    public async Task<bool> EncerrarContaAsync(int id)
    {
        var conta = await _contaRepository.ObterPorIdAsync(id);
        // To do: Criar middleware e tratar exceção
        if (conta == null)
        {
            return false;
        }
        conta.Encerrar();
        await _contaRepository.AtualizarAsync(conta);
        return true;
    }
}