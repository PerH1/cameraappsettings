$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    & $compiler /nologo /warnaserror /target:winexe /platform:x64 '/out:Camera Profile Manager.exe' /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll Camera.cs Profiles.cs ObsResolution.cs Program.cs
    if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
} finally { Pop-Location }

