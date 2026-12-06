namespace BlackAuraCoffee.Api.DTOs;

public record CreateProductSizeDto(string Name, decimal Price);
public record CreateProductRequestDto(
    string Name,
    string Description, 
    string ImageUrl, 
    int CategoryId, 
    int? StockQuantity,
    List<CreateProductSizeDto> Sizes,
    List<int> OptionIds);
