import { useEffect, useState } from "react";

interface Product {
  id: number;
  name: string;
  price: number;
  category: string;
}
interface Category {
  id: number;
  name: string;
  description: string;
  imageUrl: string;
}

interface ProductCardProps {
  product: Product;
  onAdd: () => void;
}

function ProductCard({ product, onAdd }: ProductCardProps) {
  return (
    <div>
      <h3>{product.name}</h3>
      <p>{product.price} TL</p>
      <p>{product.category}</p>
      <button onClick={onAdd}>Sepete ekle</button>
    </div>
  );
}

const products: Product[] = [
  { id: 1, name: "Latte", price: 120, category: "Espresso Kahveler" },
  { id: 2, name: "Americano", price: 95, category: "Espresso Kahveler" },
  { id: 3, name: "San Sebastian", price: 180, category: "Tatlı & Çikolata" },
  { id: 4, name: "Cold Brew", price: 110, category: "Soğuk Kahveler" },
];

function App() {
  const [cartCount, setCartCount] = useState<number>(0);
  const [search, setSearch] = useState<string>("");
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function loadCategories() {
      try {
        const response = await fetch("https://localhost:7264/api/categories");
        if (!response.ok) {
          throw new Error();
        }
        const data: Category[] = await response.json();
        setCategories(data);
      } catch {
        setError("Kategoriler yüklenemedi.");
      } finally {
        setLoading(false);
      }
    }

    loadCategories();
  }, []);

  const filteredProducts = products.filter(p =>
    p.name.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <>
      <h1>Black Aura Coffee</h1>
      <h2>Kategoriler</h2>
      {loading && <p>Yükleniyor...</p>}
      {error && <p>{error}</p>}
      <ul>
        {categories.map(c => (
          <li key={c.id}>{c.name}</li>
        ))}
      </ul>
      {cartCount === 0 ? <p>Sepetin boş</p> : <p>Sepette {cartCount} ürün var</p>}
      {cartCount > 0 && <button onClick={() => setCartCount(0)}>Sepeti temizle</button>}

      <input
        type="text"
        placeholder="Ürün ara..."
        value={search}
        onChange={e => setSearch(e.target.value)}
      />
      {filteredProducts.length == 0 ? (<p>Aradığınz ürün bulunamadı</p>) : filteredProducts.map(p => (
        <ProductCard key={p.id} product={p} onAdd={() => setCartCount(cartCount + 1)} />
      ))}

    </>
  );
}

export default App;