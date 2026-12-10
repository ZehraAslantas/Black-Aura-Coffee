import { useParams } from "react-router";
function MenuPage() {
    const { id } = useParams();
    return (
        <h2>Menü: kategori {id}</h2>
    );
}
export default MenuPage;