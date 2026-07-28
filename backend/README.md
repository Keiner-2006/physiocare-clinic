# FisioTrack API 🩺

[![.NET](https://img.shields.io/badge/.NET-8.0-512bd4.svg)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

A robust, enterprise-ready API for managing physiotherapy clinics. This backend handles complex scheduling logic, clinical documentation, and role-based access control.

## 🚀 Technical Stack
- **Framework:** .NET 8.0 (REST API)
- **ORM:** Entity Framework Core
- **Database:** Microsoft SQL Server
- **Architecture:** Repository Pattern & Service Layer (Clean Architecture inspired)
- **Auth:** JWT (JSON Web Tokens) for secure endpoints.

## ✨ Key Features
- **Patient Management:** Comprehensive clinical records, allergy tracking, and medical history.
- **Dynamic Scheduling:** Conflict-free appointment booking for multiple therapists and specialized rooms.
- **Treatment Plans:** Automated management for multi-session physical therapy programs.
- **Clinical Documents:** Secure handling of PDF and image-based medical records.
- **Role-Based Access Control (RBAC):** Distinct permissions for Administrators, Therapists, and Receptionists.

## 🛠️ Project Structure
- `FisioTrackWeb/Data`: DbContext configuration, Entity mappings, and Migrations.
- `FisioTrackWeb/Controllers`: RESTful API Endpoints organized by business domain.
- `FisioTrackWeb/Model`: Strong-typed Entity definitions.
- `FisioTrackWeb/appsettings.json`: Configuration for Database connections and Secrets.

## ⚙️ Getting Started

1. **Clone the repository:**
   ```bash
   git clone https://github.com/Keiner-2006/Backend_FisioTrack.git
   ```

2. **Configure Database:**
   Update the connection string in `appsettings.json` to point to your local SQL Server instance.

3. **Apply Migrations:**
   ```bash
   dotnet ef database update
   ```

4. **Run the API:**
   ```bash
   dotnet run --project FisioTrackWeb
   ```

## 🛤️ Roadmap
- [ ] Implement Dapper for high-performance reporting queries.
- [ ] Add Unit Testing using xUnit and Moq.
- [ ] Dockerize the environment for easy deployment.
- [ ] Integrate Swagger/OpenAPI documentation.

## 📄 License
This project is licensed under the MIT License.
