import axios from 'axios';
import type { AxiosResponse } from 'axios';

// --- CONFIGURACIÓN DE LA API ---
// Usamos la URL de tu API de .NET.
// Incluimos el prefijo de la versión para simplificar las llamadas a los endpoints.
const API_BASE_URL = 'http://localhost:5297/management/v1'; // URL base de la API

const apiClient = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  }
});

// Interceptor para añadir dinámicamente el token a cada petición
apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem('jwt_token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// --- Definición de Tipos (Interfaces) ---
// Corresponden a los DTOs del backend
export interface TelemetryPoint {
  timestamp: number;
  value: number;
  metricName: string;
  unit: string;
}

export interface Anomaly {
  anomalyId: string;
  deviceId: string;
  metric: string;
  detectedAt: number;
  severity: string;
  status: string;
}

export interface Vehicle {
  vehiculoId: number;
  propietarioId: number;
  placa: string;
  tipo: string;
  ultimoEstado: object;
}

export interface User {
  usuarioId: string;
  email: string;
  nombreRol: string;
  nombrePropietario: string | null;
  activo: boolean;
}

export interface Propietario {
  propietarioId: number;
  nombre: string;
  telefono: string;
  email: string;
}

export interface Autoridad {
  autoridadId: number;
  nombre: string;
  tipo: string;
  contactoPrincipal: string;
}

export interface Dispositivo {
  deviceId: string;
  vehiculoId: number;
  tipoDispositivo: string;
  fechaInstalacion: string;
  activo: boolean;
}

export interface Regla {
  reglaId: number;
  vehiculoId: number;
  nombreRegla: string;
  tipoEvento: string;
  condicion: object; // JSON
  acciones: object[]; // JSON Array
  activa: boolean;
}

export interface BusinessMetrics {
    systemLoad: number;
    activeDevices: number;
    eventRate: string;
}

// --- Endpoint de Autenticación ---
export const login = (email: string, password: string): Promise<AxiosResponse<{ token: string }>> => {
  // Creamos una instancia separada para el login que NO usa el interceptor de token
  const authClient = axios.create({ baseURL: 'http://localhost:5297' }); // La URL base para el login no tiene el prefijo /management/v1
  return authClient.post('/auth/login', { email, password }); // Corregido según tu uso previo.
};


// --- Endpoints de Analíticas (Data Lake) ---
export const getTelemetryHistory = (deviceId: string, startTime: number, endTime: number): Promise<AxiosResponse<TelemetryPoint[]>> => {
  return apiClient.get('/analytics/telemetry/history', {
    params: { deviceId, startTime, endTime }
  });
};

export const getAnomalies = (deviceId: string): Promise<AxiosResponse<Anomaly[]>> => {
    return apiClient.get('/analytics/anomalies/list', { params: { deviceId } });
};

// --- Endpoints de Vehículos (OLTP) ---
export const getVehicles = (): Promise<AxiosResponse<Vehicle[]>> => apiClient.get('/vehiculos'); // La API usa /vehiculos

// --- Endpoints de Usuarios y Roles (OLTP) ---
export const getUsers = (): Promise<AxiosResponse<User[]>> => apiClient.get('/users'); // La API usa /users
export const getRoles = () => apiClient.get('/roles');
export const createUser = (data: Omit<User, 'usuarioId' | 'nombreRol' | 'nombrePropietario' | 'activo'> & { password?: string, rolId: number, propietarioId?: number }): Promise<AxiosResponse<User>> => apiClient.post('/users', data);
export const updateUser = (id: string, data: Omit<User, 'usuarioId' | 'nombreRol' | 'nombrePropietario'> & { rolId: number, propietarioId?: number }): Promise<AxiosResponse> => apiClient.put(`/users/${id}`, data);
export const deleteUser = (id: string): Promise<AxiosResponse> => apiClient.delete(`/users/${id}`);

// --- Endpoints de Propietarios (NUEVO) ---
export const getPropietarios = (): Promise<AxiosResponse<Propietario[]>> => apiClient.get('/propietarios');
export const createPropietario = (data: Omit<Propietario, 'propietarioId'>): Promise<AxiosResponse<Propietario>> => apiClient.post('/propietarios', data);
export const updatePropietario = (id: number, data: Omit<Propietario, 'propietarioId'>): Promise<AxiosResponse> => apiClient.put(`/propietarios/${id}`, data);
export const deletePropietario = (id: number): Promise<AxiosResponse> => apiClient.delete(`/propietarios/${id}`);

// --- Endpoints de Autoridades (NUEVO) ---
export const getAutoridades = (): Promise<AxiosResponse<Autoridad[]>> => apiClient.get('/autoridades');
export const createAutoridad = (data: Omit<Autoridad, 'autoridadId'>): Promise<AxiosResponse<Autoridad>> => apiClient.post('/autoridades', data);
export const updateAutoridad = (id: number, data: Omit<Autoridad, 'autoridadId'>): Promise<AxiosResponse> => apiClient.put(`/autoridades/${id}`, data);
export const deleteAutoridad = (id: number): Promise<AxiosResponse> => apiClient.delete(`/autoridades/${id}`);

// --- Endpoints de Dispositivos (NUEVO) ---
export const getDispositivos = (): Promise<AxiosResponse<Dispositivo[]>> => apiClient.get('/devices'); // La API usa /devices
export const createDispositivo = (data: Omit<Dispositivo, 'activo' | 'fechaInstalacion'>): Promise<AxiosResponse<Dispositivo>> => apiClient.post('/devices', data);
export const updateDispositivo = (id: string, data: Partial<Dispositivo>): Promise<AxiosResponse> => apiClient.put(`/devices/${id}`, data);
export const deleteDispositivo = (id: string): Promise<AxiosResponse> => apiClient.delete(`/devices/${id}`);

// --- Endpoints de Reglas (NUEVO) ---
export const getReglas = (): Promise<AxiosResponse<Regla[]>> => apiClient.get('/reglas');
// Nota: La API solo define un POST para reglas, que es para publicarlas. No hay un CRUD completo para gestión.
export const publishRegla = (data: Regla): Promise<AxiosResponse> => apiClient.post('/rules', data);

// --- Endpoints de Vehículos (CRUD completo) ---
export const getVehiculos = (): Promise<AxiosResponse<Vehicle[]>> => apiClient.get('/vehiculos');
export const createVehiculo = (data: Omit<Vehicle, 'vehiculoId' | 'ultimoEstado'>): Promise<AxiosResponse<Vehicle>> => apiClient.post('/vehiculos', data);
export const updateVehiculo = (id: number, data: Omit<Vehicle, 'vehiculoId' | 'ultimoEstado'>): Promise<AxiosResponse> => apiClient.put(`/vehiculos/${id}`, data);
export const deleteVehiculo = (id: number): Promise<AxiosResponse> => apiClient.delete(`/vehiculos/${id}`);


// --- Simulación de Métricas de Negocio (Prometheus) ---
// NOTA: El frontend no puede consultar Prometheus directamente por seguridad.
// En un sistema real, deberías crear un endpoint en tu backend que consulte
// Prometheus y exponga estas métricas de negocio de forma segura.
export const getBusinessMetrics = async (): Promise<BusinessMetrics> => {
    await new Promise(resolve => setTimeout(resolve, 500)); // Simular latencia de red
    return {
        systemLoad: Math.floor(Math.random() * (90 - 50 + 1)) + 50, // %
        activeDevices: Math.floor(Math.random() * (2500 - 1800 + 1)) + 1800,
        eventRate: (Math.random() * (1.5 - 0.8) + 0.8).toFixed(1), // k/s
    };
};
