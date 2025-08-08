# SchoolApp - ASP.NET Core MVC Application

A complete ASP.NET Core MVC application for managing courses and students with Entity Framework Core.

## Features

- **Course Management**: Full CRUD operations for courses
- **Student Management**: Full CRUD operations for students
- **One-to-Many Relationship**: Courses can have multiple students
- **Form Validation**: Client-side and server-side validation
- **Bootstrap Styling**: Modern, responsive UI
- **Dependency Injection**: Proper service layer architecture

## Technology Stack

- ASP.NET Core 9.0 MVC
- Entity Framework Core (Code First approach)
- SQL Server LocalDB
- Bootstrap 5
- Razor Views

## Database Schema

### Course Entity
- Id (int, Primary Key)
- Name (string, Required, Max 100 characters)

### Student Entity
- Id (int, Primary Key)
- FullName (string, Required, Max 100 characters)
- Email (string, Required, Email validation)
- CourseId (int, Foreign Key to Course)

## How to Run

1. **Prerequisites**:
   - .NET 9.0 SDK
   - SQL Server LocalDB (usually installed with Visual Studio)

2. **Database Setup**:
   ```bash
   dotnet ef database update
   ```

3. **Run the Application**:
   ```bash
   dotnet run
   ```

4. **Access the Application**:
   - Open your browser and navigate to `http://localhost:5274`
   - Use the navigation menu to access Courses and Students

## Application Structure

### Models
- `Course.cs` - Course entity with navigation property to Students
- `Student.cs` - Student entity with navigation property to Course

### Data Layer
- `ApplicationDbContext.cs` - Entity Framework DbContext with relationship configuration

### Services
- `ICourseService` & `CourseService` - Business logic for Course operations
- `IStudentService` & `StudentService` - Business logic for Student operations

### Controllers
- `CourseController` - Handles Course CRUD operations
- `StudentController` - Handles Student CRUD operations

### Views
- Complete set of Razor views for both Course and Student management
- Bootstrap styling for responsive design
- Form validation with client-side and server-side validation

## Features Implemented

✅ **Models**: Course and Student with One-to-Many relationship  
✅ **Entity Framework Core**: Code First approach with migrations  
✅ **Controllers**: Full CRUD operations for both entities  
✅ **Views**: Complete Razor views with Bootstrap styling  
✅ **Dependency Injection**: Service layer with Scoped lifetime  
✅ **Form Validation**: Required fields and email validation  
✅ **Database**: SQL Server LocalDB with correct schema  
✅ **Navigation**: Links to both Course and Student management  

## Database Connection

The application uses SQL Server LocalDB with the connection string:
```
Server=(localdb)\mssqllocaldb;Database=SchoolAppDb;Trusted_Connection=true;MultipleActiveResultSets=true
```

The database will be created automatically when you run the application for the first time. 