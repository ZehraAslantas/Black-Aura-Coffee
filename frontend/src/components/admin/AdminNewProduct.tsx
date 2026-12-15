import { useEffect, useState } from "react";
import type { SubmitEvent } from "react";
import type { Category } from "../../types/Category";
import type { ProductOption } from "../../types/Product";
import { createProduct, getCategories, getProducts } from "../../services/api";

interface AdminNewProductProps {
  onCreated: (productName: string) => void;
}

interface SizeInput {
  name: string;
  price: string;
}

export default function AdminNewProduct({ onCreated }: AdminNewProductProps) {
  const [categories, setCategories] = useState<Category[]>([]);
  const [options, setOptions] = useState<ProductOption[]>([]);
  const [name, setName] = useState("");
  const [description, setDescription] = useState("");
  const [imageUrl, setImageUrl] = useState("");
  const [categoryId, setCategoryId] = useState(0);
  const [trackStock, setTrackStock] = useState(false);
  const [stockQuantity, setStockQuantity] = useState("");
  const [sizes, setSizes] = useState<SizeInput[]>([{ name: "Standart", price: "" }]);
  const [optionIds, setOptionIds] = useState<number[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    async function loadData() {
      try {
        const categoryList = await getCategories();
        setCategories(categoryList);
        const productLists = await Promise.all(categoryList.map(c => getProducts(c.id)));
        const allOptions = productLists.flat().flatMap(p => p.options);
        setOptions([...new Map(allOptions.map(o => [o.id, o])).values()]);
      } catch {
        setError("Kategoriler yüklenemedi.");
      }
    }
    loadData();
  }, []);

  function updateSize(index: number, field: keyof SizeInput, value: string) {
    setSizes(sizes.map((s, i) => (i === index ? { ...s, [field]: value } : s)));
  }

  function addSize() {
    setSizes([...sizes, { name: "", price: "" }]);
  }

  function removeSize(index: number) {
    setSizes(sizes.filter((_, i) => i !== index));
  }

  function toggleOption(id: number) {
    setOptionIds(optionIds.includes(id) ? optionIds.filter(x => x !== id) : [...optionIds, id]);
  }

  async function handleSubmit(e: SubmitEvent<HTMLFormElement>) {
    e.preventDefault();
    setError(null);
    setSaving(true);
    try {
      await createProduct({
        name: name.trim(),
        description: description.trim(),
        imageUrl: imageUrl.trim(),
        categoryId,
        stockQuantity: trackStock ? Number(stockQuantity) : null,
        sizes: sizes.map(s => ({ name: s.name.trim(), price: Number(s.price) })),
        optionIds,
      });
      onCreated(name.trim());
    } catch (err) {
      setError(err instanceof Error ? err.message : "Ürün eklenemedi.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="row justify-content-center">
      <div className="col-12 col-lg-8">
        {error && <div className="alert alert-danger">{error}</div>}
        <form onSubmit={handleSubmit}>
          <div className="row g-3">
            <div className="col-12 col-md-6">
              <label htmlFor="name" className="form-label">Ürün adı</label>
              <input id="name" type="text" className="form-control" value={name} onChange={e => setName(e.target.value)} />
            </div>
            <div className="col-12 col-md-6">
              <label htmlFor="category" className="form-label">Kategori</label>
              <select id="category" className="form-select" value={categoryId} onChange={e => setCategoryId(Number(e.target.value))}>
                <option value={0}>Seçiniz</option>
                {categories.map(c => (
                  <option key={c.id} value={c.id}>{c.name}</option>
                ))}
              </select>
            </div>
            <div className="col-12">
              <label htmlFor="description" className="form-label">Açıklama</label>
              <textarea id="description" className="form-control" rows={2} value={description} onChange={e => setDescription(e.target.value)} />
            </div>
            <div className="col-12">
              <label htmlFor="imageUrl" className="form-label">Resim yolu</label>
              <input id="imageUrl" type="text" className="form-control" placeholder="resim/tatlilar/ornek.jpg" value={imageUrl} onChange={e => setImageUrl(e.target.value)} />
              <div className="form-text">public klasöründeki dosyanın yolu (başında / olmadan).</div>
            </div>

            <div className="col-12">
              <label className="form-label">Boylar ve fiyatlar (en fazla 3)</label>
              {sizes.map((s, index) => (
                <div key={index} className="input-group mb-2">
                  <input type="text" className="form-control" placeholder="Boy (Küçük, Orta...)" value={s.name} onChange={e => updateSize(index, "name", e.target.value)} />
                  <input type="number" className="form-control" placeholder="Fiyat" value={s.price} onChange={e => updateSize(index, "price", e.target.value)} />
                  <span className="input-group-text">₺</span>
                  {sizes.length > 1 && (
                    <button type="button" className="btn btn-outline-danger" onClick={() => removeSize(index)}>Sil</button>
                  )}
                </div>
              ))}
              {sizes.length < 3 && (
                <button type="button" className="btn btn-outline-secondary btn-sm" onClick={addSize}>+ Boy ekle</button>
              )}
            </div>

            <div className="col-12">
              <div className="form-check form-switch">
                <input id="trackStock" className="form-check-input" type="checkbox" role="switch" checked={trackStock} onChange={e => setTrackStock(e.target.checked)} />
                <label htmlFor="trackStock" className="form-check-label">Stok takip edilsin (tatlı ve paket ürünler için)</label>
              </div>
              {trackStock && (
                <input type="number" className="form-control mt-2" style={{ maxWidth: 200 }} placeholder="Stok adedi" value={stockQuantity} onChange={e => setStockQuantity(e.target.value)} />
              )}
            </div>

            {options.length > 0 && (
              <div className="col-12">
                <label className="form-label">Seçenekler</label>
                {options.map(o => (
                  <div key={o.id} className="form-check">
                    <input id={`newOption-${o.id}`} className="form-check-input" type="checkbox" checked={optionIds.includes(o.id)} onChange={() => toggleOption(o.id)} />
                    <label htmlFor={`newOption-${o.id}`} className="form-check-label">{o.name} (+{o.price} ₺)</label>
                  </div>
                ))}
              </div>
            )}

            <div className="col-12">
              <button type="submit" className="btn btn-secondary w-100" disabled={saving}>
                {saving ? "Kaydediliyor..." : "Ürünü ekle"}
              </button>
            </div>
          </div>
        </form>
      </div>
    </div>
  );
}