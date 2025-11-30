import React, { useState } from 'react';
import Dashboard from './Dashboard';
import Login from './Login';

const App = () => {
  const [token, setToken] = useState<string | null>(localStorage.getItem('jwt_token'));

  const handleLoginSuccess = (newToken: string) => {
    localStorage.setItem('jwt_token', newToken);
    setToken(newToken);
  };

  const handleLogout = () => {
    localStorage.removeItem('jwt_token');
    setToken(null);
  };

  // Si no hay token, muestra la página de Login.
  // Si hay token, muestra el Dashboard y le pasa la función de logout.
  if (!token) {
    return <Login onLoginSuccess={handleLoginSuccess} />;
  }

  return <Dashboard onLogout={handleLogout} />;
};

export default App;
