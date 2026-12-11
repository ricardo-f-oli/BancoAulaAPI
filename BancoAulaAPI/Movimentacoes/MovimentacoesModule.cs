
public static class MovimentacoesModule
{
    public static IServiceCollection AddMovimentacoesModule(this IServiceCollection services)
    {
        services.AddScoped<ITransacaoRepository, TransacaoRepository>();
        services.AddScoped<IOperacoesBancarias, OperacoesBancarias>();

        return services;  
    }
}