# RestaurantFinder - Complete Restaurant Management Solution

RestaurantFinder is a full-stack web application designed to revolutionize how people discover and interact with restaurants. Built with ASP.NET Core 6.0, it provides a seamless experience for both diners and restaurant owners.

## 🎯 Key Features

### For Diners:
- **Smart Search**: Filter by cuisine, location, price, and ratings
- **Reservation System**: Easy online booking with confirmation
- **Review Platform**: Share dining experiences and read others' reviews
- **Favorites**: Save preferred restaurants for quick access
- **Real-time Status**: See which restaurants are currently open

### For Restaurant Owners:
- **Business Dashboard**: Manage restaurant details, menus, and hours
- **Reservation Management**: View and manage customer bookings
- **Analytics**: Track popularity and customer feedback
- **Profile Management**: Update restaurant information and photos

### Technical Excellence:
- **Secure Authentication**: JWT tokens with ASP.NET Core Identity
- **Responsive Design**: Bootstrap 5 for mobile-first experience
- **RESTful APIs**: Clean architecture with separation of concerns
- **Database Management**: Entity Framework Core with SQL Server
- **External Integrations**: Google Maps for location services

## 🚀 Technology Stack

- **Backend**: ASP.NET Core 6.0, Entity Framework Core
- **Frontend**: Bootstrap 5.3, JavaScript, Font Awesome
- **Authentication**: JWT Bearer Tokens, ASP.NET Core Identity
- **Database**: SQL Server with EF Core Migrations
- **APIs**: Google Maps Geocoding API
- **Architecture**: MVC Pattern, Repository Pattern, Dependency Injection

## 💡 Perfect For

- Learning ASP.NET Core development
- Understanding JWT authentication implementation
- Studying role-based access control systems
- Exploring Entity Framework Core with real-world models
- Building portfolio projects with full-stack capabilities

Here's a comprehensive **README.md** for your RestaurantFinder project:

# 🍽️ RestaurantFinder

A comprehensive web application for discovering and managing restaurant information, built with ASP.NET Core MVC and modern web technologies.

## 🚀 Features

### 🔐 Authentication & Authorization
- **JWT-based authentication** with ASP.NET Core Identity
- **Role-based access control** (Customer, RestaurantOwner, Admin)
- **Secure password hashing** and user management
- **Session management** with automatic token refresh

### 🏪 Restaurant Management
- **Browse restaurants** with advanced search and filtering
- **Cuisine-based categorization** (Italian, Chinese, French, Japanese, Mexican, etc.)
- **Location-based search** with city filtering
- **Price range filtering** ($, $$, $$$)
- **Rating system** with customer reviews
- **Real-time open/closed status**

### 📱 User Experience
- **Responsive design** that works on all devices
- **Interactive maps integration** (Google Maps API)
- **Favorite restaurants** functionality
- **Reservation system** with booking management
- **Review and rating system**

### 🛠️ Admin Features
- **Restaurant owner dashboard** for business management
- **Customer reservation management**
- **Review moderation**
- **Analytics and reporting**

## 🏗️ Technology Stack

### Backend
- **ASP.NET Core 6.0** - Web framework
- **Entity Framework Core** - ORM and data access
- **ASP.NET Core Identity** - Authentication and authorization
- **JWT Bearer Tokens** - Secure API authentication
- **SQL Server** - Database management

### Frontend
- **Bootstrap 5.3** - Responsive UI framework
- **Font Awesome 6.4** - Icons and visual elements
- **JavaScript ES6+** - Client-side functionality
- **AJAX/Fetch API** - Asynchronous data operations

### APIs & Services
- **Google Maps Geocoding API** - Location services
- **RESTful API Design** - Clean API architecture
- **Dependency Injection** - Loosely coupled architecture

## 📁 Project Structure

```
RestaurantFinder/
├── Controllers/
│   ├── HomeController.cs       # Main controller with dashboard
│   ├── AccountController.cs    # Authentication views
│   ├── AuthController.cs       # API authentication
│   └── RestaurantController.cs # Restaurant management
├── Models/
│   ├── ApplicationUser.cs      # User entity with Identity
│   ├── Restaurant.cs          # Restaurant entity
│   ├── Reservation.cs         # Booking entity
│   ├── Review.cs              # Review entity
│   ├── MenuItem.cs            # Menu items entity
│   ├── Favorite.cs            # Favorites entity
│   └── UserDto.cs             # Data transfer objects
├── Services/
│   ├── JwtService.cs          # JWT token management
│   ├── MapService.cs          # Google Maps integration
│   └── Business services      # Restaurant, Review, etc.
├── Data/
│   └── RestaurantDbContext.cs # Database context
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml       # Landing page
│   │   └── Dashboard.cshtml   # User dashboard
│   ├── Account/
│   │   ├── Login.cshtml       # Login page
│   │   └── Register.cshtml    # Registration page
│   ├── Restaurant/
│   │   └── Index.cshtml       # Restaurant listings
│   └── Shared/
│       └── _Layout.cshtml     # Main layout
└── wwwroot/
    ├── css/
    │   └── site.css           # Custom styles
    ├── js/
    │   └── site.js            # Client-side JavaScript
    └── images/                # Static assets
```

## 🛠️ Installation & Setup

### Prerequisites
- .NET 6.0 SDK or later
- SQL Server (LocalDB or Express)
- Visual Studio 2022 or VS Code

### Installation Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/RestaurantFinder.git
   cd RestaurantFinder
   ```

2. **Configure the database**
   - Update connection string in `appsettings.json`
   - Run database migrations:
   ```bash
   dotnet ef database update
   ```

3. **Configure API keys**
   - Add Google Maps API key to `appsettings.json`:
   ```json
   "GoogleMaps": {
     "ApiKey": "YOUR_GOOGLE_MAPS_API_KEY"
   }
   ```
   - Configure JWT secret key:
   ```json
   "Jwt": {
     "SecretKey": "your-super-secure-secret-key-here",
     "Issuer": "RestaurantFinder",
     "Audience": "RestaurantFinderUsers"
   }
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```
   Or use Visual Studio: **Ctrl+F5**

5. **Access the application**
   - Main site: `http://localhost:5000`
   - API endpoints: `http://localhost:5000/api/`

## 🔧 Configuration

### Environment Variables
For production, set these environment variables:
- `ConnectionStrings:DefaultConnection` - Database connection string
- `Jwt:SecretKey` - JWT token signing key
- `GoogleMaps:ApiKey` - Google Maps API key

### Database Configuration
The application uses Entity Framework Core with code-first migrations. Sample data is seeded automatically for development.

## 📚 API Documentation

### Authentication Endpoints
- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login
- `POST /api/auth/logout` - User logout
- `GET /api/auth/me` - Get current user

### Restaurant Endpoints
- `GET /api/restaurants` - Get all restaurants
- `GET /api/restaurants/{id}` - Get restaurant by ID
- `GET /api/restaurants/search` - Search restaurants
- `GET /api/restaurants/nearby` - Find nearby restaurants

## 👥 User Roles

### Customer
- Browse and search restaurants
- Make reservations
- Leave reviews and ratings
- Add restaurants to favorites

### Restaurant Owner
- All customer features
- Manage owned restaurants
- View reservation analytics
- Update restaurant information

### Administrator
- All restaurant owner features
- User management
- System-wide analytics
- Content moderation

## 🚀 Deployment

### Local Development
```bash
dotnet run --environment Development
```

### Production Deployment
```bash
dotnet publish -c Release
```

### Docker Support
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY published ./
ENTRYPOINT ["dotnet", "RestaurantFinder.dll"]
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE.md](LICENSE.md) file for details.

## 🆘 Support

For support and questions:
- 📧 Email: support@restaurantfinder.com
- 🐛 Issues: [GitHub Issues](https://github.com/yourusername/RestaurantFinder/issues)
- 💬 Discussions: [GitHub Discussions](https://github.com/yourusername/RestaurantFinder/discussions)

## 🙏 Acknowledgments

- Bootstrap team for the amazing UI framework
- Font Awesome for beautiful icons
- Google Maps Platform for location services
- ASP.NET Core team for the robust framework

---

**Built with ❤️ using ASP.NET Core, Bootstrap, and modern web technologies.**

## 📋 To Push to GitHub:

1. **Create a new repository** on GitHub
2. **Run these commands** in your project folder:
```bash
git init
git add .
git commit -m "Initial commit - RestaurantFinder ASP.NET Core application"
git branch -M main
git remote add origin https://github.com/yourusername/RestaurantFinder.git
git push -u origin main
```

Your project is now ready for GitHub! 🎉

This project demonstrates professional-grade web development practices and can serve as a foundation for restaurant-related applications or as a learning resource for ASP.NET Core developers.# RestaurantFinder
