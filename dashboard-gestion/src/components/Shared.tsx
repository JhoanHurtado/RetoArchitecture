import React, { type FC } from 'react';
import { Loader, AlertCircle } from 'lucide-react';

export const LoadingSpinner = () => (
    <div className="flex justify-center items-center h-full p-8">
        <Loader className="w-12 h-12 text-blue-600 animate-spin" />
    </div>
);

interface ErrorMessageProps {
    message?: string;
}

export const ErrorMessage: FC<ErrorMessageProps> = ({ message }) => (
    <div className="flex items-center justify-center p-4 bg-red-100 text-red-700 rounded-lg">
        <AlertCircle className="w-6 h-6 mr-2" />
        <p>Error: {message || "No se pudieron cargar los datos."}</p>
    </div>
);