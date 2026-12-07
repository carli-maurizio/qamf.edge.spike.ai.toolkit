# Review: Complete Task plan

Reviewed: [docs/plans/complete-task.md](../plans/complete-task.md)
Context: [architecture overview](../architecture/overview.md), [architecture guidelines](../../.github/instructions/architecture.instructions.md)
Verified against: `ConsoleApplication.cs`, `TaskManager.cs`, `TaskFormatter.cs`, `Program.cs`, and the three test classes.

Overall, the plan is sound and proportionate. Its claims about the current state are accurate. `TaskManager` stores `List<string>` and returns `ToArray()`. `TaskFormatter` takes `IReadOnlyList<string>`. `ConsoleApplication` has `case "1"`, `"2"` and `"3"`. `Program.cs` is composition only. The defects below are specific and fixable. None calls the design into question.

Items are labelled **Defect** (the plan is wrong, ambiguous or incomplete in a way that will cause a problem) or **Preference** (a reasonable alternative; the author may decline).

## 1. Issues Found

1. **Defect: the error message for out-of-range input is unspecified, and the default .NET message is poor.**
   - Section 3.2 and AC6 say `CompleteTask` throws `ArgumentOutOfRangeException`, and the console prints `Error: <message>`. The plan never defines the message text.
   - If the exception is built with `paramName` and `actualValue`, `Message` contains `(Parameter 'taskNumber')` and a second line, `Actual value was 5.`.
   - The existing title error already carries a `(Parameter 'title')` suffix. `Run_EmptyTitle_…` only passes because it uses `Assert.Contains`.
   - Why it matters: AC6 says "shows an error", so it is not measurable. The user would see a multi-line, framework-flavoured message.
   - The plan should state the exact message, for example "Task number must be between 1 and N.", and the test should assert it.

2. **Defect: the existing `ConsoleApplicationTests` that will break are under-identified.**
   - Section 10 (Risks) only lists the manager and formatter tests as breaking. Section 7 says only "update menu/invalid-choice expectations".
   - `Run_AddThenDisplay_ShowsConfirmationAndTask` asserts `Contains("1. Buy milk")`. It will fail once the line becomes `1. [ ] Buy milk`.
   - `Run_EndOfInputAtMenu_WritesGoodbyeOnce` does an exact match against the `Menu` constant. `Run_InvalidChoice_…` matches the old message.
   - Why it matters: step 1 says "no behavior change except the marker format… Run tests", so the step-1 test run will fail in a test file that the plan did not schedule for migration at that point.
   - Step 3 is the only step that mentions console tests. The menu text and invalid-choice message change in step 3, but the marker change that breaks `1. Buy milk` lands in step 1. Add the console-test migration to step 1.

3. **Defect: the "no tasks" check in the Complete flow is underspecified and risks duplicating presentation text.**
   - Flow step 1 says "print 'No tasks to display.'". The only place that string exists today is `TaskFormatter.Format`.
   - The plan does not say how the console layer detects the empty case. It could check `GetAllTasks().Count == 0`, or format and compare, or hard-code the literal.
   - Why it matters: hard-coding the literal duplicates a presentation string in a second component, and the two copies can drift.
   - The plan should say that the flow takes one snapshot, and on `Count == 0` writes the formatter's output. It should also say that the non-empty path reuses the existing `DisplayTasks()` rather than formatting a second time.

4. **Defect: input parsing rules are not defined.**
   - "Non-numeric input" is not specified for several cases: surrounding whitespace, a leading `+`, an empty line, and overflow.
   - `int.TryParse(string)` with default settings is culture-sensitive and accepts leading and trailing whitespace and a sign. `"+2"` and `" 2 "` would select task 2.
   - Why it matters: AC7 is not testable at the edges. The plan should pick one rule, for example `int.TryParse` with `NumberStyles.None` and `InvariantCulture`, or accept the defaults explicitly. It should list empty-line and overflow as error cases.

5. **Defect: AC7 is ambiguous on end of input.**
   - It says "the application stays running (or exits cleanly on EOF at the next menu read)". It is not clear whether the application must print the error, then the menu, then Goodbye, or something else.
   - Flow step 4 lumps EOF together with non-numeric input, which does produce the error. This matches how EOF at the title prompt is already handled, so the behavior is fine.
   - But the "or" makes the criterion a non-assertion. State the expected exact output sequence.

6. **Defect: required documentation update is not planned.**
   - [overview.md](../architecture/overview.md) states "Not present: … task completion/removal", describes menu text `1) Add  2) Display  3) Exit`, says the formatter consumes `IReadOnlyList<string>`, and says `_tasks` is `List<string>`. All of this becomes false after the change.
   - The plan's Files to Change table omits it, and Implementation Steps has no doc step.
   - Why it matters: the overview is used as Phase 0 input by the planning prompt, so a stale overview misleads the next feature.

7. **Minor defect: plan structure deviates from the project's planning template.**
   - [plan-feature.prompt.md](../../.github/prompts/plan-feature.prompt.md) requires sections Current State, Functional Requirements, Acceptance Criteria, Technical Design, Test Plan, Files to Modify, Open Questions.
   - The plan has no Open Questions section. Items 4 and 5 below show that real open decisions exist (parsing rules, messages, menu order).
   - The plan also does not report that it verified the overview against source, which Phase 0 requires. The overview was in fact accurate on all points I checked.

## 2. Missing Requirements

- **Message text for every new user-facing string** is only partly specified. Out-of-range has none (see 1.1). Already-completed has one ("Task is already completed."). "Task completed: <title>" and "Enter task number to complete: " are given. The unspecified one is the only one that matters.
- **Behavior when all tasks are already completed.** Option 4 lists the tasks and prompts, and the user can only get an error. This is acceptable, but it should be a stated decision (accept, or short-circuit with a message) rather than silent.
- **Doc update** (see 1.6).
- **Input parsing rules** (see 1.4).

## 3. Design Concerns

1. **Preference: `CompleteTask(int taskNumber)` pushes a presentation concept into the domain API.**
   - "Task number" is the 1-based display position. The plan accepts this and documents the position-stability risk (sections 9 and 10), which is the honest treatment. With no IDs and no removal, this is the simplest option and I consider it acceptable.
   - The alternative is a 0-based index in `TaskManager` with the +1/−1 conversion in `ConsoleApplication`. That would keep the 1-based numbering a presentation concern. It moves the off-by-one risk to the UI layer, where it is less covered by unit tests. Either choice is defensible. The plan should record that it is a deliberate coupling, which it mostly does.

2. **Preference: exceptions for expected user errors.**
   - Out-of-range and already-completed are routine user mistakes, not exceptional conditions.
   - Throwing is consistent with the existing `AddTask` validation pattern, and the architecture overview lists "validation in the domain, error presentation in the UI" as an intentional decision. Consistency wins here, and I do not recommend changing it.

3. **Defect (low severity): catching `InvalidOperationException` in the console layer is broad.**
   - `InvalidOperationException` is thrown by many BCL operations, for example collection mutation during enumeration. A catch that prints `Error: <message>` could mask an unrelated bug as a user error.
   - Section 3.2 already isolates the condition by throwing it from one place. A dedicated exception type would be heavier than this app warrants. A reasonable middle path: keep the exceptions, and note in the plan that the try block should wrap only the `CompleteTask` call. That is what flow step 5 and 6 imply, so confirm it explicitly.

4. **Preference: menu order puts Exit second to last (`1) Add  2) Display  3) Exit  4) Complete`).**
   - The plan gives a clear reason: existing tests and users keep `3` = Exit. That is a valid trade-off. It is worth being aware that the next feature will extend the same awkward ordering.

5. **No defect: `TaskItem` as an immutable record.**
   - It is a minimal, well-argued model change. The alternatives are rightly rejected, and no interface or repository is added.
   - One note: the positional record has a public constructor, so any caller can build an untrimmed or empty-title item. The manager is the only producer in practice. The plan could mention that the invariants are enforced by `TaskManager`, not by the type. This is not worth extra machinery.

6. **No defect: architecture compliance claims hold.**
   - Dependency direction in the plan is correct. `TaskFormatter` and `TaskManager` both depend on `TaskItem`, a domain type, and neither depends on console or each other. The overview's statement that the two share only a BCL type stops being true, which feeds into item 1.6.
   - `Program.cs` stays untouched, and the interaction code goes in a private method matching `AddTask()` / `DisplayTasks()`. No new assembly is introduced.

## 4. Test Coverage Gaps

Mapping of acceptance criteria to planned tests:

| AC | Covered by | Gap |
|----|-----------|-----|
| AC1 | Console happy-path test | No assertion that the list is shown before the prompt, or that the prompt text appears |
| AC2 | Manager + console tests | None |
| AC3 | `KeepsTaskInListAndOrder` | None |
| AC4 | Formatter tests + console Display | None |
| AC5 | `DoesNotAffectOtherTasks` | None |
| AC6 | Manager theory + console test | Message not asserted (see 1.1); only "out-of-range", not zero/negative at the console |
| AC7 | Console non-numeric test | **No EOF-at-prompt test**, no empty-line, whitespace, or overflow case |
| AC8 | Manager + console tests | None |
| AC9 | Console test | None |
| AC10 | Adapted existing tests | Console-test migration is not scheduled (see 1.2) |

Additional gaps:

- **No boundary tests for valid numbers 1 and Count.** The plan tests 0, -1 and Count+1 as invalid, but not the two valid edges. An off-by-one in the 1-based to 0-based conversion, which is the main implementation risk, is most likely to show up there. Complete the first and last task of a multi-task list.
- **Snapshot isolation after completion is claimed but not tested.** Section 3.1 says snapshots can never mutate manager state. The plan only says `GetAllTasks_ReturnsIndependentCopy` "still holds", and that test covers `AddTask`. Add one: take a snapshot, complete a task, and assert that the earlier snapshot still shows it pending.
- **State unchanged after a failed `CompleteTask`.** The plan says this for the out-of-range theory and the already-completed test ("state unchanged"). For the console tests it only says "prints an error". Assert via a subsequent Display that no `[x]` appears.
- **Formatter line-ending note.** The existing `TaskFormatterTests` build expected strings with `"\n"`, while `TaskFormatter` joins with `Environment.NewLine`. This passes on Linux only. This is a pre-existing issue and not caused by the plan. It matters because the plan's migrated and new formatter assertions will inherit it if written the same way. Use `Environment.NewLine` in new assertions.
- **Integration tests:** not needed beyond the existing scripted `StringReader`/`StringWriter` approach, which is end-to-end through the application. The plan's manual run is a reasonable final check.

## 5. Unnecessary Complexity

None found. One record, one manager method, one formatter change and one private console method is proportionate. No interfaces, packages or projects are added, and the "rejected alternatives" list shows the author considered simpler-looking options and rejected them for sound reasons.

## 6. Final Verdict: **CHANGES REQUIRED**

The design is approved in principle. The required changes are all small plan edits:

1. Specify the out-of-range message and assert it (1.1).
2. Move console-test migration (including `Contains("1. Buy milk")`, the `Menu` constant and the invalid-choice text) into step 1, and add it to the risks (1.2).
3. Specify how the empty-list case is detected and reuse the formatter and `DisplayTasks()` (1.3).
4. Define the parsing rules and the EOF/empty-line cases, and make AC7 unambiguous (1.4, 1.5).
5. Add a step to update `docs/architecture/overview.md` (1.6).
6. Add tests for valid boundaries (1 and Count), snapshot isolation after completion, EOF at the complete prompt, and the AC1 prompt/list assertion (section 4).
7. Add an Open Questions section, even if it only records the decisions above (1.7).
