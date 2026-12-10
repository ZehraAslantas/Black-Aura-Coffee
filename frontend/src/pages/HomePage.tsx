import { useEffect, useState } from "react";
import type { Category } from "../types/Category";
import { getCategories } from "../services/api";
import { Link } from "react-router";

export default function HomePage() {

    const [categories, setCategories] = useState<Category[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        async function loadCategories() {
            try {
                const data = await getCategories();
                setCategories(data);
            } catch {
                setError("Kategoriler yüklenemedi.");
            } finally {
                setLoading(false);
            }
        }

        loadCategories();
    }, []);
    return (
        <>
            <h2>Kategoriler</h2>
            {loading && <p>Yükleniyor...</p>}
            {error && <p>{error}</p>}
            <ul>
                {categories.map(c => (
                    <li key={c.id}>
                        <Link to= {`/menu/${c.id}`}>{c.name}</Link>
                    </li>
                ))}
            </ul>
        </>
    );
}
