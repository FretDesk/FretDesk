param([Parameter(Mandatory=$true)][string]$SdkFolder)
$ErrorActionPreference = 'Stop'
$sdk = (Resolve-Path -LiteralPath $SdkFolder).Path
Push-Location $PSScriptRoot
try {
    $out = New-Item -ItemType Directory -Path 'build' -Force
    foreach ($library in 'Microsoft.Web.WebView2.Core.dll','Microsoft.Web.WebView2.WinForms.dll') {
        Copy-Item -LiteralPath (Join-Path $sdk "lib/net462/$library") -Destination $out.FullName
    }
    Copy-Item -LiteralPath (Join-Path $sdk 'runtimes/win-x64/native/WebView2Loader.dll') -Destination $out.FullName
    Copy-Item -LiteralPath 'FretDesk.exe.config' -Destination $out.FullName
    $compiler = Join-Path ([Environment]::GetFolderPath('Windows')) 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
    & $compiler /nologo /target:winexe /platform:x64 /optimize+ /out:build/FretDesk.exe /win32icon:FretDesk.ico /resource:FretDesk.html,FretDesk.html /resource:FretDesk.ico,FretDesk.ico /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll /r:build/Microsoft.Web.WebView2.Core.dll /r:build/Microsoft.Web.WebView2.WinForms.dll /r:System.Management.dll ReceiverReader.cs DeskWindow.cs GameFiles.cs JoystickReader.cs StratReader.cs
    if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
} finally { Pop-Location }
