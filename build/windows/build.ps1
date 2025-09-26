param(
  [string]$Configuration = "Release",
  [string]$Runtime = "win-x64"
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location (Join-Path $root '..' '..' 'src')

Write-Host "Restoring solution..."
dotnet restore .\ArmPos.sln

Write-Host "Publishing WPF app..."
dotnet publish .\ArmPos.App\ArmPos.App.csproj -c $Configuration -r $Runtime --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishTrimmed=false -o ..\dist\ArmERP

Write-Host "Build complete. Output at dist/ArmERP"
