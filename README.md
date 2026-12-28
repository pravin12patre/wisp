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
