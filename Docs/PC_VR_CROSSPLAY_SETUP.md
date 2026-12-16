# GILLA v2: PC + Quest foundation

This branch adds a desktop keyboard/mouse controller foundation without replacing the existing Quest prototype.

## Current project status

The repository currently contains a runtime-generated placeholder waterpark, four mode names, a gorilla-arm locomotion script, basic monster scripts, and a Netcode for GameObjects session starter. The existing session starter uses a direct address and port; it is not internet matchmaking. The README also notes that XR rig/controller bindings, network player prefab registration, Relay matchmaking, and complete mode rules are unfinished.

**PC/Quest crossplay is not complete yet.** A shared Unity project is a useful start, but crossplay requires both builds to connect to the same online session service and spawn synchronized player prefabs.

## Desktop controller

Assets/Scripts/GillaDesktopController.cs provides WASD movement, mouse look, Space to jump, Shift to sprint, and Escape to release the mouse.

In Unity:
1. Create a desktop player root with a CharacterController.
2. Add a camera as a child of that root and assign its Transform to the controller's View field.
3. Add GillaDesktopController to the root.
4. Put the desktop player prefab in the desktop scene/bootstrap flow.
5. Do not enable this component on the Quest XR player. The Quest player should use the XR rig and GorillaArmLocomotion.

This controller is a starting point and has not been compiled or play-tested in Unity in this environment.

## Required next steps for real crossplay

1. Create one networked player prefab with a NetworkObject and synchronized position/rotation.
2. Add platform-specific input adapters: desktop keyboard/mouse and Quest tracked hands/controllers.
3. Configure Unity Authentication and Unity Gaming Services Relay (or another hosted transport) so players can join across the internet. Do not use 127.0.0.1 for internet multiplayer.
4. Spawn the same network prefab for both platforms and synchronize player pose, animation state, health, and gameplay events.
5. Make monster AI, mode state, damage, and objectives server-authoritative.
6. Test two separate builds: Windows and Meta Quest. Verify both can join the same Relay session.

## Browser build

A WebGL workflow is included as a build starting point. It requires the repository's Unity license secrets and a Unity version with the WebGL Build Support module available to the CI runner. A successful build artifact is not automatically a hosted playable website; it must be deployed to a static web host. Browser controls and Quest VR browser support need separate testing.
