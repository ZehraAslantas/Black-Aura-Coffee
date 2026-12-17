import { useEffect, useState } from "react";
import { HubConnectionBuilder, LogLevel } from "@microsoft/signalr";
import { useAuth } from "../context/AuthContext";

const HUB_URL = `${import.meta.env.VITE_API_URL}/hubs/orders`;

interface OrderReadyMessage {
  id: number;
  orderNumber: string;
}

function OrderNotifications() {
  const { user } = useAuth();
  const [notification, setNotification] = useState<OrderReadyMessage | null>(null);

  useEffect(() => {
       setNotification(null);
    if (!user || user.role !== "Musteri") return;

    const connection = new HubConnectionBuilder()
      .withUrl(HUB_URL, { accessTokenFactory: () => localStorage.getItem("token") ?? "" })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    connection.on("OrderReady", (message: OrderReadyMessage) => {
      setNotification(message);
    });

    connection.start().catch(() => {});

    return () => {
      connection.stop();
    };
  }, [user]);

  if (!notification) return null;

  return (
    <div className="position-fixed bottom-0 end-0 p-3" style={{ zIndex: 1100 }}>
      <div className="alert alert-success d-flex align-items-center gap-3 shadow mb-0">
        <span>☕ <strong>{notification.orderNumber}</strong> numaralı siparişin hazır! Kasadan alabilirsin.</span>
        <button type="button" className="btn-close" aria-label="Kapat" onClick={() => setNotification(null)} />
      </div>
    </div>
  );
}

export default OrderNotifications;