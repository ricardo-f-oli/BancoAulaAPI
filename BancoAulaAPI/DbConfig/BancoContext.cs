using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Data;

public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Encontra sozinho as configurações de TODOS os módulos (Cadastro e os próximos)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BancoContext).Assembly);
    }
}