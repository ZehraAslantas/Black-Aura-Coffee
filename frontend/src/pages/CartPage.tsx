import { useEffect, useState } from "react";
import { Link } from "react-router";
import type { Cart } from "../types/Cart";
import { getCart, updateCartItem, removeCartItem, startCheckout, clearCart } from "../services/api";
export default function CartPage() {
  const [cart, setCart] = useState<Cart | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [paying, setPaying] = useState(false);
  useEffect(() => {
    async function loadCart() {
      try {
        setCart(await getCart());
      } catch (err) {
        setError(err instanceof Error ? err.message : "Sepet yüklenemedi.");
      } finally {
        setLoading(false);
      }
    }
    loadCart();
  }, []);

  async function handleQuantity(id: number, quantity: number) {
    setError(null);
    try {
      setCart(await updateCartItem(id, { quantity }));
    } catch (err) {
      setError(err instanceof Error ? err.message : "Adet güncellenemedi.");
    }
  }

  async function handleRemove(id: number) {
    setError(null);
    try {
      setCart(await removeCartItem(id));
    } catch (err) {
      setError(err instanceof Error ? err.message : "Ürün silinemedi.");
    }
  }
  async function handleClear() {
    if (!window.confirm("Sepetindeki tüm ürünler silinsin mi?")) {
      return;
    }
    setError(null);
    try {
      await clearCart();
      setCart(await getCart());
    } catch (err) {
      setError(err instanceof Error ? err.message : "Sepet temizlenemedi.");
    }
  }
  async function handleCheckout() {
    setError(null);
    setPaying(true);
    try {
      const { paymentPageUrl } = await startCheckout();
      window.location.href = paymentPageUrl;
    } catch (err) {
      setError(err instanceof Error ? err.message : "Ödeme başlatılamadı.");
      setPaying(false);
    }
  }

  if (loading) return <p className="text-center">Yükleniyor...</p>;

  return (
    <div className="row justify-content-center">
      <div className="col-12 col-lg-8">
        <h2 className="fs-3 fw-bold text-center fst-italic mb-4">SEPETİM</h2>
        {error && <div className="alert alert-danger">{error}</div>}

        {!cart || cart.items.length === 0 ? (
          <div className="text-center">
            <p>Sepetin boş.</p>
            <Link to="/" className="btn btn-secondary">Menüye göz at</Link>
          </div>
        ) : (
          <>
            <ul className="list-group mb-4">
              {cart.items.map(item => (
                <li key={item.id} className="list-group-item d-flex align-items-center gap-3">
                  <img src={`/${item.imageUrl}`} alt={item.productName} className="rounded" style={{ width: 64, height: 64, objectFit: "cover" }} />
                  <div className="flex-grow-1">
                    <div className="fw-bold">{item.productName}</div>
                    <div className="small text-secondary">
                      {item.sizeName}
                      {item.options.length > 0 && ` · ${item.options.map(o => o.name).join(", ")}`}
                    </div>
                    <div className="small">{item.unitPrice} ₺</div>
                  </div>
                  <div className="d-flex align-items-center gap-2">
                    <button type="button" className="btn btn-outline-secondary btn-sm" disabled={item.quantity <= 1} onClick={() => handleQuantity(item.id, item.quantity - 1)}>−</button>
                    <span>{item.quantity}</span>
                    <button type="button" className="btn btn-outline-secondary btn-sm" onClick={() => handleQuantity(item.id, item.quantity + 1)} disabled={item.quantity >= 10}>+</button>
                  </div>
                  <div className="fw-bold text-end" style={{ width: 80 }}>{item.lineTotal} ₺</div>
                  <button type="button" className="btn btn-outline-danger btn-sm" onClick={() => handleRemove(item.id)}>Sil</button>
                </li>
              ))}
            </ul>
            <div className="text-end mb-3">
              <button type="button" className="btn btn-outline-danger btn-sm" onClick={handleClear}>Sepeti temizle</button>
            </div>
            <div className="d-flex justify-content-between align-items-center">
              <span className="fs-4 fw-bold">Toplam: <span className="text-success">{cart.totalAmount} ₺</span></span>
              <div className="d-flex gap-2">
                <Link to="/" className="btn btn-outline-secondary">Alışverişe devam et</Link>
                <button type="button" className="btn btn-secondary" disabled={paying} onClick={handleCheckout}>
                  {paying ? "Yönlendiriliyor..." : "Ödemeye geç"}
                </button>
              </div>
            </div>
          </>
        )}
      </div>
    </div>
  );
}