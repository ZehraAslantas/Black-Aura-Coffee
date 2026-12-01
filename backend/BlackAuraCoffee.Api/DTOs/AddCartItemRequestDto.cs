namespace BlackAuraCoffee.Api.DTOs;

public record AddCartItemRequestDto(int ProductSizeId, List<int> OptionIds, int Quantity);
