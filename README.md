# 🎯 TimeTick WDMS Sync API

RESTful API service built with ASP.NET Core 8.0 for syncing attendance data from WDMS devices to TimeTick system with **batch processing** support.

## 🚀 Getting Started

### 📋 Prerequisites

- 💻 Visual Studio 2022
- 🗄️ SQL Server
- ⚙️ .NET 8.0

### 🔧 Setup

1. 📂 Open `TimeTickSync.API.sln` in Visual Studio 2022

2. 🔌 Update connection string in `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LTTimeTickCorex;User Id=sa;Password=yourpassword;"
  }
}
```

3. ▶️ Press `F5` to run the application

4. 🌐 Swagger UI will open automatically at `https://localhost:5001`

---

## 📡 API Endpoints

### 🔗 Base URL
```
https://localhost:5001/api/sync
```

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| 📥 GET | `/api/sync/config` | Get company sync configuration | ✅ Yes |
| 📤 POST | `/api/sync` | Sync attendance data | ✅ Yes |

---

## 🔐 Authentication

All requests require company key in header:

```
x-company-key: 6b969e80-f3ff-11e9-afc7-acde48001122
```

---

## 📖 API Documentation

### 1️⃣ Get Sync Configuration

**Request:**
```http
GET /api/sync/config
x-company-key: 6b969e80-f3ff-11e9-afc7-acde48001122
```

**✅ Response (200):**
```json
{
  "areaAlias": "LAGOON",
  "isSyncEnabled": true
}
```

---

### 2️⃣ Sync Attendance Data

**Request:**
```http
POST /api/sync
Content-Type: application/json
x-company-key: 6b969e80-f3ff-11e9-afc7-acde48001122

[
  {
    "empCode": "752100083",
    "punchTime": "2026-01-27T09:00:00",
    "punchState": 0,
    "verifyType": 4,
    "terminalSn": "AF4C221560425",
    "terminalAlias": "Main Gate",
    "areaAlias": "LAGOON",
    "source": 1,
    "purpose": 9,
    "empId": 5787840612866,
    "terminalId": 33
  },
  {
    "empCode": "752100084",
    "punchTime": "2026-01-27T09:15:00",
    "punchState": 0,
    "verifyType": 4,
    "terminalSn": "AF4C221560425",
    "terminalAlias": "Main Gate",
    "areaAlias": "LAGOON",
    "source": 1,
    "purpose": 9,
    "empId": 5787840612867,
    "terminalId": 33
  }
]
```

**✅ Response (201):**
```json
[
  {
    "id": 0,
    "recordId": 12345
  },
  {
    "id": 0,
    "recordId": 12346
  }
]
```

---

## ❌ Error Responses

**🔴 400 Bad Request:**
```json
{
  "message": "Data array cannot be empty"
}
```
```json
{
  "message": "Each data item must be a JSON object"
}
```

**🔴 401 Unauthorized:**
```json
{
  "message": "Invalid or missing company key"
}
```

**🔴 500 Internal Server Error:**
```json
{
  "message": "An unexpected error occurred: [error details]"
}
```

---

## 💡 Testing the API

### 🌟 Using Swagger UI (Recommended)

1. ▶️ Run the project (F5)
2. 🌐 Swagger UI opens automatically
3. 🔓 Click "Authorize" button
4. ⌨️ Enter your company key in `x-company-key` field
5. 🔒 Click "Authorize"
6. ✅ Try the endpoints

### 📬 Using Postman

1. ➕ Create new request
2. 🏷️ Add header: `x-company-key: 6b969e80-f3ff-11e9-afc7-acde48001122`
3. 🔗 Set URL: `https://localhost:5001/api/sync`
4. 📤 Set Method: POST
5. 📝 Set Body (raw JSON):
```json
[
  {
    "empCode": "EMP001",
    "punchTime": "2026-01-27T09:00:00",
    "punchState": 0,
    "terminalSn": "TERM001"
  },
  {
    "empCode": "EMP002",
    "punchTime": "2026-01-27T09:30:00",
    "punchState": 0,
    "terminalSn": "TERM001"
  }
]
```
6. 🚀 Click Send

---

## 🗄️ Database Tables

### 📊 tblCompanyMst
- 🔑 `CompanyID` (INT) - Primary key
- 🎫 `CompanyKey` (UNIQUEIDENTIFIER) - API authentication key
- 🏢 `AreaAlias` (NVARCHAR) - Company area name
- ✅ `IsSyncEnabled` (BIT) - Sync status

### 📊 tblAttendanceSync
- 🔑 `Id` (BIGINT) - Primary key
- 🔗 `CompanyId` (INT) - Foreign key
- 📄 `JsonData` (NVARCHAR(MAX)) - Attendance data
- 🕐 `SyncedAt` (DATETIME2) - Sync timestamp
- ⏳ `IsProcessed` (BIT) - Processing status

---

## 📝 Notes

- 📅 Use ISO 8601 format for timestamps
- 🎫 Company key must be a valid GUID
- ✅ Sync must be enabled for company
- 📊 Records stored with `IsProcessed = 0` by default

---

## 📄 License

© 2026 Lagoon Technologies. All rights reserved. ✨
