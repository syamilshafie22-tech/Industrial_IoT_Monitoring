# Industrial IoT Monitoring System

A C# and ASP.NET Core Web API project that simulates industrial machine sensor readings, monitors machine conditions, and stores sensor data in a SQLite database.

The project demonstrates object-oriented programming, REST API development, database integration, and sensor monitoring concepts.

## Project Overview

The Industrial IoT Monitoring System simulates multiple industrial machines equipped with temperature, humidity, and pressure sensors.

The system can:
- Generate simulated sensor readings.
- Monitor machine operating conditions.
- Detect abnormal sensor readings and sensor faults.
- Classify machine status based on temperature thresholds.
- Store machine information and sensor history in SQLite.
- Retrieve machine information through REST API endpoints.
- Refresh sensor readings and persist new records.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application development |
| .NET 10 | Development platform |
| ASP.NET Core Minimal API | REST API development |
| Entity Framework Core 10 | Database operations and ORM |
| SQLite | Relational database |
| Swagger / OpenAPI | API documentation and testing |
| VS Code | Development environment |
| Ubuntu on WSL | Development environment |
| Git & GitHub | Version control |

## System Architecture

```text
+---------------------------+
|      SensorSimulator      |
|                           |
|  Temperature Sensor       |
|  Humidity Sensor          |
|  Pressure Sensor          |
|                           |
|  Machine Monitoring      |
+-------------+-------------+
              |
              v
+---------------------------+
|    IndustrialIoT.API      |
|                           |
|  ASP.NET Core Minimal API |
|                           |
|  Machine Endpoints        |
|  Sensor Reading Endpoints |
|  Refresh Operations      |
+-------------+-------------+
              |
              v
+---------------------------+
|    Entity Framework Core  |
+-------------+-------------+
              |
              v
+---------------------------+
|       SQLite Database     |
|                           |
|  Machines                 |
|  SensorReadings           |
+---------------------------+
```

## Project Structure

```text
IndustrialIoT/
│
├── SensorSimulator/
│   ├── Program.cs
│   ├── Machine.cs
│   ├── MachineMonitor.cs
│   ├── MachineStatus.cs
│   ├── ISensor.cs
│   ├── TemperatureSensor.cs
│   ├── HumiditySensor.cs
│   └── PressureSensor.cs
│
├── IndustrialIoT.API/
│   ├── Data/
│   │   └── AppDbContext.cs
│   │
│   ├── Models/
│   │   ├── Machine.cs
│   │   └── SensorReading.cs
│   │
│   ├── Migrations/
│   │
│   ├── Program.cs
│   ├── industrial_iot.db
│   └── IndustrialIoT.API.csproj
│
└── README.md
```

## Implemented Features

### 1. Sensor Simulation

Three sensor types simulate industrial machine readings:

- Temperature sensor
- Humidity sensor
- Pressure sensor

Each machine has its own sensor instances and can generate new readings.

### 2. Machine Status Monitoring

Machine status is determined using temperature thresholds.

| Temperature | Status |
|---|---|
| Below 60°C | Normal |
| 60°C – 79.9°C | Warning |
| 80°C and above | Alert |

The simulator also validates sensor readings and identifies invalid readings as sensor faults.

Supported machine statuses:

- Unknown
- Normal
- Warning
- Alert
- SensorFault

### 3. Database Integration

Entity Framework Core connects the ASP.NET Core API to SQLite.

The database contains two main tables:

**Machines**

Stores machine information:
- Machine ID
- Machine name
- Current status

**SensorReadings**

Stores historical sensor information:
- Reading ID
- Machine ID
- Temperature
- Humidity
- Pressure
- Reading status
- Reading timestamp

The database uses a one-to-many relationship: one machine can have multiple sensor readings.

### 4. REST API Endpoints

The API currently supports the following endpoints:

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/machines` | Retrieve all machines |
| GET | `/api/machines/{id}` | Retrieve machine details and recent readings |
| GET | `/api/machines/{id}/status` | Retrieve machine status |
| GET | `/api/machines/{id}/readings` | Retrieve sensor reading history |
| POST | `/api/machines/{id}/refresh` | Generate new readings and save them to the database |

### 5. Sensor History and Validation

The sensor history endpoint supports an optional `limit` query parameter.

Examples:

```http
GET /api/machines/1/readings
GET /api/machines/1/readings?limit=2
```

Features:
- Returns the newest readings first.
- Defaults to 10 readings.
- Supports limits between 1 and 100.
- Returns HTTP 400 for invalid limits.
- Returns HTTP 404 when the requested machine does not exist.
- Returns an empty array when a machine exists but has no readings.

### 6. Sensor Refresh and Database Updates

The refresh endpoint:

1. Retrieves the requested machine from SQLite.
2. Finds the corresponding simulated machine.
3. Generates new sensor readings.
4. Validates readings and determines machine status.
5. Updates the machine's current status.
6. Inserts a new sensor reading record.
7. Saves the changes using Entity Framework Core.

Example:

```http
POST /api/machines/1/refresh
```

## Installation and Setup

### Prerequisites

- .NET 10 SDK
- Visual Studio Code or another C# IDE
- SQLite

### 1. Clone the repository

```bash
git clone https://github.com/syamilshafie22-tech/IndustrialIoT.git

cd IndustrialIoT
```

### 2. Restore dependencies

```bash
cd IndustrialIoT.API

dotnet restore
```

### 3. Configure the SQLite database

The application uses `industrial_iot.db` in the API project directory.

For a new database, create the required tables using SQLite:

```sql
CREATE TABLE Machines (
    MachineId INTEGER PRIMARY KEY,
    MachineName TEXT NOT NULL,
    Status TEXT NOT NULL
);

CREATE TABLE SensorReadings (
    ReadingId INTEGER PRIMARY KEY AUTOINCREMENT,
    MachineId INTEGER NOT NULL,
    Temperature REAL NOT NULL,
    Humidity REAL NOT NULL,
    Pressure REAL NOT NULL,
    Status TEXT NOT NULL,
    ReadingTime TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (MachineId)
        REFERENCES Machines(MachineId)
);

CREATE INDEX IX_SensorReadings_MachineId
ON SensorReadings(MachineId);
```

Add initial machine records if required:

```sql
INSERT INTO Machines (MachineName, Status)
VALUES
    ('MACHINE-001', 'Unknown'),
    ('MACHINE-002', 'Unknown'),
    ('MACHINE-004', 'Unknown');
```

The current baseline migration was created for an existing database schema. For a fresh database, create the tables and index before applying that migration.

### 4. Run the API

```bash
dotnet run
```

Open the Swagger UI using the local URL displayed in the terminal, followed by `/swagger`.

Example:

```text
http://localhost:5248/swagger
```

The port may differ depending on your launch configuration.

## Testing

The API has been tested through Swagger UI.

Verified functionality includes:

- Retrieving all machine records.
- Retrieving individual machine information.
- Retrieving machine status.
- Retrieving historical sensor readings.
- Sorting readings by timestamp.
- Applying reading limits.
- Rejecting invalid limit values with HTTP 400.
- Returning HTTP 404 for nonexistent machines.
- Returning empty arrays for machines without sensor history.
- Generating new sensor readings.
- Updating machine status in SQLite.
- Persisting new sensor reading records.

## Skills Demonstrated

- C# programming and object-oriented design
- Classes, interfaces, constructors and enums
- Dependency injection
- Sensor simulation and data validation
- ASP.NET Core Minimal API
- RESTful API development
- Entity Framework Core
- SQLite database design
- One-to-many relationships
- Asynchronous database operations
- LINQ queries
- HTTP status codes and error handling
- Swagger API testing
- Git and GitHub

## Future Improvements

Planned enhancements:

- [ ] Implement pagination for sensor history.
- [ ] Add a web-based monitoring dashboard.
- [ ] Display historical sensor readings using charts.
- [ ] Implement configurable machine alert thresholds.
- [ ] Add real-time monitoring and notifications.
- [ ] Integrate physical IoT hardware such as ESP32 sensors.
- [ ] Explore MQTT for real-world sensor communication.
- [ ] Add automated unit and integration tests.

## Project Status

**Currently implemented:** Sensor simulation, machine monitoring, ASP.NET Core REST API, SQLite database integration, EF Core operations, and sensor history retrieval.

The project is under active development, with dashboard development and real hardware integration planned for future stages.
