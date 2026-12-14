import { useState } from "react";
import type { SubmitEvent } from "react";
import { Link } from "react-router";
import { forgotPassword } from "../services/api";

export default function ForgotPasswordPage() {
  const [email, setEmail] = useState("");
  const [message, setMessage] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  async function handleSubmit(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    setError(null);
    setMessage(null);
    setLoading(true);
    try {
      const response = await forgotPassword({ email });
      setMessage(response.message);
    } catch (err) {
      setError(err instanceof Error ? err.message : "İstek gönderilemedi.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="row justify-content-center">
      <div className="col-12 col-md-6 col-lg-4">
        <div className="card">
          <div className="card-body p-4">
            <h2 className="fs-4 fw-bold text-center fst-italic mb-3">ŞİFREMİ UNUTTUM</h2>
            <p className="small text-secondary text-center">Kayıtlı e-posta adresini yaz, sana şifre sıfırlama bağlantısı gönderelim.</p>
            {error && <div className="alert alert-danger">{error}</div>}
            {message && <div className="alert alert-success">{message}</div>}
            <form onSubmit={handleSubmit}>
              <div className="mb-3">
                <label htmlFor="email" className="form-label">E-posta</label>
                <input id="email" type="email" className="form-control" value={email} onChange={e => setEmail(e.target.value)} />
              </div>
              <button type="submit" className="btn btn-secondary w-100" disabled={loading}>
                {loading ? "Gönderiliyor..." : "Sıfırlama bağlantısı gönder"}
              </button>
            </form>
            <p className="text-center mt-3 mb-0 small">
              <Link to="/login">Giriş sayfasına dön</Link>
            </p>
          </div>
        </div>
      </div>
    </div>
  );
}