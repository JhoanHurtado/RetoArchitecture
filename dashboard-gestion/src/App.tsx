import { useState } from 'react';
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

  if (!token) {
    return <Login onLoginSuccess={handleLoginSuccess} />;
  }

  return <Dashboard onLogout={handleLogout} />;
};

export default App;
