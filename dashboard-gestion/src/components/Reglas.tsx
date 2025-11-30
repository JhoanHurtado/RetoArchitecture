import React, { useState, useEffect } from 'react';
import * as api from '../apiService';
import { LoadingSpinner, ErrorMessage } from './Shared';

const Reglas = () => {
    const [reglas, setReglas] = useState<api.Regla[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        const fetchData = async () => {
            try {
                setLoading(true);
                const response = await api.getReglas();
                setReglas(response.data);
                setError(null);
            } catch (err) {
                console.error("Error fetching reglas:", err);
                setError("No se pudieron cargar las reglas. El endpoint GET para reglas podría no estar implementado en la API.");
            } finally {
                setLoading(false);
            }
        };
        fetchData();
    }, []);

    if (loading) return <LoadingSpinner />;
    if (error) return <ErrorMessage message={error} />;

    return (
        <div className="space-y-6">
            <h2 className="text-3xl font-bold text-gray-800">Visualización de Reglas</h2>
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                {reglas.map((regla) => (
                    <div key={regla.reglaId} className="p-4 bg-white rounded-xl shadow-lg border border-gray-100">
                        <h3 className="font-bold text-lg text-gray-800">{regla.nombreRegla}</h3>
                        <p className="text-sm text-gray-500">Vehículo ID: {regla.vehiculoId}</p>
                        <span className={`mt-2 px-2 inline-flex text-xs leading-5 font-semibold rounded-full ${regla.activa ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'}`}>{regla.activa ? 'Activa' : 'Inactiva'}</span>
                        <div className="mt-4 text-xs bg-gray-100 p-2 rounded font-mono overflow-x-auto">
                            <p className="font-semibold">Condición:</p><code>{JSON.stringify(regla.condicion)}</code>
                            <p className="font-semibold mt-2">Acciones:</p><code>{JSON.stringify(regla.acciones)}</code>
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
};

export default Reglas;