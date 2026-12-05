using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancoAulaAPI.Cadastro.Persitence
{
    /// <summary>
    /// Configura o mapeamento da entidade Conta no Entity Framework Core.
    /// </summary>
    public class ContaConfiguration : IEntityTypeConfiguration<Conta>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Conta> b)
        {
            b.ToTable("Conta");
            b.HasKey(c => c.Id);

            b.Property(c => c.Tipo).HasConversion<string>().HasMaxLength(20);
            b.HasDiscriminator(c => c.Tipo)
                .HasValue<ContaCorrente>(TipoConta.Corrente)
                .HasValue<ContaPoupanca>(TipoConta.Poupanca)
                .HasValue<ContaSalario>(TipoConta.Salario);

            b.Property(c => c.Saldo).HasPrecision(12, 2);
            b.HasIndex(c => c.Numero).IsUnique();

            b.HasOne(c => c.Cliente)
                .WithMany(cl => cl.Contas)
                .HasForeignKey(c => c.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(c => c.Agencia)
                .WithMany(a => a.Contas)
                .HasForeignKey(c => c.AgenciaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}