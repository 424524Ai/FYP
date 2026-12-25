# Manager's Office Keypad — Independent Code Review

## Provenance

The original report below was returned by the configured native `code-reviewer` agent on 25 December 2026. It ran independently in parallel with `qa-tester`; neither received the other's findings before completion. The parent saves the report now under explicit user authorization. Subsequent manual QA is recorded separately after the original report and does not retroactively expand the agent's work.

## Original independent report

# Code Review — Incremental

## Review snapshot

- **Date:** 25 December 2026.
- **Branch:** `feature/managers-office-keypad`.
- **Comparison base:** `main`, HEAD and merge base are `4a16a7363ce7ddad6b74af61925da1d9c4a8fb6f`.
- **Reviewed implementation:** The current working-tree feature changes: five modified files and 25 untracked files, including code, tests, metadata, OfficeScene and feature documentation. These changes are not represented by the committed SHA alone.
- **Separate instruction changes:** The three user-authorized review-permission changes were inspected as authorization context, not keypad implementation changes.
- **Execution mode:** **Instruction-constrained read-only review in the existing workspace-write session.** The updated native code-reviewer role loaded successfully. This was not enforced filesystem-level isolation.
- **Operations:** Read-only file and authorized Git inspection. No files written, Unity operations, compilation, tests, Play Mode, Git writes, external mutations or delegation.

## Findings

**No actionable P0, P1, P2 or P3 defects were confirmed within the approved incremental scope.**

This conclusion is limited to static inspection and the supplied test evidence. It does not establish physical input correctness, full runtime lifecycle coverage or user acceptance.

## Architecture and implementation assessment

### Shared door abstraction

`LockableDoor` is an appropriate, narrowly scoped abstraction for the two current door types.

- Private serialized renderer/collider ownership and nonserialized runtime unlock state are centralized.
- `TryUnlockDoor()` remains protected, so callers cannot bypass authentication through a public shared unlock operation.
- `ResetForRun()` relocks rather than authenticates, returns binding validity and does not claim complete run-reset integration.
- Native initialization occurs in `Awake`; there is no `OnEnable` reset that would unintentionally relock an already unlocked door.
- `HasValidDoorBindings()` rejects missing bindings, trigger colliders and references outside the door hierarchy.
- Authentication remains in each subclass: canonical selected-item identity for Main Exit; validated session password for the Manager door.
- The two subclasses maintain the shared state-transition contract. No concrete Liskov substitution issue was identified.
- Introducing composition or a broader lockable-object framework would not materially improve this implementation at its present scope.

Relevant locations: `LockableDoor.cs:7–37`, `LockedDoorInteractable.cs:11–26`, `KeypadDoorController.cs:11–25`.

### Password and input boundaries

`KeypadInputBuffer` accepts only integers 0–9, preserves leading zeros as string characters, limits length to four and clears explicitly. The door independently rejects malformed submissions and uses ordinal comparison against the authoritative ready session configuration.

No new password generation, mutable configuration state, placement restriction or random stream was introduced.

Relevant locations: `KeypadInputBuffer.cs:4–12`, `KeypadDoorController.cs:11–25`.

### Modal UI and lifecycle

The controller keeps UI presentation and its modal input ownership together without introducing another ongoing input manager.

- Opening validates dependencies before acquiring control ownership.
- Prior component, Hotbar, HUD, cursor and selection states are captured.
- Opening-frame callbacks are rejected.
- Normal closure restores controls in `LateUpdate`.
- `ownsInput` makes restoration idempotent.
- `OnDisable` hides the panel and restores ownership; `OnDestroy` performs safe repeated restoration and removes owned listeners.
- The following-frame cursor workaround yields to active inspection.
- No `Time.timeScale` modification is present.

Destruction while open is statically handled through `OnDisable` followed by idempotent `OnDestroy` cleanup. Its runtime correctness is not established by the current tests; no production defect was confirmed solely from that gap.

Relevant locations: `KeypadUIController.cs:48–87`, `123–168`.

The small temporary arrays and LINQ operations occur mainly around opening/restoration rather than every active Update. No meaningful allocation or runtime overhead defect was identified.

### Main Exit compatibility and serialization

Static scene-block comparison independently found:

- **Five changed existing serialized records:** the two approved parent child lists, Manager door component list, Manager collider and Main Exit component field ordering.
- **Zero removed serialized records.**
- **154 added serialized records:** consistent with 35 GameObjects and 119 components.
- **Zero duplicate scene record IDs.**
- Main Exit component `796729121` retains script GUID `725c25f92c283304dad3f9103fe2e472`.
- Its five serialized targets remain exactly:
  - Inventory `999779531`
  - Access Card asset GUID `d25ccc24ae4d66c4cb3f34b1d01c2ee5`
  - Renderer `796729122`
  - Collider `796729123`
  - Feedback `1194622718`
- The inherited fields retain their original serialized names and types.
- The existing Main Exit GameObject/component records are preserved; no replacement was introduced.
- The Manager door and keypad UI bind to their intended independent controller instances.

Canonical Access Card selection, rejection feedback, card retention and silent repeated interaction remain intact in the source.

## Coverage and affected dependencies

Reviewed:

- All five new production classes and their metadata.
- `LockedDoorInteractable` and its actual diff.
- The targeted `ItemInspectionController` disabled-call safeguard.
- `StartupFixture` inherited private-field lookup.
- New Edit Mode/Play Mode tests and supporting door/keypad fixtures.
- Relevant OfficeScene blocks, keypad UI bindings and Main Exit migration.
- Direct dependencies: player controls, world interaction, Inventory/Hotbar, inspection lifecycle, session readiness and configuration validation.
- Feature development log and DD-002 scope.

No changes were found in the targeted randomization, ItemData/prefab, package or ProjectSettings paths. Unrelated whole-project review and intentionally deferred features were excluded.

## Verification evidence

### Previously executed evidence inspected

The development log records:

- **211/211 Edit Mode tests passed**, zero failed/skipped.
- **28/28 Play Mode tests passed**, zero failed/skipped.
- Expected negative-test messages classified separately.
- Post-test scene hash preservation and saved idle Editor state.

These are prior executed results, not tests performed by this reviewer.

### Test quality observations and gaps

The suite has meaningful assertions for integer boundaries, leading zeros, malformed submissions, readiness failures, authenticated transitions, reset/re-enable behaviour, captured component states, listener duplication and authored-scene integration.

Remaining verification gaps include:

1. **Destruction while the modal is open:** no explicit runtime assertion of restored input/cursor after component or controller-object destruction.
2. **Mutual door independence:** no single runtime case authenticates one door and asserts the other door's state remains unchanged.
3. **Cursor restoration:** native modal tests assert cursor availability on opening, but do not comprehensively assert restoration under physical Esc/focus changes.
4. **Physical input/UI:** E, Esc, mouse clicking, F, scrolling, actual traversal and readability remain user QA.
5. `MainExitRetainsOriginalScriptAndFiveAssignedTargets()` checks Inventory/feedback as nonnull rather than pinning those two original identities. Actual preservation is established by the separate scene comparison and recorded migration evidence; this is a narrower test oracle, not a confirmed migration defect.

These are coverage limitations, not evidence that the corresponding behaviours fail. Passing counts do not eliminate them.

No compilation, tests, Unity queries or gameplay checks were executed during this review.

## Baseline finding updates

- **New actionable findings:** None confirmed.
- **Resolved/recurring findings:** No earlier keypad-specific independent review baseline exists.
- **Unchanged deferred work:** Full run lifecycle, computer/sliding puzzle, container, timer, completion, final seed approval and full solvability remain outside this review.

## Assessment

**No code-review blocker to beginning user-performed manual gameplay QA was identified.**

Prioritize physical keypad interaction, cursor/input restoration, locked-door traversal prevention, Main Exit compatibility and the two identified lifecycle/independence gaps. Additional architecture is not warranted by the inspected code.

No corrections were implemented and no review document was saved. Parent-owned before/after hashes and scene-state comparison remain the authoritative preservation audit for the dual-agent run.

---

## Parent follow-up — permission resolution and preservation

The original review ends above. The parent subsequently confirmed all **402 captured project-file hashes matched before/after both reviews**, including OfficeScene SHA-256 `466B3723DC8403DB566B5B8B75523DAC6AEB29E3F2BD5D3F01B27F04BE0F8DA7`. Unity remained idle Edit Mode, OfficeScene active/saved with isDirty=false, no compilation/reload/import pending. Neither agent modified files, scene state or Git state.

Enforced isolation requirements originated in commit `8f005ea476bbd5372c9b78f13ffef6ce60f0d8e6`. The current workspace-write native invocation lacks per-agent sandbox/tool-exclusion controls. Earlier saved reviews also disclosed inherited permissions without separately enforced isolation. The user authorized narrow changes to AGENTS.md and both project agent TOML files: prefer enforced isolation; otherwise permit explicitly authorized instruction-constrained read-only reviews with disclosure and preservation checks. Both native roles loaded those revised instructions. No global sandbox, operating-system permission or approval policy changed. These three instruction changes belong in a separate proposed commit from gameplay.

## Subsequent user-performed manual QA — separate evidence

The user later completed all planned manual stages: **86/87 passed**, with one original failed cursor observation pending standalone Windows Build verification. Together with the previously executed **239/239 automated tests**, combined verification is **325/326 passed**. No automated tests or agents were rerun to record this follow-up.

Part A 8/8; B 17/18; C 22/22; D 17/17; E 14/14; F 8/8. Part B item 11 observed a visible cursor after Esc closure in Unity Editor; clicking Game View hid it. Part C automatic closure hid/locked the cursor without an additional click. An Editor-specific cause is suspected, not established. The original observation is not converted into a pass.

Part D supplies manual compatibility and mutual-door-independence evidence in both directions. It is not a complete intended-order puzzle-chain playthrough: the known keypad password was entered before collecting its clues. Seed 64 verifies password 0578, leading-zero presentation and fresh scene initialization; this does not establish a complete New Game/Restart system. Detailed user results and the final preservation audit are in [the development log](../development-logs/managers-office-keypad.md).

No confirmed production defect requires correction. Remaining limitations include the Esc observation, destruction while modal ownership is held not explicitly runtime-tested, exact lower-bound closure timing, migration test precision, instruction-constrained review isolation, full solvability NotEvaluated, empty Approved Seed Pool and deferred computer/container/complete restart systems. The original independent conclusion remains unchanged; subsequent manual evidence was supplied by the user, not performed by the reviewer or Codex.
