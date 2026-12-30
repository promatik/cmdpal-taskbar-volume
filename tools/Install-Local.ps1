#Requires -Version 7
# Installs the extension on this computer, built the same way as the package for the Microsoft Store.
# Needs Developer Mode, in Settings > System > Advanced.
$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot
$project = Join-Path $root 'TaskbarVolumeExtension\TaskbarVolumeExtension.csproj'
$output = Join-Path $root 'AppPackages\Local'
$folder = Join-Path $root 'Installed'
$platform = $env:PROCESSOR_ARCHITECTURE -eq 'ARM64' ? 'ARM64' : 'x64'
$name = ([xml](Get-Content (Join-Path $root 'TaskbarVolumeExtension\Package.appxmanifest') -Raw)).Package.Identity.Name

# From scratch, because a build over an old one can leave a new assembly out of the list that .NET
# reads (deps.json), and the extension then fails when it needs that assembly.
foreach ($old in $output, (Join-Path (Split-Path $project) 'obj')) { if (Test-Path $old) { Remove-Item $old -Recurse } }

dotnet build $project --nologo -c Release -p:Platform=$platform -p:GenerateAppxPackageOnBuild=true -p:AppxBundle=Never "-p:AppxPackageDir=$output/"
if ($LASTEXITCODE) { throw 'The build failed.' }
$package = Get-ChildItem $output -Recurse -Filter 'TaskbarVolumeExtension_*.msix'

# Force, because Windows adds hidden files to the folder of an installed package.
Get-AppxPackage $name | Remove-AppxPackage -PreserveApplicationData
if (Test-Path $folder) { Remove-Item $folder -Recurse -Force }

# Windows runs the extension from this folder, so it has to stay here while it is installed.
[IO.Compression.ZipFile]::ExtractToDirectory($package.FullName, $folder)
Add-AppxPackage -Register (Join-Path $folder 'AppxManifest.xml')

"Installed $((Get-AppxPackage $name).PackageFullName)"

# Command Palette doesn't take away the entry of the version that was there before.
if (Get-Process Microsoft.CmdPal.UI -ErrorAction SilentlyContinue) { 'Now run "Reload" in Command Palette.' }
