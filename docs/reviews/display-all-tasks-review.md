# Review: Display All Tasks plan

## 1. Issues Found
- **Display is untestable as specified.** The tests say "Display returns/shows numbered list" and "No tasks to display." But `TaskManager` only exposes `AddTask`, `GetAllTasks` and `GetTaskCount`, and `DisplayAllTasks()` appears in Phase 1 but not in Phase 3. Formatting, numbering, the count prefix and the empty message have no home. Numbering and the empty message (AC3, AC4) therefore can't be unit-tested against `TaskManager`. The plan must name where formatting lives, for example a separate formatter that returns a string.
- **Phase 1 and Phase 3 contradict each other.** Phase 1 has `DisplayAllTasks()` on `TaskManager`, while Phase 3 has only getters. Phase 1 also lists `TaskTracker.csproj` as a file to modify, which Phase 3 omits.
- **The plan says it is ready, but it isn't.** Phase 2 marks it "complete", yet the Phase 3 open questions (menu, format, order, framework) are unresolved. Several are already decided in the design: the menu is included, the format is numbered, and the order is insertion order.
- **Validation is unspecified.** `AddTask` "validates", but the plan doesn't say what happens on invalid input. It could throw, return false, or be silent. The current-state description notes that Program.cs validates empty titles, so the plan doesn't say whether that logic moves. There is also no test for it.
- **The claimed "copy" semantics are untested.** `GetAllTasks()` is described as a copy or read-only snapshot, which are different things. No test mutates the returned collection and checks that the internal state is unchanged.

## 2. Missing Requirements
- Behavior for invalid menu input, EOF (null from `ReadLine`), and whitespace-only titles.
- The "Exit" semantics, and whether the existing behavior of adding one task and exiting is preserved. This affects FR4.
- Persistence is out of scope, which should be stated explicitly.
- No test project layout or framework decision. Only a "may need" note is given. The project has no tests, and Program.cs is the only source file. The framework choice is deferred to an open question, but it blocks the test steps.
- No ordered implementation steps and no build/run verification step.

## 3. Design Concerns
- `GetTaskCount()` is redundant if `GetAllTasks()` returns a collection. If you use a read-only view (`IReadOnlyList<string>`), that removes the need for a copy.
- The `TaskManager` name is vague. It covers storage and, per Phase 1, display. The plan mixes the console, the formatter and the repository into one class, which weakens the SOLID claim. Splitting storage from presentation is sufficient and simple.
- Open question 6 (future task properties) suggests a `Task` model, but the plan builds on `string`. Decide this now to avoid rework, or state it's YAGNI.
- The menu loop reading directly from `Console` can't be tested. Either inject `TextReader`/`TextWriter` or drop the integration-test claims.

## 4. Test Coverage Gaps
- The "Integration Tests" bullets are not concrete. There is no harness, no scripted-input approach and no expected output.
- The "Read-only operation" test only checks count after display. `Display` isn't a `TaskManager` method, so it checks nothing meaningful.
- Missing tests: empty and whitespace title rejection, snapshot isolation, count prefix formatting, invalid menu choice, and numbering beyond 9 (alignment).
- "Multiple cycles" and "Order preservation" overlap with "Display non-empty list". AC4 ("distinguishable from prompts") is subjective and has no measurable test.

## 5. Final Verdict: **CHANGES REQUIRED**
Resolve the Phase 1/Phase 3 contradiction, assign display formatting to a testable component, define validation behavior, pick the test framework and project layout, and make the integration test approach concrete. Also remove the unresolved questions that the design already answers.
