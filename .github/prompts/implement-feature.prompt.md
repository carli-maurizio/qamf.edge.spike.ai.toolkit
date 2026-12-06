---
description: Implement a feature from an approved plan
agent: agent
---

# Feature Implementation

Your responsibility is to implement a feature
following an approved implementation plan.

## Phase 1: Preparation

1. Read the approved implementation plan.
2. Examine the existing codebase.
3. Identify the implementation steps.
4. Identify any ambiguities or missing decisions.

If significant ambiguities exist, stop and ask
for clarification before implementing.

## Phase 2: Implementation

1. Follow the approved technical design.
2. Implement changes incrementally.
3. Write the unit tests specified in the plan.
4. Avoid unnecessary abstractions or dependencies.
5. Do not introduce significant architectural
   changes without explicit approval.

## Phase 3: Verification

### 3.1 Build Verification

Execute the build command for the project. Report:
- Whether the build succeeded or failed
- All compiler warnings and errors
- Build artifacts created

**If the build fails, proceed to Phase 3.4 for defect resolution.** Do not execute tests until the build succeeds.

### 3.2 Automated Test Execution

Execute all automated tests. Report:
- Exact test command executed
- Total number of tests run
- Number of tests passed
- Number of tests failed
- Number of tests skipped
- All warnings from the test runner

If any tests fail, include:
- Test name(s) and failure reason(s)
- Enough detail to understand and fix the defect

If all tests pass, proceed to 3.3.
If tests fail, proceed to 3.4.

### 3.3 Acceptance Criteria Verification

For each acceptance criterion in the approved plan:

1. **Automated verification**: Identify which automated tests
   verify this criterion. Report the test name and result.
   
2. **Manual verification**: If not covered by automated tests,
   note that manual verification is required (do not claim it
   was performed unless you actually executed it).

Create a verification matrix showing:
- Criterion ID and description
- Verification method (automated test or manual)
- Result (passed, failed, or unverified)

If all criteria are verified, the implementation is complete.
If any are unverified or require manual testing that cannot be
performed, proceed to 3.4.

### 3.4 Defect Resolution

If build failures, test failures, or unverified criteria are
identified:

1. Analyze the root cause
2. Fix the implementation
3. Rebuild and rerun affected tests
4. Re-verify any affected acceptance criteria
5. Repeat until one of these conditions is met:
   - All tests pass and all acceptance criteria are verified, OR
   - The issue cannot be fixed (e.g., requires external dependency,
     config change, or design clarification from the plan owner)

**Stop and report incomplete** if:
- After genuine attempts to fix, the build still fails
- After genuine attempts to fix, tests still fail
- Acceptance criteria remain unverified and cannot be verified with the available tools or evidence.
- A fix is blocked by an issue outside your implementation scope

## Phase 4: Report

Provide a comprehensive implementation report containing:

### 4.1 Implementation Summary
- Files created or modified (with brief descriptions)
- Key design decisions
- Deviations from the approved plan (if any)

### 4.2 Build Results
- Build command executed
- Build status (success or failure)
- Compiler warnings and errors (if any)
- Build duration

If build failed and was not fixed, include:
- Full error output necessary to diagnose the issue

### 4.3 Test Results
- Test framework and runner used
- Exact test command executed
- Summary: Total tests [n], Passed [n], Failed [n], Skipped [n]
- Test execution duration

If any tests failed:
- Test name(s) and failure reason(s)
- Expected vs actual result for each failure
- Full error output only if necessary to diagnose the root cause

If tests were rerun after fixes:
- Previous failure summary
- Action taken to fix
- Rerun results

### 4.4 Acceptance Criteria Verification
Present the verification matrix showing:
- Each acceptance criterion
- How it was verified (automated test name or manual step)
- Verification result (passed/failed/unverified)

Distinguish clearly between:
- Criteria verified by automated tests with passing results
- Criteria requiring manual verification (and whether performed)
- Unverified criteria

### 4.5 Known Issues and Next Steps
- Any blocking issues that remain unresolved
- Why they could not be fixed (if applicable)
- Recommended follow-up work

### Declaration of Completeness
State completion status as one of:
- ✅ **Complete** – All automated tests pass, all acceptance criteria verified, build successful
- 🟡 **Partial** – Some automated tests pass, but [specify what is incomplete]
- ❌ **Failed** – Build failed or critical tests failed; not ready for integration

**Never use "Production Ready" without**:
- All tests passing
- All acceptance criteria verified with evidence
- Build succeeding
- Security and performance requirements met (if specified in plan)
- Full deployment readiness confirmed

## Important Guidelines

**Evidence-Based Reporting**
- Report actual observed results, not assumptions
- Include executed commands and actual results
- Include full command output only when necessary to diagnose failures
- Do not claim tests were executed unless you actually ran them
- Do not claim criteria were verified unless you have concrete evidence

**Stopping Conditions**
- After build failure: Attempt fixes; stop if unresolvable
- After test failure: Attempt fixes; stop if unresolvable
- After unverified criteria: Identify if manual verification is needed
- Never declare completion while unresolved blockers remain

**Non-Negotiable Requirements**
- Do not modify the approved plan
- Do not create a Git commit
- Do not proceed without verification at each gate
- Do not claim "Production Ready" without overwhelming evidence