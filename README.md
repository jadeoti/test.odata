# OData School Management Service

A tiny OData-enabled web service built with .NET 8 that manages Student, Course, and Grade entities.

## Features

- **OData v4 Support**: Full OData query capabilities including $filter, $select, $expand, $orderby, $top, $skip, and $count
- **Entity Framework Core**: In-memory database with seeded test data
- **RESTful API**: Standard CRUD operations for all entities
- **CSDL Metadata**: Auto-generated Common Schema Definition Language file
- **Swagger Integration**: API documentation and testing interface

## Entities

### Student
- Id (Primary Key)
- FirstName
- LastName
- Email
- EnrollmentDate
- Navigation: Grades (Collection)

### Course
- Id (Primary Key)
- Title
- Description
- Credits
- CourseCode
- Navigation: Grades (Collection)

### Grade
- Id (Primary Key)
- StudentId (Foreign Key)
- CourseId (Foreign Key)
- GradeValue (0.0 - 4.0)
- LetterGrade
- DateAssigned
- Navigation: Student, Course

## Getting Started

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 or VS Code

### Running the Application

```bash
# Restore packages
dotnet restore

# Run the application
dotnet run
```

The service will be available at:
- HTTPS: `https://localhost:7000`
- HTTP: `http://localhost:5000`

## OData Endpoints

### Base OData Endpoint
```
https://localhost:7000/odata
```

### Entity Sets
- **Students**: `/odata/Students`
- **Courses**: `/odata/Courses`
- **Grades**: `/odata/Grades`

### Metadata
- **OData Metadata**: `/odata/$metadata`
- **CSDL File**: `/api/Metadata/csdl`

## Example Queries

### Basic Queries
```http
# Get all students
GET /odata/Students

# Get all courses
GET /odata/Courses

# Get all grades
GET /odata/Grades
```

### Filtering
```http
# Students enrolled after 2024
GET /odata/Students?$filter=EnrollmentDate gt 2024-01-01T00:00:00Z

# Courses with more than 3 credits
GET /odata/Courses?$filter=Credits gt 3

# Grades with GPA above 3.5
GET /odata/Grades?$filter=GradeValue gt 3.5
```

### Expansion (Navigation Properties)
```http
# Students with their grades
GET /odata/Students?$expand=Grades

# Students with grades and course details
GET /odata/Students?$expand=Grades($expand=Course)

# Courses with enrolled students
GET /odata/Courses?$expand=Grades($expand=Student)
```

### Selection
```http
# Only student names and emails
GET /odata/Students?$select=FirstName,LastName,Email

# Course titles and codes only
GET /odata/Courses?$select=Title,CourseCode
```

### Ordering
```http
# Students ordered by last name
GET /odata/Students?$orderby=LastName

# Courses ordered by credits descending
GET /odata/Courses?$orderby=Credits desc

# Grades ordered by grade value descending
GET /odata/Grades?$orderby=GradeValue desc
```

### Pagination
```http
# First 5 students
GET /odata/Students?$top=5

# Skip first 2 students, take next 3
GET /odata/Students?$skip=2&$top=3
```

### Counting
```http
# Count of all students
GET /odata/Students?$count=true

# Count only
GET /odata/Students/$count
```

### Complex Queries
```http
# Students with A grades in Computer Science courses
GET /odata/Students?$expand=Grades($filter=LetterGrade eq 'A';$expand=Course($filter=contains(Title,'Computer')))

# Students with their average GPA (using filter and expand)
GET /odata/Students?$expand=Grades&$select=FirstName,LastName,Grades

# Recent grades (last 30 days) with student and course info
GET /odata/Grades?$filter=DateAssigned gt 2024-08-01T00:00:00Z&$expand=Student,Course&$orderby=DateAssigned desc
```

## CRUD Operations

### Creating a Student
```http
POST /odata/Students
Content-Type: application/json

{
  "FirstName": "Alice",
  "LastName": "Wonder",
  "Email": "alice.wonder@example.com",
  "EnrollmentDate": "2024-09-01T00:00:00Z"
}
```

### Updating a Course
```http
PUT /odata/Courses(1)
Content-Type: application/json

{
  "Id": 1,
  "Title": "Advanced Mathematics",
  "Description": "Advanced Mathematical Concepts",
  "Credits": 4,
  "CourseCode": "MATH201"
}
```

### Deleting a Grade
```http
DELETE /odata/Grades(1)
```

## Sample Data

The service includes pre-seeded data:

**Students:**
- John Doe (john.doe@example.com)
- Jane Smith (jane.smith@example.com)
- Bob Johnson (bob.johnson@example.com)

**Courses:**
- Mathematics 101 (MATH101) - 3 credits
- Computer Science 101 (CS101) - 4 credits
- Physics 101 (PHYS101) - 3 credits

**Grades:**
- Various grades linking students to courses with GPA values and letter grades

## Development

### Project Structure
```
TestOData/
├── Controllers/          # OData controllers
├── Data/                 # Entity Framework context
├── Models/               # Entity models
├── Program.cs            # Application startup
├── TestOData.csproj     # Project file
├── metadata.csdl        # CSDL metadata file
└── README.md            # This file
```

### Key Technologies
- ASP.NET Core 8
- Microsoft.AspNetCore.OData 8.2.3
- Entity Framework Core 8.0 (In-Memory)
- Swagger/OpenAPI

## Testing

Use the Swagger UI at `/swagger` or tools like Postman to test the OData endpoints.

For advanced OData testing, try:
- [OData Explorer](http://services.odata.org/ODataExplorer/)
- [Postman OData Collection](https://www.postman.com/collections/)

## Notes

- This is a demonstration service using in-memory database
- Data is reset on each application restart
- For production use, replace with a persistent database (SQL Server, PostgreSQL, etc.)
- Consider adding authentication and authorization for production scenarios
