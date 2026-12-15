import type { OrderItem } from "./Order";

export interface CashierOrder{
    id: number;
    shortCode: string;
    customerName: string;
    status: string;
    createdAt: string;
    items: OrderItem[];
}