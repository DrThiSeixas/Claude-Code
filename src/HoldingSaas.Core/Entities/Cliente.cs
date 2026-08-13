namespace HoldingSaas.Core.Entities;

public class Cliente
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateOnly? DataInicio { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;

    public Tenant Tenant { get; set; } = null!;
    public ICollection<Pessoa> Pessoas { get; set; } = new List<Pessoa>();
    public ICollection<Celula> Celulas { get; set; } = new List<Celula>();
    public ICollection<Bem> Bens { get; set; } = new List<Bem>();
    public ICollection<AtoCliente> Atos { get; set; } = new List<AtoCliente>();
    public ICollection<Parcela> Parcelas { get; set; } = new List<Parcela>();
    public ICollection<Documento> Documentos { get; set; } = new List<Documento>();
}
