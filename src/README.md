# FretDesk 1.4.6 beta source for review

This is the source used to compile the Windows x64 player app. Open the C# and HTML files in a text editor. FretDesk.html contains the embedded editor and JavaScript. DeskWindow.cs hosts the editor. GameFiles.cs handles Steam discovery, verified backups, installation and restore. JoystickReader.cs and StratReader.cs read controller inputs. ReceiverReader.cs implements the optional Xbox wireless guitar fallback. Windows exposes that receiver as a network adapter. The fallback matches the supported receiver and paired guitar, uses an existing system capture library, and filters for the guitar reports.

## Build on Windows

1. Download Microsoft.Web.WebView2 version 1.0.4370.26 from [NuGet](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.4370.26). Use the Download package link. The SHA-256 of the package used for this check was `1c0dacac84b70109b3fd42f90c53a0ba942abc3a87590d7a4e0ccd86e4a06cf4`.
2. Extract the .nupkg as a ZIP. Keep the lib and runtimes folders in place.
3. Review build.ps1. In PowerShell from this source folder, run `.\build.ps1 -SdkFolder 'C:\path\to\extracted-sdk'`. It uses the Windows x64 .NET Framework compiler and writes to a local build folder. The build does not require Steam.

## Compare the player download

CHECKSUMS.txt lists SHA-256 values for the distributed ZIP and every file inside it. On Windows use `Get-FileHash -Algorithm SHA256 -LiteralPath 'path to file'`. A matching hash identifies the exact file that was checked.

We rebuilt the app on the release PC. The compiler produces a fresh PE timestamp and a module version GUID. The release and rebuilt executables were byte-for-byte identical outside those two fields. The three shipped WebView2 DLLs matched the files from the pinned Microsoft NuGet package byte-for-byte.

For reviewers repeating the executable comparison using the same compiler version, the two variable fields in this release are the four-byte COFF timestamp at file offset 136 and the lone 16-byte GUID in the CLR metadata #GUID stream at file offset 180200. After zeroing those fields in memory, the SHA-256 of each executable on the release PC was `e10cbdaef7069b8fac5b2a2e0293601cbf7a08e5116bfd8e883c07f560587139`. Different compilers may generate different output.

These are checks performed by the project author. Independent reviewers can publish their own findings for the exact files listed in CHECKSUMS.txt.
