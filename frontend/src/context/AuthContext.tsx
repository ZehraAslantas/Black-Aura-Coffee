import { createContext, useContext, useState, useEffect } from "react";
import type { ReactNode } from "react";
import type { LoginResponse, User } from "../types/Auth";

interface AuthContextValue {
  user: User | null;
  saveLogin: (response: LoginResponse) => void;
  logout: () => void;
}

const AuthContext = createContext<AuthContextValue | null>(null);

function clearStorage() {
  localStorage.removeItem("token");
  localStorage.removeItem("user");
  localStorage.removeItem("expiresAt");
}

function loadUser(): User | null {
  const json = localStorage.getItem("user");
  const expiresAt = localStorage.getItem("expiresAt");
  if (!json || !expiresAt || new Date(expiresAt) <= new Date()) {
    clearStorage();
    return null;
  }
  return JSON.parse(json) as User;
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(loadUser);

  function saveLogin(response: LoginResponse) {
    localStorage.setItem("token", response.token);
    localStorage.setItem("user", JSON.stringify(response.user));
    localStorage.setItem("expiresAt", response.expiresAt);
    setUser(response.user);
  }

  function logout() {
    clearStorage();
    setUser(null);
  }
  useEffect(() => {
    function handleExpired() {
      clearStorage();
      setUser(null);
    }
    window.addEventListener("auth-expired", handleExpired);
    return () => window.removeEventListener("auth-expired", handleExpired);
  }, []);

  return (
    <AuthContext.Provider value={{ user, saveLogin, logout }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth, AuthProvider içinde kullanılmalı.");
  }
  return context;
}