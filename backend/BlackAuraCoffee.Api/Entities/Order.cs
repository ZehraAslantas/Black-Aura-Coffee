using System.ComponentModel.DataAnnotations;
using BlackAuraCoffee.Api.Entities.Enums;

namespace BlackAuraCoffee.Api.Entities;

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int UserId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Paid; //enum
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? PreparedByUserId { get; set; }
    public int? CancelledByUserId { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;
    public User User { get; set; } = null!;
    public User? PreparedByUser { get; set; }
    public User? CancelledByUser { get; set; }
    public Payment? Payment { get; set; } // ? var yani null vermene gerek yok
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
