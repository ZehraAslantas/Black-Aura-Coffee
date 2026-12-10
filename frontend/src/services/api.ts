import type { Category } from "../types/Category";

const API_URL = "https://localhost:7264/api";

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