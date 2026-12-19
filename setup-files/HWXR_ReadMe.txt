Halo CE WinlatorXR Setup Steps:
1.) Run HWXR_Setup.exe inside your container (ARM Proton 11 or x86)
2.) Set up the Halo shortcut as shown in WinlatorXRShortcutSetup.png
3.) Enjoy!

WinlatorXR installs Wine Mono when a container first starts. If HWXR_Setup.exe does not open,
run "Wine Mono Installer" from Start Menu > System Tools, then run HWXR_Setup.exe again.


-~-~-~-~-~-
~ Credits ~
-~-~-~-~-~-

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

-~-~-~-~-~-~-~-
~ VR Controls ~
-~-~-~-~-~-~-~-

Left Stick - Move / UI arrows
Right Stick - Turn left/right
Right Stick Up - Switch Weapon
Right Stick Down - Melee Attack
Left Grip - Jump
Left Trigger - Zoom / Scope or ENTER for UI panels
Right Grip - Grenade
Right Trigger - Shoot
Left Click - Crouch (Does not physically move the camera!)
Right Click - NONE (WinlatorXR menu)
Left Menu Button - Escape / Menu
X - Switch Grenades
Y - Flashlight (also possible to trigger by touching your head with the offhand)
B - Reload (in pause/cutscene toggle two handed mode on/off)
A - Action (in pause/cutscene toggle between mono and AER 3D if not using SBS 3D mode)

-~-~-~-~-~-~-~-~-~-
~ Troubleshooting ~
-~-~-~-~-~-~-~-~-~-
Use the HWXR_ConfTool.exe in the VR subfolder to configure your experience, including turning on the experimental SBS 3D mode!

If using SBS mode, set to a resolution of 2:1 (recommended 2800x1400), otherwise use 1:1 (eg: 1400x1400)

KNOWN BUGS:
- Slight camera glitching when getting in and out of the vehicles
- No virtual crouch impact on camera (clicking the button will still let you pass through barriers)
- Loading a checkpoint while in a vehicle can be glitchy, exit and re-enter the vehicle
- No recentre when pressing and holding the menu button (use HMD reset instead)
- Weapon scope in SBS mode takes up the entire screen rather than a floating scope reticle
- Multiplayer HUD follows the gun instead of the head, this is a known bug
- Multiplayer HUD icons seem to be placed incorrectly for markers
- Multiplayer can still have occasional glitches like player teleporting or strange reloads

Recommended Winlator Halo shortcut configuration:
- Custom size 1400x1400 (or 2800x1400 for SBS 3D)
- ARM (Proton 11) containers: set "DirectX 1–7 Emulation" to Dd7To9 (Halo cannot start with D7VK)
- x86 containers: set the Box64 preset in the Advanced section to "Performance"
- Tick "VR game (XrAPI title)": without it the headset can stay black while the game plays

If Halo stays on its loading screen with the intro music repeating, the Halo folder has the
V1.5 d3d9.dll, which could miss WinlatorXR's start-up: install again with this HWXR_Setup.exe