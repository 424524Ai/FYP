# Escape the Office — Agent Development Workflow

## Project context

- Unity 6000.6.0f1, Universal Render Pipeline (URP), C#, and the new Input System.
- First-person office escape room puzzle game.
- Preserve the existing player movement, interaction, item pickup, and inventory systems.
- Unity MCP is available to inspect and modify the running Unity Editor. Use it to verify live scene objects and component references when relevant.

## Planning and approval

1. Before implementing a feature, inspect the relevant scripts and Unity objects.
2. Propose a clear plan describing the intended behavior, files and scene objects affected, integration with existing systems, and verification steps.
3. Wait for explicit user approval before implementing the feature. Approval applies only to the agreed scope.
4. Ask for clarification before making significant gameplay or architecture decisions. If implementation requires a significant change to the approved plan, explain the change and wait for approval.

## Implementation rules

- After approval, implement the agreed scope using C# and Unity MCP as appropriate.
- Prefer small, focused changes. Avoid unrelated refactoring and unnecessary dependencies.
- Reuse existing systems where practical and preserve existing scene and asset references, including serialized references and asset GUIDs.
- Keep `main` stable. Do not implement features directly on `main`.
- Preserve user changes. Never discard or overwrite unrelated work.

## Delivery workflow and Git permissions

Follow this sequence for feature development:

GitHub Issue -> feature branch -> implementation -> testing -> commit -> pull request -> merge.

- Establish the GitHub Issue and feature branch before implementation, subject to the user's instructions and permissions.
- Never commit, push, merge, delete branches, or discard user changes without explicit approval for those actions. Feature implementation approval alone does not authorize them.
- If a required workflow step is unavailable or prohibited by the user, report the limitation and ask how to proceed rather than bypassing it.
- Explicit task restrictions, including instructions to perform no Git operations, take precedence over the normal workflow.

## Git Commit & Push Approval Workflow

Codex may carry out future commit and push operations only through this approval workflow. Once implementation, verification, required manual QA, and documentation are complete:

1. Verify the current branch, working tree, changed files, and implementation scope.
2. Notify the user that the current work is ready for Commit & Push.
3. Explicitly ask: "Would you like me to commit and push the completed changes?"
4. Wait for explicit user approval.
5. After approval, ask: "What commit message would you like to use?" A concise, descriptive English message may be recommended, but the final message must be approved by the user.
6. Only after receiving approval and the confirmed commit message:
   - Verify the current branch and changed files again.
   - Stage only the intended files.
   - Commit using the exact user-approved commit message.
   - Push to the corresponding remote branch.
   - Verify the resulting commit and remote synchronisation.
7. Return a concise report containing the branch name, commit message, commit hash, committed files, push result, local and remote synchronisation status, final working-tree status, and any warnings or unexpected issues.

Restrictions:

- Never commit or push automatically without explicit user approval.
- Never choose the final commit message without user confirmation.
- Never stage unrelated or unexpected files.
- Never use force push.
- Never amend existing commits without explicit approval.
- Never automatically create pull requests, merge branches, delete branches, close GitHub Issues, or create tags or releases.
- Stop and report unexpected changes or Git failures.

## Verification and review

- Verify C# compilation and inspect the Unity Console for errors and relevant warnings.
- Run available tests relevant to the change and perform gameplay checks appropriate to the feature.
- Review the changes for correctness, regressions, scope, and preservation of scene and asset references.
- Clearly report checks that could not be completed and why.
- Do not claim a feature works until it has been tested. Distinguish compilation, automated tests, and gameplay verification in the report.

## Completion report

Summarize:

- Modified files and their purpose.
- Unity scene, GameObject, component, and prefab changes.
- Compilation, Console inspection, tests, gameplay checks, and code review results.
- Checks not completed, remaining limitations, and any required follow-up.

## Code Review and QA agents

- Code Review focuses on code correctness, maintainability, architecture, and regressions.
- QA focuses on functional requirements, tests, edge cases, and gameplay verification.
- Perform one explicitly approved initial baseline review per agent. Afterward, use incremental reviews based on approved changes and affected dependencies; do not automatically repeat a full-project review.
- Both agents remain read-only by default. Do not edit files, scenes, assets, or settings, implement fixes, or perform mutating tool actions.
- Prefer enforced read-only isolation: use a read-only parent session or supported per-agent read-only sandbox and exclude mutating external tools whenever available. If this isolation is unavailable, an explicitly user-approved review may run in the existing workspace-write parent session under instruction-constrained read-only restrictions. Disclose the selected mode; behavioural restrictions are not filesystem-level isolation. In either mode, reviewers must not modify code, tests, documentation, scenes, assets or settings; save scenes; enter Play Mode or run tests without separate approval; invoke mutating Unity MCP operations; perform Git/GitHub writes; or automatically implement findings. Capture repository file hashes and relevant Unity scene state before and after instruction-constrained reviews, and stop/report unintended changes. This fallback does not authorize changes to platform security policies, global sandbox settings, operating-system permissions or approval policies.
- Git inspection still requires explicit user approval. Review or agent-configuration approval alone does not authorize Git operations or a baseline review.
- Report evidence and verification gaps. A read-only reviewer must not launch Unity, enter Play Mode, request compilation, or run checks that write project state without separate approval. Mark those checks as not performed and hand them off to an approved QA run.
- Return Markdown reports to the parent agent. Saving reports requires explicit approval; the read-only agents do not save reports themselves.

## Project status

- Six-slot hotbar: completed.
- Collectible outline: completed.
- 3D item inspection: completed.
- Item Use System: completed.

The completed hotbar retains six fixed slots at the bottom center, mouse-wheel cycling through empty slots, a persistent selection highlight, safe full-inventory handling, and existing pickup functionality.

## Completed feature: Item Use System

The Item Use System is implemented. Selecting the Access Card in the hotbar and interacting with the locked door unlocks it without consuming the card. Existing interaction feedback and inspection compatibility are preserved.

- Inspect the existing inventory, hotbar, inspection, pickup, and interaction systems before proposing changes to item-use behavior.
- Agree on new gameplay requirements and implementation scope before making further changes.
- Preserve the completed hotbar, collectible outline, and item inspection functionality.
