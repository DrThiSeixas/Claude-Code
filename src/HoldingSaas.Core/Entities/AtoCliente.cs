namespace HoldingSaas.Core.Entities;

public class AtoCliente
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClienteId { get; set; }
    public string AtoCodigo { get; set; } = string.Empty;
    public bool Concluido { get; set; }
    public DateOnly? DataConclusao { get; set; }
    public string? Notas { get; set; }
    public string? Protocolo { get; set; }
    public string? MotivoPendencia { get; set; }

    public Cliente Cliente { get; set; } = null!;
}
