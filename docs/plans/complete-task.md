# Feature Plan: Complete Task

Status: Revised after [review](../reviews/complete-task-review.md) — awaiting approval. No code has been implemented.

Section order follows `.github/prompts/plan-feature.prompt.md` (Current State, Functional Requirements, Acceptance Criteria, Technical Design, Test Plan, Files to Modify, Open Questions). Architecture compliance, implementation steps, out-of-scope items, risks and the review disposition follow as supporting sections.

## 1. Current State

Verified against `ConsoleApplication.cs`, `TaskManager.cs`, `TaskFormatter.cs`, `Program.cs` and the three test classes; [overview.md](../architecture/overview.md) was accurate on all points checked.

| Component | Responsibility | Relevant detail |
|-----------|----------------|-----------------|
| `Program.cs` | Composition root | Creates `TaskManager`, `TaskFormatter`, `ConsoleApplication` and calls `Run()` |
| `ConsoleApplication` | Interaction loop and console I/O | `Run()` loop, `ProcessNextInteraction()` dispatches menu options 1/2/3 |
| `TaskManager` | Application/domain operations | Stores `List<string>`; `AddTask` validates, `GetAllTasks` returns a snapshot |
| `TaskFormatter` | Presentation formatting | `Format(IReadOnlyList<string>)` produces the numbered list |

A task is currently a bare `string`, so it cannot carry completion state. This is the only structural obstacle to the feature.

Existing tests affected by the change (all must be migrated, see section 8):

| Test | Why it breaks | Step |
|------|---------------|------|
| `TaskManagerTests`, `TaskFormatterTests` (list/numbering tests) | `GetAllTasks()` / `Format` move from `string` to `TaskItem`; line format gains a marker | 1 |
| `ConsoleApplicationTests.Run_AddThenDisplay_ShowsConfirmationAndTask` | Asserts `Contains("1. Buy milk")`; becomes `1. [ ] Buy milk` | 1 |
| `ConsoleApplicationTests` `Menu` constant (used by `Run_EndOfInputAtMenu_WritesGoodbyeOnce`) | Menu text gains `4) Complete` | 3 |
| `ConsoleApplicationTests.Run_InvalidChoice_ShowsMessageAndKeepsRunning` | Message mentions option 4 | 3 |

## 2. Functional Requirements

- Users can select an existing task and mark it as completed.
- Completed tasks remain in the list.
- The task list distinguishes completed and pending tasks.
- Existing functionality (Add, Display, Exit, validation, EOF handling) continues to work.

## 3. Acceptance Criteria

- **AC1**: Choosing option 4 prints the task list, then the prompt `Enter task number to complete: ` (in that order).
- **AC2**: Entering the number of a pending task marks that task completed and prints `Task completed: <title>`.
- **AC3**: A completed task remains in the list, in the same position, and is not duplicated or removed.
- **AC4**: The task list shows `[x]` for completed tasks and `[ ]` for pending tasks.
- **AC5**: Completing one task does not change any other task. The first and last tasks can be completed (boundaries).
- **AC6**: A number below 1 or above the task count prints `Error: Task number must be between 1 and <Count>.` (single line, no actual-value line) and changes nothing.
- **AC7**: Input that is not a valid task number prints `Error: Please enter a valid task number.` and changes nothing. This covers non-numeric text, an empty or whitespace-only line, a signed number (`+2`, `-1`), and a number that overflows `int`. The menu is shown again.
- **AC7a**: End of input at the number prompt behaves like AC7 (same error), after which the menu is shown, the next read returns end of input, and `Goodbye.` is written exactly once.
- **AC8**: Trying to complete an already completed task prints `Error: Task is already completed.` and changes nothing.
- **AC9**: Choosing option 4 with no tasks prints exactly what option 2 prints for an empty list (`No tasks to display.`), does not prompt, and returns to the menu.
- **AC10**: Add, Display, Exit, title validation and EOF handling behave as before (apart from the list showing status markers and the menu/invalid-choice text including option 4).

## 4. Technical Design

1. **Introduce a minimal `TaskItem` type** (`record TaskItem(string Title, bool IsCompleted)`), in its own file `TaskItem.cs`.
   - Rationale: completion state must be stored per task; the plan for "Display All Tasks" explicitly deferred this as a refactoring that would be needed once status was added.
   - Immutable record: completing a task replaces the item at its index with `item with { IsCompleted = true }`. Returned snapshots can never mutate manager state.
   - Rejected alternatives: a parallel `HashSet<int>` or `List<bool>` (fragile, indexes drift from titles); a mutable `Task` class with a public setter (leaks mutation through snapshots).
   - No interface, repository or base class is introduced.
   - Invariants (trimmed, non-empty title) are enforced by `TaskManager`, the only producer of items, not by the record type.
2. **`TaskManager.CompleteTask(int taskNumber)`** is the single new business operation.
   - Task numbers are 1-based and match the numbers shown by the formatter, so the user selects the task by what they see. This is a deliberate coupling to display position (no IDs exist and tasks are never removed or reordered); see Risks.
   - Business rules live in `TaskManager`, not in the console layer:
     - Number outside `1..Count` → `ArgumentOutOfRangeException` with the fixed message `Task number must be between 1 and {Count}.`. It is built with `new ArgumentOutOfRangeException(nameof(taskNumber), message)` — not the `actualValue` overload — so `Message` is the sentence plus the standard ` (Parameter 'taskNumber')` suffix, with no `Actual value was …` line. The suffix is the same framework behavior the existing title error already shows; removing it for both would change existing behavior and is out of scope. Tests assert the sentence with `Contains` (as `Run_EmptyTitle_…` does) and `ParamName` on the exception.
     - With an empty list the same rule applies (`1 and 0`); this is unreachable from the UI because the console short-circuits on an empty list, so no special message is added.
     - Task already completed → `InvalidOperationException` ("Task is already completed.").
   - Returns the completed `TaskItem` so the caller can confirm to the user without a second lookup.
   - A failed call never changes state (validation happens before replacement).
3. **`GetAllTasks()` returns `IReadOnlyList<TaskItem>`** (still a snapshot). `AddTask` keeps its current signature and return value (the trimmed title) and creates items as pending.
4. **Menu numbering is preserved.** Existing options keep their numbers (`1` Add, `2` Display, `3` Exit) and `4` Complete is added: `1) Add  2) Display  3) Exit  4) Complete`. This avoids changing existing behavior and existing tests that send `3` to exit. The invalid-choice message becomes "Invalid choice. Please enter 1, 2, 3, or 4." (Exit is not last in the menu; a later feature should consider reordering as a separate, deliberate change.)
5. **Formatting marks status with a text marker**: `[ ]` for pending and `[x]` for completed. The header line `Tasks (N total):` and the numbering are unchanged. Plain ASCII is used so output works in any terminal and is easy to assert in tests.
   ```
   Tasks (3 total):
     1. [x] Buy groceries
     2. [ ] Write report
     3. [ ] Call dentist
   ```
6. **Complete interaction flow** in the private `ConsoleApplication.CompleteTask()`:
   1. Call the existing `DisplayTasks()`. It prints the formatter's output, so for an empty list it prints `No tasks to display.` from `TaskFormatter` and the literal is not duplicated in the console layer.
   2. If `_manager.GetAllTasks().Count == 0`, return to the menu (no prompt).
   3. Prompt `Enter task number to complete: ` and read a line.
   4. Parse with `int.TryParse(line?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var number)`. `NumberStyles.None` accepts digits only (no sign, no inner whitespace, culture-independent); surrounding whitespace is trimmed, consistent with title trimming. A `null` line (EOF), empty, signed or overflowing input fails to parse → `Error: Please enter a valid task number.` and return to the menu.
   5. Call `_manager.CompleteTask(number)`; on success print `Task completed: <title>`.
   6. The `try` block wraps **only** the `CompleteTask` call (so an unrelated `InvalidOperationException` from elsewhere cannot be reported as a user error). Catch `ArgumentOutOfRangeException` and `InvalidOperationException`, print `Error: <message>`, return to the menu.
   7. When every task is already completed, option 4 still lists tasks and prompts; the user gets the already-completed error. Accepted as simplest behavior (see Open Questions).

## 5. Architecture Compliance

Checked against `.github/instructions/architecture.instructions.md`:

| Guideline | How the plan complies |
|-----------|-----------------------|
| Entry point limited to composition/start/termination | `Program.cs` is unchanged; no new collaborators need wiring |
| Separate lifecycle, interaction, use case, domain, presentation | Loop/dispatch stays in `ProcessNextInteraction`; the new prompt/parse/report logic is a separate private `CompleteTask()` method (same pattern as `AddTask()` / `DisplayTasks()`); rules stay in `TaskManager`; text formatting stays in `TaskFormatter` |
| Dependency direction | `TaskItem` and `TaskManager` do not reference console or formatting; `TaskFormatter` depends only on `TaskItem`; `ConsoleApplication` depends on both |
| No unnecessary abstractions/dependencies | One small record added; no interfaces, no packages |
| Testability | Business rules and formatting are unit-testable without console I/O; `ConsoleApplication` remains testable via injected `TextReader`/`TextWriter` |
| Small cohesive methods | `ProcessNextInteraction` gains one `case "4"` that delegates; parsing and error reporting live in the new private method |

No new project or assembly is proposed.

## 6. Files to Modify

| File | Change |
|------|--------|
| `TaskItem.cs` | **Create** — `TaskItem(string Title, bool IsCompleted)` record |
| `TaskManager.cs` | **Modify** — store `List<TaskItem>`; `AddTask` adds a pending item; `GetAllTasks` returns `IReadOnlyList<TaskItem>`; add `CompleteTask(int taskNumber)` |
| `TaskFormatter.cs` | **Modify** — accept `IReadOnlyList<TaskItem>`; render `[ ]` / `[x]` marker |
| `ConsoleApplication.cs` | **Modify** — add menu text and `case "4"`; add private `CompleteTask()`; update invalid-choice message |
| `Program.cs` | No change |
| `TaskTrackerTests/TaskManagerTests.cs` | **Modify** — adapt to `TaskItem`; add completion tests |
| `TaskTrackerTests/TaskFormatterTests.cs` | **Modify** — adapt to `TaskItem`; add marker tests |
| `TaskTrackerTests/ConsoleApplicationTests.cs` | **Modify** — migrate `1. Buy milk` assertion (step 1); update `Menu` constant and invalid-choice expectation (step 3); add complete-flow tests |
| `docs/architecture/overview.md` | **Modify** — update the facts that become false (see step 4) |

## 7. Test Plan (xUnit, existing test project)

New formatter and console assertions build expected text with `Environment.NewLine`, not `"\n"`, so they do not inherit the Linux-only assumption in some existing formatter tests (that pre-existing issue is not fixed here, except in lines that are rewritten anyway).

**TaskManagerTests**
- `AddTask_NewTask_IsPending` — added task has `IsCompleted == false` and the trimmed title.
- `CompleteTask_ValidNumber_MarksTaskCompleted` — returned item and snapshot both show completed.
- `CompleteTask_FirstAndLastTask_MarkTheRightOne` — Theory over 1 and Count on a multi-task list: only that task is completed (guards the 1-based → 0-based conversion).
- `CompleteTask_KeepsTaskInListAndOrder` — count and order unchanged after completion.
- `CompleteTask_DoesNotAffectOtherTasks` — only the selected task changes.
- `CompleteTask_NumberZeroNegativeOrTooLarge_Throws` — `ArgumentOutOfRangeException` (Theory: 0, -1, Count+1); `ParamName == "taskNumber"`; message contains `Task number must be between 1 and <Count>.`; state unchanged.
- `CompleteTask_EmptyList_Throws` — `ArgumentOutOfRangeException`.
- `CompleteTask_AlreadyCompleted_Throws` — `InvalidOperationException` with "Task is already completed."; state unchanged.
- `CompleteTask_EarlierSnapshot_RemainsPending` — take a snapshot, complete a task, the earlier snapshot still shows it pending while a new snapshot shows it completed.
- Existing snapshot/order/empty/validation tests are adapted to `TaskItem` and must still pass; `GetAllTasks_ReturnsIndependentCopy` still holds.

**TaskFormatterTests**
- Pending task renders `  1. [ ] Title`.
- Completed task renders `  1. [x] Title`.
- Mixed list renders correct marker per line, correct numbering and `Tasks (N total):` header.
- Empty list still renders "No tasks to display."
- Existing numbering/special-character tests adapted to the new line format.

**ConsoleApplicationTests** (scripted input via `StringReader`, output via `StringWriter`)
- AC1/AC2: Add → Complete (`4`, `1`) → Display: output shows the list before the prompt `Enter task number to complete: `, then `Task completed: <title>`, and the later Display shows `[x]`.
- AC5: with three tasks, complete the first and, in a second run, the last; only that line shows `[x]`.
- AC6: numbers `0` and `Count+1` print `Error: Task number must be between 1 and <Count>.`, the app keeps running, and a following Display shows no `[x]`.
- AC7: Theory over `abc`, empty line, `   `, `+1`, `-1`, `99999999999` prints `Error: Please enter a valid task number.`, keeps running, and a following Display shows no `[x]`. Padded valid input (`" 1 "`) completes the task.
- AC7a: end of input at the number prompt prints the same error, then the menu, then `Goodbye.` exactly once (ends with `Goodbye.` + newline).
- AC8: completing the same task twice prints `Error: Task is already completed.`; the list still shows exactly one `[x]`.
- AC9: option 4 with no tasks prints `No tasks to display.`, does not print the prompt, and returns to the menu.
- AC10: Exit via `3` and EOF still work; the invalid-choice message mentions option 4.

Validation: run `dotnet test` for the full suite, then manually run Add → Add → Complete → Display → Exit.

## 8. Implementation Steps (small, incremental)

1. Create `TaskItem`; migrate `TaskManager`, `TaskFormatter`, and **all affected existing tests, including `ConsoleApplicationTests.Run_AddThenDisplay_ShowsConfirmationAndTask` (`1. [ ] Buy milk`)**, with no behavior change except the marker format. Menu text and invalid-choice message stay unchanged in this step. Run tests.
2. Add `TaskManager.CompleteTask` with its unit tests. Run tests.
3. Add the console option 4 flow, update the `Menu` constant and invalid-choice expectation, and add the console tests. Run tests.
4. Update `docs/architecture/overview.md`: remove "task completion" from the not-present list; task is a `TaskItem` (title + completion flag) instead of a plain `string`; menu text and option 4 in the interaction description; formatter and manager now share the `TaskItem` type (not only a BCL type); `_tasks` is `List<TaskItem>` mutated by `AddTask` and `CompleteTask`.
5. Manual end-to-end check.

## 9. Out of Scope

- Un-completing a task, deleting tasks, editing titles.
- Persistence (state remains in memory only).
- Filtering or sorting by status, and a completed-count summary in the header.
- Task IDs distinct from list position (acceptable because tasks are never removed or reordered).

## 10. Risks

- Changing `GetAllTasks()`'s return type and the list line format breaks existing formatter, manager **and console** tests (`1. Buy milk` assertion in step 1; `Menu` constant and invalid-choice text in step 3); each is migrated in the step that causes the break so every step ends green.
- Number-based selection relies on position stability; this holds as long as tasks are never removed or reordered. Revisit if delete/sort is added.
- `docs/architecture/overview.md` is Phase 0 input for future plans; leaving it stale would mislead the next feature, hence step 4.

## 11. Open Questions

Decisions made in this revision (flag any you want changed before approval):

1. **Out-of-range message**: `Task number must be between 1 and <Count>.` (plus the framework's ` (Parameter 'taskNumber')` suffix, as with the title error). Alternative: a custom message without the suffix by passing a null parameter name — rejected to keep `ParamName` and consistency.
2. **Parsing**: trimmed, digits-only, invariant culture; signed input is a format error. Alternative: accept `int.TryParse` defaults (allows `+2`) — rejected as culture-dependent and looser than needed.
3. **All tasks already completed**: option 4 still lists and prompts, then reports the already-completed error. Alternative: short-circuit with a dedicated message — deferred as extra behavior for little value.
4. **Menu order** keeps Exit as `3` with Complete as `4`, to preserve existing behavior.

## 12. Review Disposition

Source: [complete-task-review.md](../reviews/complete-task-review.md).

| Finding | Type | Decision | Justification / resolution |
|---------|------|----------|----------------------------|
| 1.1 Out-of-range message unspecified | Defect | **Accepted** | AC6 and design decision 2 fix the text, forbid the `actualValue` overload, and tests assert it. The ` (Parameter …)` suffix is kept for consistency with the existing title error. |
| 1.2 Console tests under-identified | Defect | **Accepted** | Section 1 table, step 1/3 split, Files table and Risks updated. Verified: the `1. Buy milk` assertion breaks in step 1; `Menu` and invalid-choice text break in step 3. |
| 1.3 Empty-list detection duplicates text | Defect | **Accepted** | Flow reuses `DisplayTasks()` (formatter text) and then checks `Count == 0`; no literal in the console layer. |
| 1.4 Parsing rules undefined | Defect | **Accepted** | `NumberStyles.None` + invariant culture + trim; edge cases listed in AC7 and tests. |
| 1.5 AC7 ambiguous on EOF | Defect | **Accepted** | Split into AC7 and AC7a with an exact sequence. |
| 1.6 overview.md update missing | Defect | **Accepted** | Added to Files to Modify and as step 4. The file is not edited by this revision. |
| 1.7 Plan template deviation | Minor defect | **Accepted** | Sections reordered to the template; verification noted in section 1; Open Questions added. |
| Missing: all tasks completed | Gap | **Accepted as decision** | Recorded as Open Question 3; behavior unchanged. |
| 3.1 Task number in domain API | Preference | **Rejected** | A 0-based index would move off-by-one risk into the untested UI layer; the coupling is documented in design decision 2 and Risks. |
| 3.2 Exceptions for user errors | Preference | **Rejected** | Matches existing `AddTask` validation pattern and the overview's stated decision. |
| 3.3 Broad `InvalidOperationException` catch | Low defect | **Accepted** | `try` wraps only the `CompleteTask` call (flow step 6); no custom exception type. |
| 3.4 Menu order | Preference | **Rejected** | Preserving `3` = Exit is the stronger constraint; noted in design decision 4. |
| 3.5 Record invariants | Note | **Accepted (note only)** | One line in design decision 1; no extra machinery. |
| 3.6 Architecture claims hold | No defect | — | Overview staleness is covered by 1.6. |
| 4: boundary tests (1 and Count) | Gap | **Accepted** | `CompleteTask_FirstAndLastTask_MarkTheRightOne`, plus console AC5 tests. |
| 4: snapshot isolation after completion | Gap | **Accepted** | `CompleteTask_EarlierSnapshot_RemainsPending`. |
| 4: state unchanged after failed console completion | Gap | **Accepted** | Console tests for AC6/AC7/AC8 follow with Display and assert no (or exactly one) `[x]`. |
| 4: EOF at the complete prompt; AC1 prompt/list | Gap | **Accepted** | AC7a and AC1 tests added. |
| 4: `Environment.NewLine` in new assertions | Gap | **Accepted** | Stated at the top of the Test Plan; the pre-existing issue is not otherwise fixed. |
| 5: Unnecessary complexity | — | None found | No change. |
