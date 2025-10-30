# 👩‍💼 EmployeeManagementApp (ASP.NET Core MVC)

[![.NET](https://img.shields.io/badge/.NET-9.0-blueviolet.svg)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/Framework-ASP.NET%20Core%20MVC-orange.svg)](https://learn.microsoft.com/aspnet/core)
[![Bootstrap](https://img.shields.io/badge/UI-Bootstrap-563d7c.svg)](https://getbootstrap.com/)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

A complete ASP.NET Core MVC web app demonstrating **Employee Management**, **MVC architecture**, **session handling**, **cookies**, and **Bootstrap UI styling**.  
Built and tested using **Visual Studio Code** on ports **5000 (HTTP)** and **5001 (HTTPS)**.

---

## 🚀 Features

- ✅ **Company Overview Page (MyView)** — Company intro with time-based greetings.  
- 👨‍💻 **Employee Listing Page** — Displays 10 employees in a Bootstrap table.  
- 💾 **Cookies & Sessions** — Tracks login and employee data.  
- 🌐 **Query Strings** — Filter or pass data between pages.  
- 🧮 **Extension Methods** — For calculating years of experience.  
- ⚡ **Async Operations** — Optional async salary conversions (INR to USD).  
- 🎨 **Responsive UI** — Styled using Bootstrap and background images.

---

## 🏗️ Setup Instructions

### 1️⃣ Create and Run Project
```bash
dotnet new mvc -n EmployeeManagementApp
cd EmployeeManagementApp
dotnet run
