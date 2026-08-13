using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HoldingSaas.Core.Entities;
using HoldingSaas.Infrastructure.Services;

namespace HoldingSaas.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    private readonly ITenantService _tenantService;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantService tenantService)
        : base(options)
    {
        _tenantService = tenantService;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Pessoa> Pessoas => Set<Pessoa>();
    public DbSet<Celula> Celulas => Set<Celula>();
    public DbSet<CelulaSocio> CelulaSocios => Set<CelulaSocio>();
    public DbSet<Bem> Bens => Set<Bem>();
    public DbSet<CelulaBem> CelulaBens => Set<CelulaBem>();
    public DbSet<AtoCliente> AtosCliente => Set<AtoCliente>();
    public DbSet<Alteracao> Alteracoes => Set<Alteracao>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();
    public DbSet<Documento> Documentos => Set<Documento>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Tenant>(e =>
        {
            e.HasIndex(t => t.Slug).IsUnique();
        });

        builder.Entity<AppUser>(e =>
        {
            e.HasOne(u => u.Tenant).WithMany(t => t.Users).HasForeignKey(u => u.TenantId);
        });

        builder.Entity<Cliente>(e =>
        {
            e.HasOne(c => c.Tenant).WithMany(t => t.Clientes).HasForeignKey(c => c.TenantId);
            e.HasQueryFilter(c => c.TenantId == _tenantService.GetCurrentTenantId());
            e.HasIndex(c => c.TenantId);
        });

        builder.Entity<Pessoa>(e =>
        {
            e.HasOne(p => p.Cliente).WithMany(c => c.Pessoas).HasForeignKey(p => p.ClienteId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(p => p.Conjuge).WithOne().HasForeignKey<Pessoa>(p => p.ConjugeId).OnDelete(DeleteBehavior.SetNull);
            e.HasIndex(p => p.ClienteId);
        });

        builder.Entity<Celula>(e =>
        {
            e.HasOne(c => c.Cliente).WithMany(cl => cl.Celulas).HasForeignKey(c => c.ClienteId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(c => c.ClienteId);
        });

        builder.Entity<CelulaSocio>(e =>
        {
            e.HasOne(cs => cs.Celula).WithMany(c => c.Socios).HasForeignKey(cs => cs.CelulaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(cs => cs.Pessoa).WithMany(p => p.Participacoes).HasForeignKey(cs => cs.PessoaId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Bem>(e =>
        {
            e.HasOne(b => b.Cliente).WithMany(c => c.Bens).HasForeignKey(b => b.ClienteId).OnDelete(DeleteBehavior.Cascade);
            e.Property(b => b.ValorDeclarado).HasPrecision(15, 2);
        });

        builder.Entity<CelulaBem>(e =>
        {
            e.HasKey(cb => new { cb.CelulaId, cb.BemId });
            e.HasOne(cb => cb.Celula).WithMany(c => c.Bens).HasForeignKey(cb => cb.CelulaId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(cb => cb.Bem).WithMany(b => b.Celulas).HasForeignKey(cb => cb.BemId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<AtoCliente>(e =>
        {
            e.HasOne(a => a.Cliente).WithMany(c => c.Atos).HasForeignKey(a => a.ClienteId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(a => a.ClienteId);
        });

        builder.Entity<Alteracao>(e =>
        {
            e.HasOne(a => a.Celula).WithMany(c => c.Alteracoes).HasForeignKey(a => a.CelulaId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Parcela>(e =>
        {
            e.HasOne(p => p.Cliente).WithMany(c => c.Parcelas).HasForeignKey(p => p.ClienteId).OnDelete(DeleteBehavior.Cascade);
            e.Property(p => p.Valor).HasPrecision(15, 2);
            e.HasIndex(p => p.ClienteId);
        });

        builder.Entity<Documento>(e =>
        {
            e.HasOne(d => d.Cliente).WithMany(c => c.Documentos).HasForeignKey(d => d.ClienteId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(d => d.ClienteId);
        });
    }
}
