# WISP — Skygarden visual target

## Reference artwork

- [Character and world design](Character-and-World.png)
- [Portrait home-screen art direction](Home-Art-Direction.png)

These are original AI-generated concept images intended for art-direction review. They
are **not** finished 3D assets, Unity screenshots, baked UI, or production game graphics.
The existing V3 implementation and gameplay remain unchanged until the new artwork
is visually approved and actual 3D assets are available.

## Character asset

The wind spirit has a compact curved silhouette, sculpted swept crest, layered
feather wings, seamless cream face, warm inset eyes, small amber beak and feet,
and a distinct four-point brass star clasp. Prioritize the recognizable silhouette,
subtle material roughness and expressive eyes over excessive geometric detail.

Deliver a high-detail sculpt and clean retopologized game mesh with UVs, baked
normal/ambient occlusion maps, albedo and roughness; eye and beak rigs, wing
bones or pivots, breathing and expression shapes, idle, lift, glide, impact and
rest animations. Maintain the existing Wisp, Mint and Pip palette variants
and do not alter collision geometry or progression identifiers. Test silhouette
readability at the actual gameplay scale. Optimize after profiling; triangle
and texture budgets must be validated in Unity.

## World asset

Build a modular floating observatory garden with hand-sculpted sandstone,
moss and flora, copper roof, wooden footpath, wind vane, cloth flags, lantern,
waterfall and atmospheric distant islands. Author a hero island with a clear
mascot landing point, then modular scenery and simplified course obstacles.
Use tiled/baked material maps, instanced foliage and LODs. Keep obstacle collision
edges legible. Water movement and flags may use inexpensive shaders or animation.

## UI target

Keep the existing functional home actions (Play, Collection, High Score, Rewards,
Settings), but replace the current visual system with sculpted brass/ivory/enamel
components and a restrained teal palette. Export separate controls, icons and
wordmark as production assets; text, scores and buttons remain real Unity UI,
not flattened into a concept illustration. Account for iPhone notches and iPad
portrait aspect ratios. Use a distinct larger touch target for Play.

## Acceptance gates

1. Approve the concept artwork, then sculpt the actual character and review its
   front, three-quarter, side and rear renders. Review the mobile mesh on-device.
2. Author and review the hero environment in the same material and light treatment.
   Verify the character really fits the environment, proportions, lighting and shadows.
3. Import the real assets into Unity and capture a running Play Mode screenshot;
   compare it with the home target. Verify live character motion, button actions,
   responsive layout and FPS on iPhone and iPad. Do not approve a Blender
   render or a generated illustration as a Unity capture.

Only after these gates should the treatment be rolled out across gameplay, collection,
pause, results and utility screens. The existing runtime remains on the Built-in
Render Pipeline; a URP transition requires its own compatibility tests and migration
of every shader, asset and light. Do not silently migrate the project.

## Current boundary

The new concept stage is complete. A production sculpt, texture bake, rig, modular
environment and actual Unity build matching this target have not yet been created.
The current environment has Blender but no Unity Editor. No production-quality
or same-as-concept runtime claim is made.
