import { Link } from "react-router";
import { useAuth } from "../context/AuthContext";

function Navbar() {
    const { user } = useAuth();
    const slogan =
        user?.role === "Kasa"
            ? { text: "Siparişler seni bekliyor, iyi mesailer", icon: "bi-receipt" }
            : user?.role === "Yonetici"
                ? { text: "Kafen senin ellerinde", icon: "bi-shop" }
                : { text: "Sıra bekleme, kahven seni beklesin", icon: "bi-cup-hot" };
    return (
        <header>
            <nav className="navbar bg-body-tertiary">
                <div className="container-fluid">
                    <Link className="navbar-brand d-flex align-items-center" to="/">
                        <img src="/resim/blackaura.jpeg" className=" border border-dark rounded-circle me-2" alt="Black Aura Coffee logo"
                            style={{ width: 100, height: 100, objectFit: "cover" }} />
                        <strong>BLACK AURA COFFEE</strong></Link>
                    <span className="d-none d-lg-block ms-auto me-5 fst-italic text-white fw-semibold fs-5">
                        {slogan.text} <i className={`bi ${slogan.icon} ms-1`}></i>
                    </span>
                    <div className="d-flex align-items-center gap-2 ms-auto ms-lg-0 me-3">
                        {user ? (
                            <>
                                {user.role === "Musteri" && (
                                    <>
                                        <Link className="btn btn-secondary btn-sm" to="/cart">Sepetim</Link>
                                        <Link className="btn btn-outline-secondary btn-sm" to="/orders">Siparişlerim</Link>
                                    </>
                                )}
                                {(user.role === "Kasa") && (
                                    <Link className="btn btn-secondary btn-sm" to="/cashier">Kasa paneli</Link>

                                )}
                                {user.role === "Yonetici" && (
                                    <Link className="btn btn-outline-secondary btn-sm" to="/admin">Yönetici paneli</Link>
                                )}
                                <span>Merhaba, {user.firstName}</span>
                            </>
                        ) : (
                            <>
                                <Link className="btn btn-secondary btn-sm" to="/login">Giriş yap</Link>
                                <Link className="btn btn-outline-secondary btn-sm" to="/register">Kayıt ol</Link>
                            </>
                        )}
                    </div>
                    <button className="navbar-toggler"
                        type="button"
                        data-bs-toggle="offcanvas"
                        data-bs-target="#bilgiPaneli"
                        aria-controls="bilgiPaneli"
                        aria-label="Toggle navigation">
                        <span className="navbar-toggler-icon"></span>
                    </button>
                </div>
            </nav>
        </header>
    );
}
export default Navbar;