# Building HWXR_Setup.exe

This is HWXR_Setup.exe V1.5, decompiled with ILSpy 8.2 and changed for V1.6. The game files and pictures it carries (VR mod zips, the patched halo.exe, Windows DLLs, panel images) are not kept in git: they are taken from the V1.5 exe.

## V1.6 changes

* **ARM (arm64ec) containers such as Proton 11:** the Windows copies of ws2_32, ws2help, webservices and the VC++ runtimes (the `WinlatorRequired` resource) are no longer put into `C:\Windows`. Wine's own ARM builds must stay there, and because the installer always has ws2_32.dll loaded, the copy failed with "Sharing violation". That ended the step before the VR mod was unpacked and OpenAL was installed, and Continue stayed greyed out. `IsArmContainer()` reads the machine type of `C:\Windows\System32\ntdll.dll` (0xAA64 in an ARM container). x86 containers still get the DLLs, as before.
* The VR mod zips (`VRModRetail`, `VRModTrial`) carry the d3d9.dll from the `arm-proton11` branch of [HaloCEWXR](https://github.com/WinlatorXR/HaloCEWXR/tree/arm-proton11): it resends its start-up message until WinlatorXR answers (V1.5 sent it once, and when WinlatorXR missed it Halo stayed on its loading screen with the music repeating), and it has WinlatorXR direct frames when the container's wxr_mod.dll supports them, and no AER while they show.
* The Shortcut Setup page (its text and its picture, `panel_10b`) shows the ARM setting (DirectX 1–7 Emulation: Dd7To9) where the Box64 screenshot was, and says to tick "VR game (XrAPI title)", without which the headset can stay black; the title reads V1.6.
* The pictures and ReadMe files that ship beside the exe are in [setup-files](../setup-files): Wine Mono is now a fallback step (WinlatorXR installs it when a container first starts), and the shortcut picture covers ARM containers.

## Steps (Windows, .NET 8 SDK)

1. Put `HWXR_Setup.exe` V1.5 and `ICSharpCode.SharpZipLib.dll` (both from `HWXR_Setup.zip` V1.5) in this folder, renaming the exe to `HWXR_Setup.v15.exe`.
2. Copy the resources out of it:
   ```
   dotnet run --project tools/resdump -- "%CD%\HWXR_Setup.v15.exe" "%CD%"
   ```
3. Build the new d3d9.dll from HaloCEWXR `arm-proton11` (Release, x86) and replace it in the two mod zips and the resources file:
   ```
   dotnet build tools/resedit -c Release
   set T=tools\resedit\bin\Release\net48\resedit.exe
   copy HaloCE_WXR_Setup.Resources.VRModRetail.zip VRModRetail.zip
   copy HaloCE_WXR_Setup.Resources.VRModTrial.zip VRModTrial.zip
   %T% zipput VRModRetail.zip d3d9.dll path\to\d3d9.dll
   %T% zipput VRModTrial.zip d3d9.dll path\to\d3d9.dll
   move HaloCE_WXR_Setup.Properties.Resources.resources v15.resources
   %T% resput v15.resources HaloCE_WXR_Setup.Properties.Resources.resources VRModRetail=VRModRetail.zip VRModTrial=VRModTrial.zip panel_10b=..\setup-files\panel_10b.png
   %T% resdiff v15.resources HaloCE_WXR_Setup.Properties.Resources.resources
   copy /y VRModRetail.zip HaloCE_WXR_Setup.Resources.VRModRetail.zip
   copy /y VRModTrial.zip HaloCE_WXR_Setup.Resources.VRModTrial.zip
   ```
   `resdiff` should list only `VRModRetail`, `VRModTrial` and `panel_10b`: the other pictures are copied byte for byte.
4. Build: `dotnet build HWXR_Setup.csproj -c Release`. The exe is in `bin\Release\net48`.
5. Make `HWXR_Setup.zip`: the V1.5 zip with `HWXR_Setup.exe` and the files from `setup-files` (`HWXR_ReadMe.txt`, `HWXR_RunThisFirst.png`, `WinlatorXRShortcutSetup.png`) replaced.

`HWXR_RetailMod.zip` is the V1.5 one with `d3d9.dll` replaced, and `WinXR_ReadMe.txt`, `WinXR_RunThisFirst.png` and `WinXR_ShortcutSetup.png` (= `setup-files/WinlatorXRShortcutSetup.png`) from `setup-files`.
