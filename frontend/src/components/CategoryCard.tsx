import { Link } from "react-router";
import type { Category } from "../types/Category";

interface CategoryCardProps {
  category: Category;
  wide?: boolean;
}

function CategoryCard({ category, wide = false }: CategoryCardProps) {
  return (
    <Link to={`/menu/${category.id}`} className="category-tile" style={{ aspectRatio: wide ? "21 / 9" : "16 / 9" }}>
      <img src={`/${category.imageUrl}`} alt={category.name} />
      <div className="category-tile-overlay">
        <h3 className="fs-4 fw-bold mb-1">{category.name}</h3>
        <p className="category-tile-desc mb-2">{category.description}</p>
        <span className="aura-link">
          Ürünleri gör <i className="bi bi-arrow-right"></i>
        </span>
      </div>
    </Link>
  );
}

export default CategoryCard;