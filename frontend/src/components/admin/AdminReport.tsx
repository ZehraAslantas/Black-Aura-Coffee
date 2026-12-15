import { useEffect, useState } from "react";
import type { DailyReport } from "../../types/Admin";
import { getDailyReport } from "../../services/api";

function todayString() {
  return new Date().toLocaleDateString("sv-SE");
}

export default function AdminReport() {
  const [date, setDate] = useState(todayString());
  const [report, setReport] = useState<DailyReport | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function loadReport() {
      setLoading(true);
      setError(null);
      try {
        setReport(await getDailyReport(date));
      } catch (err) {
        setError(err instanceof Error ? err.message : "Rapor yüklenemedi.");
      } finally {
        setLoading(false);
      }
    }
    loadReport();
  }, [date]);

  const sortedSales = [...(report?.productSales ?? [])].sort((a, b) => b.revenue - a.revenue);

  return (
    <>
      <div className="d-flex align-items-center gap-2 mb-4">
        <label htmlFor="reportDate" className="form-label mb-0">Tarih</label>
        <input id="reportDate" type="date" className="form-control" style={{ maxWidth: 200 }} value={date} max={todayString()} onChange={e => setDate(e.target.value)} />
      </div>

      {error && <div className="alert alert-danger">{error}</div>}
      {loading && <p className="text-center">Yükleniyor...</p>}

      {!loading && report && (
        <>
          <div className="row g-3 mb-4">
            <div className="col-12 col-md-4">
              <div className="card text-center h-100">
                <div className="card-body">
                  <div className="small text-secondary">Sipariş</div>
                  <div className="fs-2 fw-bold">{report.orderCount}</div>
                </div>
              </div>
            </div>
            <div className="col-12 col-md-4">
              <div className="card text-center h-100">
                <div className="card-body">
                  <div className="small text-secondary">İptal</div>
                  <div className="fs-2 fw-bold text-danger">{report.cancelledCount}</div>
                </div>
              </div>
            </div>
            <div className="col-12 col-md-4">
              <div className="card text-center h-100">
                <div className="card-body">
                  <div className="small text-secondary">Ciro</div>
                  <div className="fs-2 fw-bold text-success">{report.totalRevenue} ₺</div>
                </div>
              </div>
            </div>
          </div>

          {report.stockAlerts.length > 0 && (
            <div className="alert alert-warning">
              <strong>Stok azalıyor:</strong>{" "}
              {report.stockAlerts.map(a => `${a.productName} (${a.stockQuantity})`).join(", ")}
            </div>
          )}

          <h5 className="fw-bold mb-3">Ürün satışları</h5>
          {sortedSales.length === 0 ? (
            <p className="text-secondary">Bu tarihte satış yok.</p>
          ) : (
            <div className="table-responsive">
              <table className="table align-middle">
                <thead>
                  <tr>
                    <th>Ürün</th>
                    <th>Kategori</th>
                    <th className="text-end">Adet</th>
                    <th className="text-end">Tutar</th>
                  </tr>
                </thead>
                <tbody>
                  {sortedSales.map(s => (
                    <tr key={s.productName}>
                      <td className="fw-bold">{s.productName}</td>
                      <td>{s.categoryName}</td>
                      <td className="text-end">{s.quantity}</td>
                      <td className="text-end">{s.revenue} ₺</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </>
      )}
    </>
  );
}