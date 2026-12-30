# Escape the Office — Design Decision Log

This document records significant game design decisions, changes to previously approved designs, their rationale, and their impact on development.

---

## DD-001 — Improving Puzzle Depth and Environmental Integration

**Date:** 24 December 2026  
**Status:** Approved  
**Affected Features:** Inspection Clue Puzzle, Key & Locked Drawer System, Randomization System, Manager's Office Access

### Original Design

The original Manager's Office access puzzle consisted of two independent branches:

- The player finds and inspects a randomized Security Memo to obtain the first two digits of the access code.
- The player finds a randomized Drawer Key, unlocks a drawer, and inspects a Drawer Note to obtain the last two digits.

The player combines both password fragments to unlock the Manager's Office.

### Identified Design Problem

During the design review, it was identified that both branches relied primarily on finding objects and reading directly presented password fragments.

Although this supported exploration and deterministic randomization, it provided limited logical reasoning and puzzle-solving depth.

The two branches also offered similar gameplay experiences, reducing puzzle variety.

### Revised Design

The original two-branch progression structure is retained, but each branch introduces a distinct puzzle-solving mechanic.

#### Branch A — Cross-reference Puzzle

The player must:

1. Locate and collect the randomized Security Memo.
2. Inspect the memo to identify a target department.
3. Locate the Department Directory at Reception.
4. Match the target department to its internal department code.
5. Deduce the first two digits of the Manager's Office access code.

The Security Memo no longer directly reveals the numeric password fragment.

The target department and six unique department codes are generated deterministically from the current seed. The target department's code must match FirstTwoDigits.

The Department Directory remains in a fixed, accessible location at Reception.

#### Branch B — Company Logo Sliding Puzzle

The player must:

1. Locate and collect the randomized Drawer Key.
2. Unlock the drawer.
3. Complete a company-themed sliding tile puzzle.
4. Gain access to the password note.
5. Collect and inspect the note to obtain the last two digits of the Manager's Office access code.

The sliding puzzle uses fragments of a fictional company logo rather than numbered tiles.

The complete company logo will serve as an environmental reference within Reception.

A 3 × 3 board with eight movable tiles and one empty space is the proposed implementation.

The exact physical puzzle housing, scene placement, interaction implementation and difficulty parameters will be confirmed during the corresponding feature development.

### Design Rationale

The revised design aims to:

- Introduce meaningful reasoning beyond object collection.
- Provide two distinct puzzle-solving experiences.
- Encourage environmental observation and exploration.
- Integrate puzzles naturally into the modern office theme.
- Increase replayability through deterministic randomization.
- Preserve the independence of the two puzzle branches.
- Reuse existing gameplay systems where appropriate.

The Cross-reference Puzzle focuses on information interpretation, while the Company Logo Sliding Puzzle focuses on spatial reasoning.

### Technical Impact

The Cross-reference Puzzle requires:

- Immutable department clue configuration.
- Deterministic target department and department code generation.
- An independent random number generation stream.
- Extended configuration validation and JSON export.
- A new dynamic inspection clue source.
- A runtime-populated Department Directory.
- Extended session startup validation.

The Company Logo Sliding Puzzle is expected to require:

- Sliding tile puzzle state and movement validation.
- Solvable initial board generation.
- Puzzle interaction and presentation.
- Puzzle completion detection.
- Updated Drawer Note availability conditions.
- Integration with the existing randomization and restart systems.

Existing inventory, item pickup, inspection, key and drawer functionality should be reused wherever possible.

### Preserved Design Constraints

- Both puzzle branches remain independently accessible.
- Either branch can be completed first.
- Password fragments preserve leading zeros.
- Required clues must not be locked behind their own prerequisites.
- Randomized configurations must remain deterministic within supported versions.
- The existing office layout is preserved.
- Puzzle interactions must not pause the game timer.

### Implementation Scope

The Cross-reference Puzzle will be implemented as part of the current Inspection Clue Puzzle feature.

The Company Logo Sliding Puzzle will be implemented as a separate feature.

The existing Drawer Note behaviour will remain unchanged until the sliding puzzle feature is implemented. Its current direct password disclosure must subsequently be gated by successful puzzle completion.

This decision records an approved design change, not completed implementation or verified gameplay results.

### Decision Outcome

The revised puzzle design was approved on 24 December 2026.

Implementation and verification results will be recorded separately in the corresponding development logs.

### Implementation Status — 24 December 2026

The Cross-reference Puzzle is implemented on `feature/inspection-clue-puzzle`. Recorded verification is 165/165 Edit Mode tests, 21/21 Play Mode integration tests and 80/80 user-confirmed manual checks. See [the implementation development log](development-logs/inspection-clue-puzzle.md) for methods, historical failures/corrections, acceptance and limitations. Manual results were supplied and confirmed by the user; independent Code Review was not performed. Full puzzle-chain solvability remains NotEvaluated.

The Company Logo Sliding Puzzle remains an **approved future feature, not implemented**. Current Drawer Note availability remains gated only by the existing key/drawer interaction; sliding-puzzle completion gating has not been added. Manager's Office keypad and later progression also remain unimplemented. The original decision and its future-facing wording above are preserved; this status note does not claim complete-game progression or release readiness.

---

## DD-002 — Preserve Fragment Branches and Move Sliding Verification to the Computer

**Date:** 25 December 2026

**Status:** Approved design revision. Implementation/verification evidence belongs in feature development logs.

This decision supersedes DD-001's proposed sliding-puzzle gate for the Drawer Note; DD-001 remains historical documentation.

### Revised progression and rationale

Preserve both implemented independent password-fragment puzzles unchanged:

- Cross-reference: collect/inspect the Security Memo, identify its target department, and match the Reception Department Directory code to FirstTwoDigits.
- Key/drawer: collect/select the Drawer Key, unlock/open the drawer, collect the Drawer Note and inspect LastTwoDigits.

The Company Logo Sliding Puzzle will instead provide security verification for the Manager's Computer in a later feature. Keeping the working fragment branches intact supports a reliable playable progression while placing the future spatial puzzle at a distinct later stage. It will not gate Drawer Note availability.

### Approved development order

1. Manager's Office Keypad & Door Unlock.
2. Computer Login & Company Logo Sliding Puzzle.
3. Locked Container.
4. Main Exit & Game Completion.
5. Remaining game systems.

### Technical scope and preserved constraints

The keypad consumes the existing validated immutable ManagerKeypadPassword. Shared physical door behavior uses LockableDoor; Access Card and password authentication remain separate. Existing fragment puzzles, selected-item behavior, leading zeros, deterministic generation/streams/catalogue and office layout are preserved. Either fragment branch may be completed first; no clue is locked behind its own prerequisite. Puzzle UI does not pause Time.timeScale, allowing the future timer to continue.

Current keypad work does not implement computer login, sliding tiles, final logo art, a lockbox/container, Timer or complete New Game/Restart. Future computer/sliding-puzzle details require their own investigation and approval. The Approved Seed Pool remains empty and full puzzle-chain solvability remains NotEvaluated. GDD/roadmap synchronization is separate work.

---

## DD-003 — Nexora Computer Verification and Password-only Reward

**Date:** 26 December 2026

**Status:** Approved design; implementation and actual verification evidence recorded separately in the Manager's Computer development log. Earlier DD-001/DD-002 are preserved historically.

The Manager's Computer security check is a 3 x 3 logo sliding puzzle with eight fixed-orientation image tiles and one empty cell. The full user-selected original AI-generated Nexora Technologies logo is displayed on the existing Reception mounting surface. There is no solved-image preview in the unsolved computer UI. The source image is imported unchanged and shared between reference and tiles.

Initial boards are immutable pre-generated Run Configuration data. PCG32 stream 57 is independent of passwords (54), item placement (55) and department clues (56). Legal-move generation uses 18 moves, no immediate reversal, Manhattan 8–12, at most 32 attempts, and a deterministic selection among four distinct verified fallback layouts. Independent permutation/parity/witness checks reject invalid boards. Known paths are at most 18 moves, not claimed optimal distances or proof of subjective difficulty. Versions become Generator 3 / Rules 4 / Catalogue 3, scenario ManagersComputerLogoDemo; legacy generated fields remain unchanged.

Mutable puzzle progress is separate from configuration. Exit/resume retains progress; Reset restores the initial board before completion; completion is latched for the run, disables Reset/movement and reopens the unlocked information view. Fresh scene loading creates fresh state; coordinated New Game/Restart remains separate work. Modal interaction does not pause Time.timeScale.

The approved reward **withholds Access Card room, Spawn Point, container location, internal IDs and seed/debug information**. It reveals only the current configuration's four-digit container password and its emergency Access Card purpose after successful verification, preserving leading zeros. This supersedes the earlier computer-location presentation proposal for this feature. The player must independently explore to find the future container, supporting later environmental storytelling and optional lore/Easter eggs without implementing those systems now.

The intended progression remains fragment puzzles -> Manager keypad -> computer verification -> Locked Container -> Access Card -> Main Exit. The Locked Container is not implemented: the card remains at its existing randomized surface position, no pickup restriction or final container assignment is introduced, and the displayed password has no container consumer yet. Existing drawer-note availability, door authentication and clue puzzles remain unchanged. Full puzzle-chain solvability remains NotEvaluated; Approved Seed Pool remains empty. GDD/roadmap synchronization and future timer/menu/completion/restart features are outside this decision's implementation scope.
