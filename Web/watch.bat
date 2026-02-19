@echo off
REM Watch and run script for FinancialTracker
REM Run from Web folder with: watch.bat

dotnet watch --project .. run --urls "http://localhost:3000"
