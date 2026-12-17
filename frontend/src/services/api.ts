import type { Category } from "../types/Category";
import type { Product } from "../types/Product";
import type { ChangePasswordRequest, ForgotPasswordRequest, LoginRequest, LoginResponse, MessageResponse, RegisterRequest, ResetPasswordWithTokenRequest, User } from "../types/Auth";
import type { AddCartItemRequest, Cart, UpdateCartItemRequest } from "../types/Cart";
import type { CheckoutResponse } from "../types/Payment";
import type { Order } from "../types/Order";
import type { CashierOrder } from "../types/Cashier";
import type { AdminProduct, CreateProductRequest, DailyReport, Staff } from "../types/Admin";
import type { AssistantChatRequest,AssistantChatResponse, AssistantQuota } from "../types/Assistant";
const API_URL = `${import.meta.env.VITE_API_URL}/api`;

export async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const token = localStorage.getItem("token");

  const response = await fetch(`${API_URL}${path}`, {
    ...options,
    headers: {
      "Content-Type": "application/json",
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers,
    },
  });

  if (response.status === 401 && token) {
    window.dispatchEvent(new Event("auth-expired"));
  }

  if (!response.ok) {
    const problem = await response.json().catch(() => null);
    const validationMessage = problem?.errors ? Object.values(problem.errors).flat()[0] : null;
    throw new Error(validationMessage ?? problem?.title ?? "Bir hata oluştu.");
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json();
}

export async function getCategories(): Promise<Category[]> {
  return request<Category[]>("/categories");
}
export async function getProducts(categoryId: number): Promise<Product[]> {
  return request<Product[]>(`/products?categoryId=${categoryId}`);
}
export async function login(data: LoginRequest): Promise<LoginResponse> {
  return request<LoginResponse>("/auth/login", {
    method: "POST",
    body: JSON.stringify(data),
  });
}
export async function register(data: RegisterRequest): Promise<User> {
  return request<User>("/auth/register", {
    method: "POST",
    body: JSON.stringify(data),
  });
}
export async function getCart(): Promise<Cart> {
  return request<Cart>("/cart");
}
export async function addCartItem(data: AddCartItemRequest): Promise<Cart> {
  return request<Cart>("/cart/items", {
    method: "POST",
    body: JSON.stringify(data),
  });
}
export async function updateCartItem(id: number, data: UpdateCartItemRequest): Promise<Cart> {
  return request<Cart>(`/cart/items/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
}
export async function removeCartItem(id: number): Promise<Cart> {
  return request<Cart>(`/cart/items/${id}`, {
    method: "DELETE",
  });
}
export async function startCheckout(): Promise<CheckoutResponse> {
  return request<CheckoutResponse>("/payments/checkout", {
    method: "POST",
  });
}
export async function getOrder(id: number): Promise<Order> {
  return request<Order>(`/orders/${id}`);
}
export async function getMyOrders(): Promise<Order[]> {
  return request<Order[]>("/orders");
}
export async function cancelOrder(id: number): Promise<void> {
  return request<void>(`/orders/${id}/cancel`, {
    method: "PUT",
  });
}
export async function changePassword(data: ChangePasswordRequest): Promise<void> {
  return request<void>("/auth/change-password", {
    method: "PUT",
    body: JSON.stringify(data),
  });
}
export async function forgotPassword(data: ForgotPasswordRequest): Promise<MessageResponse> {
  return request<MessageResponse>("/auth/forgot-password", {
    method: "POST",
    body: JSON.stringify(data),
  });
}
export async function resetPassword(data: ResetPasswordWithTokenRequest): Promise<void> {
  return request<void>("/auth/reset-password", {
    method: "POST",
    body: JSON.stringify(data),
  });
}
export async function getActiveOrders(): Promise<CashierOrder[]> {
  return request<CashierOrder[]>("/cashier/orders");
}
export async function advanceOrder(id: number): Promise<void> {
  return request<void>(`/cashier/orders/${id}/advance`, {
    method: "PUT",
  });
}
export async function cashierCancelOrder(id: number): Promise<void> {
  return request<void>(`/cashier/orders/${id}/cancel`, {
    method: "PUT",
  });
}
export async function getAdminProducts(): Promise<AdminProduct[]> {
  return request<AdminProduct[]>("/admin/products");
}
export async function setProductAvailability(id: number, isAvailable: boolean): Promise<void> {
  return request<void>(`/admin/products/${id}/availability`, {
    method: "PUT",
    body: JSON.stringify({ isAvailable }),
  });
}
export async function updateProductStock(id: number, stockQuantity: number): Promise<void> {
  return request<void>(`/admin/products/${id}/stock`, {
    method: "PUT",
    body: JSON.stringify({ stockQuantity }),
  });
}
export async function updateSizePrice(id: number, price: number): Promise<void> {
  return request<void>(`/admin/sizes/${id}/price`, {
    method: "PUT",
    body: JSON.stringify({ price }),
  });
}
export async function createProduct(data: CreateProductRequest): Promise<AdminProduct> {
  return request<AdminProduct>("/admin/products", {
    method: "POST",
    body: JSON.stringify(data),
  });
}
export async function clearCart(): Promise<void> {
  return request<void>("/cart", {
    method: "DELETE",
  });
}
export async function getStaff(): Promise<Staff[]> {
  return request<Staff[]>("/admin/staff");
}
export async function createStaff(data: RegisterRequest): Promise<Staff> {
  return request<Staff>("/admin/staff", {
    method: "POST",
    body: JSON.stringify(data),
  });
}
export async function deactivateStaff(id: number): Promise<void> {
  return request<void>(`/admin/staff/${id}/deactivate`, {
    method: "PUT",
  });
}
export async function activateStaff(id: number): Promise<void> {
  return request<void>(`/admin/staff/${id}/activate`, {
    method: "PUT",
  });

}
export async function resetStaffPassword(id: number, newPassword: string): Promise<void> {
  return request<void>(`/admin/staff/${id}/password`, {
    method: "PUT",
    body: JSON.stringify({ newPassword }),
  });
}
export async function getDailyReport(date: string): Promise<DailyReport> {
  return request<DailyReport>(`/admin/reports/daily?date=${date}`);
}
export async function getAssistantQuota(): Promise<AssistantQuota> {
  return request<AssistantQuota>("/assistant/quota");
}
export async function sendAssistantMessage(data: AssistantChatRequest): Promise<AssistantChatResponse> {
  return request<AssistantChatResponse>("/assistant/chat",{
    method: "POST",
    body: JSON.stringify(data)
  });
}