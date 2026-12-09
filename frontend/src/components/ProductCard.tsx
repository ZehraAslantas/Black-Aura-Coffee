import type { Product } from "../types/Product";
interface ProductCardProps {
  product: Product;
  onAdd: () => void;
}

function ProductCard({ product, onAdd }: ProductCardProps) {
  return (
    <div>
      <h3>{product.name}</h3>
      <p>{product.price} TL</p>
      <p>{product.category}</p>
      <button onClick={onAdd}>Sepete ekle</button>
    </div>
  );
}
export default ProductCard;