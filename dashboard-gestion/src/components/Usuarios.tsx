import React, { useState, useEffect } from 'react';
import * as api from '../apiService';
import { Edit, Trash2, PlusCircle, X } from 'lucide-react';
import { LoadingSpinner, ErrorMessage } from './Shared';

// Este tipo representa los datos que maneja el formulario.
// Es una combinación de las propiedades de la API y las necesarias para el formulario.
type UserFormState = Partial<api.User> & {
  rolId?: number;
  propietarioId?: number;
  password?: string;
};

const UsuarioModal = ({
  onClose,
  onSave,
  usuario,
}: {
  onClose: () => void;
  onSave: (data: UserFormState) => void;
  usuario: UserFormState | null;
}) => {
  // El estado se inicializa directamente con los datos del usuario.
  // Gracias a la prop `key` en el componente padre, este componente se
  // recreará cada vez que se abra para un usuario diferente.
  const [formData, setFormData] = useState<UserFormState>(() => 
    usuario 
      ? { ...usuario }
      : { email: '', password: '', activo: true, rolId: undefined, propietarioId: undefined, nombreRol: '', nombrePropietario: null, usuarioId: '' }
  );

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    const { name, value, type } = e.target;
    const isCheckbox = type === 'checkbox';
    
    // Usamos una aserción de tipo para evitar el error de TypeScript
    const val = isCheckbox 
      ? (e.target as HTMLInputElement).checked 
      : (name === 'rolId' || name === 'propietarioId' ? (value ? parseInt(value, 10) : undefined) : value);
      
    setFormData(prev => ({ ...prev, [name]: val }));
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    // Nos aseguramos de que los datos enviados sean correctos
    onSave({
      ...usuario,
      ...formData,
    } as UserFormState);
  };

  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex justify-center items-center z-50">
      <div className="bg-white p-6 rounded-lg shadow-xl w-full max-w-md">
        <div className="flex justify-between items-center mb-4">
          <h2 className="text-2xl font-bold">{usuario ? 'Editar' : 'Crear'} Usuario</h2>
          <button onClick={onClose}><X className="h-6 w-6" /></button>
        </div>
        <form onSubmit={handleSubmit} className="space-y-4">
          <input type="email" name="email" value={formData.email} onChange={handleChange} placeholder="Email" required className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md"/>
          {!usuario && <input type="password" name="password" value={formData.password || ''} onChange={handleChange} placeholder="Contraseña" required className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md"/>}
          <input type="number" name="rolId" value={formData.rolId || ''} onChange={handleChange} placeholder="Rol ID" required className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md"/>
          <input type="number" name="propietarioId" value={formData.propietarioId || ''} onChange={handleChange} placeholder="Propietario ID (Opcional)" className="mt-1 block w-full px-3 py-2 border border-gray-300 rounded-md"/>
          <label className="flex items-center"><input type="checkbox" name="activo" checked={formData.activo} onChange={handleChange} className="mr-2"/> Activo</label>
          <div className="flex justify-end space-x-3">
            <button type="button" onClick={onClose} className="bg-gray-200 px-4 py-2 rounded-md">Cancelar</button>
            <button type="submit" className="bg-blue-600 text-white px-4 py-2 rounded-md">Guardar</button>
          </div>
        </form>
      </div>
    </div>
  );
};

const Usuarios = () => {
    const [users, setUsers] = useState<api.User[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [isModalOpen, setIsModalOpen] = useState(false);
    const [editingUser, setEditingUser] = useState<UserFormState | null>(null);

    const fetchData = async () => {
        try { setLoading(true); const response = await api.getUsers(); setUsers(response.data); setError(null); } 
        catch (err) { setError("No se pudieron cargar los usuarios."); console.error(err); } 
        finally { setLoading(false); }
    };

    useEffect(() => { fetchData(); }, []);

    const handleSave = async (data: UserFormState) => {
        try {
            if (data.usuarioId) {
                // Aseguramos que rolId no sea undefined
                await api.updateUser(data.usuarioId, { email: data.email!, activo: data.activo!, rolId: data.rolId || 0, propietarioId: data.propietarioId });
            } else {
                await api.createUser({ email: data.email!, password: data.password, rolId: data.rolId || 0, propietarioId: data.propietarioId });
            }
            setIsModalOpen(false); fetchData();
        } catch (err) { setError("No se pudo guardar el usuario."); console.error(err); }
    };

    const handleDelete = async (id: string) => {
        if (window.confirm('¿Estás seguro?')) {
            try { await api.deleteUser(id); fetchData(); } 
            catch (err) { setError("No se pudo eliminar el usuario."); console.error(err); }
        }
    };

    const openModal = (user: UserFormState | null = null) => { setEditingUser(user); setIsModalOpen(true); };

    if (loading) return <LoadingSpinner />;
    if (error) return <ErrorMessage message={error} />;

    return (
        <div className="space-y-6">
            <div className="flex justify-between items-center">
                <h2 className="text-3xl font-bold text-gray-800">Administración de Usuarios</h2>
                <button onClick={() => openModal()} className="flex items-center bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700"><PlusCircle className="h-5 w-5 mr-2" />Crear Usuario</button>
            </div>
            <div className="p-6 bg-white rounded-xl shadow-lg border border-gray-100">
                <table className="min-w-full divide-y divide-gray-200">
                    <thead className="bg-gray-50">
                        <tr>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Email</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Propietario</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Rol</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Estado</th>
                            <th className="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider">Acciones</th>
                        </tr>
                    </thead>
                    <tbody className="bg-white divide-y divide-gray-200">
                        {users.map((user) => (
                            <tr key={user.usuarioId}>
                                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{user.email}</td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium text-gray-900">{user.nombrePropietario || 'N/A'}</td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500"><span className="px-2 inline-flex text-xs leading-5 font-semibold rounded-full bg-blue-100 text-blue-800">{user.nombreRol}</span></td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500"><span className={`px-2 inline-flex text-xs leading-5 font-semibold rounded-full ${user.activo ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'}`}>{user.activo ? 'Activo' : 'Inactivo'}</span></td>
                                <td className="px-6 py-4 whitespace-nowrap text-sm font-medium">
                                  <button onClick={() => openModal(user as UserFormState)} className="text-indigo-600 hover:text-indigo-900 mr-4"><Edit className="h-5 w-5" /></button>
                                  <button onClick={() => handleDelete(user.usuarioId)} className="text-red-600 hover:text-red-900"><Trash2 className="h-5 w-5" /></button>
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            </div>
            {isModalOpen && <UsuarioModal key={editingUser?.usuarioId || 'new'} onClose={() => setIsModalOpen(false)} onSave={handleSave} usuario={editingUser} />}
        </div>
    );
};

export default Usuarios;