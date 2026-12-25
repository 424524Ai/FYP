# Manager's Office Keypad — Independent QA Review

## Provenance

The original report below was returned by the configured native `qa-tester` agent on 25 December 2026. It ran independently in parallel with `code-reviewer`; neither received the other's findings before completion. The parent saves it now with explicit user authorization. Follow-up manual evidence appears separately after the original assessment and does not represent fresh agent testing.

## Original independent report

# QA Assessment — Incremental

## Snapshot and authorization

- **Date:** 25 December 2026.
- **Branch:** `feature/managers-office-keypad`.
- **Comparison base:** `main` / HEAD / merge base `4a16a7363ce7ddad6b74af61925da1d9c4a8fb6f`.
- **Reviewed implementation:** five modified tracked feature files, all 25 untracked feature files, relevant scene changes and affected gameplay dependencies. The three separately authorized review-instruction changes were treated as permission context.
- **Mode:** **Instruction-constrained read-only review**, explicitly authorized because enforced per-agent isolation is unavailable. This is **not filesystem-level isolation**.
- The revised native QA role loaded successfully. I used filesystem reads and explicitly authorized Git reads only. No tests, Unity operations, file changes or report saving were performed.

Requirements came from the approved keypad implementation, current source/tests and `docs/development-logs/managers-office-keypad.md`.

## Requirement coverage

“Pass” below means supported by static inspection and/or the **previously executed** test evidence—not a fresh test run by this reviewer.

| Test ID | Requirement/scenario | Method | Result | Evidence |
|---|---|---|---|---|
| QA-K01 | Locked initialization and physical door transitions | Static + recorded native tests | Pass | `LockableDoor.cs:11–37`; authenticated unlock, reset and renderer/collider assertions |
| QA-K02 | Repeated unlock protection and re-enable preservation | Static + recorded tests | Pass | Instance-owned `IsUnlocked`; no `OnEnable` reset; native Access Card door re-enable case |
| QA-K03 | Missing/invalid bindings fail closed | Static + recorded Edit/Play tests | Pass | Base validates ownership/non-trigger collider; reset returns failure; runtime missing-renderer case |
| QA-K04 | Canonical selected Access Card and retention | Static + recorded tests | Pass | Asset-identity comparison retained; Edit Mode covers wrong/unselected/noncanonical item; native test covers missing/correct card and retention |
| QA-K05 | Integer boundaries, four-digit limit, leading zeros | Static + recorded tests | Pass | Buffer range checks; Edit Mode boundary cases; native password `0578` accepted |
| QA-K06 | Malformed/incomplete/wrong password rejection | Static + recorded tests | Pass | Independent ASCII validation and ordinal comparison; incomplete/wrong runtime assertions |
| QA-K07 | Readiness and validation gating | Static + recorded tests | Pass | `KeypadDoorController.IsAvailable`; Edit Mode invalid-ready/config/version cases; native missing-session case |
| QA-K08 | Clear, retry, grant feedback and automatic closure | Static + recorded authored-scene test | Pass | Button callbacks, feedback assertions, disabled buttons and native frame-based closure |
| QA-K09 | Movement/look/interaction/inspection/Hotbar isolation | Static + recorded tests | Pass | Four components disabled; direct inspection blocked; Hotbar flag suppressed/restored |
| QA-K10 | LateUpdate and disable restoration | Static + recorded native test | Pass | Captured component states restored, including initially disabled movement |
| QA-K11 | Physical E/Esc/F/mouse/wheel behaviour and cursor restoration | Not exercised physically | Not Run | Runtime tests call methods/listeners; no physical input injection |
| QA-K12 | Destruction **while open** | Static cleanup inspection only | Not Run | No explicit destruction-while-open assertion |
| QA-K13 | Mutual independence of both doors in one run | Static reference/state inspection | Not Run | Separate instance state and bindings support independence; no two-door runtime assertion |
| QA-K14 | Existing randomization, drawer and inspection compatibility | Existing source and recorded regression results | Pass | Retained 21 runtime cases; randomization implementation unchanged |
| QA-K15 | Readability, clickable layout and doorway traversal | Static geometry evidence only | Not Run | Requires user gameplay QA |

## Defects

**No confirmed actionable P0–P3 defect identified within the approved incremental scope.**

In particular, I did **not** establish a destruction-while-open defect:

- `OnDisable()` calls `Hide()` and `RestoreInput()`.
- `RestoreInput()` consumes `ownsInput` before restoring controls, making the subsequent `OnDestroy()` call idempotent.
- `OnDestroy()` removes only registered owned listeners.
- Missing Unity-object references are checked during restoration/removal.

This supports the intended cleanup path statically. It does not replace an explicit runtime assertion.

Likewise, mutual door independence has supporting static evidence:

- Unlock state is an instance property, not static.
- Main Exit and Manager door have different renderer/collider references.
- Password authentication does not reference Main Exit.
- Access Card authentication does not reference the keypad door.

## Regression results

No regression suites were rerun during review.

Existing recorded evidence is **211/211 Edit Mode** and **28/28 Play Mode**, with zero failures/skips. The test definitions support the documented distinction between:

- Isolated native initialization cases.
- Authored-scene frame-based modal cases.
- Method-level assertions.
- Unperformed physical gameplay checks.

The inherited private-field setter walks `BaseType` using `DeclaredOnly` and retains its missing-field exception. Inactive fixture setup supplies dependencies before native initialization; synchronous incomplete fixtures are deactivated before yielding into ordinary gameplay updates.

Read-only scene comparison against `main` found:

- No deleted old serialized records.
- 154 new records.
- Five modified old records, matching approved scene scope.
- No duplicate scene IDs.
- Original Main Exit component/script and five reference targets preserved.

Scene SHA-256 observed:  
`466B3723DC8403DB566B5B8B75523DAC6AEB29E3F2BD5D3F01B27F04BE0F8DA7`

## Verification evidence

- **Automated test-runner results:** Prior parent-executed results and development-log evidence inspected; no fresh execution.
- **Scripted Unity MCP checks:** None performed by this reviewer.
- **Agent-observed gameplay:** None.
- **User-reported manual results:** Keypad feature manual QA remains pending.
- **Static assessment:** Scoped production code, tests, fixtures, relevant scene records/metadata and direct dependencies inspected.

Expected negative-test errors/warnings are documented separately from unexpected runtime failures. Passing test counts are not treated as complete gameplay acceptance.

## Blocked and not-run checks

No remaining permission blocker prevented this instruction-constrained review.

Coverage limitations:

1. **Destruction while open:** Current runtime teardown closes the modal before unloading (`KeypadRuntimeTests.cs:29–33`). This does not test destruction while ownership is still held.
2. **Cursor restoration:** Native modal tests assert cursor state on opening, but do not assert the captured lock/visibility values after closure. Teardown explicitly restores the cursor (`:35`), which could conceal a restoration regression.
3. **Mutual door independence:** No test unlocks/resets each door while asserting the other door's unchanged state.
4. **Exact auto-close timing:** The test checks closure after 0.8 seconds; it does not independently establish a lower-bound tolerance around 0.75 seconds.
5. **Migration assertions:** The scene test checks all five references are non-null, but exact target identity assertions cover only the ItemData, renderer and collider. The parent's separate preservation capture supplies stronger evidence for Inventory/feedback targets.

These are **verification gaps, not confirmed production defects**. Focused future assertions would improve regression protection without changing architecture.

## Manual test handoff

1. Seed 0: physically approach the locked door/keypad; verify blocking, E opening and readable/clickable UI.
2. Verify movement, look, E/F interaction and wheel selection are suppressed; Esc closes without unlocking and restores cursor/HUD/controls.
3. Verify incomplete input retention, Clear, incorrect rejection/clearing, retry and successful `2051`.
4. Observe granted feedback, disabled buttons, automatic closure, physical entry and repeated-world-interaction feedback.
5. Seed 64: enter `0578` through the UI and verify leading-zero handling.
6. Verify Main Exit remains locked after Manager door unlocking; wrong selected item is rejected and selected canonical Access Card unlocks without consumption.
7. Confirm existing inspection/drawer gameplay remains usable and authored state returns after Play Mode.
8. Under a separately authorized lifecycle test, destroy the open controller/its UI hierarchy while gameplay objects survive and assert restoration/listener cleanup.

## Assessment

**Ready for user-performed manual gameplay QA.** No confirmed defect requires production correction based on this independent assessment.

Feature acceptance remains pending physical input/readability/traversal verification. Explicit destruction-while-open, cursor-restoration and two-door-independence assertions would strengthen automated coverage. No architecture expansion is needed to address those gaps.

All operations by this reviewer remained read-only; the parent's before/after hash and Unity-state comparison is the final preservation check.

---

## Parent follow-up — permission resolution and preservation

The original assessment ends above. Both configured native agents completed independently in parallel under the user-authorized instruction-constrained fallback. The parent confirmed all **402 project-file hashes matched before/after the reviews**, unchanged saved OfficeScene hash, idle Edit Mode, isDirty=false and no pending compilation/reload/import. Neither agent wrote files or changed Unity/Git state.

The strict isolation requirement originated in commit `8f005ea476bbd5372c9b78f13ffef6ce60f0d8e6`. The current workspace-write invocation exposes no per-agent sandbox/tool-exclusion controls. The user authorized targeted project instruction changes in AGENTS.md and both agent TOML files, retaining read-only prohibitions and preferring enforced isolation when supported. Behavioural restrictions do not provide filesystem isolation. No global sandbox, operating-system permission or approval policy changes were made. Keep those three instruction files separate from gameplay in the proposed commit plan.

## Subsequent user-performed manual QA — separate follow-up

The original coverage table above remains the assessment at review time. It is not rewritten as though the agent performed subsequent gameplay. User-reported results are:

| Stage | Seed | Result | Follow-up evidence |
|---|---|---|---|
| A — Initial state/keypad interaction | 0 | 8/8 passed | Physical controls, locked/edge blocking, mounting/prompt/E and Console |
| B — Modal UI/input isolation | 0 | 17/18 passed; one observation pending Windows Build | Original item 11 cursor remained visible after Esc in Editor; Game View click hid it |
| C — Password validation | 0 / 2051 | 22/22 passed | Incomplete/wrong/retry/Clear/limit/grant/buttons/automatic closure; cursor hiding/locking without extra click; control restoration/traversal |
| D — Compatibility/door independence | 0 | 17/17 passed | Both fragment puzzles, selected-item rejection/card retention/selection, both doors remain independent |
| E — Leading zero | 64 / 0578 | 14/14 passed | Fresh scene state, 578 incomplete rejection, 0578 display/acceptance, traversal; Main Exit remains locked |
| F — Authored restoration | Restored 0 | 8/8 passed | Exited Play Mode, initial states restored, Ctrl+S, no unexpected Console messages |

Manual total **86/87 passed**, with one preserved original failed observation pending standalone Windows Build verification. Prior automated total **239/239 passed**; combined **325/326 passed**. The agents and Codex did not perform these manual checks. No automated tests were rerun to record the follow-up.

The Editor-specific cursor explanation is **suspected, not confirmed**. Part C's successful automatic cursor capture does not turn the Part B Esc observation into a pass. Manual door-independence evidence now exists, while an explicit combined automated assertion still does not. Part D was not an intended-order complete puzzle-chain playthrough because the known password was used before collecting clues. Fresh scene loading in Part E is not a complete New Game/Restart system.

No confirmed production defect requires correction. Destruction while modal ownership is held, exact lower-bound closure timing and migration test precision remain coverage limitations. Full puzzle-chain solvability remains NotEvaluated; the Approved Seed Pool is empty and future computer/container/complete restart systems remain unimplemented. See [the development log](../development-logs/managers-office-keypad.md) for detailed manual evidence and final preservation results.
