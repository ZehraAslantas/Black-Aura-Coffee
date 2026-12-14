import { useState } from "react";
import type { SubmitEvent } from "react";
import { Link, useNavigate, useSearchParams } from "react-router";
import { login } from "../services/api";
import { useAuth } from "../context/AuthContext";

export default function LoginPage() {
  const [phone, setPhone] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const { saveLogin } = useAuth();
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();

  async function handleSubmit(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    setError(null);
    setLoading(true);
    try {
      const response = await login({ phone, password });
      saveLogin(response);
      navigate(response.mustChangePassword ? "/change-password?first=1" : "/");
    } catch (err) {
      setError(err instanceof Error ? err.message : "Giriş yapılamadı.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="row justify-content-center">
      <div className="col-12 col-md-6 col-lg-4">
        <div className="card">
          <div className="card-body p-4">
            <h2 className="fs-4 fw-bold text-center fst-italic mb-4">GİRİŞ YAP</h2>
            {searchParams.get("reset") && <div className="alert alert-success">Şifren değiştirildi, yeni şifrenle giriş yapabilirsin.</div>}
            {error && <div className="alert alert-danger">{error}</div>}
            <form onSubmit={handleSubmit}>
              <div className="mb-3">
                <label htmlFor="phone" className="form-label">Telefon</label>
                <input id="phone" type="tel" className="form-control" placeholder="05XXXXXXXXX" value={phone} onChange={e => setPhone(e.target.value)} />
              </div>
              <div className="mb-3">
                <label htmlFor="password" className="form-label">Şifre</label>
                <input id="password" type="password" className="form-control" value={password} onChange={e => setPassword(e.target.value)} />
              </div>
              <div className="text-end mb-3">
                <Link to="/forgot-password" className="small">Şifremi unuttum</Link>
              </div>
              <button type="submit" className="btn btn-secondary w-100" disabled={loading}>
                {loading ? "Giriş yapılıyor..." : "Giriş yap"}
              </button>
            </form>
            <p className="text-center mt-3 mb-0 small">
              Hesabın yok mu? <Link to="/register">Kayıt ol</Link>
            </p>
          </div>
        </div>
      </div>
    </div>
  );
}