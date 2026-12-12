import { useState } from "react";
import type { SubmitEvent } from "react";
import { Link, useNavigate } from "react-router";
import { register } from "../services/api";

export default function RegisterPage() {
    const [phone, setPhone] = useState("");
    const [password, setPassword] = useState("");
    const [firstName, setFirstName] = useState("");
    const [lastName, setLastName] = useState("");
    const [email, setEmail] = useState("");
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(false);
    const navigate = useNavigate();

    async function handleSubmit(e: SubmitEvent<HTMLFormElement>) {
        e.preventDefault();
        setError(null);
        setLoading(true);
        try {
            await register({ firstName, lastName, email, phone, password });
            navigate("/login");
        } catch (err) {
            setError(err instanceof Error ? err.message : "Kayıt yapılamadı.");
        } finally {
            setLoading(false);
        }
    }

    return (
        <div className="row justify-content-center">
            <div className="col-12 col-md-6 col-lg-4">
                <div className="card">
                    <div className="card-body p-4">
                        <h2 className="fs-4 fw-bold text-center fst-italic mb-4">KAYIT OL</h2>
                        {error && <div className="alert alert-danger">{error}</div>}
                        <form onSubmit={handleSubmit}>
                            <div className="mb-3">
                                <label htmlFor="firstName" className="form-label">Ad</label>
                                <input id="firstName" type="text" className="form-control" value={firstName} onChange={e => setFirstName(e.target.value)} />
                            </div>
                            <div className="mb-3">
                                <label htmlFor="lastName" className="form-label">Soyad</label>
                                <input id="lastName" type="text" className="form-control" value={lastName} onChange={e => setLastName(e.target.value)} />
                            </div>
                            <div className="mb-3">
                                <label htmlFor="email" className="form-label">E-Posta</label>
                                <input id="email" type="email" className="form-control" value={email} onChange={e => setEmail(e.target.value)} />
                            </div>
                            <div className="mb-3">
                                <label htmlFor="phone" className="form-label">Telefon</label>
                                <input id="phone" type="tel" className="form-control" placeholder="05XXXXXXXXX" value={phone} onChange={e => setPhone(e.target.value)} />
                            </div>
                            <div className="mb-3">
                                <label htmlFor="password" className="form-label">Şifre</label>
                                <input id="password" type="password" className="form-control" value={password} onChange={e => setPassword(e.target.value)} />
                            </div>
                            <button type="submit" className="btn btn-secondary w-100" disabled={loading}>
                                {loading ? "Kaydediliyor..." : "Kayıt ol"}
                            </button>
                        </form>
                        <p className="text-center mt-3 mb-0 small">
                            Hesabın var mı? <Link to="/login">Giriş yap</Link>
                        </p>
                    </div>
                </div>
            </div>
        </div>
    );
}