# Manager's Office and North Corridor extension greybox

- Implementation date: **4 December 2026**, Europe/Dublin.
- Branch: `feature/office-level-blockout`.
- Baseline HEAD: `182c52fd1e948d6e80b84ec7c62bceafd215bc06`.
- Status: **Manager's Office greybox layout accepted by the user after final qualitative visual inspection on 4 December 2026.** Both desktop depths are 1.0 m and sofa/table alignment is complete. Unconfirmed functional/manual test cases remain explicitly unverified; visual acceptance is not a full gameplay QA pass. All earlier implementation evidence and feedback below are preserved as history.
- Scope: primitive greybox room, furniture/computer placeholders, extended North Corridor, temporary non-interactive door and three additional point lights. No keypad, computer puzzle, randomisation, new materials or final art.

## Purpose and approved decisions

Add a Manager's Office immediately east of Meeting Room, reached through an eastward North Corridor extension. Preserve existing room interiors, gameplay and navigation loop.

The user approved all five technical decisions before implementation: revised furniture positions; the 0.8 m secondary lounge passage; repurposing/renaming/reparenting three existing structural objects; shortening/relocating EastEndBarrier; and the default-closed Inspector-toggle temporary door with three additional lights.

Original furniture proposals were non-overlapping but had 0.45 m behind the manager chair, 0.30 m between chair and desk, 0.50 m between desk and visitors, and only 0.60 m north of the desk. The approved revision creates a 1.4 m eastern route, 1.2 m northern/western access and 1.2 m bookshelf/coffee clearance. The lounge passage remains explicitly accepted at 0.8 m; it is not a nominal 1.2 m route.

The final southeast doorway is centred at (9.2,1.1,7.3), clear 1.2 x 2.2 m, X [8.6,9.8], with 0.4 m between its eastern edge and the interior east wall. Reserve south-wall space west of the doorway, approximately X [8.0,8.5], Y [1.0,1.8], for a future keypad. No keypad object or functionality was added.

## Baseline and safeguards

- Read AGENTS.md; branch and full HEAD matched; Git working tree was clean.
- Live Unity MCP confirmed saved OfficeScene, idle Edit Mode, no pending compilation/domain reload, 11 roots and baseline Console **0 errors / 0 warnings**.
- Captured **541 existing GameObjects, 1,642 components and 14,006 snapshot records**, including persistent GlobalObjectIds, hierarchy/parents, local/component values, world transforms and direct serialized reference targets.
- All **32 required gameplay references** were assigned.
- Captured SHA-256 hashes of **237 files** across Assets, ProjectSettings, Packages and docs.
- Actual mesh and collider bounds matched the planning baseline, including the shared Meeting Room east wall and corrected corridor endpoints. Existing room positions and interior dimensions were unchanged.
- Player at (0,0,-4), CharacterController radius 0.3, height 1.8, centre (0,0.9,0), skin width 0.08; PlayerCamera local (0,1.4,0), near 0.05, FOV 60.
- Session recovery interrupted the first attempted baseline capture. The agent rechecked state and recaptured before construction; no construction action was repeated.
- The known Git global-ignore permission warning was reported and not repaired. No GitHub Issue/GDD changes or Git writes were performed.

## Room and corridor construction

Manager root: `OfficeEnvironment/ManagersOffice`, position **(7.2,0,10.4)**, identity rotation and unit scale. All table positions below are world-space primitive centres, not local coordinates under that root.

Clear Manager interior: X **[4.2,10.2]**, Y **[0,3]**, Z **[7.4,13.4]**, dimensions **6 x 6 x 3 m**, area **36 m2**. Structural thickness remains 0.2 m.

The existing MeetingRoom/Structure/Walls/East remains the single shared western partition with its original identity, components, geometry and owner. No duplicate wall was created.

| Object | Role | World centre | Dimensions X/Y/Z |
|---|---|---|---|
| `ManagersOffice/Structure/Floor` | New | (7.3, -0.1, 10.5) | (6.2, 0.2, 6.2) |
| `ManagersOffice/Structure/Ceiling` | New | (7.3, 3.1, 10.5) | (6.2, 0.2, 6.2) |
| `ManagersOffice/Structure/Walls/North` | New | (7.3, 1.5, 13.5) | (6.2, 3, 0.2) |
| `ManagersOffice/Structure/Walls/East` | New | (10.3, 1.5, 10.4) | (0.2, 3, 6) |
| `ManagersOffice/Structure/Walls/South/EastSegment` | New | (10.1, 1.5, 7.3) | (0.6, 3, 0.2) |
| `ManagersOffice/Structure/Walls/South/Header` | New | (9.2, 2.6, 7.3) | (1.2, 0.8, 0.2) |
| `Corridors/NorthCorridor/Structure/SouthWall_Extension` | New | (8.3, 1.5, 5.1) | (4.2, 3, 0.2) |
| `Corridors/NorthCorridor/Structure/SouthPerimeterFloor` | New | (8.3, -0.1, 5.1) | (4.2, 0.2, 0.2) |
| `Corridors/NorthCorridor/Structure/SouthPerimeterCeiling` | New | (8.3, 3.1, 5.1) | (4.2, 0.2, 0.2) |
| `ManagersOffice/DoorPlaceholders/TEMP_ManagerDoorPlaceholder` | New | (9.2, 1.09, 7.3) | (1.18, 2.18, 0.08) |
| `Corridors/NorthCorridor/Structure/Floor` | Modified existing | (2, -0.1, 6.2) | (16.4, 0.2, 2) |
| `Corridors/NorthCorridor/Structure/Ceiling` | Modified existing | (2, 3.1, 6.2) | (16.4, 0.2, 2) |
| `ManagersOffice/Structure/Walls/South/WestSegment` | Repurposed existing | (6.4, 1.5, 7.3) | (4.4, 3, 0.2) |
| `ManagersOffice/Structure/SouthThresholdFloor` | Repurposed existing | (7.3, -0.1, 7.3) | (6.2, 0.2, 0.2) |
| `ManagersOffice/Structure/SouthThresholdCeiling` | Repurposed existing | (7.3, 3.1, 7.3) | (6.2, 0.2, 0.2) |
| `Corridors/TEMP_CorridorSafety/EastEndBarrier` | Modified existing | (10.3, 1.5, 6.2) | (0.2, 3, 2) |
| `Corridors/TEMP_CorridorSafety/EastBarrierPerimeterFloor` | Modified existing | (10.3, -0.1, 6.2) | (0.2, 0.2, 2) |
| `Corridors/TEMP_CorridorSafety/EastBarrierPerimeterCeiling` | Modified existing | (10.3, 3.1, 6.2) | (0.2, 0.2, 2) |

All structural rotations are zero; all structural BoxColliders are enabled and non-trigger. Floors finish at Y=0, ceilings have underside Y=3.

The main room floor/ceiling spans X [4.2,10.4], Z [7.4,13.6]. Repurposed threshold slabs supply Z [7.2,7.4]. The existing Meeting Room slabs already support the shared wall; no duplicate western strip is required.

The new south corridor enclosure spans X [6.2,10.4], Z [5.0,5.2], joining Open Office's east exterior at one end and the relocated endpoint at the other. The relocated barrier uses Z [5.2,7.2], deliberately shortened from the earlier 2.2 m span: retaining that span would overlap the Manager south-wall eastern segment. Its support strips use the same shortened Z span. The Manager threshold slabs cover the northern junction instead.

Final North Corridor clear X [-6.2,10.2], Z [5.2,7.2], length **16.4 m**, width **2 m**, height **3 m**. The increase is **4.2 m**. Eastern exterior X=10.4 aligns with the Manager east wall.

Clear corridor area:
- North: 16.4 x 2 = 32.8 m2.
- Existing West: 10.2 x 2 = 20.4 m2.
- Existing northwest corner: 2 x 2 = 4 m2.
- Total: **57.2 m2**, excluding doorway passages.

West Corridor, northwest corner, SouthEndBarrier, Open Office east barrier, existing ExitDoor and southern landing remain unchanged.

## Furniture, orientations and collision

Positions below are world-space **bottom-centres**; dimensions are complete world-space envelopes. No furniture-root scaling distorts the construction.

| Furniture root | Bottom-centre | World dimensions | Yaw |
|---|---|---|---:|
| ExecutiveDesk | (7.1, 0, 11) | (0.9, 0.75, 2.4) | 90 |
| ManagersChair | (6.2, 0, 11) | (0.7, 1.2, 0.7) | 90 |
| VisitorChair_01 | (8.5, 0, 11.9) | (0.6, 1, 0.6) | 270 |
| VisitorChair_02 | (8.5, 0, 10.6) | (0.6, 1, 0.6) | 270 |
| StorageCabinets | (4.425, 0, 12) | (0.45, 1.2, 2.2) | 90 |
| Bookshelf | (4.4, 0, 9.2) | (0.4, 2, 1.6) | 90 |
| TwoSeatSofa | (6.15, 0, 7.85) | (2.2, 0.9, 0.9) | 0 |
| CoffeeTable | (6.4, 0, 9.4) | (1.2, 0.45, 0.6) | 0 |

- Executive desk: long axis Z, tabletop and four solid legs.
- Manager chair: east-facing; visitors west-facing. Each uses base, support, seat and back, each with individual solid-part collision.
- Storage: two adjacent primitive cabinets inside the combined envelope, fronts east.
- Bookshelf: back, two sides, bottom, top and two intermediate shelves; one parent envelope BoxCollider, no visual-child colliders.
- Sofa: seat body, back and two arms, facing north; one parent envelope BoxCollider, no visual-child colliders.
- Coffee table: long axis X, tabletop and four solid legs.
- No drawers, seating mechanics or furniture interactions.

Measured separations:
- Visitor-chair backs to east wall: **1.4 m**.
- Desk/upper visitor chair to north wall: **1.2 m**.
- Storage fronts to manager-chair back: **1.2 m**.
- Bookshelf to coffee-table west edge: **1.2 m**.
- Sofa front to coffee-table south edge: **0.8 m**.
- Chair-to-desk gap 0.1 m and desk-to-visitor gap 0.65 m are not relied upon as primary routes.

## Computer placeholders and future accessibility

| Element | Bottom-centre | World envelope |
|---|---|---|
| Monitor assembly | (7.2,0.75,11.0) | (0.08,0.4,0.6) |
| Keyboard | (6.9,0.75,11.0) | (0.15,0.03,0.45) |
| Mouse | (6.9,0.75,10.6) | (0.12,0.04,0.08) |

Monitor has base, support and screen; its forward direction is west. Computer details share ComputerEquipment.mat and contain no Colliders or gameplay scripts. All footprints lie on the desktop and their minimum Y matches desktop top Y=0.75.

Future standing location: approximately (6,0,12), camera origin (6,1.4,12). Proposed screen target (7.2,1.02,11) is approximately **1.61 m** away, within the existing 3 m interaction distance. Static ray checks found no blocking collider before the target, and the renderer bounds intersect the screen ray. These checks do not implement interaction; a future approved feature must add the necessary target collider and interaction behaviour.

## Temporary door

`OfficeEnvironment/ManagersOffice/DoorPlaceholders/TEMP_ManagerDoorPlaceholder` is active by default, dimensions (1.18,2.18,0.08), one enabled BoxCollider and no MonoBehaviour/gameplay component.

During Edit Mode navigation verification the entire GameObject was disabled inside a try/finally block, then restored active. Its closed state was verified before the scene was saved.

Manual testing instructions:
1. Enter Play Mode yourself.
2. Select the complete TEMP_ManagerDoorPlaceholder GameObject and disable its active checkbox to enter/test the office.
3. Re-enable it to restore the intended closed-door state.
4. Exit Play Mode; confirm the saved Edit Mode scene still has it active.

Disabling only its renderer would leave collision active. No keypad, Access Card unlocking, IInteractable or real door behaviour is attached.

## Hierarchy and identity reuse

New organisational parents:
- `OfficeEnvironment/ManagersOffice`
- `OfficeEnvironment/ManagersOffice/Structure`
- `OfficeEnvironment/ManagersOffice/Structure/Walls`
- `OfficeEnvironment/ManagersOffice/Structure/Walls/South`
- `OfficeEnvironment/ManagersOffice/Furniture`
- `OfficeEnvironment/ManagersOffice/Furniture/ExecutiveWorkspace`
- `OfficeEnvironment/ManagersOffice/Lighting`
- `OfficeEnvironment/ManagersOffice/DoorPlaceholders`
- `OfficeEnvironment/ManagersOffice/Furniture/ExecutiveWorkspace/ExecutiveDesk`
- `OfficeEnvironment/ManagersOffice/Furniture/ExecutiveWorkspace/ManagersChair`
- `OfficeEnvironment/ManagersOffice/Furniture/ExecutiveWorkspace/VisitorChair_01`
- `OfficeEnvironment/ManagersOffice/Furniture/ExecutiveWorkspace/VisitorChair_02`
- `OfficeEnvironment/ManagersOffice/Furniture/StorageCabinets`
- `OfficeEnvironment/ManagersOffice/Furniture/Bookshelf`
- `OfficeEnvironment/ManagersOffice/Furniture/TwoSeatSofa`
- `OfficeEnvironment/ManagersOffice/Furniture/CoffeeTable`
- `OfficeEnvironment/ManagersOffice/Furniture/ExecutiveWorkspace/ComputerPlaceholder`
- `OfficeEnvironment/ManagersOffice/Furniture/ExecutiveWorkspace/ComputerPlaceholder/Monitor`

New structural/furniture mesh children follow the tables and descriptive names above. Three pre-existing objects were renamed/reparented while retaining their persistent identities:
- NorthWall_East -> ManagersOffice/Structure/Walls/South/WestSegment.
- NorthEastPerimeterFloor -> ManagersOffice/Structure/SouthThresholdFloor.
- NorthEastPerimeterCeiling -> ManagersOffice/Structure/SouthThresholdCeiling.

Other five affected existing objects retain names and parents: North Floor/Ceiling, EastEndBarrier, EastBarrierPerimeterFloor/Ceiling. No existing object or component was deleted.

Actual additions: **71 GameObjects**, comprising 18 organisational parents, 50 mesh primitives and three lights. The 50 meshes comprise ten structural/temporary-door primitives and 40 furniture/computer primitives.

Added components: **71 Transforms, 50 MeshFilters, 50 MeshRenderers, 36 BoxColliders, three Lights and three UniversalAdditionalLightData = 213 components**. Final counts: **612 GameObjects / 1,855 components / 11 scene roots**.

## Lighting, materials and deferred issues

| Added point light | World position | Range |
|---|---|---:|
| Manager TEMP_InteriorLight_01 | (5.7,2.7,10.4) | 5 |
| Manager TEMP_InteriorLight_02 | (8.7,2.7,10.4) | 5 |
| North Corridor TEMP_PointLight_03 | (8.3,2.7,6.2) | 4.3 |

All are white, intensity 2, realtime, shadows disabled, culling mask -257 excluding InspectionModel layer 8, with URP additional-light-data components.

Reused existing Floor.mat, Wall.mat, Ceiling.mat, Furniture.mat, ComputerEquipment.mat and TemporaryBarrier.mat under Assets/Materials/OpenOffice. No new or edited material, shader, prefab, package, light setting or rendering asset.

Existing light configurations, Directional Light bias/normal bias/shadow settings, SSAO and collectible outline configuration remain unchanged. Previously documented lighting issues remain **deferred to Lighting & Atmosphere**. Sixteen room/corridor point lights now exist against the unchanged four-additional-lights-per-object pipeline limit. Coverage, selection changes, leakage and subjective brightness require manual observation; no optimisation or lighting-resolution claim was made.

## Actual Edit Mode verification

Verification ran through live Unity MCP against the constructed scene after Physics.SyncTransforms. Planning calculations are not being presented as executed runtime tests.

### Bounds, structural integrity and configuration

**26,994 geometry/configuration checks passed**, zero failures. Included subsets (do not add them again to the check total):
- Exact mesh positions, rotations, envelopes and materials for all 50 new meshes and eight modified existing meshes.
- Collider alignment/settings for solid parts and absence of colliders on visual-only computer/shelf/sofa children.
- All eight furniture root envelopes, bottom-centres, orientations, containment and 28 pairwise envelope separations.
- Actual 6 x 6 m interior, 3 m height, southeast doorway width/height/east margin, corridor length/area and east exterior alignment.
- **2,346 pair comparisons across 69 structural BoxColliders**, zero unintended positive-volume overlaps.
- **14,076 same-facing coplanar surface checks**, zero duplicated positive-area exposed faces.
- **10,098 Physics.ComputePenetration checks** involving affected/new colliders and existing geometry/furniture, zero penetration beyond tolerance.
- **13 full-footprint floor/ceiling contact checks** for relevant affected/new walls and barriers.

Dimensional/penetration tolerance 0.0001 m; area/contact comparisons 0.0002. Opposite-facing intentional face contacts are accepted; same-facing positive-area duplicates are rejected.

A separate **21-check configuration suite passed** for all three new lights, computer tabletop containment/resting height, absent computer interactions/colliders, west-facing screen and active noninteractive door. No new gameplay behaviours were found.

### Static navigation and support

**16,191 OverlapCapsule queries passed** over **8,183 sampled visits on 16 routes**, including repeated vertices/returns. Actual radius 0.3 was used at all visits; nominal radius 0.5999 was additionally used at 8,008 primary-route visits. The 175 secondary lounge visits used actual radius only, as approved.

Capsule height 1.8 m, bottom clearance 0.01 m, straight sampling interval <=0.025 m. Nominal radius uses the established 0.0001 m radial allowance at exact-width doorways. Own-player collider, InspectionModel layer and triggers are excluded.

| Route | Sample visits | Radius/es | Failures |
|---|---:|---|---:|
| ExtendedNorthCorridor | 669 | 0.3 and 0.5999 | 0 |
| WestCorridor | 421 | 0.3 and 0.5999 | 0 |
| ExistingLoopForward | 1076 | 0.3 and 0.5999 | 0 |
| ExistingLoopReverse | 1076 | 0.3 and 0.5999 | 0 |
| OfficeToManager | 738 | 0.3 and 0.5999 | 0 |
| MeetingToManager | 544 | 0.3 and 0.5999 | 0 |
| ServerToManager | 1083 | 0.3 and 0.5999 | 0 |
| ManagerNorthDesk | 97 | 0.3 and 0.5999 | 0 |
| ManagerComputerAndChair | 175 | 0.3 and 0.5999 | 0 |
| ManagerStorageBookshelf | 181 | 0.3 and 0.5999 | 0 |
| VisitorChairApproach_11.9 | 137 | 0.3 and 0.5999 | 0 |
| VisitorChairApproach_10.6 | 86 | 0.3 and 0.5999 | 0 |
| SofaAndCoffeeSecondary | 175 | 0.3 only - secondary route | 0 |
| MeetingRoomLoop | 831 | 0.3 and 0.5999 | 0 |
| ServerWestAisle | 497 | 0.3 and 0.5999 | 0 |
| ServerEastAisle | 397 | 0.3 and 0.5999 | 0 |

Every visit passed a floor-support and ceiling ray: **8,183 + 8,183**.
Additional coverage: **1,720 floor-grid + 1,720 ceiling-grid rays**, at 0.2 m spacing, plus **1,332 horizontal enclosure rays** at Y=0.05,1.4,2.95. All passed.

Total physics raycast queries: **21,139** (21,138 navigation/support/enclosure queries plus one computer sightline query). The computer renderer Bounds.IntersectRay test is separate from physics raycasts.

**Four closed-state capsule casts** using actual/nominal radii hit the expected temporary door or EastEndBarrier first. Door active=true afterwards and at save.

Static samples establish checked clearance, support and collision only. They do not prove dynamic CharacterController movement, diagonal sliding, camera comfort, rendered illumination or runtime performance.

## Preservation and saved-scene audit

Post-save comparison covered all **14,006 original baseline records**. Zero missing identities and zero unexpected differences. All **541 original GameObjects and 1,642 original components** remain. All **32 required gameplay references** target the original objects/assets.

Only the eight approved existing Transforms changed their geometry. Three associated GameObjects changed name/parent; necessary hierarchy child-list records changed. Other existing parents, local/world transforms, serialized component values, direct references and asset links remain intact.

Player/camera, item positions, pickup, inventory/Hotbar, inspection, interaction/feedback, collectibles/outline, ExitDoor and safety landing are unchanged. Existing room layouts and lights remain unchanged.

Saved YAML: **2,192 blocks before / 2,476 after**, **284 additions**, zero removals. Exactly **14 existing blocks** changed: eight affected geometry Transforms, three parent child-list Transforms and three renamed GameObjects. All other existing scene records are unchanged.

Protected hash audit after scene save found only OfficeScene modified among the 237 captured files. Earlier development logs and all protected scripts, materials, prefabs, settings, packages and rendering assets remain unchanged. No URP default serialization field recurrence was observed.

## Editor, Console and scope

OfficeScene saved successfully with TEMP_ManagerDoorPlaceholder active, isDirty=false and 11 roots. Editor reports idle Edit Mode, not compiling and no pending domain reload. No project C# changes or forced compilation were performed; in-memory verification C# executed successfully. Baseline and initial saved-scene Console checkpoints reported **0 errors / 0 warnings**, without clearing the Console. A later automatic compile/domain reload completed; the final checkpoint reports **0 errors / 1 warning**, an MCP WebSocket-not-initialised transport warning. Subsequent MCP queries succeeded.

The resource's external-file-change flag was true immediately after saving, while asset updating=false and readiness=true; it is not an unsaved-scene flag. It cleared after the automatic refresh/reload. No refresh or unrelated settings changes were forced.

Existing Git global-ignore permission warning persists; no fix attempted. No subagents, Play Mode, active gameplay tests, Git writes, GDD/Issue updates or Reception/Main Exit development occurred.

Final git diff --check reports four Unity-generated trailing-space lines in empty m_Name fields. They were left as serialized by Unity rather than rewriting unrelated scene formatting.

Intentional file scope:
- Modified Assets/Scenes/OfficeScene.unity.
- Added docs/development-logs/managers-office-blockout.md.

This log and scene are the only intended changes. Previous logs remain historical records.

## AI assistance

Codex inspected the live scene and repository, captured identity/configuration/hash baselines, constructed the approved primitive scene with Unity MCP, reused existing structural objects/materials, executed live bounds and physics checks, compared saved identities/references/YAML and documented results. Routine primitive assembly details followed the approved conventions; no approved dimensions or gameplay scope were changed.

## Pending user-performed manual Play Mode QA

All cases are **Not Run by Codex**. No manual result or performance measurement is invented.

1. Assess Manager's Office dimensions, furniture scale/orientations and overall executive/lounge arrangement.
2. Confirm the temporary door starts closed and blocks movement without offering interaction.
3. Disable the entire temporary door GameObject; traverse its threshold forward, backward and diagonally.
4. Walk from Open Office and both existing rooms through the extended North Corridor.
5. Check the eastern primary route, north passage and western workspace access.
6. Approach the desk, manager chair, both visitor chairs, storage and bookshelf.
7. Test the accepted narrower sofa/coffee-table route, including sideways movement and turning.
8. Check the computer screen is visible/reachable from the proposed standing position; no E interaction is expected.
9. Check furniture collision, wall/camera clipping, floor/ceiling seams and absence of floating/intersecting geometry.
10. Confirm EastEndBarrier closes the extension; test forward/diagonal approaches and fall/escape prevention.
11. Recheck the existing loop in both directions, Meeting Room circulation, Server Room aisles and remaining barriers.
12. Re-enable the temporary door and confirm it blocks again; ensure Edit Mode returns to the saved active state.
13. Observe office/extension lighting and transitions; record issues for Lighting & Atmosphere rather than treating them as resolved.
14. Test pickup, Hotbar scrolling/selection, inspection/rotation/Esc/input restoration and outline occlusion.
15. Test Access Card unlocking, feedback, item preservation and southern landing access.
16. Inspect runtime Console errors/warnings and subjective smoothness. Formal profiling is separate.

At this initial implementation handoff, user manual QA was pending. Subsequent qualitative inspection feedback and the approved layout revision are recorded below.


## Layout revision - 4 December 2026

### Initial user inspection and approval history

The user performed an initial manual Play Mode inspection and reported four qualitative layout concerns: coffee table too close to the desk; desk too narrow; visitor chairs not symmetrically aligned with the desk; and insufficient Z-axis space. This is **qualitative feedback only**, not a completed QA checklist. No individual test outcomes, passed checklist, numerical test totals or runtime performance measurements were supplied or inferred.

The user approved expanding northward to 6 x 8 x 3 m, preserving the room root and southern entrance/corridor, the independent western extension/support strips, widened and northward workspace, northeast plant, and moving the two existing office lights north by 1 m. The final approval additionally moved StorageCabinets to bottom-centre (4.425,0,13), directly behind the manager chair.

Original 6 x 6 implementation, construction records and Edit Mode verification above are preserved as historical evidence. This section records the revised current configuration.

### Fresh baseline and cabinet feasibility

Branch remains feature/office-level-blockout at HEAD 182c52fd1e948d6e80b84ec7c62bceafd215bc06. Expected existing uncommitted OfficeScene and this log were preserved. Read AGENTS.md; Unity MCP confirmed active saved OfficeScene, idle Edit Mode and no pending compilation/domain reload. Console baseline: 0 errors / 0 warnings.

Captured 612 existing GameObjects, 1,855 components, 15,800 identity/hierarchy/component/world/reference records and protected hashes for 238 project/document files. Live snapshot matched the completed implementation with no unexpected differences; all 32 required gameplay references were assigned.

Before modifying the scene, recalculated the cabinet revision against the approved furniture envelopes and routes: desk/chair/cabinet centre Z=13; cabinet-to-chair gap 1.2 m; cabinet-to-north-wall gap 1.3 m. All 3,116 mathematical route sample visits remained clear on the final proposed paths. The cabinet stays against the western wall and does not obstruct northern or western access or the computer position. These were mathematical prechecks, not runtime tests.

### Revised structure

Room root remains **(7.2,0,10.4)** with unchanged rotation and scale. Interior X [4.2,10.2], Y [0,3], Z [7.4,15.4]: **6 x 8 x 3 m**, clear floor area **48 m2**. All changes expand north only.

World-space primitive centres and dimensions:
| Object under ManagersOffice | Centre | Dimensions X/Y/Z | Role |
|---|---|---|---|
| Structure/Floor | (7.3, -0.1, 11.5) | (6.2, 0.2, 8.2) | Modified existing |
| Structure/Ceiling | (7.3, 3.1, 11.5) | (6.2, 0.2, 8.2) | Modified existing |
| Structure/Walls/East | (10.3, 1.5, 11.4) | (0.2, 3, 8) | Modified existing |
| Structure/Walls/North | (7.2, 1.5, 15.5) | (6.4, 3, 0.2) | Modified existing |
| Structure/Walls/WestExtension | (4.1, 1.5, 14.5) | (0.2, 3, 1.8) | New |
| Structure/WestExtensionFloor | (4.1, -0.1, 14.6) | (0.2, 0.2, 2) | New |
| Structure/WestExtensionCeiling | (4.1, 3.1, 14.6) | (0.2, 0.2, 2) | New |

WestExtension starts at Z=13.6, not 13.4. The untouched Meeting Room north wall already fills Z [13.4,13.6], X [4.0,4.2], bridging the existing east-wall end. The new 1.8 m wall fills Z [13.6,15.4]. It has Wall.mat and one enabled non-trigger BoxCollider.

North wall now spans X [4.0,10.4], forming a full-face corner with WestExtension. The new floor/ceiling strips span X [4.0,4.2], Z [13.6,15.6], supporting the extension and new northwest corner without overlapping the existing Meeting Room slabs. Main floor/ceiling spans X [4.2,10.4], Z [7.4,15.6].

Meeting Room east/north walls and slabs remain unchanged. No corridor, room entrance, temporary door, southern thresholds or reserved keypad location was modified.

### Revised furniture and computer

All positions below are world-space bottom-centres. All existing orientations, materials and component construction are preserved.
| Furniture | Bottom-centre | Complete dimensions X/Y/Z |
|---|---|---|
| ExecutiveDesk | (7.25, 0, 13) | (1.2, 0.75, 2.4) |
| ManagersChair | (6.2, 0, 13) | (0.7, 1.2, 0.7) |
| VisitorChair_01 | (8.5, 0, 13.65) | (0.6, 1, 0.6) |
| VisitorChair_02 | (8.5, 0, 12.35) | (0.6, 1, 0.6) |
| StorageCabinets | (4.425, 0, 13) | (0.45, 1.2, 2.2) |
| Bookshelf | (4.4, 0, 9.2) | (0.4, 2, 1.6) |
| TwoSeatSofa | (6.15, 0, 7.85) | (2.2, 0.9, 0.9) |
| CoffeeTable | (6.4, 0, 9.4) | (1.2, 0.45, 0.6) |
| PlantPlaceholder | (9.95, 0, 15.15) | (0.5, 1.5, 0.5) |

The desk's west edge remains X=6.65; widening extends it east to X=7.85. Root scale remains one. Desktop local short dimension changed 0.9 -> 1.2 m; four existing legs moved outward from local Z approximately +/-0.35 to +/-0.5 while preserving their size and long-axis offsets. No desk part was replaced.

Manager chair and desk share centre Z=13. Visitors share X=8.5 and have centre Z=13 +/-0.65. Their dimensions/orientations are unchanged.

StorageCabinets now centre Z=13, aligned behind ManagersChair, with unchanged dimensions (0.45,1.2,2.2), east-facing construction and material. Bounds X [4.2,4.65], Z [11.9,14.1]. Sofa, coffee table and bookshelf retain their complete original transforms/configuration.

Computer bottom-centres: Monitor (7.5,0.75,13); Keyboard (7.1,0.75,13); Mouse (7.1,0.75,12.6). Dimensions and orientations unchanged; monitor faces west. All fit/rest on the enlarged desktop, without colliders or gameplay scripts.

Future computer standing position is (6,0,14), camera (6,1.4,14), screen target (7.5,1.02,13), approximately 1.84 m away. Live static checks confirmed distance within 3 m, unoccluded collider sightline and intersection with the screen renderer bounds. No computer functionality was implemented.

### Measured clearance results

- Desk-to-coffee-table separation: **0.10 -> 2.10 m**.
- Cabinet-to-manager-chair: **1.20 m**, maintained after cabinet relocation.
- Cabinet-to-north-wall: **1.30 m**.
- Eastern primary lane: **1.40 m**.
- Northern desk passage: **1.20 m**.
- Bookshelf-to-coffee-table: **1.20 m**.
- Sofa-to-coffee-table: **0.80 m**, unchanged accepted secondary route.
- Visitor symmetry: equal +/-0.65 m offsets from desk centre Z=13, identical X=8.5.
- Chair-to-desk gap remains 0.10 m and desk-to-visitors is now 0.35 m; neither is used as a walking route.

### Plant and provisional lights

PlantPlaceholder is one cube under Furniture, world centre (9.95,0.75,15.15), dimensions (0.5,1.5,0.5), one BoxCollider, no MonoBehaviour, and existing ServerStatusGreen.mat. Its footprint X [9.7,10.2], Z [14.9,15.4] touches north/east walls without penetration. It is decorative; no route behind it is intended.

The primary eastern route turns west before the plant through approximately (9.5,14.2) -> (9.25,14.425) -> (8.95,14.8). Static actual/nominal capsule samples passed this turn.

Both existing Manager light Z positions moved **10.4 -> 11.4**, retaining X 5.7/8.7 and Y 2.7. Every Light and URP light-data component field remains unchanged: range 5, intensity 2, white, realtime, shadows disabled, InspectionModel layer excluded. No new lights or rendering changes.

This is provisional coverage, not optimisation or resolution of deferred issues. Extreme floor corners remain slightly outside the theoretical range (approximately 5.05 m from a light with range 5); rendered appearance remains manual QA and Lighting & Atmosphere work.

### Actual fresh Edit Mode verification

Verification ran against constructed live Unity geometry through Unity MCP, after synchronising collider transforms. No Play Mode was entered.

**27,434 geometry/configuration checks passed**, zero failures. Included subsets (not extra totals):
- All revised/new structural mesh and collider centres/dimensions, room bounds, unchanged room root, furniture bounds and containment.
- 36 pairwise furniture-envelope checks: zero overlaps.
- Cabinet centreline/wall contact/access clearances, visitor symmetry, lounge preservation and plant contacts.
- **2,556 pair comparisons across 72 structural BoxColliders**, zero unintended positive-volume structural overlaps.
- **15,336 same-facing coplanar checks**, zero duplicated positive-area surfaces.
- **9,420 Physics.ComputePenetration checks** involving Manager room colliders and surrounding scene geometry/furniture, no penetration beyond tolerance.
- **11 floor/ceiling full-footprint contact checks**, all passed.

A separate **17-check configuration suite passed** for desktop computer containment/resting heights/non-interactivity, monitor orientation, two moved light positions/settings, plant components/material and active temporary door.

Actual measured floating-point results include room depth 7.99999952 m, cabinet gap 1.19999981 m, north passage 1.19999886 m and lounge gap 0.799999237 m. These satisfy intended dimensions using 0.0001 m tolerance. No design change was made to compensate for floating-point representation. Ray-height/area tolerances are 0.0002.

Static navigation:
- **17,163 OverlapCapsule queries passed** at **8,669 sample visits across 18 routes**.
- Actual player radius 0.3 at every visit; nominal radius 0.5999 additionally at 8,494 primary-route visits. Height 1.8 m, bottom clearance 0.01 m, straight spacing <=0.025 m. Nominal allowance is 0.0001 m radially at exact-width doorways.
- The 175 secondary lounge visits used actual radius only, as approved.
- Routes covered room connections, existing loop both directions, north plant turn, cabinet/workspace approach, both visitor chairs, computer position, bookshelf, lounge, existing Meeting Room circulation and Server Room aisles.
- **8,669 support + 8,669 ceiling rays**, **2,020 floor-grid + 2,020 ceiling-grid rays**, and **1,452 enclosure rays** all passed.
- Total physics ray queries: **22,831**, including one computer occlusion query. The separate screen Bounds.IntersectRay check is not a physics ray.
- **Four capsule casts** confirmed the active temporary Manager door and existing corridor endpoint barrier block traversal.

The temporary door was disabled only inside the approved verification try/finally scope, then restored active before saving. Static queries do not prove dynamic CharacterController behaviour, subjective comfort, lighting quality or runtime performance.

### Object scope and preservation

Added exactly **four primitive GameObjects and 16 components**: four Transforms, MeshFilters, MeshRenderers and BoxColliders. New objects: WestExtension, WestExtensionFloor, WestExtensionCeiling and PlantPlaceholder.

Changed exactly **19 existing Transform configurations**: four structural; desk root/top/four legs; three chair roots; storage root; three computer transforms; two light transforms. Existing parent child lists gained the four new children. No renaming, reparenting, deletion, replacement or new gameplay component occurred.

Final counts: **616 GameObjects / 1,871 components / 11 scene roots**.

Post-save comparison of all **15,800 baseline records** found no missing identities and no unexpected differences, allowing only approved transforms and their inherited world changes. All existing GameObject names/parents/component sets and direct-reference targets remain intact. All **32 required gameplay references** match their original targets.

Existing room root, Open Office, Meeting Room, Server Room, all corridor sections, southern entrance/door/keypad reservation, lounge/bookcase transforms, player/camera, gameplay/inspection/outline settings and all Light component values remain protected.

Compared with committed HEAD, saved YAML has 2,496 blocks versus 2,192, reflecting the preserved initial implementation plus this revision. No original block was removed. Original HEAD changes remain the initial implementation's eleven Transform and three renamed GameObject blocks; no additional unrelated committed scene block changed. Revision preservation was separately checked against the uncommitted initial-implementation snapshot.

Protected hashes for 238 files found only OfficeScene changed during scene work; updating this log is the only additional intentional edit. No script, prefab, material, package, project setting, URP asset or earlier development log changed. No known URP serialization recurrence was observed.

### Save, Console and workflow

OfficeScene saved with temporary door active and isDirty=false. Unity is idle in Edit Mode, not compiling and without pending domain reload. No project C# changes or forced compile/test run was performed. Console checkpoint: **0 errors / 0 warnings**, without clearing it.

The external-file-change flag was true immediately after saving while assets were not updating and readiness was true; it is not an unsaved-scene flag. A subsequent automatic compile/domain reload completed and cleared the flag. The final Console checkpoint reports **0 errors / 1 warning**, an MCP WebSocket-not-initialised transport warning; subsequent live queries succeeded. The final Editor is idle, not compiling and has no pending domain reload, with OfficeScene saved and not dirty. Console was never cleared.

AI assistance included read-only cabinet recalculation, preservation capture, Unity MCP in-place edits, live geometry/reference/physics verification, file-scope audit and this documentation. No subagents, Git writes, GDD/Issue updates or Reception/Main Exit work. The existing Git global-ignore permission warning remains unrepaired.

### Revised manual QA - pending

No initial or revised manual QA checklist is marked passed. The initial inspection remains qualitative feedback only.

1. Assess expanded room scale and separation between executive workspace and lounge.
2. Disable the entire temporary door in Play Mode and test forward/backward/diagonal entry; restore it afterwards.
3. Walk the eastern lane and early turn around the northeast plant into the north passage.
4. Walk behind the manager chair along the cabinet fronts; test both ends and confirm comfortable access.
5. Check the desk/chair/cabinet centreline, visitor symmetry and desk width/proportions.
6. Approach both visitor chairs, storage and bookshelf.
7. Test the future computer standing position and screen visibility; no interaction is expected.
8. Test the unchanged 0.8 m lounge passage and sofa/coffee access.
9. Check desk legs/furniture collision, camera clipping and new wall/floor/ceiling junctions.
10. Confirm plant collision and enclosure/fall prevention.
11. Recheck existing room/corridor loop, endpoints, barriers, ExitDoor and landing.
12. Smoke-test pickup, Hotbar, inspection/rotation/exit/input restoration, outlines, Access Card unlocking and feedback.
13. Observe provisional lighting and record issues for Lighting & Atmosphere; do not assume earlier issues resolved.
14. Inspect runtime Console and subjective smoothness. Formal profiling is separate.

At this second-revision handoff, user manual Play Mode results were pending. The subsequent qualitative inspection and approved third furniture revision are recorded below.


## Third furniture revision - 4 December 2026

### Qualitative inspection feedback and approval

The user performed a second manual Play Mode inspection and requested: a larger coffee table, exchange of the tall bookshelf and low cabinets, and an L-shaped executive desk with the computer on its return. This is **qualitative furniture feedback requiring revision**, not a passed second-round manual QA checklist. No individual test results or completed counts were supplied or invented.

The user approved the full 1.2 m return, southern primary workspace access, the adjusted coffee-table position, storage exchange, support geometry and south-facing computer. The 0.85 m northern private-workspace gap is explicitly non-primary, and the 0.15 m return/chair gap is intentionally not a walking route. Earlier implementations, mathematical planning and Edit Mode evidence above remain historical records.

### Pre-change baseline

Read AGENTS.md; branch feature/office-level-blockout and HEAD 182c52fd1e948d6e80b84ec7c62bceafd215bc06 matched. Existing uncommitted changes remained limited to OfficeScene and this log. Scene saved/idle Edit Mode, no pending compilation or domain reload; temporary Manager door active. Baseline Console: 0 errors / 0 warnings.

Captured **616 GameObjects, 1,871 components, 15,932 identity/hierarchy/component/world/reference records**, 32 required gameplay references and protected hashes for 238 files. Comparison with the completed second revision found no unexpected difference. Actual mesh/collider furniture and desk-part bounds were inspected during planning; all protected dimensions and configurations remained unchanged before implementation.

### Coffee table enlargement

Existing CoffeeTable root bottom-centre moved **(6.4,0,9.4) -> (6.65,0,9.5)**. Complete dimensions changed **(1.2,0.45,0.6) -> (1.6,0.45,0.8)**. Orientation, height, materials and existing identities remain unchanged.

Resized the existing tabletop to (1.6,0.1,0.8), retaining its centre height 0.4. Four existing legs retain (0.08,0.35,0.08) dimensions and centre Y=0.175; local corner offsets changed from X +/-0.5, Z +/-0.2 to X +/-0.7, Z +/-0.3. No part was replaced.

Measured clearances:
- Sofa to coffee: **0.8 m**.
- Relocated storage cabinets to coffee: **1.2 m**.
- Coffee to main desk: **1.9 m**.
- Coffee to east interior wall: **2.75 m**.

The east/north shift prevents the enlarged table reducing sofa clearance to 0.7 m or the storage passage to 0.95 m. Sofa remains completely unchanged.

### Bookshelf and storage exchange

- Bookshelf bottom-centre **(4.4,0,13)**; unchanged dimensions (0.4,2,1.6), east-facing.
- StorageCabinets bottom-centre **(4.425,0,9.2)**; unchanged dimensions (0.45,1.2,2.2), east-facing.

Both retain original X coordinates appropriate to their different depths and touch the west interior plane X=4.2. All children, materials, component properties, collider construction, orientation, scale and persistent identities remain unchanged.

The bookshelf aligns with manager chair and main desk at Z=13. Bookshelf-to-chair western lane is **1.25 m**. The storage units are accessible using southern primary circulation; no route behind the sofa or through the narrow furniture-end gap is required.

### L-shaped executive desk

Existing ExecutiveDesk root and all five original main-desk mesh/collider components are retained unchanged. Main bottom-centre (7.25,0,13), dimensions (1.2,0.75,2.4), footprint X [6.65,7.85], Z [11.8,14.2].

Added the following world-space geometry:

| New object | World centre | Dimensions X/Y/Z |
|---|---|---|
| ReturnDesk parent | (6.05,0,13.85) | Empty parent, unit scale, world rotation zero |
| ReturnDesk/Desktop | (6.05,0.70,13.85) | (1.2,0.1,0.7) |
| ReturnDesk/Leg_OuterSouth | (5.55,0.325,13.6) | (0.1,0.65,0.1) |
| ReturnDesk/Leg_OuterNorth | (5.55,0.325,14.1) | (0.1,0.65,0.1) |
| ReturnDesk/Leg_JunctionSouth | (6.55,0.325,13.6) | (0.1,0.65,0.1) |

Return footprint X [5.45,6.65], Z [13.5,14.2]. Combined envelope **(2.4,0.75,2.4)**; occupied L-shaped footprint **3.72 m2**. The tabletop face junction is X=6.65; both tops finish at Y=0.75 with 0.1 m thickness. Three new legs meet the return underside at Y=0.65 and rest at Y=0. Existing main northern-western support remains, without adding a redundant adjacent return support there.

Hierarchy:
```text
ExecutiveDesk
  Desktop                         existing
  Existing four legs              existing
  ReturnDesk                      new empty Transform
    Desktop
    Leg_OuterSouth
    Leg_OuterNorth
    Leg_JunctionSouth
```

Four new solid primitives share the existing main tabletop mesh/material references. Each has one enabled non-trigger BoxCollider. Neither ExecutiveDesk nor ReturnDesk has a root collider. There are nine individual desk colliders total: five main plus four return. The unoccupied L corner is not filled by a rectangular collider; the existing chair intentionally occupies part of the working area.

All three chair positions, dimensions and orientations are unchanged. Visitors remain at Z=13 +/-0.65 and identical X=8.5.

### Computer on the return

Existing computer hierarchy and physical mesh scales remain unchanged; no reparenting or new collider/interaction script.

| Element | World bottom-centre | World yaw | Rotated world envelope |
|---|---|---:|---|
| Monitor | (5.85,0.75,14.0) | 180 | (0.6,0.4,0.08) |
| Keyboard | (5.85,0.75,13.67) | 180 | (0.45,0.03,0.15) |
| Mouse | (6.25,0.75,13.67) | 90 | (0.08,0.04,0.12) |

Keyboard/mouse Transform centres are Y=0.765/0.77 respectively; the table uses requested bottom-centres. The screen faces south toward the working area. All equipment rests on Y=0.75, lies within the return and has non-overlapping envelopes. Monitor/keyboard longitudinal separation is approximately 0.215 m; keyboard/mouse lateral separation approximately 0.135 m.

Standing position **(5.225,0,12.9)**, camera **(5.225,1.4,12.9)**, target **(5.85,1.02,14)**: distance approximately **1.32 m**, within the existing 3 m interaction distance. Actual collider sightline query found no obstruction before the target, and a renderer-bounds ray intersected the screen. Screen-facing direction passed. This is future access evidence, not implemented Computer Puzzle functionality.

### Navigation trade-off and measured routes

| Clearance | Measured intended value |
|---|---:|
| Eastern primary lane | 1.40 m |
| Northern cross-room passage | 1.20 m |
| Southern crossover, coffee to main desk | 1.90 m |
| Bookshelf to chair western lane | 1.25 m |
| Storage to coffee passage | 1.20 m |
| Sofa/coffee secondary passage | 0.80 m |
| Northern private-workspace gap | 0.85 m, approved non-primary |
| Return to chair northern edge | 0.15 m, intentionally non-walking |

Primary entry/exit is eastern lane -> southern crossover near Z=10.85 -> western lane near X=5.225 -> chair/bookshelf/computer approach. The north cross-room passage remains clear, but the private workspace's north gap is not claimed to accommodate the nominal envelope. Actual-player checks were used for that optional gap and the lounge; both actual and nominal envelopes were used for required primary routes.

### Fresh actual Edit Mode verification

Executed against constructed meshes/colliders through Unity MCP after Physics.SyncTransforms. No Play Mode or dynamic CharacterController movement.

**4,626 geometry/configuration checks passed**, zero failures. Included subsets (not extra totals):
- **36 desk-part pair checks**, no positive-volume penetration.
- **216 desk same-facing coplanar checks**, no duplicated positive-area surfaces.
- **45 furniture-envelope pair checks**, treating the L as two occupied rectangles rather than one filled envelope; no furniture overlaps.
- **4,267 Physics.ComputePenetration checks** between affected desk/table/storage colliders and the scene; no penetration beyond 0.0001 m.
- **11 support checks** across four original main legs, three return legs and four coffee legs; all meet their appropriate tabletop underside and floor.
- Exact new mesh/collider geometry, material sharing, empty-parent/collider configuration, tabletop seam/height/thickness and a clearance query proving the L void is not covered by a desk collider.
- Table dimensions/position, storage wall contacts, measured clearances, visitor symmetry, computer containment/separation and south-facing monitor.

Tolerance is 0.0001 m for dimensions, penetration and face contact. Actual measured values include sofa gap 0.8000002, storage gap 1.19999981, coffee/main gap 1.89999962, western lane 1.24999952 and north private gap 0.8499994 m. These represent intended dimensions within floating-point tolerance.

Static navigation:
- **18,095 OverlapCapsule queries passed** over **9,173 sample visits on 20 routes**, including repeated vertices/returns.
- Actual radius 0.3 at every visit; nominal radius 0.5999 additionally at 8,922 primary visits. Height 1.8 m, bottom clearance 0.01 m, straight sampling <=0.025 m.
- Secondary lounge/private-north visits total 251 and use actual radius only. Approved narrow gaps were not incorrectly classified as primary failures.
- **9,173 support + 9,173 ceiling rays**, **2,020 floor-grid + 2,020 ceiling-grid rays**, and **1,452 enclosure rays** passed.
- Total physics ray queries: **23,839**, including one computer occlusion query. Screen Bounds.IntersectRay and distance checks are separate.
- **Four capsule casts** confirmed the active temporary Manager door and existing endpoint barrier block movement.
- Door was disabled only inside the approved verification try/finally scope, restored active and saved active.

| Route | Sample visits | Envelope | Failures |
|---|---:|---|---:|
| ExtendedNorthCorridor | 669 | actual + nominal | 0 |
| WestCorridor | 421 | actual + nominal | 0 |
| ExistingLoopForward | 1076 | actual + nominal | 0 |
| ExistingLoopReverse | 1076 | actual + nominal | 0 |
| OfficeToManager | 738 | actual + nominal | 0 |
| MeetingToManager | 544 | actual + nominal | 0 |
| ServerToManager | 1083 | actual + nominal | 0 |
| MeetingRoomLoop | 831 | actual + nominal | 0 |
| ServerWestAisle | 497 | actual + nominal | 0 |
| ServerEastAisle | 397 | actual + nominal | 0 |
| Furniture3_DoorEastLane | 296 | actual + nominal | 0 |
| Furniture3_PlantTurnNorthPassage | 203 | actual + nominal | 0 |
| Furniture3_SouthernWorkspaceEntry | 255 | actual + nominal | 0 |
| Furniture3_SouthernWorkspaceExit | 255 | actual + nominal | 0 |
| Furniture3_MainDeskSouthApproach | 188 | actual + nominal | 0 |
| Furniture3_StorageFront | 68 | actual + nominal | 0 |
| Furniture3_BookshelfFrontComputerPosition | 65 | actual + nominal | 0 |
| Furniture3_Visitors | 260 | actual + nominal | 0 |
| Furniture3_LoungeSecondary | 173 | actual only, approved secondary | 0 |
| Furniture3_NorthPrivateSecondary | 78 | actual only, approved secondary | 0 |

These checks establish sampled static geometry/clearance, not runtime comfort, camera usability, lighting quality, complete gameplay regression or performance profiling.

### Identity, configuration and saved-file preservation

Captured baseline had 616 GameObjects / 1,871 components. Final scene is exactly **621 GameObjects / 1,888 components / 11 roots**.

Additions: **five GameObjects and 17 components**: one empty parent and four primitives; five Transforms, four MeshFilters, four MeshRenderers, four BoxColliders.

Existing changes: **eleven Transform configurations** (coffee root/top/four legs, bookshelf root, storage root, monitor, keyboard, mouse) and the necessary ExecutiveDesk child-list addition. No existing object/component was deleted, replaced, renamed or reparented.

Comparison against all **15,932 original snapshot records** found no missing identities and no unexpected differences, allowing only the approved transforms and inherited child world transforms. Every original GameObject parent/name, non-Transform component value, material/mesh reference and original serialized reference remains intact. All **32 required gameplay references** retain their original targets.

Saved YAML: **2,496 -> 2,518 blocks**, exactly 22 additions (five GameObjects + 17 components), zero removals. Exactly twelve approved existing Transform blocks changed: eleven furniture transforms plus the ExecutiveDesk child list. Aggregate hash of every other pre-existing scene block matches exactly. Protected room structure, chairs, sofa, plant, lights, corridors, door, keypad reservation, player/camera and gameplay settings are unchanged.

Protected hashes for 238 files found only OfficeScene changed during scene work. This log is the only additional intentional edit. No script, prefab, material, package, project setting, URP/rendering asset or other development log changed.

### Editor, tooling and scope

OfficeScene saved with temporary door active, isDirty=false, idle Edit Mode, no pending compilation/domain reload. Console checkpoint: **0 errors / 0 warnings**, without clearing. No project C# changes or forced compile/test run.

One in-memory verification query initially failed to compile because a lambda/local variable reused a name under the C# 6 backend. The query was corrected and the complete suite rerun successfully; no project script was edited. The local YAML audit was corrected to exclude newly added blocks from its protected-existing-block hash; a command-length rejection was resolved with a compact ID list. Neither diagnostic issue changed project state or left a verification gap.

The existing Git global-ignore permission warning remains unrepaired. Known Unity-generated empty-name trailing whitespace remains serialized as before. No URP default-field recurrence was observed at the audit.

Final post-refresh checkpoint: the automatic compile/domain reload completed; Unity is idle, not compiling and has no pending reload or asset update. OfficeScene remains saved and not dirty. Console now reports **0 errors / 1 warning**, the MCP WebSocket-not-initialised transport warning; subsequent queries succeeded. Console was not cleared. git diff --check reports five Unity-generated empty-name trailing-space lines in the complete uncommitted scene diff; these were not rewritten.

Only OfficeScene and this existing log are intentionally edited. No subagents, Git writes, GDD/Issue updates, lighting optimisation, puzzles, randomisation or Reception/Main Exit work.

AI assistance covered baseline capture, approved Unity MCP furniture edits and new return assembly, constructed-scene physics/reference audits and documentation.

### Third-round user manual QA - pending

No first/second inspection checklist is retrospectively marked passed. Both earlier inspections remain qualitative feedback; the third round has no invented results or completed counts.

1. Assess enlarged coffee table scale, sofa spacing and lounge circulation.
2. Confirm swapped storage heights/positions, west-wall placement and access to their fronts.
3. Inspect the L-shaped desk seam, top height, legs, support appearance and absence of visible flicker/gaps.
4. Disable the entire temporary door in Play Mode and enter normally.
5. Enter the private workspace from the south and return to the eastern lane.
6. Approach the chair, bookshelf and computer using the western lane; check comfortable turning.
7. Test both visitor approaches and unchanged symmetry.
8. Test the 0.8 m lounge and optional 0.85 m northern private gap as secondary routes; do not expect a primary-width route through the 0.15 m chair gap.
9. View the south-facing screen from the proposed standing position and test camera movement; no computer interaction is expected.
10. Check furniture collision and confirm the L void is not blocked by an invisible rectangular desk collider.
11. Restore the temporary door and confirm it blocks; recheck endpoint safety and the existing room/corridor loop.
12. Smoke-test pickup, Hotbar, inspection/input restoration, outlines, Access Card unlocking, feedback and landing.
13. Inspect runtime Console and note any camera/lighting issues. Lighting remains deferred; formal profiling is separate.

At this third-revision handoff, user manual Play Mode results were pending. The subsequent qualitative inspection and approved depth refinement are recorded below.


## Fourth furniture revision - unified desktop depths - 4 December 2026

### Qualitative feedback and explicit approval

During the third user-performed manual Play Mode inspection, the user identified a visual inconsistency between main and return desktop depths. This is **qualitative feedback requiring refinement**, not a passed third-round checklist or a numerical test report. No individual manual results or completed counts are inferred.

The user approved standardising both perpendicular depths to 1.0 m, the precise tabletop/leg coordinates, moving manager chair and bookshelf 0.30 m south, preserving all computer equipment, and using a revised future standing position. All earlier implementation, planning and Edit Mode verification evidence above remains historical and unmodified.

### Saved third-revision baseline

Read AGENTS.md. Branch feature/office-level-blockout and HEAD 182c52fd1e948d6e80b84ec7c62bceafd215bc06 matched. Existing uncommitted scope remained OfficeScene and this log. Scene saved and idle in Edit Mode, no pending compilation/domain reload, temporary door active.

Captured **621 GameObjects, 1,888 components, 16,073 identity/hierarchy/component/world/reference records**, all **32 assigned gameplay references**, protected hashes for 238 files and saved-scene block hashes. Live mesh/collider inspection and snapshot comparison matched the completed third revision; no discrepancy. Baseline Console: **0 errors / 0 warnings**.

### Unified main and return geometry

Main root remains the same instance and orientation (yaw 90), with unit scale. Bottom-centre changes **(7.25,0,13) -> (7.15,0,13)**. Complete dimensions become **(1.0,0.75,2.4)**, footprint X [6.65,7.65], Z [11.8,14.2]. Western edge is preserved.

ReturnDesk remains the same empty child, with unchanged world orientation and unit scale. Bottom-centre changes **(6.05,0,13.85) -> (6.05,0,13.7)**. Complete dimensions become **(1.2,0.75,1.0)**, footprint X [5.45,6.65], Z [13.2,14.2]. Northern and western edges are preserved.

Both perpendicular depths are **1.0 m**. Combined envelope is **(2.2,0.75,2.4)**; occupied desktop area **3.60 m2**. The tabletops meet at X=6.65 with top Y=0.75 and thickness 0.1 m.

Approved world-space primitive geometry, verified against actual meshes and colliders:
| Part | Centre | Dimensions X/Y/Z |
|---|---|---|
| MainDesktop | (7.15, 0.7, 13) | (1, 0.1, 2.4) |
| MainLeg_WestNorth | (6.75, 0.325, 14.1) | (0.1, 0.65, 0.1) |
| MainLeg_EastNorth | (7.55, 0.325, 14.1) | (0.1, 0.65, 0.1) |
| MainLeg_WestSouth | (6.75, 0.325, 11.9) | (0.1, 0.65, 0.1) |
| MainLeg_EastSouth | (7.55, 0.325, 11.9) | (0.1, 0.65, 0.1) |
| ReturnDesktop | (6.05, 0.7, 13.7) | (1.2, 0.1, 1) |
| ReturnLeg_OuterSouth | (5.55, 0.325, 13.3) | (0.1, 0.65, 0.1) |
| ReturnLeg_OuterNorth | (5.55, 0.325, 14.1) | (0.1, 0.65, 0.1) |
| ReturnLeg_JunctionSouth | (6.55, 0.325, 13.3) | (0.1, 0.65, 0.1) |

The existing GameObject names and identities were retained; table labels describe the corresponding physical parts. Main tabletop local scale becomes (2.4,0.1,1.0) beneath its rotated root; main-leg local short-axis offsets become +/-0.4. Return tabletop local scale becomes (1.2,0.1,1.0); return-leg local Z offsets become -0.4/+0.4/-0.4.

Main root was moved first; ReturnDesk world position was then assigned explicitly to compensate for inherited parent movement. Western main legs and the northern return leg retain their approved world positions despite changed local coordinates. No root scaling or reparenting was used.

All seven existing desk legs retain their dimensions and colliders, rest on Y=0 and meet an appropriate desktop underside at Y=0.65. No support was added, removed or duplicated. Nine individual desk colliders remain; both roots have no collider and the unoccupied L corner is not filled by a rectangular collider.

### Chair and bookshelf

The enlarged return would overlap the old chair envelope by 0.15 m. A 0.15 m shift would only produce contact. The approved **0.30 m southward shift** preserves 0.15 m visual/geometric separation:

- ManagersChair bottom-centre **(6.2,0,12.7)**.
- Bookshelf bottom-centre **(4.4,0,12.7)**.

Both remain aligned at Z=12.7 with unchanged dimensions, orientation, materials, children and collider component values. Bookshelf remains against X=4.2; its southern edge is Z=11.9, giving 1.60 m to low cabinets ending at Z=10.3. The chair's western lane remains 1.25 m.

Visitor chairs remain untouched at (8.5,0,13.65) and (8.5,0,12.35), preserving their +/-0.65 m symmetry around main-desk centre Z=13. The small manager-chair southward offset is intentional.

### Computer unchanged and revised approach

All existing computer local/component values, parents, scales, world positions and rotations remain **identical** to baseline. No compensating computer Transform changes were necessary because the computer hierarchy is outside ExecutiveDesk.

Retained bottom-centres and yaws:
- Monitor (5.85,0.75,14), yaw 180.
- Keyboard (5.85,0.75,13.67), yaw 180.
- Mouse (6.25,0.75,13.67), yaw 90.

Their north-edge-anchored arrangement remains contained and non-overlapping on the enlarged return. Screen faces south. No new computer collider, script, interaction, puzzle or standing-position GameObject.

The verification standing coordinate is **(5.225,0,12.6)**, camera **(5.225,1.4,12.6)**, target **(5.85,1.02,14)**. Actual distance calculation returned **1.57956445 m**, angle **24.057354 degrees**. The target is inside the existing 3 m reach. A live physics ray found no obstruction before the target, and a renderer-bounds ray intersected the screen. The southern primary route reaches the coordinate.

### Clearances and access

| Clearance | Verified intended value |
|---|---:|
| Eastern primary lane | 1.40 m |
| Northern cross-room passage | 1.20 m |
| Southern crossover | 1.90 m |
| Bookshelf to chair western lane | 1.25 m |
| Storage to coffee passage | 1.20 m |
| Sofa to coffee passage | 0.80 m, unchanged secondary |
| Northern private gap | 0.85 m, approved non-primary |
| Return to chair | 0.15 m, intentionally non-walking |
| Bookshelf to low cabinets, along Z | 1.60 m |

Southern entry/exit remains primary. The chair-south approach was shortened to near (6,0,11.7); western access reaches the chair/bookshelf/computer. The new standing position is 0.30 m south of the previous verification coordinate to preserve nominal-envelope clearance to the deeper return.

### Fresh actual Edit Mode verification

Verification ran through Unity MCP against constructed geometry after Physics.SyncTransforms. Planning calculations were not substituted for these checks.

**5,620 geometry/configuration checks passed**, zero failures. Included subsets (not extra totals):
- All nine desk-part world centres and mesh/collider dimensions, equal depths, combined envelope/area, seam, heights, thickness and L void.
- **36 desk-part pair checks**, no positive-volume penetration.
- **216 desk coplanar checks**, no overlapping same-facing positive-area surfaces.
- **45 furniture-envelope pair checks**, using separate main/return footprints, no overlaps.
- **5,229 Physics.ComputePenetration checks** involving affected desk, chair, bookshelf and nearby geometry; no intrusion beyond tolerance.
- **11 support checks**, including seven desk legs and four protected coffee-table legs.
- Chair/bookshelf alignment, wall contact, storage separation, visitor symmetry, computer containment/separation/facing and revised camera distance/angle.

Dimensional/penetration/contact tolerance is 0.0001 m. Intended 1.2 m clearances may serialize as approximately 1.199999 m and are compared within tolerance. Intentional face contacts are accepted; same-facing overlapping faces are rejected.

Static navigation:
- **18,012 OverlapCapsule queries passed** at **9,137 sample visits across 20 routes**, including repeated vertices/returns.
- Actual radius 0.3 used at all visits; nominal radius 0.5999 additionally at 8,875 primary visits. Height 1.8 m, bottom clearance 0.01 m, straight sampling <=0.025 m.
- Secondary lounge/private-north visits total 262 and use actual radius only. Approved narrow gaps were not counted as primary failures.
- **9,137 floor-support + 9,137 ceiling rays**, **2,020 floor-grid + 2,020 ceiling-grid rays**, and **1,452 enclosure rays** passed.
- Total physics ray queries **23,767**, including one computer occlusion ray. Distance, angle and renderer Bounds.IntersectRay checks are separate.
- **Four capsule casts** confirmed the active temporary Manager door and existing endpoint barrier block movement.
- Door disabled only within verification try/finally, restored active before save.

| Route | Sample visits | Envelope | Failures |
|---|---:|---|---:|
| ExtendedNorthCorridor | 669 | actual + nominal | 0 |
| WestCorridor | 421 | actual + nominal | 0 |
| ExistingLoopForward | 1076 | actual + nominal | 0 |
| ExistingLoopReverse | 1076 | actual + nominal | 0 |
| OfficeToManager | 738 | actual + nominal | 0 |
| MeetingToManager | 544 | actual + nominal | 0 |
| ServerToManager | 1083 | actual + nominal | 0 |
| MeetingRoomLoop | 831 | actual + nominal | 0 |
| ServerWestAisle | 497 | actual + nominal | 0 |
| ServerEastAisle | 397 | actual + nominal | 0 |
| Depth4_DoorEastLane | 296 | actual + nominal | 0 |
| Depth4_PlantTurnNorthPassage | 203 | actual + nominal | 0 |
| Depth4_SouthernWorkspaceEntry | 243 | actual + nominal | 0 |
| Depth4_SouthernWorkspaceExit | 243 | actual + nominal | 0 |
| Depth4_MainDeskSouthApproach | 176 | actual + nominal | 0 |
| Depth4_StorageFront | 68 | actual + nominal | 0 |
| Depth4_BookshelfFrontComputerPosition | 54 | actual + nominal | 0 |
| Depth4_Visitors | 260 | actual + nominal | 0 |
| Depth4_LoungeSecondary | 173 | actual only, approved secondary | 0 |
| Depth4_NorthPrivateSecondary | 89 | actual only, approved secondary | 0 |

These are sampled static clearance/support and geometry results, not dynamic CharacterController, runtime gameplay, subjective comfort, lighting or profiling results.

### Exact preservation and file audit

Changed exactly **13 existing Transform configurations**: main root/tabletop/four legs (six); return root/tabletop/three legs (five); chair and bookshelf roots (two). No addition, removal, replacement, rename, reparent or hierarchy child-list change.

Final counts remain **621 GameObjects / 1,888 components / 11 roots**.

Post-save comparison of all **16,073 baseline records** found no missing identities and no unexpected differences, allowing only approved transforms and inherited child world changes. All 32 required gameplay references match original targets. Computer world-record differences: **zero**; its local records and component/reference data also match exactly.

Saved YAML remains **2,518 blocks**, with the identical complete ID-set hash. Exactly 13 approved Transform blocks changed. Aggregate hash of every other scene block is identical, including all collider components, materials/references, structural and lighting records and scene-global settings.

Manager room/root/structure, coffee table, sofa, cabinets, visitors, plant, lights, southern entrance/door/keypad reservation, other rooms/corridors, player/camera and gameplay systems remain protected. No material, script, prefab, package, project setting, URP/rendering asset or other development log changed.

Protected hash audit of 238 files found only OfficeScene changed during scene edits. Updating this existing log is the only additional intentional edit. No new file or asset was created.

### Editor and workflow

OfficeScene saved successfully with temporary door active and isDirty=false. Unity reports idle Edit Mode, not compiling and no pending domain reload. No project C# changes or forced compile/test run. Baseline and immediate post-save Console checkpoints: **0 errors / 0 warnings**, without clearing. The server external-file-change flag was true immediately after saving while assets were not updating and readiness was true; it is not an unsaved-scene flag.

No unexpected discrepancy or unapproved design change. No subagents, Play Mode, Git writes, lighting optimisation, puzzles, randomisation, GDD/Issue updates or Reception/Main Exit work. The known Git global-ignore permission warning remains unrepaired; no known URP default-field recurrence at the audit.

Final post-refresh checkpoint: the automatic compile/domain reload completed; Unity is idle, not compiling and has no pending reload or asset update. OfficeScene remains active, saved and not dirty. Console reports **0 errors / 0 warnings**, without clearing. The complete working tree remains only OfficeScene and this existing untracked log. git diff --check still flags five Unity-generated empty-name trailing-space lines; no unrelated formatting was rewritten.

AI assistance included approved in-place Unity MCP edits, nested-root compensation, live geometry/physics/sightline checks, preservation/hash audits and documentation. No manual result or performance measurement is invented.

### Fourth-round targeted manual QA - pending

The third manual inspection remains qualitative depth-inconsistency feedback, not passed test results. All following runtime tests await the user:

1. Inspect both desktop depths and overall L proportions.
2. Check the seam at X=6.65, matched height/thickness, legs and visual support.
3. Disable the entire temporary door in Play Mode and enter normally.
4. Use southern primary access to approach and leave the manager workspace.
5. Check chair/return separation, bookshelf alignment and access to both storage units.
6. View the unchanged south-facing screen from near (5.225,0,12.6); test natural camera movement. No computer interaction is expected.
7. Test visitor approaches, plant turn, northern passage and the approved secondary gaps.
8. Check furniture collision and confirm no invisible rectangular collider blocks the L corner.
9. Recheck protected lounge, room/corridor navigation and existing endpoint safety.
10. Restore temporary door; smoke-test pickup, Hotbar, inspection/input restoration, outlines, Access Card unlocking and feedback.
11. Inspect runtime Console and report comfort/visual issues. Lighting remains deferred and profiling separate.

Await user manual Play Mode results before further changes or finalisation.


## Minor sofa alignment adjustment - 4 December 2026

The user requested visual alignment of the sofa with the existing coffee table. Moved only TwoSeatSofa's world X by +0.5 m: bottom-centre **(6.15,0,7.85) -> (6.65,0,7.85)**. CoffeeTable remains **(6.65,0,9.5)**.

Targeted live Unity MCP verification confirmed:
- Sofa and coffee-table renderer centres share X=6.65 (alignment error zero).
- Sofa-to-table clearance remains **0.80 m** (measured 0.8000002 m).
- One sofa-local OverlapBox query, inset 0.0001 m to distinguish face contacts, found no nearby furniture/wall penetration.
- Sofa dimensions remain (2.2,0.9,0.9); four children and existing collider values retained.
- Saved-scene block/identity hashes confirm **only the intended sofa Transform changed**; all other scene blocks, including children/materials/colliders and the coffee table, are identical. No additions/removals.
- OfficeScene saved with isDirty=false and temporary Manager door active.

Only OfficeScene and this existing log were edited. No comprehensive scene-wide geometry/navigation/gameplay verification was repeated, no Play Mode/subagents/Git writes, and no new manual QA outcome was inferred. Earlier evidence remains historical.


## Final user visual acceptance and delivery - 4 December 2026

The user completed a final manual visual inspection following the sofa alignment adjustment and confirmed that no further layout issues remain. The Manager's Office greybox layout is **accepted for the current development stage**.

This is **user-reported qualitative visual acceptance**, not automated testing, a Codex-executed Play Mode test, individual checklist passes or a numerical manual QA result. Earlier inspections and all implementation/verification evidence remain preserved. Any functional, navigation, gameplay-regression or other manual checklist case without a supplied individual result remains **unverified**; this acceptance does not retrospectively mark those cases passed.

Accepted final configuration:
- Clear room dimensions **6 x 8 x 3 m**, with existing room/root and structural layout retained.
- Executive workspace with an **L-shaped desk**.
- Both perpendicular desktop depths standardised to **1.0 m**.
- Manager's chair and bookshelf aligned at **Z=12.7**.
- Existing computer equipment retained on the **return desk**, without computer interaction functionality.
- Sofa and coffee table aligned at **X=6.65**.
- Sofa-to-coffee-table clearance preserved at **0.8 m**.
- Temporary door saved **active/closed**, reserved for future keypad integration; no keypad logic implemented.

### Lightweight final state and pre-commit audit

Read AGENTS.md. Live Unity MCP confirmed OfficeScene active, saved with isDirty=false, idle in Edit Mode, temporary Manager door active, no pending compilation or domain reload. Current Console query returned **0 errors / 1 warning**, the known MCP WebSocket-not-initialised transport warning. Console was not cleared. No comprehensive geometry, furniture, navigation, physics or gameplay verification was repeated during finalisation.

Pre-commit working-tree inspection showed only:
- Assets/Scenes/OfficeScene.unity.
- docs/development-logs/managers-office-blockout.md.

No unexpected project settings, URP assets, materials, scripts or other files were modified/untracked at that checkpoint. The known Git global-ignore permission warning remains unrepaired. Previously documented Unity-generated empty-name trailing whitespace remains unchanged.

Lighting issues/optimisation remain deferred to **Lighting & Atmosphere**. Keypad/Computer Puzzle functionality, randomisation, final art and formal performance profiling are outside this greybox delivery. Unconfirmed manual functional cases remain unverified.

The user explicitly authorised staging only these two files, committing with message **Implement Manager's Office greybox and refine furniture layout**, and pushing to the existing feature/office-level-blockout remote branch without force. Commit/push are performed after this audit; actual results and commit hash are reported in the completion response.

No scene layout edit, Play Mode, subagent, new branch, pull request, merge, issue closure, tag/release or Reception/Main Exit work forms part of finalisation.






