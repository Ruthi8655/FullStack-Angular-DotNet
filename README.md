# Chinese Auction Management System

A robust Full-Stack application designed for managing Chinese Auction events. The system features a modern user interface for participants and a comprehensive administrative dashboard for real-time auction management and live prize draws.

## Tech Stack

### **Frontend**
* **Angular (Modern Version):** Built with TypeScript and RxJS for reactive state management.
* **Modern Testing Suite:** Utilizing **Vitest** and **Jsdom** for fast, reliable unit testing.
* **Component-Based Architecture:** Modular design ensuring scalability and clean code separation.

### **Backend**
* **.NET Core 8 Web API:** Utilizing a clean Layered Architecture (BLL, DAL).
* **Entity Framework Core 9:** Implementing a Code-First approach for database management.
* **SQL Server:** Reliable relational data storage.

### **Security & Tools**
* **JWT Bearer Authentication:** Secure role-based access control (Admin/User).
* **BCrypt.Net:** Professional password hashing for sensitive data protection.
* **AutoMapper:** Automated object-to-object mapping between Models and DTOs.
* **Swagger (Swashbuckle):** Interactive API documentation and testing interface.

## Core Features

### For Users
* **Interactive Gift Catalog:** Browse and filter gifts by name or donor.
* **Real-time Statistics:** Displays the number of tickets purchased for each gift directly on the card.
* **Donor Showcase:** A gallery view displaying sponsors and their logos.
* **Simulated Checkout Process:** A dynamic shopping cart system where users can add tickets and "confirm" their purchase, transitioning items from draft to final entry status.

### For Administrators
* **Live Prize Draw:** An automated logic that randomly selects a winner from the pool of confirmed ticket holders for a specific gift.
* **Management Dashboard:** Dedicated interfaces for managing donors and catalog items (Full CRUD).
* **Access Security:** Protected administrative routes using Angular Guards and role-based JWT logic.


## Setup & Installation

1. **Clone the repository.**
2. **Database:** Update the connection string in `appsettings.json` and run `Update-Database` using EF Core Tools.
3. **Backend:** Launch the .NET project; Swagger will open automatically at `/swagger`.
4. **Frontend:** Run `npm install` followed by `ng serve` in the client directory.
5. **Testing:** Run `npm test` to execute the Vitest suite.
