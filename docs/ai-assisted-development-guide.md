# AI-Assisted Development: Standard Workflow

**Team pilot guide | GitHub Copilot in VS Code | Version 0.2**

## 1. What this guide is for

A practical, supervised workflow for implementing software changes with AI. It uses repository instructions, reusable prompts, specialist agents, and persistent Markdown artifacts. It is **not** an automated multi-agent pipeline: developers select the next step, inspect outputs, approve plans, and verify results.

**Standard path:** Set up project context (once) → Plan → Review plan → Approve → Implement → Verify → Review code → Commit.

Start with the smallest appropriate process. Architecture checks are **conditional**, not a mandatory step for every feature (see Section 4).

## 2. Toolkit map

| Component | File | Purpose |
|---|---|---|
| General instructions | `.github/copilot-instructions.md` | Project-specific conventions and collaboration boundaries. Customize for each repository. |
| Architecture instructions | `.github/instructions/architecture.instructions.md` | Reusable design principles applied to relevant work. |
| Planning prompt | `.github/prompts/plan-feature.prompt.md` | `/plan-feature`: gather context, plan and self-check. |
| Implementation prompt | `.github/prompts/implement-feature.prompt.md` | `/implement-feature`: implement, build, test and report evidence. |
| Architecture compliance prompt | `.github/prompts/check-architecture.prompt.md` | `/check-architecture`: check individual rules against code evidence. |
| Plan Reviewer agent | `.github/agents/plan-reviewer.agent.md` | Independent review of a proposed plan. |
| Architecture Reviewer agent | `.github/agents/architecture-reviewer.agent.md` | Architectural assessment, design trade-offs and refactoring recommendations. |

**Instructions** provide ongoing context; **prompt files** define reusable tasks invoked with `/`; **custom agents** configure specialist roles, instructions and tool access. The same model can power all three. A prompt file does not automatically execute a second agent.

### Documents created under `docs/`

| File | Purpose | When updated |
|---|---|---|
| `docs/architecture/overview.md` | Concise map of current components, responsibilities, boundaries, state ownership and important decisions. | Initially, and when implementation changes documented facts. |
| `docs/plans/<change>.md` | Scope, requirements, acceptance criteria, technical design, test plan, files and decisions. | During planning and approved revisions; preserve as an agreed baseline during implementation. |
| `docs/reviews/<change>-review.md` | Plan review, issues and verdict. | After independent plan review. |
| `docs/reviews/architecture-review-<topic>.md` | Architectural findings and trade-offs. | Only when architecture review is warranted. |
| `docs/reviews/architecture-compliance-<topic>.md` | Rule-by-rule compliance matrix and evidence. | Only when explicit compliance checking is warranted. |

**Authority:** Source code defines actual behavior. Documentation explains intent and directs exploration, but must be checked against relevant code. Build/test outputs establish what was executed. Past plans and reviews are historical artifacts, not automatically current.

## 3. How To: start using the framework

These are the steps a developer follows when joining a repository. All prompts below are ready to copy; replace `[PLACEHOLDERS]` and adjust paths as needed.

### 0. Prepare the repository (once)

1. Open the repository root in VS Code with GitHub Copilot Chat.
2. Add the toolkit's `.github/` files to the repository.
3. Customize `.github/copilot-instructions.md` for the project; do not copy another project's purpose or technology assumptions unchanged.
4. Check whether `docs/architecture/overview.md` already exists and is current. If absent, generate it using the following prompt in a **new chat, default agent, Interactive**:

```text
Analyze the current repository and create:
docs/architecture/overview.md

Summarize the actual system purpose, main components,
responsibilities, dependency direction, application lifecycle,
state ownership and important decisions visible in the code.
Distinguish directly observed facts from inferred intent.
Reference relevant source files.
Keep it concise; do not reproduce source code or propose redesigns.
Do not modify application code or other files.
```

5. **Human checkpoint:** Verify the overview against the code. Correct errors before treating it as planning context. Optionally document consequential architectural decisions in separate ADRs; these are not required to start.
6. Commit the reviewed setup and overview. For an existing codebase, do not wait for a complete architectural rewrite before beginning.

### 1. Plan the first feature

**VS Code:** New chat → default agent → **Interactive** → `/plan-feature`.

```text
/plan-feature

Plan [FEATURE_NAME].
Requirements:
- [REQUIREMENT_1]
- [REQUIREMENT_2]
- Preserve existing behavior unless explicitly changed.

Use docs/architecture/overview.md for orientation,
verify relevant details against source code, and follow
.github/instructions/architecture.instructions.md.
Include acceptance criteria, design, tests, files to change,
and open questions.
Save to docs/plans/[change-slug].md.
Do not implement code.
```

**Output:** `docs/plans/<change>.md`. **Check:** Are acceptance criteria measurable, design choices justified and open questions resolved before implementation? Do not confuse a proposed plan with approval.

### 2. Review the plan independently

**VS Code:** New chat → select **Plan Reviewer** custom agent → Interactive.

```text
Review docs/plans/[change-slug].md.
Use docs/architecture/overview.md and
.github/instructions/architecture.instructions.md.
Check relevant claims against the actual code.
Identify requirements gaps, inconsistent design decisions,
test coverage gaps and unnecessary complexity.
Distinguish defects from preferences.
Save findings to docs/reviews/[change-slug]-review.md.
Do not change the plan or application code.
```

**Output:** review report and verdict. **Check:** Do not accept every recommendation automatically. The reviewer can be wrong, even when the report sounds confident.

### 3. Revise, decide, approve

**VS Code:** Default agent → Interactive.

```text
Revise docs/plans/[change-slug].md using
findings in docs/reviews/[change-slug]-review.md.
For each finding, briefly accept or reject it with reasons.
Resolve genuine defects and test gaps while keeping the
solution proportionate to the requirements.
Update only the plan. Do not implement code.
```

**Human checkpoint:** Read the revised plan, resolve consequential choices, and explicitly approve. Repeat review only if significant new design changes were introduced. The approved plan becomes the implementation baseline.

### 4. Decide whether architecture verification is needed

**Do this after planning and before approval/implementation when the change may affect boundaries or ownership.** It can also be used after implementation if the actual code departs from the approved design. **Skip it for routine, localized changes with no architectural impact.**

| Trigger / question | Use | Expected result |
|---|---|---|
| New module or service; moving responsibilities; changed state ownership; introducing persistence or external integrations; large refactor; disputed design | **Architecture Reviewer agent** | Qualitative assessment, alternatives, trade-offs, suggested refactoring path. |
| Need to verify conformance to explicit architecture rules (e.g. entry-point constraints, dependency direction) or audit a suspected violation | **`/check-architecture` prompt** with default agent | Rule → code evidence → compliant / non-compliant / not verifiable matrix. |
| Significant redesign **and** explicit compliance requirements, or an architecture review with disputed claims | **Both, in sequence**: Reviewer first, then independent compliance check | Design assessment plus auditable rule-by-rule verification. |
| Small change contained within established components and dependencies | **Neither** | Continue the standard feature workflow. |

**Architecture Reviewer prompt (when triggered):**

```text
Review the architecture affected by [CHANGE_OR_COMPONENT].
Read docs/architecture/overview.md and the applicable
architecture instructions. Inspect the relevant source code.
Assess responsibilities, cohesion, dependency direction,
state ownership, testability and alternatives with evidence.
Separate actual defects from preferences and explain trade-offs.
Save to docs/reviews/architecture-review-[topic].md.
Do not modify code.
```

**Compliance prompt (when triggered):**

```text
/check-architecture

Check the relevant code against every applicable rule in
.github/instructions/architecture.instructions.md.
For each rule give source evidence and COMPLIANT,
NON-COMPLIANT or NOT VERIFIABLE, with a short explanation.
Do not rely on previous reviews or modify files.
```

If both are used, **run the compliance check in a fresh chat**, without steering it toward the earlier verdict. Architecture checks inform human decisions; they do not automatically block or approve a change. If findings require a new design, revise and reapprove the plan before implementation.

### 5. Implement the approved plan

**VS Code:** New chat → default agent → Interactive → `/implement-feature`.

```text
/implement-feature

Implement the approved plan in docs/plans/[change-slug].md.
Work incrementally and preserve agreed behavior.
Build and run tests; report actual commands, results,
warnings and any unverified acceptance criteria.
Update docs/architecture/overview.md if documented facts change.
Do not alter the approved plan or create a Git commit.
```

**Output:** code, tests, updated overview if needed, and verification report. **Check:** Inspect the actual changes, especially design deviations and new files. Do not infer test execution from an agent's assertion alone.

### 6. Verify independently

Run the project's build and test commands yourself. Generic checklist:

```bash
# Replace these with your project's build and test commands
<build-command>
<test-command>
git diff --check
git status
```

Verify warnings, failures, skipped tests and uncovered acceptance criteria. Manual verification must be identified as performed or outstanding, never silently assumed. A passing test suite is necessary evidence, not proof of architectural quality.

### 7. Review the actual diff and fix confirmed defects

**VS Code:** New chat → default agent → Interactive.

```text
Review all uncommitted changes, including untracked source
files, against docs/plans/[change-slug].md and
.github/instructions/architecture.instructions.md.
Focus on correctness, cohesion, dependencies, test quality,
regressions and unnecessary complexity.
Cite code evidence; distinguish defects from preferences.
Do not modify files or commit.
```

For confirmed defects, request a small targeted correction, strengthen tests, rerun verification and inspect the diff again. Optional style preferences do not automatically require rework. If an architectural deviation is substantial, return to Step 4.

### 8. Commit the reviewed result

```bash
git status
git diff --check
git add <reviewed-files>
git commit -m "Implement [change] with tests"
```

Stage deliberately. Exclude generated build artifacts and secrets. Include the relevant plan, review and documentation updates. Do not allow the agent to commit without an explicit request.

### 9. Start the next feature

Use the **current** `docs/architecture/overview.md` as initial context and repeat Steps 1–8. The agent should inspect only relevant source files to validate it. **Do not regenerate the overview or reread the entire repository by default.** Update the overview after material changes and correct any drift discovered during planning.

## 4. Architecture decision guide: short version

**When:** At project onboarding if existing architecture is unclear or contested; during planning when a change crosses boundaries; after implementation if the diff reveals unplanned architectural change. Not a routine gate for every small feature.

**Which mechanism:**

- **Architecture Reviewer** answers: *Is this design coherent, what are the trade-offs, and how should it evolve?*
- **Architecture Compliance Check** answers: *Does the implementation satisfy each explicit rule, and what code proves it?*
- **Both** are justified only for higher-risk changes where both design judgment and rule conformance matter.

Do not treat “no violations” as a guarantee. A compliance matrix can still contain incorrect evidence or classifications; inspect disputed rows manually.

## 5. Operating rules and known limits

1. **Human approval is real:** A plan is not approved because the agent says “ready.”
2. **Documentation is a map, not the code:** Review relevant implementation before relying on an overview.
3. **Different models, different results:** Use a capable model for high-stakes design and review; use lower-cost models for bounded, verifiable work. Compare quality and credit use rather than assuming one model is universally best.
4. **Independent review matters:** Use a new chat and a separate reviewer role; self-review alone may miss defects.
5. **Tests can be misleading:** A test can pass without asserting the intended behavior. Inspect critical assertions and user-visible error handling.
6. **Keep it proportionate:** Avoid creating interfaces, assemblies, documents or review loops without a concrete benefit.
7. **This is a pilot:** Validate with real work, measure friction, duration and model usage, and simplify what adds little value.

---

**Quick reference:** New repository → configure instructions and create/review `overview.md` → `/plan-feature` → Plan Reviewer → human approval → **architecture check only if triggered** → `/implement-feature` → independent tests → diff review → commit.
