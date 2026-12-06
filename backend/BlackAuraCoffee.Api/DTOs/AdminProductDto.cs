namespace BlackAuraCoffee.Api.DTOs;

public record AdminProductDto(int Id, string Name, string CategoryName, bool IsAvailable, int? StockQuantity, List<ProductSizeDto> Sizes);