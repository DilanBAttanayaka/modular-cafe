# Modular Cafe Kit & Builder Tool

A complete, modular URP coffee shop environment featuring an interactive **1-meter grid builder tool**, customizable **3D extruded cafe signs**, **category-based prop toggles**, **interior & exterior lighting controls**, and **152 ready-to-use prefabs**.

---

## Requirements

- **Unity:** `6000.0` / Unity 6+ (tested on `6000.6.0f1`)
- **Render Pipeline:** Universal Render Pipeline (URP)

---

## Folder Structure

All package assets live inside a single root folder `Assets/ModularCafe/`:

```text
Assets/ModularCafe/
├── Documentation/          # README, CHANGELOG, ThirdPartyNotices
├── Lighting/               # Demo LightingSettings asset (Progressive GPU)
├── Materials/              # 226 shared, GPU-instanced URP Lit materials
├── Models/                 # 152 FBX meshes organized by category
├── Prefabs/                # 152 categorized prefabs (14 categories)
│   ├── Appliances/         # Espresso machines, grinder, brewer, kettle, blender, fridge (7)
│   ├── Bottles/            # Syrups, cartons, cans, pantry tins/boxes, juice bottles (18)
│   ├── DisplayFoods/       # Glass pastry display cases (2)
│   ├── FoodItems/          # Cakes, croissants, bagels, tarts, brownies, cupcakes, mugs (45)
│   ├── Frames/             # Botanical & menu frames, memo grid board (10)
│   ├── Inside/             # Corners, 1m modular walls, doors, floor, roof, ceiling lights (15)
│   ├── Lightboard/         # Fraunces 3D letter meshes & coffee cup icon (2)
│   ├── Lights/             # Exterior wall/fence spotlight prefab (1)
│   ├── Outside/            # Fence modules, corners, and optional back storage/washroom (7)
│   ├── Plants/             # Floor, hanging, trailing vine, and shelf plants (25)
│   ├── TableItems/         # POS terminal, menu stands, tip jar, pen holder, reserved sign (7)
│   ├── Tables/             # 2/3/4-chair round & square table sets (4)
│   ├── Vases/              # Flower & stem vases (6)
│   └── WallShelves/        # Small, large, and XL wall shelves with baked area lights (3)
├── Scenes/                 # CafeDemo.unity demo scene
├── Scripts/                # ModularCafeBuilder + Editor Window & Custom Inspector
└── Textures/               # 18 seamless wood, tile, poster, and atlas textures
```

---

## Quick Start

1. Open the demo scene at **`Assets/ModularCafe/Scenes/CafeDemo.unity`**.
2. Open the interactive builder window via **`Tools > Modular Cafe > Cafe Builder Window`** (or select the `ModularCafe` GameObject and click **Open Cafe Builder Window** in the Inspector).
3. To create a new cafe in any empty scene, click **`+ New Cafe`** in the Cafe Builder Window — it spawns a `ModularCafe` GameObject, auto-assigns all prefabs, and builds the layout automatically.

---

## Using the Modular Cafe Builder

### 1. Live Top-Down Floorplan & Presets
- View a live 2D footprint diagram of the inside walls, doors, counter, tables, and outside patio.
- Use **Quick Presets** (`Cozy 10×8`, `Medium 13×10`, `Large 16×12`) or adjust dimensions manually.

### 2. Inside Dimensions & Doors
- **Width (`10m–16m`) & Length (`8m–12m`):** Expands in 1m modular steps. Expandable back walls automatically populate with non-repeating gallery frame variants, and left walls swap in the 2m `left_middle_MOD_INSIDE` feature panel when `>= 4` left panels are present.
- **Front Door Pos & Right Door Pos:** Slide the 4m double-door modules along the front and right walls. Side-wall spotlights automatically re-balance every 2m around the doors.

### 3. Structure & Outside Patio
- Toggle **Floor**, **Roof**, **Back Storage** (back storage & washroom unit), and **Outside Fence**.
- Expand the courtyard with **Extra Patio W (`0–5m`)** and **Extra Patio L (`0–2m`)**.

### 4. Lighting Control
- **Roof Lights:** Spawn or remove alternating ceiling hanging lights and recessed LED downlights.
- **Inside Lights On:** Toggle all ceiling lights on/off in real time.
- **Outside Lights:** Toggle exterior front/right wall spotlights, fence spotlights, left-wall sconce spots, and `Outside_FillLights` together.
- **Outside Fill Lights:** Independently toggle the 9 ambient fill point lights while keeping exterior spotlights active.

### 5. Customizable 3D Cafe Signs
Separate control panels are provided for both signs:
- **Inside Cafe Sign (3D Lightboard):** Mounted on the left interior alcove wall.
- **Front-Left Exterior Logo:** Mounted on the exterior front-left fascia beam.
- Customize **Line 1**, **Line 2**, **Sign Scale**, and **Letter Spacing** live (`A–Z`, `a–z`, `0–9`, `& ' - . ! +`) alongside the 3D coffee cup icon, with automatic width fitting.

### 6. Responsive Furniture
- **Inside Tables & Outside Tables:** Automatically fill available floor space while preserving walkways and hiding right-wall booth chairs/tables when space is tight.
- **Tabletop Decor:** Each table automatically displays **1 vase** (from 6 variants) and mixes **Reserved** boards (`Table_Reserved`) with or without a vase.
- **Variant Pattern & Spacing:** Choose `Checkerboard`, `Alternate By Row`, `Alternate By Column`, or `Seeded Random`, plus aisle spacing and 90° rotation.

### 7. Item Categories
Instantly show or hide prop groups without rebuilding the layout:
- **Front Table Items:** `Foods`, `POS Items`, `Decorations`
- **Back Wall:** `Frames`, `Shelves`, `Shelf Items` (hiding `Shelves` automatically hides `Shelf Items`)
- **Front Entrance:** `Plants`, `Shelves`, `Frames`
- **Back Storage:** `Back Storage` (entire prefab)

---

## Baking & Performance Notes

- All static architecture and decorative props are pre-flagged (`ContributeGI`, `BatchingStatic`, `OccluderStatic`, `OccludeeStatic`), while `FoodItems` and `Appliances` remain dynamic for gameplay interaction.
- All 226 materials have **GPU Instancing** enabled, and small decorative props have **Cast Shadows** disabled to keep shadow rendering lightweight.
- A pre-configured `CafeDemoLightingSettings` asset is included in `Assets/ModularCafe/Lighting/` for fast Progressive GPU lightmap baking.
