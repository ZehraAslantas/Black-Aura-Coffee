namespace BlackAuraCoffee.Api.DTOs;

public record DailyReportDto(DateOnly Date, int OrderCount, int CancelledCount, decimal TotalRevenue,List<ProductSalesDto> ProductSales, List<StockAlertDto> StockAlerts);
public record ProductSalesDto(string ProductName, string CategoryName, int Quantity, decimal Revenue);
public record StockAlertDto(int ProductId, string ProductName, int StockQuantity);
