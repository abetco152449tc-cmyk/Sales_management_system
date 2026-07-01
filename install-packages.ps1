# install-packages.ps1
Write-Host "Installing NuGet packages..." -ForegroundColor Green

# Core dependencies
dotnet add package Microsoft.Extensions.DependencyInjection --version 8.0.0
dotnet add package Microsoft.Extensions.Configuration --version 8.0.0
dotnet add package Microsoft.Extensions.Configuration.Json --version 8.0.0

# Database access
dotnet add package System.Data.SqlClient --version 4.8.6
dotnet add package Dapper --version 2.1.35

# Security
dotnet add package BCrypt.Net-Next --version 4.0.3

# Logging (optional but recommended)
dotnet add package Serilog --version 3.1.1
dotnet add package Serilog.Sinks.File --version 5.0.0

Write-Host "All packages installed successfully!" -ForegroundColor Green