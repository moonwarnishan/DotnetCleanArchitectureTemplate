# PowerShell script to install the template
Write-Host "Installing Clean Architecture JWT Authentication Template..." -ForegroundColor Green

# Uninstall existing template if it exists
Write-Host "Removing existing template if installed..." -ForegroundColor Yellow
dotnet new uninstall CleanAuth.Template 2>$null

# Install the template
Write-Host "Installing template..." -ForegroundColor Yellow
dotnet new install ./AuthTemplate

Write-Host "Template installed successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "Usage:" -ForegroundColor Cyan
Write-Host "  dotnet new cleanauth -n YourProjectName" -ForegroundColor White
Write-Host ""
Write-Host "Example:" -ForegroundColor Cyan
Write-Host "  dotnet new cleanauth -n MyAwesomeAPI" -ForegroundColor White
Write-Host "  cd MyAwesomeAPI" -ForegroundColor White
Write-Host "  docker-compose up -d" -ForegroundColor White
Write-Host "  dotnet run --project src/MyAwesomeAPI.API" -ForegroundColor White