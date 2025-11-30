import React, { useState, useEffect } from 'react';
import * as api from '../apiService';
import { Edit, Trash2, PlusCircle, X } from 'lucide-react';
import { LoadingSpinner, ErrorMessage } from './Shared';

type DispositivoFormState = Omit<api.Dispositivo, 'activo' | 'fechaInstalacion'> & { deviceId: string };

const DispositivoModal = ({
  onClose,
  onSave,
  dispositivo,
}: {
  onClose: () => void;
  onSave: (data: DispositivoFormState) => void;
  dispositivo: DispositivoFormState | null;
}) => {
  const [formData, setFormData] = useState<Omit<api.Dispositivo, 'activo' | 'fechaInstalacion'>>(() => 
    dispositivo 
      ? { deviceId: dispositivo.deviceId, vehiculoId: dispositivo.vehiculoId, tipoDispositivo: dispositivo.tipoDispositivo }
      : { deviceId: '', vehiculoId: 0, tipoDispositivo: '' }
  );

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: name === 'vehiculoId' ? parseInt(value, 10) : value }));
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSave({ ...formData, deviceId: dispositivo?.deviceId || formData.deviceId });
  };

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex justify-center items-center z-50">
      <div className="bg-white p-6 rounded-lg shadow-xl w-full max-w-md">
        <div className="flex justify-between items-center mb-4">
          <h2 className="text-2xl font-bold">{dispositivo ? 'Editar' : 'Crear'} Dispositivo</h2>
          <button onClick={onClose}><X className="h-6 w-6" /></button>
        </div>
        <form onSubmit={handleSubmit}>
          <div className="space-y-4">
            <input type="text" name="deviceId" value={formData.deviceId} onChange={handleChange} placeholder="Device ID (IMEI, Serial)" required disabled={!!dispositivo} className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm disabled:bg-gray-100"/>
            <input type="number" name="vehiculoId" value={formData.vehiculoId || ''} onChange={handleChange} placeholder="Vehículo ID (Opcional)" className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm"/>
            <input type="text" name="tipoDispositivo" value={formData.tipoDispositivo} onChange={handleChange} placeholder="Tipo de Dispositivo (GPS, CAMARA)" required className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md shadow-sm"/>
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

const Dispositivos = () => {
    const [dispositivos, setDispositivos] = useState<api.Dispositivo[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingDispositivo, setEditingDispositivo] = useState<DispositivoFormState | null>(null);

    const fetchData = async () => {
        try {
            setLoading(true);
            const response = await api.getDispositivos();
            setDispositivos(response.data);
            setError(null);
        } catch (err) {
            setError("No se pudieron cargar los dispositivos.");
            console.error("Error fetching dispositivos:", err);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => { fetchData(); }, []);

    const handleSave = async (data: DispositivoFormState) => {
        const payload = { deviceId: data.deviceId, vehiculoId: data.vehiculoId, tipoDispositivo: data.tipoDispositivo };
        try {
            if (editingDispositivo) {
                await api.updateDispositivo(editingDispositivo.deviceId, payload);
            } else {
                await api.createDispositivo(payload);
            }
            setIsModalOpen(false);
            fetchData();
        } catch (err) {
            setError("No se pudo guardar el dispositivo.");
            console.error("Error saving dispositivo:", err);
        }
    };

    const handleDelete = async (id: string) => {
        if (window.confirm('¿Estás seguro?')) {
            try {
                await api.deleteDispositivo(id);
                fetchData();
            } catch (err) {
                setError("No se pudo eliminar el dispositivo.");
                console.error("Error deleting dispositivo:", err);
            }
        }
    };

    const openModal = (dispositivo: DispositivoFormState | null = null) => {
        setEditingDispositivo(dispositivo);
        setIsModalOpen(true);
    };

    if (loading) return <LoadingSpinner />;
    if (error) return <ErrorMessage message={error} />;

    return (
        <div className="space-y-6">
            <div className="flex justify-between items-center">
                <h2 className="text-3xl font-bold text-gray-800">Gestión de Dispositivos</h2>
                <button onClick={() => openModal()} className="flex items-center bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700"><PlusCircle className="h-5 w-5 mr-2" />Crear Dispositivo</button>
            </div>
            <div className="p-6 bg-white rounded-xl shadow-lg border border-gray-100">
                <table className="min-w-full divide-y divide-gray-200">
                    <thead className="bg-gray-50">
                        <tr>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Device ID</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Vehículo ID</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Tipo</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Activo</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Acciones</th>
                        </tr>
                    </thead>
                    <tbody className="bg-white divide-y divide-gray-200">
                        {dispositivos.map((item) => (
                            <tr key={item.deviceId}>
                                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">{item.deviceId}</td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{item.vehiculoId || 'N/A'}</td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{item.tipoDispositivo}</td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">
                                    <span className={`px-2 inline-flex text-xs leading-5 font-semibold rounded-full ${item.activo ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'}`}>{item.activo ? 'Sí' : 'No'}</span>
                                </td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium">
                                  <button onClick={() => openModal(item)} className="text-indigo-600 hover:text-indigo-900 mr-4"><Edit className="h-5 w-5" /></button>
                                  <button onClick={() => handleDelete(item.deviceId)} className="text-red-600 hover:text-red-900"><Trash2 className="h-5 w-5" /></button>
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            </div>
            {isModalOpen && <DispositivoModal key={editingDispositivo?.deviceId || 'new'} onClose={() => setIsModalOpen(false)} onSave={handleSave} dispositivo={editingDispositivo} />}
        </div>
    );
};

export default Dispositivos;