export interface Product {
  id: number;
  name: string;
  description: string;
  imageUrl: string;
  inStock: boolean;
  sizes: ProductSize[];
  options: ProductOption[];
}
export interface ProductSize{
  id: number;
  name: string;
  label: string | null;
  price: number;
}
export interface ProductOption{
  id: number;
  name: string;
  price: number;
}