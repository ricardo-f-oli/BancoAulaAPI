using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
public class TransacaoConfiguration : IEntityTypeConfiguration<Transacao>
{
    public void Configure(EntityTypeBuilder<Transacao> b)
    {
        b.ToTable("Transacoes");
        b.HasKey(t => t.Id);
        b.Property(t => t.Descricao).IsRequired().HasMaxLength(100);
        b.Property(t => t.Tipo).HasConversion<string>().HasMaxLength(30);
        b.Property(t => t.Valor).IsRequired().HasPrecision(12, 2);
        b.HasIndex(t => new { t.ContaId, t.DataHora });
        b.HasOne(t => t.Conta).WithMany().HasForeignKey(t => t.ContaId).OnDelete(DeleteBehavior.Restrict);
    }
}