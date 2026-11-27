namespace BlackAuraCoffee.Api.DTOs;

public record ProductSizeDto(int Id, string Name, string? Label, decimal Price);
public record ProductOptionDto(int Id, string Name, decimal Price);
public record ProductDto(
    int Id,
    string Name, 
    string Description, 
    string ImageUrl,
    bool InStock,
    List<ProductSizeDto> Sizes,
    List<ProductOptionDto> Options
    );
