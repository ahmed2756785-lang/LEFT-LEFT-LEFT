# LEFT! LEFT! LEFT!

Android-first 3D rally prototype. The active development and Android CI path is **Godot 4.3**, which is free and open source; no Unity account or Unity license is required for this build.

## Open the Godot project
1. Install Godot 4.3 Standard (not .NET).
2. Import the folder `godot/` using the Godot Project Manager.
3. Run `godot/scenes/main.tscn`.

The current build is an early playable greybox: a simple 3D track, placeholder car geometry, chase camera, touch buttons, keyboard controls, and a LAN host/client connection screen. It is not yet the final high-detail rally game.

## Local multiplayer (Wi-Fi / hotspot)
- Connect every phone to the same Wi-Fi router, or connect client phones to the host phone's hotspot.
- Start the game on one phone and tap **إنشاء غرفة (HOST)**.
- Read the host phone's local IP shown in the status line.
- Enter that IP on the other phones and tap **انضمام (CLIENT)**.
- The game uses ENet over local network on UDP port 7777. No online account, Internet relay, or external game server is used.

Hotspot implementations sometimes block device-to-device traffic. If phones cannot see each other, use a Wi-Fi router or another hotspot device. Multiplayer networking is an initial prototype and still needs real multi-device testing, race-state synchronization, and gameplay polish.

## Android build
GitHub Actions workflow: `.github/workflows/godot-android.yml`.

It downloads Godot 4.3 and its export templates, configures Android SDK/JDK, exports a debug APK, and uploads it as the artifact **LEFT-LEFT-LEFT-Android**. It does not require Unity secrets. Open the repository's Actions tab, select **Godot Android Build**, and run it manually if a push does not trigger it.

## Legacy Unity files
The original Unity project files are retained temporarily for reference. The Unity workflow has been changed to manual-only and is no longer the active build path.

## Known next steps
- Validate the project in the Godot editor and fix any export or runtime issues reported by CI.
- Replace placeholder geometry with detailed rally vehicles, terrain, track props, effects, and audio.
- Add vehicle collision/physics, race laps/checkpoints, player names, lobby/ready state, and robust multiplayer authority.
- Test LAN multiplayer and Android touch controls on multiple physical devices.
