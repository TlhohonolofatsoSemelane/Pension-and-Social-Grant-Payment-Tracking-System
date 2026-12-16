# Pension and Social Grant Payment Tracking System

ASP.NET Core MVC (.NET 8) web application with MySQL (XAMPP).

## How to run

1. Start Apache and MySQL in XAMPP.
2. Open phpMyAdmin, go to the SQL tab, paste everything from `Database/pension_grant_mvc_db.sql` and click Go.
3. Open `PensionGrantMvc.csproj` in Visual Studio.
4. If the NuGet package does not restore by itself, install `Pomelo.EntityFrameworkCore.MySql` version 8.0.2 from Manage NuGet Packages.
5. Check the connection string in `appsettings.json` (root user, empty password).
6. Press F5 to run.

## Login

- Username: admin
- Password: admin123

## Features

- Login, logout and change password (passwords stored as SHA-256 hash)
- Pay points: add, list, edit, delete (blocked if beneficiaries use it)
- Beneficiaries: register, list, search, edit, Active/Inactive, delete (blocked if they have payments), payment history
- Monthly payments: create Pending payments for all Active beneficiaries, mark Paid, mark Delayed with reason, back to Pending, filter by month and status
- Monthly report: counts, amount paid, amount still to pay, list of people still waiting

## Screenshots

### Login
![Login](screenshots/login.png)

### Dashboard
![Dashboard](screenshots/dashboard.png)

### Pay Points
![Pay Points](screenshots/pay-points.png)

### Beneficiaries
![Beneficiaries](screenshots/beneficiaries.png)

### Monthly Payments
![Payments](screenshots/payments.png)

### Monthly Report
![Report](screenshots/report.png)

### Database (phpMyAdmin)
![Database](screenshots/database.png)
