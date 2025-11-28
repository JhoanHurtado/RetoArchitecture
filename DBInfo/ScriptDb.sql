-- Creación de extensiones necesarias
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- 1. Tabla PROPIETARIO
-- Almacena la información de los dueños de vehículos.
CREATE TABLE propietario (
    propietario_id SERIAL PRIMARY KEY,
    nombre VARCHAR(255) NOT NULL,
    telefono VARCHAR(50),
    email VARCHAR(255)
);

-- 2. Tabla AUTORIDAD (Organismos de Socorro)
-- Datos de las entidades a notificar en caso de emergencia.
CREATE TABLE autoridad (
    autoridad_id SERIAL PRIMARY KEY,
    nombre VARCHAR(255) NOT NULL,
    tipo VARCHAR(50) NOT NULL, -- Ej: POLICIA, AMBULANCIA
    contacto_principal VARCHAR(50)
);

-- 3. Tabla VEHICULO
-- El activo principal. Contiene el estado más reciente (la caché en la DB).
CREATE TABLE vehiculo (
    vehiculo_id SERIAL PRIMARY KEY,
    propietario_id INT REFERENCES propietario(propietario_id) ON DELETE CASCADE,
    placa VARCHAR(20) UNIQUE NOT NULL,
    tipo VARCHAR(50) NOT NULL, -- Ej: CARGA, TAXI, MOTO
    ultimo_estado JSONB DEFAULT '{}' NOT NULL -- { "lat": 4.5, "lon": -75.8, "alerta": "PANICO", "timestamp": "..." }
);

-- Índice para optimizar consultas de la aplicación de gestión
CREATE INDEX idx_vehiculo_propietario ON vehiculo (propietario_id);


-- 4. Tabla DISPOSITIVO (MANEJA LA RELACIÓN 1:N)
-- Mapea el ID físico del hardware al vehículo de negocio.
CREATE TABLE dispositivo (
    device_id VARCHAR(100) PRIMARY KEY, -- ID único del hardware (IMEI, Serial, etc.)
    vehiculo_id INT REFERENCES vehiculo(vehiculo_id) ON DELETE CASCADE, -- CLAVE DE NEGOCIO
    tipo_dispositivo VARCHAR(50) NOT NULL, -- GPS, CAMARA, BOTON_PANICO, MOVIL
    fecha_instalacion DATE,
    activo BOOLEAN DEFAULT TRUE NOT NULL
);

-- Índice CRÍTICO para el ApiGateWay para consultas de mapeo
CREATE INDEX idx_dispositivo_vehiculo ON dispositivo (vehiculo_id);


-- 5. Tabla REGLA
-- Lógica de negocio definida por el propietario.
CREATE TABLE regla (
    regla_id SERIAL PRIMARY KEY,
    vehiculo_id INT REFERENCES vehiculo(vehiculo_id) ON DELETE CASCADE,
    nombre_regla VARCHAR(100) NOT NULL,
    tipo_evento VARCHAR(50) NOT NULL,
    condicion JSONB NOT NULL, -- Ej: { "campo": "velocidad", "operador": ">", "valor": 80 }
    acciones JSONB NOT NULL, -- Ej: [ { "tipo": "SMS", "destino": "propietario" }, { "tipo": "CALL", "autoridad_id": 1 } ]
    activa BOOLEAN DEFAULT TRUE NOT NULL
);

-- Índice para optimizar la consulta del Rules Sync Service
CREATE INDEX idx_regla_vehiculo ON regla (vehiculo_id);