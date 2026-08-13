namespace HoldingSaas.Core.Entities;

public class Alteracao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CelulaId { get; set; }
    public string? Descricao { get; set; }
    public DateOnly? Data { get; set; }
    public string? Tipos { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public Celula Celula { get; set; } = null!;
}
