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

    public class AgenciaConfiguration : IEntityTypeConfiguration<Agencia>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Agencia> b)
        {
            b.ToTable("Agencia");
            b.HasKey(a => a.Id);
            b.Property(a => a.Nome).IsRequired().HasMaxLength(100);
            b.Property(a => a.Cidade).IsRequired().HasMaxLength(100);
        }
    }

    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Cliente> b)
        {
            b.ToTable("Cliente");
            b.HasKey(c => c.Id);
            b.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            b.Property(c => c.Cpf).IsRequired().HasMaxLength(14);
            b.Property(c => c.Email).HasMaxLength(100);
            b.Property(c => c.Cidade).HasMaxLength(50);
            b.HasIndex(c => c.Cpf).IsUnique();
        }
    }
}