# Coverage Report Script for FisioTrackWeb
# Usage: Run this script from the solution root directory

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  FisioTrackWeb Coverage Report" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Get the solution directory
$SolutionDir = $PSScriptRoot

# Run tests with coverage
Write-Host "`nRunning tests with coverage..." -ForegroundColor Yellow
dotnet test "$SolutionDir/FisioTrackWeb.Test/FisioTrackWeb.Test.csproj" `
    --no-build `
    --verbosity quiet `
    -p:CollectCoverage=true `
    -p:CoverletOutputFormat=opencover `
    -p:CoverletOutput="$SolutionDir/FisioTrackWeb.Test/TestResults/coverage.opencover.xml" `
    -p:ExcludeByAttribute="*.ExcludeFromCodeCoverage*" `
    -p:Exclude="[*]*.Infrastructure.*,[*]*.Domain.*,[*]*.DTOs*.[*],[*]*.Mappings*.[*],[*]*.DependencyInjection*.[*],[*]*.Services.*.[*],[*]*.Ports.*.[*]"

if ($LASTEXITCODE -ne 0) {
    Write-Host "Tests failed!" -ForegroundColor Red
    exit 1
}

Write-Host "Tests passed! Generating coverage report..." -ForegroundColor Green

# Generate HTML report
dotnet reportgenerator `
    -reports:"$SolutionDir/FisioTrackWeb.Test/TestResults/coverage.opencover.xml" `
    -targetdir:"$SolutionDir/FisioTrackWeb.Test/TestResults/CoverageReport" `
    -reporttypes:Html `
    -assemblyfilters:"-*.Infrastructure;-*.Domain" `
    -classfilters:"-*.DTOs*;-*.Mappings*;-*.DependencyInjection*;-*.Services.*;-*.Ports.*"

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n========================================" -ForegroundColor Green
    Write-Host "  Coverage report generated!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "Report location: $SolutionDir\FisioTrackWeb.Test\TestResults\CoverageReport\index.html" -ForegroundColor Cyan
    
    # Open the report in browser
    Write-Host "`nOpening coverage report in browser..." -ForegroundColor Yellow
    Start-Process "C:\Program Files\Google\Chrome\Application\chrome.exe" -ArgumentList "$SolutionDir\FisioTrackWeb.Test\TestResults\CoverageReport\index.html" -ErrorAction SilentlyContinue
    
    # Try Edge if Chrome not found
    if ($LASTEXITCODE -ne 0) {
        Start-Process "msedge.exe" -ArgumentList "$SolutionDir\FisioTrackWeb.Test\TestResults\CoverageReport\index.html" -ErrorAction SilentlyContinue
    }
    
    # Try default browser as fallback
    if ($LASTEXITCODE -ne 0) {
        Start-Process "$SolutionDir\FisioTrackWeb.Test\TestResults\CoverageReport\index.html"
    }
} else {
    Write-Host "Failed to generate coverage report" -ForegroundColor Red
    exit 1
}
