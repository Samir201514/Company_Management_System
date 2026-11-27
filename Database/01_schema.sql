/* =====================================================================
   Office Management System - 01: database structure (SQL Server)
   Run first, ONCE, in SSMS. Creates ProjectDatabase, tables and
   relationships. Then run 02_seed_data.sql for demo data.
   ===================================================================== */

IF DB_ID(N'ProjectDatabase') IS NULL
    CREATE DATABASE [ProjectDatabase];
GO

USE [ProjectDatabase];
GO

/* ---------------------------- Tables ---------------------------- */

CREATE TABLE dbo.[Role] (
    RoleId   NVARCHAR(10) NOT NULL CONSTRAINT PK_Role PRIMARY KEY,
    RoleName NVARCHAR(30) NOT NULL
);

CREATE TABLE dbo.TransactionType (
    TypeId   INT          NOT NULL CONSTRAINT PK_TransactionType PRIMARY KEY,
    TypeName NVARCHAR(50) NOT NULL
);

CREATE TABLE dbo.Department (
    DeptId   NVARCHAR(15) NOT NULL CONSTRAINT PK_Department PRIMARY KEY,
    DeptName NVARCHAR(50) NOT NULL,
    HOD      NVARCHAR(15) NOT NULL      -- head of department (UserDetails.UserId)
);

CREATE TABLE dbo.UserDetails (
    UserId     NVARCHAR(15)  NOT NULL CONSTRAINT PK_UserDetails PRIMARY KEY,
    [Password] NVARCHAR(100) NULL,
    UserName   NVARCHAR(75)  NOT NULL,
    Gender     NVARCHAR(10)  NOT NULL,
    DOB        DATE          NOT NULL,
    HireDate   DATE          NOT NULL,
    Salary     MONEY         NOT NULL,
    RoleId     NVARCHAR(10)  NOT NULL,
    DeptId     NVARCHAR(15)  NOT NULL
);

CREATE TABLE dbo.[Transaction] (
    TransactionId NVARCHAR(15) NOT NULL CONSTRAINT PK_Transaction PRIMARY KEY,
    [Date]        DATE         NOT NULL,
    Amount        MONEY        NOT NULL,
    TypeId        INT          NOT NULL,
    ApprovedBy    NVARCHAR(15) NOT NULL
);
GO

/* ------------------------ Relationships ------------------------- */

ALTER TABLE dbo.UserDetails ADD CONSTRAINT FK_UserDetails_Role
    FOREIGN KEY (RoleId) REFERENCES dbo.[Role] (RoleId);

ALTER TABLE dbo.UserDetails ADD CONSTRAINT FK_UserDetails_Department
    FOREIGN KEY (DeptId) REFERENCES dbo.Department (DeptId);

ALTER TABLE dbo.Department ADD CONSTRAINT FK_Department_UserDetails_HOD
    FOREIGN KEY (HOD) REFERENCES dbo.UserDetails (UserId);

ALTER TABLE dbo.[Transaction] ADD CONSTRAINT FK_Transaction_TransactionType
    FOREIGN KEY (TypeId) REFERENCES dbo.TransactionType (TypeId);

ALTER TABLE dbo.[Transaction] ADD CONSTRAINT FK_Transaction_UserDetails
    FOREIGN KEY (ApprovedBy) REFERENCES dbo.UserDetails (UserId);
GO