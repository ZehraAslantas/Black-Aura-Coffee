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
import ForgotPasswordPage from "./pages/ForgotPasswordPage";
import ResetPasswordPage from "./pages/ResetPasswordPage";
import ChangePasswordPage from "./pages/ChangePasswordPage";
import CashierPage from "./pages/CashierPage";
import AdminPage from "./pages/AdminPage";
import ProtectedRoute from "./components/ProtectedRoute";
import AssistantPage from "./pages/AssistantPage";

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
          <Route path="/cart" element={<ProtectedRoute roles={["Musteri"]}><CartPage /></ProtectedRoute>} />
          <Route path="/orders" element={<ProtectedRoute roles={["Musteri"]}><OrdersPage /></ProtectedRoute>} />
          <Route path="/payment/result" element={<ProtectedRoute roles={["Musteri"]}><PaymentResultPage /></ProtectedRoute>} />
          <Route path="/change-password" element={<ProtectedRoute><ChangePasswordPage /></ProtectedRoute>} />
          <Route path="/cashier" element={<ProtectedRoute roles={["Kasa", "Yonetici"]}><CashierPage /></ProtectedRoute>} />
          <Route path="/admin" element={<ProtectedRoute roles={["Yonetici"]}><AdminPage /></ProtectedRoute>} />
          <Route path="/forgot-password" element={<ForgotPasswordPage />} />
          <Route path="/reset-password" element={<ResetPasswordPage />} />
          <Route path="/assistant" element={<ProtectedRoute roles={["Musteri"]}><AssistantPage /></ProtectedRoute>} />
        </Routes>
      </main>
      <Footer />
    </>
  );
}

export default App;