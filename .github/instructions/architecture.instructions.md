---
description: Shared software architecture and design guidelines
applyTo: "**/*"
---

# Software Architecture Guidelines

## 1. General Principles

- Favor high cohesion and low coupling.
- Follow SOLID principles where applicable.
- Prefer simple, explicit and maintainable designs.
- Separate responsibilities according to their reasons for change.
- Avoid unnecessary abstractions and premature optimization.
- Design for testability.

## 2. Application Entry Points

Application entry points should be limited to:

- Application composition and initialization.
- Starting the application.
- Managing application termination.

Delegate application workflows, user interaction
and business operations to dedicated components.

## 3. Separation of Responsibilities

Distinguish between:

- Application lifecycle management.
- Individual interaction processing.
- Application use cases.
- Domain business rules.
- Infrastructure and presentation concerns.

Methods should have cohesive responsibilities.

Separate control-flow mechanisms from the operations
they execute when this improves clarity and testability.

Avoid mixing unrelated responsibilities merely because
they belong to the same architectural layer.

## 4. Dependency Direction

Follow Clean and Hexagonal Architecture principles:

- Domain logic must not depend on presentation or infrastructure.
- Application use cases must not depend on concrete UI technologies.
- Infrastructure dependencies should point toward the application core.
- Use dependency inversion where it establishes meaningful boundaries.

Architectural boundaries should be explicit and verifiable.

## 5. Modularity

Organize components according to their responsibilities
and architectural boundaries.

Evaluate whether separate assemblies or packages improve
dependency enforcement and maintainability.

Do not introduce separate projects solely to represent
architectural layers.

Every proposed boundary must have a clear purpose.

## 6. Code Design

- Keep methods focused and cohesive.
- Separate orchestration from individual operations.
- Prefer explicit control flow.
- Minimize hidden state and side effects.
- Avoid mixing abstraction levels within the same method.
- Favor meaningful names that communicate intent.

## 7. Architecture Evaluation

When evaluating or modifying software:

- Examine actual code behavior and dependencies.
- Verify compliance with these guidelines.
- Identify concrete violations and their consequences.
- Distinguish architectural defects from design preferences.
- Consider alternative designs and their trade-offs.
- Recommend improvements proportional to the problem.

Do not assume that an implementation is well-designed
simply because it works or passes its tests.