public static class CadastroModule
{
    public static void AddCadastroModule(this IServiceCollection services)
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