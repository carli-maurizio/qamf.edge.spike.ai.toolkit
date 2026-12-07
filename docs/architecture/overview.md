# TaskTracker – Architecture Overview

Describes the code as it exists today. **[Fact]** = directly observable in source; **[Inferred]** = design intent deduced from the code, not stated anywhere.

## 1. Purpose and scope

- **[Fact]** A .NET 10 (`net10.0`) console application for managing an in-memory list of tasks. Nullable reference types and implicit usings are enabled ([TaskTracker.csproj](../../TaskTracker.csproj)).
- **[Fact]** Supported operations: add a task, display all tasks, complete a task, exit.
- **[Fact]** Not present: persistence, task identifiers, task removal/un-completion, configuration, logging, external dependencies. A task is a `TaskItem` (title + completion flag).
- **[Fact]** Completed tasks stay in the list and are shown with a `[x]` marker (pending: `[ ]`). Tasks are selected by their 1-based position in the displayed list.

## 2. Components

All production types are in the single namespace `TaskTracker`, in one project, in the repository root.

| Component | File | Responsibility |
|---|---|---|
| Entry point | [Program.cs](../../Program.cs) | Top-level statements: construct `TaskManager`, `TaskFormatter`, `ConsoleApplication` (with `Console.In`/`Console.Out`) and call `Run()`. |
| `TaskItem` | [TaskItem.cs](../../TaskItem.cs) | Immutable record `TaskItem(string Title, bool IsCompleted)`; the shared task type. |
| `ConsoleApplication` | [ConsoleApplication.cs](../../ConsoleApplication.cs) | Menu loop, reading input, dispatching choices, parsing the task number, writing all prompts/messages, mapping `ArgumentException` (add) and `ArgumentOutOfRangeException`/`InvalidOperationException` (complete) to an `Error:` line. |
| `TaskManager` | [TaskManager.cs](../../TaskManager.cs) | Owns the task collection; validates and normalizes (trims) titles on add; completes tasks by 1-based number; returns a snapshot of tasks. |
| `TaskFormatter` | [TaskFormatter.cs](../../TaskFormatter.cs) | Pure conversion of a task list into display text (empty message, count header, numbered lines with `[ ]`/`[x]` status marker). |

Tests ([TaskTrackerTests/](../../TaskTrackerTests)): xUnit project with one test class per production class; references the main project.

## 3. Boundaries and dependency direction

```
Program ──> ConsoleApplication ──> TaskManager
                    │
                    └────────────> TaskFormatter
```

- **[Fact]** `ConsoleApplication` depends on the concrete `TaskManager` and `TaskFormatter` classes (no interfaces) and on `TextReader`/`TextWriter` abstractions.
- **[Fact]** `TaskManager` and `TaskFormatter` depend only on `TaskItem` (no I/O, no console types). They do not know about `ConsoleApplication` or each other.
- **[Fact]** The formatter consumes `IReadOnlyList<TaskItem>`; the manager exposes that type. The coupling between them is the shared `TaskItem` record, mediated by `ConsoleApplication`.
- **[Fact]** Only `Program.cs` references `Console`. All other code writes/reads via injected `TextWriter`/`TextReader`.
- **[Fact]** Boundaries are namespace/class-level only; there are no separate assemblies or enforcement tests for dependency direction. The test project is excluded from the main compile via `<Compile Remove="TaskTrackerTests/**/*.cs" />`.
- **[Inferred]** Intent: keep domain state/rules (`TaskManager`) and presentation text (`TaskFormatter`) free of I/O, with `ConsoleApplication` as the only orchestrating layer.

## 4. Lifecycle and interaction flow

1. **Startup/composition** – `Program.cs` wires objects and calls `Run()`; it contains no workflow logic.
2. **Loop** – `Run()` repeats `ProcessNextInteraction()` until it returns `false`, then writes `Goodbye.` once.
3. **One interaction** – print menu (`1) Add  2) Display  3) Exit  4) Complete`), read a line, then:
   - `"1"` → prompt for title, call `TaskManager.AddTask`, print `Task added: <trimmed title>`; on `ArgumentException` print `Error: <message>`; loop continues.
   - `"2"` → `TaskFormatter.Format(TaskManager.GetAllTasks())`, print result.
   - `"3"` or `null` (end of input) → return `false`.
   - `"4"` → display the list (as option 2); if empty, return to the menu without prompting. Otherwise prompt `Enter task number to complete: `, parse the trimmed line as digits only (invariant culture); on failure (including end of input) print `Error: Please enter a valid task number.`. Otherwise call `TaskManager.CompleteTask` and print `Task completed: <title>`; on `ArgumentOutOfRangeException` or `InvalidOperationException` (already completed) print `Error: <message>`. Loop continues.
   - anything else → print invalid-choice message (`1, 2, 3, or 4`); loop continues.
4. **Termination** – by exit option or end of input at the menu. End of input at the title prompt is treated as an empty title (error shown), and at the task-number prompt as an invalid number (error shown); the loop then ends at the next menu read. Exit returns normally; no exit codes or process-level handling.

## 5. Domain state ownership

- **[Fact]** The only state is `TaskManager._tasks` (`List<TaskItem>`), private and mutated only by `AddTask` (appends a pending item) and `CompleteTask` (replaces the item at the index with a completed copy).
- **[Fact]** `GetAllTasks()` returns a copy (`ToArray()`) of immutable records, so callers cannot mutate internal state; later additions or completions do not affect earlier snapshots.
- **[Fact]** Insertion order is preserved; duplicates are allowed; no size limit.
- **[Fact]** Business rules live in `TaskManager`: null/empty/whitespace titles are rejected with `ArgumentException`; stored titles are trimmed; a task number outside `1..Count` throws `ArgumentOutOfRangeException`; completing an already completed task throws `InvalidOperationException`; a failed call leaves state unchanged.
- **[Fact]** `ConsoleApplication` and `TaskFormatter` hold no task state. State lifetime is the process; one `TaskManager` instance is created in `Program.cs`.
- **[Fact]** Not thread-safe; no synchronization.

## 6. Architectural decisions reflected in the implementation

- **Thin entry point** (fact: `Program.cs` is composition + start only). Matches the guidelines in `.github/instructions/architecture.instructions.md`.
- **Lifecycle loop separated from per-interaction handling** (fact: `Run` vs `ProcessNextInteraction`, plus one private method per menu action).
- **Constructor injection of I/O streams** (fact) – **[Inferred]** to make `ConsoleApplication` testable with `StringReader`/`StringWriter`; `ConsoleApplicationTests` does exactly this.
- **Validation in the domain, error presentation in the UI** (fact: manager throws, application catches and formats the message).
- **Manager returns the stored (trimmed) title** (fact) so the UI confirms what was actually stored without re-deriving it.
- **Defensive snapshot on read** (fact: `ToArray()`; covered by `GetAllTasks_ReturnsIndependentCopy`).
- **Presentation formatting extracted to a stateless class** (fact) – **[Inferred]** to allow unit testing without I/O.
- **Concrete classes, no interfaces/DI container, no extra projects** (fact) – **[Inferred]** consistent with the "keep it simple / avoid unnecessary abstractions" guidance in `.github/copilot-instructions.md`.
- **Test coverage** (fact): each class has a dedicated xUnit test class; `ConsoleApplication` is tested end-to-end through its reader/writer.
- **Project history** (fact): `docs/plans/` and `docs/reviews/` hold earlier feature plans and architecture reviews; they may describe past states of the code and should be checked against source.
