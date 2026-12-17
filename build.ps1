$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot
dotnet build CursorTrail.csproj -c Release -o out
if ($LASTEXITCODE -ne 0) { throw "Build failed" }
Compress-Archive -Path manifest.json, out\CursorTrail.dll -DestinationPath CursorTrail.zip -Force
Move-Item CursorTrail.zip CursorTrail.bhm -Force
Write-Host "Done: CursorTrail.bhm"
