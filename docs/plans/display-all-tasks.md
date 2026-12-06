# Feature Plan: Display All Tasks

## Phase 1: Analysis

**1. Examine the existing codebase**
- The application (`Program.cs`) uses a `List<string>` to store tasks in memory
- Currently has one code path: prompts for task title and adds it to the list
- No menu system or other operations exist
- No separate classes for business logic; all logic is in `Program.cs`
- Project targets .NET 10.0 with nullable reference types enabled
- Input validation exists: empty and whitespace-only titles are rejected

**2. Clarify the functional requirements**
- **Primary requirement**: Display all tasks currently stored in the in-memory `List<string>`
- **Menu system**: Replace the single add-and-exit flow with a persistent menu offering Add, Display, and Exit
- **Display format**: Numbered list with task count prefix
- **Validation**: Titles must be non-empty and non-whitespace; invalid input is rejected with a message
- **Scope clarifications**:
  - Tasks are displayed in insertion order (FIFO)
  - Display is read-only; it does not modify the task collection
  - Persistence is out of scope; tasks disappear when the program exits
  - Tasks are currently `string` only; future properties (description, status, due date) would require model refactoring (YAGNI)

**3. Define measurable acceptance criteria**
- **AC1**: When the display operation is invoked, all tasks in the list are shown to the user
- **AC2**: Each task is displayed exactly once, in insertion order
- **AC3**: If the task list is empty, the message "No tasks to display." is shown
- **AC4**: Each task is prefixed with a number (1, 2, 3, ...) and a count header shows total tasks
- **AC5**: The display operation is read-only and does not alter the task collection
- **AC6**: The application remains in a valid state after displaying tasks (can add more, display again, exit)
- **AC7**: Invalid titles (empty or whitespace-only) are rejected with an error message; valid input re-prompts
- **AC8**: Invalid menu choices are rejected with an error message; valid input is accepted or program exits

**4. Propose a simple technical design**
- Create a `TaskManager` class to encapsulate task storage and core operations:
  - `AddTask(string title)` — Validates and adds a task; throws `ArgumentException` if invalid
  - `GetAllTasks()` — Returns an `IReadOnlyList<string>` snapshot of tasks
- Create a minimal `TaskFormatter` class to format tasks for display:
  - `Format(IReadOnlyList<string> tasks)` — Returns formatted string ready for console output
  - Formats empty list as "No tasks to display."
  - Formats non-empty list with count header and numbered items
- Modify `Program.cs` to implement a menu loop:
  - Delegate task operations to `TaskManager`
  - Use `TaskFormatter` to format output
  - Handle invalid menu input and EOF gracefully

**5. Identify the unit tests needed**
- **TaskManager tests**:
  - Valid task is added and can be retrieved
  - Invalid titles (empty, whitespace) throw `ArgumentException`
  - `GetAllTasks()` returns a snapshot; mutating it does not affect internal state
  - Multiple tasks are returned in insertion order
  - Empty task list is handled correctly
- **TaskFormatter tests**:
  - Empty list formats as "No tasks to display."
  - Single task formats with "Tasks (1 total):" header and "1. Task Title"
  - Multiple tasks format with correct count and numbering
  - Task count is accurate (tests alignment for 10+ tasks if needed)
- **Program.cs manual verification** (integration):
  - Menu loop works for Add → Display → Add → Display → Exit sequence
  - Invalid menu input is rejected; valid input is accepted
  - Invalid titles are rejected; valid titles are accepted and shown in display

**6. List the files that will need modification**
- `Program.cs` — Refactor to use `TaskManager`, implement menu loop, use `TaskFormatter`
- `TaskManager.cs` — Create new class for task storage and operations
- `TaskFormatter.cs` — Create new class for display formatting
- `TaskTrackerTests.csproj` — Create new test project file
- `TaskManagerTests.cs` — Create unit tests in test project
- `TaskFormatterTests.cs` — Create unit tests in test project

## Phase 2: Self-Review

Verification checklist:
- ✅ All six analysis steps completed and internally consistent
- ✅ Acceptance criteria are explicit and testable (AC1–AC8)
- ✅ Validation behavior is defined: throw `ArgumentException` for invalid titles
- ✅ Snapshot semantics are tested: mutating `GetAllTasks()` result does not affect internal state
- ✅ Design is minimal: `TaskManager` (storage), `TaskFormatter` (display), `Program.cs` (UI/menu)
- ✅ Test framework is chosen: xUnit for unit tests
- ✅ Menu behavior is defined: reject invalid input, handle EOF gracefully
- ✅ Scope is explicit: in-memory only, no persistence; tasks are strings (YAGNI)

**Result**: Plan is complete, consistent, and ready for implementation.

---

## Phase 3: Implementation Design

### 1. Current State
The TaskTracker application stores tasks in a `List<string>` within `Program.cs`. Currently, the application:
- Prompts the user for a task title
- Validates that the title is not empty or whitespace-only
- Adds the task to the list
- Displays a confirmation message
- Exits

There is no mechanism to view previously added tasks, no menu system, and no business logic layer separating concerns.

### 2. Functional Requirements
- **FR1**: Display all tasks currently stored in the in-memory list
- **FR2**: Provide a menu-driven interface (Add/Display/Exit)
- **FR3**: The display operation must not modify the task collection
- **FR4**: Gracefully handle empty task list, invalid input, and EOF
- **FR5**: Reject invalid titles (empty or whitespace-only)
- **FR6**: Tasks are stored in memory only; persistence is out of scope

### 3. Acceptance Criteria
- **AC1**: When the display operation is invoked, all tasks in the list are shown to the user
- **AC2**: Each task is displayed exactly once, in insertion order (FIFO)
- **AC3**: If the task list is empty, the message "No tasks to display." is displayed
- **AC4**: Each task is prefixed with a number (1, 2, 3, ...) and a count header ("Tasks (N total):") is shown
- **AC5**: The display operation is read-only and does not alter the task collection
- **AC6**: The application remains in a valid state after displaying tasks (can add more, display again, exit)
- **AC7**: Invalid titles (empty or whitespace-only) are rejected with an error message; re-prompt for valid input
- **AC8**: Invalid menu choices are rejected with an error message; re-prompt for valid input

### 4. Technical Design

**Component Structure:**

1. **TaskManager class** (new)
   - Responsibility: Encapsulate task storage and core operations
   - Properties: Private `List<string> _tasks`
   - Methods:
     - `AddTask(string title)` — Validates and adds a task; throws `ArgumentException` if title is null, empty, or whitespace-only
     - `GetAllTasks()` — Returns `IReadOnlyList<string>` snapshot of tasks (independent copy)
   - Design rationale: Separates data layer from presentation; enables unit testing of business logic

2. **TaskFormatter class** (new)
   - Responsibility: Format task collection for console display
   - Methods:
     - `Format(IReadOnlyList<string> tasks)` — Returns formatted string
   - Behavior:
     - Empty list: Returns "No tasks to display."
     - Non-empty list: Returns multi-line string with count header and numbered items
     - Example output:
       ```
       Tasks (2 total):
         1. Buy groceries
         2. Write report
       ```
   - Design rationale: Makes formatting testable, independent of console I/O

3. **Program.cs** (refactored)
   - Create `TaskManager` and `TaskFormatter` instances
   - Implement menu loop:
     - **Add**: Prompt for title, call `manager.AddTask()`, handle `ArgumentException`
     - **Display**: Call `formatter.Format(manager.GetAllTasks())`, write to console
     - **Exit**: Terminate the loop and exit
   - Handle invalid menu input: Reject with message, re-prompt
   - Handle EOF (Ctrl+D/Z): Exit gracefully with message

**Design Principles:**
- **Minimal**: Only three classes; no unnecessary abstractions
- **Testable**: Business logic and formatting are in standalone classes
- **Separation of Concerns**: Data (`TaskManager`) + Presentation (`TaskFormatter`) + UI (`Program.cs`)
- **No External Dependencies**: Uses only .NET Standard Library

### 5. Test Plan

**Unit Tests** (xUnit framework)

**TaskManager Tests:**
| Test Case | Scenario | Expected Behavior |
|-----------|----------|-------------------|
| `AddTask_ValidTitle_Succeeds` | Add "Buy milk" | Task is stored; `GetAllTasks()` includes it |
| `AddTask_EmptyTitle_Throws` | Add "" (empty string) | `ArgumentException` is thrown |
| `AddTask_WhitespaceTitle_Throws` | Add "   " (spaces only) | `ArgumentException` is thrown |
| `AddTask_NullTitle_Throws` | Add `null` | `ArgumentException` is thrown |
| `GetAllTasks_ReturnsOrderedList` | Add "A", "B", "C", then get | Returns list in order: ["A", "B", "C"] |
| `GetAllTasks_ReturnsIndependentCopy` | Add "A"; mutate returned list by adding "B" | Internal list unchanged; new `GetAllTasks()` returns ["A"] only |
| `GetAllTasks_Empty` | Get tasks without adding any | Returns empty list (not null) |
| `AddTask_Multiple_AllPresent` | Add 5 tasks | All 5 tasks appear in `GetAllTasks()` in order |

**TaskFormatter Tests:**
| Test Case | Scenario | Expected Behavior |
|-----------|----------|-------------------|
| `Format_EmptyList_ReturnsEmptyMessage` | Format `IReadOnlyList<string> {}` | Returns "No tasks to display." |
| `Format_SingleTask_FormatsCorrectly` | Format ["Buy milk"] | Returns "Tasks (1 total):\n  1. Buy milk" |
| `Format_MultipleTasks_FormatsCorrectly` | Format ["A", "B", "C"] | Returns "Tasks (3 total):\n  1. A\n  2. B\n  3. C" |
| `Format_ManyTasks_NumberingCorrect` | Format 15 tasks | Numbers are properly aligned (1–15) |
| `Format_SpecialCharacters_Preserved` | Format ["Task: "Special" chars!"] | Special characters are not escaped; displayed as-is |

**Program.cs Integration** (manual verification)
- Menu loop: User can select Add, Display, Exit in sequence
- Error handling: Invalid menu input (e.g., 'd', '0', 'xyz') is rejected and re-prompts
- EOF handling: Ctrl+D (Unix) or Ctrl+Z (Windows) exits gracefully
- End-to-end flow: Add → Display → Add → Display → Exit works without crashes

### 6. Files to Modify

| File | Type | Purpose |
|------|------|---------|
| `Program.cs` | Modify | Refactor to use `TaskManager` and `TaskFormatter`; implement menu loop |
| `TaskManager.cs` | Create | Encapsulates task storage and operations |
| `TaskFormatter.cs` | Create | Formats task list for console display |
| `TaskTrackerTests.csproj` | Create | Test project file (xUnit + MSTest.TestAdapter) |
| `TaskManagerTests.cs` | Create | Unit tests for `TaskManager` class |
| `TaskFormatterTests.cs` | Create | Unit tests for `TaskFormatter` class |

### 7. Implementation Notes

**Validation Behavior:**
- `AddTask(string title)` throws `ArgumentException` if:
  - `title == null`
  - `title` is empty string (`""`)
  - `title` is whitespace-only (e.g., `"   "`)
- Caller is responsible for catching and displaying the error message

**Snapshot Semantics:**
- `GetAllTasks()` returns a new `List<string>` containing copies of task references
- Modifying the returned list does not affect internal `_tasks` collection
- Example:
  ```csharp
  var tasks = manager.GetAllTasks();
  tasks.Add("New task");  // Does not affect manager's internal list
  var refreshed = manager.GetAllTasks();  // Still 2 items, not 3
  ```

**Menu Loop Behavior:**
- Display menu: "1) Add  2) Display  3) Exit"
- Accept input: Valid choices are '1', '2', '3' (case-sensitive)
- Reject invalid input: "Invalid choice. Please enter 1, 2, or 3."
- EOF handling: When `ReadLine()` returns `null` (Ctrl+D/Z), exit with "Goodbye."

**Future Extensibility (Out of Scope):**
- Tasks are currently `string` only; task properties (description, status, due date) would require creating a `Task` model class and refactoring `TaskManager`
- Persistence would require a repository pattern; current in-memory design is intentional
