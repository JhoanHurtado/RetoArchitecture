# Arquitectura de Microservicios para Plataforma IoT

Este documento describe la arquitectura del sistema, la configuración de cada componente y los pasos necesarios para su construcción y despliegue.

## Arquitectura General

El sistema sigue una arquitectura de microservicios orientada a eventos, diseñada para una plataforma de telemetría y gestión de flotas. Se divide en tres áreas principales:

1.  **Procesamiento de Streams**: Componentes encargados de la ingesta, validación y procesamiento en tiempo real de los datos de telemetría.
2.  **API de Gestión**: Backend central que expone una API REST para la administración de entidades (vehículos, dispositivos, usuarios) y la consulta de datos.
3.  **Frontend**: Una aplicación de panel de control (Dashboard) para la interacción del usuario con el sistema.

La comunicación entre servicios se realiza de forma asíncrona a través de un **Message Broker (Kafka)**, lo que garantiza el desacoplamiento y la escalabilidad.

### Flujo de Datos

1.  Los dispositivos IoT envían señales de telemetría a un topic de Kafka (`telemetry-raw`).
2.  El **Stream Processor** consume estos mensajes, los valida y los publica en topics de datos limpios (`telemetry-validated`) o inválidos (`telemetry-invalid`).
3.  El **Action Orchestrator** consume los datos validados, los enriquece y evalúa contra las reglas de negocio cargadas desde el **Rules Sync Service**.
4.  Si una regla se cumple, el orquestador genera una acción (ej. una alerta) y la publica en otro topic de Kafka.
5.  La **Management API** sirve como punto de entrada para el **Dashboard**, permitiendo la gestión de todas las entidades (CRUD) que se persisten en una base de datos **PostgreSQL**.
6.  Para consultas analíticas, la `ManagementApi` se conecta a un **Data Lake** a través de **Trino**, evitando sobrecargar la base de datos transaccional.
7.  El **ApiGateway** actúa como un proxy inverso, enrutando las peticiones del exterior a los servicios internos correspondientes y gestionando la autenticación.

## Requisitos Previos

- Docker Desktop instalado y en ejecución.
- `kubectl` instalado y configurado para apuntar a tu clúster de Kubernetes.
- `mvn` (Maven) instalado para construir el proyecto de Java.
- `dotnet` SDK 10.0 instalado.

## Componentes del Sistema

A continuación se detalla cada microservicio, su propósito y configuración.

### 1. ApiGateway (`ApiGateway`)
*   **Propósito**: Punto de entrada único para todas las peticiones externas. Enruta el tráfico a los servicios internos y gestiona la autenticación y autorización centralizada.
*   **Tecnología**: .NET.
*   **Configuración (appsettings.json)**:
    ```json
    {
      "ReverseProxy": {
        "Routes": {
          "management-api-route": {
            "ClusterId": "management-api-cluster",
            "Match": { "Path": "/api/management/{**catch-all}" },
            "Transforms": [{ "PathPattern": "/api/{**catch-all}" }]
          }
        },
        "Clusters": {
          "management-api-cluster": {
            "Destinations": {
              "destination1": {
                "Address": "http://ccs-management-api-service.ccs-system.svc.cluster.local"
              }
            }
          }
        }
      }
    }
    ```

### 2. Management API (`ManagementApi`)
*   **Propósito**: API RESTful para la gestión (CRUD) de entidades como vehículos, dispositivos, usuarios y propietarios. También expone endpoints para consultas analíticas y la publicación de reglas de negocio.
*   **Tecnología**: .NET, Entity Framework Core, PostgreSQL, Trino, Kafka.
*   **Configuración (Variables de Entorno)**:
    *   `ConnectionStrings__PostgreSqlConnection`: Cadena de conexión a la base de datos PostgreSQL.
    *   `ConnectionStrings__TrinoConnection`: Cadena de conexión al coordinador de Trino.
    *   `Kafka__BootstrapServers`: Direcciones de los brokers de Kafka.
    *   `Kafka__RulesTopic`: Topic de Kafka para publicar actualizaciones de reglas.
    *   `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`: Configuración para la validación de tokens JWT.

### 3. Stream Processor (`stream-processor`)
*   **Propósito**: Consumir los datos crudos de telemetría desde Kafka, validarlos según las reglas de negocio (formato, rangos, etc.) y publicarlos en topics de datos limpios o de descarte.
*   **Tecnología**: Java, Spring Boot, Spring for Apache Kafka.
*   **Configuración (Variables de Entorno)**:
    *   `SPRING_KAFKA_BOOTSTRAP_SERVERS`: Direcciones de los brokers de Kafka.
    *   `APP_KAFKA_TOPICS_INPUT`: Topic de entrada de telemetría cruda (ej. `telemetry-raw`).
    *   `APP_KAFKA_TOPICS_OUTPUT_VALID`: Topic para telemetría validada (ej. `telemetry-validated`).
    *   `APP_KAFKA_TOPICS_OUTPUT_INVALID`: Topic para telemetría inválida (ej. `telemetry-invalid`).

### 4. Action Orchestrator (`Action.Orchestrator`)
*   **Propósito**: Escucha los datos de telemetría validados, los enriquece con información de Redis y los evalúa contra las reglas de negocio activas. Si una condición se cumple, dispara una acción (ej. crear una alerta).
*   **Tecnología**: .NET, Confluent.Kafka, StackExchange.Redis.
*   **Configuración (Variables de Entorno)**:
    *   `Kafka__BootstrapServers`: Direcciones de los brokers de Kafka.
    *   `Kafka__TelemetryTopic`: Topic de telemetría validada.
    *   `Kafka__AlertsTopic`: Topic para publicar alertas generadas.
    *   `Redis__ConnectionString`: Cadena de conexión a Redis.

### 5. Rules Sync Service (`Rules.Sync.Service`)
*   **Propósito**: Servicio de fondo que consume actualizaciones de reglas desde un topic de Kafka y las sincroniza con un almacenamiento rápido (Redis) para que el `ActionOrchestrator` pueda acceder a ellas eficientemente.
*   **Tecnologia**: .NET, Confluent.Kafka, StackExchange.Redis.
*   **Configuración (Variables de Entorno)**:
    *   `Kafka__BootstrapServers`: Direcciones de los brokers de Kafka.
    *   `Kafka__RulesConfigTopic`: Topic donde se publican las actualizaciones de reglas.
    *   `Redis__ConnectionString`: Cadena de conexión a Redis.

### 6. Dashboard de Gestión (`dashboard-gestion`)
*   **Propósito**: Interfaz de usuario web (SPA) que permite a los operadores del sistema visualizar datos, gestionar entidades y configurar reglas a través de la `ManagementApi`.
*   **Tecnología**: Node.js, TypeScript (probablemente React, Angular o Vue).
*   **Configuración (Variables de Entorno)**:
    *   `REACT_APP_API_BASE_URL`: URL base de la `ManagementApi` que será consumida por el frontend.

## Construcción de las Imágenes de Docker

Ejecuta estos comandos desde la raíz del repositorio.

### 1.1. ApiGateway

```bash
echo "Construyendo ApiGateway..."
cd ApiGateway/ApiGateway/
docker build -t ccs-apigateway:latest .
cd ../..
```

### 1.2. ManagementApi (.NET)

```bash
echo "Construyendo ManagementApi..."
cd ManagementApi/ManagementApi
docker build -t ccs-management-api:latest .
cd ../..
```

### 1.3. Stream Processor (Java)

```bash
echo "Construyendo Stream Processor..."
cd stream-processor
mvn clean install
docker build -t ccs-stream-processor:latest .
cd ../
```

### 1.4. Action Orchestrator (.NET)

```bash
echo "Construyendo Action Orchestrator..."
cd Action.Orchestrator/Action.Orchestrator
docker build -t ccs-action-orchestrator:latest .
cd ../..
```

### 1.5. Rules Sync Service (.NET)

```bash
echo "Construyendo Rules Sync Service..."
cd Rules.Sync.Service/Rules.Sync.Service 
docker build -t ccs-rules-sync-service:latest .
cd ../..
```

### 1.6. Dashboard de Gestión (Node.js)

```bash
echo "Construyendo Dashboard de Gestión..."
cd dashboard-gestion
docker build -t ccs-dashboard-gestion:latest .
cd ..
```

## 2. Despliegue en Kubernetes

Todos los siguientes comandos deben ejecutarse desde el directorio `k8s-manifests`. El orden de aplicación es importante para asegurar que las dependencias se creen primero.

```bash
cd k8s-manifests
```

### 2.1. Creación de la Infraestructura Base

```bash
# 1. Crear el Namespace para aislar los recursos
kubectl apply -f 00-namespace.yaml

# 2. Aplicar las configuraciones y secretos
kubectl apply -f 03-config.yaml

# 3. Desplegar Zookeeper (dependencia de Kafka)
kubectl apply -f 06-zookeeper.yaml

# 4. Desplegar Kafka y su servicio
kubectl apply -f 04-kafka.yaml

# 5. Desplegar Redis y su servicio
kubectl apply -f 05-redis-deployment.yaml

# 6. Ejecutar el Job para crear los tópicos de Kafka.
#    Se elimina primero por si ya existía de una ejecución anterior, ya que los Jobs son inmutables.
kubectl delete job kafka-topic-initializer -n ccs-system --ignore-not-found=true
kubectl apply -f 08-kafka-init-job.yaml
```

### 2.2. Despliegue de las Aplicaciones

```bash
# 7. Desplegar ApiGateway y su servicio
kubectl apply -f 01-apigateway-deployment.yaml
kubectl apply -f 02-apigateway-service.yaml

# 8. Desplegar ManagementApi y su servicio (asumiendo archivos 10 y 11)
kubectl apply -f 11-management-api-deployment.yaml

# 9. Desplegar Stream Processor
kubectl apply -f 07-stream-processor-deployment.yaml

# 10. Desplegar Action Orchestrator
kubectl apply -f 09-action-orchestrator-deployment.yaml
```

---

## Justificación: Disponibilidad y Escalabilidad

Esta arquitectura está diseñada para asegurar la continuidad operativa y permitir un crecimiento elástico del sistema. Gracias al desacoplamiento mediante Kafka, el uso de microservicios y la orquestación con Kubernetes, se garantizan los pilares fundamentales:

| Pilar | Componente | Mecanismo de Garantía | Configuración de K8s / Patrón |
|-------|------------|---------------------|--------------------------------|
| **Escalabilidad (Aplicación)** | API Gateway | Desacoplamiento (Envío No Bloqueante a Kafka) y Replicación Horizontal | `replicas: 3` (Inicial), Horizontal Pod Autoscaler (HPA) basado en CPU |
| **Disponibilidad (Aplicación)** | API Gateway | Load Balancer distribuye la carga. Si una réplica falla, las otras continúan | Service tipo LoadBalancer, Liveness/Readiness Probes |
| **Escalabilidad (Procesamiento)** | Stream Processor | Consumo paralelo de particiones Kafka → aumenta throughput agregando réplicas | HPA basado en Kafka Lag (más eficiente que CPU), `replicas: 3` |
| **Disponibilidad (Procesamiento)** | Stream Processor | Kafka asegura re-entrega (**At-least-once**) ante fallos | Consumer Group único por app, Probes de salud |
| **Escalabilidad (Caché)** | Redis | Minimiza acceso a BD transaccional → soporta miles de lecturas/s | Redis Cluster (producción), Service ClusterIP |
| **Disponibilidad (Mensajería)** | Kafka | Replicación del log y persistencia de mensajes | Brokers replicados (producción), PVC para durabilidad |
| **Disponibilidad (Acción)** | Action Orchestrator | Independencia de fallos en notificaciones | Retry Policies, Circuit Breaker, Dead Letter Queue |

---

## Modelo Entidad‑Relación y Escalabilidad de la Base de Datos

El modelo E/R se centra en datos **administrativos**:

- Vehículos
- Usuarios
- Dispositivos
- Propietarios
- Reglas de negocio

📌 La telemetría **no** se almacena en la base de datos transaccional.  
En su lugar:

| Tipo de Dato | Almacenamiento | Justificación |
|--------------|----------------|---------------|
| Telemetría histórica | Data Lake vía Trino | Escalabilidad ilimitada y consultas masivas |
| Configuración del sistema | PostgreSQL (OLTP) | Rendimiento óptimo en operaciones CRUD |

➡ Esto evita la saturación de la base transaccional y asegura la rápida consulta de datos en el Dashboard, incluso ante alto volumen de señales.

---

## Observabilidad

La observabilidad garantiza que se cumplan los objetivos de disponibilidad y rendimiento:

| Herramienta | Propósito |
|------------|-----------|
| Prometheus | Métricas de rendimiento, alertas por aumento de latencia o fallas |
| Grafana | Visualización del comportamiento del sistema |
| Logs centralizados (ELK o Loki opcional) | Troubleshooting y auditoría |

Monitorear la infraestructura permite identificar cuellos de botella y escalar automáticamente antes de que afecte a los usuarios.

---

## Justificación de la Arquitectura: Sistema de Telemetría Camelot

Esta arquitectura fue diseñada para cumplir con dos objetivos críticos:

1️⃣ Procesar telemetría de manera **ultrarrápida** y con **baja latencia**
- **500 peticiones en < 2 segundos**

2️⃣ Garantizar **escalabilidad horizontal ilimitada**
- Capacidad para soportar el crecimiento de flotas vehiculares y dispositivos IoT

La clave: una **Arquitectura Orientada a Eventos (EDA)** con procesamiento de streams en tiempo real.

---

### 1. Núcleo de Rendimiento: Event‑Driven Architecture (EDA)

El desacoplamiento mediante Kafka permite que los productores respondan rápido y el procesamiento ocurra de forma asíncrona con baja latencia.

| Componente | Rol Estratégico | Justificación Técnica |
|------------|----------------|----------------------|
| **API Gateway** | Punto de Entrada Unificado y Caching | Retorna `202 Accepted` inmediatamente tras validar y encolar eventos → respuesta casi instantánea |
| **Event Bus (Kafka)** | Buffer de Carga y Durabilidad | Desacopla procesamiento → absorbe picos sin afectar servicios |
| **Stream Processor** | Procesamiento de Reglas en Tiempo Real | Kafka Streams ejecuta lógica sobre los flujos → milisegundos de latencia asegurada |

> Este pipeline garantiza el cumplimiento del **SLA de < 2s**.

---

### 2. Servicios de Soporte Desacoplados

Estos servicios aseguran que la capa crítica se mantenga ligera y optimizada solo para telemetría.

| Componente | Rol Estratégico | Justificación Técnica |
|------------|----------------|----------------------|
| **Cache (Redis)** | Latencia Ultra‑Baja | Consultas en **sub‑milisegundos**, evita presión sobre PostgreSQL |
| **Rules Sync Service** | Consistencia de Reglas en Memoria | Mantiene Redis sincronizado con cambios en PostgreSQL → reglas siempre actualizadas |
| **Action Orchestrator** | Ejecución de Acciones | Aísla impactos de integraciones externas (notificaciones, etc.) |

---

### 3. Persistencia, Gestión y Observabilidad

La arquitectura separa procesamiento crítico de telemetría del almacenamiento histórico y la gestión administrativa.

| Componente | Rol Estratégico | Justificación Técnica |
|------------|----------------|----------------------|
| **Data Lake** | Trazabilidad e Histórico de Telemetría | Almacena grandes volúmenes → consultas analíticas y ML |
| **PostgreSQL** | Source of Truth Administrativo | Transaccionalidad y consistencia de datos esenciales |
| **Monitoreo y Observabilidad** | Garantía de SLA & Auto‑Scaling | Métricas de latencia, errores, throughput → escalado automático |
| **Dashboard & App Interna** | Gestión Humana del Sistema | Operaciones CRUD de gestión y visualización histórica |

---

Esta justificación refuerza que **cada componente cumple un propósito específico**
para lograr **baja latencia**, **alta disponibilidad**, y **escalabilidad elástica** en un entorno IoT crítico.

---