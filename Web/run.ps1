# PowerShell run script for FinancialTracker
# Run from Web folder with: .\run.ps1

Push-Location ..
dotnet run --urls "http://localhost:3000"
Pop-Location
