# Warehouse Management System API 📦

> This project was created with the idea of helping businesses manage their warehouses seamlessly.

This is a robust RESTful Web API built with **ASP.NET Core**, designed to handle the core operations of warehouse inventory management. It provides a clean architecture, reliable data validation, and connects to a NoSQL database.

## 🚀 Features

* **CRUD Operations:** Create, Read, Update, and Delete products from the inventory.
* **Data Validation:** Implemented strict input validation using **FluentValidation** (e.g., ensuring prices and quantities are non-negative).
* **Object Mapping:** Clean separation between database models and API responses using **Mapster** DTOs.
* **Health Checks:** Built-in API monitoring to instantly verify the system's status and database connectivity.
* **Unit Testing:** Includes comprehensive positive and negative test scenarios using **xUnit** and **Moq** to ensure business logic reliability.

## 🛠️ Tech Stack

* **Framework:** .NET 8 (ASP.NET Core Web API)
* **Database:** MongoDB
* **Validation:** FluentValidation
* **Mapping:** Mapster
* **Testing:** xUnit, Moq
* **Documentation:** Swagger / OpenAPI

## ⚙️ How to Run Locally

1. Ensure you have **MongoDB** installed and running on your machine (default port `27017`).
2. Clone this repository.
3. Open the solution in Visual Studio.
4. Set `Warehouse.API` as the startup project.
5. Press `F5` to run. The Swagger UI will open automatically for easy API testing!
