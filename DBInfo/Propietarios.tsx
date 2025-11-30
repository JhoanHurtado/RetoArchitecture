import React, { useState, useEffect } from 'react';
import * as api from '../apiService';
import { User, Phone, Mail, Trash2, Edit } from 'lucide-react';

const Propietarios = () => {
  const [propietarios, setPropietarios] = useState<api.Propietario[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchPropietarios = async () => {
      try {
        setLoading(true);
        const response = await api.getPropietarios();
        setPropietarios(response.data);
        setError(null);
      } catch (err) {
        setError('No se pudieron cargar los propietarios. Asegúrate de que tienes permisos.');
        console.error(err);
      } finally {
        setLoading(false);
      }
    };

    fetchPropietarios();
  }, []);

  if (loading) return <div className="text-center p-8">Cargando propietarios...</div>;
  if (error) return <div className="text-center p-8 text-red-500">{error}</div>;

  return (
    <div className="p-6 bg-gray-50 min-h-full">
      <h1 className="text-3xl font-bold text-gray-800 mb-6">Gestión de Propietarios</h1>
      <div className="bg-white shadow-md rounded-lg overflow-hidden">
        <table className="min-w-full divide-y divide-gray-200">
          <thead className="bg-gray-100">
            <tr>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Nombre</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Teléfono</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Email</th>
              <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Acciones</th>
            </tr>
          </thead>
          <tbody className="bg-white divide-y divide-gray-200">
            {propietarios.map((p) => (
              <tr key={p.propietarioId}>
                <td className="px-6 py-4 whitespace-nowrap flex items-center"><User className="h-5 w-5 text-gray-400 mr-2" /> {p.nombre}</td>
                <td className="px-6 py-4 whitespace-nowrap"><Phone className="h-5 w-5 text-gray-400 mr-2 inline" /> {p.telefono}</td>
                <td className="px-6 py-4 whitespace-nowrap"><Mail className="h-5 w-5 text-gray-400 mr-2 inline" /> {p.email}</td>
                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium">
                  <button className="text-indigo-600 hover:text-indigo-900 mr-4"><Edit className="h-5 w-5" /></button>
                  <button className="text-red-600 hover:text-red-900"><Trash2 className="h-5 w-5" /></button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default Propietarios;