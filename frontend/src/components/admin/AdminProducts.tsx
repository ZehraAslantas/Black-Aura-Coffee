import { useEffect, useState } from "react";
import type { AdminProduct } from "../../types/Admin";
import { getAdminProducts } from "../../services/api";
import AdminProductRow from "./AdminProductRow";

export default function AdminProducts() {
  const [products, setProducts] = useState<AdminProduct[]>([]);
  const [selectedCategory, setSelectedCategory] = useState<string | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [message, setMessage] = useState<string | null>(null);

  async function loadProducts() {
    try {
      setProducts(await getAdminProducts());
    } catch (err) {
      setError(err instanceof Error ? err.message : "Ürünler yüklenemedi.");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadProducts();
  }, []);

  function handleChanged(text: string) {
    setError(null);
    setMessage(text);
    loadProducts();
  }

  function handleError(text: string) {
    setMessage(null);
    setError(text);
  }

  if (loading) return <p className="text-center">Yükleniyor...</p>;

  const categories = [...new Set(products.map(p => p.categoryName))];
  const activeCategory = selectedCategory ?? categories[0];
  const visibleProducts = products.filter(p => p.categoryName === activeCategory);

  return (
    <>
      <div className="d-flex flex-wrap gap-2 mb-4">
        {categories.map(c => (
          <button
            key={c}
            type="button"
            className={`btn btn-sm ${c === activeCategory ? "btn-secondary" : "btn-outline-secondary"}`}
            onClick={() => setSelectedCategory(c)}
          >
            {c}
          </button>
        ))}
      </div>

      {error && <div className="alert alert-danger">{error}</div>}
      {message && <div className="alert alert-success">{message}</div>}

      <div className="table-responsive">
        <table className="table align-middle" style={{ minWidth: 820 }}>
          <thead>
            <tr>
              <th>Ürün</th>
              <th>Fiyatlar</th>
              <th>Stok</th>
              <th>Satışta</th>
            </tr>
          </thead>
          <tbody>
            {visibleProducts.map(p => (
              <AdminProductRow key={p.id} product={p} onChanged={handleChanged} onError={handleError} />
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}