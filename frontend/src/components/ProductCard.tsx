import { useState } from "react";
import type { Product } from "../types/Product";

interface ProductCardProps {
  product: Product;
}

function ProductCard({ product }: ProductCardProps) {
  const defaultSize = product.sizes.find(s => s.name === "Orta") ?? product.sizes[0];
  const [sizeId, setSizeId] = useState(defaultSize?.id);
  const selectedSize = product.sizes.find(s => s.id === sizeId);

  return (
    <div className="card h-100">
      <img src={`/${product.imageUrl}`} className="card-img-top" style={{ height: 220, objectFit: "cover" }} alt={product.name} />
      <div className="card-body d-flex flex-column">
        <h5 className="card-title fst-italic fw-bold">{product.name}</h5>
        <p className="card-text">{product.description}</p>

        {product.sizes.length > 1 && (
          <select className="form-select mt-auto" value={sizeId} onChange={e => setSizeId(Number(e.target.value))}>
            {product.sizes.map(s => (
              <option key={s.id} value={s.id}>
                {s.label ? `${s.name} (${s.label})` : s.name}
              </option>
            ))}
          </select>
        )}

        <div className="d-flex justify-content-between align-items-center mt-3">
          <span className="fw-bold fs-5 text-success">{selectedSize?.price} ₺</span>
          {product.inStock ? (
            <button type="button" className="btn btn-secondary btn-sm">Sepete Ekle</button>
          ) : (
            <span className="badge text-bg-danger">Tükendi</span>
          )}
        </div>
      </div>
    </div>
  );
}

export default ProductCard;