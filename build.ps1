$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (!(Test-Path $compiler)) { throw 'Requires .NET Framework 4.x on 64-bit Windows' }
    $options = @('/nologo','/target:winexe','/optimize+','/out:DGR-Farsi.exe')
    foreach ($extension in 'pak','ucas','utoc') {
        $file = "zzzFA_P.$extension"
        $options += "/resource:patch\$file,$file"
    }
    $options += '/resource:licenses\Vazirmatn.txt,Vazirmatn','/resource:licenses\Lalezar.txt,Lalezar','/resource:Guide-FA.txt,Guide'
    & $compiler @options Setup.cs
    if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
    Get-FileHash DGR-Farsi.exe -Algorithm SHA256
} finally {
    Pop-Location
}
