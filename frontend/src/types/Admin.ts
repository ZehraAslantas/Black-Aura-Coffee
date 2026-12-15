import type { ProductSize } from "./Product";

export interface AdminProduct{
    id: number;
    name: string;
    categoryName: string;
    isAvailable: boolean;
    stockQuantity: number | null;
    sizes: ProductSize[];
}
export interface CreateProductSize{
    name: string;
    price: number;
}
export interface CreateProductRequest{
    name: string;
    description: string;
    imageUrl: string;
    categoryId: number;
    stockQuantity: number | null;
    sizes: CreateProductSize[];
    optionIds: number[];
}
export interface Staff{
    id: number;
    firstName: string;
    lastName: string;
    email: string;
    phone: string;
    isActive: boolean; 
}
export interface DailyReport{
    date: string;
    orderCount: number;
    cancelledCount: number;
    totalRevenue: number;
    productSales: ProductSales[];
    stockAlerts: StockAlert[];
}
export interface ProductSales{
    productName: string;
    categoryName: string;
    quantity: number;
    revenue: number;
}
export interface StockAlert{
    productId: number;
    productName: string;
    stockQuantity: number;
}
