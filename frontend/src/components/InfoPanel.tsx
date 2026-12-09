function InfoPanel() {
    return (
        <div className="offcanvas offcanvas-start text-bg-dark" tabIndex={-1} id="bilgiPaneli" aria-labelledby="bilgiPaneliBaslik">
            <div className="offcanvas-header">
                <h5 className="offcanvas-title" id="bilgiPaneliBaslik">☕ BLACK AURA COFFEE</h5>
                <button type="button" className="btn-close btn-close-white" data-bs-dismiss="offcanvas" aria-label="Close"></button>
            </div>
            <div className="offcanvas-body">
                <p className="small text-secondary mt-4">
                    Bu site bir portfolyo projesidir, gerçek bir işletme değildir.
                </p>
                <img src="/resim/cekirdekkahve.jpg" className="img-fluid rounded mb-4" alt="Kahve çekirdekleri" />

                <h6 className="fw-bold border-bottom pb-2">Hakkımızda</h6>
                <p>Black Aura Coffee, kahve ve tatlı siparişini baştan sona dijital hale getiren hayali bir kafe markasıdır. Menüden seç, öde, kahven hazır olunca bildirim al.</p>

            </div>
        </div>
    );
}
export default InfoPanel;