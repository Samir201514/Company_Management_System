/* =====================================================================
   Office Management System - 02: demo data (fictional)
   Run once, AFTER 01_schema.sql.
   Demo logins: Owner-01 or Manager-01, password: ChangeMe123!
   (Plain-text demo passwords are converted to secure hashes by the
   app at first login.)
   ===================================================================== */

USE [ProjectDatabase];
GO

/* Department and UserDetails reference each other, so the department-head
   key is switched off while loading and fully re-checked at the end. */
ALTER TABLE dbo.Department NOCHECK CONSTRAINT FK_Department_UserDetails_HOD;
GO

INSERT INTO dbo.[Role] (RoleId, RoleName) VALUES
    (N'R-001', N'Owner'),
    (N'R-002', N'Manager'),
    (N'R-003', N'CEO'),
    (N'R-004', N'HR'),
    (N'R-005', N'Employee');

INSERT INTO dbo.TransactionType (TypeId, TypeName) VALUES
    (1, N'Software Expense'),
    (2, N'Hardware Expense'),
    (3, N'Salary Payment'),
    (4, N'Client Payment'),
    (5, N'Office Rent');

INSERT INTO dbo.Department (DeptId, DeptName, HOD) VALUES
    (N'D-001', N'Executive Leadership', N'Owner-01'),
    (N'D-002', N'Human Resources',      N'HR-001'),
    (N'D-003', N'Software Development', N'Manager-01'),
    (N'D-004', N'Finance',              N'CEO-01'),
    (N'D-005', N'Marketing',            N'Emp-003');

INSERT INTO dbo.UserDetails
    (UserId, [Password], UserName, Gender, DOB, HireDate, Salary, RoleId, DeptId) VALUES
    (N'Owner-01',   N'ChangeMe123!', N'DANIEL BROOKS',   N'Male',   '1975-05-09', '2015-01-10', 200000, N'R-001', N'D-001'),
    (N'Manager-01', N'ChangeMe123!', N'SARAH MITCHELL',  N'Female', '1987-06-21', '2019-11-05', 120000, N'R-002', N'D-003'),
    (N'CEO-01',     NULL,            N'MICHAEL TURNER',  N'Male',   '1979-02-17', '2018-03-10', 150000, N'R-003', N'D-001'),
    (N'HR-001',     NULL,            N'EMILY JOHNSON',   N'Female', '1989-10-03', '2020-06-22',  75000, N'R-004', N'D-002'),
    (N'HR-002',     NULL,            N'ROBERT JOHNSON',  N'Male',   '1991-09-15', '2021-01-30',  75000, N'R-004', N'D-002'),
    (N'HR-003',     NULL,            N'LISA PATEL',      N'Female', '1992-07-08', '2022-03-12',  75000, N'R-004', N'D-002'),
    (N'Emp-001',    NULL,            N'DAVID LEE',       N'Male',   '1995-07-30', '2022-02-15',  50000, N'R-005', N'D-003'),
    (N'Emp-002',    NULL,            N'PRIYA SHARMA',    N'Female', '1993-03-14', '2021-08-10',  50000, N'R-005', N'D-003'),
    (N'Emp-003',    NULL,            N'ALEX KIM',        N'Male',   '1994-05-22', '2023-01-05',  50000, N'R-005', N'D-005'),
    (N'Emp-004',    NULL,            N'MARIA GARCIA',    N'Female', '1996-11-18', '2022-05-20',  50000, N'R-005', N'D-003'),
    (N'Emp-005',    NULL,            N'TOM WILSON',      N'Male',   '1997-02-28', '2023-04-15',  50000, N'R-005', N'D-003'),
    (N'Emp-006',    NULL,            N'SOFIA MILLER',    N'Female', '1990-08-10', '2020-11-01',  50000, N'R-005', N'D-005'),
    (N'Emp-007',    NULL,            N'CHRIS MORGAN',    N'Male',   '1998-12-25', '2023-07-01',  50000, N'R-005', N'D-005');

INSERT INTO dbo.[Transaction] (TransactionId, [Date], Amount, TypeId, ApprovedBy) VALUES
    (N'T-001', '2023-09-12',    300, 1, N'Owner-01'),
    (N'T-002', '2023-09-12',  55000, 3, N'Owner-01'),
    (N'T-003', '2023-09-12',   5000, 2, N'Manager-01'),
    (N'T-004', '2023-09-12',   2000, 5, N'Manager-01'),
    (N'T-005', '2023-09-13',   1000, 1, N'Owner-01'),
    (N'T-006', '2023-10-02',  10000, 5, N'Manager-01'),
    (N'T-007', '2023-10-15',  80000, 4, N'Owner-01');
GO

/* Switch the key back on and validate every existing row against it. */
ALTER TABLE dbo.Department WITH CHECK CHECK CONSTRAINT FK_Department_UserDetails_HOD;
GO