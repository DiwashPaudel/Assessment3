# BiteLane - Restaurant Admin Management System

A full-stack restaurant management application built with .NET 10, featuring a web-based admin dashboard and a cross-platform mobile app for order management.

**GitHub Repository:** https://github.com/DiwashPaudel/Assessment3.git

---

## 📋 Project Overview

BiteLane is a distributed application consisting of:
- **Assessment3** - ASP.NET Core Razor Pages web application (Admin Dashboard)
- **BiteLaneMobile** - .NET MAUI cross-platform mobile app (Admin Order Management)

The application enables restaurant administrators to manage menus, view orders, and update order statuses from both web and mobile platforms.

---

## 🛠️ Technology Stack

### Backend (Assessment3)
- **.NET 10** - Latest .NET framework
- **ASP.NET Core** - Web framework with Razor Pages
- **Entity Framework Core** - ORM with SQLite
- **ASP.NET Core Identity** - Authentication and role-based authorization
- **SQLite** - Lightweight database

### Mobile (BiteLaneMobile)
- **.NET MAUI** - Cross-platform mobile framework (iOS/Android)
- **HttpClient** - API communication with backend
- **MVVM Pattern** - Model-View-ViewModel architecture

### Common Features
- Role-based Access Control (Admin/Customer)
- Cookie-based Authentication
- CORS support for cross-platform communication
- RESTful API endpoints

---

## 📦 Features

### Admin Dashboard (Web)
- ✅ Menu management (add, edit, delete items)
- ✅ Order viewing and filtering
- ✅ Order status updates
- ✅ Admin user seeding on startup
- ✅ Razor Pages UI

### Mobile Admin App
- ✅ Admin login with role verification
- ✅ View all orders in real-time
- ✅ Filter orders by status
- ✅ Update order status from mobile device
- ✅ View order details and items
- ✅ Cross-platform support (iOS/Android)

---

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2022 Professional or higher
- .NET 10.0.3 SDK
- Android SDK (for MAUI Android development)
- Xcode (for iOS development)

### Installation & Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/DiwashPaudel/Assessment3.git
   cd Assessment3
   ```

2. **Open the solution**
   - Open `Assessment3.sln` in Visual Studio 2022

3. **Configure Multiple Startup Projects**
   - Right-click the Solution → **Properties**
   - Select **Startup Project**
   - Choose **Multiple startup projects**
   - Set both `Assessment3` and `BiteLaneMobile` to **Start**

4. **Build the Solution**
   ```
   Ctrl + Shift + B
   ```

5. **Run the Application**
   - Press `F5` or click **Start Debugging**
   - This will launch both the web backend and mobile app emulator

### Default Credentials

- **Email:** `admin@bitelane.com`
- **Password:** `Admin123!`

> **Note:** Admin user is automatically seeded to the database on first application startup.

---

## 📁 Project Structure

```
Assessment3/
├── Assessment3/                    # Web Application (ASP.NET Core)
│   ├── Controllers/
│   │   └── ApiController.cs       # REST API endpoints
│   ├── Pages/                     # Razor Pages
│   ├── Models/
│   │   ├── ApplicationUser.cs
│   │   └── OrderDto.cs
│   ├── Data/
│   │   └── ApplicationDbContext.cs
│   ├── wwwroot/                   # Static assets
│   └── Program.cs                 # App configuration
│
└── BiteLaneMobile/                 # Mobile App (.NET MAUI)
    ├── Pages/
    │   ├── LoginPage.xaml
    │   ├── OrdersPage.xaml
    │   ├── OrderDetailPage.xaml
    │   └── MenuPage.xaml
    ├── Services/
    │   └── ApiService.cs          # Backend communication
    ├── Models/
    │   └── OrderDto.cs
    ├── Platforms/
    │   ├── Android/
    │   └── iOS/
    └── MauiProgram.cs             # MAUI app configuration
```

---

## 🔗 API Endpoints

### Authentication
- `POST /api/auth/login` - Admin login (JSON body with Email & Password)

### Menu Management
- `GET /api/menu` - Get menu items (optional category filter)
- `GET /api/menu/categories` - Get all menu categories

### Order Management (Admin Only)
- `GET /api/orders` - Get all orders (optional status filter)
- `PUT /api/orders/{id}/status` - Update order status

### Order Status Values
- `Pending`
- `Confirmed`
- `Preparing`
- `Ready`
- `Completed`
- `Cancelled`

---

## 🔐 Authentication & Security

### Backend
- ASP.NET Core Identity with role-based authorization
- Password requirements: 6+ characters, at least 1 digit
- HTTPS enforced in production
- CORS configured for mobile app access
- Session-based authentication

### Mobile
- HttpClientHandler with custom certificate validation for localhost
- Automatic auth cookie capture from login response
- Secure HTTPS communication
- Role verification on login

---

## 🗄️ Database

### SQLite Configuration
- Database: `application.db`
- Migrations: Automatically applied on startup
- Seed data: Admin user created on first run

### Key Tables
- `AspNetUsers` - User accounts with custom FullName property
- `AspNetRoles` - Role definitions (Admin, Customer)
- `AspNetUserRoles` - User-Role mappings
- `MenuItems` - Restaurant menu items
- `Orders` - Customer orders
- `OrderItems` - Items within orders

---

## 🧪 Testing

### Test Admin Login (Mobile App)
1. Run the application with both projects
2. Wait for Android/iOS emulator to launch
3. Enter credentials: `admin@bitelane.com` / `Admin123!`
4. Access the Orders page
5. View and update order statuses

### Test Backend Directly
1. Navigate to `https://localhost:5232` in a browser
2. Test API endpoints using Postman or similar tools
3. Use `/api/menu` for public endpoints (no auth required)
4. Use `/api/auth/login` for admin authentication

---

## 🐛 Troubleshooting

### "Cannot connect to server" error on mobile app
- **Solution:** Ensure both projects are set to start together
- Verify backend is running on `https://localhost:5232`
- Check CORS configuration in `Program.cs`
- Restart the application

### Port 5232 already in use
- **Solution:** Run this PowerShell command to find and terminate the process:
  ```powershell
  $pid = (netstat -ano | findstr :5232 | awk '{print $5}')[0]
  taskkill /PID $pid /F
  ```

### Database migration errors
- **Solution:** Delete `application.db` file and rebuild
- Ensure Entity Framework Core tools are installed:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

---

## 📝 Configuration Files

### appsettings.json
- Database connection string: SQLite
- Logging configuration
- Identity options

### Android/iOS Configuration
- `AndroidManifest.xml` - Android permissions (Internet, Network Access)
- Platform-specific network handling in `ApiService.cs`

---

## 🤝 Contributing

To contribute to this project:
1. Fork the repository
2. Create a feature branch (`git checkout -b feature/YourFeature`)
3. Commit your changes (`git commit -m 'Add YourFeature'`)
4. Push to the branch (`git push origin feature/YourFeature`)
5. Open a Pull Request

---

## 📄 License

This project is part of an academic assessment and is provided as-is for educational purposes.

---

## 👤 Author

**Diwash Paudel**

GitHub: https://github.com/DiwashPaudel

---

## 🙏 Acknowledgments

- Built with .NET 10 and modern development practices
- MAUI framework for cross-platform mobile development
- ASP.NET Core for robust web backend
- Entity Framework Core for data access

---

## 📞 Support

For issues or questions, please visit the [GitHub repository](https://github.com/DiwashPaudel/Assessment3) and open an issue.

---

**Last Updated:** 2024
