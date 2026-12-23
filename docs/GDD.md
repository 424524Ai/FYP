# Escape the Office
## Game Design Document (GDD)

**Version:** 0.4 — Approved Randomisation Design and Office Level Blockout Status  
**Last Updated:** 23 December 2026  
**Project Type:** Final Year Project  
**Platform:** PC  
**Engine:** Unity 6  
**Genre:** First-Person Escape Room / Puzzle Game  
**Status:** Work in Progress — Office Level Blockout complete; Randomization Foundation approved but not implemented

---

## 1. Game Overview

*Escape the Office* is a single-player, first-person escape room puzzle game set inside a modern office building.

The player must explore the environment, collect items, discover hidden clues, and solve interconnected puzzles to obtain an Access Card and escape through the main office exit.

The approved design uses seed-based Value Randomization and Location Randomization. Passwords, selected item locations, the Access Card container assignment, and their matching clues vary between playthroughs. The office layout, puzzle progression and prerequisite structure remain fixed; Progression Randomization is outside scope. These randomisation systems are approved future functionality and are not yet implemented.

### Target Audience

Players who enjoy exploration, logical problem-solving, and escape room games.

### Main Objective

Find the Access Card and use it to unlock the main office exit.

## 2. Story and Setting

The player is an office employee preparing to leave work on a Friday evening.

However, the company's main exit has unexpectedly become locked, preventing the player from leaving.

In the approved game flow, the player begins inside the office and receives an introductory message explaining the situation. The introductory message remains planned.

To escape, the player must explore the workplace, uncover clues, solve puzzles, and locate the Access Card required to unlock the exit.

## 3. Core Gameplay

### Gameplay Loop

1. Explore the office environment.
2. Discover clues and interactive objects.
3. Collect and inspect items.
4. Solve puzzles to unlock new areas or information.
5. Locate and retrieve the Access Card.
6. Return to the main exit and escape.

### Player Controls

| Input | Action | Status |
|---|---|---|
| W / A / S / D | Move | Implemented |
| Mouse | Look around | Implemented |
| E | Interact with objects or use the selected item | Implemented |
| Mouse Wheel | Cycle through the six hotbar slots, including empty slots | Implemented |
| F | Inspect the currently selected item | Implemented |
| Left Mouse Button + Drag | Rotate the inspected 3D item | Implemented |
| Esc | Exit item inspection; pause-menu behaviour is planned | Partially implemented |

During normal gameplay, the fixed six-slot hotbar remains visible. Esc exits item inspection; the planned Pause Menu will extend its context-sensitive behaviour and is not implemented yet.

## 4. Inventory and Item Interaction

### Inventory and Hotbar

Players collect items through the existing world interaction system. Collected items are stored in an inventory represented by an **always-visible, six-slot hotbar**.

- The mouse wheel changes the selected slot; selection can include empty slots.
- The selected slot is visually highlighted.
- Collected items are represented by their item data and icons.
- The inventory enforces its capacity limit and provides independent feedback when full.
- All six slots remain present, including empty slots; pickup updates their displayed contents.

### Item Selection and Usage

The selected item remains active while the player explores the office. The player aims at an interactable object and presses **E** to interact or attempt to use the selected item.

The first implemented item-use example is the existing Main Exit placeholder in Reception:

- The exit door checks the **currently selected** item against its assigned Access Card asset; it does not search the other hotbar slots.
- An empty or incompatible selection produces the message `Requires an access card`.
- Selecting the Access Card and pressing E unlocks the door, hides its renderer, disables its blocking collider and displays `Door unlocked` for approximately two seconds.
- The Access Card is **not consumed**, and the selected slot and highlight are preserved.
- This is a temporary gameplay implementation demonstrating selected-card validation and passage through the exit. It is not the completed puzzle progression, Access Card Reader functionality or Escape Completion.
- Other item-use interactions, including drawer keys and container access, remain approved future functionality. Any consumable-item rules remain unresolved.

### 3D Item Inspection

Pressing **F** while an item is selected opens its 3D inspection view. The player can rotate the inspected object by dragging with the left mouse button, then press **Esc** to exit inspection.

Inspection is separate from using the selected item on environmental objects. Future puzzle items may reveal symbols, numbers or other clues through inspection.

### Interactable Item Visibility

Collectible items use a cyan, depth-aware outline to help players recognise objects they can pick up. The outline system is implemented. User-performed room and gameplay acceptance evidence is recorded in the development logs; future integrations still require scoped regression verification.

## 5. Level Design

The completed Office Level Blockout contains five main areas on a single office floor.

| Area | Purpose in the approved design | Access |
|---|---|---|
| Open Office Area | Starting area, exploration and clues | Initially accessible |
| Meeting Room | Hidden clues and item inspection puzzles | Initially accessible |
| Server Room | Server equipment, clues and a candidate Access Card container area | Initially accessible |
| Manager's Office | Computer puzzle and critical information | Initially locked; keypad access is approved future functionality |
| Reception & Main Exit | Final escape location | Reception accessible; Main Exit initially locked |

A U-shaped corridor along the north, west and east sides of the Open Office connects the office areas. The Open Office remains the central exploration space. The office layout stays fixed between playthroughs.

The Manager's Office currently has an active, closed, non-interactive door placeholder. Its keypad-controlled access has not been implemented. The existing Main Exit placeholder supports selected Access Card unlocking, but the final reader and game-completion sequence remain planned.

The accepted environment is a greybox. Final furniture models, glass partitions and doors, environmental art and final lighting are not implemented.

## 6. Puzzle Design

The approved game uses **Hybrid Puzzle Progression** with a fixed prerequisite structure.

Players can explore initially accessible areas freely. Two early branches can be completed in either order, but the critical gates below must be completed to reach the final Access Card. This connected puzzle chain is approved future functionality, not a description of a currently complete playthrough.

### Puzzle Types

- Hidden Clues
- Keypad Code Puzzle
- Item-Based Puzzle
- 3D Item Inspection Puzzle
- Computer Puzzle

### Main Puzzle Progression

**Stage 1 — Initial Exploration**

The player explores the Open Office Area, Meeting Room, Server Room and Reception, looking for environmental guidance and relevant items.

Two early puzzle branches can be completed in either order:

- Find the Inspection Clue Item and use 3D Inspection to obtain the **first two digits** of the Manager's Office keypad password.
- Find the Drawer Key, unlock a drawer and obtain the **final two digits** of that password.

Environmental clues guide the player towards the relevant items and communicate how the two fragments should be combined.

**Stage 2 — Manager's Office**

The player combines the first two and final two digits into the four-digit keypad password and uses it to unlock the Manager's Office.

**Stage 3 — Computer Puzzle**

Inside the Manager's Office, the player solves a separate computer login puzzle.

The computer provides the **location and complete password** of the designated container holding the Access Card. This information must match the current Run Configuration.

**Stage 4 — Access Card Retrieval**

The player travels to the indicated location, unlocks the designated container using its complete four-digit password, and retrieves the Access Card from inside.

**Stage 5 — Escape**

The player selects the Access Card and uses it at the Main Exit to complete the game. The final Access Card Reader and Escape Completion integration remain planned.

### Password Rules

Both the Manager's Office keypad and Access Card container use **four-digit numeric passwords**.

- Leading zeros are allowed.
- Repeated digits are allowed.
- Passwords are represented as strings.
- The two generated passwords must not be identical.
- The Manager's Office password is split into its first two and last two digits for the two early branches.
- All displayed fragments, clues and computer information must match the generated passwords and placements.

The computer login mechanism and its password format remain **TBD**. Exact clue objects, environmental clue content and final container designs also remain **TBD**.

## 7. Seed-Based Randomisation

The approved design uses **Value Randomization** and **Location Randomization** to vary playthroughs while keeping the office layout, puzzle progression and prerequisite structure fixed. **Progression Randomization is outside scope.** Randomisation is not yet implemented.

### Randomised Elements

| Element | Approved behaviour |
|---|---|
| Office Layout | Fixed |
| Puzzle Progression and Prerequisite Structure | Fixed |
| Manager's Office Keypad Password | Seed-based four-digit numeric string |
| Access Card Container Password | Seed-based four-digit numeric string, different from the keypad password |
| Drawer Key Location | Seed-based selection from dedicated candidate Spawn Points |
| Inspection Clue Item Location | Seed-based selection from dedicated candidate Spawn Points |
| Access Card Container Assignment | Seed-based selection of one designated locked container |
| Corresponding Clue Content | Derived to match the generated passwords and item assignments |
| Computer Information | Provides the matching Access Card container location and complete password |

### Dedicated Spawn Points

Use dedicated candidate **Spawn Points for individual randomized items**. Candidate room sets are:

| Item | Approved candidate rooms | Placement requirement |
|---|---|---|
| Drawer Key | Open Office Area, Meeting Room, Server Room, Reception | Dedicated candidate points reachable before Manager's Office access |
| Inspection Clue Item | Open Office Area, Meeting Room, Server Room, Reception | Dedicated candidate points reachable before Manager's Office access |
| Access Card | Open Office Area, Meeting Room, Server Room | Inside the selected designated locked container |

Spawn Points use stable identifiers independent of hierarchy paths, GameObject names and runtime instance IDs. Candidate ordering must be deterministic before selection.

Exact Spawn Point counts, positions and container locations remain **TBD**. The room sets do not authorise arbitrary placement on every surface.

### Access Card Locations

Only one Access Card container assignment is active per playthrough, in one of these areas:

- Open Office Area
- Meeting Room
- Server Room

The final Access Card must be inside its designated locked container. The Manager's Office computer provides that container's correct location and complete four-digit password.

The existing accessible AccessCardObject and selected-card exit interaction are temporary gameplay demonstrations. They do not implement this final container-based progression.

### Seed Management and Approved Seed Pool

Seeds are non-negative C# `int` values in the inclusive range **0 to 2,147,483,647**.

The released game uses a curated **Approved Seed Pool**:

- **New Game** randomly selects an approved seed. It avoids immediately repeating the previous run's seed when another approved seed exists.
- A pool containing only one seed permits repetition.
- An empty approved pool prevents released gameplay from starting.
- **Custom Seed** accepts only approved seeds. Invalid values and unapproved manual seeds are rejected.
- **Restart** preserves the current seed and configuration identity while resetting gameplay progress.
- Previous-seed tracking is limited to the current game process.
- Explicit development mode may generate and investigate unapproved candidate seeds.

Different seeds are not guaranteed to produce unique passwords or configurations. Candidate generation and validation do not automatically approve a seed for release.

### Seed Reproducibility and Versioning

Track three independent versions, each initially starting at **1** when implemented:

- `GeneratorVersion`
- `RulesVersion`
- `CatalogueVersion`

Identical seeds, generator versions, generation rules and candidate catalogues must produce identical configurations within the supported generation version. Isolated deterministic random generation and stable candidate ordering must prevent unrelated random operations from affecting results.

Cross-version reproduction is not guaranteed. Changes affecting generated configurations require revalidation of affected approved seeds. Historical algorithm compatibility and automatic configuration migration are outside scope.

The exact random algorithm remains subject to implementation planning.

### Configuration Validation and Solvability

Use predefined, rule-based validation rather than a general-purpose puzzle progression solver.

The complete game must preserve a valid path to completion:

- Critical items must be placed in reachable locations.
- The Drawer Key and Inspection Clue Item must be obtainable before the Manager's Office gate.
- Randomised clue fragments must match the Manager's Office password and their intended order.
- The keypad and container passwords must satisfy the four-digit rules and differ from one another.
- Dependencies must not create circular requirements.
- Computer information must match the selected Access Card container and its password.
- The final Access Card must be obtainable from that container, and the player must be able to reach the Main Exit.

Basic configuration validation is part of Randomization Foundation. Complete rule-based solvability validation is deferred until the puzzle chain and placement rules are stable. Initial validation and export results must explicitly identify full solvability as **NotEvaluated**; basic validation success is not a full-solvability claim.

### Candidate Seed Screening and Approval

The final seed-screening workflow is:

1. Batch candidate seed generation.
2. Automated configuration validation.
3. Automated rule-based solvability validation.
4. AI-assisted screening using user-defined acceptance and rejection criteria.
5. User-performed manual playtesting.
6. Explicit user approval.
7. Inclusion in the Approved Seed Pool.

AI-assisted screening is an external development workflow, not an in-game AI feature. It does not replace manual playtesting or final user approval.

Exact screening criteria, candidate seed counts and approved seed counts remain **TBD**, to be determined after the puzzle chain and randomization rules are stable.

## 8. Win and Failure Conditions

The following complete-game behaviour is approved future functionality. Timer, Pause Menu, complete New Game/Restart reset and Completion Screen are not implemented. Unlocking the existing Main Exit placeholder alone does not demonstrate a completed escape sequence.

### Win Condition

The player wins by obtaining the Access Card through the required puzzle progression and successfully using it at the Main Exit.

The game then displays a completion screen showing the player's escape time and the current seed.

### Failure Conditions

The game does not have a time limit or a traditional failure state.

Incorrect puzzle answers and incompatible item interactions provide feedback without ending the game.

### Timer

A count-up timer records the player's escape time.

The timer continues during hotbar item selection, item inspection and puzzle interactions.

Opening the Pause Menu pauses the timer.

The timer stops when the player successfully escapes.

### Restart

Restarting the game:

- Retains the current seed and Run Configuration identity.
- Resets the timer.
- Resets the player's position.
- Clears the inventory.
- Restores puzzle and door states.
- Restores collected items to the initial locations selected by the current configuration.

Starting a New Game selects an approved seed according to the pool and immediate-repeat rules in Section 7, then generates the corresponding configuration. Previous-seed tracking lasts only for the current game process.

Complete run-state reset remains deferred beyond the initial Randomization Foundation.

## 9. User Interface

The user interface includes implemented elements and approved future interfaces:

- **Gameplay HUD:** Crosshair and interaction prompts are implemented; timer remains planned.
- **Six-Slot Hotbar (implemented):** Always-visible fixed slots, item icons and selected-slot highlight; mouse-wheel selection including empty slots.
- **3D Inspection Interface (implemented):** F to inspect, left-mouse drag to rotate, Esc to exit with normal input restored.
- **Interaction Feedback (implemented):** Temporary selected-item rejection and successful-unlock messages.
- **Keypad Interface (planned):** Four-digit numeric password entry and feedback.
- **Computer Interface (planned):** Separate login puzzle and matching container information.
- **New Game / Custom Seed Interface (planned):** Approved-seed selection and validation feedback; the Main Menu seed-selection UI is deferred beyond Randomization Foundation.
- **Pause Menu (planned):** Resume, Restart, and navigation options.
- **Completion Screen (planned):** Escape time, current seed, and replay options.

UI interactions must manage mouse visibility and player controls appropriately.

## 10. Visual and Audio Design

### Visual Style

The approved direction is a **modern corporate office**, with glass partitions and modern office furniture.

The current five-area office and U-shaped corridor use simple greybox geometry and placeholder materials. Final glass materials, transparent partitions/doors, furniture models, environmental art and final lighting are not yet implemented.

Lighting leakage and shadow artefact corrections, formal lighting optimisation and detailed environmental presentation remain deferred to the Lighting & Atmosphere stage.

### Audio Design

**TBD**

The specific use of background music, environmental audio, and interaction sound effects will be determined during development.

## 11. Technical Design

### Development Tools

| Tool | Purpose |
|---|---|
| Unity 6 | Game engine |
| C# | Gameplay programming |
| Unity URP | Rendering pipeline |
| GIMP | 2D artwork and UI assets |
| Git / GitHub | Version control and project management |

Additional tools may be introduced as required.

### Main Game Systems

The game is planned around the following systems:

- First-Person Player Controller
- Raycast-Based Interaction System
- Inventory and Item Selection
- 3D Item Inspection
- Puzzle and Door Interaction
- Game State Management
- Seed-Based Randomisation
- Timer and Pause Management
- Win Condition and Completion UI

These systems are implemented and refined incrementally. Section 12 distinguishes completed systems from approved future functionality.

### Run Configuration and Mutable Run State

Generate all declared randomized gameplay data **before applying it to the scene**.

**Run Configuration** is the single source of truth for generated values, including passwords, corresponding clues/information and item/container assignments. It remains unchanged throughout a run.

Mutable gameplay progress is separate from Run Configuration. Existing gameplay systems remain authoritative for their respective runtime state; do not introduce a duplicate inventory or unnecessary global managers.

Separate pure C# generation and validation logic from Unity-dependent scene operations. Use isolated deterministic random generation, stable candidate ordering and explicit generation rules. The exact random algorithm remains subject to implementation planning.

The seed and `GeneratorVersion`, `RulesVersion`, `CatalogueVersion` identify the supported configuration context, as specified in Section 7. Restart must preserve that configuration identity.

### Proposed Architecture

| Proposed class | Responsibility |
|---|---|
| ApprovedSeedPool | Curated approved seeds and released-game membership rules |
| GameSessionManager | Own the selected seed and current configuration; coordinate session initialization |
| RunConfigurationGenerator | Pure C# generation of the declared randomized data |
| RunConfiguration | Unchanged generated values and assignments for the run |
| RunConfigurationValidator | Basic rule-based configuration checks and explicit validation results |
| ItemSpawnPoint | Unity authoring data for a dedicated item candidate, stable ID and placement Transform |
| ItemSpawner | Apply the selected configuration to Unity scene items |
| Future rule-based SolvabilityValidator | Validate the actual fixed puzzle prerequisites and completion rules once stable |

These names describe the proposed architecture and may be refined during implementation planning. They do not represent classes already implemented.

### Randomization Foundation — Approved Initial Scope

The initial implementation includes:

- Seed management foundation.
- Run Configuration data model.
- Deterministic password generation.
- Dedicated Spawn Point selection.
- Basic configuration validation.
- Automated Edit Mode tests.
- Single-seed JSON export.
- Unity scene integration using the existing AccessCardObject as a temporary placement demonstration.

The Access Card placement demonstration is not the final locked-container puzzle. Initial validation and JSON export results must explicitly identify full solvability as **NotEvaluated**.

Defer full puzzle integration, complete solvability validation, batch seed screening, final Approved Seed Pool population, Main Menu seed-selection UI and complete New Game/Restart state reset.

The approved foundation scope is not a claim that implementation or automated tests have already been completed.

## 12. Development Status

*Status snapshot: 23 December 2026. Completed implementation, approved future functionality and unresolved design details are distinguished below.*

### Implemented

- First-person movement, mouse look, character collision and grounded movement.
- Raycast-based interaction, E-key interaction, crosshair and contextual prompts.
- Item pickup and inventory storage with six-slot capacity handling.
- Always-visible six-slot fixed hotbar, mouse-wheel selection including empty slots, and selection highlighting.
- Item icons and associated item data.
- F-key 3D inspection, left-mouse drag rotation, Esc exit and input/cursor restoration.
- Cyan depth-aware outlines for collectible items.
- Selected-item use through the existing interaction system.
- Temporary Main Exit interaction: selected Access Card validation, renderer/collider disabling, independent success/rejection feedback and card preservation.
- Completed, accepted Office Level Blockout: Open Office Area, Meeting Room, Server Room, Manager's Office, Reception & Main Exit and the U-shaped corridor.
- Existing ExitDoor migration to Reception, original southern doorway closure and bounded temporary exterior landing.
- Closed, non-interactive Manager's Office door placeholder reserved for future keypad integration.

The Office Level Blockout phase is complete and merged into main. Recorded individual room acceptance remains the runtime evidence; Reception & Main Exit has **41/41 user-performed manual QA passes**. Manager's Office final visual acceptance is qualitative and must not be converted into invented individual test results.

The completed overall static code review identified no actionable P0–P3 defects introduced by the reviewed blockout branch. Subsequent cleanup removed the obsolete TestDocument scene object. Historical QA reports and the acknowledged TestDocument reproduction-evidence gap remain unchanged.

### Partially Verified / Deferred Verification

- Existing feature and room acceptance covers the recorded scenarios; it does not imply every edge case or future integration has been tested.
- Lighting leakage and shadow artefacts remain known deferred work, not resolved by greybox acceptance.
- Standalone Windows build, formal profiling and end-to-end release verification remain outstanding.
- No additional overall qa-tester assessment or comprehensive blockout manual QA round is required under the recorded phase-finalisation decision. This does not mark skipped verification as passed.

### Approved Future Functionality — Not Yet Implemented

- Randomization Foundation as scoped in Section 11.
- Locked drawers, Drawer Key, Inspection Clue Item, designated Access Card containers and connected clue progression.
- Manager's Office keypad and separate computer login puzzle.
- Full rule-based solvability validation and the approved seed-screening workflow.
- Curated released-game Approved Seed Pool, random approved-seed selection and approved-only Custom Seed UI.
- Timer, Pause Menu, complete New Game/Restart and coordinated run-state reset.
- Access Card Reader, Escape Completion and Completion Screen.
- Final furniture/environmental art, glass materials, lighting, UI styling, audio and external playtesting.

The current Access Card and Main Exit behaviour is a temporary gameplay implementation. A complete escape sequence, timer, completion screen and randomization system are not implemented.

## 13. Future Development

The following details require further design or implementation planning:

- Exact computer login mechanism and computer password format.
- Exact Inspection Clue Item, drawer clue, environmental guidance and fragment-combination presentation.
- Final drawer/container designs and Access Card container locations.
- Exact dedicated Spawn Point counts and positions within the approved candidate rooms.
- Exact deterministic random algorithm and implementation details.
- Seed-screening acceptance/rejection criteria, candidate batch counts and final approved seed count.
- Final environmental assets, glass materials and detailed visual presentation within the approved modern corporate direction.
- Audio direction, UI presentation and accessibility.
- Randomisation integration/testing and complete run-state reset.
- Revised development scheduling and prioritisation.

The approved next development task is **Randomization Foundation**. Full puzzle integration, complete solvability validation and final seed-pool curation remain later work.

## 14. Development Sprint Plan (November 2026 – March 2027)

> **Roadmap pending revision — 23 December 2026:** The Office Level Blockout is complete and the Randomization System design and technical architecture have been approved. The existing dates, sprint schedule, milestones and sequencing guidance below are preserved without revision. They are the historical published plan, not an updated delivery forecast. In particular, the earlier fixed-chain-first sequencing has not yet been reconciled with the approved next task, Randomization Foundation. A revised roadmap requires a separate planning decision.

### Schedule and delivery policy

- **Target full game completion / Feature Freeze:** **18 March 2027**.
- **19–31 March 2027:** maintenance only: small bug fixes, minor UI/text/audio adjustments, performance improvements, documentation and submission preparation. No major new features, new rooms, substantial puzzle redesigns or architectural rewrites.
- **Holiday development window:** **15 December 2026 – 17 January 2027**, with approximately **20–25 hours per week** available for a concentrated development sprint.
- **Term-time planning allowance:** approximately **10 hours per week**. Hours are estimates and will be adjusted to actual coursework and progress.
- **Feature Complete target:** **17 January 2027**. **Content Complete target:** **21 February 2027**. From **22 February**, prioritise testing, fixes and polish rather than adding features.

### Weekly sprints

| Sprint | Dates | Planned work | Definition of done |
|---|---|---|---|
| W0 | 20–22 Nov 2026 | Merge the Item Use System PR; reconcile GDD and development plan | Feature merged into `main`; next sprint scoped |
| W1 | 23–29 Nov | Design the five-area office floor plan and build a navigable greybox | Player can navigate the planned accessible areas |
| W2 | 30 Nov–6 Dec | Reusable locked drawer/container, key and item-based puzzle interactions | Key unlocks drawer and reveals a clue/item |
| W3 | 7–13 Dec | Keypad UI, code validation and Manager's Office access | Correct code opens the office; incorrect code gives feedback |
| Transition | 14 Dec | Stabilise scene and prepare holiday backlog | No known blocker to holiday integration |
| W4 | 15–20 Dec | Computer login puzzle, clue-reading/inspection content and full fixed puzzle chain | First Playable: complete escape possible without debug intervention |
| W5 | 21–27 Dec | Timer, pause, completion screen, New Game/Restart and state reset | Full start-to-finish and replay loop works |
| W6 | 28 Dec–3 Jan | Seed generation/reproduction, random keypad codes and selected clue variations | Same seed reproduces matching puzzle data |
| W7 | 4–10 Jan | Random Access Card container/location, final code and computer information; solvability tests | Multiple seeds can be completed without softlocks |
| W8 | 11–17 Jan | Integration fixes, art direction, initial props/audio and first Windows Alpha Build | Feature Complete: core systems integrated and Alpha Build runs |
| W9 | 18–24 Jan | Office furniture, materials and environmental assets | Five areas have recognisable visual identities |
| W10 | 25–31 Jan | Lighting, atmosphere and material polish | Cohesive lighting; clues remain legible |
| W11 | 1–7 Feb | Interaction sounds, ambience and feedback polish | Key interactions have clear audio/visual feedback |
| W12 | 8–14 Feb | Consistent HUD, keypad, computer, pause and completion UI | UI navigation is clear and reliable |
| W13 | 15–21 Feb | Puzzle pacing, guidance and first external playtests | Content Complete; feedback and issues recorded |
| W14 | 22–28 Feb | High-priority bug fixes and end-to-end regression testing | Critical playthroughs pass |
| W15 | 1–7 Mar | Release Candidate, performance checks and second external playtest | Standalone Windows candidate available |
| W16 | 8–14 Mar | Remaining defects, balance, documentation and demonstration preparation | No known progression-blocking defects |
| W17 | 15–18 Mar | Final regression tests, Windows Build and release sign-off | **Full game complete; Feature Freeze on 18 March** |
| Maintenance | 19–31 Mar | Minor corrections, documentation and submission | No substantial feature or design changes |

### Milestones

| Target date | Milestone | Expected outcome |
|---|---|---|
| 13 Dec 2026 | Core Puzzle Foundation | Office greybox, drawer and keypad interactions |
| 20 Dec 2026 | First Playable | Fixed puzzle chain can be completed |
| 27 Dec 2026 | Complete Game Loop | Timer, pause, completion and restart work |
| 10 Jan 2027 | Randomisation Complete | Reproducible seeds and valid puzzle configurations |
| 17 Jan 2027 | Feature Complete | All core gameplay features integrated; Alpha Build |
| 21 Feb 2027 | Content Complete | Environment, UI, audio and puzzle content ready |
| 7 Mar 2027 | Release Candidate | Tested Windows build with major defects addressed |
| **18 Mar 2027** | **Full Release / Feature Freeze** | **Complete game; only small changes thereafter** |

### Sprint workflow and risk management

Each feature follows a GitHub Issue and feature branch, implementation plan and developer approval, scoped Codex implementation (including Unity MCP where appropriate), incremental Code Review and QA assessment, developer-led Play Mode testing, development-log updates, then commit, pull request and merge. Review findings are assessed before any changes are made. Actual tests and unexecuted tests must be reported separately.

Prioritise a complete, playable fixed puzzle chain before expanding seed-based variation. If a sprint slips, reduce optional visual content or randomisation breadth before sacrificing end-to-end testing. W8 is also an integration buffer. Progress and estimates will be reviewed weekly; this schedule is a plan, not a claim that future work has already been completed.

## 15. AI Usage Disclosure

Generative AI tools from OpenAI, including **ChatGPT** and **OpenAI Codex**, have been used to support the planning, documentation and development of *Escape the Office*.

**ChatGPT** has assisted with brainstorming game mechanics and puzzle progression, structuring and refining the GDD, creating and revising the sprint plan, explaining implementation approaches, and reviewing development decisions. The developer evaluates suggestions and determines the game's requirements, scope and final direction.

**OpenAI Codex** has been used as an AI-assisted software development agent. Under developer-defined requirements and approval checkpoints, Codex has inspected existing Unity/C# code, proposed implementation plans, written or modified gameplay scripts, and used **Unity MCP** to inspect and configure Unity scene objects and component references. For example, during the Item Use System feature, Codex implemented the selected Access Card check, locked-door interaction and temporary feedback UI, then configured the associated scene objects. This coding and scene-configuration work is attributed to AI assistance rather than represented as entirely hand-written by the developer.

The development workflow also uses specialised **Code Reviewer** and **QA Tester** agents to assess changes and document findings. These assessments are not substitutes for actual gameplay testing: compilation checks, static/read-only checks, automated tests and developer-performed manual Play Mode tests are distinguished in feature logs. Agents do not independently approve final game behaviour or apply review recommendations without developer authorisation.

The developer retains responsibility for defining requirements, choosing among proposed designs, approving implementation scope, manually testing gameplay, deciding whether results meet acceptance criteria, managing GitHub changes and accepting the final work. AI-generated code and recommendations are reviewed and may be revised or rejected. Relevant AI-assisted activities, limitations and verification evidence are recorded in feature-specific development logs and review/QA reports.

This disclosure describes the development process to date and will be updated if the tools or their roles change. The developer remains accountable for the correctness, originality, attribution and final submission of the project.

---

**Document Status:** Working GDD v0.4 — Last updated 23 December 2026. Randomization design and architecture approved; implementation remains pending. The sprint plan approved on 20 November 2026 is preserved and marked pending revision.
