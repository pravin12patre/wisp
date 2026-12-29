# Skygarden asset production — Meshy review

The V4 mascot was successfully generated from the original isolated character reference,
using the connected Meshy account. [Preview render](Meshy-Mascot-Preview.png) is a real
render of the generated 3D asset, not the input concept image. It was visually inspected:
the crest, ivory face, amber eyes, wing feather shapes and star clasp are close to
the approved concept; the color looks somewhat brighter than the concept. The
reverse side, mesh quality and UV maps have not been inspected locally.

## Model
- Task: `01a2c2a7-01af-7797-a392-821c2132e984` (succeeded, textured).
- Geometry: Meshy T2.5 smart topology, 15,000 triangle target (requested, not measured).
- Texture: Meshy N1, 2K base color, from Wisp-Mesh-Reference.png.
- Reported bounding extents (model units): 0.956054 × 0.799316 × 0.517578.
- License/export formats: not returned by this task; verify before distribution.
- Auto-rig check: `01a2c2a8-2ef5-7576-ae1a-285c9fd4d7cb` succeeded but rejected
  the bird as an unsupported body type. Native Meshy rigging is not available
  for this model. A custom Blender rig (body root, left/right wings, feather
  chains, crest and beak/eyes as appropriate) is required instead.
- Export blocker: the task returned a 3D-view preview only, no downloadable formats.
  A valid GLB or FBX export with textures must be available before integration.

## Environment
[Isolated observatory reference](Observatory-Mesh-Reference.png) is prepared for a
separate textured mobile game geometry generation. No paid Meshy environment
generation was started while the character export is blocked. This is an image
reference, not a mesh.

## Next acceptance gate
1. Obtain the actual mascot GLB/FBX and verify license and usable texture assets.
2. Inspect it in Blender; measure mesh/UV/materials, orient, scale and normalize
   the origin; author and test a custom rig and flight/rest loops.
3. Generate the separate island, inspect and optimize, then adapt the Unity
   art loaders without overwriting the working gameplay and progression.
4. Capture real Unity Play Mode output in portrait and test on device. Unity is
   not installed in this development environment.

No V4 runtime assets or code have been installed in the game at this stage.
