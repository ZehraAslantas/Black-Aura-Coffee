import { useState } from "react";
import type { SubmitEvent } from "react";
import { Link, useNavigate, useSearchParams } from "react-router";
import { resetPassword } from "../services/api";

export default function ResetPasswordPage() {
  const [searchParams] = useSearchParams();
  const token = searchParams.get("token");
  const [newPassword, setNewPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  async function handleSubmit(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    setError(null);
    if (!token) {
      setError("Sıfırlama bağlantısı geçersiz.");
      return;
    }
    if (newPassword !== confirmPassword) {
      setError("Şifreler eşleşmiyor.");
      return;
    }
    setLoading(true);
    try {
      await resetPassword({ token, newPassword });
      navigate("/login?reset=1");
    } catch (err) {
      setError(err instanceof Error ? err.message : "Şifre sıfırlanamadı.");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="row justify-content-center">
      <div className="col-12 col-md-6 col-lg-4">
        <div className="card">
          <div className="card-body p-4">
            <h2 className="fs-4 fw-bold text-center fst-italic mb-4">YENİ ŞİFRE</h2>
            {!token && <div className="alert alert-danger">Sıfırlama bağlantısı geçersiz.</div>}
            {error && <div className="alert alert-danger">{error}</div>}
            <form onSubmit={handleSubmit}>
              <div className="mb-3">
                <label htmlFor="newPassword" className="form-label">Yeni şifre</label>
                <input id="newPassword" type="password" className="form-control" value={newPassword} onChange={e => setNewPassword(e.target.value)} />
              </div>
              <div className="mb-3">
                <label htmlFor="confirmPassword" className="form-label">Yeni şifre (tekrar)</label>
                <input id="confirmPassword" type="password" className="form-control" value={confirmPassword} onChange={e => setConfirmPassword(e.target.value)} />
              </div>
              <button type="submit" className="btn btn-secondary w-100" disabled={loading || !token}>
                {loading ? "Kaydediliyor..." : "Şifreyi değiştir"}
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