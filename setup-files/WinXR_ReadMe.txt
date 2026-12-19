Full credit to LivingFray and all who contributed to his original PCVR version of this mod

Please do not bother him directly, this WinlatorXR specific PC VR mod of Halo CE is not directly related to the parent project it is based on

Original PCVR mod by LivingFray
Translated to a WinlatorXR API specific PCVR mod by Bigelowed
Thanks to Luboš for his work on WinlatorXR and everyone else who had contributed to PC gaming via Winlator
Thanks to GmoLargey for testing!
Thanks to ☆- Tee -☆ from the TeamBeef Discord for the idea of the combined Use + Reload button mode (in the ConfTool)
Thanks to gibst4r from the TeamBeef Discord for the idea of combined 6DOF motion plus a Non-VR mode (in the ConfTool)
Thanks to MasoElCaveman for fixing multiplayer in their [Pull Request](https://github.com/LivingFray/HaloCEVR/pull/153) for the original PCVR mod! 
	Note: This was then adapted to HWXR with the help of Big Pickle (OpenCode Zen) AI, which also helped add experimental SBS 3D

Additional thanks to these contributors to the LivingFray mod:
97saundersj
slipperfish
codyherzog
HaMM4R
teddybear082
kyanite-rock
s-ilent
TheKrisSodroski
MasoElCaveman

1.) Extract this over your Halo CE Retail installation (please also verify your retail version of Halo CE is already working first!)
WinlatorXR installs Wine Mono when a container first starts. Only if .NET programs do not open, run the Wine Mono Installer (WinXR_RunThisFirst.png)

2.) x86 containers only: ensure you have these DLLs from Windows in your System32 and SysWOW64 folders (grab from their 32bit and 64bit equivalent directory from PC too):

msvcp140.dll
vcruntime140.dll
webservices.dll
ws2_32.dll
ws2help.dll

ARM (Proton 11) containers: do NOT copy these, Wine's own ARM builds must stay in place. Install the VC++ All-In-One below instead

3.) Copy the contents of "VR/SaveFile" to "My Documents"

4.) Create a shortcut to the game and edit the settings of that, use the shortcut to launch the game (see WinXR_ShortcutSetup.png)
Screen size: Custom 1400x1400 (2800x1400 for SBS 3D)
Tick "VR game (XrAPI title)": without it the headset can stay black while the game plays
ARM (Proton 11) containers: set "DirectX 1–7 Emulation" to Dd7To9, Halo cannot start with D7VK

5.) Enjoy! See the controls image for input (WinXR_Controls.png)

NOTE: For debug build versions of this mod, also copy over these DLLs:

msvcp140d.dll
ucrtbased.dll
vcruntime140d.dll

Additional installs you may require in your container:
VC++ All-In-One: https://github.com/abbodi1406/vcredist
OpenAL Installer: https://openal-soft.org/openal-binaries/openal-soft-1.24.3-bin.zip