@echo off
REM Run script for FinancialTracker
REM Run from Web folder with: run.bat

cd ..
dotnet run --urls "http://localhost:3000"
cd Web
