# Hope SaaS Platform - Validation and Testing Script
# This script validates that all infrastructure components are working correctly

Write-Host "?? Hope SaaS Platform - Infrastructure Validation" -ForegroundColor Green
Write-Host "=================================================" -ForegroundColor Green

$testResults = @()

# Function to test HTTP endpoint
function Test-HttpEndpoint {
    param(
        [string]$Name,
        [string]$Url,
        [int]$ExpectedStatus = 200,
        [int]$TimeoutSeconds = 10
    )
    
    try {
        $response = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec $TimeoutSeconds
        if ($response.StatusCode -eq $ExpectedStatus) {
            Write-Host "? $Name - OK ($($response.StatusCode))" -ForegroundColor Green
            return @{ Name = $Name; Status = "PASS"; Details = "HTTP $($response.StatusCode)" }
        } else {
            Write-Host "??  $Name - Unexpected status ($($response.StatusCode))" -ForegroundColor Yellow
            return @{ Name = $Name; Status = "WARN"; Details = "HTTP $($response.StatusCode)" }
        }
    }
    catch {
        Write-Host "? $Name - FAILED ($($_.Exception.Message))" -ForegroundColor Red
        return @{ Name = $Name; Status = "FAIL"; Details = $_.Exception.Message }
    }
}

# Function to test TCP port
function Test-TcpPort {
    param(
        [string]$Name,
        [string]$Host = "localhost",
        [int]$Port,
        [int]$TimeoutSeconds = 5
    )
    
    try {
        $connection = Test-NetConnection -ComputerName $Host -Port $Port -InformationLevel Quiet -WarningAction SilentlyContinue
        if ($connection) {
            Write-Host "? $Name - Port $Port is open" -ForegroundColor Green
            return @{ Name = $Name; Status = "PASS"; Details = "Port $Port open" }
        } else {
            Write-Host "? $Name - Port $Port is not accessible" -ForegroundColor Red
            return @{ Name = $Name; Status = "FAIL"; Details = "Port $Port closed" }
        }
    }
    catch {
        Write-Host "? $Name - Connection failed ($($_.Exception.Message))" -ForegroundColor Red
        return @{ Name = $Name; Status = "FAIL"; Details = $_.Exception.Message }
    }
}

Write-Host ""
Write-Host "?? Testing Health Endpoints..." -ForegroundColor Yellow
$testResults += Test-HttpEndpoint -Name "API Health Check" -Url "http://localhost:5000/health"
$testResults += Test-HttpEndpoint -Name "API Health Ready" -Url "http://localhost:5000/health/ready"
$testResults += Test-HttpEndpoint -Name "API Health Live" -Url "http://localhost:5000/health/live"
$testResults += Test-HttpEndpoint -Name "API Health System" -Url "http://localhost:5000/health/system"
$testResults += Test-HttpEndpoint -Name "API Health Database" -Url "http://localhost:5000/health/database"

Write-Host ""
Write-Host "?? Testing API Endpoints..." -ForegroundColor Yellow
$testResults += Test-HttpEndpoint -Name "API Root" -Url "http://localhost:5000/"
$testResults += Test-HttpEndpoint -Name "API Version" -Url "http://localhost:5000/version"
$testResults += Test-HttpEndpoint -Name "Swagger UI" -Url "http://localhost:5000/swagger/index.html"
$testResults += Test-HttpEndpoint -Name "OpenAPI Spec" -Url "http://localhost:5000/swagger/v1/swagger.json"

Write-Host ""
Write-Host "?? Testing Monitoring Endpoints..." -ForegroundColor Yellow
$testResults += Test-HttpEndpoint -Name "Telemetry Dashboard" -Url "http://localhost:5000/api/telemetry/dashboard"
$testResults += Test-HttpEndpoint -Name "System Metrics" -Url "http://localhost:5000/api/telemetry/metrics/system"
$testResults += Test-HttpEndpoint -Name "Prometheus Metrics" -Url "http://localhost:5000/metrics"
$testResults += Test-HttpEndpoint -Name "MiniProfiler" -Url "http://localhost:5000/profiler/results-index"

Write-Host ""
Write-Host "?? Testing Infrastructure Services..." -ForegroundColor Yellow
$testResults += Test-TcpPort -Name "SQL Server" -Port 1433
$testResults += Test-TcpPort -Name "Redis" -Port 6379
$testResults += Test-HttpEndpoint -Name "Prometheus" -Url "http://localhost:9090"
$testResults += Test-HttpEndpoint -Name "Grafana" -Url "http://localhost:3000"
$testResults += Test-HttpEndpoint -Name "Jaeger UI" -Url "http://localhost:16686"
$testResults += Test-HttpEndpoint -Name "Seq Logs" -Url "http://localhost:5341"
$testResults += Test-HttpEndpoint -Name "MailHog" -Url "http://localhost:8025"

Write-Host ""
Write-Host "?? Testing Advanced Features..." -ForegroundColor Yellow
try {
    # Test Redis connection
    $redisInfo = Invoke-WebRequest -Uri "http://localhost:5000/api/telemetry/config" -UseBasicParsing
    $config = $redisInfo.Content | ConvertFrom-Json
    if ($config) {
        Write-Host "? Configuration API - OK" -ForegroundColor Green
        $testResults += @{ Name = "Configuration API"; Status = "PASS"; Details = "Config retrieved" }
    }
}
catch {
    Write-Host "? Configuration API - FAILED" -ForegroundColor Red
    $testResults += @{ Name = "Configuration API"; Status = "FAIL"; Details = $_.Exception.Message }
}

# Test custom metrics endpoint
try {
    $metricsBody = @{
        name = "test_metric"
        value = 42.0
        tags = @{
            environment = "development"
            test = "validation"
        }
    } | ConvertTo-Json

    $response = Invoke-WebRequest -Uri "http://localhost:5000/api/telemetry/metrics/custom" -Method POST -Body $metricsBody -ContentType "application/json" -UseBasicParsing
    if ($response.StatusCode -eq 200) {
        Write-Host "? Custom Metrics API - OK" -ForegroundColor Green
        $testResults += @{ Name = "Custom Metrics API"; Status = "PASS"; Details = "Metric recorded" }
    }
}
catch {
    Write-Host "? Custom Metrics API - FAILED" -ForegroundColor Red
    $testResults += @{ Name = "Custom Metrics API"; Status = "FAIL"; Details = $_.Exception.Message }
}

Write-Host ""
Write-Host "?? Validation Summary" -ForegroundColor Cyan
Write-Host "===================" -ForegroundColor Cyan

$passCount = ($testResults | Where-Object { $_.Status -eq "PASS" }).Count
$warnCount = ($testResults | Where-Object { $_.Status -eq "WARN" }).Count
$failCount = ($testResults | Where-Object { $_.Status -eq "FAIL" }).Count
$totalCount = $testResults.Count

Write-Host ""
Write-Host "?? Results Overview:" -ForegroundColor White
Write-Host "  • Total Tests: $totalCount" -ForegroundColor White
Write-Host "  • Passed: $passCount" -ForegroundColor Green
Write-Host "  • Warnings: $warnCount" -ForegroundColor Yellow
Write-Host "  • Failed: $failCount" -ForegroundColor Red

$successRate = [math]::Round(($passCount / $totalCount) * 100, 1)
Write-Host "  • Success Rate: $successRate%" -ForegroundColor $(if ($successRate -gt 90) { "Green" } elseif ($successRate -gt 75) { "Yellow" } else { "Red" })

if ($failCount -gt 0) {
    Write-Host ""
    Write-Host "? Failed Tests:" -ForegroundColor Red
    $testResults | Where-Object { $_.Status -eq "FAIL" } | ForEach-Object {
        Write-Host "  • $($_.Name): $($_.Details)" -ForegroundColor Red
    }
}

if ($warnCount -gt 0) {
    Write-Host ""
    Write-Host "??  Warnings:" -ForegroundColor Yellow
    $testResults | Where-Object { $_.Status -eq "WARN" } | ForEach-Object {
        Write-Host "  • $($_.Name): $($_.Details)" -ForegroundColor Yellow
    }
}

Write-Host ""
if ($failCount -eq 0) {
    Write-Host "?? All critical tests passed! Your Hope SaaS Platform infrastructure is ready!" -ForegroundColor Green
    Write-Host ""
    Write-Host "?? Recommended next steps:" -ForegroundColor Cyan
    Write-Host "  1. Run database migrations: dotnet ef database update --project src/Hope.Infrastructure" -ForegroundColor White
    Write-Host "  2. Seed sample data for testing" -ForegroundColor White
    Write-Host "  3. Set up monitoring alerts in Grafana" -ForegroundColor White
    Write-Host "  4. Configure Azure services for production deployment" -ForegroundColor White
    Write-Host "  5. Set up CI/CD pipelines" -ForegroundColor White
} else {
    Write-Host "??  Some tests failed. Please review the issues above before proceeding." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "?? Troubleshooting tips:" -ForegroundColor Cyan
    Write-Host "  • Ensure all Docker containers are running: docker-compose ps" -ForegroundColor White
    Write-Host "  • Check Docker logs: docker-compose logs -f" -ForegroundColor White
    Write-Host "  • Restart services: docker-compose restart" -ForegroundColor White
    Write-Host "  • Verify firewall settings and port availability" -ForegroundColor White
}

Write-Host ""
Write-Host "?? Documentation:" -ForegroundColor Cyan
Write-Host "  • API Documentation: http://localhost:5000/swagger" -ForegroundColor White
Write-Host "  • Health Check Guide: http://localhost:5000/health" -ForegroundColor White
Write-Host "  • Monitoring Dashboard: http://localhost:3000" -ForegroundColor White
Write-Host ""