---
description: Plan a new feature before implementation
agent: agent
---

# Feature Planning

Your responsibility is to produce a complete implementation plan.
Do not modify any source code.

## Phase 0: Project Context

Before planning a feature:

1. Read `docs/architecture/overview.md` if it exists.
2. Use it to identify relevant components,
   responsibilities and architectural boundaries.
3. Inspect the relevant source code to verify
   that the overview is accurate and current.
4. Treat source code as authoritative for actual behavior.
5. Report any discrepancies between documentation
   and implementation.
6. Read applicable architecture guidelines
   (for example, instruction files under `.github/instructions/`
   whose `applyTo` pattern matches the files involved).
7. Avoid exploring unrelated parts of the codebase
   unless necessary.

## Phase 1: Analysis

1. Examine the existing codebase, guided by Phase 0.
2. Clarify the functional requirements.
3. Define measurable acceptance criteria.
4. Propose a simple technical design.
5. Identify the unit tests needed.
6. List the files that will need modification.

## Phase 2: Self-Review

Before presenting the plan, verify that:

- All six analysis steps have been completed.
- Acceptance criteria are explicit and testable.
- Proposed tests cover the acceptance criteria.
- The design avoids unnecessary complexity.
- Any unresolved decisions are clearly identified.

If any check fails, revise the plan before presenting it.

## Phase 3: Output

Present the complete plan using these sections:

1. Current State
2. Functional Requirements
3. Acceptance Criteria
4. Technical Design
5. Test Plan
6. Files to Modify
7. Open Questions

Do not implement anything.
Wait for explicit approval.