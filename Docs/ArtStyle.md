# Art style: Between Ticks

Style version: v2 (2026-12-25)

The owner approved bounded horizontal camera movement for all four rooms. Only gameplay framing changes in v2. The original anchor, generation blocks, prompts and generated artwork retain v1 (2026-12-22).

Raise the version when palette, lines, view or mood change. Refresh the image project instructions and anchor reference, and retain each asset's actual version in [AssetLog](AssetLog.md).

## 1. Palette

| Hex | Job |
|---|---|
| #151719 | Foreground silhouettes |
| #303536 | Dark steel |
| #665043 | Aged metal |
| #A67549 | Rust and weathering |
| #E8B86D | Flowing time, active machinery, warm lights and selections |
| #E6DFCA | Highlights and readable text |
| #80B8C9 | Frozen time |

## 2. Shapes and lines

The Forgotten Automaton has a compact rounded shell, simple limbs and one readable glow. Contrast its silhouette with angular steel supports and sharp blade teeth. Keep foreground edges clean and mechanical brush texture in distant layers.

## 3. Size and scale

Use 256 PPU for world sprites, Bilinear filtering and initially no texture compression. The Automaton prompt requested 1024 × 1024 px. Preserve the owner-accepted 1254 × 1254 px original untouched. Start with a 256² gameplay copy (512² maximum), fitting visible bounds on a visual child to the existing 0.75 × 0.9 unit body without scaling physics. Structural tiles are 256², props 256–512 px and icons 128–256 px. Keep UI at 1280 × 720, width/height match 0.5.

Gameplay uses orthographic size 6.4, a fixed vertical axis and 0.12 s horizontal response. The Automaton occupies 7.03% of the height (51 / 76 px at 720p / 1080p). Use the [approved room limits and lead](Specs/ArtDirection.md#camera-adoption-amendment). Keep backgrounds anchored to the original world centres. The table records v1 overview framing for background fitting and historical comparisons only.

| Original room | Overview size | Width at 16:9 (units) | Player px at 720p / 1080p |
|---|---:|---:|---:|
| The Awakening | 14 | 49.78 | 23 / 35 |
| The Crossing | 19 | 67.56 | 17 / 26 |
| The Trap | 10.5 | 37.33 | 31 / 46 |
| The Last Tick | 17 | 60.44 | 19 / 29 |

Visible height equals twice camera size. Multiply by aspect for width. Player height equals 0.9 × screen height divided by visible height. Target 2048 × 1152 backgrounds (up to 4096 × 2304). Scale uniformly to cover the viewport independently of physics. Keep focal details in the central 75% of width for 4:3. Check actual imports and captures before finalizing.

## 4. View and light

Horizontally tracking orthographic side view with gradual room discovery inside the Time Engine, an abandoned monumental clockwork machine. Soft upper-left light, selective amber lamps and low-contrast atmospheric depth. Reuse structures across rooms. Distinguish maintenance chamber, transportation shaft, processing chamber and central engine through composition and lighting.

## 5. Mood

Nostalgic, mysterious, melancholic. Use one looping melancholic piano track with subtle mechanical rhythm and ambient textures across all rooms. Keep audible ticking and affected machinery on separate loops so they fall silent at zero environmental speed. Player sounds remain audible. Synthesize action cues and both jingles in code.

## 6. Never

No literal ice, snow, excessive bloom, disruptive shake, cartoon outlines, baked lettering, false playable ledges or background hazards that compete with gameplay. Preserve geometry and the approved camera bounds.

## Presentation and simple variations

- **Seeded structures.** Use a fixed room seed and tile index to vary rivet placement and rust patches within tile interiors. Reloading reproduces the same pattern. Keep collision edges unchanged.
- **Palette swaps.** Read EnvironmentalTimeController.SpeedMultiplier. Transition from amber at one to cold blue at zero, with subtle mechanism highlights, a cinematic screen tint and matching player glow. Follow the existing ramp back.
- **Motion and effects.** Use a small visual-only landing squash, one brief pulse on entering freeze and ambient particles suspended at zero. Reuse the idle artwork.
- **UI.** Build minimalist uGUI screens and controls in code with subtle clockwork details, elegant serif title, readable sans-serif labels, amber selection, translucent pause and a small clock state HUD. Reuse LastTick behind MainMenu and room art behind overlays. Preserve Start Game, Quit, Resume, Restart, Main Menu, replay and existing input. Include Credits and Back alongside menu work, copying required wording from the log.

## Style block

```text
Atmospheric 2D side-view puzzle platformer with strong readable
silhouettes, painterly clockwork-industrial surfaces, clean shapes
and restrained mechanical detail, without cartoon outlines.
Use #151719 silhouettes, #303536 dark steel, #665043 aged metal,
#A67549 rust, #E8B86D amber machinery, #E6DFCA highlights and
#80B8C9 exclusively for frozen time, with soft upper-left lighting
and atmospheric depth. The mood is nostalgic, mysterious and
melancholic, inside an abandoned monumental time engine.
```

## Tech block

```text
Orthographic side elevation, consistent proportions, clean edges,
readable at small gameplay scale. Follow the subject's specified
canvas dimensions, framing and transparency requirements.
No text, lettering, watermark, interface, border, perspective
distortion, excessive bloom, ice or snow. Deliver one finished
image without alternate versions or presentation mockups.
```

## Asset list: whole game

For items 6 through 27, treat the planned filenames as logical IDs. Task 3 creates and caches sprites at runtime. See [AssetLog](AssetLog.md) for generator settings and placement.

Planned files only. Sizes in pixels unless otherwise stated. Pack filenames are destination names pending owner selection and terms. Reuse the same sprite for repeated instances. Runtime layout, tint, motion and seeded variants require no separate image files.

| # | Asset | File name | Size | Folder | How | Tool |
|---|---|---|---|---|---|---|
| 1 | Forgotten Automaton | Automaton.png | 1024² requested, 1254² accepted → 256² | Assets/Art/Sprites/ | Generate | ChatGPT Images |
| 2 | The Awakening | Awakening.png | 2048 × 1152 | Assets/Art/Backgrounds/ | Generate | ChatGPT Images |
| 3 | The Crossing | Crossing.png | 2048 × 1152 | Assets/Art/Backgrounds/ | Generate | ChatGPT Images |
| 4 | The Trap | Trap.png | 2048 × 1152 | Assets/Art/Backgrounds/ | Generate | ChatGPT Images |
| 5 | The Last Tick | LastTick.png | 2048 × 1152 | Assets/Art/Backgrounds/ | Generate | ChatGPT Images |
| 6 | Floor | Floor.png | 256² | Assets/Art/Sprites/ | Code | C# |
| 7 | Wall | Wall.png | 256² | Assets/Art/Sprites/ | Code | C# |
| 8 | Bank | Bank.png | 256² | Assets/Art/Sprites/ | Code | C# |
| 9 | Corridor | Corridor.png | 256² | Assets/Art/Sprites/ | Code | C# |
| 10 | Door Pocket | DoorPocket.png | 256² | Assets/Art/Sprites/ | Code | C# |
| 11 | Shuttle Track | ShuttleTrack.png | 256² | Assets/Art/Sprites/ | Code | C# |
| 12 | Pipe | Pipe.png | 256² | Assets/Art/Sprites/ | Code | C# |
| 13 | Rivet | Rivet.png | 256² | Assets/Art/Sprites/ | Code | C# |
| 14 | Lamp | Lamp.png | 256² | Assets/Art/Sprites/ | Code | C# |
| 15 | Shuttle | Shuttle.png | 512² | Assets/Art/Sprites/ | Code | C# |
| 16 | Moving Door | MovingDoor.png | 512² | Assets/Art/Sprites/ | Code | C# |
| 17 | Blade | Blade.png | 512² | Assets/Art/Sprites/ | Code | C# |
| 18 | Gear | Gear.png | 512² | Assets/Art/Sprites/ | Code | C# |
| 19 | Exit | Exit.png | 128² | Assets/Art/Sprites/ | Code | C# |
| 20 | Arrival | Arrival.png | 128² | Assets/Art/Sprites/ | Code | C# |
| 21 | Takeoff | Takeoff.png | 128² | Assets/Art/Sprites/ | Code | C# |
| 22 | Dismount | Dismount.png | 128² | Assets/Art/Sprites/ | Code | C# |
| 23 | Wait Door | WaitDoor.png | 128² | Assets/Art/Sprites/ | Code | C# |
| 24 | Wait Blade | WaitBlade.png | 128² | Assets/Art/Sprites/ | Code | C# |
| 25 | Glow | Glow.png | 128² | Assets/Art/Sprites/ | Code | C# |
| 26 | Dust | Dust.png | 128² | Assets/Art/Sprites/ | Code | C# |
| 27 | Pulse | Pulse.png | 128² | Assets/Art/Sprites/ | Code | C# |
| 28 | Menu Panel | MenuPanel.png | 256² nine-slice | Assets/Art/UI/ | Code | C# |
| 29 | Pause Panel | PausePanel.png | 256² nine-slice | Assets/Art/UI/ | Code | C# |
| 30 | Ending Panel | EndingPanel.png | 256² nine-slice | Assets/Art/UI/ | Code | C# |
| 31 | Credits Panel | CreditsPanel.png | 256² nine-slice | Assets/Art/UI/ | Code | C# |
| 32 | Button | Button.png | 256² nine-slice | Assets/Art/UI/ | Code | C# |
| 33 | Selection | Selection.png | 256² nine-slice | Assets/Art/UI/ | Code | C# |
| 34 | Clock Face | ClockFace.png | 128² | Assets/Art/UI/ | Code | C# |
| 35 | Clock Hand | ClockHand.png | 128² | Assets/Art/UI/ | Code | C# |
| 36 | Flow Icon | FlowIcon.png | 128² | Assets/Art/UI/ | Code | C# |
| 37 | Freeze Icon | FreezeIcon.png | 128² | Assets/Art/UI/ | Code | C# |
| 38 | TitleSerif | Cinzel-Regular.ttf | Scalable | Assets/Art/UI/Fonts/ | Pack | Cinzel Regular (400), title |
| 39 | InterfaceSans | SourceSans3-Regular.ttf and SourceSans3-Semibold.ttf | Scalable | Assets/Art/UI/Fonts/ | Pack | Source Sans 3 Regular (400), interface and credits, Semibold (600), buttons and completion heading |
| 40 | Gameplay piano loop | TimeEngine.ogg | 76.8 s accepted instead of 90–180 s | Assets/Audio/Music/ | Pack | [Lonely Echoes by Tsorthan Grove](AssetLog.md#phase-5--gameplay-music--step-2) · CC BY 4.0 approved exception to CC0 |
| 41 | Footstep | Footstep.wav | 0.1–0.5 s | Assets/Audio/SFX/ | Code | C# |
| 42 | Jump | Jump.wav | 0.1–0.5 s | Assets/Audio/SFX/ | Code | C# |
| 43 | Landing | Landing.wav | 0.1–0.5 s | Assets/Audio/SFX/ | Code | C# |
| 44 | Shuttle Loop | ShuttleLoop.wav | 1–4 s | Assets/Audio/SFX/ | Code | C# |
| 45 | Blade Loop | BladeLoop.wav | 1–4 s | Assets/Audio/SFX/ | Code | C# |
| 46 | Door Loop | DoorLoop.wav | 1–4 s | Assets/Audio/SFX/ | Code | C# |
| 47 | Ticking Loop | TickingLoop.wav | 1–4 s | Assets/Audio/SFX/ | Code | C# |
| 48 | Ambience Loop | AmbienceLoop.wav | 1–4 s | Assets/Audio/SFX/ | Code | C# |
| 49 | Freeze | Freeze.wav | 0.2–0.8 s | Assets/Audio/SFX/ | Code | C# |
| 50 | Resume | Resume.wav | 0.2–0.8 s | Assets/Audio/SFX/ | Code | C# |
| 51 | Death | Death.wav | 0.2–1 s | Assets/Audio/SFX/ | Code | C# |
| 52 | Restart | Restart.wav | 0.2–1 s | Assets/Audio/SFX/ | Code | C# |
| 53 | Room Complete | RoomComplete.wav | 0.2–1 s | Assets/Audio/SFX/ | Code | C# |
| 54 | Game Start | GameStart.wav | 0.2–1 s | Assets/Audio/SFX/ | Code | C# |
| 55 | Navigate | Navigate.wav | 0.05–0.3 s | Assets/Audio/SFX/ | Code | C# |
| 56 | Confirm | Confirm.wav | 0.05–0.3 s | Assets/Audio/SFX/ | Code | C# |
| 57 | Pause | Pause.wav | 0.05–0.3 s | Assets/Audio/SFX/ | Code | C# |
| 58 | Unpause | Unpause.wav | 0.05–0.3 s | Assets/Audio/SFX/ | Code | C# |
| 59 | Win | Win.wav | 1–4 s | Assets/Audio/SFX/ | Code | C# |
| 60 | Lose | Lose.wav | 1–4 s | Assets/Audio/SFX/ | Code | C# |

## Generation budget and owner checks

Target five accepted images. Count individual outputs, including rejected ones.

| Subject | Initial | Reserved corrections |
|---|---:|---:|
| Automaton | 1 | 2 |
| Four backgrounds | 4 | 4 (one each) |
| Shared reserve | 0 | 1 |
| Total | 5 | 7 |

Maximum planned spend is 12 outputs. Five consumed, seven reserved. The owner reports lecturer approval for Plus usage and confirms training opt-out. See the [policy review and generation record](AssetLog.md#artwork-rights). Actual remaining account allowance is unknown. Before further generation, check eligibility, allowance, current terms and training settings. If limits intervene, stop and obtain owner approval for an eligible alternative before switching. Record the actual tool and plan.

The owner pastes saved prompts unchanged. Preserve every original under `ArtSource/<attempt>/` with its inventory name. Compare each result beside the anchor and guide. The owner selects imports and sets Inspector values per [root instructions](../CLAUDE.md). Log each added asset immediately.

## Anchor acceptance criteria

Generate the Automaton first. Require explicit owner approval of its exact appearance before generating backgrounds. Check the accepted transparent 1254 × 1254 px source for clean edges, complete feet, no artifacts or ground shadow. Preview at 17, 26 and 46 px tall against light and dark surfaces. The silhouette and isolated glow must read in both time colours, mirror cleanly, support procedural movement and fit the existing footprint.

## Prompts

### Automaton.png · style v1 · attach: none

```text
A single small forgotten mechanical automaton, right-facing idle pose, compact aged metal shell, simple articulated limbs, distinct dark silhouette and one prominent amber glowing feature. Entire body visible, centered, transparent background, 1024 × 1024 square canvas, no ground shadow.

Atmospheric 2D side-view puzzle platformer with strong readable
silhouettes, painterly clockwork-industrial surfaces, clean shapes
and restrained mechanical detail, without cartoon outlines.
Use #151719 silhouettes, #303536 dark steel, #665043 aged metal,
#A67549 rust, #E8B86D amber machinery, #E6DFCA highlights and
#80B8C9 exclusively for frozen time, with soft upper-left lighting
and atmospheric depth. The mood is nostalgic, mysterious and
melancholic, inside an abandoned monumental time engine.

Orthographic side elevation, consistent proportions, clean edges,
readable at small gameplay scale. Follow the subject's specified
canvas dimensions, framing and transparency requirements.
No text, lettering, watermark, interface, border, perspective
distortion, excessive bloom, ice or snow. Deliver one finished
image without alternate versions or presentation mockups.
```

### Awakening.png · style v1 · attach: Automaton.png (style only)

```text
A dormant maintenance chamber inside the Time Engine, sleeping gears, pipes, dusty shafts of amber light and distant machinery. Quiet and intimate. Full-bleed 2048 × 1152 environmental background, subdued central area, no characters or playable foreground. Use the attached character only for style.

Atmospheric 2D side-view puzzle platformer with strong readable
silhouettes, painterly clockwork-industrial surfaces, clean shapes
and restrained mechanical detail, without cartoon outlines.
Use #151719 silhouettes, #303536 dark steel, #665043 aged metal,
#A67549 rust, #E8B86D amber machinery, #E6DFCA highlights and
#80B8C9 exclusively for frozen time, with soft upper-left lighting
and atmospheric depth. The mood is nostalgic, mysterious and
melancholic, inside an abandoned monumental time engine.

Orthographic side elevation, consistent proportions, clean edges,
readable at small gameplay scale. Follow the subject's specified
canvas dimensions, framing and transparency requirements.
No text, lettering, watermark, interface, border, perspective
distortion, excessive bloom, ice or snow. Deliver one finished
image without alternate versions or presentation mockups.
```

### Crossing.png · style v1 · attach: Automaton.png (style only)

```text
A monumental mechanical transportation shaft, suspended cables, receding lift machinery and enormous vertical industrial structures. Emphasize depth and isolation. Full-bleed 2048 × 1152 environmental background, subdued central area, no characters or playable foreground. Use the attached character only for style.

Atmospheric 2D side-view puzzle platformer with strong readable
silhouettes, painterly clockwork-industrial surfaces, clean shapes
and restrained mechanical detail, without cartoon outlines.
Use #151719 silhouettes, #303536 dark steel, #665043 aged metal,
#A67549 rust, #E8B86D amber machinery, #E6DFCA highlights and
#80B8C9 exclusively for frozen time, with soft upper-left lighting
and atmospheric depth. The mood is nostalgic, mysterious and
melancholic, inside an abandoned monumental time engine.

Orthographic side elevation, consistent proportions, clean edges,
readable at small gameplay scale. Follow the subject's specified
canvas dimensions, framing and transparency requirements.
No text, lettering, watermark, interface, border, perspective
distortion, excessive bloom, ice or snow. Deliver one finished
image without alternate versions or presentation mockups.
```

### Trap.png · style v1 · attach: Automaton.png (style only)

```text
A hazardous industrial processing chamber, heavy enclosed machinery, distant toothed mechanisms, rust and narrow amber light beams. Tense composition. Full-bleed 2048 × 1152 environmental background, subdued central area, no characters or playable foreground. Use the attached character only for style.

Atmospheric 2D side-view puzzle platformer with strong readable
silhouettes, painterly clockwork-industrial surfaces, clean shapes
and restrained mechanical detail, without cartoon outlines.
Use #151719 silhouettes, #303536 dark steel, #665043 aged metal,
#A67549 rust, #E8B86D amber machinery, #E6DFCA highlights and
#80B8C9 exclusively for frozen time, with soft upper-left lighting
and atmospheric depth. The mood is nostalgic, mysterious and
melancholic, inside an abandoned monumental time engine.

Orthographic side elevation, consistent proportions, clean edges,
readable at small gameplay scale. Follow the subject's specified
canvas dimensions, framing and transparency requirements.
No text, lettering, watermark, interface, border, perspective
distortion, excessive bloom, ice or snow. Deliver one finished
image without alternate versions or presentation mockups.
```

### LastTick.png · style v1 · attach: Automaton.png (style only)

```text
The central chamber of an enormous abandoned clockwork engine, monumental concentric mechanisms and a distant luminous amber core. Melancholic sense of culmination. Full-bleed 2048 × 1152 environmental background, subdued central area, no characters or playable foreground. Use the attached character only for style.

Atmospheric 2D side-view puzzle platformer with strong readable
silhouettes, painterly clockwork-industrial surfaces, clean shapes
and restrained mechanical detail, without cartoon outlines.
Use #151719 silhouettes, #303536 dark steel, #665043 aged metal,
#A67549 rust, #E8B86D amber machinery, #E6DFCA highlights and
#80B8C9 exclusively for frozen time, with soft upper-left lighting
and atmospheric depth. The mood is nostalgic, mysterious and
melancholic, inside an abandoned monumental time engine.

Orthographic side elevation, consistent proportions, clean edges,
readable at small gameplay scale. Follow the subject's specified
canvas dimensions, framing and transparency requirements.
No text, lettering, watermark, interface, border, perspective
distortion, excessive bloom, ice or snow. Deliver one finished
image without alternate versions or presentation mockups.
```

## Prompt notes

2026-12-22 · Automaton.png · ChatGPT Images Plus · style v1 · attempt 01. The source was 1254 × 1254. The owner accepted the appearance and the final procedural readability corrections. No prompt changes or additional generations. See the [acceptance and budget record](AssetLog.md#automaton-anchor-acceptance--2026-12-22).

2026-12-22 · ChatGPT Images · style v1 · attempt 01 for each background. The owner accepted the native resolutions below despite the requested 2048 × 1152. Initial static previews identified the following issues. Five outputs used, seven reserved. See [background provenance](AssetLog.md#background-originals--2026-12-22).

- **Awakening.png** · 1672 × 941. The rear bridge and bright lower floor suggest extra landing surfaces.
- **Crossing.png** · 1672 × 941. The decorative lift competes with Shuttle B and its route at small scale.
- **Trap.png** · 1671 × 941. The striped press looks hazardous beside Blade B.
- **LastTick.png** · 1671 × 941. The bright core and spokes compete with the blade and shuttle approach.

For each correction retain the prior prompt, change one subject detail, save the revised prompt before use and record tool, version, attempt, observed drift, single change and observed result. Count each output against the reserve.

## Background production copies

The owner personally inspected and accepted all four corrected derivatives at the native dimensions of the accepted originals. This visual acceptance covers the static artwork. Verification in Unity remains pending.

The owner approved Approach B. [prepare.py](../ArtProduction/Backgrounds/prepare.py) blends local pixels toward existing palette colours through feathered elliptical masks. Overlapping masks share a weighted colour and use the strongest blend only. No cropping, stretching, resizing or blur. Each original retains its filename in `ArtProduction/Backgrounds/` as a separate derivative.

| Copy | Adjustment | Local contrast reduction |
|---|---|---|
| Awakening.png | Soften rear bridge and decorative lower floor | 31.4% bridge, 41.8% floor |
| Crossing.png | Dim the lift and spawn area, lift the haze behind Shuttle A | 55.3% lift |
| Trap.png | Subdue the press, amber stripes and blade corridor | 52.3% stripe region |
| LastTick.png | Reduce competition around the transfer, blade and door | 37.6% route, sampled core unchanged |

Contrast is the standard deviation of RGB luma (0.2126 R + 0.7152 G + 0.0722 B) in matching native-size regions. Normalized left, top, right and bottom bounds are (0.30, 0.42, 0.72, 0.51) and (0.20, 0.86, 0.80, 0.93) for Awakening, (0.64, 0.41, 0.77, 0.67) for Crossing, (0.63, 0.45, 0.76, 0.51) for Trap and (0.43, 0.46, 0.80, 0.59) for LastTick.

Static before/after compositions used both accepted time states at 1280 × 720. Centered cover filled 4:3, 16:10, 16:9 and 21:9. At 17 px in The Crossing, mean absolute luma separation from the underlying scene increased on Shuttle A from 20.7 to 27.1 flowing and 20.3 to 26.7 frozen. On Shuttle B it increased from 18.4 to 29.6 flowing and 18.0 to 29.1 frozen. Measurements include sprite pixels with alpha above 128. Check both routes, apparent landing surfaces, press and blade recognition in motion after owner acceptance and import.
