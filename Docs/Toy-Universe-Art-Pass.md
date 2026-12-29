# WISP V2.2 — Toy Universe course and screens

## What ships

* Original source: `Art/Blender/build_course.py`, `build_screen_art.py`, and the previous `WispHome.blend`.
* Seven FBX props are loaded through `WispCourseArt`. The renderer meshes are normalized to existing world-space dimensions. Colliders stay on the original gate and pickup roots; imported colliders are disabled and removed.
* The windmill retains its separate named rotor pivot. World cosmetic selections recolor shared material variants instead of modifying game progression.
* Gameplay HUD, pause, game-over, collection and utility screens use custom rendered surfaces. Sleeping characters have three cosmetic variants. Collection retains live 3D cameras, working selection callbacks and lifetime-star milestones. UI score/star pulse and sleeping-art breathing are presentation-only.
* Built-in Render Pipeline is retained; no new Unity package is required. No third-party character, scene asset, emoji, or asset-store pack was added.

## Validation performed

`blender -b --python Art/Blender/verify_course.py` reimported every FBX and checked nonzero bounds, triangle counts, star orientation in Blender coordinates, and the windmill rotor.

| Asset | Meshes | Triangles |
| --- | ---: | ---: |
| Gate | 1 | 6,806 |
| Village | 1 | 8,112 |
| Windmill | 2 | 6,792 |
| Cloud | 1 | 2,600 |
| Balloon | 1 | 1,444 |
| Star | 1 | 276 |
| Plinth | 1 | 376 |

`python Tools/verify_design_v2.py` passed its delimiter, package, asset and legacy gameplay-constant checks. This is not a C# compiler.

The Blender compositions use shipped geometry and artwork with illustrative camera framing and sample scores. They are not screenshots of the game or evidence of Unity UI rendering.

* [Home](Preview/Home-Composition.jpg)
* [Gameplay](Preview/Gameplay-Composition.jpg)
* [Pause](Preview/Pause-Composition.jpg)
* [Results](Preview/Results-Composition.jpg)

## Unity Editor / device acceptance (not performed)

1. Open with Unity 6000.0.30f1, allow import, and check for Console errors. Verify FBX orientation, star visibility, material colors and windmill pivot in Play Mode.
2. Test portrait iPhone and iPad Game views, not a landscape default Game view. Ensure contrast, safe area, no clipping, touch targets and modal navigation.
3. Play through flight, scoring, collectible collisions, game over, pause/resume and retry. Confirm visual gate edges communicate the hitbox fairly. Verify each character/trail/theme unlock and selection persists across relaunch.
4. Profile renderer batches, mesh count, texture memory, allocations on gate spawn, live collection cameras, frame rate and heat on actual lower-end supported hardware. Meshes and texture import settings may require additional optimization.
5. Verify actual iOS audio, touch and haptics on device. Build/sign through Xcode and test interruption/resume.
6. Compare real Unity captures against the approved art direction. Iterate sculpt, lighting, shadows, composition and surface finish as needed. Current preview is stylized, not pixel-exact to the original concept. URP migration, if desired, requires a separate shader and rendering compatibility pass.

No Unity Editor or Xcode was available for this pass. No App Store-ready claim is made.
