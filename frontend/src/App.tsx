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
import OrdersPage from "./pages/OrdersPage";
import OrderNotifications from "./components/OrderNotifications";

function App() {
  return (
    <>
      <Navbar />
      <InfoPanel />
      <OrderNotifications />
      <main className="container my-5">
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/menu/:id" element={<MenuPage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route path="/cart" element={<CartPage />} />
          <Route path="/payment/result" element={<PaymentResultPage />} />
          <Route path="/orders" element={<OrdersPage />} />
        </Routes>
      </main>
      <Footer />
    </>
  );
}

export default App;