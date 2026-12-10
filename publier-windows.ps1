$ErrorActionPreference = 'Stop'
dotnet publish "$PSScriptRoot\HelldiversRandomizer.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$PSScriptRoot\publish"
Write-Host "Application publiée dans : $PSScriptRoot\publish\HelldiversRandomizer.exe"
