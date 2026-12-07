# Plan: Architecture Refactoring (F1, F2, F3, F4, F7)

- **Source:** [architecture-compliance-sonnet.md](../reviews/architecture-compliance-sonnet.md)
- **Status:** Proposed, awaiting approval. No code has been changed.
- **Constraints:** Preserve observable behavior. No new projects. No new interfaces.

## 1. Scope

| Finding | Summary | Recommendation | In scope |
|---|---|---|---|
| F1 | `Program.cs` mixes composition, loop, handlers, parsing, error reporting | R1 | Yes |
| F2 | `GetAllTasks()` returns a live view; `GetAllTasks_ReturnsIndependentCopy` is vacuous | R3 | Yes |
| F3 | `Program` re-applies `Trim()` and `?? string.Empty` (domain rule leak) | R2 | Yes |
| F4 | No seam for console I/O, so the interaction flow is untested | R1 | Yes |
| F7 | Two exit paths, duplicated "Goodbye." | R1 | Yes |
| F5, F6 | Unenforced boundaries; `TaskManager` mixes validation and storage; string tasks | R4 / deferred | No |

## 2. Design decisions

1. **One new class, `ConsoleApplication`, with `Run()`.** It receives `TaskManager`, `TaskFormatter`, `TextReader` and `TextWriter` through its constructor. This resolves F1 and F4 with a single class. The BCL types `TextReader`/`TextWriter` are the seam, so no `IConsole` interface is needed.
   - Rejected: command-pattern handler per option (over-engineering for three options); interfaces for `TaskManager`/`TaskFormatter` (no second implementation, and the guidelines discourage unnecessary abstractions).
2. **`Program.cs` only composes and starts.** It builds the objects with `Console.In`/`Console.Out` and calls `Run()`.
3. **`TaskManager.AddTask` returns the stored (trimmed) title** (`void` to `string`). The UI prints what the domain stored and no longer repeats the normalization rule. This resolves F3.
4. **`GetAllTasks()` returns a snapshot** (`_tasks.ToArray()`, still typed `IReadOnlyList<string>`). The returned list no longer changes when tasks are added later. The snapshot semantics are what the original feature plan ([display-all-tasks.md](./display-all-tasks.md)) already described. This resolves F2.
5. **Lifecycle and interaction processing are separate methods** (F1, F7).
   - `Run()` controls only the application lifecycle: it repeats interactions while the application should continue, then terminates by writing "Goodbye." once. It does not write the menu, read input or inspect the choice.
   - `ProcessNextInteraction()` processes exactly one interaction: it shows the menu, reads the choice, dispatches it to the matching operation, and returns whether the application should continue (`false` for option `3` or end of input).
   - The operations (`AddTask`, `DisplayTasks`, invalid-choice message) are separate private methods called by `ProcessNextInteraction()`.
   - Termination has a single exit path, because the only place that ends the loop is the `false` result, and the only place that says goodbye is `Run()`.

## 3. Behavior to preserve

All console output stays byte-for-byte identical, including the leading `\n` in the menu and in the display output.

| Situation | Output |
|---|---|
| Menu | `\n1) Add  2) Display  3) Exit` then the `Choose an option: ` prompt (no newline) |
| Choice `1` | `Enter task title: `, then `Task added: <trimmed title>` or `Error: <message>` |
| Choice `2` | `\n` + formatter output |
| Choice `3` or EOF at the menu | `Goodbye.`, then exit |
| Other choice | `Invalid choice. Please enter 1, 2, or 3.` |
| EOF at the title prompt (`null`) | Treated as an empty title, so `Error: Task title cannot be empty or whitespace-only.` is shown, then the menu loop continues; the next read returns `null` and exits through the "Goodbye." path |

The `null` title handling moves into `ConsoleApplication` as `title ?? string.Empty`. It is a UI concern (an input-source quirk), not a domain rule, so it stays on the UI side. The review's mention of it under F3 is covered by keeping that single coalescing at the I/O edge and removing only the duplicated `Trim()`.

## 4. Planned structure

```
Program.cs              compose + Run()                    (~5 lines)
ConsoleApplication.cs   lifecycle (Run), one interaction (ProcessNextInteraction), operations (new)
TaskManager.cs          validation + storage (AddTask returns string, GetAllTasks snapshots)
TaskFormatter.cs        unchanged
```

Sketch of `ConsoleApplication` (illustrative only):

| Method | Level | Responsibility |
|---|---|---|
| `Run()` (public) | Lifecycle | `while (ProcessNextInteraction()) { }` then write "Goodbye." once. Nothing else. |
| `ProcessNextInteraction()` (private, returns `bool`) | One interaction | Write the menu and prompt, read the choice. If it is `null` or `"3"`, return `false`. Otherwise dispatch (`"1"` to `AddTask()`, `"2"` to `DisplayTasks()`, anything else to `ShowInvalidChoice()`) and return `true`. |
| `AddTask()` (private) | Operation | Prompt for the title, call `TaskManager.AddTask(title ?? string.Empty)`, write `Task added: <returned title>` or `Error: <message>`. |
| `DisplayTasks()` (private) | Operation | Write `\n` + formatter output for `GetAllTasks()`. |
| `ShowInvalidChoice()` (private) | Operation | Write the invalid-choice message. May stay inline in the `switch` default if a one-line method adds nothing. |

Illustrative shape (not implementation):

```
Run():                      while (ProcessNextInteraction()) { }   Goodbye
ProcessNextInteraction():   menu -> read -> (null | "3") ? false : dispatch -> true
```

The `Goodbye.` output order is preserved: for option `3` or EOF it is the last output, as today. The EOF-at-title case also behaves as today, because `AddTask()` returns control to `Run()`, whose next interaction reads `null` and returns `false`.

Dependency direction stays one-way: `Program` → `ConsoleApplication` → `TaskManager` / `TaskFormatter`. The domain and formatter still have no reference to the console.

## 5. Incremental steps

Each step builds and passes the tests on its own.

1. **F2 (test first).** Rewrite `GetAllTasks_ReturnsIndependentCopy` so it fails with the current code: take `before = GetAllTasks()`, call `AddTask("B")`, assert `before` still has one element and `GetAllTasks()` has two. Then change `GetAllTasks()` to return `_tasks.ToArray()`.
2. **F3.** Change `TaskManager.AddTask` to return the trimmed title. Update the `AddTask_TrimsWhitespace` test or add one assertion on the return value. Callers that ignore it still compile.
3. **F1, F4, F7.** Add `ConsoleApplication.cs` with the structure in section 4: `Run()` for the lifecycle, `ProcessNextInteraction()` for one interaction, and private operation methods. Move the existing menu, dispatch, `AddTask` and `DisplayTasks` code into them. Use the returned title for the confirmation, with no `Trim()`. Reduce `Program.cs` to composition and `Run()`.
4. **Tests for `ConsoleApplication`** in a new `ConsoleApplicationTests.cs` in the existing test project, using `StringReader` and `StringWriter` (see section 6).
5. **Verify.** Run `dotnet test TaskTrackerTests`. Run the app manually for a short session (add, display, invalid choice, exit) and compare the output with the table in section 3.

## 6. Test plan

New `ConsoleApplicationTests` cases, each asserting on the `StringWriter` output. A few focused cases, not exhaustive:

| Case | Input | Expected |
|---|---|---|
| Exit option | `3` | Ends with `Goodbye.` once |
| EOF at the menu | empty input | Ends with `Goodbye.` once |
| Add then display | `1`, `Buy milk`, `2`, `3` | Contains `Task added: Buy milk` and `1. Buy milk` |
| Whitespace title is trimmed in the confirmation | `1`, `  Buy milk  `, `3` | Contains `Task added: Buy milk` |
| Empty title | `1`, empty line, `3` | Contains `Error: Task title cannot be empty or whitespace-only.`; the app keeps running |
| EOF at the title prompt | `1` only | Shows the error, then exits with a single `Goodbye.` |
| Invalid choice | `x`, `3` | Contains `Invalid choice. Please enter 1, 2, or 3.` |

Changed `TaskManager` tests: the snapshot test (step 1) and the return value of `AddTask` (step 2). `TaskFormatterTests` are unchanged.

## 7. Risks and mitigations

| Risk | Mitigation |
|---|---|
| Output differs subtly (newlines, prompt without a newline) | Assert exact strings in the tests; compare manually with the table in section 3 |
| `Console.Out` autoflush or encoding differences | Pass `Console.In`/`Console.Out` unchanged; no wrapping |
| `AddTask` signature change breaks callers | Only `Program.cs` and tests call it; a `void` to `string` change compiles for callers that ignore the result |
| The class grows into a new "god class" | It contains only the loop and three handlers; the domain stays in `TaskManager` |

## 8. Out of scope

- F5 (architecture test or analyzer, access modifiers): revisit when an application or infrastructure layer exists. Making `ConsoleApplication` `internal` was considered and skipped, because tests would then need `InternalsVisibleTo` for no benefit at this size.
- F6 (`TaskItem` type, repository, persistence): revisit when persistence or richer task data is added.
- New projects, interfaces, DI containers, and a command pattern.

## 9. Acceptance criteria

- `Program.cs` contains only composition and the call to `Run()`.
- Console output is identical to the current behavior for every scenario in section 3.
- `GetAllTasks()` results do not change after later `AddTask` calls, and a test proves it.
- The UI no longer calls `Trim()` on titles.
- "Goodbye." is written from one place in the code (`Run()`).
- `Run()` contains no console reads or writes of menu or prompt text and no choice inspection. It only repeats `ProcessNextInteraction()` and terminates.
- `ProcessNextInteraction()` handles exactly one menu interaction and signals through its `bool` result whether to continue.
- No new project and no new interface. All tests pass.
