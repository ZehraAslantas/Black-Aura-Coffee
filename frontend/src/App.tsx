import { Routes, Route } from "react-router";
import Navbar from "./components/Navbar";
import InfoPanel from "./components/InfoPanel";
import Footer from "./components/Footer";
import HomePage from "./pages/HomePage";
import MenuPage from "./pages/MenuPage";

function App() {
  return (
    <>
      <Navbar />
      <InfoPanel />
      <main className="container my-5">
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/menu/:id" element={<MenuPage />} />
        </Routes>
      </main>
      <Footer />
    </>
  );
}

export default App;