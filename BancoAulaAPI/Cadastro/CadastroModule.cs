using BancoAula.Api.Modules.Cadastro.Repositories;
public static class CadastroModule
{
    public static IServiceCollection AddCadastroModule(this IServiceCollection services)
    {
        
        services.AddScoped<IAgenciaRepository, AgenciaRepository>();
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IContaRepository, ContaRepository>();

        services.AddScoped<IAgenciaService, AgenciaService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IContaService, ContaService>();
        return services;
    }
}