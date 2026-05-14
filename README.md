# Industrial Maintenance & Asset Management Platform (GMAO)

A comprehensive C# ASP.NET Core REST API for managing industrial equipment maintenance, asset tracking, and inventory management.

## 🎯 Features

### Asset Management
- Complete asset lifecycle tracking
- Asset categorization and location management
- Asset history and audit trail
- Status tracking (Active, Inactive, Under Maintenance, Decommissioned)
- Acquisition cost and depreciation tracking

### Maintenance Management
- Preventive and corrective maintenance planning
- Maintenance request creation and assignment
- Task-level tracking and monitoring
- Maintenance scheduling with frequency control
- Overdue maintenance detection and alerts
- Cost tracking (estimated vs. actual)

### Inventory Management
- Spare parts catalog and tracking
- Real-time stock level monitoring
- Low stock alerts and reorder suggestions
- Inventory movement history
- Supplier and manufacturer tracking

### User Management
- Role-based access control (Admin, Supervisor, Technician, Requester)
- Secure authentication with PBKDF2 password hashing
- Department-based organization
- User activity tracking

### Reporting & Analytics
- Maintenance history reports
- Asset performance tracking
- Inventory turnover analysis
- Cost analysis and budgeting

## 📋 System Architecture

### Models (9 Entities)
- **User**: Authentication and authorization
- **Department**: Organizational structure
- **Asset**: Industrial equipment
- **MaintenanceRequest**: Work orders
- **MaintenanceTask**: Task tracking
- **MaintenanceSchedule**: Preventive maintenance plans
- **Part**: Spare parts catalog
- **PartInventory**: Stock movement tracking
- **AssetHistory**: Audit trail

### Data Layer
- **Generic Repository Pattern**: Base repository for all entities
- **Specialized Repositories**:
  - IAssetRepository
  - IMaintenanceRequestRepository
  - IPartRepository
  - IUserRepository
- **Unit of Work Pattern**: Coordinated transaction management
- **Entity Framework Core**: ORM for database access

### Services
- **AuthenticationService**: User registration, login, password management
- **AssetService**: Asset lifecycle management
- **MaintenanceService**: Maintenance request and schedule management
- **InventoryService**: Parts and inventory management

### API Controllers
- **AuthenticationController**: User authentication endpoints
- **AssetsController**: Asset CRUD and filtering
- **MaintenanceController**: Maintenance management
- **InventoryController**: Parts and inventory management

## 🚀 Getting Started

### Prerequisites
- .NET 5.0 or higher
- SQL Server
- Visual Studio 2019+ or Visual Studio Code

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/fhdabou/Project-gmao.git
cd Project-gmao
```

2. **Update database connection string**
Edit `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=GmaoDb;Trusted_Connection=true;"
  }
}
```

3. **Create database migrations**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

4. **Build and run**
```bash
dotnet build
dotnet run
```

5. **Access Swagger UI**
Open browser and navigate to: `https://localhost:5001/swagger`

## 📚 API Endpoints

### Authentication
- `POST /api/authentication/register` - Register new user
- `POST /api/authentication/login` - User login
- `POST /api/authentication/change-password/{userId}` - Change password

### Assets
- `GET /api/assets` - Get all assets
- `GET /api/assets/{id}` - Get asset by ID
- `POST /api/assets` - Create new asset
- `PUT /api/assets/{id}` - Update asset
- `DELETE /api/assets/{id}` - Delete asset
- `PATCH /api/assets/{id}/status` - Update asset status
- `GET /api/assets/department/{departmentId}` - Get assets by department
- `GET /api/assets/status/{status}` - Get assets by status
- `GET /api/assets/overdue-maintenance` - Get assets with overdue maintenance

### Maintenance
- `GET /api/maintenance/requests` - Get all maintenance requests
- `GET /api/maintenance/requests/{id}` - Get request by ID
- `POST /api/maintenance/requests` - Create maintenance request
- `PUT /api/maintenance/requests/{id}` - Update request
- `DELETE /api/maintenance/requests/{id}` - Delete request
- `GET /api/maintenance/requests/asset/{assetId}` - Get requests by asset
- `GET /api/maintenance/requests/status/{status}` - Get requests by status
- `GET /api/maintenance/requests/assignee/{userId}` - Get requests assigned to user
- `POST /api/maintenance/requests/{id}/assign` - Assign request to technician
- `POST /api/maintenance/requests/{id}/complete` - Complete request
- `GET /api/maintenance/requests/overdue` - Get overdue requests
- `POST /api/maintenance/schedules` - Create maintenance schedule

### Inventory
- `GET /api/inventory/parts` - Get all parts
- `GET /api/inventory/parts/{id}` - Get part by ID
- `POST /api/inventory/parts` - Create new part
- `PUT /api/inventory/parts/{id}` - Update part
- `GET /api/inventory/parts/low-stock` - Get low stock parts
- `GET /api/inventory/parts/category/{category}` - Get parts by category
- `POST /api/inventory/parts/{id}/stock` - Update part stock
- `GET /api/inventory/parts/{id}/history` - Get inventory history

## 🔐 Security

- **Password Hashing**: PBKDF2 with SHA256 (10,000 iterations)
- **Salt Generation**: 16-byte random salt per user
- **Role-Based Access Control**: Admin, Supervisor, Technician, Requester
- **Entity Validation**: Input validation on all endpoints
- **HTTPS**: Enforced in production

## 📊 Database Schema

### Key Relationships
- Department has many Users and Assets
- Asset has many MaintenanceRequests and MaintenanceTasks
- MaintenanceRequest has many MaintenanceTasks
- MaintenanceRequest can be assigned to a User
- Part has many PartInventory entries
- Asset has many AssetHistory entries

## 🛠️ Development

### Adding New Features

1. Create model in `Models/` folder
2. Create DbSet in `GmaoContext.cs`
3. Create repository interface and implementation in `Data/`
4. Create service interface and implementation in `Services/`
5. Add controller in `Controllers/`
6. Register services in `Startup.cs`
7. Create migration: `dotnet ef migrations add FeatureName`
8. Update database: `dotnet ef database update`

## 📈 Future Enhancements

- [ ] JWT Authentication
- [ ] Mobile application
- [ ] Advanced reporting dashboard
- [ ] Email notifications
- [ ] SMS alerts for overdue maintenance
- [ ] Document management
- [ ] QR code asset tracking
- [ ] Integration with IoT sensors
- [ ] Predictive maintenance using ML
- [ ] Multi-language support

## 📝 License

MIT License - see LICENSE file for details

## 👥 Contributors

- Fhdabou (Author)

## 📞 Support

For issues, questions, or contributions, please open a GitHub issue or contact the development team.

---

**Last Updated**: May 2026  
**Version**: 1.0.0  
**Status**: Active Development
