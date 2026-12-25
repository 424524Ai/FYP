# Manager's Office Keypad & Door Unlock

- Date: 25 December 2026, Europe/Dublin.
- Branch: feature/managers-office-keypad.
- Baseline: clean working tree, OfficeScene saved/idle Edit Mode, 743 GameObjects / 2,239 components / 11 roots; no compile/reload pending.
- Status: implementation, automated verification, independent reviews and planned manual QA complete; accepted with one Esc cursor observation pending standalone Windows Build verification. No confirmed production defect requires correction.

## Approved scope and recovery ledger

Share renderer/collider/runtime state through abstract LockableDoor; keep Access Card/password authentication in subclasses. Preserve Main Exit script GUID/component/targets before saving. Integer-only keypad buffer, existing validated session password, modal UI with 0.75 s success feedback, Manager door collider refinement and fixed keypad mounting. No randomization, drawer gating, settings, packages or unrelated changes. No Play Mode, subagents or Git writes authorized.

Captured original scene identities, component records, direct references and tracked-file hashes. Main Exit GameObject 796729119 / component 796729121; script GUID 725c25f92c283304dad3f9103fe2e472. Five targets: Inventory 999779531; canonical AccessCard GUID d25ccc24ae4d66c4cb3f34b1d01c2ee5; Renderer 796729122; Collider 796729123; feedback 1194622718. Known Git global-ignore permission warning remains untouched.

| Checkpoint | Status | Results / remaining |
|---|---|---|
| 1 — Shared door/input | Complete | Migration gate passed; 181/181 Edit Mode; scene saved |
| 2 — Authentication/UI | Complete | 205/205 Edit Mode passed; controller and isolated modal fixtures saved |
| 3 — Scene | Complete | Mounted keypad, nested modal and expanded collider saved; identity/reference and static physics checks passed |
| 4 — Regression/docs | Complete | 211/211 Edit Mode passed; seven new Play Mode cases compiled but not executed; preservation audit complete |

After interruption inspect this ledger, working tree and Editor before continuing. Do not duplicate objects or assets. Never save a migration with lost Main Exit references. Save and record each completed checkpoint; no automatic commit/push.

## Checkpoint 1 complete

Added abstract LockableDoor and KeypadInputBuffer. Moved only private serialized doorRenderer (Renderer) and blockingCollider (Collider) to base, retaining names/types and original derived script asset/GUID. Base owns nonserialized IsUnlocked, protected validated/idempotent unlock, bool ResetForRun and Awake restoration; no OnEnable reset or public unauthenticated unlock. Access Card subclass retains canonical selected-item authentication, exact feedback, card retention and silent repeated interaction. Reflection helper now walks BaseType/DeclaredOnly and retains missing-field exceptions.

After compile/reload, compared Main Exit capture **before any scene save**: GameObject/component, all five components, script GUID and all five original serialized target IDs matched exactly; inherited fields resolve. No rebinding/YAML editing/component replacement. Compilation 0 errors. Added inactive DoorFixture and sixteen buffer/Access Card/base behavior cases. Actual Edit Mode job 6260c27d282f40e388f83866713e172a: **181/181 passed, 0 failed, 0 skipped**, 4.2621513 s. Full earlier suite retained. Scene saved after passing migration gate/tests; no Play Mode. Next: password boundary and modal controller/UI integration.

## Checkpoint 2 complete

Added KeypadDoorController, KeypadInteractable and KeypadUIController; targeted inspection direct-call disabled guard. Password boundary reads only a ready validated session with supported versions/scenario and valid ASCII password, rejects malformed submissions independently of integer UI, and performs ordinal comparison before protected unlock. No randomization edits. UI captures four controls, Hotbar/HUD/cursor/selection states, refuses inspection/startup ownership conflicts, guards opening-frame callbacks, restores in LateUpdate and cleans up disable/destruction exactly once. Its following-frame cursor workaround yields to newly opened inspection. Only owned listeners are registered/removed. Success uses unscaled 0.75 s deadline, with no Time.timeScale change.

Actual Edit Mode job b644791ba4594ded89a46bfb1dd0f176: **205/205 passed, 0 failed, 0 skipped**, 4.429106 s. Twenty-four new method-level cases cover seeds 0/1/5/9/64, malformed/Unicode inputs, session readiness/validation, prior-state restoration, incomplete/wrong/clear/retry/success, repeat listeners, disable cleanup and inspection conflicts. Editor fixtures explicitly advance frame guards or invoke cleanup/LateUpdate; this is not physical input or native runtime lifecycle evidence. Compilation clean; no Play Mode. Next: authored nested Canvas and world keypad/collider integration. DD-002 appended with historical DD-001 retained.

## Checkpoint 3 complete

Saved the existing Manager door with its original transform/mesh/material/parent and a new KeypadDoorController. Its existing BoxCollider now has world centre (9.2, 1.1, 7.3), dimensions (1.2, 2.2, 0.08); the visual mesh remains (1.18, 2.18, 0.08), centred at (9.2, 1.09, 7.3). Added ManagersOfficeKeypad beneath DoorPlaceholders at (8.25, 1.4, 7.16), yaw 0, with root BoxCollider (0.24, 0.36, 0.08), KeypadInteractable and two visual children using existing materials. Its rear face meets the south wall face at Z=7.2. No interaction component is placed on a visual child.

Added InventoryCanvas/KeypadCanvas with override sorting 20, GraphicRaycaster, controller and an initially inactive KeypadPanel. Existing EventSystem/input module/font are reused. The 520 x 680 window contains input, feedback, ten digit buttons, Clear, Confirm and Esc instruction. Owned runtime listeners use integer digits; no editable input field or keyboard-digit entry. UI labels have sufficient mathematical preferred-text bounds at their authored sizes; actual runtime readability/clicking remains unverified.

Actual Edit Mode physics queries after Physics.SyncTransforms: both player radius 0.3 and nominal radius 0.5999 capsules at bottom-centres (8.25, 0, 6) and (9.2, 0, 6.2) had no non-floor/non-player overlaps. Rays from Y=1.4 at these positions first hit the keypad, at centre distances approximately 1.160 m and 1.351 m, within 3 m. Door-collider rays at X=8.605, 9.795 and 9.2/Y=1.4 and X=9.2/Y=2.19 are blocked. ComputePenetration against jamb/header/floor contacts returned depths 0 to 0.000000954 m (floating-point contact tolerance, below 0.0001 m), with no material penetration. Keypad overlap query returned no neighboring collider penetration. These are Edit Mode queries, not player traversal or runtime input evidence.

Scene totals are **778 GameObjects / 2,358 components / 11 roots**: additions 35 GameObjects and 119 components, removals/replacements/reparenting zero. All original persistent object/component IDs remain. Existing record changes are confined to the Manager door's added component list and collider, Main Exit field ordering after inheritance, and child lists on DoorPlaceholders/InventoryCanvas. All original local transforms and unrelated component records remain unchanged. Main Exit retains its original five components and five reference targets.

Final production regression job 7b13232a762c4896ad0c9aeab4529fcf: **211/211 Edit Mode passed, 0 failed, 0 skipped**, 4.915756 s. This adds lost-display/button fail-closed checks and four disposable-preview authored-scene contract cases to the previous 205. No test failures occurred in these three implementation runs. A one-off MCP verification query initially failed to serialize Unity Vector3.normalized recursively; it was rerun with scalar/string output, without scene mutation. This was a tool-query output failure, not a gameplay or test failure.

## Checkpoint 4 complete — verification and preservation

Added KeypadRuntimeTests with **seven prepared, compiled, unexecuted Play Mode cases**: one native Access Card door initialization/retention/re-enable/reset case; two authoritative-password cases (seeds 0 and 64); two invalid-dependency cases (session and renderer); two authored-scene coroutine cases for native frame guards, owned button listeners, incomplete/wrong/retry/success, unscaled 0.75 s closure, modal input suppression, LateUpdate restoration and OnDisable cleanup. These extend the existing 21 runtime cases to 28 prepared cases. They use actual Awake/OnDisable or yielded frames rather than manually invoking lifecycle callbacks. They do not simulate physical E/Esc/F/mouse input; that remains manual QA. No Play Mode cases were executed during this implementation.

All 211 Edit Mode cases passed, including the original 165 unchanged cases and 46 feature cases. After adding runtime test source, compilation completed with zero Console errors. No tests were removed/weakened and no assembly definitions were changed. The fixture field setter now walks inherited private fields while retaining missing-field exceptions.

Compared every original persistent record/reference against the captured baseline: zero removed IDs; all 4,966 originally assigned serialized reference entries retain their original targets, including the original 32 gameplay targets. The only existing serialized record changes are the five approved records: two parent child lists, Manager door GameObject component list, its BoxCollider geometry and Main Exit component field ordering. Main Exit component 796729121 and script GUID 725c25f92c283304dad3f9103fe2e472 remain unchanged, with all five original targets and five original components. Scene YAML has zero duplicate object IDs; asset metadata scan has no missing metadata or duplicate GUIDs; no missing scripts found. Serialized block comparison confirms that apparent moved YAML blocks are reordered, not deletions.

SHA-256 comparison of all 377 originally tracked files found changes only in the five intended tracked files; the remaining 372 hashes are unchanged. This includes randomization code/catalogue/ApprovedSeedPool, gameplay assets, materials, lights/settings, packages, AGENTS.md, GDD and previous development logs. All original object poses/component configurations outside the whitelist are preserved. No new materials, packages, assets outside the new code/test metadata, or scene roots were introduced.

Read-only current-generator previews retain versions **2/3/3**, scenario **DepartmentCrossReferenceDemo** and these passwords:

| Development seed | Manager password |
|---|---|
| 0 | 2051 |
| 1 | 7577 |
| 5 | 8073 |
| 9 | 4915 |
| 64 | 0578 |

Existing generation regression checks passed; no generation/stream/placement code changed. Authored mode remains Development Candidate / Seed 0. Authored positions remain AccessCardObject (3, 0.755, 1.75), DrawerKeyObject (3.1, 0.76, -2.65), SecurityMemoObject (-5.65, 1.203, 2.2). Drawer remains locked/closed and Drawer Note inactive; no generated clue text is persisted. Both doors are locked with renderer/collider enabled, keypad panel inactive. OfficeScene is saved with isDirty=false; Unity idle Edit Mode, no pending compilation/reload/import. Twenty existing world point lights are preserved.

Current Console inspection: **0 errors, 33 warnings** retained without clearing: 27 expected negative-test warnings across the three Edit Mode runs (12 missing-door bindings, 3 drawer, 3 unavailable inspection clues, 3 failed inspection initialization and 6 strict-prefab validation warnings), plus 6 MCP WebSocket transport warnings. No unexpected gameplay/compiler warning was identified. MCP query serialization failure above is recorded separately as a tool response.

Final intended working tree: **30 files — 5 modified, 25 new**. Modified: OfficeScene.unity; ItemInspectionController.cs (disabled direct-request guard only); LockedDoorInteractable.cs; StartupFixture.cs; design-decision-log.md (DD-002 appended). New: LockableDoor; four keypad classes; three Edit Mode test files; one Play Mode test file; DoorFixture/KeypadFixture; their Unity metadata and two folder metadata; this log. No Git write operations performed. Git diff --check reports 48 Unity-generated blank serialized field trailing spaces (47 m_Name, one empty m_text); preserve Unity-generated formatting rather than hand-editing scene YAML. Known global-ignore permission warning remains unchanged.

Final saved OfficeScene SHA-256: `466B3723DC8403DB566B5B8B75523DAC6AEB29E3F2BD5D3F01B27F04BE0F8DA7`. New Manager door controller persistent component ID: 1199404978. Last Editor state check: idle Edit Mode, isDirty=false, no compilation/domain reload/import/asset watcher changes pending; generated inspection/directory text absent.

## Remaining limitations and targeted manual QA

Implementation and Edit Mode verification are complete; runtime feature acceptance is **not** claimed. Independent review was not invoked. Physical UI readability/clicking, E/Esc behavior, input restoration in the actual Game View and player traversal need approved runtime/manual verification. Full puzzle-chain solvability remains NotEvaluated; Approved Seed Pool is empty. Complete New Game/Restart coordination, computer/sliding puzzle, container, timer and completion remain deferred. ResetForRun is a future coordination hook, not a complete restart system. DD-001 is preserved historically; DD-002 records the approved relocation of future sliding verification to the Manager's Computer. GDD/roadmap synchronization remains separate.

Recommended next verification, after user authorization:

1. Execute all 28 prepared Play Mode cases and record actual results, expected warnings and authored scene restoration.
2. Seed 0: confirm locked doorway blocks walking/rays, approach keypad/press E, visible four-digit UI, movement/look/E/F/wheel blocked, HUD hidden and cursor usable.
3. Check incomplete input/retention, Clear, incorrect password/denial/cleared input, unlimited retries and Esc close without unlocking. Reopen starts empty; controls/cursor/HUD are restored.
4. Enter 2051 using buttons, observe Access Granted and disabled buttons, automatic closure after approximately 0.75 s, physical entry and repeated interaction feedback. Esc during success must not relock.
5. Seed 64: obtain/enter 0578 with the leading zero; verify both fragment puzzles and inspection remain usable before/after the keypad. Spot-check Access Card Main Exit rejection/unlock/retention after the inheritance migration.
6. Exit Play Mode, restore Seed 0 if changed and confirm authored locked doors, closed drawer, inactive note, closed keypad, original item poses and saved scene. Do not mark any of these manual checks passed until user confirmation.

## Authorized Play Mode verification — 25 December 2026

The user authorized the complete existing and new runtime suite. Pre-test branch remained feature/managers-office-keypad, with the intended 30-file scope (5 modified, 25 untracked). OfficeScene was saved, isDirty=false, idle Edit Mode, no compilation/reload/import pending. SHA-256 remained `466B3723DC8403DB566B5B8B75523DAC6AEB29E3F2BD5D3F01B27F04BE0F8DA7`. Captured hashes for all 402 tracked/untracked project files and complete scene identity/component/reference records before testing. Pre-test Console retained 0 errors / 33 warnings: 27 expected prior negative-test warnings and 6 MCP transport warnings. No manual Console clear was performed.

Main Exit pre-test GameObject 796729119 / component 796729121 / script GUID 725c25f92c283304dad3f9103fe2e472, with all five original targets: playerInventory 999779531, canonical requiredItem AccessCard GUID d25ccc24ae4d66c4cb3f34b1d01c2ee5, doorRenderer 796729122, blockingCollider 796729123, feedbackUI 1194622718. Manager door GameObject 1199404973 / KeypadDoorController 1199404978 remained locked with original mesh/material/parent. Both doors had enabled renderers/blocking colliders; drawer closed/locked, Drawer Note inactive, original authored item poses as recorded above.

Unity Test Framework job **061c8d974bab4c079a7d808cb2b036ab** discovered and executed **28 tests: 28 passed, 0 failed, 0 skipped**, reported test duration 1.8286623 s. Groups: Randomization Foundation 7/7; Key & Locked Drawer 6/6; Department Cross-reference 8/8; Keypad/shared doors 7/7. No failed tests, production corrections or regression reruns were necessary. Earlier checkpoint evidence remains historical; the seven formerly prepared keypad tests have now executed successfully. The earlier 211/211 Edit Mode result remains valid and was not rerun in this task.

### Actual automated coverage and boundaries

| Area | Runtime evidence | Remaining coverage limits |
|---|---|---|
| Shared doors | Native Awake initialization; authenticated unlock; renderer/collider transitions; repeated submission rejection; ResetForRun; Access Card door remains unlocked after disable/re-enable; missing renderer fails closed | Not every invalid-binding permutation is a runtime case; broader permutations passed earlier Edit Mode tests |
| Main Exit authentication | Production Access Card door class in isolated fixture rejects no selected item; canonical selected card unlocks; inventory count stays one | Wrong item, unselected card and same-ID/noncanonical asset covered by earlier Edit Mode cases, not this runtime case; actual scene Main Exit end-to-end interaction remains manual |
| Keypad authentication | Ready native sessions, seed 0/2051 and seed 64/0578; incomplete/wrong direct submissions rejected; missing session/binding stays closed | Keypad-specific not-ready/invalid-validation permutations, integer range and fifth-digit boundary remain earlier Edit Mode coverage |
| Authored UI | Real scene/frames; opening-frame rejection; owned Button.onClick callbacks; incomplete input retained, Clear, wrong rejection/clear, retry, grant, buttons disabled; native Update automatic close after 0.75 s deadline; no Time.timeScale change; reopening unlocked door rejected | No physical click/E/Esc injected; exact timing lower-bound tolerance not independently asserted; repeated world-interaction feedback still manual |
| Modal ownership | Movement/look/world interaction/inspection components disabled; direct inspection request rejected; Hotbar selection blocked; cursor unlocked/visible on open; native LateUpdate and OnDisable restore captured component states, including previously disabled movement; automatic closure restores Hotbar/HUD | Actual movement/look/E/F/wheel events, Esc path, cursor restoration after physical input and explicit destruction-while-open ownership assertion remain manual/unverified |
| Existing systems | Early native startup ordering; deterministic original item placement; invalid startup preserves poses and blocks input; memo placement and matching directory; leading-zero department code; repeated memo/note inspection and generated-content cleanup; key retention/open drawer/note pickup; full-inventory rejection and duplicate pickup guard | Physical player accessibility/readability and mouse inspection are not established by method-level automated checks; both doors' mutual runtime independence is not explicitly asserted |

Authored-scene modal cases yield actual frames and run native Update/LateUpdate/OnDisable; initialization cases activate inactive fixtures so Unity executes native Awake. Test callbacks may call production methods via reflection to bridge existing assemblies; they are not physical player-input tests. Fixture/scene teardown executes cleanup, but this alone does not establish every destruction/cursor edge case.

### Console classification

Post-run Console contained **7 Error entries and 1 Warning entry**, all expected and asserted using LogAssert.Expect: one missing Department Directory error, two invalid Department Directory binding/configuration errors, four invalid Spawn Point binding/pose errors and one invalid LockableDoor binding warning. These are deliberate negative-test outcomes, not unexpected runtime or compilation failures. **Unexpected errors: 0; unexpected warnings: 0.** No MCP transport warnings remained in the post-run entries; the six pre-test transport warnings are recorded above. The test runner replaced the prior displayed log set during execution; this task did not manually clear or suppress Console messages.

### Post-test restoration and file audit

Unity returned to idle Edit Mode with OfficeScene active/saved, isDirty=false, no compilation/domain reload/import/asset watcher changes pending. Scene file SHA-256 matches the pre-test value exactly. All 402 project file hashes matched before the documentation update; no source, scene, settings or asset changes were needed. The only task edit is this appended development-log result and its current status line. Git scope remains **30 files: 5 modified / 25 new**, with no added paths, staging or other Git writes. Known global-ignore permission warning remains untouched.

All persistent IDs and serialized reference targets match pre-test, including Main Exit's component/script/five targets and the original 32 gameplay targets. No objects/components were added/removed by testing. Totals remain **778 GameObjects / 2,358 components / 11 roots**. The live comparison found only a TextMeshPro internal m_TextStyleHashCode cache reset (-1183493901 to 0) on the 16 keypad UI labels after scene reload; text/font/layout/references were unchanged, scene was not dirty and disk bytes were unchanged. No cache normalization was saved or manually applied.

Both doors are locked with renderers/colliders enabled; Manager door active; keypad panel inactive; drawer closed/locked; Drawer Note inactive. All authored item transforms match the pre-test snapshot, including Access Card (3, 0.755, 1.75), Drawer Key (3.1, 0.76, -2.65), Security Memo (-5.65, 1.203, 2.2). No runtime-generated inspection/directory text remains. Development Candidate / Seed 0, catalogue, versions 2/3/3 and DepartmentCrossReferenceDemo are preserved; read-only previews retain passwords 2051/7577/8073/4915/0578 for seeds 0/1/5/9/64 respectively.

**Ready for user-performed manual gameplay QA.** The physical checks listed above remain pending; no manual checks are marked passed. Independent Code Review was not performed. Full puzzle-chain solvability remains NotEvaluated; future systems and empty Approved Seed Pool limitations remain unchanged. No subagents or Git/GitHub write operations were used.

## Independent reviews and sandbox compatibility resolution

Both configured native agents, `code-reviewer` and `qa-tester`, subsequently completed independent incremental reviews in parallel. Neither received the other's findings before completion. Both reported **zero actionable P0–P3 defects**. They inspected actual modified/untracked implementation, tests, relevant scene changes and affected dependencies relative to main/HEAD/merge base `4a16a7363ce7ddad6b74af61925da1d9c4a8fb6f`. They inspected prior test results; neither executed fresh tests or gameplay. Original reports are preserved separately in [Code Review](../reviews/managers-office-keypad-code-review.md) and [QA Review](../reviews/managers-office-keypad-qa.md), followed by clearly separated subsequent manual evidence.

The enforced-isolation requirement originated in commit `8f005ea476bbd5372c9b78f13ffef6ce60f0d8e6`. The current workspace-write parent session exposes no per-agent sandbox or tool-exclusion controls. Earlier saved reviews disclosed inherited permissions without separately enforced isolation; no Codex capability regression was established. The user authorized narrow changes to AGENTS.md, .codex/agents/code-reviewer.toml and .codex/agents/qa-tester.toml. The instructions prefer enforced isolation when available and otherwise permit explicitly authorized instruction-constrained read-only reviews, with disclosure and preservation checks. Both native roles loaded the revised instructions.

These reviews used **instruction-constrained restrictions, not enforced filesystem isolation**. Both agents used only read-only file/Git inspection; no code/test/document/asset/scene edits, saves, Play Mode, test runs, mutating MCP calls, Git writes, corrections or delegation. All **402 captured project-file hashes matched before/after both reviews**. OfficeScene remained saved/idle Edit Mode, isDirty=false, no compilation/reload/import pending. No global sandbox, operating-system permission or approval policy changed. The three project instruction changes are separate from gameplay in the proposed commit plan below.

The agents found the shared door abstraction justified, authentication separated and encapsulated, inherited serialization preserved, and no need for a broader framework or composition refactor. Their overlapping observations were verification gaps rather than demonstrated production defects: destruction while modal ownership is held, explicit runtime post-close cursor assertions, mutual-door assertions, exact lower-bound closure timing and Inventory/feedback identity precision in the migration test. Parent inspection confirmed those gaps. No corrections were implemented. Subsequent manual evidence addresses physical compatibility/door independence but does not add automated assertions or prove every lifecycle edge case.

## Final user-performed manual gameplay QA

Recorded on 25 December 2026 from actual results supplied and confirmed by the user. Codex did not perform these manual tests. All planned stages are complete; one original observation remains pending Windows Build verification. Earlier pending/not-performed statements above describe the historical checkpoint/review handoffs and are preserved rather than rewritten.

### Part A — Initial state and keypad interaction

**Seed 0: 8/8 passed.** Verified initial player control, locked door state, physical blocking, door edge blocking, keypad placement, interaction prompt, E interaction and absence of unexpected Console messages.

### Part B — Modal UI and input isolation

**Seed 0: 17/18 passed; one original failed observation pending standalone Windows Build verification.** All checks passed except item 11, immediate cursor hiding and locking after Esc closure. The user observed that the cursor remained visible after closing the keypad using Esc inside Unity Editor. A supplementary check found that clicking Game View caused the cursor to disappear.

Part C subsequently confirmed automatic UI closure with cursor hiding/locking **without an additional Game View click**. This supplementary evidence supports a **suspected Editor-specific cursor capture observation**, but its cause is not conclusively established. Preserve the original failed observation; it is not an unconditional pass. No production correction was made. Standalone Windows Build verification remains pending.

### Part C — Password validation

**Seed 0, password 2051: 22/22 passed.** Verified empty/incomplete input rejection; partial input retention; Clear; four-digit limit; incorrect rejection; clearing after denial; repeated retries; correct acceptance; Access Granted feedback; disabled buttons after success; automatic closure; cursor hiding/locking without an additional click; restored player control; physical traversal; repeated interaction after unlocking; no unexpected Console messages.

### Part D — Puzzle compatibility and door independence

**Seed 0: 17/17 passed.** Verified Main Exit remains locked after Manager's Office unlocking; Security Memo pickup/inspection with Operations hint; Department Directory code 20; Drawer Key pickup; locked drawer unlocking; Drawer Note inspection displaying 51; Access Card pickup; incorrect selected-item rejection at Main Exit; canonical Access Card unlocking; Main Exit traversal; card retention and unchanged selection; Manager's Office remains unlocked after Main Exit unlocking; repeated keypad interaction; no unexpected Console messages.

This is **compatibility and door independence testing**, not a complete intended-order puzzle-chain playthrough. The known keypad password was entered before its clues were collected. Manual evidence now supports mutual door independence, while a dedicated combined automated assertion remains absent.

### Part E — Leading-zero password

**Seed 64, password 0578: 14/14 passed.** Verified fresh scene initialization; both doors initially locked; inventory cleared; empty keypad input; three-digit 578 rejected as incomplete; Clear; leading zero displayed; complete 0578 preserved; correct acceptance; automatic closure and control restoration; Manager's Office traversal; Main Exit remains locked; no unexpected Console messages.

Fresh scene loading resets the authored run state; this does **not** establish an implemented New Game or Restart lifecycle.

### Part F — Scene restoration

**8/8 passed, user-reported.** Unity exited Play Mode; Development Candidate Seed restored to 0; Manager's Office door and Main Exit returned to their initial locked states; drawer closed and Drawer Note inactive; keypad UI initially closed; OfficeScene saved with Ctrl+S; no unexpected Console errors or warnings. Separate current-state checks below verify the saved result.

### Final verification totals and acceptance

| Verification type | Passed | Total | Remaining status |
|---|---:|---:|---|
| Edit Mode automated | 211 | 211 | 0 failed, 0 skipped; previously executed |
| Play Mode automated | 28 | 28 | 0 failed, 0 skipped; previously executed |
| All automated tests | 239 | 239 | No production corrections during Play Mode testing |
| User-performed manual gameplay QA | 86 | 87 | Original Part B item 11 observation pending Windows Build |
| Combined automated/manual verification | 325 | 326 | One pending observation; not an unconditional 326/326 pass |

The user completed all planned manual stages and accepted the feature with the documented pending observation. **No confirmed production defect requires correction.** This does not claim complete game progression or release readiness. Historical tool-query failure, negative-test messages, warnings, checkpoints and earlier pending evidence remain intact above. AI assistance covered implementation, automated execution, static preservation checks and independent reviews; physical manual results were supplied by the user.

## Final saved-state and repository preservation audit

Read-only final audit after the user's Ctrl+S found the correct feature/managers-office-keypad branch; OfficeScene active/saved with **isDirty=false**, Unity idle Edit Mode, no pending compilation/domain reload/import/refresh/asset watcher changes. Current Console returned **0 errors and 0 warnings**, without clearing it or rerunning tests. The earlier expected negative-test/MCP warnings remain recorded historically above.

OfficeScene SHA-256 is still `466B3723DC8403DB566B5B8B75523DAC6AEB29E3F2BD5D3F01B27F04BE0F8DA7`, exactly matching the recorded post-implementation baseline. All captured live identity/component/hierarchy/serialized-reference records match that baseline with **zero changed or removed records** in this final comparison. All 402 project-file hashes matched the post-review capture before this documentation finalization; the user's save introduced no scene or other file changes.

Scene totals remain **778 GameObjects / 2,358 components / 11 roots**. Both doors authored locked, renderer/collider enabled, Manager door active; drawer locked/closed; Drawer Note inactive; keypad panel inactive; no generated inspection/directory text or missing scripts. Authored item poses are unchanged: Access Card (3, 0.755, 1.75), Drawer Key (3.1, 0.76, -2.65), Security Memo (-5.65, 1.203, 2.2).

Main Exit component 796729121 and script GUID 725c25f92c283304dad3f9103fe2e472 remain unchanged. Its five targets remain Inventory 999779531, canonical AccessCard GUID d25ccc24ae4d66c4cb3f34b1d01c2ee5, Renderer 796729122, Collider 796729123 and feedback 1194622718. All original gameplay-reference targets remain preserved. Development Candidate / Seed 0, versions **2/3/3**, **DepartmentCrossReferenceDemo**, generator/catalogue and placements remain unchanged. A read-only current generator preview confirms seed 0 password 2051; no generation rules or assets were changed.

Unity metadata scan found no missing metadata or duplicate GUIDs; scene scan found no duplicate IDs. DD-001's original text is unchanged and DD-002 remains correctly appended, including the future computer/sliding-puzzle relocation. An initial preservation text comparison used the default shell encoding; explicit UTF-8 comparison confirmed the complete original design-decision text is an unchanged prefix, and Git diff shows append-only DD-002. No GDD/roadmap edits were made.

Git diff --check reports the known **48 Unity-generated blank-field trailing spaces: 47 m_Name, one m_text**. They remain preserved; no other diff-check issues were reported. The known global-ignore permission warning remains untouched. Final intended scope is **35 files: 8 modified / 27 new**. The increase from 33 files after review is exactly the two authorized review reports. Only this existing untracked log and the two new reports are changed/created by this final documentation task. Production code, tests, scene, settings, packages, materials and prior logs are unchanged.

## Proposed commit separation — not staged or committed

### Commit 1 — 3 modified files

Proposed message: `Update agent review instructions for sandbox compatibility`

```text
AGENTS.md
.codex/agents/code-reviewer.toml
.codex/agents/qa-tester.toml
```

### Commit 2 — 32 files (5 modified, 27 new)

Proposed message: `Implement manager's office keypad and shared door architecture`

```text
Assets/Scenes/OfficeScene.unity
Assets/Scripts/ItemInspectionController.cs
Assets/Scripts/LockedDoorInteractable.cs
Assets/Scripts/Puzzles/Doors.meta
Assets/Scripts/Puzzles/Doors/LockableDoor.cs
Assets/Scripts/Puzzles/Doors/LockableDoor.cs.meta
Assets/Scripts/Puzzles/Keypad.meta
Assets/Scripts/Puzzles/Keypad/KeypadDoorController.cs
Assets/Scripts/Puzzles/Keypad/KeypadDoorController.cs.meta
Assets/Scripts/Puzzles/Keypad/KeypadInputBuffer.cs
Assets/Scripts/Puzzles/Keypad/KeypadInputBuffer.cs.meta
Assets/Scripts/Puzzles/Keypad/KeypadInteractable.cs
Assets/Scripts/Puzzles/Keypad/KeypadInteractable.cs.meta
Assets/Scripts/Puzzles/Keypad/KeypadUIController.cs
Assets/Scripts/Puzzles/Keypad/KeypadUIController.cs.meta
Assets/Tests/EditMode/Randomization/KeypadCoreTests.cs
Assets/Tests/EditMode/Randomization/KeypadCoreTests.cs.meta
Assets/Tests/EditMode/Randomization/KeypadInteractionTests.cs
Assets/Tests/EditMode/Randomization/KeypadInteractionTests.cs.meta
Assets/Tests/EditMode/Randomization/KeypadSceneTests.cs
Assets/Tests/EditMode/Randomization/KeypadSceneTests.cs.meta
Assets/Tests/PlayMode/Randomization/KeypadRuntimeTests.cs
Assets/Tests/PlayMode/Randomization/KeypadRuntimeTests.cs.meta
Assets/Tests/Support/Randomization/DoorFixture.cs
Assets/Tests/Support/Randomization/DoorFixture.cs.meta
Assets/Tests/Support/Randomization/KeypadFixture.cs
Assets/Tests/Support/Randomization/KeypadFixture.cs.meta
Assets/Tests/Support/Randomization/StartupFixture.cs
docs/design-decision-log.md
docs/development-logs/managers-office-keypad.md
docs/reviews/managers-office-keypad-code-review.md
docs/reviews/managers-office-keypad-qa.md
```

Both messages/scopes remain proposals pending explicit Git approval and message confirmation. No staging, commit, push or other Git/GitHub write operations were performed.

## Final remaining limitations

- Esc cursor observation is pending standalone Windows Build verification; Editor-specific cause remains unconfirmed.
- Destruction while modal ownership is held is not explicitly runtime-tested.
- Exact lower-bound auto-close timing is not independently asserted.
- Migration tests do not pin original Inventory/feedback target identities, although preservation captures confirm them.
- Independent reviews were instruction-constrained, without enforced filesystem isolation.
- Full puzzle-chain solvability remains **NotEvaluated** and Approved Seed Pool remains empty.
- Future computer/sliding puzzle, locked container, full completion/timer/menu and complete New Game/Restart systems remain unimplemented; GDD/roadmap synchronization and standalone build verification are separate work.

Ready for the user's commit-and-push approval with these limitations retained. Do not silently convert the pending observation into a pass or change production code to address an unconfirmed cause.
