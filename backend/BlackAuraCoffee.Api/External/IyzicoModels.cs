namespace BlackAuraCoffee.Api.External;

public record IyzicoBuyer(int Id, string FirstName, string LastName, string Email, string Phone);

public record IyzicoBasketItem(string Id, string Name, decimal Price);

public record IyzicoCheckoutRequest(string BasketId, decimal TotalAmount, IyzicoBuyer Buyer, List<IyzicoBasketItem> Items, string CallbackUrl, string Ip);

public record IyzicoCheckoutResult(bool IsSuccess, string? PaymentPageUrl, string? ErrorMessage);

public record IyzicoPaymentResult(bool IsSuccess, string? PaymentId, decimal PaidPrice, string? BasketId, string? ErrorMessage);