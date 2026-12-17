import { useEffect, useState } from "react";
import { HubConnectionBuilder, LogLevel } from "@microsoft/signalr";
import type { CashierOrder } from "../types/Cashier";
import { getActiveOrders, advanceOrder, cashierCancelOrder } from "../services/api";
import OrderItemsList from "../components/OrderItemsList";

const HUB_URL = `${import.meta.env.VITE_API_URL}/hubs/orders`;

const columns = [
    { status: "Paid", title: "Ödendi", action: "Hazırlamaya başla" },
    { status: "Preparing", title: "Hazırlanıyor", action: "Sipariş hazır" },
    { status: "Ready", title: "Hazır", action: "Teslim edildi" },
];

export default function CashierPage() {
    const [orders, setOrders] = useState<CashierOrder[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    async function loadOrders() {
        try {
            setOrders(await getActiveOrders());
        } catch (err) {
            setError(err instanceof Error ? err.message : "Siparişler yüklenemedi.");
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        loadOrders();

        const connection = new HubConnectionBuilder()
            .withUrl(HUB_URL, { accessTokenFactory: () => localStorage.getItem("token") ?? "" })
            .withAutomaticReconnect()
            .configureLogging(LogLevel.Warning)
            .build();

        connection.on("NewOrder", () => {
            loadOrders();
        });

        connection.on("OrderCancelled", () => {
            loadOrders();
        });

        connection.start().catch(() => { });

        return () => {
            connection.stop();
        };
    }, []);

    async function handleAdvance(id: number) {
        setError(null);
        try {
            await advanceOrder(id);
            await loadOrders();
        } catch (err) {
            setError(err instanceof Error ? err.message : "Sipariş ilerletilemedi.");
        }
    }

    async function handleCancel(id: number) {
        if (!window.confirm("Siparişi iptal etmek istediğine emin misin? Müşteriye iade yapılacak.")) {
            return;
        }
        setError(null);
        try {
            await cashierCancelOrder(id);
            await loadOrders();
        } catch (err) {
            setError(err instanceof Error ? err.message : "Sipariş iptal edilemedi.");
        }
    }

    if (loading) return <p className="text-center">Yükleniyor...</p>;

    return (
        <>
            <h2 className="fs-3 fw-bold text-center fst-italic mb-4">KASA</h2>
            {error && <div className="alert alert-danger">{error}</div>}

            <div className="row g-4">
                {columns.map(column => {
                    const columnOrders = orders.filter(o => o.status === column.status);
                    return (
                        <div key={column.status} className="col-12 col-lg-4">
                            <h5 className="fw-bold border-bottom pb-2">
                                {column.title} <span className="badge text-bg-secondary">{columnOrders.length}</span>
                            </h5>
                            {columnOrders.length === 0 && <p className="small text-secondary">Sipariş yok.</p>}
                            <div className="d-grid gap-3">
                                {columnOrders.map(order => (
                                    <div key={order.id} className="card">
                                        <div className="card-header d-flex justify-content-between align-items-center">
                                            <strong>#{order.shortCode}</strong>
                                            <span className="small text-secondary">
                                                {order.customerName} · {new Date(order.createdAt).toLocaleTimeString("tr-TR", { hour: "2-digit", minute: "2-digit" })}
                                            </span>
                                        </div>
                                        <div className="card-body">
                                            <OrderItemsList items={order.items} />
                                            <div className="d-flex gap-2 mt-3">
                                                <button type="button" className="btn btn-secondary btn-sm flex-grow-1" onClick={() => handleAdvance(order.id)}>
                                                    {column.action}
                                                </button>
                                                {order.status !== "Ready" && (
                                                    <button type="button" className="btn btn-outline-danger btn-sm" onClick={() => handleCancel(order.id)}>İptal</button>
                                                )}
                                            </div>
                                        </div>
                                    </div>
                                ))}
                            </div>
                        </div>
                    );
                })}
            </div>
        </>
    );
}