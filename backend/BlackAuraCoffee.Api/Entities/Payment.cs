using BlackAuraCoffee.Api.Entities.Enums;

namespace BlackAuraCoffee.Api.Entities;

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string IyzicoPaymentId { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Succeeded;
    public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    public DateTime? RefundedAt { get; set; }

    public Order Order { get; set; } = null!;

}
