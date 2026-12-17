import { useNavigate } from "react-router";
import { useAuth } from "../context/AuthContext";

function InfoPanel() {
    const { user, logout } = useAuth();
    const navigate = useNavigate();

    function handleLogout() {
        logout();
        navigate("/");
    }

    return (
        <div className="offcanvas offcanvas-start aura-panel text-white" tabIndex={-1} id="bilgiPaneli" aria-labelledby="bilgiPaneliBaslik">
            <div className="offcanvas-header">
                <h5 className="offcanvas-title aura-title" id="bilgiPaneliBaslik">
                    <i className="bi bi-cup-hot me-2"></i>BLACK AURA COFFEE
                </h5>
                <button type="button" className="btn-close btn-close-white" data-bs-dismiss="offcanvas" aria-label="Close"></button>
            </div>
            <div className="offcanvas-body">
                {user && (
                    <div className="mb-4">
                        <h6 className="fw-bold aura-section-title pb-2">Hesabım</h6>
                        <p className="mb-3">
                            <i className="bi bi-person-circle me-2 aura-title"></i>Merhaba, {user.firstName}
                        </p>
                        <div className="d-grid gap-2">
                            {(user.role === "Kasa" || user.role === "Yonetici") && (
                                <button type="button" className="btn btn-aura btn-sm" data-bs-dismiss="offcanvas" onClick={() => navigate("/cashier")}>
                                    <i className="bi bi-receipt me-2"></i>Kasa paneli
                                </button>
                            )}
                            <button type="button" className="btn btn-aura-outline btn-sm" data-bs-dismiss="offcanvas" onClick={() => navigate("/change-password")}>
                                <i className="bi bi-key me-2"></i>Şifre değiştir
                            </button>
                            <button type="button" className="btn btn-aura-danger btn-sm" data-bs-dismiss="offcanvas" onClick={handleLogout}>
                                <i className="bi bi-box-arrow-right me-2"></i>Çıkış yap
                            </button>
                        </div>
                    </div>
                )}

                <p className="small text-secondary">
                    Bu site bir portfolyo projesidir, gerçek bir işletme değildir.
                </p>
                <img src="/resim/cekirdekkahve.jpg" className="img-fluid rounded mb-4 aura-card" alt="Kahve çekirdekleri" />

                <h6 className="fw-bold aura-section-title pb-2">Hakkımızda</h6>
                <p className="text-white-50">Black Aura Coffee, kahve ve tatlı siparişini baştan sona dijital hale getiren hayali bir kafe markasıdır. Menüden seç, öde, kahven hazır olunca bildirim al.</p>
            </div>
        </div>
    );
}
export default InfoPanel;