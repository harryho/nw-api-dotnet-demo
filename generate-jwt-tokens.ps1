# Generate JWT tokens for testing with different roles and permissions
# The tokens will be automatically inserted into local-test.http file

# Configuration
$API_PORT = 5117  # HTTP port for the API

Write-Host "Generating JWT tokens for Northwind API testing..." -ForegroundColor Green
Write-Host ""

# Create local-test.http from template if it doesn't exist
if (-Not (Test-Path "local-test.http")) {
    Copy-Item "local-test-template.http" "local-test.http"
    Write-Host "Created local-test.http from template" -ForegroundColor Yellow
}

# Navigate to API project
Push-Location "Northwind.Api"

try {
    # Staff with read permission
    Write-Host "Creating token for Staff with read permission..." -ForegroundColor Cyan
    $staffReadOutput = dotnet user-jwts create --role Staff --scope "customers:read" 2>&1
    $staffReadToken = ($staffReadOutput | Select-String "Token: (.+)" | ForEach-Object { $_.Matches.Groups[1].Value })
    
    # Staff with write permission
    Write-Host "Creating token for Staff with write permission..." -ForegroundColor Cyan
    $staffWriteOutput = dotnet user-jwts create --role Staff --scope "customers:write" 2>&1
    $staffWriteToken = ($staffWriteOutput | Select-String "Token: (.+)" | ForEach-Object { $_.Matches.Groups[1].Value })
    
    # Admin with read permission
    Write-Host "Creating token for Admin with read permission..." -ForegroundColor Cyan
    $adminReadOutput = dotnet user-jwts create --role Admin --scope "customers:read" 2>&1
    $adminReadToken = ($adminReadOutput | Select-String "Token: (.+)" | ForEach-Object { $_.Matches.Groups[1].Value })
    
    # Admin with write permission
    Write-Host "Creating token for Admin with write permission..." -ForegroundColor Cyan
    $adminWriteOutput = dotnet user-jwts create --role Admin --scope "customers:write" 2>&1
    $adminWriteToken = ($adminWriteOutput | Select-String "Token: (.+)" | ForEach-Object { $_.Matches.Groups[1].Value })

    Pop-Location

    # Update local-test.http file with tokens
    $testFile = Get-Content "local-test.http" -Raw
    $testFile = $testFile -replace '@STAFF_READ_TOKEN=.*', "@STAFF_READ_TOKEN=$staffReadToken"
    $testFile = $testFile -replace '@STAFF_WRITE_TOKEN=.*', "@STAFF_WRITE_TOKEN=$staffWriteToken"
    $testFile = $testFile -replace '@ADMIN_READ_TOKEN=.*', "@ADMIN_READ_TOKEN=$adminReadToken"
    $testFile = $testFile -replace '@ADMIN_WRITE_TOKEN=.*', "@ADMIN_WRITE_TOKEN=$adminWriteToken"
    
    # Update port in local-test.http file
    $testFile = $testFile -replace 'localhost:\d{4}', "localhost:$API_PORT"
    
    $testFile | Set-Content "local-test.http" -NoNewline

    Write-Host ""
    Write-Host "✓ All tokens generated successfully!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Tokens have been updated in local-test.http" -ForegroundColor Green
    Write-Host "You can now test the API using VS Code REST Client extension" -ForegroundColor Yellow
    Write-Host "API Port configured: $API_PORT" -ForegroundColor Cyan
}
catch {
    Pop-Location
    Write-Host "Error generating tokens: $_" -ForegroundColor Red
    exit 1
}