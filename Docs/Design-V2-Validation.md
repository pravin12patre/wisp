# Design V2 verification and acceptance

## Static checks performed
- Existing Unity 6 version and uGUI/audio/legacy input dependencies unchanged.
- Source delimiter balance and absence of emoji in C# source checked.
- Compared unchanged progression source and audio source against the existing repository.
- Flight constants and gate dimensions unchanged; explicit collider components separate from art.
- Checked entry points across bootstrap, UI, course and progression; render shaders and font use
  Resources paths with fallback. No URP-only package imports or third-party code dependencies.
- Corrected sphere winding, aligned star collider with flight plane and kept original pickup radius.
- No Unity compilation, Play Mode, screenshot or device test has been performed.

## Unity Editor acceptance (required)
Use the Built-in Render Pipeline, initially in an empty scene. Do not enter Safe Mode blindly.
- Console: zero C# errors, shader import errors, missing scripts or missing shader messages.
- Home: original blue Wisp appears with round eyes and crest on green rock; Play and all footer
  controls fit. Compare directly to approved reference on a portrait iPhone Game view.
- Inspect preview alpha, soft shading, depth sorting, pill silhouettes and font rendering.
- Game: hold, release, rapid double tap; clear a gate, collect a star, hit obstacle and leave bounds.
- Pause: no gate movement or scoring while paused; resume, restart and Home each work; test app
  background/resume. Verify tapping Pause does not flap.
- Game Over: actual run score, collected stars, New Best only for higher score; test Retry.
- Collection: locked items state correct, reach thresholds, unlock/equip each category,
  restart project and verify selections; existing saved stars and best survive.
- Test portrait phone 9:19.5 and iPad 3:4; all controls within safe area, without clipping.
- Check hierarchy and Profiler for repeated allocations and renderer/camera budgets during long play.
- Test multiple new runs: no stale stars, markers, particles or collisions.
- Check Metal shader compile and preview RenderTexture alpha after an iOS build.

## Blender / final art (optional for runtime, required to reach cinematic concept fidelity)
- A sculpted reference-faithful bird with contiguous face patch, authored feather silhouette,
  proper eyelids, rigging, deformation and PBR material maps.
- Sculpted varied islands, detailed houses, trees, bridges, and windmill sails.
- Authored contact shadows, ambient occlusion, sky depth, lighting and color grade.
- Export and integrate FBX/glTF LODs with mobile texture budget. The current procedural assets
  are playable art, not a substitute for professional sculpting or a tested exact visual match.

## iPhone/iPad and release (required)
- Test real safe areas, touch responsiveness, haptics (the existing vibration is coarse),
  pause/resume, audio and persistence.
- Profile on physical devices for frame rate, memory, draw calls and thermal behavior.
- Add app icon/launch screen, signed iOS build settings, privacy and store metadata.
- Compare captured frames to the approved visual and iterate before merging/releasing.
