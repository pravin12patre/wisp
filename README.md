# WISP — Toy Universe
A Unity 6 mobile arcade game for iPhone and iPad.

## Project status
This repository is the canonical WISP project. It starts as a clean Unity project and includes a runtime bootstrap so no prebuilt scene or paid asset package is required.

## Open
1. Clone this repository.
2. In Unity Hub, add the cloned folder.
3. Open with Unity 6 (6000.0 or newer).
4. Open the project and press Play. The game creates its scene, character, toy environment and UI at runtime.

## Controls
- Touch and hold the play area to rise.
- Release to descend.
- Double-tap for a light burst.
- Avoid toy gates and collect stars.

## Screens
Home, Gameplay, Pause, Game Over and Collection.

## Target
iOS and iPadOS, portrait orientation, 60 FPS target. Set your own Bundle Identifier and signing team before device deployment.

## Current scope
The source includes a playable core loop, responsive Canvas UI, procedural toy-world geometry, score, best score, star currency, retry, pause and local persistence. The procedural models are original in-project primitives, not third-party artwork. High-detail sculpted character assets, final audio, device QA and App Store signing are production tasks that require Unity/device access.
