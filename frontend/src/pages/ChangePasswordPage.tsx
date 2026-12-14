import { useState } from "react";
import type { SubmitEvent } from "react";
import { Link, useNavigate, useSearchParams } from "react-router";
import { changePassword } from "../services/api";
import { useAuth } from "../context/AuthContext";

export default function ChangePasswordPage() {
  const { user } = useAuth();
  const [searchParams] = useSearchParams();
  const isFirstLogin = searchParams.get("first") === "1";
  const [currentPassword, setCurrentPassword] = useState("");
  const [newPassword, setNewPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState(false);
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  async function handleSubmit(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    setError(null);
    if (newPassword !== confirmPassword) {
      setError("Yeni şifreler eşleşmiyor.");
      return;
    }
    setLoading(true);
    try {
      await changePassword({ currentPassword, newPassword });
      if (isFirstLogin) {
        navigate("/");
        return;
      }
      setSuccess(true);
      setCurrentPassword("");
      setNewPassword("");
      setConfirmPassword("");
    } catch (err) {
      setError(err instanceof Error ? err.message : "Şifre değiştirilemedi.");
    } finally {
      setLoading(false);
    }
  }

  if (!user) {
    return (
      <div className="text-center">
        <p>Şifreni değiştirmek için giriş yapmalısın.</p>
        <Link to="/login" className="btn btn-secondary">Giriş yap</Link>
      </div>
    );
  }

  return (
    <div className="row justify-content-center">
      <div className="col-12 col-md-6 col-lg-4">
        <div className="card">
          <div className="card-body p-4">
            <h2 className="fs-4 fw-bold text-center fst-italic mb-4">ŞİFRE DEĞİŞTİR</h2>
            {isFirstLogin && <div className="alert alert-warning">İlk girişin, devam etmeden önce şifreni değiştirmelisin.</div>}
            {success && <div className="alert alert-success">Şifren değiştirildi.</div>}
            {error && <div className="alert alert-danger">{error}</div>}
            <form onSubmit={handleSubmit}>
              <div className="mb-3">
                <label htmlFor="currentPassword" className="form-label">Mevcut şifre</label>
                <input id="currentPassword" type="password" className="form-control" value={currentPassword} onChange={e => setCurrentPassword(e.target.value)} />
              </div>
              <div className="mb-3">
                <label htmlFor="newPassword" className="form-label">Yeni şifre</label>
                <input id="newPassword" type="password" className="form-control" value={newPassword} onChange={e => setNewPassword(e.target.value)} />
              </div>
              <div className="mb-3">
                <label htmlFor="confirmPassword" className="form-label">Yeni şifre (tekrar)</label>
                <input id="confirmPassword" type="password" className="form-control" value={confirmPassword} onChange={e => setConfirmPassword(e.target.value)} />
              </div>
              <button type="submit" className="btn btn-secondary w-100" disabled={loading}>
                {loading ? "Kaydediliyor..." : "Şifreyi değiştir"}
              </button>
            </form>
          </div>
        </div>
      </div>
    </div>
  );
}