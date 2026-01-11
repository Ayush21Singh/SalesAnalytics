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

This application follows a layered, production-oriented backend architecture designed for scalability, maintainability, and performance.

🔹 **High-Level Architecture**

    ┌────────────────────┐
    │    Client / User   │
    │ (Swagger/Postman)  │
    └─────────┬──────────┘
              │ HTTP
              ▼
    ┌──────────────────────────┐
    │      API Layer           │
    │  (Controllers)           │
    │                          │
    │ - DataRefreshController  │
    │ - RevenueController      │
    └─────────┬────────────────┘
              │
              ▼
    ┌──────────────────────────┐
    │    Service Layer         │
    │                          │
    │ - CsvDataLoaderService   │
    │ - RevenueService         │
    │ - CacheInvalidationSvc   │
    └─────────┬────────────────┘
              │
              ▼
    ┌──────────────────────────┐
    │   Data Access Layer      │
    │   (Repositories)         │
    │                          │
    │ - CsvBatchInserter       │
    │ - RevenueRepository     │
    │ - DataRefreshLogRepo     │
    └─────────┬────────────────┘
              │
              ▼
    ┌──────────────────────────┐
    │        MySQL DB          │
    │                          │
    │ customers / products     │
    │ orders / order_items     │
    │ data_refresh_logs        │
    └──────────────────────────┘


🔹 **Background Processing**

    ┌──────────────────────────┐
    │ Background Hosted Service│
    │ (DataRefreshBackground)  │
    └─────────┬────────────────┘
              │
              ▼
    ┌──────────────────────────┐
    │ CsvDataLoaderService     │
    │ (same logic as API)      │
    └──────────────────────────┘


🔹 **CSV Ingestion Flow**

      CSV File (Large)
         ↓ (Streaming)
      CsvHelper Reader
         ↓
      Batch Accumulator (N records)
         ↓
      Transaction (BEGIN)
         ├─ Insert Customers (idempotent)
         ├─ Insert Products (idempotent)
         ├─ Insert Orders
         └─ Insert Order Items
      Transaction (COMMIT)
         ↓
      Repeat until EOF


🔹 **Caching Architecture**

    Revenue API
       ↓
    Cache Lookup (IDistributedCache)
       ├─ HIT  → Return cached result
       └─ MISS → Query DB → Cache result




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
- Clear separation of concerns across layers
- Single responsibility per service/component
- Stateless REST APIs
- Configuration-driven behavior
- Fail-safe, transactional batch processing
- Production-ready logging and monitoring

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
##🔌 **API Documentation**

   1- **GET /health**
        - Use Case
        
      Monitoring
      
      Readiness / liveness probes
      
      Verifying deployment success

2- **Data Refresh AP**I (CSV Ingestion)

        - Purpose
    
      Triggers ingestion of the configured CSV file into the database.
      
      Streams CSV file
      
      Inserts data in batches
      
      Uses transactions
      
      Logs refresh status
      
      Invalidates cache on success
    
      - Endpoint
            POST /api/data/refresh  
    
      - Use Case
    
          Initial data load
          
          Manual re-sync
          
          On-demand refresh for analytics

3- **Total Revenue API**

     -  Purpose
    
        Calculates total revenue for a given date range.
        
      - Endpoint
          GET /api/v1/revenue
        
      - Sample Request
          GET /api/v1/revenue?startDate=2024-01-01&endDate=2024-12-31
        
     -  Use Case
    
          Financial reporting
          
          Business analytics
          
          Dashboard aggregation

  4. **Revenue by Category API**
     
         - Purpose
    
              Returns revenue grouped by product category within a date range.
    
         - Endpoint
                GET /api/v1/revenue/by-category
          - Sample Request
                GET /api/v1/revenue/by-category?startDate=2024-01-01&endDate=2024-12-31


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

CREATE DATABASE lumel;
USE lumel;

CREATE TABLE customers (
    customer_id VARCHAR(50) PRIMARY KEY,
    name VARCHAR(255),
    email VARCHAR(255),
    address TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE products (
    product_id VARCHAR(50) PRIMARY KEY,
    product_name VARCHAR(255),
    category VARCHAR(100),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE orders (
    order_id VARCHAR(50) PRIMARY KEY,
    customer_id VARCHAR(50),
    order_date DATE,
    region VARCHAR(100),
    payment_method VARCHAR(50),
    shipping_cost DECIMAL(10,2),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_orders_customer
        FOREIGN KEY (customer_id)
        REFERENCES customers(customer_id)
);

CREATE TABLE order_items (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    order_id VARCHAR(50),
    product_id VARCHAR(50),
    quantity INT,
    unit_price DECIMAL(10,2),
    discount DECIMAL(5,2),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_items_order
        FOREIGN KEY (order_id)
        REFERENCES orders(order_id),
    CONSTRAINT fk_items_product
        FOREIGN KEY (product_id)
        REFERENCES products(product_id)
);

CREATE TABLE data_refresh_logs (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    status VARCHAR(50),
    records_processed INT,
    error_message TEXT,
    started_at TIMESTAMP,
    completed_at TIMESTAMP
);

CREATE INDEX idx_orders_date ON orders(order_date);
CREATE INDEX idx_products_category ON products(category);
CREATE INDEX idx_orders_region ON orders(region);

4️⃣ Run the Application
dotnet run

🩺 Health Check
GET /health

🔄 Data Refresh
POST /api/data/refresh

###
