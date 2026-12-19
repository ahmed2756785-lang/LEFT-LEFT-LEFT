# LEFT! LEFT! LEFT! — Phase 2

An original Android-first rally driving prototype built with Unity 6. This phase adds a generated playable test scene, a primitive rally car, a long road with safety barriers, chase camera, mobile touch controls, and fallback Rigidbody propulsion.

## Requirements
- Unity 6 (project baseline: 6000.0.32f1).
- Android Build Support, Android SDK & NDK Tools, OpenJDK.
- Internet access to resolve Packages/manifest.json.

## Generate the playable scene
1. Open the repository in Unity Hub using Unity 6.
2. Wait for package import and script compilation to finish.
3. In the Unity menu choose LEFT LEFT LEFT → Build Prototype Scene.
4. Open Assets/Scenes/Main.unity and press Play.
5. For Android, choose Android in Build Profiles, switch platform, then build.

The editor builder creates the scene and adds it to Build Settings. The car is a greybox prototype made from Unity primitives; replace it with licensed/original 3D vehicle and track assets for production visuals.

## Controls
- Left / Right: steering
- دوس: throttle
- فرامل: brake
- انجراف: handbrake / drift

## Online status
Netcode host/client bootstrap remains a foundation only. This phase does not yet include Lobby/Relay matchmaking, network player spawning, synchronized vehicle physics, voice/radio communication, or production server hosting. Do not treat online multiplayer as complete.

## Build status
Adding source files to GitHub does not execute Unity or prove that the project compiles. The generated scene is authored by the editor menu when Unity opens the project. Android CI still requires valid Unity license secrets and a configured Unity license.
