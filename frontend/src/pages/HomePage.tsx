import { useEffect, useState } from "react";
import { Link } from "react-router";
import type { Category } from "../types/Category";
import { getCategories } from "../services/api";
import { useAuth } from "../context/AuthContext";
import CategoryCard from "../components/CategoryCard";

export default function HomePage() {
    const [categories, setCategories] = useState<Category[]>([]);
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    const { user } = useAuth();

    const canUseAssistant = !user || user.role === "Musteri";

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
            <section className="aura-hero d-flex align-items-center p-4 p-md-5 mb-5">
                <div style={{ maxWidth: 540 }}>
                    <p className="aura-title text-uppercase fw-semibold mb-2">Black Aura Coffee</p>
                    <h1 className="display-5 fw-bold fst-italic text-white mb-3">Her yudumda biraz aura.</h1>
                    <p className="text-white-50 fs-5 mb-4">
                        Siparişini ver, hazır olunca haber verelim. Ne içeceğine karar veremezsen Aura sana önersin.
                    </p>
                    <div className="d-flex flex-wrap gap-2">
                        <a href="#kategoriler" className="btn btn-aura btn-lg">Menüye göz at</a>
                        {canUseAssistant && (
                            <Link to="/assistant" className="btn btn-outline-light btn-lg">
                                <i className="bi bi-stars me-1"></i>Aura'ya sor
                            </Link>
                        )}
                    </div>
                </div>
            </section>

            <section id="kategoriler" className="mb-5">
                <h2 className="fs-3 fw-bold text-center fst-italic mb-0">KATEGORİLER</h2>
                <div className="aura-divider mb-4"></div>
                {loading && <p className="text-center">Yükleniyor...</p>}
                {error && <p className="text-center text-danger">{error}</p>}
                <div className="row g-4">
                    {categories.map((c, index) => {
                        const wide = index === categories.length - 1 && categories.length % 2 === 1;
                        return (
                            <div key={c.id} className={wide ? "col-12" : "col-12 col-md-6"}>
                                <CategoryCard category={c} wide={wide} />
                            </div>
                        );
                    })}
                </div>
            </section>

            {canUseAssistant && (
                <section className="aura-promo p-4 p-md-5 d-flex flex-column flex-md-row align-items-md-center gap-4">
                    <i className="bi bi-stars display-4 aura-title"></i>
                    <div className="flex-grow-1">
                        <h3 className="fw-bold mb-2">Ne içeceğine karar veremedin mi?</h3>
                        <p className="mb-0 text-white-50">
                            Aura, menümüzü ve önceki siparişlerini bilen asistanımız. Ne istediğini söyle, sana uygun bir şey önersin.
                        </p>
                    </div>
                    <Link to="/assistant" className="btn btn-aura btn-lg">Aura ile konuş</Link>
                </section>
            )}
        </>
    );
}