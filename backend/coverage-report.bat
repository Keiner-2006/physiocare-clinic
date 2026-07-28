@echo off
echo ========================================
echo   FisioTrackWeb Coverage Report
echo ========================================
echo.

REM Build the solution first (required for coverage)
echo Building solution...
dotnet build FisioTrackWeb.sln --configuration Release

if errorlevel 1 (
    echo Build failed!
    pause
    exit /b 1
)

echo Build successful! Running tests with coverage...
echo.

REM Run tests with coverage and generate report
dotnet test FisioTrackWeb.Test/FisioTrackWeb.Test.csproj --no-build --configuration Release --verbosity quiet -p:CollectCoverage=true -p:CoverletOutputFormat=opencover -p:CoverletOutput=FisioTrackWeb.Test/TestResults/coverage.opencover.xml

if errorlevel 1 (
    echo Tests failed!
    pause
    exit /b 1
)

echo Tests passed! Generating coverage report...
echo.

REM Generate HTML report using reportgenerator - INCLUDE Application and Api, EXCLUDE Infrastructure and Domain
dotnet reportgenerator -reports:"FisioTrackWeb.Test/TestResults/coverage.opencover.xml" -targetdir:"FisioTrackWeb.Test/TestResults/CoverageReport" -reporttypes:Html -assemblyfilters:-*.Infrastructure;-*.Domain -classfilters:-*.DTOs*;-*.Mappings*;-*.DependencyInjection*;-*.Services.*;-*.Ports.*

echo.
echo ========================================
echo   Coverage report generated!
echo ========================================
echo Report location: FisioTrackWeb.Test\TestResults\CoverageReport\index.html
echo.

REM Open the report in default browser
start FisioTrackWeb.Test\TestResults\CoverageReport\index.html

pause
