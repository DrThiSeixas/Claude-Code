using HoldingSaas.Core.Enums;

namespace HoldingSaas.Core.Entities;

public class Celula
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClienteId { get; set; }
    public TipoCelula Tipo { get; set; }
    public string? RazaoSocial { get; set; }
    public string? Cnpj { get; set; }
    public string? Nire { get; set; }
    public string? Cnae { get; set; }
    public string? ObjetoSocial { get; set; }
    public string? Prazo { get; set; }
    public string? CapitalSocial { get; set; }
    public string? FormaIntegralizacao { get; set; }
    public string? SedeLogradouro { get; set; }
    public string? SedeNumero { get; set; }
    public string? SedeComplemento { get; set; }
    public string? SedeBairro { get; set; }
    public string? SedeCidade { get; set; }
    public string? SedeUf { get; set; }
    public string? SedeCep { get; set; }
    public string? Foro { get; set; }
    public string? Banco { get; set; }
    public string? Pix { get; set; }
    public string? Junta { get; set; }
    public DateOnly? DataConstituicao { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public ICollection<CelulaSocio> Socios { get; set; } = new List<CelulaSocio>();
    public ICollection<CelulaBem> Bens { get; set; } = new List<CelulaBem>();
    public ICollection<Alteracao> Alteracoes { get; set; } = new List<Alteracao>();
}
