param(
    [int]$Port = 5672,
    [int]$DashboardPort = 15672,
    [string]$ConfigPath = "config.json",
    [string]$ImageName = "almostservicebus-emulator"
)

$ErrorActionPreference = "Stop"

$configFile = Join-Path $PSScriptRoot $ConfigPath
if (Test-Path $configFile) {
    $configFile = (Resolve-Path $configFile).Path
}

docker build -f "$PSScriptRoot\Dockerfile" -t $ImageName "$PSScriptRoot\..\.."

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed" -ForegroundColor Red
    exit 1
}

$dockerArgs = @(
    "run", "--rm", "-d",
    "-p", "${Port}:5672",
    "-p", "${DashboardPort}:15672",
    "--name", "almostservicebus"
)

if (Test-Path $configFile) {
    Write-Host "Mounting config: $configFile" -ForegroundColor Green
    $dockerArgs += "-v", "${configFile}:/ServiceBus_Emulator/ConfigFiles/Config.json:ro"
}

$dockerArgs += $ImageName
$dockerArgs += "--", "--Port", "5672", "--DashboardPort", "15672"

Write-Host "Starting container $dockerArgs"

& docker @dockerArgs
