import type { Category } from "../types/Category";
export async function getCategories(): Promise<Category[]> {
    const response = await fetch("https://localhost:7264/api/categories");
    if (!response.ok) {
        throw new Error();
    }
    return response.json();
}
