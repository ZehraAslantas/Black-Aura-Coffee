import { useState } from "react";
import AdminProducts from "../components/admin/AdminProducts";
import AdminNewProduct from "../components/admin/AdminNewProduct";
import AdminStaff from "../components/admin/AdminStaff";
import AdminReport from "../components/admin/AdminReport";

const tabs = [
    { key: "products", label: "Ürünler" },
    { key: "newProduct", label: "Yeni ürün" },
    { key: "staff", label: "Personel" },
    { key: "report", label: "Günlük rapor" },
];

export default function AdminPage() {
    const [activeTab, setActiveTab] = useState("products");
    const [notice, setNotice] = useState<string | null>(null);

    function handleProductCreated(productName: string) {
        setNotice(`${productName} eklendi.`);
        setActiveTab("products");
    }
    return (
        <>
            <h2 className="fs-3 fw-bold text-center fst-italic mb-4">YÖNETİCİ PANELİ</h2>
            <ul className="nav nav-tabs mb-4">
                {tabs.map(tab => (
                    <li key={tab.key} className="nav-item">
                        <button type="button" className={`nav-link ${activeTab === tab.key ? "active" : ""}`} onClick={() => { setActiveTab(tab.key); setNotice(null); }}>
                            {tab.label}
                        </button>
                    </li>
                ))}
            </ul>
            {notice && <div className="alert alert-success">{notice}</div>}
            {activeTab === "products" && <AdminProducts />}
            {activeTab === "newProduct" && <AdminNewProduct onCreated={handleProductCreated} />}
            {activeTab === "staff" && <AdminStaff />}
            {activeTab === "report" && <AdminReport />}
        </>
    );
}