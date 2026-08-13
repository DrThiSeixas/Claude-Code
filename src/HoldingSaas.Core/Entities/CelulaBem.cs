namespace HoldingSaas.Core.Entities;

public class CelulaBem
{
    public Guid CelulaId { get; set; }
    public Guid BemId { get; set; }

    public Celula Celula { get; set; } = null!;
    public Bem Bem { get; set; } = null!;
}
