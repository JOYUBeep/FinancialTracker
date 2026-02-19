@echo off
REM Build script for FinancialTracker
REM Run from Web folder with: build.bat

cd ..
dotnet build
cd Web
