# Reception and Main Exit greybox

- Implementation date: **4 December 2026**, Europe/Dublin.
- Branch: `feature/office-level-blockout`.
- Baseline HEAD: `7a491c18e793a39d40ea8b5c66d00bad314cf927`.
- Status: **Finalised after user-performed Play Mode QA on 4 December 2026: 41 PASS, 0 FAIL, 0 NOT RUN. Reception & Main Exit accepted without further layout adjustments; ready for Commit & Push subject to separate approval.**
- Scope: Reception, East Corridor/U-shaped connection, existing ExitDoor migration, reused exterior landing, southern doorway infill and four temporary point lights.
- No gameplay scripts, puzzles, randomisation, card-reader logic, escape completion, new materials or final art were implemented.

## Objective, planning and approval

Complete the modern corporate office greybox with a Reception east of Open Office, accessible through a 2 m-wide East Corridor. Move the existing Access Card test door to the Reception Main Exit while preserving its functional components and references.

The user explicitly approved all five technical planning decisions: exact room/corridor geometry and intermediate northern junction; furniture arrangement and four lights; migration of the original door as one solid placeholder; repurposing the east barrier and existing landing; and a bounded temporary exterior landing open overhead.

The Reception remains at the approved X [8.4,14.4], Z [-4,4], Y [0,3] interior bounds. No completed rooms were moved. The original L-shaped corridor and Manager's Office development histories remain unchanged in their existing logs.

Planning included mathematical models and route calculations. The results below are fresh checks against the implemented Unity scene unless explicitly described otherwise.

## Baseline and AI-assisted workflow

Codex read AGENTS.md, inspected repository state, live mesh/collider bounds, component configurations, direct SerializedObject reference targets, the existing door and interaction scripts, and material/light configuration. Unity MCP was used for in-memory C# scene construction and Edit Mode queries; no project C# files were created.

Baseline: clean working tree; local and upstream HEAD equal; 621 GameObjects, 1,888 components, 11 roots; OfficeScene active and saved; Editor idle in Edit Mode; no compilation/domain reload pending; Manager temporary door active; all 32 gameplay references assigned. Console baseline contained zero errors and one existing MCP WebSocket warning.

Captured full scene records with persistent GlobalObjectIds, hierarchy, local/world transforms, serialized component values and direct reference targets. Captured SHA-256 hashes for 237 protected files in Assets (excluding OfficeScene), Packages, ProjectSettings and existing documentation.

Construction sequence: Reception structure and furniture; East Corridor enclosure; northern junction; relocated landing and support checks; migrated original ExitDoor; repurposed east barrier as southern infill; four new lights; actual bounds/physics/reference verification; scene save and serialized-file audit.

One in-memory migration helper was rejected before execution for a C# variable-shadowing naming conflict. The helper was corrected and executed successfully. This was not a project-script compilation failure; no gameplay code changed. No Play Mode, active gameplay tests, review/QA subagents or Git writes were used.

## Reception structure

Root: `OfficeEnvironment/Reception`, world position (11.4,0,0), identity rotation and unit scale. Clear dimensions **6 x 8 x 3 m**, floor area **48 m2**. Structural thickness 0.2 m.

All entries are world-space primitive centres and dimensions, with zero structural rotations.

| Object | Centre | Dimensions X/Y/Z |
|---|---|---|
| Floor | (11.4,-0.1,0) | (6.4,0.2,8.4) |
| Ceiling | (11.4,3.1,0) | (6.4,0.2,8.4) |
| Walls/NorthWall | (11.4,1.5,4.1) | (6.4,3,0.2) |
| Walls/SouthWall | (11.4,1.5,-4.1) | (6.4,3,0.2) |
| Walls/West/SouthSegment | (8.3,1.5,-2.3) | (0.2,3,3.4) |
| Walls/West/NorthSegment | (8.3,1.5,2.3) | (0.2,3,3.4) |
| Walls/West/Header | (8.3,2.6,0) | (0.2,0.8,1.2) |
| Walls/East/SouthSegment | (14.5,1.5,-2.5) | (0.2,3,3) |
| Walls/East/NorthSegment | (14.5,1.5,2.5) | (0.2,3,3) |
| Walls/East/Header | (14.5,2.6,0) | (0.2,0.8,2) |

Western opening: clear 1.2 x 2.2 m, Z [-0.6,0.6], initially open. Main Exit opening: clear 2 x 2.2 m, Z [-1,1]. Existing Reception floor/ceiling slabs support both doorway thresholds; no duplicate threshold slabs were added.

## East Corridor and U-shaped connection

Clear East Corridor: X [6.2,8.2], Z [-5,5.2], height 3 m, dimensions 2 x 10.2 m and area **20.4 m2**. Final combined corridor area **77.6 m2**, excluding doorway passages, under the approved area convention.

| New object | Centre | Dimensions X/Y/Z |
|---|---|---|
| EastCorridor/Structure/Floor | (7.2,-0.1,0.1) | (2,0.2,10.2) |
| Ceiling | (7.2,3.1,0.1) | (2,0.2,10.2) |
| EastWall_North | (8.3,1.5,4.7) | (0.2,3,1) |
| EastWall_South | (8.3,1.5,-4.6) | (0.2,3,0.8) |
| NorthSupportFloor | (8.3,-0.1,4.6) | (0.2,0.2,0.8) |
| NorthSupportCeiling | (8.3,3.1,4.6) | (0.2,0.2,0.8) |
| SouthSupportFloor | (8.3,-0.1,-4.6) | (0.2,0.2,0.8) |
| SouthSupportCeiling | (8.3,3.1,-4.6) | (0.2,0.2,0.8) |
| TEMP_CorridorSafety/EastCorridorSouthEndBarrier | (7.3,1.5,-5.1) | (2.2,3,0.2) |
| SouthEndPerimeterFloor | (7.3,-0.1,-5.1) | (2.2,0.2,0.2) |
| SouthEndPerimeterCeiling | (7.3,3.1,-5.1) | (2.2,0.2,0.2) |

Three existing NorthCorridor/Structure objects were resized in place:

| Object | Revised centre | Revised dimensions |
|---|---|---|
| SouthWall_Extension | (9.4,1.5,5.1) | (2,3,0.2) |
| SouthPerimeterFloor | (9.3,-0.1,5.1) | (2.2,0.2,0.2) |
| SouthPerimeterCeiling | (9.3,3.1,5.1) | (2.2,0.2,0.2) |

The northern junction is 2 m wide. The existing North Corridor EastEndBarrier, Manager approach, West Corridor, Northwest Corner and existing southern corridor endpoint remain unchanged. The new southern exterior face is Z=-5.2.

The north support strips stop at Z=5.0 because the retained North Corridor perimeter strips cover Z [5.0,5.2]. This avoids overlapping slabs while supporting the entire wall footprint.

## Furniture, computer and construction

Actual measured renderer unions matched all 12 approved bottom-centre/dimension specifications within 0.0001 m.

| Assembly | Measured bottom-centre | Measured dimensions X/Y/Z | Result |
|---|---|---|---|
| ReceptionDesk | (11.400, 0.000, 1.500) | (3.600, 1.100, 0.800) | PASS |
| ReceptionChair | (11.400, 0.000, 2.450) | (0.700, 1.200, 0.700) | PASS |
| Monitor | (11.400, 1.100, 1.350) | (0.600, 0.400, 0.080) | PASS |
| Keyboard | (11.400, 1.100, 1.720) | (0.450, 0.030, 0.150) | PASS |
| Mouse | (11.800, 1.100, 1.720) | (0.080, 0.040, 0.120) | PASS |
| ThreeSeatSofa | (11.400, 0.000, -3.550) | (2.500, 0.900, 0.900) | PASS |
| Armchair_West | (9.000, 0.000, -1.800) | (0.800, 0.900, 0.800) | PASS |
| Armchair_East | (13.800, 0.000, -1.800) | (0.800, 0.900, 0.800) | PASS |
| CoffeeTable | (11.400, 0.000, -1.600) | (1.500, 0.450, 0.600) | PASS |
| Plant_NorthWest | (8.650, 0.000, 3.750) | (0.500, 1.500, 0.500) | PASS |
| Plant_NorthEast | (14.150, 0.000, 3.750) | (0.500, 1.500, 0.500) | PASS |
| Plant_Waiting | (8.650, 0.000, -3.750) | (0.500, 1.500, 0.500) | PASS |

Reception desk and chair face south; sofa faces north; western armchair faces east; eastern armchair faces west. Sofa and coffee table measured X centres are both 11.4 m within tolerance.

ReceptionDesk uses six individually collidable primitives: tabletop centre (11.4,1.05,1.5), size (3.6,0.1,0.8); four legs at X=9.75/13.05, Z=1.25/1.75, centre Y=0.5, size (0.1,1,0.1); front panel centre (11.4,0.5,1.14), size (3.2,1,0.08).

ReceptionChair uses base, stem, seat and back, each with a BoxCollider. Local centres/sizes: base (0,0.05,0)/(0.7,0.1,0.7); stem (0,0.25,0)/(0.1,0.3,0.1); seat (0,0.45,0)/(0.7,0.1,0.7); back (0,0.85,-0.3)/(0.7,0.7,0.1), under the 180-degree root.

Sofa and armchairs each use four visual children (seat/plinth, back, two arms) and one parent BoxCollider matching the complete envelope. No visual-child colliders. Seat/plinth occupies Y [0,0.45]; back extends to Y=0.9; arms extend to Y=0.7. Arms meet the back by face contact.

CoffeeTable uses tabletop centre (11.4,0.4,-1.6), size (1.5,0.1,0.6), and four legs at X=10.75/12.05, Z=-1.8/-1.4, centre Y=0.175, size (0.1,0.35,0.1). Plants are individual cubes with one collider each. Logo centre (11.4,2.2,3.95), size (2.6,0.6,0.08), yaw 180; no collider.

Monitor uses base/support/screen, matching the existing construction convention, facing north. Base local centre Y=0.015, size (0.6,0.03,0.08); support local centre Y=0.08, size (0.05,0.1,0.05); screen local centre Y=0.265, size (0.6,0.27,0.05). Computer parts have no colliders or gameplay components.

Actual screen verification from (11.4,1.4,3.4): **2.050299 m** to screen centre, renderer-bounds ray intersection confirmed, physics sightline unobstructed. Standing position was reached by both tested navigation envelopes. No standing-position object was created.

## Main Exit, original southern closure and reused landing

The original ExitDoor is now `OfficeEnvironment/Reception/MainExit/ExitDoor`, centre (14.5,1.1,0), yaw 90, local dimensions (2,2.2,0.15), world dimensions (0.15,2.2,2). All five original components and their persistent identities remain. Renderer and collider enabled; LockedDoorInteractable.IsUnlocked=false.

Existing LockedDoorInteractable still compares Inventory.SelectedItem directly with the assigned canonical Access Card ItemData, rejects null/incorrect/unselected cards, retains the card, hides the assigned original Renderer and disables the assigned original Collider on success, and emits existing feedback. This is static code/configuration evidence, not a fresh runtime unlocking test.

The door remains one solid greybox placeholder; no separate leaves, animations, glass, reader or completion behaviour. Future reader position (14.36,1.35,1.5) is reserved only.

The former TEMP_DoorwayBarrier_East is now SouthDoorwayInfill beneath OpenOfficeArea/Structure/Walls/South, centre (0,1.1,-5.1), size (1.2,2.2,0.2), using existing Wall.mat. Original southern header/segments remain. Open Office east doorway is unobstructed.

The old safety parent and landing parent were retained as TEMP_ExteriorSafety/Landing beneath Reception/MainExit. Their four original primitive identities and components remain:

| Reused primitive | Centre | Dimensions |
|---|---|---|
| Floor | (15.8,-0.1,0) | (2.4,0.2,2.4) |
| EndBarrier | (16.9,1.5,0) | (0.2,3,2.4) |
| NorthSideBarrier | (15.7,1.5,1.1) | (2.2,3,0.2) |
| SouthSideBarrier | (15.7,1.5,-1.1) | (2.2,3,0.2) |

Landing starts at X=14.6 with 2 m clear width and continuous side/end barriers; open overhead. No obsolete landing primitives remain at the old southern exit.

## Hierarchy

```text
OfficeEnvironment
  OpenOfficeArea/Structure/Walls/South/SouthDoorwayInfill [repurposed]
  Corridors
    NorthCorridor [three approved structural resizes]
    WestCorridor [unchanged]
    NorthwestCorner [unchanged]
    EastCorridor
      Structure [Floor, Ceiling, two walls, four support strips]
      Lighting [two new point lights]
    TEMP_CorridorSafety [existing geometry plus three new endpoint pieces]
  Reception
    Structure
      Floor
      Ceiling
      Walls
        NorthWall
        SouthWall
        West [SouthSegment, NorthSegment, Header]
        East [SouthSegment, NorthSegment, Header]
    Furniture
      ReceptionWorkspace [desk, chair, computer, logo, two plants]
      WaitingArea [sofa, two armchairs, coffee table, plant]
    MainExit
      ExitDoor [original instance]
      TEMP_ExteriorSafety [original parent]
        Landing [original parent and four primitives]
    Lighting [two new point lights]
```

All existing scene roots and completed room hierarchies were preserved except the explicitly approved migrations.

## Lighting and materials

Four new Point Lights, white, intensity 2, realtime, shadows None, culling mask -257 (InspectionModel layer 8 excluded), each with UniversalAdditionalLightData:

| Light | Position | Range |
|---|---|---|
| Reception_North | (11.4,2.7,2) | 5 |
| Reception_South | (11.4,2.7,-2) | 5 |
| EastCorridor_North | (7.2,2.7,2.5) | 4 |
| EastCorridor_South | (7.2,2.7,-2.5) | 4 |

Final world point-light count: 20. Existing light component records/transforms remained unchanged. Existing URP limit remains four additional lights per object. Range coverage calculations are provisional, not proof of rendered illumination or profiling.

Existing Floor, Wall, Ceiling, Furniture, ComputerEquipment, TemporaryBarrier, ServerStatusGreen and Whiteboard materials were reused without asset changes. No new materials or rendering assets. Lighting leakage/shadow artefacts remain deferred to Lighting & Atmosphere.

## Actual Edit Mode geometry and physics verification

Tolerance for dimensions, face contacts and positive-volume penetration: **0.0001 m**. Actual collider and renderer bounds were queried from the constructed scene after Physics.SyncTransforms.

| Executed check | Count | Result |
|---|---:|---|
| New/revised structural bounds matched to specifications | 30 | All matched |
| Structural pair bounds checks across affected pairs among 99 structural boxes | 2,505 | Zero unintended positive-volume overlaps |
| Same-facing structural face-coordinate comparisons | 720 | Zero positive-area coplanar overlaps |
| Intentional opposite-facing structural contacts identified | 82 | Face contacts, not penetrations |
| Collider/renderer bounds alignment checks | 48 | All matched |
| Furniture renderer pair checks involving 36 new furniture meshes | 18,018 | Zero positive-volume overlaps |
| Furniture assembly dimension/bottom-centre checks | 12 | All matched |
| Floor/ceiling footprint partition cells beneath/above structural geometry | 207 | Full coverage; exterior landing intentionally has no ceiling |
| Collider-pair broad-phase checks | 14,025 | Completed |
| Physics.ComputePenetration calls for intersecting bounds | 155 | No penetration deeper than tolerance |
| Capsule-clearance queries, two envelopes | 8,014 | No unintended blockers |
| Closed-door capsule queries | 2 | Both hit original ExitDoor |
| Route floor-support raycasts | 4,007 | All at Y=0 |
| Reception/East Corridor floor-grid raycasts | 1,710 | All at Y=0 |
| Reception/East Corridor ceiling-grid raycasts | 1,710 | All at Y=3 |
| Desk/coffee-table leg floor and tabletop-support raycasts | 16 | All supported |
| Doorway threshold floor raycasts | 122 | Continuous Y=0 support |
| Computer physics sightline raycast | 1 | Unobstructed |
| Final door/infill/endpoint/landing barrier raycasts | 7 | All hit expected blockers |
| Pre-migration landing support and safety raycasts | 15 | 12 supported, 3 blocked |

Total executed raycasts across these verification stages: **7,588**. Total capsule queries including closed-door checks: **8,016**. Renderer screen-bounds intersection is separate from the physics-raycast count.

Clearances measured from actual scene bounds:

| Clearance | Actual |
|---|---:|
| East Corridor width | 2.0000 m |
| Open Office east doorway | 1.2000 m |
| Reception west doorway | 1.2000 m |
| Main Exit doorway | 2.0000 m |
| Exterior landing width | 2.0000 m |
| centralLobby | 2.4000 m |
| deskWest | 1.2000 m |
| deskEast | 1.2000 m |
| chairRear | 1.2000 m |
| chairDesk | 0.2000 m |
| sofaCoffee | 1.2000 m |
| coffeeWest | 1.2500 m |
| coffeeEast | 1.2500 m |

Measured Reception clear width/depth/height: 6 / 8 / 3 m. Header underside approximately 2.2 m. Small floating-point deviations are below the stated tolerance.

## Actual capsule routes

Capsule height 1.8 m, foot offset 0.01 m; tested radii 0.3 m and nominal 0.5999 m; longitudinal sample spacing at most 0.05 m. Nominal exact-width doorway contacts use the established tolerance convention. Player-owned colliders were excluded. The migrated door collider was excluded from open-passage query results without disabling it or changing its state; separate closed-door tests verified blocking.

| Route | Radius | Samples | Unexpected blockers |
|---|---:|---:|---:|
| openOfficeEast | 0.3 | 226 | 0 |
| openOfficeEast | 0.5999 | 226 | 0 |
| eastNorth | 0.3 | 211 | 0 |
| eastNorth | 0.5999 | 211 | 0 |
| northEast | 0.3 | 160 | 0 |
| northEast | 0.5999 | 160 | 0 |
| receptionEntry | 0.3 | 133 | 0 |
| receptionEntry | 0.5999 | 133 | 0 |
| deskWest | 0.3 | 110 | 0 |
| deskWest | 0.5999 | 110 | 0 |
| deskEast | 0.3 | 111 | 0 |
| deskEast | 0.5999 | 111 | 0 |
| waitingWest | 0.3 | 80 | 0 |
| waitingWest | 0.5999 | 80 | 0 |
| waitingEast | 0.3 | 80 | 0 |
| waitingEast | 0.5999 | 80 | 0 |
| exitLanding | 0.3 | 58 | 0 |
| exitLanding | 0.5999 | 58 | 0 |
| landingTurn | 0.3 | 25 | 0 |
| landingTurn | 0.5999 | 25 | 0 |
| eastEndpoint | 0.3 | 87 | 0 |
| eastEndpoint | 0.5999 | 87 | 0 |
| meetingConnection | 0.3 | 184 | 0 |
| meetingConnection | 0.5999 | 184 | 0 |
| serverConnection | 0.3 | 330 | 0 |
| serverConnection | 0.5999 | 330 | 0 |
| managerApproach | 0.3 | 52 | 0 |
| managerApproach | 0.5999 | 52 | 0 |
| uLoop | 0.3 | 1080 | 0 |
| uLoop | 0.5999 | 1080 | 0 |
| uLoopReverse | 0.3 | 1080 | 0 |
| uLoopReverse | 0.5999 | 1080 | 0 |

Routes included Open Office east entry, East/North junction in both directions, Reception entry, both side/angled rear-desk approaches around northern plants, chair/computer standing position, both waiting approaches, sofa/armchair access, landing approach/turning, endpoint approach, Meeting/Server connections, Manager approach, and the complete U-shaped loop in both directions. No door was unlocked or left disabled for verification.

These are static Edit Mode physics queries, not actual runtime CharacterController traversal. They do not prove skin-width behaviour, visual comfort, gameplay, lighting quality or performance.

## Persistent identities, serialized references and protected records

All **621 existing GameObject identities and 1,888 existing component identities** remain. Zero deletions/replacements. Exactly **82 GameObjects and 246 components** added; final **703 / 2,134**, 11 roots.

| Added component type | Count |
|---|---:|
| Transform | 82 |
| MeshFilter | 57 |
| MeshRenderer | 57 |
| BoxCollider | 42 |
| Light | 4 |
| UniversalAdditionalLightData | 4 |

Approved category additions: 21 structural primitives/84 components; 44 furniture/detail objects/137 components; 13 organisational objects/13 components; 4 lights/12 components.

Eleven existing objects directly affected. Ten existing Transform configurations changed; the renamed Landing parent retained its local identity transform and followed the migrated safety parent. Three direct reparentings: ExitDoor, safety parent and east barrier/infill. Seven existing GameObjects renamed. Existing material-reference change is limited to the approved infill MeshRenderer. Necessary parent child-list additions/removals were audited separately; removed child-list entries are not deleted objects or missing gameplay references.

A complete saved Unity YAML record comparison against HEAD found **328 added records (82 GameObjects + 246 components)**, no removed records and only approved existing-record changes: names, ten transform configurations, relevant parent child lists and infill material assignment. The larger textual diff includes record relocation/order changes; no protected existing component values changed.

All required references below retained their original persistent targets:

| # | Component.property | Original target GlobalObjectId | Result |
|---|---|---|---|
| 01 | LockedDoorInteractable.playerInventory | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-999779531-0` | Preserved |
| 02 | LockedDoorInteractable.requiredItem | `GlobalObjectId_V1-3-d25ccc24ae4d66c4cb3f34b1d01c2ee5-11400000-0` | Preserved |
| 03 | LockedDoorInteractable.doorRenderer | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-796729122-0` | Preserved |
| 04 | LockedDoorInteractable.blockingCollider | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-796729123-0` | Preserved |
| 05 | LockedDoorInteractable.feedbackUI | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-1194622718-0` | Preserved |
| 06 | PlayerLook.playerCamera | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-927444271-0` | Preserved |
| 07 | PlayerInteraction.playerCamera | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-927444274-0` | Preserved |
| 08 | PlayerInteraction.interactionPrompt | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-836028728-0` | Preserved |
| 09 | InteractionFeedbackUI.messageText | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-1194622719-0` | Preserved |
| 10 | ItemPickup.itemData | `GlobalObjectId_V1-3-d25ccc24ae4d66c4cb3f34b1d01c2ee5-11400000-0` | Preserved |
| 11 | ItemPickup.playerInventory | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-999779531-0` | Preserved |
| 12 | CollectibleOutlineTarget.targetRenderer | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-178637637-0` | Preserved |
| 13 | InventoryUI.inventoryPanel | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-1088257824-0` | Preserved |
| 14 | InventoryUI.playerMovement | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-999779528-0` | Preserved |
| 15 | InventoryUI.playerLook | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-999779529-0` | Preserved |
| 16 | InventoryUI.playerInteraction | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-999779530-0` | Preserved |
| 17 | InventoryUI.playerInventory | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-999779531-0` | Preserved |
| 18 | InventoryUI.slotPrefab | `GlobalObjectId_V1-1-cc640961982ed5c479775c90b57d1f95-924675817005557791-0` | Preserved |
| 19 | InventoryUI.slotContainer | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-268156954-0` | Preserved |
| 20 | InventoryUI.inventoryFullMessage | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-264352649-0` | Preserved |
| 21 | ItemInspectionController.inventory | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-999779531-0` | Preserved |
| 22 | ItemInspectionController.hotbar | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-36281192-0` | Preserved |
| 23 | ItemInspectionController.playerMovement | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-999779528-0` | Preserved |
| 24 | ItemInspectionController.playerLook | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-999779529-0` | Preserved |
| 25 | ItemInspectionController.playerInteraction | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-999779530-0` | Preserved |
| 26 | ItemInspectionController.interactionCanvas | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-760525233-0` | Preserved |
| 27 | ItemInspectionController.inspectionPanel | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-1807190261-0` | Preserved |
| 28 | ItemInspectionController.modelViewport | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-675606083-0` | Preserved |
| 29 | ItemInspectionController.dragViewport | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-1807190262-0` | Preserved |
| 30 | ItemInspectionController.itemName | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-1993416461-0` | Preserved |
| 31 | ItemInspectionController.inspectionCamera | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-907644719-0` | Preserved |
| 32 | ItemInspectionController.modelPivot | `GlobalObjectId_V1-2-47f26b27b6ff8a5418116961709f053d-1487709860-0` | Preserved |

Player spawn (0,0,-4), orientation and CharacterController settings preserved: radius 0.3, height 1.8, centre (0,0.9,0), skin width 0.08. PlayerCamera local height 1.4, near clip 0.05, FOV 60 preserved. AccessCardObject (3,0.755,1.75) and TestDocument (-3.15,0.85,-1.75) unchanged. All completed-room layouts, existing lights, inventory/hotbar/inspection/interaction configuration, collectible outline/SSAO configuration and materials remain intact.

All 237 protected file hashes matched after construction. No URPProjectSettings or other project-settings diff appeared; no cleanup/restoration was performed. Previous development logs unchanged.

## Save, Console and repository audit

OfficeScene saved via Unity MCP. Saved snapshot: isDirty=false, 703 GameObjects/2,134 components/11 roots. Main Exit locked with renderer/collider enabled. Manager temporary door active. Editor idle in Edit Mode, no compilation/domain reload pending. No project C# source was changed or compilation explicitly triggered.

Console inspection without clearing: **0 errors, 1 existing MCP warning**: WebSocket unexpected receive error, WebSocket is not initialised. Connection remained usable. Known Git global-ignore warning persists for C:\\Users\\hleab/.config/git/ignore; no repair attempted.

Intentional file scope:
- Modified Assets/Scenes/OfficeScene.unity.
- Added docs/development-logs/reception-main-exit-blockout.md.

No staging, commits, pushes, branches, PRs or issue updates.

## Known limitations and deferred work

- Manual Play Mode QA is pending; no fresh runtime gameplay passes recorded.
- Door rejection/unlocking/card preservation is supported by unchanged code and references only until manually exercised at the new location.
- Static capsules are not a CharacterController simulation. Exact-width nominal passages need manual traversal.
- Temporary single solid exit represents the future double-glass-door footprint; no door animation, reader, escape completion or final exterior.
- Reception computer/logo/plants remain non-interactive placeholders.
- Lighting appearance, cross-room selection under URP's four-light limit and performance require manual evaluation; no formal profiling.
- Known lighting leakage/shadow artefacts remain deferred. No lighting optimisation was attempted.
- In-memory helper diagnostics and bounds checks do not replace runtime QA or independent review.

## Original pre-QA manual checklist (historical)

At implementation handoff, all cases below were **Not Run**. This original checklist is retained as planning history. The supplied 41-case user-performed QA results are recorded in the finalisation section below; additional checks without matching evidence remain unverified.

1. Enter East Corridor through Open Office's east doorway without interaction.
2. Traverse that doorway repeatedly forwards, backwards and diagonally without snagging.
3. Traverse the East/North junction in both directions.
4. Walk the complete U-shaped circulation loop in both directions.
5. Confirm Meeting, Server and Manager approaches remain unchanged; Manager temporary door remains closed.
6. Confirm the new East Corridor south barrier and retained North east barrier prevent escape.
7. Enter Reception through its open west doorway.
8. Verify room scale, furniture appearance, floor/ceiling seams and absence of visible gaps/floating parts.
9. Walk straight through the central lobby towards Main Exit.
10. Access the reception desk front and both side passages.
11. Follow angled approaches around both north plants to the chair and computer.
12. Reach the rear standing position and view the monitor naturally.
13. Access both armchairs, sofa and coffee table through the waiting-area passages.
14. Confirm sofa/table alignment, seating orientation and comfortable circulation.
15. Confirm Main Exit initially blocks passage.
16. Press E with no item selected: door stays locked and feedback says Requires an access card.
17. Press E with the Access Card owned but not selected: door stays locked.
18. Press E with an incorrect selected item: door stays locked (requires an available different inventory item).
19. Select Access Card and press E on Main Exit: door disappears, collider stops blocking and Door unlocked appears.
20. Verify card preservation, selected slot/highlight and repeated-interaction safety.
21. Walk onto the exterior landing and turn normally.
22. Confirm its side/end barriers prevent falling or escaping.
23. Confirm original southern doorway is fully closed and obsolete landing geometry is absent.
24. Verify Access Card/TestDocument pickup, full-inventory handling, hotbar wheel selection and selection persistence.
25. Verify F inspection, viewport drag, Esc close, movement/look/E restoration and feedback dismissal.
26. Verify collectible outlines remain occluded by opaque walls and absent on inspection models.
27. Evaluate provisional Reception/East Corridor lighting and transitions; record deferred artefacts without assuming they are fixed.
28. Rotate the camera near walls/furniture and observe clipping.
29. Inspect runtime Console for new errors/warnings without clearing away evidence.
30. Report subjective performance separately from any formal profiling.

Await user manual QA results before finalisation.

## Implementation post-save audit (historical)

This section records the implementation handoff before the subsequent user-performed manual QA and finalisation results below.

Final live state reconfirmed: OfficeScene active and isDirty=false; 703 GameObjects, 2,134 components, 11 roots; 20 world point lights; Main Exit locked with renderer/collider enabled; Manager temporary door active; Editor idle in Edit Mode with no compilation or domain reload pending. Console remains zero errors and one unchanged MCP WebSocket warning.

All 237 protected hashes still match. Git status contains exactly the modified OfficeScene and this new development log; URPProjectSettings has no diff. Branch/HEAD/upstream are unchanged. No Git writes performed.

The MCP asset watcher reports external_changes_dirty=true after the scene save, while is_updating=false and is_refresh_in_progress=false. This watcher flag is distinct from the saved scene's isDirty=false. No refresh or compilation was forced to clear it; no unexpected file changes were found. Manual runtime verification remains pending.

## Finalisation and user-performed manual QA — 4 December 2026

The user completed Unity Play Mode QA and supplied the following individual results. **These runtime tests were performed by the user, not Codex or a QA subagent.** AI-assisted Edit Mode verification above remains separate evidence. No additional observations, layout adjustments or implementation changes were requested.

### A — Visual Layout

| Test ID | User-performed Play Mode test | Result |
|---|---|---|
| A01 | Reception overall size and proportions | PASS |
| A02 | Reception desk, chair and computer placement | PASS |
| A03 | Sofa, coffee table and armchair arrangement | PASS |
| A04 | Main Exit dimensions and placement | PASS |
| A05 | Plant and Company Logo Placeholder placement | PASS |

### B — Corridor & Navigation

| Test ID | User-performed Play Mode test | Result |
|---|---|---|
| B01 | Bidirectional traversal through the Open Office eastern doorway | PASS |
| B02 | East Corridor connection to North Corridor | PASS |
| B03 | Bidirectional traversal through the Reception western entrance | PASS |
| B04 | Clockwise U-shaped circulation route | PASS |
| B05 | Counterclockwise U-shaped circulation route | PASS |
| B06 | Manager's Office entrance remains unaffected | PASS |
| B07 | East Corridor southern barrier prevents leaving the level | PASS |

### C — Reception Furniture & Collision

| Test ID | User-performed Play Mode test | Result |
|---|---|---|
| C01 | Reception desk left-side access | PASS |
| C02 | Reception desk right-side access | PASS |
| C03 | Rear desk and computer access | PASS |
| C04 | Safe departure from behind the reception desk | PASS |
| C05 | Waiting-area access from both sides | PASS |
| C06 | Sofa-to-coffee-table passage | PASS |
| C07 | Furniture collision without noticeable clipping or trapping | PASS |

### D — Main Exit Interaction

| Test ID | User-performed Play Mode test | Result |
|---|---|---|
| D01 | Main Exit initially locked and physically blocking | PASS |
| D02 | Interaction without a selected item rejects unlocking | PASS |
| D03 | Selected TestDocument rejects unlocking | PASS |
| D04 | Access Card present but not selected rejects unlocking | PASS |
| D05 | Selected Access Card successfully unlocks Main Exit | PASS |
| D06 | Incorrect and successful interaction feedback messages | PASS |
| D07 | Access Card remains in the Hotbar after unlocking | PASS |
| D08 | Player can traverse the unlocked Main Exit | PASS |

### E — Structural Safety

| Test ID | User-performed Play Mode test | Result |
|---|---|---|
| E01 | Original Open Office southern doorway fully enclosed | PASS |
| E02 | Original southern doorway physically blocks traversal | PASS |
| E03 | Continuous floor between Main Exit and exterior landing | PASS |
| E04 | Exterior landing side barriers prevent falling | PASS |
| E05 | Exterior landing end barrier prevents leaving the level | PASS |

### F — Existing Gameplay

| Test ID | User-performed Play Mode test | Result |
|---|---|---|
| F01 | Access Card and TestDocument pickup | PASS |
| F02 | Hotbar display and mouse-wheel selection | PASS |
| F03 | Entering 3D Inspection using F | PASS |
| F04 | Item rotation using mouse dragging | PASS |
| F05 | Exiting Inspection using Esc restores normal controls | PASS |
| F06 | Collectible Outline correctly occluded by walls | PASS |

### G — Runtime & Visual Issues

| Test ID | User-performed Play Mode test | Result |
|---|---|---|
| G01 | No noticeable camera clipping at walls and corners | PASS |
| G02 | No new runtime Console errors | PASS |
| G03 | No new abnormal runtime warnings | PASS |

### Manual QA summary and acceptance

- Test date: **4 December 2026**.
- Method: **User-performed Unity Play Mode QA**.
- Total tests: **41**.
- Passed: **41**.
- Failed: **0**.
- Not Run: **0**.
- Pass rate: **100%**.
- Additional observations: **None**.
- User acceptance: **Reception & Main Exit accepted without further layout adjustments**.

The 41 supplied test cases are the scope of this completed QA round. The earlier 30-item proposed checklist remains historical planning evidence, not an additional set of reported passes. Checks without supplied evidence (for example full-inventory handling or formal performance profiling) are not inferred to have passed.

### Final read-only scene and preservation verification

Codex performed final read-only verification after the user exited Play Mode; Codex did not enter Play Mode or modify/save Unity state during finalisation.

- OfficeScene active and saved, **isDirty=false**.
- Editor idle in Edit Mode; no compilation or domain reload pending.
- Main Exit restored to **IsUnlocked=false**, original renderer enabled, original collider enabled.
- Manager's Office temporary door active.
- **703 GameObjects, 2,134 components, 11 scene roots**.
- **20 world point lights**.
- Full scene snapshot comparison against the implementation's saved post-construction baseline: **zero record differences and zero added records**. Persistent identities, hierarchy, transforms, serialized component values and direct reference targets match.
- All **32 required gameplay-reference targets** assigned and unchanged.
- Player, camera, collectible objects, completed-room layouts, lighting and gameplay configurations unchanged.
- No temporary runtime changes were found persisted in the saved scene. No corrective scene changes were needed or made.
- All **237 protected file hashes** still match the implementation baseline, including scripts, materials, packages, project settings and previous development logs.

### Console and MCP asset watcher

Current Console read-only query returned **0 errors and 0 warnings**, without clearing the Console. The previously recorded MCP WebSocket transport warning is no longer present in the current query; historical warning evidence above is retained. No current gameplay or compilation error was observed.

The MCP watcher still reports **external_changes_dirty=true**, with its last-seen timestamp unchanged from the implementation post-save audit. It also reports **is_updating=false**, **is_refresh_in_progress=false**, **is_compiling=false** and **is_domain_reload_pending=false**. OfficeScene independently reports isDirty=false.

No active import/refresh or unexpected pending file modification was identified by these checks. The watcher flag remains set; its internal clearing behaviour has not been established. No global asset refresh, project-setting change or attempt to clear the flag was performed.

### Final changed-file audit

- Branch remains **feature/office-level-blockout**.
- HEAD remains **7a491c18e793a39d40ea8b5c66d00bad314cf927**.
- Expected file scope only:
  - Modified: **Assets/Scenes/OfficeScene.unity** (existing implementation; not changed during finalisation).
  - Added/untracked: **docs/development-logs/reception-main-exit-blockout.md** (updated during this finalisation).
- No unexpected files, unintended assets, gameplay-script changes, URP/project-settings changes or previous-log changes detected.
- Known Git global-ignore permission warning persists for **C:\\Users\\hleab/.config/git/ignore**. No Git configuration or permissions were modified.
- No staging, commit, push or other Git write operation performed.

### Remaining limitations and deferred development

Manual acceptance applies to the current greybox and existing gameplay. It does not implement or verify:

- Final glass door assets and materials.
- Access Card Reader functionality.
- Escape Completion.
- Computer and keypad puzzles.
- Randomization System.
- Previously deferred lighting leakage and shadow artefacts.
- Formal lighting optimisation or performance profiling.
- Standalone Windows build verification.

No overall-level review or subsequent feature development was begun. The Reception & Main Exit changes are **ready for Commit & Push subject to separate explicit user approval**. This task stops at documentation and read-only final verification.


