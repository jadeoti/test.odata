# OData Service Test Script
# Run this after starting the service with 'dotnet run'

Write-Host "Testing OData Service Endpoints..." -ForegroundColor Green
Write-Host "Service should be running at http://localhost:5000" -ForegroundColor Yellow
Write-Host ""

# Base URL
$baseUrl = "http://localhost:5000"

# Test basic endpoints
Write-Host "1. Testing OData Metadata..." -ForegroundColor Cyan
try {
    $metadata = Invoke-RestMethod -Uri "$baseUrl/odata/`$metadata" -Method Get
    Write-Host "✓ Metadata endpoint working" -ForegroundColor Green
} catch {
    Write-Host "✗ Metadata endpoint failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "2. Testing Students endpoint..." -ForegroundColor Cyan
try {
    $students = Invoke-RestMethod -Uri "$baseUrl/odata/Students" -Method Get
    Write-Host "✓ Students endpoint working - Found $($students.value.Count) students" -ForegroundColor Green
    $students.value | ForEach-Object { Write-Host "  - $($_.FirstName) $($_.LastName)" -ForegroundColor White }
} catch {
    Write-Host "✗ Students endpoint failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "3. Testing Courses endpoint..." -ForegroundColor Cyan
try {
    $courses = Invoke-RestMethod -Uri "$baseUrl/odata/Courses" -Method Get
    Write-Host "✓ Courses endpoint working - Found $($courses.value.Count) courses" -ForegroundColor Green
    $courses.value | ForEach-Object { Write-Host "  - $($_.Title) ($($_.CourseCode))" -ForegroundColor White }
} catch {
    Write-Host "✗ Courses endpoint failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "4. Testing Grades endpoint..." -ForegroundColor Cyan
try {
    $grades = Invoke-RestMethod -Uri "$baseUrl/odata/Grades" -Method Get
    Write-Host "✓ Grades endpoint working - Found $($grades.value.Count) grades" -ForegroundColor Green
    $grades.value | ForEach-Object { Write-Host "  - Grade $($_.GradeValue) ($($_.LetterGrade))" -ForegroundColor White }
} catch {
    Write-Host "✗ Grades endpoint failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "5. Testing CSDL endpoint..." -ForegroundColor Cyan
try {
    $csdl = Invoke-RestMethod -Uri "$baseUrl/api/Metadata/csdl" -Method Get
    Write-Host "✓ CSDL endpoint working" -ForegroundColor Green
} catch {
    Write-Host "✗ CSDL endpoint failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "6. Testing OData query features..." -ForegroundColor Cyan

# Test filtering
try {
    $filteredStudents = Invoke-RestMethod -Uri "$baseUrl/odata/Students?`$filter=Id eq 1" -Method Get
    Write-Host "✓ Filtering working - Found student: $($filteredStudents.value[0].FirstName) $($filteredStudents.value[0].LastName)" -ForegroundColor Green
} catch {
    Write-Host "✗ Filtering failed: $($_.Exception.Message)" -ForegroundColor Red
}

# Test expansion
try {
    $expandedStudents = Invoke-RestMethod -Uri "$baseUrl/odata/Students?`$expand=Grades" -Method Get
    Write-Host "✓ Expansion working - Student 1 has $($expandedStudents.value[0].Grades.Count) grades" -ForegroundColor Green
} catch {
    Write-Host "✗ Expansion failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""
Write-Host "Service Test Complete!" -ForegroundColor Green
Write-Host ""
Write-Host "Available Endpoints:" -ForegroundColor Yellow
Write-Host "- Swagger UI: $baseUrl/swagger" -ForegroundColor White
Write-Host "- OData Metadata: $baseUrl/odata/`$metadata" -ForegroundColor White
Write-Host "- Students: $baseUrl/odata/Students" -ForegroundColor White
Write-Host "- Courses: $baseUrl/odata/Courses" -ForegroundColor White
Write-Host "- Grades: $baseUrl/odata/Grades" -ForegroundColor White
Write-Host "- CSDL: $baseUrl/api/Metadata/csdl" -ForegroundColor White
