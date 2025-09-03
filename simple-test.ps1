# Simple OData Service Test
Write-Host "Testing OData Service..." -ForegroundColor Green

$baseUrl = "http://localhost:5000"

Write-Host "Testing Students endpoint..." -ForegroundColor Cyan
try {
    $students = Invoke-RestMethod -Uri "$baseUrl/odata/Students" -Method Get
    Write-Host "Success - Found $($students.value.Count) students" -ForegroundColor Green
} catch {
    Write-Host "Failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "Testing Courses endpoint..." -ForegroundColor Cyan
try {
    $courses = Invoke-RestMethod -Uri "$baseUrl/odata/Courses" -Method Get
    Write-Host "Success - Found $($courses.value.Count) courses" -ForegroundColor Green
} catch {
    Write-Host "Failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "Testing Grades endpoint..." -ForegroundColor Cyan
try {
    $grades = Invoke-RestMethod -Uri "$baseUrl/odata/Grades" -Method Get
    Write-Host "Success - Found $($grades.value.Count) grades" -ForegroundColor Green
} catch {
    Write-Host "Failed: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "Test complete!" -ForegroundColor Green
