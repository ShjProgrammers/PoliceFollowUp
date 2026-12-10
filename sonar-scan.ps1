# Runs a SonarQube analysis of the whole solution against the local server (http://localhost:9000).
# Needs: Docker container "sonarqube" running, the dotnet-sonarscanner global tool, and a token:
#   $env:SONAR_TOKEN = '<project analysis token>'; .\sonar-scan.ps1
param(
    [string]$HostUrl = 'http://localhost:9000',
    [string]$Token = $env:SONAR_TOKEN
)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

if (-not $Token) { throw 'Set $env:SONAR_TOKEN (or pass -Token) first.' }

$msbuild = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
if (-not $msbuild) { throw 'MSBuild not found (Visual Studio required).' }

# third-party libraries, uploaded files and fonts are not our code
$exclusions = @(
    'packages/**',
    '**/Scripts/bootstrap*', '**/Scripts/jquery*', '**/Scripts/jszip*', '**/Scripts/leaflet*', '**/Scripts/modernizr*',
    '**/Scripts/DataTables/**', '**/Scripts/html2canvas/**', '**/Scripts/jspdf/**', '**/Scripts/pdfmake/**',
    '**/Content/bootstrap*', '**/Content/DataTables/**', '**/Content/fonts/**', '**/Content/Documents/**', '**/Content/images/**',
    '**/*.min.js', '**/*.min.css', '**/*.map'
) -join ','

dotnet sonarscanner begin /k:'PoliceFollowup' /n:'PoliceFollowup' /d:sonar.host.url="$HostUrl" /d:sonar.token="$Token" /d:sonar.exclusions="$exclusions"
if ($LASTEXITCODE) { exit $LASTEXITCODE }

& $msbuild PoliceFollowup.sln /t:Rebuild /p:Configuration=Debug /v:minimal /nologo
if ($LASTEXITCODE) { exit $LASTEXITCODE }

dotnet sonarscanner end /d:sonar.token="$Token"
exit $LASTEXITCODE
