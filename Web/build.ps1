# PowerShell build script for FinancialTracker
# Run from Web folder with: .\build.ps1

Push-Location ..
dotnet build
Pop-Location
