import React, { useState, useEffect } from 'react';
import type { FC } from 'react';
import { LayoutDashboard, Users, Truck, Menu, BarChart3, Database, LogOut, Shield, Settings, GanttChartSquare } from 'lucide-react';
import type { LucideProps } from 'lucide-react';
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer } from 'recharts';
import * as api from './apiService';
import type { BusinessMetrics, TelemetryPoint } from './apiService';
import Propietarios from './components/Propietarios';
import { ErrorMessage, LoadingSpinner } from './components/Shared';
import Autoridades from './components/Autoridades';
import Vehiculos from './components/Vehiculos';
import Usuarios from './components/Usuarios';
import Dispositivos from './components/Dispositivos';
import Reglas from './components/Reglas';



// --- Componentes Reutilizables ---
interface MetricCardProps {
  title: string;
  value: string | number;
  unit?: string;
  icon: React.ComponentType<LucideProps>;
  color: string;
}

const MetricCard: FC<MetricCardProps> = ({ title, value, unit, icon: Icon, color }) => (
    <div className="p-5 bg-white rounded-xl shadow-md flex items-center justify-between transition duration-300 hover:shadow-lg border border-gray-100">
      <div className="flex-grow">
        <p className="text-sm font-medium text-gray-500">{title}</p>
        <div className="flex items-baseline">
          <p className="text-3xl font-extrabold text-gray-900 mt-1">{value}</p>
          {unit && <p className="text-lg font-semibold text-gray-600 ml-1">{unit}</p>}
        </div>
      </div>
      <div className={`p-3 rounded-full ${color}`}>
        <Icon className="w-6 h-6" />
      </div>
    </div>
);

// --- Vistas Principales ---

const DashboardView = () => {
    const [metrics, setMetrics] = useState<BusinessMetrics | null>(null);
    const [telemetry, setTelemetry] = useState<TelemetryPoint[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchData = async () => {
            try {
                setLoading(true);
                const metricsPromise = api.getBusinessMetrics();
                const telemetryPromise = api.getTelemetryHistory('DEVICE-001', Date.now() - 86400000, Date.now());
                
                const [metricsRes, telemetryRes] = await Promise.all([metricsPromise, telemetryPromise]);
                
                setMetrics(metricsRes);
                setTelemetry(telemetryRes.data);
                setError(null);
            } catch (err) {
                if (err instanceof Error) {
                    setError(err.message);
                } else {
                    setError("Ocurrió un error desconocido.");
                }
            } finally {
                setLoading(false);
            }
        };
        fetchData();
    }, []);

    if (loading) return <LoadingSpinner />;
    if (error) return <ErrorMessage message={error} />;

    return metrics && (
        <div className="space-y-6">
            <h2 className="text-3xl font-bold text-gray-800">Métricas de Negocio y Data Lake</h2>
            <p className="text-gray-500">Métricas clave del sistema (simuladas desde Prometheus) y telemetría histórica del Data Lake.</p>
            
            <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                <MetricCard title="Carga del Sistema" value={metrics.systemLoad} unit="%" icon={BarChart3} color="bg-red-100 text-red-700" />
                <MetricCard title="Dispositivos Activos" value={metrics.activeDevices.toLocaleString()} icon={Truck} color="bg-blue-100 text-blue-700" />
                <MetricCard title="Tasa de Eventos (Kafka)" value={metrics.eventRate} unit="k/s" icon={Database} color="bg-green-100 text-green-700" />
            </div>
            
            <div className="mt-8 p-6 bg-white rounded-xl shadow-lg border border-gray-100">
                <h3 className="text-xl font-semibold mb-4 text-gray-700">Historial de Telemetría (Últimas 24h para DEVICE-001)</h3>
                <div style={{ width: '100%', height: 300 }}>
                    <ResponsiveContainer>
                        <LineChart data={telemetry} margin={{ top: 5, right: 30, left: 20, bottom: 5 }}>
                            <CartesianGrid strokeDasharray="3 3" />
                            <XAxis dataKey="timestamp" tickFormatter={(ts) => new Date(ts).toLocaleTimeString()} />
                            <YAxis />
                            <Tooltip labelFormatter={(ts) => new Date(ts).toLocaleString()} />
                            <Legend />
                            <Line type="monotone" dataKey="value" stroke="#8884d8" activeDot={{ r: 8 }} name="Velocidad (km/h)" />
                        </LineChart>
                    </ResponsiveContainer>
                </div>
            </div>
        </div>
    );
};

// --- Componente Principal de la App ---
const NAV_ITEMS = [
  { id: 'dashboard', name: 'Dashboard & Métricas', icon: LayoutDashboard },
  { id: 'propietarios', name: 'Propietarios', icon: Users }, // Este ya es funcional
  { id: 'vehiculos', name: 'Vehículos', icon: Truck },
  { id: 'dispositivos', name: 'Dispositivos', icon: Settings },
  { id: 'reglas', name: 'Reglas', icon: GanttChartSquare },
  { id: 'autoridades', name: 'Autoridades', icon: Shield },
  { id: 'usuarios', name: 'Usuarios y Roles', icon: Users },
];

interface SidebarProps {
  isSidebarOpen: boolean;
  activeTab: string;
  setActiveTab: (id: string) => void;
  setIsSidebarOpen: (isOpen: boolean) => void;
  onLogout: () => void;
}

const Sidebar: FC<SidebarProps> = ({ isSidebarOpen, activeTab, setActiveTab, setIsSidebarOpen, onLogout }) => (
  <div className={`fixed inset-y-0 left-0 transform ${isSidebarOpen ? 'translate-x-0' : '-translate-x-full'} lg:relative lg:translate-x-0 transition duration-200 ease-in-out w-64 bg-gray-900 p-6 z-30 flex flex-col shadow-2xl`}>
    <div className="text-white text-2xl font-bold mb-8">Plataforma IoT</div>
    <nav className="flex-grow">
      {NAV_ITEMS.map((item) => (
        <button
          key={item.id}
          onClick={() => { setActiveTab(item.id); setIsSidebarOpen(false); }}
          className={`flex items-center w-full py-3 px-4 my-1 rounded-xl text-left transition duration-150 ease-in-out ${activeTab === item.id ? 'bg-blue-600 text-white shadow-lg' : 'text-gray-300 hover:bg-gray-700 hover:text-white'}`}
        >
          <item.icon className="w-5 h-5 mr-3" />
          <span className="font-semibold">{item.name}</span>
        </button>
      ))}
    </nav>
    <div className="mt-auto pt-6 border-t border-gray-700">
        <button
          onClick={onLogout}
          className="flex items-center w-full py-3 px-4 rounded-xl text-left transition duration-150 ease-in-out text-gray-300 hover:bg-red-800 hover:text-white"
        >
          <LogOut className="w-5 h-5 mr-3" />
          <span className="font-semibold">Cerrar Sesión</span>
        </button>
    </div>
  </div>
);

interface HeaderProps {
  setIsSidebarOpen: (isOpen: boolean) => void;
}

const Header: FC<HeaderProps> = ({ setIsSidebarOpen }) => (
  <header className="flex justify-between items-center p-4 bg-white shadow-md lg:hidden z-20">
    <button onClick={() => setIsSidebarOpen(true)} className="text-gray-600 hover:text-gray-800 p-2 rounded-md bg-gray-50">
      <Menu className="w-6 h-6" />
    </button>
    <h1 className="text-xl font-semibold text-gray-800">Dashboard</h1>
    <div className="w-6 h-6"></div>
  </header>
);

interface DashboardProps {
  onLogout: () => void;
}

const Dashboard: FC<DashboardProps> = ({ onLogout }) => {
  const [activeTab, setActiveTab] = useState('dashboard');
  const [isSidebarOpen, setIsSidebarOpen] = useState(false);

  const renderContent = () => {
    switch (activeTab) {
      case 'dashboard': return <DashboardView />;
      case 'vehiculos': return <Vehiculos />; // Corregido
      case 'usuarios': return <Usuarios />; // Corregido
      case 'propietarios': return <Propietarios />;
      case 'autoridades': return <Autoridades />;
      case 'dispositivos': return <Dispositivos />; // Corregido
      case 'reglas': return <Reglas />; // Corregido
      default: return <DashboardView />;
    }
  };

  return (
    <div className="min-h-screen bg-gray-50 flex">
      <Sidebar 
        isSidebarOpen={isSidebarOpen} 
        activeTab={activeTab} 
        setActiveTab={setActiveTab} 
        setIsSidebarOpen={setIsSidebarOpen} 
        onLogout={onLogout}
      />
      {isSidebarOpen && <div className="fixed inset-0 bg-black bg-opacity-50 z-20 lg:hidden" onClick={() => setIsSidebarOpen(false)}></div>}
      <div className="flex-1 flex flex-col overflow-hidden">
        <Header setIsSidebarOpen={setIsSidebarOpen} />
        <main className="flex-1 overflow-x-hidden overflow-y-auto p-4 md:p-8">
          {renderContent()}
        </main>
      </div>
    </div>
  );
};

export default Dashboard;
