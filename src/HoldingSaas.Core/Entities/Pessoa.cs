using HoldingSaas.Core.Enums;

namespace HoldingSaas.Core.Entities;

public class Pessoa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClienteId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public string? Rg { get; set; }
    public string? RgOrgao { get; set; }
    public DateOnly? RgData { get; set; }
    public DateOnly? Nascimento { get; set; }
    public string Nacionalidade { get; set; } = "brasileiro(a)";
    public string? EstadoCivil { get; set; }
    public string? RegimeBens { get; set; }
    public string? Profissao { get; set; }
    public string? Endereco { get; set; }
    public string? Telefone { get; set; }
    public string? Email { get; set; }
    public string? Whatsapp { get; set; }
    public PapelPessoa Papel { get; set; }
    public Guid? ConjugeId { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public Pessoa? Conjuge { get; set; }
    public ICollection<CelulaSocio> Participacoes { get; set; } = new List<CelulaSocio>();
}
