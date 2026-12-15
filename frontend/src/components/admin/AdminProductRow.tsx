import { useState } from "react";
import type { AdminProduct } from "../../types/Admin";
import { setProductAvailability, updateProductStock, updateSizePrice } from "../../services/api";

interface AdminProductRowProps {
  product: AdminProduct;
  onChanged: (message: string) => void;
  onError: (message: string) => void;
}

function AdminProductRow({ product, onChanged, onError }: AdminProductRowProps) {
  const [stock, setStock] = useState(product.stockQuantity?.toString() ?? "");
  const [prices, setPrices] = useState<Record<number, string>>(
    Object.fromEntries(product.sizes.map(s => [s.id, s.price.toString()]))
  );

  async function run(action: () => Promise<void>, successMessage: string) {
    try {
      await action();
      onChanged(successMessage);
    } catch (err) {
      onError(err instanceof Error ? err.message : "İşlem başarısız.");
    }
  }

  return (
    <tr>
      <td className="fw-bold">{product.name}</td>
      <td>
        {product.sizes.map(s => (
          <div key={s.id} className="input-group input-group-sm mb-1" style={{ width: 260 }}>
            <span className="input-group-text" style={{ width: 90 }}>{s.name}</span>
            <input type="number" className="form-control" value={prices[s.id]} onChange={e => setPrices({ ...prices, [s.id]: e.target.value })} />
            <button type="button" className="btn btn-outline-secondary" onClick={() => run(() => updateSizePrice(s.id, Number(prices[s.id])), `${product.name} (${s.name}) fiyatı güncellendi.`)}>
              Kaydet
            </button>
          </div>
        ))}
      </td>
      <td>
        {product.stockQuantity === null ? (
          <span className="small text-secondary">Takip yok</span>
        ) : (
          <div className="input-group input-group-sm" style={{ width: 160 }}>
            <input type="number" className="form-control" value={stock} onChange={e => setStock(e.target.value)} />
            <button type="button" className="btn btn-outline-secondary" onClick={() => run(() => updateProductStock(product.id, Number(stock)), `${product.name} stoğu güncellendi.`)}>
              Kaydet
            </button>
          </div>
        )}
      </td>
      <td>
        <div className="form-check form-switch">
          <input
            className="form-check-input"
            type="checkbox"
            role="switch"
            checked={product.isAvailable}
            onChange={e => run(() => setProductAvailability(product.id, e.target.checked), `${product.name} ${e.target.checked ? "satışa açıldı" : "satıştan kaldırıldı"}.`)}
          />
        </div>
      </td>
    </tr>
  );
}

export default AdminProductRow;