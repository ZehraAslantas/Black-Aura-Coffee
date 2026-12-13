export interface Order {
    id: number;
    orderNumber: string;
    status: string;
    totalAmount: number;
    createdAt: string;
    items: OrderItem[];
}
export interface OrderItem {
    id: number;
    productName: string;
    sizeName: string;
    unitPrice: number;
    quantity: number;
    lineTotal: number;
    options: OrderItemOption[];
}
export interface OrderItemOption {
    name: string;
    price: number;
}