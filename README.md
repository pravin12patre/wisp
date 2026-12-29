# WISP — Toy Universe / Design V2

Original portrait-first arcade flying game for iPhone and iPad, built for Unity 6
(6000.0.30f1 or newer) with the Built-in Render Pipeline. Design V2 uses the
approved Toy Universe concept as visual direction, not a screenshot pasted into the game.

## Run
1. Open this repository folder in Unity Hub using Unity 6.
2. Use a new empty scene (the runtime bootstrap creates the camera, game, lights, audio and UI).
3. Set Game view to a portrait iPhone or iPad aspect ratio. Press Play.
4. Hold to rise, release to descend, double-tap for an upward burst; collect stars and clear gates.
5. Pause from the top right. Collection lets players preview and equip characters, trails and themes.

## Design V2
- Live 3D bird previews with layered feathers, face mask, beak, glossy eyes, crest and sleepy pose.
- Original runtime mesh art: beveled stars, tapered floating rock gardens, grass caps, windmills,
  balloons, cloud clusters, chamfered toy pillars and character display plinths.
- Custom clay, gradient sky and additive trail shaders in Resources, independent of URP.
- Warm key lighting and cool rim lighting; sunset results and purple collection background.
- Rounded gradient surfaces, custom icon glyphs (not emoji), touch-down motion, panel fades,
  safe-area aware portrait layout, live score, best and reward summary.
- Three original characters (Wisp, Mint, Pip), three trails, three themes; existing names,
  ownership keys, selections, progress thresholds and lifetime stars are unchanged.
- Existing procedural audio and mobile vibration are retained. Settings toggles music for the session.
- Stars now sit on the player's collision plane, rather than beyond pickup range.
- Existing motion constants, gate gap, score increment rules and difficulty scaling retained.

## Assets
All game character, scenery, icon and shader art is original procedural source. Nunito Bold is
included under the SIL Open Font License; see Assets/Resources/WispRounded-LICENSE.txt.
No third-party game art, emoji or asset-store packs are required.

## Verification / release boundary
The source has been reviewed and statically checked, but Unity Editor is not installed in the
development environment. This branch is not yet visually or device validated. Do not treat it as
App Store-ready. See [Design V2 acceptance checklist](Docs/Design-V2-Validation.md).
The approved reference has four character thumbnails while the existing progression has three;
this revision deliberately preserves the three existing characters instead of inventing new unlocks.
Blender is optional for this procedural version, but recommended for a production sculpt,
rig, UVs, authored materials, higher-detail environments, and final matching to the concept.

## Blender art quality gate (Design V2.1)

The home screen now uses original rendered 3D garden artwork and separately rendered
beveled WISP lettering, play control and medallions, with actual interactive Unity
buttons. Each of the three cosmetic characters has a matching home-art render.
The character is a Unity-importable FBX with a continuous UV-painted body, separate
eye, beak, wing and tail geometry, and named animated wing pivots; the same mesh
is used for flight and collection previews. The home illustration is pre-rendered
for consistent art direction and mobile performance, not a live 3D scene.

- [Home composition art preview](Docs/Preview/Home-Composition.jpg) — rendered asset
  layout review, not a Unity screenshot.
- [Blender source and validation notes](Docs/Blender-Art-Gate.md).
- Source scene: Art/Blender/WispHome.blend.
- Game model: Assets/Resources/Art/WispBird.fbx.

This is a first authored Blender art pass, not an exact match to the concept.
The gameplay environment has since been upgraded in the V2.2 course art pass below. Unity compilation,
rendering, orientation, colors, feel and real-device performance remain untested.
The Built-in Render Pipeline is retained to avoid invalidating the existing shaders
before the art gate; a URP conversion is intentionally deferred.


## Design V2.2 — live course and screen art

Seven original Blender-authored FBX props ship with the game: collision-aligned gates,
village garden, windmill garden and animated rotor, cloud, balloon, collectible star,
and collection plinth. Gameplay and collection load the same assets at runtime;
legacy visual meshes are retained only as import fallbacks. Gate collision boxes,
speed, scoring and progression remain unchanged.

The pause, result and collection screens now use original rendered molded surfaces.
The sleeping artwork has a separate variant for each existing character; the result
view uses the original garden at sunset. Score and star counters pulse on updates.
Existing buttons remain interactive and collection uses live 3D cosmetic previews.

**Art/layout review (not Unity screenshots):**
[Gameplay](Docs/Preview/Gameplay-Composition.jpg) ·
[Pause](Docs/Preview/Pause-Composition.jpg) ·
[Results](Docs/Preview/Results-Composition.jpg).
See [V2.2 verification and remaining work](Docs/Toy-Universe-Art-Pass.md).

## Design V3 — Toy Atelier

A new original sculpt, art-directed miniature garden, enamel interface and live
home mascot have replaced the previous art pass. The existing arcade loop and
progression remain intact. Start with the [V3 home art review](Docs/Preview/Atelier-Home-Review.jpg)
and [V3 implementation and Unity review instructions](Docs/Atelier-V3.md).
These renders are Blender reviews, not actual Unity screenshots. Use the new
**WISP > Art review > Capture live home** Editor menu to verify the real running home.
