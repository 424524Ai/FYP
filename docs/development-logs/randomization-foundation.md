# Randomization Foundation

- Date: **23 December 2026**, Europe/Dublin.
- Branch: `feature/randomization-foundation`.
- Baseline HEAD: `8abff6d0a84fbf964aca020a86ca02f2a8a59e1d`.
- Issue: [#21 Implement Randomization Foundation](https://github.com/424524Ai/FYP/issues/21).
- Status: implementation and scheduled automated/manual verification complete: **120/120 successful tests and manual checks**. The startup initialization-order defect is **resolved following automated and user-performed runtime verification**. Independent Code Review: **Blocked — Sandbox Requirements**. Final pre-commit verification identified an unsaved OfficeScene flag; see the latest entry below.

Historical status statements below describe their respective implementation stages. The final manual QA and pre-commit entry records the current status; earlier failures and verification gaps remain preserved.

## Purpose and approved scope

Provide a small deterministic configuration foundation for the forthcoming fixed puzzle chain. Generate passwords and dedicated item assignments before scene application, validate them, and keep immutable configuration separate from existing mutable gameplay systems. The approved scope includes independent random streams, seed policies, one-seed JSON export, automated Edit Mode tests and a temporary Access Card placement demonstration.

No complete puzzle chain, final locked containers, menu, full New Game/Restart reset, seed screening or release seed population was implemented. Full puzzle solvability is explicitly **NotEvaluated**.

## Baseline and preservation

Read AGENTS.md and GDD v0.4. The feature branch and tracking branch matched, the working tree was clean, and Issue #21 was open before implementation. Unity MCP confirmed saved OfficeScene in idle Edit Mode, with no pending compilation or domain reload. Baseline counts were **702 GameObjects, 2,129 components and 10 roots**, with **32 assigned gameplay references** and Console **0 errors / 0 warnings**.

Captured persistent GlobalObjectIds, hierarchy, local/component records, world transforms and direct serialized-reference targets, together with SHA-256 hashes for **239 existing files** across Assets, Packages, ProjectSettings and docs, excluding the intentionally modified OfficeScene. Existing gameplay scripts and assets were inspected without modification.

## Implementation and responsibilities

| File/class | Responsibility |
|---|---|
| `Core/DeterministicRandom.cs` | Isolated PCG32 state, initialization and unbiased bounded choices. |
| `Core/RunConfiguration.cs` | Immutable run values, placement records and version/scenario constants. |
| `Core/SpawnCatalogue.cs` | Immutable dedicated candidate records, required items and stable item/room identifiers. |
| `Core/RunConfigurationGenerator.cs` | Generate complete passwords, fragments and ordinally ordered item assignments. |
| `Core/RunConfigurationValidator.cs` | Basic catalogue/configuration contract and explicit NotEvaluated solvability. |
| `Core/SeedPolicy.cs` | Seed parsing, approved-pool selection and immediate-repeat avoidance. |
| `Core/RunConfigurationExport.cs` | Serializable DTOs and immutable configuration reconstruction. |
| `Unity/ApprovedSeedPool.cs` | Versioned approved-seed ScriptableObject, initially empty. |
| `Unity/GameSessionManager.cs` | One runtime initialization, startup input gate and published validated configuration. |
| `Unity/ItemSpawnPoint.cs` | Stable serialized ID, dedicated canonical ItemData, room and Transform pose. |
| `Unity/ItemSpawner.cs` | Validate/preflight every explicit scene binding before transactional runtime placement. |
| `Editor/RandomizationExportMenu.cs` | Export a selected session or non-mutating Edit Mode preview outside Assets. |

Paths in the table are relative to `Assets/Scripts/Randomization/`. The pure core has its own assembly definition with no UnityEngine references. Unity adapters use the existing default assembly so existing ItemData, pickup, inventory, inspection and input classes require no assembly migration. A separate Editor-only test assembly references the core.

RunConfiguration defensively copies placement data and exposes read-only values. Seed, three versions (all initially **1**), scenario `FoundationAccessCardDemo`, two passwords, two fragments and assignments are generated before placement. Passwords are four ASCII digits stored as strings, allow zero prefixes/repeated digits, and must differ. Fragments come directly from the manager password. Catalogue validation checks stable unique identifiers, required/dedicated item assignments and allowed rooms; configuration validation checks versions, scenario, values and exact required assignments.

### PCG32 and reproducibility

The implementation adapts the published [pcg-c-basic reference algorithm](https://www.pcg-random.org/using-pcg-c-basic.html), PCG-XSH-RR 64/32. Initialization uses state zero, odd increment `(stream << 1) | 1`, one step, addition of the non-negative int seed, and a second step. Arithmetic wraps explicitly in unchecked blocks. Bounded selection rejects the incomplete range before modulo reduction.

GeneratorVersion 1 uses the seed as the initial state and fixed stream identifiers **54 for passwords** and **55 for placement**. Required item IDs and candidate IDs are sorted using ordinal comparison. Each generation call owns fresh stream instances. Unity global random calls, hierarchy order, runtime instance IDs and string hashes do not participate. Changing the placement candidate set cannot consume the password stream.

The manager password is selected from 0..9999; the container password is selected uniformly from the remaining 9,999 values. Both use invariant `D4` formatting. Different seeds need not yield unique values or configurations. Reproduction requires the same generator, rules and catalogue versions and contents; historical algorithm compatibility and migrations are not provided.

Copyright/modified-source attribution is included in DeterministicRandom.cs. The complete upstream Apache-2.0 license is retained at `docs/licenses/pcg-c-basic-LICENSE.txt`; reference source is [pcg_basic.c](https://github.com/imneme/pcg-c-basic/blob/master/pcg_basic.c). No package was installed.

### Seed policy and startup

Seeds are integers in 0..2,147,483,647. ApprovedRandom rejects an empty or malformed pool, avoids the previous seed when alternatives exist and permits a single-seed repeat. ApprovedCustom rejects invalid or unapproved input. Previous-seed tracking is process-local, not persisted. Explicit DevelopmentCandidate mode accepts valid candidate seeds only in the Editor or a development build. Candidates are never automatically approved.

`Assets/Settings/Randomization/ApprovedSeedPool.asset` contains versions 1/1/1 and **zero seeds**. OfficeScene defaults to DevelopmentCandidate, seed **0**. Release-mode startup with this empty pool must fail until seeds are explicitly approved in a future task.

At runtime GameSessionManager temporarily gates the existing movement, look, interaction, inspection and hotbar-selection inputs. It generates/validates the configuration, preflights all bindings and applies the complete placement plan before publishing readiness and restoring prior input states. Failure leaves gameplay inputs blocked and logs a clear error; application exceptions roll back captured item poses. No competing ongoing input manager or duplicate inventory was added. These runtime paths still require manual Play Mode verification.

SeedPolicy can preserve configuration identity for a future Restart, but does not reset inventory, collected objects, doors or puzzle progress. No complete Restart/New Game lifecycle is claimed.

## Scene integration

Added one `GameSession` root with GameSessionManager and ItemSpawner. Each of OpenOfficeArea, MeetingRoom and ServerRoom receives an identity-local `ItemSpawnPoints` parent and one empty dedicated point with Transform and ItemSpawnPoint only.

| Spawn Point ID | World pivot position | Room |
|---|---|---|
| `access_card.open_office.desk_04_south` | (3, 0.755, 1.75) | Open Office |
| `access_card.meeting_room.table_south` | (-1.1, 0.755, 9.95) | Meeting Room |
| `access_card.server_room.maintenance_desk` | (-10.2, 0.755, -2.55) | Server Room |

All three points reference the existing canonical Access Card ItemData. Point rotations are identity and scales are one. ItemSpawner binds the original AccessCardObject explicitly; it never duplicates it or changes scale. The original card remains saved at **(3, 0.755, 1.75)** with its existing rotation, scale, components and references. Placement is runtime-only; TryApply explicitly rejects Edit Mode. These are surface demonstrations, not final container assignments. Drawer Key and Inspection Clue are supported in the core and synthetic tests, but no such scene items were created.

Actual additions: **7 GameObjects and 12 components** (7 Transforms, 3 ItemSpawnPoints, 1 ItemSpawner, 1 GameSessionManager). Final counts: **709 GameObjects, 2,141 components and 11 roots**. No existing object/component was deleted, replaced or reparented.

## Actual verification

### Automated Edit Mode tests

Executed the focused Unity Test Framework suite twice during implementation. The final run, after adapter hardening and scene integration, completed with **73 total / 73 passed / 0 failed / 0 skipped**, duration **1.9533422 seconds**, job `7d91b2061b524fe687f45fda74547d8c`.

Coverage includes the published PCG32 reference vector; bounded selection; deterministic seeds including 0 and int.MaxValue; four-digit/password/fragment invariants; leading zeros and repeated digits; independent streams; independence from Unity random calls; ordinal ordering; invalid catalogue/configuration and unsupported-version rejection; seed policies and pool edge cases; immutable data; and JSON round-trip with explicit NotEvaluated solvability. Synthetic approved pools are in-memory test fixtures only. Tests do not assert that every seed produces a unique configuration or that complete lifecycle reset works.

### Actual scene and adapter checks

- Compared all original captured records: **0 missing and 0 changed existing records**. All **32 gameplay references retain their original direct persistent targets**.
- Scene YAML audit: **19 new serialized objects** (7 GameObjects, 7 Transforms, 5 MonoBehaviours); no existing serialized objects removed. Only three existing room Transform child lists and the SceneRoots list gain the approved new children/root. Existing transform values and component data remain unchanged.
- All **239 protected file hashes match**. No original gameplay scripts, materials, prefabs, packages, project settings or historical documents changed.
- Verified the three actual point IDs, poses, canonical ItemData references, empty pool and four startup gate references. **Three support raycasts** each hit the relevant Desktop at **Y=0.75**, approximately 0.105 m below the ray origin.
- Three generated configurations using the actual scene catalogue passed basic validation and scene preflight, without applying placement (table below).
- A null configuration was rejected by the shared scene preflight with `Run Configuration is required.`; the card did not move. Edit Mode TryApply was rejected by the runtime-only guard. These are adapter checks, separate from the 73 automated tests.
- JSON preview was serialized in memory with string passwords, assignments, versions, seed status and NotEvaluated solvability. The SaveFilePanel/file-output workflow was **not invoked**.
- Main Exit renderer/collider remain enabled, its initial locked configuration is unchanged, and the Manager's Office temporary door remains active. Existing player, camera, interaction, inventory, inspection, outlines, geometry and lighting records remain unchanged.
- OfficeScene was saved and verified `isDirty=false`, idle Edit Mode, no pending compilation/domain reload or asset import. Compilation has **0 errors**. Latest Console inspection found **0 errors and 3 MCP transport warnings**: `WebSocket is not initialised`, arising around domain reloads. Console was not cleared. Runtime gameplay was not tested.

| Development seed | Manager password | Container password | Fragments | Selected room |
|---:|---|---|---|---|
| 0 | `2051` | `5133` | `20` / `51` | Meeting Room |
| 1 | `7577` | `2902` | `75` / `77` | Server Room |
| 5 | `8073` | `6039` | `80` / `73` | Open Office |

## Seed configuration and export instructions

In Edit Mode select **GameSession**, keep **Startup Mode = Development Candidate**, and set **Development Seed** to 0, 1 or 5. Enter Play Mode only when performing the pending user QA. Stop Play Mode before changing seeds. No authored AccessCardObject transform edit is necessary. A repeated seed should reproduce its configuration and placement.

For JSON, select GameSession and choose **Tools > Escape the Office > Randomization > Export Selected Session**. In Edit Mode this builds a preview without applying placements; in a ready runtime session it uses the published configuration. Choose a destination **outside Assets** (the suggested location is `Temp/RandomizationExports`). Cancel writes nothing. The export includes basic validation and `fullSolvability: NotEvaluated`; it is not proof of complete puzzle solvability.

## Files and AI-assisted development

Modified only the existing `Assets/Scenes/OfficeScene.unity`. Added the Randomization core/Unity/Editor source folders, two assembly definitions, five test source files, their Unity metadata, the empty ApprovedSeedPool asset and metadata, this development log and the PCG license. New asset GUIDs are unique and all new asset files have corresponding metadata.

Codex inspected existing code and live scene bindings, implemented the approved C# scope, integrated the scene using Unity MCP, ran the actual Edit Mode tests and preservation checks, and wrote this log. No subagents were invoked, no Play Mode runtime test was performed, and no Git write operation was performed.

## Known limitations and deferred work

- Full solvability remains **NotEvaluated**. Actual password clues, drawers, locked containers, keypad/computer puzzles and complete progression are not integrated.
- Final Approved Seed Pool population, screening tools, batch export, menu seed selection and complete New Game/Restart state reset remain deferred.
- Runtime startup gating, placement, pickup and gameplay compatibility await user Play Mode QA; static preservation and automated core tests do not establish runtime success.
- The exported file-picker workflow and standalone build were not exercised. Independent code review/QA agents were not invoked.
- The existing URP manifest/registered-package discrepancy (17.7.0 versus 17.6.0), deferred lighting issues and project settings were left untouched.
- Git still reports the known global-ignore permission warning for `C:\Users\hleab/.config/git/ignore`; no configuration/permission repair was attempted. `git diff --check` reports five Unity-generated empty `m_Name: ` lines in new scene MonoBehaviour records; these are serializer whitespace, not unrelated data changes.

## Pending user-performed Play Mode QA

1. Run seeds **0, 1 and 5** separately; confirm exactly one Access Card at the expected point, resting on the surface, and successful startup. Repeat a seed and compare its values/placement.
2. Confirm movement, camera, E interaction and mouse-wheel hotbar selection work after successful initialization. Pick up the card from all three locations and check outlines/occlusion.
3. Check F inspection, mouse-drag rotation and Esc exit/input restoration. Confirm the selected Access Card unlocks Main Exit, wrong/empty selection is rejected, feedback appears and the card is not consumed.
4. Confirm other rooms, temporary doors/barriers and circulation remain unchanged. After stopping Play Mode, verify the saved card is back at its authored Open Office position and no runtime placement/state persisted.
5. In a separate negative test, switch to Approved Random with the empty pool: startup must report rejection, move no item and keep gameplay input blocked. Stop Play Mode and restore Development Candidate. Approved Custom must reject invalid/unapproved input. These expected rejection logs are not successful-run errors.
6. Export a preview and a ready session outside Assets; inspect string passwords, versions, placement IDs, seed status and NotEvaluated solvability. Confirm Edit Mode export moves no item and an Assets destination is rejected.

All items above are **pending**. No user-performed runtime results have been recorded for this feature.

## Runtime startup failure and approved validation correction — 23 December 2026

This entry supersedes the earlier pending-runtime status without changing the historical implementation or test evidence above. The first user-performed Play Mode attempt used **Development Candidate / seed 0** and **failed** with:

```text
Randomization startup rejected: Spawn Point binding or pose is invalid.
```

The recorded Console stack was `UnityEngine.Debug.LogError` followed by `GameSessionManager.Awake`, line 80. The error originated in ItemSpawner.TryBuildPlan; intermediate catches returned only the exception message, so the original throwing frame was absent from the logged stack.

### Investigation and root cause

Read-only inspection confirmed all three stable IDs, canonical AccessCard ItemData bindings, scene memberships, positions and identity rotations were correct. Seed 0 selected the Meeting Room point as intended. The saved card was still at its authored Open Office position, and the same preflight passed after returning to Edit Mode.

GameSessionManager initializes in Awake with DefaultExecutionOrder **-2000**; ItemSpawnPoint uses default order **0**. ItemSpawner incorrectly required `point.isActiveAndEnabled` during this early Awake. Unity documents that this property remains false until the component's enable lifecycle has run, even when the component is enabled and its GameObject is active. See [Behaviour.isActiveAndEnabled](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/behaviour/isactiveandenabled) and [DefaultExecutionOrder](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/defaultexecutionorder).

The defect affects the early eligibility check for any of the three default-order points; it is not a seed-generation defect. Only the user's seed 0 failure was observed at runtime. The failed boolean was not instrumented during that original attempt; the diagnosis is based on the code path, intact bindings and documented lifecycle behaviour.

The original 73 tests covered core generation, validation, policies and JSON, not Unity startup ordering. Earlier scene previews ran after the Editor had established component lifecycle state. They did not exercise the early Awake boundary. This integration coverage gap is acknowledged; those results are not retroactively described as runtime startup tests.

### Approved implementation

Changed only the production eligibility expression in ItemSpawner.TryBuildPlan from `!point.isActiveAndEnabled` to `!point.enabled || !point.gameObject.activeInHierarchy`, with an explanatory comment. Canonical ItemData identity, scene membership, stable IDs, finite poses, complete placement-plan validation, rollback behaviour and runtime-only application remain intact. No production execution order, existing gameplay script, authored scene, package, project setting or agent configuration was changed.

Added focused test code:

- `Assets/Tests/Support/Randomization/StartupFixture.cs` and a test-support assembly construct isolated preview scenes for Edit Mode and isolated runtime scenes for future Play Mode tests. A small reflection bridge reaches the existing default gameplay assembly without migrating gameplay classes. Fixtures use the canonical Access Card asset and existing Unity adapter/input types; synthetic mismatch assets are temporary and share item IDs deliberately to test object identity.
- `Assets/Tests/EditMode/Randomization/ItemSpawnerPreflightTests.cs` adds **8** cases: seeds 0/1/5; disabled point; inactive point; mismatched canonical ItemData; a later invalid item binding; and the runtime-only application guard. These are adapter tests, not lifecycle reproduction. The existing Editor test assembly adds only a test-support reference.
- `Assets/Tests/PlayMode/Randomization/StartupLifecycleTests.cs` prepares **7** cases: successful initialization/placement for seeds 0/1/5; disabled/inactive/mismatched point rejection; and failure on a later binding without moving the earlier card. Failures must leave all four existing gameplay input components disabled, hotbar selection blocked and no published configuration.
- Test-only BeforeSessionProbe/AfterSessionProbe/SpawnEnableProbe observe actual inactive-hierarchy activation around the real GameSessionManager Awake. They assert native point enable state has not completed before and immediately after session initialization, followed by default-order enable callbacks. No test manually invokes Awake or OnEnable. The production scripts' execution orders are unchanged.

The runtime cases check that the original fixture pickup is moved, not duplicated, preserving its rotation/scale. The late-binding case builds the valid Access Card plan before a second item's canonical mismatch is rejected, checking that neither target moves. Isolated scenes keep failure-gate discovery away from authored gameplay objects. Fixtures deactivate before Start/Update and clean up their temporary scenes/data.

### Actual verification after the correction

- Compilation completed with **no compilation errors**. The Play Mode test assembly and its **7 cases** were inspected as compiled types only; none was executed.
- Reran the Editor test assembly: **81 total / 81 passed / 0 failed / 0 skipped**, comprising the original 73 and 8 new adapter cases. Duration **2.0889675 seconds**, job `8410153872e84d83b66c9638e7d8556e`.
- Post-test scene snapshot: **709 GameObjects / 2,141 components / 11 roots**, **0 changed or missing scene records**, no added scene records, and all **32 gameplay references** retained their original direct persistent targets. OfficeScene remained saved and `isDirty=false`; runtime placement was not applied or persisted.
- OfficeScene and existing protected file hashes are checked against the pre-fix baseline. Only the approved ItemSpawner source, existing Editor test assembly definition and this log are intentionally revised, with new test sources/assembly definitions and Unity metadata added.
- Latest Console inspection retained **1 original runtime startup error and 1 MCP transport warning** (`WebSocket is not initialised`). The original error was not cleared or reclassified as a new compilation failure. No new runtime attempt was made.

**Current status: correction implemented; runtime resolution unconfirmed.** The original manual failure remains recorded as a failure. No Play Mode or Play Mode test was entered/run by Codex. The 7 lifecycle cases are **awaiting explicit approval and execution**, not skipped or passed test results. A fresh user seed 0 startup attempt and seeds 1/5 compatibility checks are also pending. Full solvability remains NotEvaluated and all previously deferred features remain deferred.

When runtime execution is approved, run only `EscapeTheOffice.Randomization.PlayModeTests` in the Unity Test Runner PlayMode tab, then manually verify the saved OfficeScene using seeds 0, 1 and 5, input restoration, pickup/inspection and Main Exit interaction. Do not mark the original failure resolved until the runtime checks succeed.

## Authorized Play Mode integration run — 23 December 2026

The user explicitly authorized execution of the seven prepared lifecycle integration cases. Codex ran **only** `EscapeTheOffice.Randomization.PlayModeTests` through Unity Test Framework using Unity MCP. No production/test code, authored scene, package or setting was changed during this run.

**Actual result: 7 total / 7 passed / 0 failed / 0 skipped.** Reported test duration: **0.1167506 seconds** (excluding test-runner startup/Play Mode transitions). Job: `41558f3fba4e4c5e9aac1ebb307f6ef4`.

| Actual automated case | Result |
|---|---|
| Early initialization, seed 0, original card to Meeting Room | PASS |
| Early initialization, seed 1, original card to Server Room | PASS |
| Early initialization, seed 5, original card to Open Office | PASS |
| Disabled selected Spawn Point rejects startup, leaves card unmoved and input blocked | PASS |
| Inactive selected Spawn Point rejects startup, leaves card unmoved and input blocked | PASS |
| Different ItemData object with the same item ID rejects startup, leaves card unmoved and input blocked | PASS |
| Later invalid key binding rejects the entire plan, leaving both original items unmoved and input blocked | PASS |

### Lifecycle and failure evidence

The tests activated an isolated inactive hierarchy in actual Play Mode. Unity itself invoked the real GameSessionManager Awake and the test probes' Awake/OnEnable callbacks; the tests did not call lifecycle methods through reflection. Passing before/after probe assertions confirmed that native Spawn Point `isActiveAndEnabled` was still false immediately before and immediately after session initialization. For the three successful cases, the session was ready at that early boundary and all three later default-order enable probes observed readiness. Original fixture pickup identity, position, rotation and scale assertions passed.

The three invalid-point cases plus the late-binding case each deliberately produced `Randomization startup rejected: Spawn Point binding or pose is invalid.`. All **four error logs were explicitly expected with LogAssert** and appeared in the corresponding successful negative-test results. They are evidence of correct rejection, not unexpected runtime errors. Failure cases confirmed no published configuration, no partial placement, all four gameplay input components disabled and hotbar selection blocked. Successful cases confirmed input restoration.

Pre-run Console inspection contained the historical seed 0 failure and one MCP transport warning. Post-run inspection showed **4 expected rejection Error entries / 0 Warning entries / 0 unexpected errors**. Their stacks identify the negative-test methods and native GameObject.SetActive activation. No explicit Console-clear action was performed; the original failure remains preserved above regardless of the test runner's Console presentation.

### Post-run preservation

- Unity automatically returned to **idle Edit Mode**, with OfficeScene active, saved and `isDirty=false`; no compilation, domain reload, import or test was pending.
- All **312 pre-run file hashes matched** before this documentation append, with no added or removed files. OfficeScene, production code, test code, metadata, assets, packages, project settings and previous documentation were unchanged by execution.
- Full scene-record comparison found **0 changed / 0 missing / 0 added records**. Counts remained **709 GameObjects / 2,141 components / 11 roots**.
- All **32 required gameplay references** retained the same direct persistent targets.
- Authored AccessCardObject remained at **(3, 0.755, 1.75)** with scale **(0.1, 0.01, 0.2)** and unchanged rotation/components. No generated placement persisted.
- Main Exit remained initially locked, renderer/collider enabled; the Manager's Office temporary door remained active.

**Current status:** the corrected early-startup path, placement atomicity and failure input blocking passed the seven automated runtime integration cases. The earlier **81/81 Edit Mode** result remains separate; that suite was not rerun in this task. This is automated fixture testing, **not user-performed manual gameplay QA** or a full OfficeScene gameplay test. The original seed 0 manual failure is retained, and manual retesting of OfficeScene startup, navigation, pickup, inspection and Main Exit compatibility is still pending. No manual checklist item is marked passed by this run. Full puzzle solvability remains NotEvaluated.

## Final user-performed manual QA and pre-commit verification — recorded 23 December 2026

The user reported that all scheduled manual QA completed successfully. These are **user-performed results**, not runtime tests performed by Codex or a QA subagent. A separate testing date was not supplied. No additional automated tests or Play Mode session was run during this documentation task.

### Seed 0 — Meeting Room: 13/13 passed

1. Successful startup without initialization rejection — PASS.
2. Normal movement and mouse-look controls — PASS.
3. Original Access Card location is empty — PASS.
4. Correct Meeting Room placement without floating or clipping — PASS.
5. Collectible outline works correctly — PASS.
6. Access Card pickup works correctly — PASS.
7. Hotbar display and slot selection work correctly — PASS.
8. Item inspection and rotation work correctly — PASS.
9. Exiting inspection restores player controls — PASS.
10. Selected Access Card unlocks Main Exit — PASS.
11. Unlock feedback works and the card is retained — PASS.
12. No new Console errors — PASS.
13. Authored Access Card placement is restored after exiting Play Mode — PASS.

### Seeds 1 and 5 — 6/6 passed each

| Seed | Expected room | User-reported result |
|---:|---|---|
| 1 | Server Room | 6/6 PASS |
| 5 | Open Office | 6/6 PASS |

For both seeds the user confirmed startup, player controls, expected placement, visual placement integrity, pickup, outline, Hotbar, Console and scene restoration checks. The user supplied six grouped checks per seed; no finer-grained individual test numbering or additional completed count is inferred from this description.

### JSON Export and Determinism: 7/7 passed

1. JSON successfully exported outside Assets — PASS.
2. Seed 0 passwords, clue fragments and placement match expected values — PASS: manager `2051`, container `5133`, fragments `20` / `51`, Meeting Room point `access_card.meeting_room.table_south`.
3. GeneratorVersion, RulesVersion and CatalogueVersion equal 1 — PASS.
4. Basic validation passes; full solvability remains NotEvaluated — PASS.
5. Export does not relocate the authored Access Card — PASS.
6. Repeated exports produce identical configuration data — PASS.
7. No new Console errors — PASS.

These results verify the preview export workflow and determinism. **Runtime session JSON export was not manually verified.** They do not establish full puzzle-chain solvability.

### Final verification summary

| Evidence category | Passed / total | Method |
|---|---:|---|
| Edit Mode tests | 81/81 | Unity Test Framework; previously executed job `8410153872e84d83b66c9638e7d8556e` |
| Play Mode integration tests | 7/7 | Unity Test Framework; previously executed job `41558f3fba4e4c5e9aac1ebb307f6ef4` |
| Manual gameplay QA | 25/25 | User-performed: 13 + 6 + 6 across seeds 0/1/5 |
| JSON Export and Determinism QA | 7/7 | User-performed |
| **Total successful tests and manual checks** | **120/120** | Mixed automated and manual evidence; not 120 automated tests |

The early-startup initialization-order defect is now **resolved**, supported by the successful automated lifecycle checks and fresh user-performed seed 0/1/5 runtime verification. The original failed manual attempt, investigation, correction and earlier pending statuses remain historical evidence above. The 120/120 summary describes the final successful verification set; it does not erase the earlier failure or add an independent review pass.

### Remaining limitations and review status

- **Independent Code Review: Blocked — Sandbox Requirements.** The configured native reviewer was invoked under a one-time user-authorized behavioural exception, but its role-level developer instructions still required enforced read-only isolation and prevented implementation review. No independent code assessment or P0–P3 clearance was produced. The exception expired after that attempt; agent configuration and AGENTS.md were not modified.
- **Full puzzle-chain solvability: NotEvaluated.** Basic configuration validation is not complete progression verification.
- **Runtime session JSON export: not manually verified.** Successful preview exports do not imply this additional path passed manual QA.
- **Empty Approved Seed Pool: automated coverage only; additional manual testing deferred.** Existing seed-policy tests cover empty-pool rejection; this statement does not claim a manually verified release-startup failure flow.
- **Current scene integration demonstrates Access Card randomization only.** Drawer Key/Inspection Clue catalogue tests are synthetic; final locked containers and the complete puzzle chain are not implemented.
- The approved pool remains empty and no release-ready seeds were populated. Full menu/session reset, batch screening, final puzzle integration, standalone build verification and previously deferred rendering work remain outside this foundation scope.

### Pre-commit inspection

- Branch remains `feature/randomization-foundation`, HEAD `8abff6d0a84fbf964aca020a86ca02f2a8a59e1d`.
- Intended working-tree scope is **1 tracked modification** (`Assets/Scenes/OfficeScene.unity`) plus **70 untracked implementation/test/asset/metadata/documentation/license files**. No unexpected or unrelated file changes were found. No files are staged.
- All new Unity assets have metadata. No duplicate asset GUIDs or scene persistent IDs were found. Compared with HEAD, no existing scene records are removed; the approved scene additions remain 7 GameObjects, 7 Transforms and 5 MonoBehaviours, with only the three room child lists and SceneRoots list extended.
- Current live values: Development Candidate mode, Development Seed **0**; card position **(3, 0.755, 1.75)**, identity rotation and scale **(0.1, 0.01, 0.2)**. Main Exit remains initially locked with renderer/collider enabled, and the Manager's Office temporary door is active.
- Live scene counts remain **709 GameObjects / 2,141 components / 11 roots**. The scene-record comparison found **0 changed / 0 missing / 0 added records** relative to the verified pre-runtime-test baseline. All **32 gameplay references** retain their direct persistent targets. The saved scene file hash is unchanged.
- Unity is idle in Edit Mode with no compilation, reload or asset import pending. Current Console inspection: **0 errors / 0 warnings**.
- PCG source attribution, modified-source notice and the complete **11,357-byte Apache-2.0 license** remain present and unchanged. No gameplay scripts outside the approved foundation, packages, project settings, previous logs, GDD, README or AGENTS.md changed.
- **Outstanding saved-state check:** Unity currently reports OfficeScene **`isDirty=true`**, despite no differences in the compared serialized scene-object/component records and an unchanged saved file. This flag was not cleared and the scene was not silently saved or discarded. Final saved-state confirmation is still required before commit approval can be treated as ready to execute.
- The known Git global-ignore permission warning persists; no configuration or permission repair was attempted. No staging, commit, push, pull request or merge was performed.
