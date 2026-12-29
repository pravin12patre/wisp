# WISP — Blender art gate

## Deliverables
- Art/Blender/WispHome.blend: editable original scene with character, garden, cottages,
  trees, grass, balloons, clouds, camera and lighting. Textures packed.
- Assets/Resources/Art/WispBird.fbx: actual mesh hierarchy with UV-painted body and wing pivots.
- Three body textures; original home key art for Wisp, Mint and Pip.
- Separate alpha PNGs for wordmark, molded gold button and navigation medallion.
- Runtime source integration via WispModelAsset, existing WispToyArt, and WispInterface.
- Rendered layout: Docs/Preview/Home-Composition.jpg. It is a Blender art-review
  composite of the assets and equivalent placements, not a Unity or device screenshot.

## Reproduction (Blender 4.3, CPU Cycles)
From project root:

    blender -b -t 8 -P Art/Blender/build_wisp.py
    blender -b Art/Blender/WispHome.blend -t 8 -P Art/Blender/render_variants.py
    blender -b -t 8 -P Art/Blender/build_ui.py
    blender -b -t 8 -P Art/Blender/render_home_preview.py

Procedurally authored Blender geometry, material maps and renders are original;
the existing licensed Nunito font underlies the wordmark and UI type.

## Verified
- Blender 4.3 rendered all artwork successfully. The FBX was reopened in Blender,
  with 33 meshes, 15,168 polygons, body UVs and both named wing pivots verified.
- Static C# sanity checks passed. Unity and its compiler are not installed here.
- Gameplay/progression source and audio remain from Design V2 except model hookup,
  wing rest-pose preservation and less intense runtime lighting.
- Original save keys, scores, cosmetics and flight mechanics unchanged.

## Before approving this art gate
1. Open branch in Unity 6 using Built-in Render Pipeline, set Game view to portrait iPhone.
2. Confirm no FBX or shader errors and that the bird faces the camera in gameplay/collection;
   correct FBX orientation on import if needed.
3. Test all three skins, sleeping pose, wing articulation, home controls and game state transitions.
4. Test iPhone/iPad safe areas, texture compression, rendering, memory and input performance.
5. Compare to the approved concept: more refinement is needed in anatomical silhouette,
   eye integration, feather/crest shape, scenery texture/variety, atmospheric shadows and typography.
6. Model pivots are transform-based, not an authored skeletal deformation rig. Home scene is baked,
   actual bird is 3D in gameplay and collection. A live animated home, fully sculpted gameplay
   environment, professional rigging and URP conversion are deferred until the art is approved.
