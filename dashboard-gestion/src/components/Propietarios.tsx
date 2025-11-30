import React, { useState, useEffect } from 'react';
import * as api from '../apiService';
import { User, Phone, Mail, Trash2, Edit, PlusCircle, X } from 'lucide-react';
import { ErrorMessage, LoadingSpinner } from './Shared';

type PropietarioFormState = Omit<api.Propietario, 'propietarioId'> & { propietarioId?: number };

const PropietarioModal = ({
  onClose,
  onSave,
  propietario,
}: {
  onClose: () => void;
  onSave: (data: PropietarioFormState) => void;
  propietario: PropietarioFormState | null;
}) => {
  // El estado se inicializa directamente con los datos del propietario.
  // Gracias a la prop `key` en el componente padre, este componente se
  // recreará cada vez que se abra para un propietario diferente,
  // ejecutando de nuevo esta inicialización.
  const [formData, setFormData] = useState<Omit<api.Propietario, 'propietarioId'>>(() => 
    propietario 
      ? { nombre: propietario.nombre, telefono: propietario.telefono || '', email: propietario.email }
      : { nombre: '', telefono: '', email: '' }
  );

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSave({ ...formData, propietarioId: propietario?.propietarioId });
  };

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex justify-center items-center z-50">
      <div className="bg-white p-6 rounded-lg shadow-xl w-full max-w-md">
        <div className="flex justify-between items-center mb-4">
          <h2 className="text-2xl font-bold">{propietario ? 'Editar' : 'Crear'} Propietario</h2>
          <button onClick={onClose}><X className="h-6 w-6" /></button>
        </div>
        <form onSubmit={handleSubmit}>
          <div className="space-y-4">
            <div>
              <label htmlFor="nombre" className="block text-sm font-medium text-gray-700">Nombre</label>
              <input type="text" name="nombre" id="nombre" value={formData.nombre} onChange={handleChange} required className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-indigo-500 focus:border-indigo-500"/>
            </div>
            <div>
              <label htmlFor="email" className="block text-sm font-medium text-gray-700">Email</label>
              <input type="email" name="email" id="email" value={formData.email} onChange={handleChange} required className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-indigo-500 focus:border-indigo-500"/>
            </div>
            <div>
              <label htmlFor="telefono" className="block text-sm font-medium text-gray-700">Teléfono</label>
              <input type="tel" name="telefono" id="telefono" value={formData.telefono} onChange={handleChange} className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-indigo-500 focus:border-indigo-500"/>
            </div>
          </div>
          <div className="mt-6 flex justify-end space-x-3">
            <button type="button" onClick={onClose} className="bg-gray-200 text-gray-700 px-4 py-2 rounded-md hover:bg-gray-300">Cancelar</button>
            <button type="submit" className="bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700">Guardar</button>
          </div>
        </form>
      </div>
    </div>
  );
};

const Propietarios = () => {
  const [propietarios, setPropietarios] = useState<api.Propietario[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingPropietario, setEditingPropietario] = useState<PropietarioFormState | null>(null);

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

  useEffect(() => {
    fetchPropietarios();
  }, []);

  const handleSave = async (data: PropietarioFormState) => {
    try {
      if (data.propietarioId) {
        await api.updatePropietario(data.propietarioId, { nombre: data.nombre, email: data.email, telefono: data.telefono });
      } else {
        await api.createPropietario({ nombre: data.nombre, email: data.email, telefono: data.telefono });
      }
      setIsModalOpen(false);
      fetchPropietarios(); // Recargar la lista
    } catch (err) {
      console.error("Error al guardar:", err);
      setError("No se pudo guardar el propietario.");
    }
  };

  const handleDelete = async (id: number) => {
    if (window.confirm('¿Estás seguro de que quieres eliminar este propietario?')) {
      try {
        await api.deletePropietario(id);
        fetchPropietarios(); // Recargar la lista
      } catch (err) {
        console.error("Error al eliminar:", err);
        setError("No se pudo eliminar el propietario.");
      }
    }
  };

  const openModal = (propietario: PropietarioFormState | null = null) => {
    setEditingPropietario(propietario);
    setIsModalOpen(true);
  };

  if (loading) return <LoadingSpinner />;
  if (error) return <ErrorMessage message={error} />;

  return (
    <div className="p-6 bg-gray-50 min-h-full">
      <div className="flex justify-between items-center mb-6">
        <h1 className="text-3xl font-bold text-gray-800">Gestión de Propietarios</h1>
        <button onClick={() => openModal()} className="flex items-center bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700">
          <PlusCircle className="h-5 w-5 mr-2" />
          Crear Propietario
        </button>
      </div>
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
                  <button onClick={() => openModal(p)} className="text-indigo-600 hover:text-indigo-900 mr-4">
                    <Edit className="h-5 w-5" />
                  </button>
                  <button onClick={() => handleDelete(p.propietarioId)} className="text-red-600 hover:text-red-900">
                    <Trash2 className="h-5 w-5" />
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {isModalOpen && <PropietarioModal key={editingPropietario?.propietarioId || 'new'} onClose={() => setIsModalOpen(false)} onSave={handleSave} propietario={editingPropietario} />}
    </div>
  );
};

export default Propietarios;
