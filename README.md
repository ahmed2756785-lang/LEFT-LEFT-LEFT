# LEFT! LEFT! LEFT!

An original Android-first cooperative rally-driving game prototype built with Unity 6. The project targets online multiplayer and cinematic rally presentation. It uses original code and licensed/original assets.

## Foundation
- Unity 6 project structure and Android target.
- Rigidbody rally controller with configurable steering sensitivity, traction, braking and drift assist.
- Speed-responsive chase camera.
- Touch-input bridge for steering, throttle, brake and handbrake.
- Initial Netcode host/client bootstrap.
- Android build workflow template (requires Unity license secrets).

## Requirements
- Unity **6000.0.32f1** (or compatible Unity 6 release).
- Android Build Support, Android SDK & NDK Tools, OpenJDK.
- Internet access to resolve Packages/manifest.json.

## Open
1. Clone this repository and add it in Unity Hub.
2. Open with Unity 6.
3. Create a scene named Main, add a track/ground and a vehicle with Rigidbody, colliders and RallyVehicleController.
4. Add WheelColliders and assign them in the controller.
5. Add RallyCameraFollow to the camera and assign the vehicle target.
6. Connect mobile UI pointer events to MobileDriveInput.

## Multiplayer status
The repository contains an initial Netcode bootstrap only. Playable online sessions still require a configured NetworkManager, Unity Transport, network player prefab, Unity Gaming Services project ID, Lobby/Relay integration, matchmaking UI and real-device testing. Multiplayer is not production-ready yet.

## Android build
In Unity: File → Build Profiles → Android → Switch Platform. Set package identifier to com.ahmedali.leftleftleft and build an APK.

The workflow at .github/workflows/android-build.yml is a template. Configure repository secrets UNITY_LICENSE, UNITY_EMAIL and UNITY_PASSWORD before running a licensed Unity build. Ensure your Unity license permits CI activation.

## Visual quality
This is the gameplay code foundation, not a finished Ultra-quality art package. High-end visuals require licensed/original vehicle and environment models, PBR materials, HDR lighting, post-processing, terrain, VFX, audio and performance profiling on target Android devices.
