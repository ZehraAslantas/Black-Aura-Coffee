import { Routes, Route } from "react-router";
import Navbar from "./components/Navbar";
import InfoPanel from "./components/InfoPanel";
import Footer from "./components/Footer";
import HomePage from "./pages/HomePage";
import MenuPage from "./pages/MenuPage";
import LoginPage from "./pages/LoginPage";
import RegisterPage from "./pages/RegisterPage";
import CartPage from "./pages/CartPage";
import PaymentResultPage from "./pages/PaymentResultPage";

function App() {
  return (
    <>
      <Navbar />
      <InfoPanel />
      <main className="container my-5">
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/menu/:id" element={<MenuPage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage/>} />
          <Route path="/cart" element={<CartPage />} />
          <Route path="/payment/result" element={<PaymentResultPage />} />
        </Routes>
      </main>
      <Footer />
    </>
  );
}

export default App;