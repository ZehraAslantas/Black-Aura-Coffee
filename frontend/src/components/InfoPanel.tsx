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
        <div className="offcanvas offcanvas-start text-bg-dark" tabIndex={-1} id="bilgiPaneli" aria-labelledby="bilgiPaneliBaslik">
            <div className="offcanvas-header">
                <h5 className="offcanvas-title" id="bilgiPaneliBaslik">☕ BLACK AURA COFFEE</h5>
                <button type="button" className="btn-close btn-close-white" data-bs-dismiss="offcanvas" aria-label="Close"></button>
            </div>
            <div className="offcanvas-body">
                {user && (
                    <div className="mb-4">
                        <h6 className="fw-bold border-bottom pb-2">Hesabım</h6>
                        <p className="mb-3">Merhaba, {user.firstName}</p>
                        <div className="d-grid gap-2">
                            {(user.role === "Kasa" || user.role === "Yonetici") && (
                                <button type="button" className="btn btn-light btn-sm" data-bs-dismiss="offcanvas" onClick={() => navigate("/cashier")}>Kasa paneli</button>
                            )}
                            <button type="button" className="btn btn-outline-light btn-sm" data-bs-dismiss="offcanvas" onClick={() => navigate("/change-password")}>Şifre değiştir</button>
                            <button type="button" className="btn btn-outline-danger btn-sm" data-bs-dismiss="offcanvas" onClick={handleLogout}>Çıkış yap</button>
                        </div>
                    </div>
                )}

                <p className="small text-secondary">
                    Bu site bir portfolyo projesidir, gerçek bir işletme değildir.
                </p>
                <img src="/resim/cekirdekkahve.jpg" className="img-fluid rounded mb-4" alt="Kahve çekirdekleri" />

                <h6 className="fw-bold border-bottom pb-2">Hakkımızda</h6>
                <p>Black Aura Coffee, kahve ve tatlı siparişini baştan sona dijital hale getiren hayali bir kafe markasıdır. Menüden seç, öde, kahven hazır olunca bildirim al.</p>
            </div>
        </div>
    );
}
export default InfoPanel;