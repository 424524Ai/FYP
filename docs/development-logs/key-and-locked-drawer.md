# Key & Locked Drawer System

- Date: 23–24 December 2026, Europe/Dublin.
- Branch: `feature/key-and-locked-drawer`.
- Baseline HEAD: `f038a08290ae19e6585a51917ad95d2b120587aa` (includes Randomization Foundation).
- Issue: [#23 Implement Key & Locked Drawer System](https://github.com/424524Ai/FYP/issues/23).
- Status: all four implementation checkpoints complete; automated verification and scheduled user-performed manual QA passed. Final pre-commit check found OfficeScene dirty; user save and read-only recheck required.

## Approved scope and safeguards

Randomize a retained Drawer Key across four approved dedicated points. The selected canonical key opens one Open Office drawer by a 0.22 m snap translation and reveals one authored inactive Drawer Note. The note is picked up through the existing inventory system; its run-specific last-two-digit clue appears only on its inspection instance. No digits appear on world paper, icon, description or feedback. Full solvability remains NotEvaluated.

Versions: Generator 1, Rules 2, Catalogue 2; scenario KeyAndLockedDrawerDemo. Preserve PCG32 and streams 54/55, all existing rooms, assets and gameplay except the approved inspection extension and pickup guard. No Play Mode, subagents or Git writes are authorized during implementation.

Baseline: clean working tree; OfficeScene saved and idle in Edit Mode; 709 GameObjects, 2,141 components, 11 roots and 32 assigned existing gameplay references. Captured direct persistent reference targets, scene records and SHA-256 hashes for 312 files. Console was clear during the preceding planning inspection; final implementation Console evidence will be recorded separately. Git global-ignore permission warning is known. MCP asset-watcher external_changes_dirty was true at baseline with no import/compile pending; no setting was changed to clear it.

## Checkpoint recovery ledger

| Checkpoint | Status | Completed work / verification | Remaining |
|---|---|---|---|
| 1 — Assets/configuration | Complete | Six saved assets plus metadata; versions/scenario/pool updated; 89/89 Edit Mode tests passed | No checkpoint-1 dependency pending |
| 2 — Inspection/pickup | Complete | Strict validation retained; instance-only text and pickup guard; 104/104 Edit Mode tests passed | Scene bindings pending checkpoint 3 |
| 3 — Scene/drawer | Complete | Scene saved; drawer/key/note/points bound; 115/115 Edit Mode tests passed after fixture correction | Runtime verification remains pending |
| 4 — Verification/documentation | Complete | 121/121 Edit Mode and 13/13 Play Mode tests passed; user-reported manual QA 50/50; final documentation recorded | Resolve final unsaved scene flag before commit |

On recovery, read this ledger, inspect working tree and Unity state, compare persistent bindings, and continue the first incomplete checkpoint. Do not repeat completed construction or silently replace assets. Each completed checkpoint must record actual saved work, test results and outstanding dependencies below. No automatic commit or push.

## Approved geometry and content

Key pivots, identity rotations: Open Office (3.1,0.76,-2.65), Meeting Room (1.1,0.76,9.95), Server Room (-10.35,0.76,-2.8), Reception (11.9,0.46,-1.6). Dedicated IDs follow the approved room/furniture names. Note is fixed inside the drawer and is not a randomized item.

Drawer beneath WorkstationGroup_01/Desk_South: housing centre (-3.2,0.53,-2.62), envelope (0.44,0.24,0.56); front centre (-3.2,0.53,-2.91), dimensions (0.40,0.24,0.02). Movable tray/front translate south 0.22 m once. Paper dimensions (0.26,0.004,0.18), closed centre (-3.2,0.442,-2.72), open centre (-3.2,0.442,-2.94), supported at Y=0.44. The taller approved front closes the raycast gap in the earlier proposal. Proposed note approach (-3.85,0,-3.6).

Inspection base prefabs remain strictly visual-only. Controller-owned 3D TextMeshPro is created after validation, beneath the paper anchor, from validated immutable configuration. Existing font/camera/lights/rendering assets remain unchanged. The presenter supports first/last fragment selection for later reuse without implementing the separate clue puzzle.

## Checkpoint 1 completed

Saved DrawerKey/DrawerNote ItemData assets under Assets/Items, procedural generic PNG icons under Assets/Art/Icons and visual-only inspection prefabs under Assets/Prefabs/Inspection. Key geometry is three lightweight cubes; note geometry is one blank paper cube plus an empty InspectionTextAnchor. Both prefabs contain only Transform/MeshFilter/MeshRenderer components. Descriptions/icons contain no run-specific information. Reused Whiteboard material without editing it.

Changed ConfigurationVersions to 1/2/2 and CurrentScenario=KeyAndLockedDrawerDemo; updated generator/validator references, explicit version fixtures and JSON expectations. Empty ApprovedSeedPool metadata now matches, with zero approved seeds. PCG32, stream numbers and generation algorithm were not edited. Added eight focused two-item catalogue/JSON tests.

Actual verification: compilation completed; **89/89 Edit Mode tests passed, 0 failed, 0 skipped**, 2.3285794 seconds, job aaa35edbfc6b4eeca969b0c6bd86b1f3. This includes the previous 81 cases with current-version expectations. The catalogue simulation supports access_card and drawer_key only; fixed drawer_note is excluded. No Play Mode was entered. Asset creation left OfficeScene clean and unchanged. One MCP WebSocket transport warning was observed after domain reload; no compilation errors.

Checkpoint 2 may now extend inspection/pickup. Scene still has only the original Access Card binding until checkpoint 3; do not describe the completed puzzle as playable yet.

## Checkpoint 2 completed

Added pure InspectionClueText formatting for first/last fragment sources and a small canonical ItemData binding plus controller-owned 3D TextMeshPro presenter. ItemInspectionController validates the base prefab unchanged, requires a ready/validated session only for bound clue items, then populates a unique InspectionTextAnchor before layer assignment and model fitting. Uses the existing static LiberationSans SDF font and shared font material without modification. Invalid configuration/missing anchor destroys or avoids the incomplete preview before input ownership changes. The model hierarchy owns and cleans up generated text. No mutable ItemData or inventory-instance architecture was added.

ItemPickup now guards before inventory callbacks and deferred destruction, resets on full-inventory rejection, and immediately deactivates successful pickups. Play Mode uses deferred destruction; isolated Edit Mode tests use immediate teardown. Added reentrant and same-frame duplicate-call checks, including original Access Card compatibility.

Actual verification: **104/104 Edit Mode tests passed, 0 failed, 0 skipped**, 2.5809216 seconds, job 22a836f9c10c47348c81b746b17476a0. Fifteen additional method-level preview tests cover 00/05 fragments, instance-only text, first-fragment reuse, repeated inspection/cleanup, invalid config, missing anchor, forbidden collider/gameplay prefab components, unbound Access Card/Drawer Key inspection, full inventory and duplicate pickup. These are isolated Editor checks, not user input or runtime lifecycle tests. Compilation succeeded. No Play Mode was entered. Scene bindings/drawer construction remain checkpoint 3 work.

## Recovery and checkpoint 3 completed — 24 December 2026

After the usage-limit interruption, verified branch/HEAD, existing modifications, both recorded successful jobs, all six assets and metadata, saved OfficeScene and compiled LockedDrawerInteractable. The interrupted refresh had completed, with no pending compilation/reload and no compile errors. No partial drawer/key/note construction existed. Continued checkpoint 3 without recreating prior assets or rerunning the earlier completed checkpoints.

Created one PuzzleItems/DrawerKeyObject beneath OfficeEnvironment; its existing ItemPickup and root BoxCollider share the same GameObject, with three visual-only key parts carrying outline targets. Added four dedicated key points to the existing room groups (Reception gains its ItemSpawnPoints parent) and appended the canonical key binding to ItemSpawner. Original three Access Card points and original pickup binding are retained. The note is not in this catalogue.

Constructed LockedDrawer under WorkstationGroup_01/Desk_South: four fixed housing parts, movable floor/three rims/front, and one inactive DrawerNoteObject with a blank paper visual, outline target and same-root pickup/collider. Front uses the approved 0.24 m height. LockedDrawerInteractable lives on FrontPanel with its hit collider, requires the selected canonical key, snaps the tray 0.22 m south once, retains the key and activates the authored note. Subsequent interactions only report Drawer already open, even after the note is destroyed. No configuration or fragment is read by the drawer component.

Bound the existing inspection controller to GameSession and canonical DrawerNote ItemData/LastTwoDigits. Saved OfficeScene with note inactive, drawer closed and Development Candidate seed 0. Actual additions: **24 GameObjects / 72 components**, final scene **733 / 2,213 / 11 roots**.

Actual constructed closed-geometry verification: **3,355 collider-pair bounds checks**, zero positive-volume overlaps beyond 0.0001 m tolerance. Contact faces (desktop underside, housing/tray support and rim junctions) are intentional. Note contains no TMP text in the world. Synchronized the physics query cache before direct front-panel ray tests; the closed front blocks the note approach, and its interaction component shares that collider GameObject. Three complete seed configurations (0/1/5) passed actual scene binding preflight without applying runtime placement. Seed 0/1 keys select Reception; seed 5 selects Open Office. Access Card choices and password fragments remain as previously predicted.

Added eleven isolated authored-geometry/method tests. The first run reported **104 passed / 11 failed / 0 skipped** because Test Runner unloads OfficeScene before test setup; the fixtures incorrectly assumed it remained loaded (job 3c3373364a9b4e3da04af9d9e7a178ab). Corrected only the test fixture to read a disposable preview copy of the saved scene and rebind all external references on its cloned drawer. No production change was needed. Retry: **115/115 passed, 0 failed, 0 skipped**, 3.1213389 seconds, job f5041447e00240e1ba7784ce30bf5ad0.

These Editor tests verify the opened paper support and first-hit pickup ray on the cloned real geometry, wrong/empty/unselected/canonical key handling, retained key, inactive note, full inventory, repeated interaction after collection and inspection-only dynamic content. They do not constitute Play Mode or manual gameplay QA. Remaining checkpoint 4 work is to prepare runtime tests, finish metadata/reference/file checks and record final evidence.

## Checkpoint 4 completed — 24 December 2026

Added six saved-scene/inspection-orientation Edit Mode cases and six prepared Play Mode integration cases. The new runtime cases cover actual session startup with both randomized items for seeds 0/1/5, the key-to-note-to-inspection sequence, full-inventory note rejection and locked-note protection. The existing seven foundation runtime cases remain available. **All 13 Play Mode cases are compiled but unexecuted during this task.** No Play Mode was entered and no manual gameplay results are claimed.

Final actual Edit Mode run: **121 total, 121 passed, 0 failed, 0 skipped**, 3.419251 seconds; job `249de53afa5a4aef9551521e5c6144a7`. Coverage includes deterministic two-item generation, version rejection, 00/05 fragments, canonical selected-key checks, retained key, inactive/available note lifecycle, full inventory, duplicate pickup, repeated drawer interaction and inspection, instance-only text, invalid configuration/anchor cleanup, strict prefab restrictions and existing Access Card/Drawer Key compatibility. Reflection test bridges reuse the existing gameplay assembly without a broad assembly migration. These method-level Editor tests do not establish runtime input/lifecycle correctness.

Actual scene placement checks: four downward support raycasts hit the approved desktops at Y=0.75/0.75/0.75/0.45; four approach sightlines were clear; eight standing capsule samples (actual-player and nominal envelopes at each point) were clear. Closed-front and opened-note ray/support checks used the actual authored drawer geometry, cloned into isolated fixtures for interaction tests. The earlier 3,355 pairwise collider-bounds checks use 0.0001 m tolerance and are static geometric checks, not a claim of runtime collision QA.

Read-only generation against the final seven-point catalogue produced these useful development examples; no generated placement was applied to the saved scene:

| Seed | Drawer Key room | Access Card room | Last-two-digit fragment |
|---|---|---|---|
| 0 | Reception | Meeting Room | 51 |
| 2 | Open Office | Meeting Room | 04 |
| 3 | Server Room | Server Room | 93 |
| 4 | Meeting Room | Server Room | 51 |
| 1 | Reception | Server Room | 77 |
| 5 | Open Office | Open Office | 73 |

Set GameSessionManager to Development Candidate and the desired Development Seed before a separately authorized runtime check. The saved demonstration remains Development Candidate / seed 0. Versions remain 1/2/2; the empty Approved Seed Pool contains no approved release seeds. Full puzzle-chain solvability remains **NotEvaluated**.

### Preservation and final audit

- OfficeScene saved, `isDirty=false`, active and idle in Edit Mode; compilation complete, no domain reload/import pending, asset watcher `external_changes_dirty=false`.
- Final scene: **733 GameObjects, 2,213 components, 11 roots**; additions **24 GameObjects / 72 components**, no existing identities removed. All existing parents and local/world transforms are preserved. Only the two approved existing component configurations changed: ItemSpawner and ItemInspectionController bindings, plus necessary parent child lists for additions.
- All **32 original required gameplay references** retain their original direct persistent targets. Authored Access Card remains `(3,0.755,1.75)`, original rotation/scale and canonical ItemData preserved. Main Exit remains locked with renderer/collider enabled; Manager's Office temporary door active; drawer closed; authored note inactive; inspection camera inactive with no generated preview left behind.
- All **300 unaffected files** among the 312 captured baseline hashes match. No project settings, URP assets, packages, materials, unrelated prefabs, previous logs, AGENTS.md, GDD or README changes.
- Metadata audit found no missing metadata, duplicate asset GUIDs, duplicate scene persistent identifiers or removed existing scene identifiers.
- Final Console inspection: **0 errors / 25 warnings**: 18 expected negative-test validation warnings and 7 MCP WebSocket-not-initialized transport warnings across reloads. No unexpected gameplay/compilation warning was identified. Console was not cleared. Two later read-only diagnostic snippets initially failed in-memory compilation because their type names omitted the correct namespaces; corrected snippets executed successfully. These were tool-query compilation failures, not project C# compilation errors.
- Git audit: **12 modified tracked files / 37 new files / 0 deleted files**. Modified files are OfficeScene, ItemInspectionController, ItemPickup, RunConfiguration, RunConfigurationGenerator, RunConfigurationValidator, ApprovedSeedPool metadata, ConfigurationJsonTests, GenerationTests, TestData, ValidationTests and StartupFixture. New files comprise six item/icon/inspection assets with metadata; eleven C# production/test/support files with metadata; two script-folder metadata files; this development log. No Git write operations performed. Known global-ignore permission warning remains unresolved by design.

### AI assistance, limitations and pending manual QA

Codex assisted with C# implementation, primitive asset construction, Unity MCP scene bindings, static physics/raycast checks, automated Edit Mode execution and this checkpoint ledger. No review/QA subagent was invoked. The only recovery adjustment was to isolated test setup after Test Runner unloaded OfficeScene; it did not change the approved gameplay design.

Runtime lifecycle, actual E/F input, text readability under player rotation, outline rendering and complete gameplay compatibility require the prepared Play Mode tests and user QA. No separate clue puzzle, keypad, computer/container puzzle, complete solvability validation, menus or reset system was implemented. Existing lighting issues remain deferred.

Pending manual checklist (no results recorded):

1. Verify key placement, support, outline, pickup, hotbar selection and inspection across the four rooms using the representative seeds above.
2. Verify empty/wrong/unselected-key rejection; correct selected key opens the drawer once, remains in inventory, and repeated interaction never closes it or duplicates a note.
3. Confirm locked note cannot be seen/picked up; opened blank paper is reachable; full inventory leaves it available; successful pickup occurs only once.
4. Inspect the note: correct run fragment, leading-zero readability, text attached during rotation, repeat inspection consistency and Esc control restoration. Confirm no digits leak through world paper, icon, description or feedback.
5. Recheck Access Card pickup/inspection and selected-card Main Exit unlocking without consumption.
6. On exiting Play Mode, verify original authored card/key positions, closed drawer, inactive note and no new Console errors.

All implementation checkpoints are saved and complete. Runtime testing awaits explicit approval; no commit or push is authorized.

## Authorized Play Mode integration verification — 24 December 2026

The user subsequently authorized all thirteen prepared runtime cases. Unity Test Framework job `17a7a33d2a5645e9a739206070e2f134` completed: **13 total / 13 passed / 0 failed / 0 skipped**, reported test duration 0.5768394 seconds. No production code, test code, scene objects, packages or settings were modified for this run.

Actual coverage:

- Seven existing startup cases exercise native hierarchy activation and Awake/OnEnable ordering: original Access Card placement for seeds 0/1/5; disabled/inactive/mismatched-canonical-ItemData rejection; atomic failure when a later item binding is invalid. Failure cases assert unchanged placement and blocked gameplay inputs.
- Three new startup cases generate and apply both item placements for seeds 0/1/5, assert expected Drawer Key room/position and two pickup components. They do not simulate collecting the key through the player's interaction ray.
- The key-to-note case adds the key through Inventory, calls the production drawer/pickup/inspection methods on an isolated authored-geometry fixture, verifies unlocking, retained key, note activation, duplicate note collection prevention, repeated drawer interaction after collection, current-session fragment text, repeated inspection and restored input flags.
- The two remaining cases verify full inventory leaves the unlocked note active and missing key prevents note reveal/collection.

Coverage limits: this Play Mode suite does not test a wrong selected key (covered by earlier Edit Mode cases), physical E/F/mouse input, drawer snap distance as a runtime assertion, leading-zero text rendering (00/05 covered in Edit Mode only), visual readability/outline, or actual Access Card pickup-to-door gameplay. The repeated-inspection case exercises cleanup/recreation, while the final scene audit confirms no generated text persists; it does not assert every intermediate deferred-destruction frame. These remain distinct from user-performed manual QA, which is **pending**.

Post-test preservation: OfficeScene active and saved, `isDirty=false`; Unity returned to idle Edit Mode, no compilation/domain reload/import pending. Before/after persistent scene-record comparisons found **zero changed records**; all 42 captured gameplay binding records, including the 32 original required targets, are identical. Scene file SHA-256 remained `DBF22600CBE006E69A255647471F8267C67AD58C70104C955BECB2AE7BCCA7A8`. Scene totals remain 733 GameObjects / 2,213 components / 11 roots. Authored Access Card `(3,0.755,1.75)` and Drawer Key `(3.1,0.76,-2.65)` unchanged; tray local position zero/closed, authored note inactive, temporary Manager's Office door active and no GeneratedInspectionText object present. The drawer's serialized locked state/configuration is unchanged.

Console after this run contains **four expected Error entries**, each `Randomization startup rejected: Spawn Point binding or pose is invalid.`, explicitly expected by the four negative startup tests. No unexpected runtime/compilation errors or warnings were observed; no MCP transport warning was present in that post-run Console query. The earlier 25-warning observation is retained above as historical evidence. Console was not explicitly cleared by Codex. A subsequent read-only diagnostic query initially failed JSON serialization of Vector3.normalized; it was corrected to numeric arrays without changing scene state. This was an MCP query exception, not a gameplay test failure.

Only this development-log entry was changed by the verification task. No fixes were required. Full puzzle-chain solvability remains **NotEvaluated**. The manual checklist above remains unperformed and must not be recorded as passed. Await user instructions before further changes or Git operations.

## Final user-reported manual QA and pre-commit verification — 24 December 2026

The user subsequently reported successful completion of all scheduled manual Play Mode QA. The pending statements above describe the earlier checkpoints and are retained as history. These results were performed and reported by the user, not Codex or a QA subagent.

### Seed 0 — complete gameplay: 27/27 passed

| User-reported category | Passed |
|---|---:|
| Locked drawer initial state and interaction rejection | 4/4 |
| Drawer Key placement, pickup and inspection | 5/5 |
| Drawer unlocking, opening and retained key | 5/5 |
| Drawer Note pickup, dynamic inspection, readability, rotation, repeated inspection and no clue leakage | 9/9 |
| Existing Access Card compatibility, exit interaction, Console and scene restoration | 4/4 |

### Remaining Drawer Key points: 15/15 passed

Seed 2 (Open Office), Seed 3 (Server Room) and Seed 4 (Meeting Room) each passed the user's five scheduled checks. The user confirmed startup, expected placement, visual placement integrity, accessibility, outline, pickup, Hotbar and Console behavior within that reported grouping; no extra individual tests are inferred.

Seed 3 placed both the Drawer Key and Access Card on the Server Room maintenance desk, with no reported gameplay problem. This is an observed placement distribution, **not a defect**. No Spawn Points, catalogue entries or placement rules were changed.

### Seed 609 — targeted QA: 8/8 passed

1. Successful startup and expected item placements.
2. Selected Access Card rejected for drawer interaction.
3. Correct Drawer Key unlocks the drawer.
4. Drawer Note pickup and inspection work.
5. Leading-zero fragment `05` renders correctly.
6. Repeated inspection retains the fragment without stale content from other seeds.
7. No unexpected Console errors.
8. Authored scene state restored after exiting Play Mode.

Expected seed 609 configuration: Manager password `5805`, LastTwoDigits `05`, Drawer Key at `drawer_key.open_office.desk_02_south`, Access Card at `access_card.open_office.desk_04_south`, versions 1/2/2 and scenario KeyAndLockedDrawerDemo. This was generated read-only before manual testing.

### Final result summary

| Verification | Passed / total |
|---|---:|
| Edit Mode tests | 121/121 |
| Play Mode integration tests | 13/13 |
| Total automated tests | 134/134 |
| User-performed manual gameplay QA | 50/50 |
| Combined successful tests and manual checks | **184/184** |

All four implementation checkpoints completed successfully, including recovery from the usage-limit interruption. The intermediate fixture failures and their correction remain recorded above; the final successful totals do not erase those historical runs. No tests were rerun during this final documentation task.

### Concise final pre-commit audit

- Branch verified: `feature/key-and-locked-drawer`. Intended scope remains **12 modified tracked files and 37 untracked files**, 49 files total, zero deletions. No unrelated source, settings, package, AGENTS.md or historical-log changes were found.
- Metadata completeness: zero missing .meta files, zero duplicate asset GUIDs, zero duplicate scene record IDs.
- Unity idle in Edit Mode; no compilation, domain reload or import pending. Current Console query returned **0 errors and 0 warnings**; Console was not cleared by Codex. Earlier expected negative-test errors and MCP transport warnings remain documented as historical observations.
- Current scene records match the verified pre-runtime snapshot with **zero changed records**; all 42 captured gameplay binding targets match, including all 32 original required targets. Scene remains 733 GameObjects / 2,213 components / 11 roots.
- Development Candidate / seed 0, versions 1/2/2, scenario KeyAndLockedDrawerDemo. Authored Access Card `(3,0.755,1.75)` and Drawer Key `(3.1,0.76,-2.65)` unchanged. Drawer IsUnlocked=false, tray local position zero, note inactive; no GeneratedInspectionText persists.
- Saved scene SHA-256 remains `DBF22600CBE006E69A255647471F8267C67AD58C70104C955BECB2AE7BCCA7A8`.
- **Blocker: OfficeScene reports `isDirty=true`**, despite matching captured scene records and the unchanged saved file hash. A clean saved state cannot be claimed. Under the read-only scene restriction, Codex did not save, clear the dirty flag or change scene objects. User save and subsequent read-only verification are required before commit readiness.
- Known Git global-ignore permission warning persists; no configuration or permission repair attempted. No staging, commit, push or other Git writes performed.

### Remaining limitations

Full-inventory rejection passed automated runtime testing; additional manual testing was not performed. Independent code review was not performed for this feature. Full puzzle-chain solvability remains **NotEvaluated**. Access Card placement is still a temporary surface-placement demonstration; the Approved Seed Pool is empty. Manager's Office keypad and the separate Inspection Clue Puzzle remain outside scope. Successful feature verification does not establish complete game progression or release readiness.
