---
name: game-feature-doc-writer
description: Use for game feature design documents, Fxxx feature specs, gameplay system specs, acceptance criteria, authority risk review, affected layers, and implementation handoff. Converts vague gameplay ideas, system requirements, UI/interaction needs, multiplayer/network requirements, or task notes into docs-driven game development feature specs; reviews and improves existing feature docs; writes verifiable acceptance criteria; checks Core/domain, host/server authority, network/replication, engine, UI, and presentation boundaries; and prepares implementation handoff prompts without taking over project-wide task execution.
---

# Game Feature Doc Writer

## Purpose

Create, complete, review, and hand off game feature design documents. This skill is focused on feature docs only: what the feature is, why it exists, how players experience it, which layers it affects, who has authority, how it is accepted, and what implementation prompt should be used next.

Always treat the current project's docs as the source of truth. Templates and examples in this skill are reusable method guides, not project facts, gameplay rules, values, APIs, paths, engines, or milestone status.

## Quick Start

1. Read the current project's docs index, usually `docs/README.md`.
2. Read the feature design entry, usually `docs/06_FEATURE_DESIGN.md`, plus the specific feature doc or template involved.
3. If gameplay facts are needed, read the project's game design authority source instead of guessing.
4. Create, patch, review, or hand off the feature doc using the smallest relevant references below.
5. If information is incomplete, still produce a Draft with assumptions and Open Questions.

## Inputs This Skill Expects

- A vague gameplay idea or system request.
- A UI, HUD, menu, interaction, networking, persistence, AI, economy, tooling, audio, or visual feedback requirement.
- A path to an existing `docs/features/Fxxx-*.md`.
- A request to improve acceptance criteria, authority risk, affected layers, or layer boundaries.
- A request to generate an implementation handoff prompt from a feature doc.

## Outputs This Skill Can Produce

- A new `docs/features/Fxxx-kebab-case-title.md` feature design draft.
- A patch for an existing feature doc that preserves useful current content.
- A review with readiness conclusion and suggested patch.
- Verifiable Given / When / Then acceptance criteria.
- Layer boundary and authority risk analysis.
- A Codex/Cursor implementation handoff prompt split into verifiable slices.

## How To Choose Source Docs

- Start with `docs/README.md` or the nearest docs map.
- Use the feature entry, commonly `docs/06_FEATURE_DESIGN.md`, to learn status values, metadata, index tooling, and generated-file rules.
- Use `docs/features/README.md` and `docs/features/TEMPLATE-feature-design.md` for local format.
- Use the current feature doc for edits or review.
- Use the gameplay/rules source only for feature facts, not task timing.
- Use task/backlog docs only to resolve priority, sequencing, or implementation handoff context.

## New Feature Doc Workflow

1. Inspect `docs/features/` for existing `Fxxx` IDs and choose the next unused ID unless the user supplied one.
2. Use `Fxxx-kebab-case-title.md`; keep the title specific.
3. Include metadata expected by the current project, then Goal, Non-goals, Player/User Flow, Rules and Behaviors, Layer Boundaries, Data/Config, UI/UX, Network/Sync, Edge Cases, Acceptance Criteria, Test Plan, Implementation Notes, Open Questions, and Handoff.
4. If the idea is vague, set status to Draft/Idea according to local convention and write assumptions plainly.
5. Do not copy full game-design rules into the feature doc. Link or cite the authority source.
6. If the project has feature index tooling, run or report the relevant command; do not hand-edit generated JSON/HTML.

For the full standard and template, read `references/feature-doc-standard.md` and `references/feature-doc-template.md`.

## Existing Feature Doc Review Workflow

1. Read the target feature doc and the local feature template/index rules.
2. Compare the doc against required sections, metadata, affected layers, authority risk, acceptance criteria, and test plan.
3. Lead with findings: missing sections, ambiguous rules, authority risks, boundary problems, weak acceptance criteria, test gaps, scope creep, and suggested patch.
4. Conclude with one of: Ready for implementation, Needs clarification, Needs architecture review, or Too broad, split required.

Use `references/feature-review-checklist.md`.

## Authority And Layer Boundary Workflow

Classify affected layers using project terms, while mapping to this generic model:

- Core / Domain / Rules
- Authority Runtime / Server / Host
- Network / Replication / Adapter
- Engine Integration
- Presentation / View / Animation / Audio
- UI / HUD / Menu
- Tools / Debug / Editor
- Persistence / Save / Config
- Tests

High-risk features must say which layer decides outcomes, what clients/users may request, and which layers are forbidden from deciding results. Unity/NGO example only: Client can request, Host adjudicates, Core owns rules, NGO synchronizes, Unity presents.

Read `references/layer-boundary-rules.md` and `references/authority-risk-checklist.md`.

## Acceptance Criteria Workflow

Make acceptance criteria observable and verifiable. Prefer Given / When / Then, state changes, authority decisions, UI results, network sync results, failure cases, and validation methods. Avoid empty phrases such as "works correctly" unless backed by a concrete check.

Read `references/acceptance-criteria-patterns.md`.

## Implementation Handoff Workflow

Turn a feature doc into a narrow implementation prompt, not a request to build everything at once. Include feature path, goal, non-goals, affected layers, authority rules, likely files to inspect, expected implementation slices, tests to add/run, manual validation, what not to change, and required final report.

Read `references/implementation-handoff.md`.

## What Not To Do

- Do not use this skill for project-wide milestone execution, backlog ownership, task logs, commits, or validation orchestration; use a project orchestrator skill for that.
- Do not treat this skill's templates as current project facts.
- Do not stop just because a request is incomplete; produce a Draft and Open Questions.
- Do not hand-edit generated feature indexes, boards, or HTML unless project docs explicitly require it.
- Do not move authority decisions into UI, view, controller, widget, NetworkBehaviour, MonoBehaviour, prefab, scene, or presentation layers.
- Do not rewrite an existing useful feature doc into a different style unless its structure is blocking implementation.
- Do not copy current-project gameplay, characters, item values, victory conditions, or historical feature content into reusable skill rules.

## Reference File Map

- `references/feature-doc-standard.md`: purpose, doc boundaries, lifecycle, readiness minimum.
- `references/feature-doc-template.md`: complete Markdown template for `docs/features/Fxxx-title.md`.
- `references/feature-intake-questions.md`: minimal questions for incomplete feature ideas.
- `references/layer-boundary-rules.md`: generic game layers and boundary table template.
- `references/authority-risk-checklist.md`: risk levels and high-risk required fields.
- `references/acceptance-criteria-patterns.md`: Given / When / Then examples by feature type.
- `references/feature-review-checklist.md`: review categories and readiness conclusions.
- `references/feature-index-workflow.md`: generated feature index/board workflow.
- `references/implementation-handoff.md`: handoff prompt format.
- `assets/templates/TEMPLATE-feature-design.md`: reusable feature doc starter.
- `assets/templates/FEATURE_REQUEST_INTAKE.md`: quick intake form for one-line ideas.
