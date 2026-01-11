# Sales Analytics Backend API

A production-ready backend system for ingesting large CSV-based sales data, storing it in a normalized MySQL database, and exposing analytical APIs with caching, logging, and refresh mechanisms.

---

## 🚀 Features

- Large CSV ingestion using streaming & batch processing
- Normalized MySQL database design
- Transaction-safe, idempotent data loading
- Manual and scheduled data refresh
- Revenue analytics APIs
- In-memory / Redis-ready caching
- Centralized logging with Serilog
- Global exception handling
- Health check endpoint
- Production-oriented architecture

---

⚡ **Caching Strategy**

- Revenue APIs are cached using IMemoryCache

- Cache keys are parameterized by date range

- Cache invalidation happens automatically after successful data refresh

- Redis support can be enabled via configuration

🧵 **Background Job**

- A hosted background service triggers periodic data refresh

- Reuses the same ingestion logic as manual refresh

- Prevents concurrent refresh execution

❗ **Error Handling**

Centralized global exception middleware

- Consistent JSON error responses

- No sensitive data leakage

- Errors logged via Serilog

🧪**Testing Strategy**

- CSV ingestion tested with sample data

- Database validation using SQL queries

- API testing via Swagger/Postman

- Cache hit/miss behavior verified manually

## 🏗️ Architecture Overview

CSV File
↓
CsvDataLoaderService
↓
CsvBatchInserter (Transactional)
↓
MySQL (Normalized Tables)
↓
RevenueRepository (SQL Aggregations)
↓
RevenueService (Caching Layer)
↓
REST APIs


---

## 🗄️ Database Design

### Tables
- `customers`
- `products`
- `orders`
- `order_items`
- `data_refresh_logs`

### Design Principles
- Fully normalized schema
- Foreign key relationships
- Indexed columns for analytics
- Idempotent inserts using unique keys

---

## ⚙️ Tech Stack

- **Backend:** ASP.NET Core Web API
- **Database:** MySQL
- **ORM:** Dapper
- **Caching:** IMemoryCache (Redis-ready)
- **Logging:** Serilog
- **CSV Parsing:** CsvHelper

---



## 📦 Prerequisites

- .NET SDK 7.0+
- MySQL 8.x
- Git
- (Optional) Redis

---

## ▶️ How to Run the Project

### 1️⃣ Clone the Repository
```bash
git clone https://github.com/<your-username>/sales-analytics-backend.git
cd sales-analytics-backend

2️⃣ Configure Database
"ConnectionStrings": {
  "MySql": "Server=localhost;Database=lumel;User=root;Password=root;"
}

3️⃣ Configure CSV Path
"Csv": {
  "FilePath": "C:/Users/<username>/Downloads/sales_sample.csv",
  "BatchSize": 100
}

4️⃣ Run the Application
dotnet run

🩺 Health Check
GET /health

🔄 Data Refresh
POST /api/data/refresh


