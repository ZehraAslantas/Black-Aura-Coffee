import { useEffect, useState } from "react";
import { Link } from "react-router";
import type { Order } from "../types/Order";
import { getMyOrders, cancelOrder } from "../services/api";
import { orderStatusLabels } from "../utils/orderStatus";
import OrderItemsList from "../components/OrderItemsList";

export default function OrdersPage() {
    const [orders, setOrders] = useState<Order[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    useEffect(() => {
        async function loadOrders() {
            try {
                setOrders(await getMyOrders());
            } catch (err) {
                setError(err instanceof Error ? err.message : "Siparişler yüklenemedi.");
            } finally {
                setLoading(false);
            }
        }
        loadOrders();
    }, []);

    async function handleCancel(id: number) {
        if (!window.confirm("Siparişi iptal etmek istediğine emin misin? Ödemen iade edilecek.")) {
            return;
        }
        setError(null);
        try {
            await cancelOrder(id);
            setOrders(await getMyOrders());
        } catch (err) {
            setError(err instanceof Error ? err.message : "Sipariş iptal edilemedi.");
        }
    }

    if (loading) return <p className="text-center">Yükleniyor...</p>;

    return (
        <div className="row justify-content-center">
            <div className="col-12 col-lg-8">
                <h2 className="fs-3 fw-bold text-center fst-italic mb-4">SİPARİŞLERİM</h2>
                <div className="text-center mb-4">
                    <Link to="/" className="btn btn-outline-secondary btn-sm">Menüye dön</Link>
                </div>
                {error && <div className="alert alert-danger">{error}</div>}

                {orders.length === 0 ? (
                    <div className="text-center">
                        <p>Henüz siparişin yok.</p>
                        <Link to="/" className="btn btn-secondary">Menüye göz at</Link>
                    </div>
                ) : (
                    <div className="d-grid gap-4">
                        {orders.map(order => (
                            <div key={order.id} className="card">
                                <div className="card-header d-flex justify-content-between align-items-center">
                                    <div>
                                        <strong>{order.orderNumber}</strong>
                                        <div className="small text-secondary">{new Date(order.createdAt).toLocaleString("tr-TR")}</div>
                                    </div>
                                    <span className="badge text-bg-secondary">{orderStatusLabels[order.status] ?? order.status}</span>
                                </div>
                                <div className="card-body">
                                    <OrderItemsList items={order.items} />
                                    <div className="d-flex justify-content-between align-items-center mt-3">
                                        <span className="fw-bold">Toplam: {order.totalAmount} ₺</span>
                                        {order.status === "Paid" && (
                                            <button type="button" className="btn btn-outline-danger btn-sm" onClick={() => handleCancel(order.id)}>İptal et</button>
                                        )}
                                    </div>
                                </div>
                            </div>
                        ))}
                    </div>
                )}
            </div>
        </div>
    );
}