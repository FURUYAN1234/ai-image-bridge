param([ValidateSet('unofficial')][string]$Variant='unofficial')

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$msbuild = 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe'

foreach ($project in 'CloudImage.vcxproj', 'HostAbiTests.vcxproj') {
    & $msbuild (Join-Path $repo $project) /p:Configuration=Release /p:Platform=x64 "/p:HostVariant=$Variant" /verbosity:minimal /nologo
    if ($LASTEXITCODE -ne 0) { throw "$project failed: $LASTEXITCODE" }
}
& (Join-Path $repo 'build\unofficial\host_abi_tests.exe')
if ($LASTEXITCODE -ne 0) { throw "Host ABI tests failed: $LASTEXITCODE" }
