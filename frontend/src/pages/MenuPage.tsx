import { useEffect, useState } from "react";
import ProductCard from "../components/ProductCard";
import { getCategories, getProducts } from "../services/api";
import type { Product } from "../types/Product";
import { useParams } from "react-router";


export default function MenuPage() {

    const { id } = useParams();
    const [products, setProducts] = useState<Product[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    const [categoryName, setCategoryName] = useState<string>("");

    useEffect(() => {
        async function loadProducts() {
            try {
                const data = await getProducts(Number(id));
                setProducts(data);
                const categories = await getCategories();
                setCategoryName(categories.find(c => c.id === Number(id))?.name ?? "");
            } catch {
                setError("Ürünler yüklenemedi.");
            } finally {
                setLoading(false);
            }
        }

        loadProducts();
    }, [id]);
    return (
        <>
            <h2 className="fs-3 fw-bold text-center fst-italic mb-4">{categoryName}</h2>
            {loading && <p className="text-center">Yükleniyor...</p>}
            {error && <p className="text-center text-danger">{error}</p>}
            <div className="row g-4">
                {products.map(p => (
                    <div key={p.id} className="col-12 col-md-6 col-lg-3">
                        <ProductCard product={p} />
                    </div>
                ))}
            </div>
        </>
    );
}
