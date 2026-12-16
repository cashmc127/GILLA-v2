# GILLA v2

GILLA is a gorilla-style VR multiplayer game prototype for Meta Quest.

## Official community
Join the GILLA Discord: https://discord.gg/uNccSUsJQ

## Current prototype systems
- Abandoned waterpark world generated at runtime
- Four modes: Don't Splash, Monster Hunt, Sandbox, and Deep Mines
- Gorilla-style hand locomotion component
- Player health and water hazard damage
- Basic monster chase and attack AI
- Network host/client session starter using Netcode for GameObjects

## Build requirements
The Android build uses GitHub Actions and GameCI. Add these repository Actions secrets before running the workflow:
- `UNITY_LICENSE`: Unity Personal or Pro license activation file contents
- `UNITY_EMAIL`: Unity account email
- `UNITY_PASSWORD`: Unity account password

Do not put credentials in source files or commit them.

Run **Actions → Build GILLA Quest APK → Run workflow**. A successful build uploads an APK artifact.

## Important prototype notes
This is an early code prototype, not a finished game. The world builder creates placeholder geometry. XR rig setup, Quest controller bindings, player prefab registration, Relay/Internet matchmaking, networking synchronization, audio, art, optimization, and full mode rules still need implementation and testing on a Quest headset.
