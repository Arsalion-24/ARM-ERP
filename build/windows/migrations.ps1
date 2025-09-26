param(
  [string]$Name = "init"
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location (Join-Path $root '..' '..' 'src')

if (-not (Get-Command dotnet-ef -ErrorAction SilentlyContinue)) {
  dotnet tool install --global dotnet-ef
  $env:PATH += ";$env:USERPROFILE\.dotnet\tools"
}

Write-Host "Adding migration: $Name"
dotnet ef migrations add $Name --project ArmPos.Core/ArmPos.Core.csproj --startup-project ArmPos.App/ArmPos.App.csproj

Write-Host "Updating database"
dotnet ef database update --project ArmPos.Core/ArmPos.Core.csproj --startup-project ArmPos.App/ArmPos.App.csproj
