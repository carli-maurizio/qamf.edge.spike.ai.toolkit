# Feature Plan: Complete Task

Status: Proposed — awaiting approval. No code has been implemented.

## 1. Requirements

- Users can select an existing task and mark it as completed.
- Completed tasks remain in the list.
- The task list distinguishes completed and pending tasks.
- Existing functionality (Add, Display, Exit, validation, EOF handling) continues to work.

## 2. Current State

| Component | Responsibility | Relevant detail |
|-----------|----------------|-----------------|
| `Program.cs` | Composition root | Creates `TaskManager`, `TaskFormatter`, `ConsoleApplication` and calls `Run()` |
| `ConsoleApplication` | Interaction loop and console I/O | `Run()` loop, `ProcessNextInteraction()` dispatches menu options 1/2/3 |
| `TaskManager` | Application/domain operations | Stores `List<string>`; `AddTask` validates, `GetAllTasks` returns a snapshot |
| `TaskFormatter` | Presentation formatting | `Format(IReadOnlyList<string>)` produces the numbered list |

A task is currently a bare `string`, so it cannot carry completion state. This is the only structural obstacle to the feature.

## 3. Design Decisions

1. **Introduce a minimal `TaskItem` type** (`record TaskItem(string Title, bool IsCompleted)`), in its own file `TaskItem.cs`.
   - Rationale: completion state must be stored per task; the plan for "Display All Tasks" explicitly deferred this as a refactoring that would be needed once status was added.
   - Immutable record: completing a task replaces the item at its index with `item with { IsCompleted = true }`. Returned snapshots can never mutate manager state.
   - Rejected alternatives: a parallel `HashSet<int>` or `List<bool>` (fragile, indexes drift from titles); a mutable `Task` class with a public setter (leaks mutation through snapshots).
   - No interface, repository or base class is introduced.
2. **`TaskManager.CompleteTask(int taskNumber)`** is the single new business operation.
   - Task numbers are 1-based and match the numbers shown by the formatter, so the user selects the task by what they see.
   - Business rules live in `TaskManager`, not in the console layer:
     - Number outside `1..Count` → `ArgumentOutOfRangeException`.
     - Task already completed → `InvalidOperationException` ("Task is already completed.").
   - Returns the completed `TaskItem` so the caller can confirm to the user without a second lookup.
3. **`GetAllTasks()` returns `IReadOnlyList<TaskItem>`** (still a snapshot). `AddTask` keeps its current signature and return value (the trimmed title) and creates items as pending.
4. **Menu numbering is preserved.** Existing options keep their numbers (`1` Add, `2` Display, `3` Exit) and `4` Complete is added: `1) Add  2) Display  3) Exit  4) Complete`. This avoids changing existing behavior and existing tests that send `3` to exit. The invalid-choice message becomes "Invalid choice. Please enter 1, 2, 3, or 4."
5. **Formatting marks status with a text marker**: `[ ]` for pending and `[x]` for completed. The header line `Tasks (N total):` and the numbering are unchanged. Plain ASCII is used so output works in any terminal and is easy to assert in tests.
   ```
   Tasks (3 total):
     1. [x] Buy groceries
     2. [ ] Write report
     3. [ ] Call dentist
   ```
6. **Complete interaction flow** in `ConsoleApplication`:
   1. If there are no tasks, print "No tasks to display." and return to the menu.
   2. Otherwise print the formatted list so the user can see the numbers.
   3. Prompt "Enter task number to complete: ".
   4. Non-numeric input (or EOF/null) → "Error: Please enter a valid task number." and return to the menu.
   5. Call `_manager.CompleteTask(number)`; on success print "Task completed: <title>".
   6. Catch `ArgumentOutOfRangeException` and `InvalidOperationException`, print `Error: <message>`, return to the menu.

## 4. Architecture Compliance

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

## 5. Acceptance Criteria

- **AC1**: Choosing option 4 lists the tasks and prompts for a task number.
- **AC2**: Entering a valid number of a pending task marks that task completed and confirms with "Task completed: <title>".
- **AC3**: A completed task remains in the list, in the same position, and is not duplicated or removed.
- **AC4**: The task list shows `[x]` for completed tasks and `[ ]` for pending tasks.
- **AC5**: Completing one task does not change any other task.
- **AC6**: A number below 1 or above the task count shows an error and changes nothing.
- **AC7**: Non-numeric input or end of input shows an error and changes nothing; the application stays running (or exits cleanly on EOF at the next menu read).
- **AC8**: Trying to complete an already completed task shows an error and changes nothing.
- **AC9**: Choosing option 4 with no tasks shows "No tasks to display." and returns to the menu.
- **AC10**: Add, Display, Exit, title validation, and EOF handling behave as before (apart from the list now showing status markers and the menu/invalid-choice text including option 4).

## 6. Files to Change

| File | Change |
|------|--------|
| `TaskItem.cs` | **Create** — `TaskItem(string Title, bool IsCompleted)` record |
| `TaskManager.cs` | **Modify** — store `List<TaskItem>`; `AddTask` adds a pending item; `GetAllTasks` returns `IReadOnlyList<TaskItem>`; add `CompleteTask(int taskNumber)` |
| `TaskFormatter.cs` | **Modify** — accept `IReadOnlyList<TaskItem>`; render `[ ]` / `[x]` marker |
| `ConsoleApplication.cs` | **Modify** — add menu text and `case "4"`; add private `CompleteTask()`; update invalid-choice message |
| `Program.cs` | No change |
| `TaskTrackerTests/TaskManagerTests.cs` | **Modify** — adapt to `TaskItem`; add completion tests |
| `TaskTrackerTests/TaskFormatterTests.cs` | **Modify** — adapt to `TaskItem`; add marker tests |
| `TaskTrackerTests/ConsoleApplicationTests.cs` | **Modify** — update menu/invalid-choice expectations; add complete-flow tests |

## 7. Test Plan (xUnit, existing test project)

**TaskManagerTests**
- `AddTask_NewTask_IsPending` — added task has `IsCompleted == false` and the trimmed title.
- `CompleteTask_ValidNumber_MarksTaskCompleted` — returned item and snapshot both show completed.
- `CompleteTask_KeepsTaskInListAndOrder` — count and order unchanged after completion.
- `CompleteTask_DoesNotAffectOtherTasks` — only the selected task changes.
- `CompleteTask_NumberZeroNegativeOrTooLarge_Throws` — `ArgumentOutOfRangeException` (Theory: 0, -1, Count+1); state unchanged.
- `CompleteTask_EmptyList_Throws` — `ArgumentOutOfRangeException`.
- `CompleteTask_AlreadyCompleted_Throws` — `InvalidOperationException`.
- Existing snapshot/order/empty/validation tests are adapted to `TaskItem` and must still pass; `GetAllTasks_ReturnsIndependentCopy` still holds.

**TaskFormatterTests**
- Pending task renders `  1. [ ] Title`.
- Completed task renders `  1. [x] Title`.
- Mixed list renders correct marker per line, correct numbering and `Tasks (N total):` header.
- Empty list still renders "No tasks to display."
- Existing numbering/special-character tests adapted to the new line format.

**ConsoleApplicationTests** (scripted input via `StringReader`, output via `StringWriter`)
- Add → Complete (`4`, `1`) → Display shows `[x]` and "Task completed: <title>".
- Complete with an out-of-range number prints an error and the app keeps running.
- Complete with non-numeric input prints an error and the app keeps running.
- Complete an already completed task prints an error.
- Complete with no tasks prints "No tasks to display.".
- Exit via `3` and EOF still work; invalid choice message mentions option 4.

Validation: run `dotnet test` for the full suite, then manually run Add → Add → Complete → Display → Exit.

## 8. Implementation Steps (small, incremental)

1. Create `TaskItem`; migrate `TaskManager`, `TaskFormatter`, and existing tests to it with no behavior change except the marker format. Run tests.
2. Add `TaskManager.CompleteTask` with its unit tests. Run tests.
3. Add the console option 4 flow with its tests. Run tests.
4. Manual end-to-end check.

## 9. Out of Scope

- Un-completing a task, deleting tasks, editing titles.
- Persistence (state remains in memory only).
- Filtering or sorting by status, and a completed-count summary in the header.
- Task IDs distinct from list position (acceptable because tasks are never removed or reordered).

## 10. Risks

- Changing `GetAllTasks()`'s return type and the list line format breaks existing formatter/manager tests; they are migrated in step 1 before new behavior is added.
- Number-based selection relies on position stability; this holds as long as tasks are never removed or reordered. Revisit if delete/sort is added.
