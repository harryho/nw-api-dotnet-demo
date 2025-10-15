# Generate test coverage report for Northwind API

Write-Host "🧪 Running tests with code coverage..." -ForegroundColor Green
Write-Host ""

# Run tests with coverage collection
dotnet test --collect:"XPlat Code Coverage" --results-directory:"./TestResults"

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Tests failed!" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "📊 Generating coverage report..." -ForegroundColor Cyan

# Check if reportgenerator is installed
$reportGenInstalled = Get-Command reportgenerator -ErrorAction SilentlyContinue

if (-not $reportGenInstalled) {
    Write-Host "⚠️  ReportGenerator not found. Installing..." -ForegroundColor Yellow
    dotnet tool install -g dotnet-reportgenerator-globaltool
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ Failed to install ReportGenerator" -ForegroundColor Red
        exit 1
    }
}

# Generate HTML report
reportgenerator `
  -reports:"TestResults/**/coverage.cobertura.xml" `
  -targetdir:"TestResults/CoverageReport" `
  -reporttypes:"Html;JsonSummary;Badges"

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Failed to generate coverage report" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "✅ Coverage report generated!" -ForegroundColor Green
Write-Host ""
Write-Host "📁 Report location: TestResults/CoverageReport/index.html" -ForegroundColor Cyan
Write-Host ""

# Extract coverage percentage from JSON summary
if (Test-Path "TestResults/CoverageReport/Summary.json") {
    $summary = Get-Content "TestResults/CoverageReport/Summary.json" | ConvertFrom-Json
    $coverage = $summary.summary.linecoverage
    Write-Host "📈 Line Coverage: $coverage%" -ForegroundColor Yellow
    Write-Host ""
}

# Ask user if they want to open the report
$response = Read-Host "🌐 Open coverage report in browser? (y/n)"

if ($response -eq 'y' -or $response -eq 'Y') {
    Start-Process "TestResults/CoverageReport/index.html"
}

Write-Host ""
Write-Host "✨ Done!" -ForegroundColor Green
