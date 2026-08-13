namespace HoldingSaas.Core.Entities;

public class CelulaSocio
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CelulaId { get; set; }
    public Guid PessoaId { get; set; }
    public string? Quotas { get; set; }
    public string? Valor { get; set; }
    public string? TipoQuota { get; set; }

    public Celula Celula { get; set; } = null!;
    public Pessoa Pessoa { get; set; } = null!;
}
