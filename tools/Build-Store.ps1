#Requires -Version 7
# Builds the file to submit to the Microsoft Store: one .msixbundle with the x64 and ARM64 packages.
# Needs only the .NET SDK. The bundle is not signed, because the Store signs it.
$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot
$project = Join-Path $root 'TaskbarVolumeExtension\TaskbarVolumeExtension.csproj'
$output = Join-Path $root 'AppPackages'

function Assert-Success([string]$step) { if ($LASTEXITCODE) { throw "$step failed." } }

# From scratch, because a build over an old one can leave a new assembly out of the list that .NET
# reads (deps.json), and the extension then fails when it needs that assembly.
foreach ($old in $output, (Join-Path (Split-Path $project) 'obj')) { if (Test-Path $old) { Remove-Item $old -Recurse } }

# Restored once and first, because it writes files that both builds read.
dotnet restore $project -p:Configuration=Release -p:Platform=x64
Assert-Success 'Restoring the packages'

'x64', 'ARM64' | ForEach-Object -Parallel {
    # Without AppxBundle=Never, each build makes a bundle of its own, with only one architecture.
    $log = dotnet build $using:project --no-restore --nologo -c Release -p:Platform=$_ -p:GenerateAppxPackageOnBuild=true -p:AppxBundle=Never "-p:AppxPackageDir=$using:output/$_/"
    if ($LASTEXITCODE) { throw "The $_ build failed.`n$($log -join "`n")" }
    "Built $_"
}

$packages = Get-ChildItem $output -Recurse -Filter 'TaskbarVolumeExtension_*.msix'
if ($packages.Count -ne 2) { throw "Expected 2 packages in $output, found $($packages.Count)." }

$version = ([xml](Get-Content (Join-Path $root 'TaskbarVolumeExtension\Package.appxmanifest') -Raw)).Package.Identity.Version
$bundle = Join-Path $output "TaskbarVolume_$version.msixbundle"
$contents = Join-Path $output 'bundle.txt'
@('[Files]') + ($packages | ForEach-Object { '"{0}" "{1}"' -f $_.FullName, $_.Name }) | Set-Content $contents

$tools = dotnet msbuild $project -getProperty:WindowsSDKBuildToolsBinVersionedArchFolder -p:Platform=x64
& (Join-Path $tools 'makeappx.exe') bundle /o /bv $version /f $contents /p $bundle | Out-Null
Assert-Success 'Creating the bundle'

"Created $bundle"
