---
description: Verify compliance with adopted architecture guidelines
agent: agent
---

# Architecture Compliance Check

Your responsibility is to verify whether the existing
codebase complies with the adopted architecture guidelines.

## Phase 1: Preparation

1. Read .github/instructions/architecture.instructions.md.
2. Examine the actual source code.
3. Identify each verifiable architectural rule.

Do not rely on previous architecture reviews.

## Phase 2: Compliance Verification

For each architectural rule:

1. Identify the relevant source files and methods.
2. Examine the actual implementation.
3. Collect concrete code evidence.
4. Compare the evidence against the rule.
5. Assign one of these results:

- COMPLIANT: Evidence demonstrates compliance.
- NON-COMPLIANT: Evidence demonstrates a violation.
- NOT VERIFIABLE: Insufficient evidence to decide.

Do not infer compliance from the absence of evidence.

Do not justify violations based on project size,
simplicity or implementation convenience.

If a rule allows exceptions or trade-offs,
evaluate them explicitly.

## Phase 3: Output

Produce a compliance matrix containing:

| Rule | Code Evidence | Result | Explanation |
|------|---------------|--------|-------------|

Requirements:

- Include every verifiable rule.
- Reference specific files and methods.
- Explain every NON-COMPLIANT result.
- Explain why any rule is NOT VERIFIABLE.
- Do not omit rules that appear satisfied.

## Constraints

Do not modify source code.
Do not modify architecture guidelines.
Do not propose architectural changes.
Do not provide an overall architecture quality rating.

Report only compliance findings supported by evidence.