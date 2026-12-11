public class OperacoesBancarias : IOperacoesBancarias
{
    private readonly ITransacaoRepository _transacaoRepository;
    private readonly IContaRepository _contaRepository;

    public OperacoesBancarias(ITransacaoRepository transacaoRepository, IContaRepository contaRepository)
    {
        _transacaoRepository = transacaoRepository;
        _contaRepository = contaRepository;
    }

    public async Task<OperacaoResponseDto> DepositarAsync(int contaId, OperacaoRequestDto dto)
    {
        ValidaValor(dto.Valor);
        var conta = await BuscarContaAsync(contaId);

        conta.Depositar(dto.Valor);
        var transacao = new Transacao(conta, TipoTransacao.Deposito, dto.Valor, DateTime.Now, contaId, DescricaoOu(dto, "Deposito"));
        await _transacaoRepository.AdicionarAsync(transacao);

        return new OperacaoResponseDto(transacao.ToResponse(), conta.Saldo);
    }

    public async Task<OperacaoResponseDto> SacarAsync(int contaId, OperacaoRequestDto dto)
    {
        ValidaValor(dto.Valor);
        var conta = await BuscarContaAsync(contaId);
        
        conta.Sacar(dto.Valor);
        var transacao = new Transacao(conta, TipoTransacao.Saque, dto.Valor, DateTime.Now, contaId, DescricaoOu(dto, "Saque"));
        await _transacaoRepository.AdicionarAsync(transacao);

        return new OperacaoResponseDto(transacao.ToResponse(), conta.Saldo);
    }

    public async Task<TransferenciaResponseDto> TransferirAsync(TransferenciaRequestDto dto)
    {
        ValidaValor(dto.Valor);
        if(dto.ContaOrigemId == dto.ContaDestinoId)
            throw new RegraNegocioException("A conta origem e a de destino devem ser diferentes");
        var contaOrigem = await BuscarContaAsync(dto.ContaOrigemId);
        if (contaOrigem == null)
            throw new Exception("Conta de origem não encontrada.");
        var contaDestino = await BuscarContaAsync(dto.ContaDestinoId);
        if (contaDestino == null)
            throw new Exception("Conta de destino não encontrada.");
        if(!contaOrigem.Ativa)
            throw new RegraNegocioException("A conta de origem esta encerrada.");
        if(!contaDestino.Ativa)
            throw new RegraNegocioException("A conta de destino esta encerrada.");
        

        contaOrigem.Sacar(dto.Valor);
        contaDestino.Depositar(dto.Valor);

        var transacaoOrigem = new Transacao(contaOrigem,  TipoTransacao.TransferenciaEnviada, dto.Valor, DateTime.Now, dto.ContaOrigemId,$"Transferencia enviada para conta {contaDestino.Numero}");
        var transacaoDestino = new Transacao(contaDestino,  TipoTransacao.TransferenciaRecebida, dto.Valor, DateTime.Now, dto.ContaDestinoId, $"Transferencia recebida da conta {contaOrigem.Numero}");

        await _transacaoRepository.AdicionarAsync(new [] {transacaoOrigem, transacaoDestino});

        return new TransferenciaResponseDto(dto.Valor, transacaoOrigem.ToResponse(), transacaoDestino.ToResponse(), contaOrigem.Saldo, contaDestino.Saldo);
    }

    public async Task<ExtratoResponseDto> ExtratoAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo)
    {
        if(de.HasValue && ate.HasValue && de.Value.Date > ate.Value.Date)
            throw new ArgumentException("A data inicial nao pode ser maior que a data final.");
        var conta = await BuscarContaAsync(contaId);
        var lancamentos = await _transacaoRepository.ListarPorContaAsync(contaId, de, ate, tipo);
        
        return new ExtratoResponseDto(
            conta.Id, conta.Numero, conta.Saldo,
            lancamentos.Select(t => t.ToResponse()).ToList());
    }

    private async Task<Conta> BuscarContaAsync(int contaId)
    => await _contaRepository.ObterPorIdAsync(contaId) ?? throw new EntidadeNaoEncontradaException("Conta", contaId);
    private static string DescricaoOu(OperacaoRequestDto dto, string padrao) 
    => string.IsNullOrWhiteSpace(dto.Descricao) ? padrao : dto.Descricao.Trim();
    private static void ValidaValor(decimal valor)
    {
        if (valor <= 0)
            throw new Exception("O valor da operação deve ser maior que zero.");
        if(decimal.Round(valor, 2) != valor)
            throw new Exception("O valor da operação deve ter no máximo duas casas decimais.");
    }
}