-- Creación de extensiones necesarias
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- ----------------------------------------------------------------------
-- TABLAS DE AUTENTICACIÓN Y AUTORIZACIÓN (RBAC)
-- ----------------------------------------------------------------------

-- 1A. Tabla ROL
-- Define los roles del sistema para RBAC.
CREATE TABLE rol (
    rol_id SERIAL PRIMARY KEY,
    nombre_rol VARCHAR(50) UNIQUE NOT NULL -- Ej: ADMINISTRATOR, VEHICLE_OWNER
);

-- 1B. Tabla USUARIO
-- Almacena credenciales de acceso para la aplicación de gestión.
CREATE TABLE usuario (
    usuario_id UUID PRIMARY KEY DEFAULT uuid_generate_v4(), -- ID único para usar en el JWT
    propietario_id INT UNIQUE REFERENCES propietario(propietario_id) ON DELETE CASCADE, -- Opcional, solo si el usuario es dueño
    rol_id INT REFERENCES rol(rol_id) NOT NULL,
    email VARCHAR(255) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL, -- Almacena el hash seguro de la contraseña (BCrypt/Argon2)
    activo BOOLEAN DEFAULT TRUE NOT NULL,
    fecha_registro TIMESTAMP WITHOUT TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- 1C. Tabla PROPIETARIO (Información personal del dueño)
-- Almacena la información de los dueños de vehículos.
CREATE TABLE propietario (
    propietario_id SERIAL PRIMARY KEY,
    nombre VARCHAR(255) NOT NULL,
    telefono VARCHAR(50),
    email VARCHAR(255) UNIQUE -- Se mantiene para contacto, pero 'usuario.email' es para login
);

-- ----------------------------------------------------------------------
-- TABLAS OPERACIONALES Y DE METADATOS
-- ----------------------------------------------------------------------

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
    activa BOOLEAN DEFAULT TRUE NOT NULL,
    -- Nuevo campo para ayudar a la sincronización:
    -- Mantiene el timestamp de la última vez que esta regla fue publicada
    -- en el tópico RULE_MANAGEMENT_TOPIC por el API Gateway.
    ultima_sincronizacion_kafka TIMESTAMP WITHOUT TIME ZONE
);

-- Índice para optimizar la consulta del Rules Sync Service
CREATE INDEX idx_regla_vehiculo ON regla (vehiculo_id);


-- ----------------------------------------------------------------------
-- DATOS INICIALES (INSERCIÓN DE ROLES)
-- ----------------------------------------------------------------------
INSERT INTO rol (nombre_rol) VALUES ('ADMINISTRATOR'), ('VEHICLE_OWNER');

-- ----------------------------------------------------------------------
-- DATOS DE EJEMPLO (Opcional, pero recomendado para pruebas)
-- ----------------------------------------------------------------------

-- Se inserta un propietario de ejemplo
INSERT INTO propietario (nombre, telefono, email) VALUES 
('Carlos Diaz', '555-0101', 'carlos.diaz@example.com'),
('Ana Gomez', '555-0202', 'ana.gomez@example.com');

-- Se insertan usuarios de ejemplo (usando un hash simulado por seguridad)
-- Nota: En producción, estos hash deben ser generados por BCrypt en el backend.
INSERT INTO usuario (propietario_id, rol_id, email, password_hash) VALUES
(NULL, (SELECT rol_id FROM rol WHERE nombre_rol = 'ADMINISTRATOR'), 'admin@plataforma.com', '$2b$10$0p/RP1YuC8kHFWMNDBoXouaLzAt25nHXt1yf/yd1JLsYK9z0YOnKi'), -- Hash para 'adminpassword'
((SELECT propietario_id FROM propietario WHERE email = 'carlos.diaz@example.com'), (SELECT rol_id FROM rol WHERE nombre_rol = 'VEHICLE_OWNER'), 'carlos.diaz@example.com', '$2b$10$oOlQQdlyABp83Ar1dAZNB.aZZxOapYB3tlP13HeD4pFxAidBoBqHO'); -- Hash para 'carlospassword'

-- Se insertan vehículos de ejemplo
INSERT INTO vehiculo (propietario_id, placa, tipo) VALUES 
((SELECT propietario_id FROM propietario WHERE email = 'carlos.diaz@example.com'), 'ABC1234', 'CARGA'),
((SELECT propietario_id FROM propietario WHERE email = 'ana.gomez@example.com'), 'XYZ987', 'TAXI');

-- Se insertan dispositivos de ejemplo
INSERT INTO dispositivo (device_id, vehiculo_id, tipo_dispositivo, fecha_instalacion) VALUES
('IMEI_A1B2C3', (SELECT vehiculo_id FROM vehiculo WHERE placa = 'ABC1234'), 'GPS', '2025-01-15'),
('IMEI_X9Y8Z7', (SELECT vehiculo_id FROM vehiculo WHERE placa = 'XYZ987'), 'GPS', '2025-02-20');

-- Se insertan reglas de ejemplo
INSERT INTO regla (vehiculo_id, nombre_regla, tipo_evento, condicion, acciones, activa) VALUES
((SELECT vehiculo_id FROM vehiculo WHERE placa = 'ABC1234'), 'Alerta de Velocidad Máxima', 'EXCESO_VELOCIDAD', '{"campo": "velocidad_kmh", "operador": ">", "valor": 90}', '[{"tipo": "SMS", "destino": "propietario"}]', TRUE),
((SELECT vehiculo_id FROM vehiculo WHERE placa = 'XYZ987'), 'Alerta de Temperatura Crítica', 'TEMPERATURA', '{"campo": "temp_celsius", "operador": ">", "valor": 55}', '[{"tipo": "LOG"}, {"tipo": "CALL", "autoridad_id": 1}]', TRUE);