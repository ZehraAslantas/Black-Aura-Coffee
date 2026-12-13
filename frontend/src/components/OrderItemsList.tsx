import type { OrderItem } from "../types/Order";

interface OrderItemsListProps {
  items: OrderItem[];
}

function OrderItemsList({ items }: OrderItemsListProps) {
  return (
    <ul className="list-group text-start">
      {items.map(item => (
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
  );
}

export default OrderItemsList;