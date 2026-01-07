# Microservicio de Pagos (Payments)

Microservicio responsable del procesamiento de pagos dentro de la arquitectura de microservicios ABC. Implementado siguiendo los principios de Clean Architecture con .NET 10.

## Tabla de Contenidos

1. [Descripcion General](#descripcion-general)
2. [Arquitectura](#arquitectura)
3. [Requisitos Previos](#requisitos-previos)
4. [Configuracion](#configuracion)
5. [Ejecucion](#ejecucion)
6. [Endpoints de la API](#endpoints-de-la-api)
7. [Flujo de Eventos](#flujo-de-eventos)
8. [Esquemas de Mensajeria](#esquemas-de-mensajeria)

---

## Descripcion General

Este microservicio es **reactivo** (event-driven). No expone un endpoint HTTP para crear pagos directamente. En su lugar, escucha eventos `OrderCreated` desde RabbitMQ, procesa el pago de forma automatica y publica el resultado (`PaymentApproved` o `PaymentRejected`) de vuelta al bus de mensajes.

### Responsabilidades

- Recibir eventos de ordenes creadas
- Crear intenciones de pago
- Procesar y validar pagos (simulado)
- Notificar el resultado del pago a otros servicios

---

## Arquitectura

El proyecto sigue Clean Architecture con las siguientes capas:

```
payments-microservice-clean-arch/
├── Core/
│   ├── Domain/
│   │   ├── Entities/          # Payment.cs
│   │   └── Interfaces/        # IPaymentRepository.cs, IMessageBusClient.cs
│   └── Application/
│       ├── DTOs/              # PaymentReadDto.cs, OrderEventDto.cs
│       └── Services/          # PaymentService.cs
├── Infrastructure/
│   ├── Persistence/           # MongoDbContext.cs, PaymentRepository.cs
│   └── Messaging/             # MessageBusClient.cs, MessageBusSubscriber.cs
└── API/
    └── Controllers/           # PaymentsController.cs
```

---

## Requisitos Previos

- .NET 10 SDK
- Docker y Docker Compose
- Infraestructura base corriendo (MongoDB, RabbitMQ)

### Servicios Externos Requeridos

| Servicio        | Puerto Externo | Nombre del Contenedor |
| --------------- | -------------- | --------------------- |
| MongoDB (Pagos) | 27019          | payments_mongodb      |
| RabbitMQ        | 5672 / 15672   | shared_rabbitmq       |

---

## Configuracion

### Variables de Entorno (Docker)

| Variable                             | Descripcion                  | Valor por Defecto                                                                     |
| ------------------------------------ | ---------------------------- | ------------------------------------------------------------------------------------- |
| `ConnectionStrings__MongoConnection` | Cadena de conexion a MongoDB | `mongodb://admin:Your_password123@payments_mongodb:27017/PaymentsDb?authSource=admin` |
| `RabbitMQHost`                       | Host de RabbitMQ             | `shared_rabbitmq`                                                                     |
| `RabbitMQPort`                       | Puerto de RabbitMQ           | `5672`                                                                                |
| `RabbitMQUser`                       | Usuario de RabbitMQ          | `admin`                                                                               |
| `RabbitMQPassword`                   | Contrasena de RabbitMQ       | `Your_password123`                                                                    |

### Configuracion Local (appsettings.Development.json)

Para desarrollo local, el servicio se conecta a:

- MongoDB: `localhost:27019`
- RabbitMQ: `localhost:5672`

---

## Ejecucion

### Desarrollo Local

```bash
dotnet run
```

El servicio estara disponible en: `http://localhost:5120`

### Docker

```bash
docker compose -f payments.docker-compose.yml up --build
```

El servicio estara disponible en: `http://localhost:5003`

### Puertos

| Ambiente           | Puerto Externo | Puerto Interno |
| ------------------ | -------------- | -------------- |
| Local (dotnet run) | 5120           | -              |
| Docker             | 5003           | 8080           |

---

## Endpoints de la API

### GET /api/Payments

Obtiene el historial de todos los pagos procesados.

**Respuesta Exitosa (200):**

```json
[
  {
    "id": "695e905338345be920d8667e",
    "orderId": "695e90549b728813fc1f103d",
    "userId": "475df100-c5a8-4cee-bb9c-929668c19e1b",
    "totalAmount": 99.99,
    "status": "Approved",
    "createdAt": "2026-01-07T16:56:51.026Z"
  }
]
```

### GET /api/Payments/health

Verifica si el microservicio esta en ejecucion.

**Respuesta:** `Payments Service is Up and Running`

### GET /api/Payments/status

Devuelve informacion del estado del servicio.

**Respuesta:**

```json
{
  "service": "Payments",
  "status": "Active",
  "time": "2026-01-07T17:00:00Z"
}
```

### Documentacion Interactiva

Disponible en: `/scalar/v1`

---

## Flujo de Eventos

```
[Orders Service] ---> (OrderCreated) ---> [RabbitMQ]
                                              |
                                              v
                                    [Payments Service]
                                              |
                                    1. Crea pago (Pending)
                                    2. Procesa pago
                                    3. Actualiza estado
                                              |
                                              v
                                         [RabbitMQ]
                                              |
                   (PaymentApproved) <------- o -------> (PaymentRejected)
                                              |
                                              v
                                    [Orders Service]
```

---

## Esquemas de Mensajeria

### Evento Entrante: OrderCreated

```json
{
  "Event": "OrderCreated",
  "OrderId": "695e90549b728813fc1f103d",
  "UserId": "475df100-c5a8-4cee-bb9c-929668c19e1b",
  "TotalAmount": 99.99
}
```

### Evento Saliente: PaymentApproved / PaymentRejected

```json
{
  "Event": "PaymentApproved",
  "OrderId": "695e90549b728813fc1f103d",
  "UserId": "475df100-c5a8-4cee-bb9c-929668c19e1b",
  "TotalAmount": 99.99
}
```

---

## Tecnologias Utilizadas

- .NET 10
- MongoDB Driver 3.1.0
- RabbitMQ.Client 6.8.1
- Scalar (Documentacion API)

---

## Autor

Cesar Andres Pereira Bernal  
cesar@manybuildsolutions.com
