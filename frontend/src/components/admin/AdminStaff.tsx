import { useEffect, useState } from "react";
import type { SubmitEvent } from "react";
import type { Staff } from "../../types/Admin";
import { getStaff, createStaff, activateStaff, deactivateStaff, resetStaffPassword } from "../../services/api";

const emptyForm = { firstName: "", lastName: "", email: "", phone: "", password: "" };

export default function AdminStaff() {
  const [staff, setStaff] = useState<Staff[]>([]);
  const [form, setForm] = useState(emptyForm);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [message, setMessage] = useState<string | null>(null);

  async function loadStaff() {
    try {
      setStaff(await getStaff());
    } catch (err) {
      setError(err instanceof Error ? err.message : "Personel listesi yüklenemedi.");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    loadStaff();
  }, []);

  function updateForm(field: keyof typeof emptyForm, value: string) {
    setForm({ ...form, [field]: value });
  }

  async function run(action: () => Promise<unknown>, successMessage: string) {
    setError(null);
    setMessage(null);
    try {
      await action();
      setMessage(successMessage);
      await loadStaff();
      return true;
    } catch (err) {
      setError(err instanceof Error ? err.message : "İşlem başarısız.");
      return false;
    }
  }

  async function handleCreate(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    setSaving(true);
    const ok = await run(() => createStaff(form), `${form.firstName} için kasa hesabı açıldı. İlk girişte şifresini değiştirmesi istenecek.`);
    if (ok) setForm(emptyForm);
    setSaving(false);
  }

  function handleResetPassword(person: Staff) {
    const newPassword = window.prompt(`${person.firstName} ${person.lastName} için yeni geçici şifre:`);
    if (!newPassword) return;
    run(() => resetStaffPassword(person.id, newPassword), `${person.firstName} kişisinin şifresi sıfırlandı.`);
  }

  if (loading) return <p className="text-center">Yükleniyor...</p>;

  return (
    <>
      {error && <div className="alert alert-danger">{error}</div>}
      {message && <div className="alert alert-success">{message}</div>}

      <div className="card mb-4">
        <div className="card-header fw-bold">Yeni kasa hesabı</div>
        <div className="card-body">
          <form onSubmit={handleCreate}>
            <div className="row g-2">
              <div className="col-12 col-md-6">
                <input type="text" className="form-control" placeholder="Ad" value={form.firstName} onChange={e => updateForm("firstName", e.target.value)} />
              </div>
              <div className="col-12 col-md-6">
                <input type="text" className="form-control" placeholder="Soyad" value={form.lastName} onChange={e => updateForm("lastName", e.target.value)} />
              </div>
              <div className="col-12 col-md-6">
                <input type="email" className="form-control" placeholder="E-posta" value={form.email} onChange={e => updateForm("email", e.target.value)} />
              </div>
              <div className="col-12 col-md-6">
                <input type="tel" className="form-control" placeholder="Telefon (05XXXXXXXXX)" value={form.phone} onChange={e => updateForm("phone", e.target.value)} />
              </div>
              <div className="col-12 col-md-6">
                <input type="text" className="form-control" placeholder="Geçici şifre" value={form.password} onChange={e => updateForm("password", e.target.value)} />
              </div>
              <div className="col-12 col-md-6">
                <button type="submit" className="btn btn-secondary w-100" disabled={saving}>
                  {saving ? "Açılıyor..." : "Hesap aç"}
                </button>
              </div>
            </div>
          </form>
        </div>
      </div>

      <div className="table-responsive">
        <table className="table align-middle" style={{ minWidth: 700 }}>
          <thead>
            <tr>
              <th>Ad Soyad</th>
              <th>Telefon</th>
              <th>E-posta</th>
              <th>Durum</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {staff.map(person => (
              <tr key={person.id}>
                <td className="fw-bold">{person.firstName} {person.lastName}</td>
                <td>{person.phone}</td>
                <td className="small">{person.email}</td>
                <td>
                  <span className={`badge ${person.isActive ? "text-bg-success" : "text-bg-secondary"}`}>
                    {person.isActive ? "Aktif" : "Pasif"}
                  </span>
                </td>
                <td className="text-end">
                  <div className="d-flex gap-2 justify-content-end">
                    <button type="button" className="btn btn-outline-secondary btn-sm" onClick={() => handleResetPassword(person)}>Şifre sıfırla</button>
                    {person.isActive ? (
                      <button type="button" className="btn btn-outline-danger btn-sm" onClick={() => run(() => deactivateStaff(person.id), `${person.firstName} pasif yapıldı.`)}>Pasif yap</button>
                    ) : (
                      <button type="button" className="btn btn-outline-success btn-sm" onClick={() => run(() => activateStaff(person.id), `${person.firstName} aktif yapıldı.`)}>Aktif yap</button>
                    )}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </>
  );
}