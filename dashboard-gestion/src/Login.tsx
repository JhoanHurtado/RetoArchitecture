import React, { useState } from "react";
import type { FC } from "react";
import * as api from "./apiService";
import { Mail, Lock, Loader } from "lucide-react";

interface LoginProps {
  onLoginSuccess: (token: string) => void;
}

const Login: FC<LoginProps> = ({ onLoginSuccess }) => {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const response = await api.login(email, password);
      // --- VALIDACIÓN CLAVE ---
      // Nos aseguramos de que el token existe y no es una cadena vacía antes de proceder.
      if (response.data && response.data.token) {
        onLoginSuccess(response.data.token);
      } else {
        setError("La autenticación falló. No se recibió un token válido.");
      }
    } catch (err) {
      setError("Credenciales inválidas. Por favor, inténtalo de nuevo.");
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-gray-100 flex flex-col justify-center sm:py-12">
      <div className="relative py-3 sm:max-w-xl sm:mx-auto">
        <div className="absolute inset-0 bg-gradient-to-r from-blue-400 to-blue-600 shadow-lg transform -skew-y-6 sm:skew-y-0 sm:-rotate-6 sm:rounded-3xl"></div>
        <div className="relative px-4 py-10 bg-white shadow-lg sm:rounded-3xl sm:p-20">
          <div className="max-w-md mx-auto">
            <div>
              <h1 className="text-2xl font-semibold text-center">
                Plataforma IoT
              </h1>
              <p className="text-center text-gray-500 mt-1">
                Bienvenido de nuevo
              </p>
            </div>
            <div className="divide-y divide-gray-200">
              <form
                className="py-8 text-base leading-6 space-y-4 text-gray-700 sm:text-lg sm:leading-7"
                onSubmit={handleSubmit}
              >
                <div className="relative">
                  <Mail className="absolute left-3 top-3 h-6 w-6 text-gray-400" />
                  <input
                    autoComplete="off"
                    id="email"
                    name="email"
                    type="email"
                    value={email}
                    onChange={(e) => setEmail(e.target.value)}
                    className="peer placeholder-transparent h-10 w-full border-b-2 border-gray-300 text-gray-900 focus:outline-none focus:border-blue-600 pl-12"
                    placeholder="Email"
                    required
                  />
                  <label
                    htmlFor="email"
                    className="absolute left-12 -top-3.5 text-gray-600 text-sm transition-all peer-placeholder-shown:text-base peer-placeholder-shown:text-gray-400 peer-placeholder-shown:top-2 peer-focus:-top-3.5 peer-focus:text-gray-600 peer-focus:text-sm"
                  >
                    Correo Electrónico
                  </label>
                </div>
                <div className="relative">
                  <Lock className="absolute left-3 top-3 h-6 w-6 text-gray-400" />
                  <input
                    autoComplete="off"
                    id="password"
                    name="password"
                    type="password"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    className="peer placeholder-transparent h-10 w-full border-b-2 border-gray-300 text-gray-900 focus:outline-none focus:border-blue-600 pl-12"
                    placeholder="Contraseña"
                    required
                  />
                  <label
                    htmlFor="password"
                    className="absolute left-12 -top-3.5 text-gray-600 text-sm transition-all peer-placeholder-shown:text-base peer-placeholder-shown:text-gray-400 peer-placeholder-shown:top-2 peer-focus:-top-3.5 peer-focus:text-gray-600 peer-focus:text-sm"
                  >
                    Contraseña
                  </label>
                </div>
                {error && <p className="text-red-500 text-sm">{error}</p>}
                <div className="relative pt-4">
                  <button
                    type="submit"
                    disabled={loading}
                    className="bg-blue-600 text-white rounded-md px-2 py-2 w-full flex justify-center items-center hover:bg-blue-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-blue-500 disabled:bg-gray-400 transition-colors duration-300"
                  >
                    {loading ? (
                      <Loader className="animate-spin" />
                    ) : (
                      "Iniciar Sesión"
                    )}
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Login;
