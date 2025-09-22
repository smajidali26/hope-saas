# Hope SaaS Platform - Development Setup Script
# This script sets up the complete development environment with all monitoring tools

Write-Host "?? Setting up Hope SaaS Platform Development Environment" -ForegroundColor Green
Write-Host "============================================================" -ForegroundColor Green

# Check if Docker is installed and running
Write-Host "?? Checking Docker..." -ForegroundColor Yellow
try {
    $dockerVersion = docker --version
    Write-Host "? Docker found: $dockerVersion" -ForegroundColor Green
    
    # Check if Docker is running
    docker info | Out-Null
    Write-Host "? Docker is running" -ForegroundColor Green
}
catch {
    Write-Host "? Docker is not installed or not running. Please install Docker Desktop and start it." -ForegroundColor Red
    exit 1
}

# Check if .NET 9 SDK is installed
Write-Host "?? Checking .NET 9 SDK..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    if ($dotnetVersion.StartsWith("9.")) {
        Write-Host "? .NET 9 SDK found: $dotnetVersion" -ForegroundColor Green
    } else {
        Write-Host "??  .NET version: $dotnetVersion (recommend .NET 9)" -ForegroundColor Yellow
    }
}
catch {
    Write-Host "? .NET SDK not found. Please install .NET 9 SDK." -ForegroundColor Red
    exit 1
}

# Create necessary directories
Write-Host "?? Creating directories..." -ForegroundColor Yellow
$directories = @("logs", "keys", "monitoring/grafana/dashboards", "monitoring/grafana/datasources")
foreach ($dir in $directories) {
    if (!(Test-Path $dir)) {
        New-Item -ItemType Directory -Path $dir -Force | Out-Null
        Write-Host "? Created directory: $dir" -ForegroundColor Green
    }
}

# Create Grafana datasource configuration
Write-Host "?? Setting up Grafana datasources..." -ForegroundColor Yellow
$datasourceConfig = @"
apiVersion: 1

datasources:
  - name: Prometheus
    type: prometheus
    access: proxy
    url: http://prometheus:9090
    isDefault: true
    editable: true

  - name: Jaeger
    type: jaeger
    access: proxy
    url: http://jaeger:16686
    editable: true

  - name: Seq
    type: seq
    access: proxy
    url: http://seq:5341
    editable: true
"@

$datasourceConfig | Out-File -FilePath "monitoring/grafana/datasources/datasources.yml" -Encoding UTF8
Write-Host "? Grafana datasources configured" -ForegroundColor Green

# Create basic Grafana dashboard
Write-Host "?? Setting up Grafana dashboards..." -ForegroundColor Yellow
$dashboardProvider = @"
apiVersion: 1

providers:
  - name: 'hope-dashboards'
    type: file
    disableDeletion: false
    updateIntervalSeconds: 10
    allowUiUpdates: true
    options:
      path: /etc/grafana/provisioning/dashboards
"@

$dashboardProvider | Out-File -FilePath "monitoring/grafana/dashboards/dashboards.yml" -Encoding UTF8

# Build the application
Write-Host "?? Building Hope SaaS Platform..." -ForegroundColor Yellow
try {
    dotnet build src/Hope.Api/Hope.Api.csproj --configuration Release
    Write-Host "? Application built successfully" -ForegroundColor Green
}
catch {
    Write-Host "? Build failed. Please check the errors above." -ForegroundColor Red
    exit 1
}

# Start the development environment
Write-Host "?? Starting development environment with Docker Compose..." -ForegroundColor Yellow
try {
    docker-compose up -d
    Write-Host "? Development environment started" -ForegroundColor Green
}
catch {
    Write-Host "? Failed to start development environment" -ForegroundColor Red
    exit 1
}

# Wait for services to be ready
Write-Host "? Waiting for services to be ready..." -ForegroundColor Yellow
Start-Sleep -Seconds 30

# Check service health
Write-Host "?? Checking service health..." -ForegroundColor Yellow

$services = @(
    @{ Name = "Hope API"; Url = "http://localhost:5000/health"; Port = 5000 },
    @{ Name = "SQL Server"; Port = 1433 },
    @{ Name = "Redis"; Port = 6379 },
    @{ Name = "Jaeger UI"; Url = "http://localhost:16686"; Port = 16686 },
    @{ Name = "Prometheus"; Url = "http://localhost:9090"; Port = 9090 },
    @{ Name = "Grafana"; Url = "http://localhost:3000"; Port = 3000 },
    @{ Name = "Seq"; Url = "http://localhost:5341"; Port = 5341 },
    @{ Name = "MailHog"; Url = "http://localhost:8025"; Port = 8025 }
)

foreach ($service in $services) {
    try {
        if ($service.Url) {
            $response = Invoke-WebRequest -Uri $service.Url -UseBasicParsing -TimeoutSec 5
            if ($response.StatusCode -eq 200) {
                Write-Host "? $($service.Name) is healthy" -ForegroundColor Green
            }
        } else {
            # Just check if port is listening
            $connection = Test-NetConnection -ComputerName localhost -Port $service.Port -InformationLevel Quiet
            if ($connection) {
                Write-Host "? $($service.Name) is running on port $($service.Port)" -ForegroundColor Green
            } else {
                Write-Host "??  $($service.Name) may not be ready on port $($service.Port)" -ForegroundColor Yellow
            }
        }
    }
    catch {
        Write-Host "??  $($service.Name) is not ready yet" -ForegroundColor Yellow
    }
}

Write-Host ""
Write-Host "?? Hope SaaS Platform Development Environment Setup Complete!" -ForegroundColor Green
Write-Host "============================================================" -ForegroundColor Green
Write-Host ""
Write-Host "?? Application URLs:" -ForegroundColor Cyan
Write-Host "  • Hope API:          http://localhost:5000" -ForegroundColor White
Write-Host "  • Hope API (HTTPS):  https://localhost:5001" -ForegroundColor White
Write-Host "  • Swagger UI:        http://localhost:5000/swagger" -ForegroundColor White
Write-Host "  • Health Checks:     http://localhost:5000/health" -ForegroundColor White
Write-Host ""
Write-Host "?? Monitoring URLs:" -ForegroundColor Cyan
Write-Host "  • Grafana:           http://localhost:3000 (admin/Hope123!@#)" -ForegroundColor White
Write-Host "  • Prometheus:        http://localhost:9090" -ForegroundColor White
Write-Host "  • Jaeger:            http://localhost:16686" -ForegroundColor White
Write-Host "  • Seq Logs:          http://localhost:5341" -ForegroundColor White
Write-Host ""
Write-Host "?? Development Tools:" -ForegroundColor Cyan
Write-Host "  • MailHog:           http://localhost:8025" -ForegroundColor White
Write-Host "  • MiniProfiler:      http://localhost:5000/profiler/results-index" -ForegroundColor White
Write-Host "  • Metrics:           http://localhost:5000/metrics" -ForegroundColor White
Write-Host ""
Write-Host "???  Database Info:" -ForegroundColor Cyan
Write-Host "  • SQL Server:        localhost:1433 (sa/Hope123!@#)" -ForegroundColor White
Write-Host "  • Redis:             localhost:6379 (password: Hope123!@#)" -ForegroundColor White
Write-Host ""
Write-Host "?? Next Steps:" -ForegroundColor Cyan
Write-Host "  1. Open http://localhost:5000 to verify the API is running" -ForegroundColor White
Write-Host "  2. Check http://localhost:5000/health for health status" -ForegroundColor White
Write-Host "  3. Explore the API documentation at http://localhost:5000/swagger" -ForegroundColor White
Write-Host "  4. Monitor application metrics in Grafana at http://localhost:3000" -ForegroundColor White
Write-Host "  5. View distributed traces in Jaeger at http://localhost:16686" -ForegroundColor White
Write-Host ""
Write-Host "?? Useful Commands:" -ForegroundColor Cyan
Write-Host "  • View logs:         docker-compose logs -f hope-api" -ForegroundColor White
Write-Host "  • Stop environment:  docker-compose down" -ForegroundColor White
Write-Host "  • Restart services:  docker-compose restart" -ForegroundColor White
Write-Host "  • Run migrations:    dotnet ef database update --project src/Hope.Infrastructure" -ForegroundColor White
Write-Host ""