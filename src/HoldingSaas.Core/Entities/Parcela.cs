using HoldingSaas.Core.Enums;

namespace HoldingSaas.Core.Entities;

public class Parcela
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClienteId { get; set; }
    public string? Descricao { get; set; }
    public decimal Valor { get; set; }
    public DateOnly Vencimento { get; set; }
    public bool Pago { get; set; }
    public DateOnly? DataPagamento { get; set; }
    public string? FormaPagamento { get; set; }

    public Cliente Cliente { get; set; } = null!;
}
