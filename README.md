# WISP — Toy Universe

WISP is an original portrait-first arcade flying game for iPhone and iPad, built in Unity 6.

## Open

1. Clone this repository.
2. Add the folder in Unity Hub.
3. Open with Unity 6 (6000.0 or newer).
4. Open an empty scene and press Play. Runtime bootstrap creates the camera, lighting, character, course and UI.

## Controls

- Touch and hold to rise.
- Release to descend.
- Double-tap for an upward burst.
- Avoid toy gates and collect stars.
- Pause from the top-right control.

## Gameplay and progression systems

- Smooth high-resolution procedural character meshes, custom toy character palette variants and idle / flight animation.
- Three selectable characters: Wisp, Mint and Pip.
- Three trail cosmetics: Cloud Puff, Star Dust and Rainbow.
- Three world palettes: Sunny Meadow, Moon Garden and Candy Clouds.
- Persistent star currency, cosmetic ownership and selected item state using PlayerPrefs.
- Cosmetic unlock thresholds: characters 30 / 75 stars, trails 20 / 50 stars, worlds 40 / 100 stars.
- Functional category and item controls in the Collection screen.
- Gate clearance scoring, star pickups and progressively faster obstacle pacing.
- Best score and star balance persistence.
- Runtime-generated original synthesized sound cues and ambient music loop.
- Mobile haptic feedback for star collection, collisions and unlocks.
- Fade transitions between screens, idle character bobbing, wing flap and flight trail.
- Responsive portrait Canvas scaling.

## Asset and release status

Character geometry is generated from smooth procedural meshes and assembled in Unity at runtime. These are original in-project meshes, not imported sculpted character models or authored texture maps. The toy environment still uses procedural primitives and material palettes. This keeps the project self-contained, but it is not a substitute for a final professionally sculpted and art-directed 3D asset pack.

Audio is synthesized at runtime from original waveforms. It is functional placeholder-quality audio, not a professionally mixed soundtrack or recorded sound library.

Unity Editor compilation, real iPhone/iPad testing, visual tuning, performance profiling, accessibility review, app icons, privacy disclosures, App Store signing and final art/audio production have not yet been completed. The repository has not been device-tested in this environment.

## Target

- Unity 6.0+
- iOS and iPadOS
- Portrait orientation
- 60 FPS target
