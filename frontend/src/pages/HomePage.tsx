import { useEffect, useState } from "react";
import type { Category } from "../types/Category";
import { getCategories } from "../services/api";
import CategoryCard from "../components/CategoryCard";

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
            <div className="row justify-content-center">
                <div className="col-12 col-md-8">
                    <h2 className="fs-3 fw-bold text-center fst-italic mb-4">KATEGORİLER</h2>
                    {loading && <p className="text-center">Yükleniyor...</p>}
                    {error && <p className="text-center text-danger">{error}</p>}
                    <div className="d-grid gap-4">
                        {categories.map(c => (
                            <CategoryCard key={c.id} category={c} />
                        ))}
                    </div>
                </div>
            </div>
        </>
    );
}
