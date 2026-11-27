# Company Management System

A desktop application for managing a company's staff, departments and financial transactions, with role-based access for the Owner and the Manager.

Built with **C# (Windows Forms, .NET Framework 4.8)**, **SQL Server** and the **MetroFramework** UI library.

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)
![Database](https://img.shields.io/badge/database-SQL%20Server-CC2927)

> Developed as the group project for **CSC2210: Object Oriented Programming 2** at the American International University-Bangladesh (AIUB), Summer 2024-2025, Section F, Group 09.

## Team

| Name                        | Role                                                           |
| --------------------------- | -------------------------------------------------------------- |
| **Md. Arafat Rahman Samir** | **Team Lead** ([@Samir201514](https://github.com/Samir201514)) |
| Rayean Sadik                | Team Member                                                    |
| Dipon Deb Roy               | Team Member                                                    |

**Supervisor:** Md. Hasibul Hasan, Faculty, Department of Computer Science, Faculty of Science and Technology, AIUB

## Features

**Authentication**

- Secure login with PBKDF2-hashed passwords
- Temporary lockout after 5 failed attempts
- Role-based access (Owner and Manager can sign in)

**User profiles**

- View and edit your own profile details (according to role)

**Employee management**

- Hire HR staff and employees, with auto-generated user IDs
- View, edit, search and fire employees
- Owner can replace the Manager or the CEO
- A temporary password is generated for each new hire

**Department management**

- Create, edit, search and delete departments
- Assign a Head of Department (HOD)
- A department can't be deleted while it still has employees

**Transaction management**

- Record transactions (type, date, amount, approver)
- Edit and search transactions
- Only the Owner can delete transactions

## Roles and permissions

| Action                       | Owner | Manager |
| ---------------------------- | :---: | :-----: |
| Log in                       |  Yes  |   Yes   |
| Hire HR / Employee           |  Yes  |   Yes   |
| Edit / fire HR and Employees |  Yes  |   Yes   |
| Edit / fire Manager or CEO   |  Yes  |   No    |
| Replace Manager / CEO        |  Yes  |   No    |
| Create / delete departments  |  Yes  |   No    |
| Edit departments             |  Yes  |   Yes   |
| Enter / edit transactions    |  Yes  |   Yes   |
| Delete transactions          |  Yes  |   No    |

CEO, HR and Employee exist as records in the database but cannot sign in.

## Tech stack

- C# / Windows Forms (.NET Framework 4.8)
- [MetroModernUI](https://www.nuget.org/packages/MetroModernUI) 1.4.0.0
- SQL Server / SQL Server Express (ADO.NET, `System.Data.SqlClient`)

## Getting started

### Prerequisites

- Windows
- Visual Studio 2019 or later (with the **.NET desktop development** workload)
- SQL Server or SQL Server Express, plus SQL Server Management Studio (SSMS)

### 1. Clone the repository

```bash
git clone https://github.com/Samir201514/Company_Management_System.git
cd Company_Management_System
```

### 2. Create the database

Open these two scripts in SSMS and run them **once, in this order**:

1. `Database/01_schema.sql`: creates `ProjectDatabase`, its tables and relationships
2. `Database/02_seed.sql`: adds fictional demo data

### 3. Configure the connection string

Open `CSProject/App.config` and adjust it to your SQL Server instance:

```xml
<connectionStrings>
  <add name="OfficeDb"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=ProjectDatabase;Integrated Security=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

> Never commit real passwords. If you use SQL authentication, keep the credentials out of source control.

### 4. Build and run

1. Open `CSProject.sln` in Visual Studio
2. Restore NuGet packages
3. Press **F5**

### Demo login

| User ID      | Role    | Password       |
| ------------ | ------- | -------------- |
| `Owner-01`   | Owner   | `ChangeMe123!` |
| `Manager-01` | Manager | `ChangeMe123!` |

These are demo accounts with fictional data. The app converts the password to a secure hash the first time you log in. Change it before using the project for anything real.

## Database

```mermaid
erDiagram
    ROLE ||--o{ USERDETAILS : "has"
    DEPARTMENT ||--o{ USERDETAILS : "employs"
    USERDETAILS ||--o{ DEPARTMENT : "heads (HOD)"
    USERDETAILS ||--o{ TRANSACTION : "approves"
    TRANSACTIONTYPE ||--o{ TRANSACTION : "categorizes"
```

| Table             | Columns                                                                                     |
| ----------------- | ------------------------------------------------------------------------------------------- |
| `UserDetails`     | `UserId`, `Password`, `UserName`, `Gender`, `DOB`, `HireDate`, `Salary`, `RoleId`, `DeptId` |
| `Department`      | `DeptId`, `DeptName`, `HOD` (references `UserDetails.UserId`)                               |
| `Role`            | `RoleId`, `RoleName`                                                                        |
| `Transaction`     | `TransactionId`, `Date`, `Amount`, `TypeId`, `ApprovedBy`                                   |
| `TransactionType` | `TypeId`, `TypeName`                                                                        |

Role IDs: `R-001` Owner, `R-002` Manager, `R-003` CEO, `R-004` HR, `R-005` Employee.

## Project structure

```
Company_Management_System/
├── CSProject/
│   ├── DataAccess.cs            # Database access (parameterized queries)
│   ├── PasswordHasher.cs        # PBKDF2 hashing + temporary passwords
│   ├── Roles.cs                 # Role constants and current session
│   ├── FormLogin.cs             # Login screen
│   ├── FormOwner.cs             # Owner dashboard
│   ├── FormManager.cs           # Manager dashboard
│   ├── UCTabHome.cs             # Employee list
│   ├── UCUserDetails.cs         # Employee details / hire / edit
│   ├── UCUserRole.cs            # Hire and replace options
│   ├── UCTabDepartment.cs       # Department list
│   ├── UCDepartmentDetails.cs   # Department details
│   ├── UCTabTransaction.cs      # Transaction list
│   └── UCTransactionDetails.cs  # Transaction details
├── Database/
│   ├── 01_schema.sql            # Tables and relationships
│   └── 02_seed_data.sql         # Fictional demo data
└── CSProject.sln
```

## Security

- All database queries are parameterized (no SQL injection)
- Passwords are hashed with PBKDF2 (100,000 iterations, per-user salt)
- Connection settings are kept in `App.config`, not in code
- Login attempts are rate-limited

The original course submission used plain SQL strings and plain-text passwords. They were replaced afterwards as part of a security clean-up.
