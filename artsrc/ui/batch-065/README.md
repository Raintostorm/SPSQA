# Batch 065 — demo only
No Resources imports, no runtime code edits, no GUID changes.

- Existing SharedUI/home already matches concept; chapters.png is an OPTIONAL tent+map alternative, not a mandatory replacement.
- Badges/new and Badges/dot are reused and normalized to96px. NEW text must remain a live UI label; it is not baked into art.
- wave-track:900x80, border30/24/30/24; wave-tick70x50. Layout10 separate ticks. Never stretch ticks as part of the center of a9-slice image.
- Hit sparks and crit/heal layers: pure white RGB; silhouettes/intensity in alpha. Runtime tints them. Motion GIF is a timing proof only, not a runtime sprite sheet.
- Existing RangedImpacts and SkillVfx are contextual, colored impacts; do not overwrite them with these optional white overlay accents. Existing sparkle/glint remain valid for rewards.

Generation: built-in image_gen, transparent, reference HomeChrome/shop.png.
Prompt: One standalone Chapters navigation icon for2D chibi fantasy mobile game. Squat cream canvas adventure tent with teal open entrance, chunky wooden poles, tiny golden flag and small rolled parchment map beside it. Thick near-black outlines, large simple rounded silhouettes, flat bold colors, restrained two-tone shading, readable at48px. No text/frame/glow/shadow/background.
Source: chapters-source.png, unchanged original. Other new layers are mathematical/PIL constructions, script tools/build_065_demo.py. Existing badge art is reused, not regenerated.
Rebuild: python3 tools/build_065_demo.py
