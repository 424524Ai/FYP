# Code Review — Incremental

## Review snapshot

- **Date:** 26 December 2026.
- **Branch:** `feature/managers-computer-logo-puzzle`.
- **Comparison base / current HEAD:** `61fa03163e203ab6bfe81eae8466322bde114ac2`.
- **Reviewed snapshot:** the complete uncommitted feature changes: **19 modified files and 35 new files**, including the untracked implementation, tests, metadata, logo and development log. This review is not limited to files represented by the base commit.
- **Requirements:** the six approved design decisions and the implementation approval supplied in the conversation.
- **Execution mode:** explicitly authorized **instruction-constrained read-only review** in the existing workspace-write session. This was **not filesystem-enforced read-only isolation**.
- Read AGENTS.md and `.codex/agents/code-reviewer.toml`. Used authorized Git reads and filesystem inspection only. No files, Unity state, tests, settings or Git state were modified; no additional agents were invoked.

## Findings

**No actionable P0–P3 defects identified in the reviewed feature scope.**

This conclusion is limited to the inspected incremental implementation and affected dependencies. It does not establish physical input correctness, visual acceptance, subjective difficulty or full puzzle-chain solvability.

## Coverage and affected dependencies

### Randomization, validation and configuration

Inspected:

- `Assets/Scripts/Randomization/Core/LogoPuzzleGenerator.cs`
- `LogoPuzzleValidator.cs`
- `LogoPuzzleConfiguration.cs`
- `SlidingPuzzleState.cs`
- Changes to `DeterministicRandom.cs`, `RunConfiguration.cs`, `RunConfigurationGenerator.cs`, `RunConfigurationValidator.cs` and `RunConfigurationExport.cs`.
- Empty `ApprovedSeedPool.asset` compatibility metadata.
- Core, compatibility, JSON and updated configuration tests.

The generation approach matches the approved contract:

- Stream **57** is isolated from streams **54–56**.
- Normal generation uses a fixed Up/Right/Down/Left neighbour order, 18 legal moves, no immediate reversal and at most 32 attempts.
- Four distinct fallback witnesses are retained; fallback selection uses the isolated deterministic RNG.
- Both normal candidates and fallbacks pass the independent validator before return.
- The validator checks the complete tile permutation, unsolved initial state, even inversion parity, Manhattan range **8–12**, bounded generation evidence, exactly 18 legal non-reversing witness moves and exact replay equivalence.
- A reversed valid witness establishes a solution path of at most 18 moves. The implementation and documentation appropriately avoid claiming an optimal solution distance.
- Initial cells and witnesses are defensively copied and exposed through read-only collections.
- Generator/Rules/Catalogue versions are **3/4/3**; scenario is `ManagersComputerLogoDemo`.
- Export includes the board and generation evidence while retaining full puzzle-chain solvability as `NotEvaluated`.

The unchanged legacy generation sequence and the pinned expected-value tests for seeds **0, 1, 5, 9 and 64** support preservation of passwords, department assignments and all three existing item placements. The compatibility tests compare against fixed pre-feature expectations rather than simply comparing the new generator to itself.

### Sliding puzzle state

`SlidingPuzzleState.cs:15–35` separates immutable initial data from mutable run progress. The inspected movement guard rejects invalid indices, empty-cell selection, non-adjacent movement and row wrapping. Reset copies the original layout. Completion is latched and blocks subsequent movement/reset.

State is prepared once for the current configuration; opening, closing and re-enabling the UI do not regenerate it. The controller’s preparation identity check supports progress retention without introducing a duplicate inventory or broader session framework.

### Reward presentation

`ComputerPuzzleController.cs:53–58` gates password access on a ready validated session, the prepared configuration identity, the unlocked Manager door and completed puzzle state.

`ComputerPuzzleUIController.cs:79–91` displays the existing configuration’s password directly as a string, without integer conversion. It clears reward text outside the completed view and contains no player-facing room, spawn point, container-location or seed formatter.

The leading-zero test supplies `"0005"` and checks the rendered reward text. No production formatting defect was identified.

### Unity startup and architecture

Inspected the computer controller/interactable/UI, targeted keypad change and affected `GameSessionManager` flow, along with existing input, inspection, spawner and door dependencies.

Responsibilities remain appropriately separated:

- `ComputerPuzzleController`: prepared configuration, mutable puzzle state, availability and reward gating.
- `ComputerPuzzleInteractable`: collider-local existing E interaction.
- `ComputerPuzzleUIController`: presentation, owned UI listeners and temporary captured input/cursor ownership.
- Pure C# puzzle classes: generation, validation and movement rules.

`GameSessionManager` preflights required computer bindings before placement, prepares computer state before publishing readiness, and clears failed preparation in the rejection path. The new initialization code uses explicit enabled/hierarchy checks rather than depending on default-order `OnEnable` callback completion.

`ComputerPuzzleUIController.cs:57–68, 96–128`:

- Captures the existing control, Hotbar, HUD, cursor and selection states.
- Blocks conflicting world/inspection ownership while open.
- Defers ordinary close restoration to LateUpdate.
- Restores captured values rather than unconditionally enabling controls.
- Cleans up disable/destruction paths idempotently.
- Adds/removes its own listeners.
- Leaves `Time.timeScale` unchanged.

The narrowly scoped keypad cursor guard yields while world interaction is disabled by another owner. It does not change keypad authentication or door behaviour. It should not be represented as a proven correction for the historical Editor Esc cursor observation.

No broad framework, unnecessary manager or unrelated production refactor was introduced.

### Scene, assets and metadata

Independently parsed the saved scene against the comparison base:

| Check | Static result |
|---|---|
| Removed original serialized records | **0** |
| Added serialized records | **155** |
| Modified original records | **5**, matching the approved integration |
| Duplicate scene IDs | **0** |
| Duplicate project asset GUIDs | **0** |
| Missing metadata for new Assets files | **0** |

The five changed original record IDs are:

- `2097144723`: existing computer Screen component list.
- `269102441`: GameSessionManager computer reference.
- `36281191`: InventoryCanvas child list.
- `894614075`: existing computer root component list.
- `1130818560`: existing Reception logo mounting transform child list.

All other original serialized records remain identical after line-ending normalization. No original record was deleted or replaced.

Saved OfficeScene SHA-256 matches the parent baseline:

`BF419C6A21E7E99CE2793845BA49FA3AF06B0B6CFF429C407B11F5BE30CE270C`

The existing screen receives its collider-local interactable without replacing its mesh/material identity. The Reception reference retains the existing mount. The single imported logo texture is reused, with uncompressed/no-mipmap/NPOT-preserving import settings.

`ComputerPuzzleUIController.cs:74–78` correctly maps tile identity to top-left row-major regions while accounting for Unity’s bottom-left UV origin. Mapping is independent of current board position. Runtime visual readability, seams and artwork suitability still require manual inspection.

## Verification evidence

### Previously executed evidence inspected

The parent supplied retained runner summaries, corroborated by the development log and inspected test definitions:

- **Edit Mode:** 281 passed, 0 failed, 0 skipped.  
  Job `91565dd615674ad7af33928d7d34d6a0`; duration 6.5966125 seconds.
- **Play Mode:** 39 passed, 0 failed, 0 skipped.  
  Job `0091aac27d944f6983b44cb276d47f6d`; duration 2.6422224 seconds.
- **Combined:** 320 automated cases passed.

No fresh compilation or test execution was performed by this reviewer.

The new runtime cases exercise actual early lifecycle callbacks, yielded frames, authored-scene integration, fail-closed binding rejection, movement/reset/resume/completion, password-only reward, destruction of the open component/UI hierarchy, disable cleanup and inspection handoff. They use production methods and button listeners rather than physical keyboard/mouse injection.

The Console evidence is consistent with the deliberate negative tests: **12 expected Error entries and one expected invalid-door-binding Warning**. No unexpected runtime failure was reported in the supplied run evidence.

### Coverage limitations

These are **non-blocking verification limitations**, not confirmed production defects:

- No dedicated leading-zero **reward Play Mode** case. Existing Edit Mode testing exercises the production reward formatting with `"0005"`; the runtime completion case exercises the same presentation path with the actual configuration password. Additional duplicate runtime coverage is reasonable future strengthening, but its absence does not establish a defect.
- No explicit same-frame keypad-to-computer handoff runtime assertion. Static ownership guards, retained keypad tests and the inspection/computer handoff test provide partial evidence.
- Invalid logo configuration rejection is covered in Edit Mode; new native computer startup failures primarily damage scene bindings.
- Physical E/Esc/mouse/wheel behaviour, computer reachability, tile/reference readability and subjective difficulty remain unverified.
- Historical Editor Esc cursor capture remains pending standalone Windows Build verification.
- No Locked Container consumer exists yet; the displayed password therefore does not complete intended progression.
- Full puzzle-chain solvability remains `NotEvaluated`; Approved Seed Pool remains empty.

## Baseline finding updates

- **New actionable findings:** none.
- **Resolved/recurring findings:** none established by this incremental review.
- **Unchanged documented limitations:** physical/manual acceptance, Windows cursor observation, incomplete later progression and instruction-constrained isolation.
- No previous finding was silently reclassified as passed.

## Assessment

**Ready to proceed to user-performed manual gameplay verification**, subject to the parent’s post-review preservation audit.

No corrective production change is recommended before manual QA based on this independent static review. Manual checks should concentrate on computer interaction reachability, real input/cursor transitions, all eight image regions and Reception reference readability, reset/resume/completion, password display and practical difficulty.

The review itself performed no project or Unity mutations. The parent retains responsibility for comparing its complete before/after hashes and live scene snapshots before writing the authorized review documentation.

---

## Parent preservation addendum — after both independent reports

The report above preserves the Code Reviewer’s independent assessment. Both configured native agents ran in parallel without receiving each other’s findings before completion. The native invocation interface provides no per-agent sandbox control; the user-authorized instruction-constrained fallback was used without changing configuration or platform policies.

Before writing either report, the parent confirmed that all **439 captured project-file hashes** matched, Git status was exactly unchanged, and the complete live scene snapshot was identical, including **5,587 assigned serialized reference entries**. Scene counts remained **815 GameObjects / 2,476 components / 11 roots**, isDirty=false. OfficeScene retained the SHA-256 above; Unity remained idle in Edit Mode with no compilation, reload, import, refresh or asset-watcher changes pending. Console entries were unchanged: 12 expected negative-test errors and one expected warning. No unapproved mutation was detected.

The parent checked the supporting core/controller/UI/test evidence and found no disagreement between the independent conclusions. Only the two authorized review reports and development log were written after that audit. These documentation additions were not part of the agents’ reviewed 54-file snapshot. No new tests, gameplay acceptance or corrections were performed; no Git writes occurred. Physical/visual QA and the documented limitations remain open.

---

## Final incremental follow-up — 30 December 2026

The following is the configured Code Reviewer's final independent assessment of the current feature. The 26 December report above remains historical evidence and has not been rewritten to cover subsequent refinements.

### Review snapshot

- **Date:** 30 December 2026.
- **Branch:** `feature/managers-computer-logo-puzzle`.
- **Main / HEAD / comparison base:** `61fa03163e203ab6bfe81eae8466322bde114ac2`.
- **Scope:** Complete current feature relative to `main`, including **19 modified and 37 new files**, untracked implementation/tests/assets, OfficeScene, documentation and affected dependencies. Additional attention was given to all subsequent UI refinements.
- **Historical review:** `docs/reviews/managers-computer-logo-puzzle-code-review.md`, dated 26 December 2026. Its conclusions were treated as historical context, not coverage of later changes.
- **Execution:** Configured `code-reviewer`, under expressly authorized **instruction-constrained read-only restrictions**. This was **not filesystem-enforced isolation**.
- Read AGENTS.md and `.codex/agents/code-reviewer.toml`. Used authorized filesystem/Git reads only. No Unity operations, test runs, compilation requests, file modifications, Git writes or additional agents.

### Findings

**No actionable P0–P3 defects identified in the current reviewed feature scope.**

No production correction or additional architectural change is recommended before the final preservation audit and commit-approval stage.

### Coverage and affected dependencies

#### Final button layout and view rendering

The current implementation satisfies the latest approved design:

- `ComputerPuzzleUIController.cs:23` has one serialized `exitX=230` setting.
- `FormerlySerializedAs("puzzleExitX")` preserves the previous same-type serialized setting.
- The obsolete `rewardExitX` setting is absent from both implementation and saved component.
- `ComputerPuzzleUIController.cs:81–104` sets Exit X unconditionally, rather than choosing a different completed-view coordinate.
- In the incomplete view, Reset X is `-exitX`; after completion Reset remains hidden.
- Y coordinates, button dimensions, text, appearance, listeners and Close behaviour remain unchanged.

Saved scene bindings identify the actual shared controls:

| Control | GameObject | RectTransform | Position | Size |
|---|---:|---:|---|---|
| Reset | 737111929 | 737111930 | (-230, -315) | 180 × 52 |
| Exit Terminal | 615713581 | 615713582 | (230, -315) | 220 × 52 |

Both share parent `1170765215` with centered anchors/pivots and unit scale. Their centers are symmetric around the board’s X=0 axis. Preserved unequal widths leave appropriate margins; no size change is needed for center alignment.

`ComputerSceneTests.AuthoredViewRenderingBalancesActualButtonsAndPreservesRewardExit` provides meaningful coverage beyond authored coordinates. It verifies actual serialized identities, deliberately supplies stale positions, invokes production `Render`, rebuilds layout and checks the pair before completion and the identical Exit position after completion. `ComputerInteractionTests.cs:20–40` also checks completion/reopening through the UI production path.

This addresses the earlier test-evidence weakness without requiring a new modal/UI framework. Historical failed visual verification should remain recorded; the latest user acceptance does not erase it.

#### Instructions and Reception reference

The excessive instruction object is absent. Branding, security heading, board, Reset/Exit, Esc instruction and gated reward presentation remain.

The Reception reference retains its existing mounting identity. Saved layout matches the approved larger vertical presentation:

- Board: **2.6 × 1.5 × 0.08 m**.
- Logo: **1.2 × 1.2 m**, centered.
- Company name: centered below the logo.
- Existing texture, material and font references preserved.

The canonical PNG hash remains:

`318480A6FBAA2191198A6AEF42075C0BC371757D0C2A30D60C7456CCCDF7DB19`

#### Generation, validation and state

Re-inspected the current core and integrations, rather than relying solely on the original report:

- Independent PCG32 stream **57**; streams **54–56** remain unchanged.
- Fixed neighbour ordering, 18 legal scramble moves, no immediate reversal and at most 32 attempts.
- Four deterministic fallback witnesses, all subject to independent validation.
- Complete permutation, parity, unsolved-state, Manhattan 8–12 and exact witness-replay checks.
- Defensive configuration copies/read-only collections.
- Separate mutable puzzle state, valid adjacent movement, exact reset and latched completion.
- Versions **3/4/3**, scenario `ManagersComputerLogoDemo`.
- Board/witness export retains full puzzle-chain solvability as `NotEvaluated`.

A valid reversed witness establishes a solution path of at most 18 moves. Neither scramble length nor Manhattan distance is incorrectly treated as an exact optimal solution distance.

Pinned legacy-value tests continue to compare against fixed pre-feature expectations for seeds 0, 1, 5, 9 and 64.

#### Reward, startup and modal architecture

The separation remains proportionate:

- Pure C# generation/validation/state.
- Controller-owned prepared configuration and run progress.
- Collider-local interactable.
- Focused presentation/modal ownership controller.

`ComputerPuzzleController.cs:20–57` retains ready-session/configuration identity, Manager-door and completion gating. Reward text continues to use the current password as a string, without location/seed/internal-ID disclosure.

`GameSessionManager.cs:52–64, 130–139` preflights and prepares the computer before item placement and readiness publication. Failure cleanup remains fail-closed.

`ComputerPuzzleUIController.cs:59–69, 111–140` still captures and restores previous input, Hotbar, HUD, cursor and selection states. Listener ownership and disable/destruction cleanup remain focused. No new input ownership or Time.timeScale changes were introduced by the refinements.

The targeted keypad coexistence guard remains separate from authentication. It is not proof of a fix for the historical Editor Esc cursor observation.

#### Scene and asset integrity

Independently parsed the current saved scene against `main`:

| Check | Result |
|---|---:|
| Original records removed | 0 |
| New records | 151 |
| Original records modified | 5 |
| Duplicate scene IDs | 0 |
| Unresolved local scene references | 0 |
| Asset metadata files examined | 210 |
| Duplicate GUIDs | 0 |
| Missing asset metadata | 0 |

The five modified original records remain the authorized screen/computer component lists, session reference, InventoryCanvas child list and Reception display transform.

Scene SHA-256 matches the parent baseline:

`3133506975D6B750629E586F4E9A887ED37C115C29FE658AEC370761C87836C5`

No original door, item, Spawn Point or unrelated room record was removed or replaced.

### Verification evidence

These are **previously executed results**, not tests run by this reviewer:

- Original complete suite: **281/281 Edit Mode**, **39/39 Play Mode**.
- Subsequent focused UI/scene suites: **19/19 passed** after the documented initial preview-coordinate test failure was corrected.
- Latest final-position focused run: **3/3 passed**, job `fef61e3c34d24c279fc98909caa03409`.

Repeated focused cases must not be added to the original totals as though they were distinct new test cases. The original complete runs also must not be described as fresh full-suite runs against every final refinement.

The user now confirms **8/8 final manual re-verification checks passed**, with no additional observed issues. Individual check descriptions were not supplied in the current approval; this report does not invent them or claim reviewer-observed gameplay.

The parent reports a saved idle scene, current clear Console and no pending compilation/reload/import. I did not independently execute Unity queries or compilation.

The log’s current summary still needs the authorized final documentation update to replace its outdated “pending re-verification” status. Historical pending/failure sections should remain intact. This is documentation finalization already assigned to the parent, not a new production defect.

### Baseline finding updates

- **New actionable findings:** none.
- **Recurring actionable findings:** none.
- **Current layout:** original asymmetry and view-specific exit movement have been addressed in code, scene assertions and production-render-path tests; final user re-verification is reported successful.
- **Unchanged limitations:** instruction-constrained isolation, standalone Windows Esc verification, missing Locked Container consumer, empty Approved Seed Pool and full puzzle-chain solvability `NotEvaluated`.

### Assessment

**Ready for the final preservation audit, documentation completion and explicit commit approval.**

No genuinely necessary additional automated test run was identified for this presentation-only follow-up given the targeted production-render-path assertions, retained historical regression evidence and final user-confirmed checks.

Optional future strengthening—such as a dedicated leading-zero reward Play Mode case or explicit same-frame keypad/computer handoff test—remains non-blocking. The existing leading-zero Edit Mode test exercises the production reward string path with `0005`; no formatting defect was found.

This recommendation is limited to the approved feature. It does not establish complete-game or standalone-build readiness. I made no project or Unity changes; the parent must complete its before/after preservation comparison before saving the authorized documentation.

### Parent final-review consolidation and preservation

Both final configured native agents completed independently in parallel without receiving the other's current findings. Their conclusions agree: no actionable P0–P3 defect, mandatory correction or genuinely required additional test before final audit/commit approval. The parent checked the current production Render and authored-view assertions; no disagreement or duplicate actionable finding required resolution. Documentation synchronization was completed after review, not treated as an implemented production fix.

Before writing this follow-up, all **441 project-file hashes** matched, Git status was exactly unchanged, and the complete live scene snapshot—including **5,579 assigned reference entries**—matched. Scene hash remained the value above, counts 814 GameObjects / 2473 components / 11 roots, isDirty=false. Unity remained idle in Edit Mode with no compilation, reload, import, refresh or external asset changes pending. Console was unchanged at zero errors/warnings. Versions 3/4/3 and ManagersComputerLogoDemo were retained. No agent or implementation mutation was detected. Only the parent appended the authorized review follow-ups and updated the development log. No tests, Play Mode, corrections or Git/GitHub writes occurred during this final review.
