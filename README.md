# Neva Tirzah Prison Management System

This project is a Prison Management System for the women's prison "Neva Tirzah." The system is built using .NET and provides various functionalities to manage prisoners, staff, and daily operations within the prison.

## Table of Contents

- [Features](#features)
- [Technologies Used](#technologies-used)
- [Getting Started](#getting-started)
- [Installation](#installation)
- [Usage](#usage)
- [Contributing](#contributing)

## Features

- **Resident Management**: Add, update, and delete resident master records.
- **Resident files**: Search residents and maintain extended identification, custody, sentence, program, and work details.
- **Discipline reports**: Record incident facts, procedural/welfare checks, review status, and follow-up actions.
- **Staff Management**: Manage staff details and roles.
- **Rehabilitation programs**: Manage schedules, moderators, and capacity.

## Technologies Used

- **Framework**: .NET 6
- **Database**: SQLite
- **Management page**: ASP.NET Core static web UI
- **API documentation**: Swagger UI

## Getting Started

To get a local copy of the project up and running, follow these steps.

### Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)

### Installation

1. **Clone the repository:**

    ```bash
    git clone https://github.com/SaraToprowitch/NevaTirzhaPrisoner.git
    cd NevaTirzhaPrisoner
    ```

2. **Run the application:**

    ```bash
    dotnet run --project NeveTirzhaPrisoner/NeveTirzhaPrisoner.API.csproj
    ```

    The application runs in the Development environment from its launch profile. SQLite tables for resident files and reports are created or added automatically on startup.

3. **Open the management dashboard:**

    Browse to [http://localhost:5290](http://localhost:5290) to manage residents, staff, and rehabilitation programs.

## Usage

The Residents page includes name/ID/ADC search and gender/status filters, with links to each linked dossier. Use **Discipline reports** to create, review, and update reports. Data is stored in the local SQLite database.

To explore the underlying API, open [http://localhost:5290/swagger](http://localhost:5290/swagger).

### Development-only safety notice

This application currently has no authentication, authorization, encryption-at-rest policy, or production audit controls. It intentionally refuses to start outside the Development environment. Use fictional/test data only; do not enter real resident, custody, incident, or staff information. The Development environment setting is not an access-control mechanism.

## Contributing

We welcome contributions to improve the Neva Tirzah Prison Management System! To contribute:

1. Fork the repository.
2. Create a new branch (`git checkout -b feature/YourFeature`).
3. Commit your changes (`git commit -m 'Add some feature'`).
4. Push to the branch (`git push origin feature/YourFeature`).
5. Open a pull request.

## Contact

For any questions or concerns, please contact:

**Sara Toporowitch**  
Email: [s0534107064@gmail.com](mailto:s0534107064@gmail.com)

---

© 2024 Sara Toprowitch. All rights reserved.
