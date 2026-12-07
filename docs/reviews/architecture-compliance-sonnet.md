# Architecture Compliance Review — TaskTracker

- **Rule source:** `.github/instructions/architecture.instructions.md` (sections 1–7)
- **Scope:** [Program.cs](../../Program.cs), [TaskManager.cs](../../TaskManager.cs), [TaskFormatter.cs](../../TaskFormatter.cs), [TaskTracker.csproj](../../TaskTracker.csproj), [TaskTrackerTests/](../../TaskTrackerTests)
- **Method:** Fresh review of the current source only. No earlier reviews were consulted. No project source file was modified. `dotnet test TaskTrackerTests` was run to check test behaviour: 14/14 pass.

## 1. Current structure

| Component | Kind | Responsibilities actually found |
|---|---|---|
| [Program.cs](../../Program.cs) (top-level statements, 56 lines) | Entry point | Composition (L3–4), menu rendering and input parsing (L8–10), lifecycle/termination (L12–16, L26–28), command dispatch (L18–32), the "add" and "display" workflows (L35–56), console I/O and error reporting (L37–47) |
| [TaskManager](../../TaskManager.cs) | Class | Title validation and trimming (L9–14), in-memory storage (L5, L14), read access (L17–20) |
| [TaskFormatter](../../TaskFormatter.cs) | Class | Pure text rendering of a task list (L5–23) |
| Projects | 2 | `TaskTracker.csproj` (Exe, tests excluded via `Compile Remove`, L11) and `TaskTrackerTests` (xUnit, `ProjectReference` to the exe, L20) |

Dependency graph, verified from `using` and `new` expressions:

```
Program ──new──▶ TaskManager   (concrete)
Program ──new──▶ TaskFormatter (concrete)
Program ──────▶ System.Console (static)
TaskManager, TaskFormatter ──▶ BCL only (no Console, no cross references)
```

## 2. Compliance matrix

Legend: ✅ compliant · ⚠️ partially compliant · ❌ violation · ➖ not applicable.

### §1 General Principles

| # | Rule | Status | Evidence |
|---|---|---|---|
| 1.1 | High cohesion, low coupling | ⚠️ | `TaskManager` and `TaskFormatter` are cohesive and do not reference each other or `Console`. `Program` has low cohesion because it holds six unrelated responsibilities (see §2 below). It is coupled to the concrete types and to the static `Console` (L3–4, L10, L38). |
| 1.2 | SOLID where applicable | ⚠️ | **S:** `TaskFormatter` meets it. `Program` does not: menu, parsing, workflows and error reporting each change for different reasons. `TaskManager` mixes validation with storage (a mild issue at this size). **O/L/I:** no abstractions or hierarchies, so nothing to assess. **D:** `Program` depends on concrete classes (L3–4, L35, L51). Not harmful today, but the entry point cannot be tested without real console I/O. |
| 1.3 | Simple, explicit, maintainable | ✅ | About 100 lines of production code, explicit control flow, no hidden framework magic. |
| 1.4 | Separate responsibilities by reason for change | ❌ | Rendering changes (`TaskFormatter`) are isolated. Menu text, option parsing, "add task" feedback ([Program.cs:43](../../Program.cs)) and termination policy all sit in one file. Changing the menu, the feedback wording or the exit behaviour edits the same unit. |
| 1.5 | No unnecessary abstractions or premature optimization | ✅ | No interfaces, factories or layers. The code has no speculative abstraction. |
| 1.6 | Design for testability | ⚠️ | The business logic and the formatter are pure and have 14 passing tests (9 for `TaskManager`, 5 for `TaskFormatter`). `Program` is untestable: top-level statements with static `Console.ReadLine`/`WriteLine` and no seam for input or output. No test covers menu flow, the `null` input (EOF) path, or the error path. One existing test is also vacuous (see 6.4). |

### §2 Application Entry Points

| # | Rule | Status | Evidence |
|---|---|---|---|
| 2.1 | Entry point limited to composition and initialization | ⚠️ | Composition is present (L3–4) but is mixed with interaction code in the same file. |
| 2.2 | …starting the application | ⚠️ | The loop starts at L6 and is itself the application workflow, not a call to a dedicated runner. |
| 2.3 | …managing termination | ⚠️ | Termination is handled inline in two different ways: `break` on EOF (L12–16) and `return` on option 3 (L26–28). Both print "Goodbye." (duplicated at L14 and L27). |
| 2.4 | Delegate workflows, user interaction and business operations to dedicated components | ❌ | Interaction (prompting, reading, dispatching: L8–32), workflows (`AddTask` L35–49, `DisplayTasks` L51–56) and user-facing error handling (L45–48) all live in the entry-point file. Only validation and formatting are delegated. |

### §3 Separation of Responsibilities

| # | Rule | Status | Evidence |
|---|---|---|---|
| 3.1 | Distinguish lifecycle / interaction / use cases / domain rules / infrastructure + presentation | ❌ | These categories are not distinct for the application layer. Lifecycle, interaction processing and use cases are all in `Program.cs`. Domain rules (non-empty title, trim) are in `TaskManager`. Storage is a private `List<string>` inside `TaskManager` ([L5](../../TaskManager.cs)), so there is no separate infrastructure. Presentation is split between `TaskFormatter` (list rendering) and `Program` (menu and messages). |
| 3.2 | Cohesive methods | ⚠️ | `AddTask`, `GetAllTasks` and `Format` are cohesive. The top-level loop is not: it renders the menu, reads input, handles EOF, dispatches and exits. The local `AddTask` prompts, calls the domain, re-applies `Trim()` and reports errors. |
| 3.3 | Separate control flow from the operations it executes | ❌ | The `while`/`switch` (L6–33) directly contains console writes and the exit decision. There is no separate "run loop" and "handle command" split. |
| 3.4 | Don't mix unrelated responsibilities in a layer | ⚠️ | In the presentation layer, `Program` mixes menu rendering, parsing and task-added/error messages, while `TaskFormatter` handles list rendering only. In the domain/application layer, `TaskManager` combines the use case ("add task") with the validation rule and in-memory persistence. This is acceptable at current size but is the first thing to split if persistence is added. |

### §4 Dependency Direction

| # | Rule | Status | Evidence |
|---|---|---|---|
| 4.1 | Domain logic must not depend on presentation or infrastructure | ✅ | [TaskManager.cs](../../TaskManager.cs) has no `using` and no reference to `Console`, `TaskFormatter` or I/O. |
| 4.2 | Use cases must not depend on a concrete UI technology | ⚠️ | The use-case logic that exists (`TaskManager`) is UI-free. However, the orchestration of each use case lives in `Program`, which is welded to `System.Console` (L10, L38, L43, L47, L55). It is the UI, so the rule is not breached, but a use-case layer has no existence apart from the UI. |
| 4.3 | Infrastructure dependencies point toward the core | ➖ | No infrastructure exists (no files, DB or network). Storage is in-memory inside `TaskManager`. |
| 4.4 | Dependency inversion where it establishes a meaningful boundary | ⚠️ | There is no abstraction between `Program` and its collaborators. This is defensible for `TaskManager`/`TaskFormatter`. The one boundary that would be meaningful is the console (a `TextReader`/`TextWriter`, or an `IConsole`), which would make the interaction loop testable. |
| 4.5 | Boundaries explicit and verifiable | ❌ | All types are `public` in a single namespace `TaskTracker`, in one assembly. There is no architecture test or analyzer. The one-way dependency of domain and formatter on nothing is an accident of the current code, not something enforced. |
| 4.6 | Domain rules not leaked to outer layers | ❌ | [Program.cs:43](../../Program.cs) re-applies `title?.Trim()` to print the confirmation. This duplicates the normalization rule from [TaskManager.cs:14](../../TaskManager.cs). If the rule changes, the message will report a different value than the stored one. Likewise `title ?? string.Empty` (L42) converts `null` to the empty-title error in the UI. |

### §5 Modularity

| # | Rule | Status | Evidence |
|---|---|---|---|
| 5.1 | Organize components by responsibility and boundary | ⚠️ | Three production files exist. Responsibility separation across files holds for domain and formatter only. `Program.cs` contains the workflow code that should have its own component. |
| 5.2 | Evaluate whether separate assemblies improve enforcement | ✅ | A single production assembly plus a test assembly is appropriate for ~100 lines of code. Splitting is not warranted yet. |
| 5.3 | Don't create projects solely to represent layers | ✅ | None created. Only the test project exists, and it has a clear purpose. |
| 5.4 | Every boundary has a clear purpose | ✅ | The only project boundary is production vs. tests. Minor note: the test project references an `Exe` project and the exe project excludes `TaskTrackerTests/**` via `Compile Remove` ([TaskTracker.csproj:11](../../TaskTracker.csproj)) because the test project is nested in the main project's folder. It works but is a workaround for the folder layout, not an architectural boundary. |

### §6 Code Design

| # | Rule | Status | Evidence |
|---|---|---|---|
| 6.1 | Methods focused and cohesive | ⚠️ | See 3.2. The domain and formatter methods qualify; the main loop does not. |
| 6.2 | Separate orchestration from individual operations | ❌ | The top-level loop orchestrates and also performs the operations: it prints the menu, reads the choice and prints the farewell inline (L8–16, L26–28). Only the two local functions are extracted. |
| 6.3 | Explicit control flow | ⚠️ | Mostly explicit. Two different exit mechanisms (`break` vs `return`) for the same intent, and a `while (true)` with exits spread across the body. |
| 6.4 | Minimize hidden state and side effects | ❌ | `GetAllTasks()` returns `_tasks.AsReadOnly()` ([TaskManager.cs:19](../../TaskManager.cs)), which is a live view over the mutable list, not a snapshot. A list previously returned will reflect later `AddTask` calls. The test `GetAllTasks_ReturnsIndependentCopy` ([TaskManagerTests.cs:73](../../TaskTrackerTests/TaskManagerTests.cs)) claims otherwise but is vacuous: `tasks as List<string>` is always `null` for a `ReadOnlyCollection<string>`, so `taskList?.Add("B")` does nothing and the assertions pass regardless. Its name documents a guarantee the code does not provide. |
| 6.5 | Don't mix abstraction levels within one method | ❌ | The main loop mixes high-level flow (dispatch) with low-level details (literal prompt strings, `Console.ReadLine`, null handling for EOF). Local `AddTask` mixes use-case invocation, string trimming and exception-to-message translation. |
| 6.6 | Meaningful names that communicate intent | ⚠️ | `TaskFormatter`, `Format`, `GetAllTasks`, `AddTask` are clear. `TaskManager` is a generic "Manager" name and hides that it is an in-memory repository plus validation. Tasks are modelled as bare `string`, so there is no domain type named in the code. |

### §7 Architecture Evaluation

| # | Rule | Status | Evidence |
|---|---|---|---|
| 7.1 | Examine actual behaviour and dependencies | ✅ | Source, project files and tests were read. Tests were executed (14/14 pass). |
| 7.2 | Verify compliance with the guidelines | ✅ | This matrix. |
| 7.3 | Identify concrete violations and consequences | ✅ | See §3. |
| 7.4 | Distinguish architectural defects from design preferences | ✅ | See §3, "Classification". |
| 7.5 | Consider alternatives and trade-offs | ✅ | See §4. |
| 7.6 | Recommendations proportional to the problem | ✅ | See §4. No new projects or interface layers are proposed. |
| 7.7 | Don't assume a working or tested design is well-designed | ✅ | All 14 tests pass, yet `Program` has no coverage, the domain leak (4.6) is undetected, and one test is vacuous (6.4). |

### Summary

| Status | Count |
|---|---|
| ✅ Compliant | 13 |
| ⚠️ Partial | 14 |
| ❌ Violation | 9 |
| ➖ N/A | 1 |

## 3. Findings

### Classification

| ID | Finding | Rules | Type | Consequence |
|---|---|---|---|---|
| F1 | `Program.cs` is entry point, application loop, command handlers, input parsing and error reporting at once | 1.4, 2.4, 3.1, 3.3, 6.2, 6.5 | **Architectural defect** | Any UI change edits the entry point; the interaction logic cannot be unit-tested. This is the central finding. |
| F2 | `GetAllTasks()` exposes a live view; test named "IndependentCopy" is vacuous | 6.4 | **Defect (behavioural and test quality)** | The encapsulation of `_tasks` is weaker than documented. A caller holding the previous result sees later mutations. The test gives false assurance. |
| F3 | `Program` re-trims the title for the confirmation message and coalesces `null` | 4.6 | **Architectural defect (rule leakage)** | The confirmation can diverge from the stored value if the normalization rule changes. |
| F4 | No seam for console I/O | 1.6, 4.2, 4.4 | **Architectural defect** (consequence of F1) | Menu flow, EOF handling and error output have no automated tests. |
| F5 | Boundaries unenforced: everything public in one namespace and assembly | 4.5 | **Design weakness** | Acceptable today. It will matter once an application or infrastructure layer appears. |
| F6 | `TaskManager` combines validation, use case and storage; tasks are bare strings | 3.4, 6.6 | **Design preference** | Fine at this size. Becomes an issue when persistence, IDs or status are added. |
| F7 | Two exit paths with duplicated "Goodbye." | 2.3, 6.3 | **Minor design issue** | Duplication; termination policy is not in one place. |

### What is compliant

- `TaskManager` and `TaskFormatter` are cohesive, free of console or infrastructure dependencies, and well covered by tests.
- Dependencies are one-directional (`Program` → domain/formatter). There are no cycles.
- The project structure is appropriately minimal: no gratuitous layers, interfaces or projects.

## 4. Alternatives and recommendations (proportional)

**R1 (F1, F4, F7). Extract the interaction loop from the entry point.** Add a single class (for example `ConsoleApplication` or `MenuController`) that receives `TaskManager`, `TaskFormatter`, a `TextReader` and a `TextWriter` through its constructor, and exposes `Run()`. Make `Program.cs` only compose and call `Run()`.
- *Trade-off:* one new class, no interfaces and no new project. Using BCL `TextReader`/`TextWriter` gives testability without inventing an `IConsole` abstraction.
- *Alternative considered:* a command-pattern handler per menu option. Rejected as over-engineering for three options.

**R2 (F3). Let the domain report what it stored.** Either make `AddTask` return the stored (trimmed) title, or stop printing the title in the confirmation. Remove the UI's `Trim()` and `?? string.Empty`.
- *Trade-off:* a small signature change on `TaskManager`, with tests updated accordingly.

**R3 (F2). Make the read contract explicit.** Either return a snapshot (`_tasks.ToList()` or `ToArray()`), or keep the view and rename and rewrite the test so it checks actual behaviour (that the returned collection cannot be cast to a mutable `List<string>`, and whether later adds are visible). Decide and document which semantics are intended.

**R4 (F5, optional, later).** If the project grows, add a lightweight architecture test (for example asserting that the domain types do not reference `System.Console`). Do not split into assemblies until a second consumer or real infrastructure justifies it.

**Not recommended now:** repository interfaces, a `TaskItem` entity, or layered projects. The current size and the "avoid unnecessary abstractions" rule (1.5, 5.3) do not justify them. Revisit F6 when persistence or richer task data is introduced.
