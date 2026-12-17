import { Link, NavLink } from "react-router";
import { useAuth } from "../context/AuthContext";

const navButton = ({ isActive }: { isActive: boolean }) =>
    `btn btn-sm ${isActive ? "btn-aura" : "btn-aura-outline"}`;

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
            <nav className="navbar aura-navbar">
                <div className="container-fluid">
                    <Link className="navbar-brand d-flex align-items-center aura-brand" to="/">
                        <img src="/resim/blackaura.jpeg" className="aura-logo rounded-circle me-2" alt="Black Aura Coffee logo"
                            style={{ width: 100, height: 100, objectFit: "cover" }} />
                        <strong>BLACK AURA COFFEE</strong></Link>
                    <span className="d-none d-lg-block ms-auto me-5 fst-italic text-white fw-semibold fs-5">
                        {slogan.text} <i className={`bi ${slogan.icon} ms-1 aura-title`}></i>
                    </span>
                    <div className="d-flex align-items-center gap-2 ms-auto ms-lg-0 me-3">
                        {user ? (
                            <>
                                {user.role === "Musteri" && (
                                    <>
                                        <NavLink className={navButton} to="/cart">Sepetim</NavLink>
                                        <NavLink className={navButton} to="/orders">Siparişlerim</NavLink>
                                        <NavLink className={navButton} to="/assistant"><i className="bi bi-stars me-1"></i>Asistan</NavLink>
                                    </>
                                )}
                                {(user.role === "Kasa") && (
                                    <NavLink className={navButton} to="/cashier">Kasa paneli</NavLink>

                                )}
                                {user.role === "Yonetici" && (
                                    <NavLink className={navButton} to="/admin">Yönetici paneli</NavLink>
                                )}
                                <span>Merhaba, {user.firstName}</span>
                            </>
                        ) : (
                            <>
                                <Link className="btn btn-aura btn-sm" to="/login">Giriş yap</Link>
                                <Link className="btn btn-aura-outline btn-sm" to="/register">Kayıt ol</Link>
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