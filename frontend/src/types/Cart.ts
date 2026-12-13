import type { ProductOption } from "./Product";

export interface Cart{
    items: CartItem[];
    totalAmount: number;
}
export interface CartItem{
    id: number;
    productId: number;
    productName: string;
    imageUrl: string;
    sizeName: string;
    options: ProductOption[];
    unitPrice: number;
    quantity: number;
    lineTotal: number;
}
export interface AddCartItemRequest{
    productSizeId: number;
    optionIds: number[];
    quantity: number;
}
export interface UpdateCartItemRequest{
    quantity: number;
}