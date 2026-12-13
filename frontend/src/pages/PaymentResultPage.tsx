import { useEffect, useState } from "react";
import { Link, useSearchParams } from "react-router";
import type { Order } from "../types/Order";
import { getOrder } from "../services/api";
import { orderStatusLabels } from "../utils/orderStatus";

export default function PaymentResultPage() {
  const [searchParams] = useSearchParams();
  const orderId = searchParams.get("orderId");
  const paymentError = searchParams.get("error");
  const [order, setOrder] = useState<Order | null>(null);
  const [error, setError] = useState<string | null>(paymentError);

  useEffect(() => {
    if (!orderId) return;
    async function loadOrder() {
      try {
        setOrder(await getOrder(Number(orderId)));
      } catch (err) {
        setError(err instanceof Error ? err.message : "Sipariş bilgisi alınamadı.");
      }
    }
    loadOrder();
  }, [orderId]);

  if (error) {
    return (
      <div className="row justify-content-center">
        <div className="col-12 col-md-8 col-lg-6 text-center">
          <h2 className="fs-3 fw-bold fst-italic mb-3">Ödeme tamamlanamadı</h2>
          <div className="alert alert-danger">{error}</div>
          <Link to="/cart" className="btn btn-secondary">Sepete dön</Link>
        </div>
      </div>
    );
  }

  if (!order) return <p className="text-center">Yükleniyor...</p>;

  return (
    <div className="row justify-content-center">
      <div className="col-12 col-md-8 col-lg-6">
        <div className="card">
          <div className="card-body p-4 text-center">
            <h2 className="fs-3 fw-bold fst-italic text-success mb-2">Siparişin alındı ✓</h2>
            <p className="mb-1">Sipariş numarası: <strong>{order.orderNumber}</strong></p>
            <p className="text-secondary">Durum: {orderStatusLabels[order.status] ?? order.status}</p>

            <ul className="list-group text-start my-4">
              {order.items.map(item => (
                <li key={item.id} className="list-group-item d-flex justify-content-between">
                  <span>
                    {item.quantity} × {item.productName} ({item.sizeName})
                    {item.options.length > 0 && (
                      <span className="small text-secondary"> · {item.options.map(o => o.name).join(", ")}</span>
                    )}
                  </span>
                  <span>{item.lineTotal} ₺</span>
                </li>
              ))}
            </ul>

            <p className="fs-5 fw-bold">Toplam: <span className="text-success">{order.totalAmount} ₺</span></p>
            <p className="small text-secondary">Siparişin hazır olunca sana haber vereceğiz.</p>
            <Link to="/" className="btn btn-secondary">Ana sayfaya dön</Link>
          </div>
        </div>
      </div>
    </div>
  );
}