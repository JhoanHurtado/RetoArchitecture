import React, { useState, useEffect } from 'react';
import * as api from '../apiService';
import { Shield, Edit, Trash2, PlusCircle, X } from 'lucide-react';
import { ErrorMessage, LoadingSpinner } from './Shared';


type AutoridadFormState = Omit<api.Autoridad, 'autoridadId'> & { autoridadId?: number };

const AutoridadModal = ({
  isOpen,
  onClose,
  onSave,
  autoridad,
}: {
  isOpen: boolean;
  onClose: () => void;
  onSave: (data: AutoridadFormState) => void;
  autoridad: AutoridadFormState | null;
}) => {
  // Inicializamos el estado directamente basado en las props.
  // React solo usará el valor inicial en el primer render.
  // Usamos una clave (key) en el componente para forzar un re-montado cuando cambie la autoridad.
  const [formData, setFormData] = useState<Omit<api.Autoridad, 'autoridadId'>>(() => {
    return autoridad 
      ? { nombre: autoridad.nombre, tipo: autoridad.tipo, contactoPrincipal: autoridad.contactoPrincipal || '' }
      : { nombre: '', tipo: '', contactoPrincipal: '' };
  });

  if (!isOpen) return null;

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSave({ ...formData, autoridadId: autoridad?.autoridadId });
  };

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex justify-center items-center z-50">
      <div className="bg-white p-6 rounded-lg shadow-xl w-full max-w-md">
        <div className="flex justify-between items-center mb-4">
          <h2 className="text-2xl font-bold">{autoridad ? 'Editar' : 'Crear'} Autoridad</h2>
          <button onClick={onClose}><X className="h-6 w-6" /></button>
        </div>
        <form onSubmit={handleSubmit}>
          <div className="space-y-4">
            <div>
              <label htmlFor="nombre" className="block text-sm font-medium text-gray-700">Nombre</label>
              <input type="text" name="nombre" id="nombre" value={formData.nombre} onChange={handleChange} required className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-indigo-500 focus:border-indigo-500"/>
            </div>
            <div>
              <label htmlFor="tipo" className="block text-sm font-medium text-gray-700">Tipo (Ej: POLICIA, AMBULANCIA)</label>
              <input type="text" name="tipo" id="tipo" value={formData.tipo} onChange={handleChange} required className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-indigo-500 focus:border-indigo-500"/>
            </div>
            <div>
              <label htmlFor="contactoPrincipal" className="block text-sm font-medium text-gray-700">Contacto Principal</label>
              <input type="text" name="contactoPrincipal" id="contactoPrincipal" value={formData.contactoPrincipal} onChange={handleChange} className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-indigo-500 focus:border-indigo-500"/>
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

const Autoridades = () => {
    const [autoridades, setAutoridades] = useState<api.Autoridad[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingAutoridad, setEditingAutoridad] = useState<AutoridadFormState | null>(null);

    const fetchData = async () => {
        try {
            setLoading(true);
            const response = await api.getAutoridades();
            setAutoridades(response.data);
            setError(null);
        } catch (err) {
            setError("No se pudieron cargar las autoridades.");
            console.error("Error fetching autoridades:", err);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchData();
    }, []);

    const handleSave = async (data: AutoridadFormState) => {
        const payload = { nombre: data.nombre, tipo: data.tipo, contactoPrincipal: data.contactoPrincipal };
        try {
            if (data.autoridadId) {
                await api.updateAutoridad(data.autoridadId, payload);
            } else {
                await api.createAutoridad(payload);
            }
            setIsModalOpen(false);
            fetchData();
        } catch (err) {
            setError("No se pudo guardar la autoridad.");
            console.error("Error saving autoridad:", err);
        }
    };

    const handleDelete = async (id: number) => {
        if (window.confirm('¿Estás seguro de que quieres eliminar esta autoridad?')) {
            try {
                await api.deleteAutoridad(id);
                fetchData();
            } catch (err) {
                setError("No se pudo eliminar la autoridad.");
                console.error("Error deleting autoridad:", err);
            }
        }
    };

    const openModal = (autoridad: AutoridadFormState | null = null) => {
        setEditingAutoridad(autoridad);
        setIsModalOpen(true);
    };

    if (loading) return <LoadingSpinner />;
    if (error) return <ErrorMessage message={error} />;

    return (
        <div className="space-y-6">
            <div className="flex justify-between items-center">
                <h2 className="text-3xl font-bold text-gray-800">Gestión de Autoridades</h2>
                <button onClick={() => openModal()} className="flex items-center bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700">
                    <PlusCircle className="h-5 w-5 mr-2" />
                    Crear Autoridad
                </button>
            </div>
            <div className="p-6 bg-white rounded-xl shadow-lg border border-gray-100">
                <table className="min-w-full divide-y divide-gray-200">
                    <thead className="bg-gray-50">
                        <tr>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Nombre</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Tipo</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Contacto</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Acciones</th>
                        </tr>
                    </thead>
                    <tbody className="bg-white divide-y divide-gray-200">
                        {autoridades.map((item) => (
                            <tr key={item.autoridadId}>
                                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900 flex items-center"><Shield className="h-5 w-5 text-gray-400 mr-2" />{item.nombre}</td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{item.tipo}</td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{item.contactoPrincipal}</td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium">
                                  <button onClick={() => openModal(item)} className="text-indigo-600 hover:text-indigo-900 mr-4"><Edit className="h-5 w-5" /></button>
                                  <button onClick={() => handleDelete(item.autoridadId)} className="text-red-600 hover:text-red-900"><Trash2 className="h-5 w-5" /></button>
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            </div>
            {isModalOpen && <AutoridadModal key={editingAutoridad?.autoridadId || 'new'} isOpen={isModalOpen} onClose={() => setIsModalOpen(false)} onSave={handleSave} autoridad={editingAutoridad} />}
        </div>
    );
};

export default Autoridades;