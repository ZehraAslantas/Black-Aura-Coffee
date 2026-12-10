import { Link } from "react-router";

function Navbar() {
    return (
        <header>
            <nav className="navbar bg-body-tertiary">
                <div className="container-fluid">
                    <Link className="navbar-brand d-flex align-items-center" to="/">
                        <img src="/resim/blackaura.jpeg" className=" border border-dark rounded-circle me-2" alt="Black Aura Coffee logo"
                            style={{ width: 100, height: 100, objectFit: "cover" }} />
                        <strong>BLACK AURA COFFEE</strong></Link>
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