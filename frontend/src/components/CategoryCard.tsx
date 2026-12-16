import { Link } from "react-router";
import type { Category } from "../types/Category";

interface CategoryCardProps {
  category: Category;
}

function CategoryCard({ category }: CategoryCardProps) {
  return (
    <div className="card">
      <img
        src={`/${category.imageUrl}`}
        className="card-img-top"
        style={{ aspectRatio: "21 / 9", objectFit: "cover" }}
        alt={category.name}
      />
      <div className="card-body">
        <h5 className="card-title">{category.name}</h5>
        <p className="card-text">{category.description}</p>
        <Link to={`/menu/${category.id}`} className="btn btn-secondary">
          Ürünleri gör
        </Link>
      </div>
    </div>
  );
}

export default CategoryCard;