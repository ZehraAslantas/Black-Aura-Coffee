namespace BlackAuraCoffee.Api.External;

public interface IIyzicoService
{
    Task<IyzicoCheckoutResult> InitializeCheckoutAsync(IyzicoCheckoutRequest request);
    Task<IyzicoPaymentResult> RetrievePaymentAsync(string token);
    Task<bool> CancelPaymentAsync(string paymentId, string ip);
}