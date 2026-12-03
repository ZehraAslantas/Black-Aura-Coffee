using System.Globalization;
using Iyzipay;
using Iyzipay.Model;
using Iyzipay.Request;

namespace BlackAuraCoffee.Api.External;

public class IyzicoService : IIyzicoService
{
    private readonly Options _options;

    public IyzicoService(IConfiguration configuration)
    {
        _options = new Options
        {
            ApiKey = configuration["Iyzico:ApiKey"],
            SecretKey = configuration["Iyzico:SecretKey"],
            BaseUrl = configuration["Iyzico:BaseUrl"]
        };
    }

    public async Task<IyzicoCheckoutResult> InitializeCheckoutAsync(IyzicoCheckoutRequest request)
    {
        var address = new Address
        {
            ContactName = $"{request.Buyer.FirstName} {request.Buyer.LastName}",
            City = "Sivas",
            Country = "Turkey",
            Description = "Black Aura Coffee"
        };

        var iyzicoRequest = new CreateCheckoutFormInitializeRequest
        {
            Locale = Locale.TR.ToString(),
            ConversationId = request.BasketId,
            Price = FormatPrice(request.TotalAmount),
            PaidPrice = FormatPrice(request.TotalAmount),
            Currency = Currency.TRY.ToString(),
            BasketId = request.BasketId,
            PaymentGroup = PaymentGroup.PRODUCT.ToString(),
            CallbackUrl = request.CallbackUrl,
            EnabledInstallments = new List<int> { 1 },
            Buyer = new Buyer
            {
                Id = request.Buyer.Id.ToString(),
                Name = request.Buyer.FirstName,
                Surname = request.Buyer.LastName,
                Email = request.Buyer.Email,
                GsmNumber = FormatPhone(request.Buyer.Phone),
                IdentityNumber = "11111111111",
                RegistrationAddress = "Black Aura Coffee",
                City = "Sivas",
                Country = "Turkey",
                Ip = request.Ip
            },
            BillingAddress = address,
            ShippingAddress = address,
            BasketItems = request.Items.Select(i => new BasketItem
            {
                Id = i.Id,
                Name = i.Name,
                Category1 = "Kahve",
                ItemType = BasketItemType.PHYSICAL.ToString(),
                Price = FormatPrice(i.Price)
            }).ToList()
        };

        var result = await Task.Run(() => CheckoutFormInitialize.Create(iyzicoRequest, _options));

        return IsSuccess(result.Status)
            ? new IyzicoCheckoutResult(true, result.PaymentPageUrl, null)
            : new IyzicoCheckoutResult(false, null, result.ErrorMessage);
    }

    public async Task<IyzicoPaymentResult> RetrievePaymentAsync(string token)
    {
        var retrieveRequest = new RetrieveCheckoutFormRequest
        {
            Locale = Locale.TR.ToString(),
            Token = token
        };

        var form = await Task.Run(() => CheckoutForm.Retrieve(retrieveRequest, _options));

        var isSuccess = IsSuccess(form.Status) && form.PaymentStatus == "SUCCESS";
        decimal.TryParse(form.PaidPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out var paidPrice);

        return new IyzicoPaymentResult(isSuccess, form.PaymentId, paidPrice, form.BasketId, form.ErrorMessage);
    }

    public async Task<bool> CancelPaymentAsync(string paymentId, string ip)
    {
        var cancelRequest = new CreateCancelRequest
        {
            Locale = Locale.TR.ToString(),
            PaymentId = paymentId,
            Ip = ip
        };

        var result = await Task.Run(() => Cancel.Create(cancelRequest, _options));
        return IsSuccess(result.Status);
    }

    private static bool IsSuccess(string? status) =>
        string.Equals(status, "success", StringComparison.OrdinalIgnoreCase);

    private static string FormatPrice(decimal price) =>
        price.ToString("0.00", CultureInfo.InvariantCulture);

    private static string FormatPhone(string phone) =>
        phone.StartsWith("0") ? "+9" + phone : phone;
}