import { useState } from "react";
import type { Product } from "./types/Product";
import HomePage from "./pages/HomePage";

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
  


  const filteredProducts = products.filter(p =>
    p.name.toLowerCase().includes(search.toLowerCase())
  );

  return (
    <>
      <h1>Black Aura Coffee</h1>
      <HomePage />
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