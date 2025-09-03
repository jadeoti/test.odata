# Complete OData + REST API Service Documentation

## 🎯 Project Overview

This is a comprehensive **dual-API web service** built with .NET 8 that provides both **OData v4** and **traditional REST** endpoints for managing academic data. The service features Student, Course, and Grade entities with full CRUD operations, advanced querying capabilities, and comprehensive CourseCode filtering.

## 🏗️ Architecture

### **Dual API Design**
- **OData v4 API** (`/odata/*`) - Standards-compliant OData service with advanced querying
- **Plain REST API** (`/api/*`) - Traditional REST endpoints optimized for specific use cases
- **Shared Data Layer** - Single Entity Framework Core context serving both APIs
- **In-Memory Database** - Fast development and testing with sample data

### **Technology Stack**
- **.NET 8.0** - Latest .NET framework
- **ASP.NET Core Web API** - High-performance web framework
- **Entity Framework Core 8.0** - ORM with In-Memory provider
- **Microsoft.AspNetCore.OData 8.2.3** - Official OData v4 implementation
- **Swashbuckle.AspNetCore 6.5.0** - Swagger/OpenAPI documentation

## 📊 Data Model

### **Student Entity**
```csharp
public class Student
{
    public int Id { get; set; }                    // Primary Key
    public string FirstName { get; set; }          // Required, Max 100 chars
    public string LastName { get; set; }           // Required, Max 100 chars
    public string Email { get; set; }              // Max 100 chars
    public DateTime EnrollmentDate { get; set; }   // Required
    public ICollection<Grade> Grades { get; set; } // Navigation Property
}
```

### **Course Entity**
```csharp
public class Course
{
    public int Id { get; set; }                    // Primary Key
    public string Title { get; set; }              // Required, Max 100 chars
    public string Description { get; set; }        // Max 500 chars
    public int Credits { get; set; }               // Required
    public string CourseCode { get; set; }         // Max 20 chars (e.g., "MATH101")
    public ICollection<Grade> Grades { get; set; } // Navigation Property
}
```

### **Grade Entity**
```csharp
public class Grade
{
    public int Id { get; set; }                    // Primary Key
    public int StudentId { get; set; }             // Foreign Key
    public int CourseId { get; set; }              // Foreign Key
    public decimal GradeValue { get; set; }        // 0.0 - 4.0 GPA scale
    public string LetterGrade { get; set; }        // A, B, C, D, F, etc.
    public DateTime DateAssigned { get; set; }     // Required
    public Student Student { get; set; }           // Navigation Property
    public Course Course { get; set; }             // Navigation Property
}
```

### **Relationships**
- **Student → Grades** (One-to-Many)
- **Course → Grades** (One-to-Many)
- **Grade → Student** (Many-to-One)
- **Grade → Course** (Many-to-One)

## 🔷 OData v4 API

### **Base URL**
```
http://localhost:5000/odata
```

### **Entity Sets**
- `GET /odata/Students` - Student collection
- `GET /odata/Courses` - Course collection  
- `GET /odata/Grades` - Grade collection
- `GET /odata/$metadata` - Service metadata

### **OData Query Options**

#### **$filter - Filtering**
```http
# Students enrolled after 2024
GET /odata/Students?$filter=EnrollmentDate gt 2024-01-01T00:00:00Z

# Courses by CourseCode
GET /odata/Courses?$filter=CourseCode eq 'MATH101'

# Multiple CourseCode search
GET /odata/Courses?$filter=CourseCode eq 'MATH101' or CourseCode eq 'CS101'

# CourseCode pattern matching
GET /odata/Courses?$filter=contains(CourseCode, 'CS')
GET /odata/Courses?$filter=startswith(CourseCode, 'MATH')
GET /odata/Courses?$filter=endswith(CourseCode, '101')

# High grades
GET /odata/Grades?$filter=GradeValue gt 3.5

# Students in specific course via navigation
GET /odata/Grades?$filter=Course/CourseCode eq 'MATH101'
```

#### **$expand - Navigation Properties**
```http
# Students with their grades
GET /odata/Students?$expand=Grades

# Students with grades and course details
GET /odata/Students?$expand=Grades($expand=Course)

# Courses with enrolled students
GET /odata/Courses?$expand=Grades($expand=Student)

# Filtered expansion
GET /odata/Students?$expand=Grades($filter=GradeValue gt 3.0)
```

#### **$select - Field Selection**
```http
# Student names only
GET /odata/Students?$select=FirstName,LastName,Email

# Course essentials
GET /odata/Courses?$select=Title,CourseCode,Credits
```

#### **$orderby - Sorting**
```http
# Students by last name
GET /odata/Students?$orderby=LastName

# Courses by credits descending
GET /odata/Courses?$orderby=Credits desc

# Grades by value and date
GET /odata/Grades?$orderby=GradeValue desc,DateAssigned desc
```

#### **$top/$skip - Pagination**
```http
# First 5 students
GET /odata/Students?$top=5

# Skip first 10, take next 5
GET /odata/Students?$skip=10&$top=5
```

#### **$count - Counting**
```http
# Count with results
GET /odata/Students?$count=true

# Count only
GET /odata/Students/$count
```

### **Complex OData Queries**
```http
# Students with A grades in Computer Science courses
GET /odata/Students?$expand=Grades($filter=LetterGrade eq 'A' and contains(Course/CourseCode, 'CS');$expand=Course)

# Recent high-performing students
GET /odata/Students?$filter=EnrollmentDate gt 2023-01-01T00:00:00Z&$expand=Grades($filter=GradeValue gt 3.5)

# Course performance analysis
GET /odata/Courses?$expand=Grades($expand=Student)&$filter=Credits gt 3
```

## 🔶 Plain REST API

### **Base URL**
```
http://localhost:5000/api
```

### **Students API** (`/api/ApiStudents`)

#### **Core Operations**
```http
GET    /api/ApiStudents                    # List all students
GET    /api/ApiStudents/{id}               # Get student by ID
POST   /api/ApiStudents                    # Create student
PUT    /api/ApiStudents/{id}               # Update student
DELETE /api/ApiStudents/{id}               # Delete student
```

#### **Advanced Operations**
```http
GET /api/ApiStudents?page=1&pageSize=10&search=John&includeGrades=true
GET /api/ApiStudents/{id}/grades           # Student's grades
GET /api/ApiStudents/{id}/stats            # Student statistics
GET /api/ApiStudents/count                 # Total count
GET /api/ApiStudents/search/{term}         # Search students
GET /api/ApiStudents/enrolled-after/{date} # Students enrolled after date
```

### **Courses API** (`/api/ApiCourses`)

#### **Core Operations**
```http
GET    /api/ApiCourses                     # List all courses
GET    /api/ApiCourses/{id}                # Get course by ID
POST   /api/ApiCourses                     # Create course
PUT    /api/ApiCourses/{id}                # Update course
DELETE /api/ApiCourses/{id}                # Delete course
```

#### **CourseCode Operations**
```http
GET /api/ApiCourses/code/{courseCode}              # Get course by code
GET /api/ApiCourses/code/{courseCode}/students     # Students in course
GET /api/ApiCourses/code/{courseCode}/stats        # Course statistics
GET /api/ApiCourses/search/code/{pattern}          # Search by code pattern
GET /api/ApiCourses/prefix/{prefix}                # Courses by prefix
GET /api/ApiCourses/credits/{minCredits}           # Courses by min credits
```

### **Grades API** (`/api/ApiGrades`)

#### **Core Operations**
```http
GET    /api/ApiGrades                      # List all grades
GET    /api/ApiGrades/{id}                 # Get grade by ID
POST   /api/ApiGrades                      # Create grade
PUT    /api/ApiGrades/{id}                 # Update grade
DELETE /api/ApiGrades/{id}                 # Delete grade
```

#### **Advanced Operations**
```http
GET /api/ApiGrades?studentId=1&courseCode=MATH101&minGrade=3.0&includeDetails=true
GET /api/ApiGrades/student/{studentId}                     # Grades by student
GET /api/ApiGrades/course/code/{courseCode}               # Grades by course code
GET /api/ApiGrades/student/{studentId}/course/code/{courseCode} # Specific grade
GET /api/ApiGrades/stats/student/{studentId}              # Student statistics
GET /api/ApiGrades/stats/course/code/{courseCode}         # Course statistics
GET /api/ApiGrades/letter/{letterGrade}                   # Grades by letter
GET /api/ApiGrades/above/{threshold}                      # Grades above threshold
GET /api/ApiGrades/recent/{days}                          # Recent grades
```

## 📋 CourseCode Query Examples

### **OData CourseCode Queries**
```http
# Exact match
GET /odata/Courses?$filter=CourseCode eq 'MATH101'

# Pattern matching
GET /odata/Courses?$filter=contains(CourseCode, 'CS')
GET /odata/Courses?$filter=startswith(CourseCode, 'MATH')
GET /odata/Courses?$filter=endswith(CourseCode, '101')

# Multiple codes
GET /odata/Courses?$filter=CourseCode in ('MATH101','CS101','PHYS101')

# Students in course via navigation
GET /odata/Grades?$filter=Course/CourseCode eq 'MATH101'&$expand=Student

# Course with students
GET /odata/Courses?$filter=CourseCode eq 'CS101'&$expand=Grades($expand=Student)

# Complex: High-performing CS students
GET /odata/Grades?$filter=Course/CourseCode eq 'CS101' and GradeValue gt 3.5&$expand=Student,Course
```

### **REST CourseCode Queries**
```http
# Direct course access
GET /api/ApiCourses/code/MATH101

# Course students
GET /api/ApiCourses/code/MATH101/students

# Course grades
GET /api/ApiGrades/course/code/MATH101

# Course statistics
GET /api/ApiGrades/stats/course/code/MATH101

# Pattern searches
GET /api/ApiCourses/search/code/CS
GET /api/ApiCourses/prefix/MATH

# Student grade in specific course
GET /api/ApiGrades/student/1/course/code/MATH101
```

## 📊 Statistics & Analytics

### **Student Statistics** (`/api/ApiGrades/stats/student/{id}`)
```json
{
  "studentId": 1,
  "studentName": "John Doe",
  "email": "john.doe@example.com",
  "totalGrades": 3,
  "gpa": 3.5,
  "weightedGPA": 3.6,
  "totalCredits": 10,
  "highestGrade": 4.0,
  "lowestGrade": 3.0,
  "gradeDistribution": [
    { "letterGrade": "A", "count": 1 },
    { "letterGrade": "B+", "count": 2 }
  ],
  "courseGrades": [...]
}
```

### **Course Statistics** (`/api/ApiGrades/stats/course/code/{courseCode}`)
```json
{
  "courseCode": "MATH101",
  "courseName": "Mathematics 101",
  "credits": 3,
  "totalStudents": 15,
  "averageGrade": 3.2,
  "highestGrade": 4.0,
  "lowestGrade": 2.0,
  "passRate": 93.3,
  "gradeDistribution": [
    { "letterGrade": "A", "count": 5, "percentage": 33.3 },
    { "letterGrade": "B", "count": 7, "percentage": 46.7 },
    { "letterGrade": "C", "count": 3, "percentage": 20.0 }
  ],
  "studentPerformance": [...]
}
```

## 🔧 Setup & Running

### **Prerequisites**
- .NET 8 SDK
- Visual Studio 2022 or VS Code

### **Installation**
```bash
# Clone or download the project
cd test.odata

# Restore packages
dotnet restore

# Build the project
dotnet build

# Run the service
dotnet run
```

### **Service URLs**
- **HTTPS**: `https://localhost:7000`
- **HTTP**: `http://localhost:5000`
- **Swagger UI**: `http://localhost:5000/swagger`

## 🧪 Testing

### **Automated Testing**
```bash
# Run comprehensive test script
.\test-dual-apis.ps1

# Run simple test
.\simple-test.ps1
```

### **Manual Testing**
1. **Swagger UI**: Visit `/swagger` for interactive API testing
2. **OData Explorer**: Use OData-specific tools
3. **Postman**: Import the API collections
4. **curl**: Use the provided command examples

### **Sample Data**
The service includes pre-seeded test data:

**Students:**
- John Doe (john.doe@example.com)
- Jane Smith (jane.smith@example.com)  
- Bob Johnson (bob.johnson@example.com)

**Courses:**
- MATH101 - Mathematics 101 (3 credits)
- CS101 - Computer Science 101 (4 credits)
- PHYS101 - Physics 101 (3 credits)

**Grades:**
- Multiple realistic grade assignments linking students to courses

## 📈 Performance Considerations

### **OData API**
- **Strengths**: Flexible querying, standard compliance, reduced over-fetching
- **Considerations**: Generic implementation may be slower for specific use cases
- **Best For**: Complex queries, enterprise integration, admin interfaces

### **REST API**
- **Strengths**: Optimized endpoints, better performance, custom business logic
- **Considerations**: May require multiple requests for complex data needs
- **Best For**: Mobile apps, known access patterns, public APIs

## 🔒 Production Considerations

### **Security** (Not implemented in demo)
- Authentication & Authorization
- API rate limiting
- Input validation & sanitization
- HTTPS enforcement

### **Database** (Demo uses In-Memory)
- Replace with persistent database (SQL Server, PostgreSQL, etc.)
- Database migrations
- Connection pooling
- Backup strategies

### **Performance**
- Caching strategies
- Query optimization
- Response compression
- Load balancing

### **Monitoring**
- Application logging
- Performance metrics
- Health checks
- Error tracking

## 📚 Additional Resources

### **Documentation**
- [OData v4 Specification](https://docs.oasis-open.org/odata/odata/v4.01/odata-v4.01-part1-protocol.html)
- [ASP.NET Core OData](https://docs.microsoft.com/en-us/odata/webapi/getting-started)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)

### **Tools**
- [OData Explorer](http://services.odata.org/ODataExplorer/)
- [Postman](https://www.postman.com/)
- [Swagger UI](https://swagger.io/tools/swagger-ui/)

## 🎉 Conclusion

This dual-API service demonstrates how to effectively combine the power and flexibility of OData v4 with the simplicity and performance of traditional REST APIs. Choose the right API style for each use case:

- **Use OData** for complex queries, enterprise integration, and flexible data access
- **Use REST** for simple operations, mobile apps, and performance-critical scenarios

Both APIs share the same robust data model and provide comprehensive CourseCode querying capabilities, making this service suitable for a wide range of academic management applications.
