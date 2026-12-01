# Industrial IoT Monitoring System

A C# and ASP.NET Core Web API project that simulates industrial machine monitoring through sensor readings. The system generates temperature, humidity and pressure data, evaluates machine operating conditions, detects sensor faults and exposes machine information through REST API endpoints.

This project is being developed as a practical learning and portfolio project to explore C#, object-oriented programming, backend development, REST APIs and database integration.

## Project Objectives

- Simulate industrial machines and sensor readings without requiring physical hardware.
- Monitor temperature, humidity and pressure.
- Classify machine operating conditions.
- Detect invalid sensor readings and sensor faults.
- Expose machine data through REST API endpoints.
- Develop database functionality for storing machine information and historical readings.
- Build a foundation for a future industrial monitoring dashboard.

## Technologies and Tools

| Category | Technology / Tool |
|---|---|
| Programming Language | C# |
| Framework | .NET 10 |
| Backend | ASP.NET Core Web API |
| API Architecture | Minimal APIs |
| API Documentation & Testing | Swagger UI / Swashbuckle |
| Database (Learning & Planned Integration) | SQLite |
| ORM (Planned) | Entity Framework Core |
| Code Editor | Visual Studio Code |
| Development Environment | Ubuntu 24.04 (WSL2) |
| Operating System | Windows 10 |
| Version Control | Git / GitHub |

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
└── IndustrialIoT.API/
    ├── Program.cs
    ├── Properties/
    ├── industrial_iot.db
    └── IndustrialIoT.API.csproj
```

*The database file is part of the SQLite learning setup; persistent API integration is still under development.*

## System Architecture

```text
+---------------------------+
|     Sensor Simulator      |
|                           |
| Temperature Sensor        |
| Humidity Sensor           |
| Pressure Sensor           |
+-------------+-------------+
              |
              v
+---------------------------+
|       MachineMonitor      |
|                           |
| Machine Management       |
| Sensor Readings          |
| Status Evaluation        |
| Fault Validation         |
+-------------+-------------+
              |
              v
+---------------------------+
|    ASP.NET Core Web API   |
|                           |
| GET /api/machines         |
| GET /api/machines/{id}    |
| GET /api/machines/{id}/status |
| POST /api/machines/{id}/refresh |
+-------------+-------------+
              |
              v
+---------------------------+
|       JSON Responses      |
|                           |
| Swagger UI / API Clients  |
+---------------------------+
```

## Features Implemented

### 1. Sensor Simulation

Three sensor classes generate simulated industrial readings:

- Temperature Sensor
- Humidity Sensor
- Pressure Sensor

Readings are generated using C# `Random` and `Math.Round()`.

All readings are simulated and are not measurements from physical industrial equipment.

### 2. Object-Oriented Programming

Implemented OOP concepts include:

- Classes and objects
- Constructors
- Properties and encapsulation
- Methods
- Interfaces
- Enums
- Constructor injection
- Lists and collections

The `ISensor` interface provides a common structure for different sensor implementations.

### 3. Machine Monitoring

The `MachineMonitor` class manages multiple machine instances.

Each machine contains:

- Machine ID
- Temperature
- Humidity
- Pressure
- Operating status

### 4. Machine Status Classification

Machines are classified based on temperature readings:

| Temperature | Machine Status |
|---|---|
| Below 60 °C | Normal |
| 60–79.9 °C | Warning |
| 80 °C and above | Alert |
| Invalid sensor readings | SensorFault |

Sensor validation includes:

- Temperature below 0 °C
- Humidity below 0% or above 100%
- Pressure at or below 0

These are simplified simulation rules for this project, not universal industrial sensor specifications.

### 5. REST API Development

An ASP.NET Core Web API was created and connected to the SensorSimulator project.

The API uses Minimal APIs and dependency injection to access machine data.

Implemented endpoints:

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/machines` | Retrieve all machines |
| GET | `/api/machines/{id}` | Retrieve an individual machine |
| GET | `/api/machines/{id}/status` | Retrieve an individual machine's status |
| POST | `/api/machines/{id}/refresh` | Generate new sensor readings and update machine status |

### 6. API Testing

Swagger UI is configured for API documentation and testing.

Tested functionality includes:

- Retrieving all machine records.
- Retrieving individual machine information.
- Retrieving machine operating status.
- Refreshing sensor readings.
- Handling non-existent machine IDs with HTTP 404.
- Returning successful requests with HTTP 200.

Example JSON response:

```json
{
  "machineID": "MACHINE-001",
  "temperature": 72.3,
  "humidity": 42.8,
  "pressure": 46.0,
  "status": "Warning",
  "errors": []
}
```

## Development Progress

- [x] Create C# console-based sensor simulator.
- [x] Implement temperature, humidity and pressure sensors.
- [x] Implement machine management.
- [x] Implement sensor validation and fault detection.
- [x] Implement machine status classification.
- [x] Create ASP.NET Core Web API.
- [x] Configure Swagger UI.
- [x] Connect SensorSimulator to the API through a project reference.
- [x] Implement GET endpoints for machine information.
- [x] Implement POST endpoint for refreshing sensor readings.
- [x] Test API responses using Swagger UI.
- [ ] Complete SQLite fundamentals and SQL exercises.
- [ ] Integrate SQLite with the Web API.
- [ ] Implement Entity Framework Core.
- [ ] Store machine information and historical sensor readings.
- [ ] Implement automatic sensor refreshing.
- [ ] Develop an industrial monitoring dashboard.
- [ ] Implement alerts and notifications.
- [ ] Add project documentation and deployment instructions.

## Running the Project

### Requirements

- .NET 10 SDK
- Visual Studio Code
- Ubuntu on WSL2 (or another supported .NET environment)

### 1. Clone the repository

```bash
git clone https://github.com/syamilshafie22-tech/Industrial_IoT_Monitoring
cd IndustrialIoT
```

### 2. Run the Sensor Simulator

```bash
cd SensorSimulator
dotnet run
```

### 3. Run the Web API

Open another terminal:

```bash
cd IndustrialIoT/IndustrialIoT.API
dotnet run
```

### 4. Access Swagger UI

Open the local URL displayed in the terminal, followed by:

```text
/swagger
```

Use Swagger UI to explore and test the available API endpoints.

## Learning Outcomes

Through this project, I am developing practical experience in:

- C# programming and .NET development.
- Object-oriented programming principles.
- Interface-based design.
- Dependency injection.
- REST API development.
- HTTP methods and response codes.
- JSON data serialization.
- LINQ and collection operations.
- Exception handling and sensor validation.
- SQL and relational database fundamentals.

## Future Improvements

The long-term goal is to develop this into a more complete Industrial IoT monitoring application with:

- Persistent machine and sensor data storage.
- Historical sensor data analysis.
- Real-time or periodic sensor updates.
- Interactive machine monitoring dashboard.
- Visual charts for temperature, humidity and pressure.
- Automated warning and alert notifications.
- Potential integration with physical IoT hardware such as ESP32.

---

**Project Status:** In Development

**Project Type:** Industrial IoT Simulation / Backend Development

**Primary Technologies:** C#, .NET 10, ASP.NET Core Web API, SQLite and Entity Framework Core.
