using HoldingSaas.Core.Enums;

namespace HoldingSaas.Core.Entities;

public class Bem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClienteId { get; set; }
    public TipoBem Tipo { get; set; }
    public string? Descricao { get; set; }
    public decimal? ValorDeclarado { get; set; }
    public string? Matricula { get; set; }
    public string? Cartorio { get; set; }
    public string? Endereco { get; set; }
    public string? Area { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public ICollection<CelulaBem> Celulas { get; set; } = new List<CelulaBem>();
}
