import React, { useState, useEffect } from 'react';
import * as api from '../apiService';
import { Truck, Edit, Trash2, PlusCircle, X } from 'lucide-react';
import { LoadingSpinner, ErrorMessage } from './Shared';

type VehiculoFormState = Omit<api.Vehicle, 'vehiculoId' | 'ultimoEstado'> & { vehiculoId?: number };

const VehiculoModal = ({
  onClose,
  onSave,
  vehiculo,
}: {
  onClose: () => void;
  onSave: (data: VehiculoFormState) => void;
  vehiculo: VehiculoFormState | null;
}) => {
  // El estado se inicializa directamente con los datos del vehículo.
  // Gracias a la prop `key` en el componente padre, este componente se
  // recreará cada vez que se abra para un vehículo diferente,
  // ejecutando de nuevo esta inicialización.
  const [formData, setFormData] = useState<Omit<api.Vehicle, 'vehiculoId' | 'ultimoEstado'>>(() => 
    vehiculo ? { placa: vehiculo.placa, tipo: vehiculo.tipo, propietarioId: vehiculo.propietarioId } : { placa: '', tipo: '', propietarioId: 0 }
  );

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: name === 'propietarioId' ? parseInt(value, 10) : value }));
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSave({ ...formData, vehiculoId: vehiculo?.vehiculoId });
  };

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex justify-center items-center z-50">
      <div className="bg-white p-6 rounded-lg shadow-xl w-full max-w-md">
        <div className="flex justify-between items-center mb-4">
          <h2 className="text-2xl font-bold">{vehiculo ? 'Editar' : 'Crear'} Vehículo</h2>
          <button onClick={onClose}><X className="h-6 w-6" /></button>
        </div>
        <form onSubmit={handleSubmit} className="space-y-4">
          <input type="text" name="placa" value={formData.placa} onChange={handleChange} placeholder="Placa" required className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md"/>
          <input type="text" name="tipo" value={formData.tipo} onChange={handleChange} placeholder="Tipo (CARGA, TAXI)" required className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md"/>
          <input type="number" name="propietarioId" value={formData.propietarioId || ''} onChange={handleChange} placeholder="Propietario ID" className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md"/>
          <div className="flex justify-end space-x-3">
            <button type="button" onClick={onClose} className="bg-gray-200 px-4 py-2 rounded-md">Cancelar</button>
            <button type="submit" className="bg-blue-600 text-white px-4 py-2 rounded-md">Guardar</button>
          </div>
        </form>
      </div>
    </div>
  );
};

const Vehiculos = () => {
    const [vehiculos, setVehiculos] = useState<api.Vehicle[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingVehiculo, setEditingVehiculo] = useState<VehiculoFormState | null>(null);

    const fetchData = async () => {
        try { setLoading(true); const response = await api.getVehiculos(); setVehiculos(response.data); setError(null); } 
        catch (err) { setError("No se pudieron cargar los vehículos."); console.error(err); } 
        finally { setLoading(false); }
    };

    useEffect(() => { fetchData(); }, []);

    const handleSave = async (data: VehiculoFormState) => {
        const payload = { placa: data.placa, tipo: data.tipo, propietarioId: data.propietarioId };
        try {
            if (data.vehiculoId) {
                await api.updateVehiculo(data.vehiculoId, payload);
            } else {
                await api.createVehiculo(payload);
            }
            setIsModalOpen(false); fetchData();
        } catch (err) { setError("No se pudo guardar el vehículo."); console.error(err); }
    };

    const handleDelete = async (id: number) => {
        if (window.confirm('¿Estás seguro?')) {
            try { await api.deleteVehiculo(id); fetchData(); } 
            catch (err) { setError("No se pudo eliminar el vehículo."); console.error(err); }
        }
    };

    const openModal = (vehiculo: VehiculoFormState | null = null) => { setEditingVehiculo(vehiculo); setIsModalOpen(true); };

    if (loading) return <LoadingSpinner />;
    if (error) return <ErrorMessage message={error} />;

    return (
        <div className="space-y-6">
            <div className="flex justify-between items-center">
                <h2 className="text-3xl font-bold text-gray-800">Gestión de Vehículos</h2>
                <button onClick={() => openModal()} className="flex items-center bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700"><PlusCircle className="h-5 w-5 mr-2" />Crear Vehículo</button>
            </div>
            <div className="p-6 bg-white rounded-xl shadow-lg border border-gray-100">
                <table className="min-w-full divide-y divide-gray-200">
                    <thead className="bg-gray-50">
                        <tr>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Placa</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Tipo</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Propietario ID</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Acciones</th>
                        </tr>
                    </thead>
                    <tbody className="bg-white divide-y divide-gray-200">
                        {vehiculos.map((v) => (
                            <tr key={v.vehiculoId}>
                                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900 flex items-center"><Truck className="h-5 w-5 text-gray-400 mr-2" />{v.placa}</td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{v.tipo}</td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{v.propietarioId}</td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium">
                                  <button onClick={() => openModal(v)} className="text-indigo-600 hover:text-indigo-900 mr-4"><Edit className="h-5 w-5" /></button>
                                  <button onClick={() => handleDelete(v.vehiculoId)} className="text-red-600 hover:text-red-900"><Trash2 className="h-5 w-5" /></button>
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            </div>
            {isModalOpen && <VehiculoModal key={editingVehiculo?.vehiculoId || 'new'} onClose={() => setIsModalOpen(false)} onSave={handleSave} vehiculo={editingVehiculo} />}
        </div>
    );
};

export default Vehiculos;