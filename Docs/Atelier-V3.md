# WISP Toy Atelier — Design V3 art review

## Scope

This is a replacement art direction, not a claim of App Store readiness. The existing
flight mechanics, colliders, scoring, lifetime-star economy, selected cosmetics, audio,
and save keys remain unchanged.

### Authored assets

- Editable high-detail Blender scene: `Art/Blender/WispAtelier.blend`. The scene has
  the original continuous-surface bird, curved feather meshes, amber eyes, painted
  freckles, enamel star charm, handcrafted meadow, trees, cottage, flowers and clouds.
- `WispV3.fbx`: mobile export of the sculpt with UV-painted body and separate wing pivots.
  Three body textures preserve Wisp/Mint/Pip choices.
- `MeadowV3Mobile.fbx`: simplified merged meadow geometry; the complete high-detail
  meadow remains in the Blender source. `CourseGateV3.fbx`: rounded stone obstacle.
- Original enamel control surfaces, wordmark and three sleeping character renders.

### Unity integration

Home uses a Blender-rendered background plate with **no character baked in** and
a real-time Unity RenderTexture of the imported character. The live display uses
the selected cosmetic and subtle breathing/turning motion. If the new asset is absent,
the older presentation remains available as a fallback.

The gameplay character and collection previews load the same mobile FBX. New meadow
and gate geometry decorate the existing course, without replacing its physics roots.
The same enamel design appears on pause, results, collection and utility controls.
The game-over background uses the sunset variant. Runtime lighting and sky colors
have been adjusted to the art direction.

## Render reviews (not Unity screenshots)

- [Home composition](Preview/Atelier-Home-Review.jpg)
- [Gameplay composition](Preview/Atelier-Gameplay-Review.jpg)
- [Pause composition](Preview/Atelier-Pause-Review.jpg)
- [Game-over composition](Preview/Atelier-Results-Review.jpg)

These are illustrative Blender renders/layout reviews. The Unity home is a hybrid
live character + rendered plate; actual live material appearance and framing will differ.

## Verification performed

Blender 4.3 successfully reimported all three shipped V3 FBX assets. Wing pivots and
the body UV channel were checked on the actual imported model.

| Asset | Mesh objects | Triangles |
| --- | ---: | ---: |
| WispV3 mobile | 36 | 36,543 |
| MeadowV3Mobile | 1 | 30,757 |
| CourseGateV3 | 1 | 14,156 |

The main high-detail sculpt stays in the editable Blender scene; the mobile export
is simplified separately. Further mesh batching, texture compression and actual
iPhone/iPad GPU profiling are still required. Static repository sanity checks passed.
No Unity Editor, iOS simulator or Xcode was available in the development environment.

## Run actual Unity review

1. Open the repository in Unity 6.0 (6000.0.30f1) or the project's compatible editor.
2. Let the imports complete; confirm no Console errors.
3. Select a portrait Game View (e.g. iPhone 1170x2532 or iPad portrait).
4. In the editor menu choose **WISP > Art review > Validate imported assets**.
5. Choose **WISP > Art review > Capture live home**. It enters Play Mode, checks the
   home state and verifies the real mascot RenderTexture and Play control exist,
   then requests a screenshot at `ArtReview/Unity-Home.png`.
6. Compare the actual screenshot with the Blender review. Check the character's
   front orientation, foot alignment with the meadow, text contrast and safe areas.
7. Run through gameplay, pause/retry, collection selections and all unlocks on a
   real device. Profile frame time, draw calls, memory and temperature before release.

Only after this visual and gameplay acceptance should the V3 art be treated as approved.
The older environment props are still used alongside the new meshes; further
fully authored replacement of distant props is a later iteration after art approval.
The Built-in Render Pipeline remains in place for compatibility with the existing project.

## Rebuild art

From repository root with Blender 4.3:

```sh
blender -b -P Art/Blender/build_v3.py
blender -b -P Art/Blender/export_v3_mobile.py
blender -b -P Art/Blender/build_v3_course.py
blender -b -P Art/Blender/build_v3_ui.py
blender -b -P Art/Blender/build_v3_logo.py
blender -b -P Art/Blender/verify_v3.py
```

The high-detail intermediate MeadowV3.fbx is generated under Art/Blender and is not
required by the Unity project. Build scripts reproduce it from the original scene code.
