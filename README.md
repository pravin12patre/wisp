# WISP — Toy Universe

WISP is an original, portrait-first arcade flying game for iPhone and iPad, built in Unity.

## Open the project

1. Clone this repository.
2. In Unity Hub, choose **Add project from disk** and select the repository folder.
3. Open with Unity 6 (6000.0 or newer).
4. Open an empty scene and press Play. The runtime bootstrap creates the camera, lighting, player, course and interface.

The project currently builds its game world at runtime, so no imported art packages or paid assets are required.

## Controls

- Touch and hold (or click and hold) to rise.
- Release to glide downward.
- Double-tap for a short upward burst.
- Clear the toy gates and collect floating stars.
- Tap the pause control to pause, resume, restart or return home.

## Implemented

- Runtime-created Wisp character and toy-world course.
- Touch/mouse flight controls, flap animation and double-tap burst.
- Moving gate obstacles with corrected clearance and score-on-pass logic.
- Increasing course speed and tighter spawn cadence as the run progresses.
- Star pickups and locally persisted star balance.
- Best score persistence.
- Home, gameplay HUD, pause, game-over and collection screens.
- Collection category views with star-threshold progression previews.
- Responsive Canvas scaling for portrait phone and tablet layouts.

## Important status

This is an actively developed playable foundation, not yet an App Store-ready release. The character and environment are currently made from runtime primitives. Collection entries currently show progression thresholds; cosmetic unlocks are not yet wired to in-game character, trail or world changes.

Unity Editor compilation, iPhone/iPad device testing, final original 3D art, sound, haptics, accessibility review, performance profiling, app icons, privacy disclosures and App Store signing still need to be completed. Do not treat the project as device-tested until those checks have been run.

## Target

- Unity 6.0+
- iOS and iPadOS
- Portrait orientation
- 60 FPS target
