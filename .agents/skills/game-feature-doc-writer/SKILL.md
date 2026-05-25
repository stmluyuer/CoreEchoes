---
name: game-feature-doc-writer
description: Use for Godot game feature design documents, Fxxx feature specs, gameplay system specs, acceptance criteria, authority risk review, affected layers, feature intake questions, and implementation handoff. Converts vague gameplay ideas, system requirements, UI/interaction needs, multiplayer/network requirements, or task notes into docs-driven Godot feature specs; asks targeted clarifying questions with concrete options when the feature form is ambiguous, such as inventory/backpack systems; reviews and improves existing feature docs; writes verifiable acceptance criteria; checks Core/domain, Godot runtime or host/server authority, MultiplayerAPI/RPC replication, scene/node integration, Control UI, and presentation boundaries; and prepares implementation handoff prompts without taking over project-wide task execution.
---

# Game Feature Doc Writer

## Purpose

Create, complete, review, and hand off Godot game feature design documents. This skill is focused on feature docs only: what the feature is, why it exists, how players experience it, which layers it affects, who has authority, how it is accepted, and what implementation prompt should be used next.

Always treat the current project's docs as the source of truth. Templates and examples in this skill are reusable method guides, not project facts, gameplay rules, values, APIs, paths, engines, or milestone status.

## Quick Start

1. Read the current project's docs index, usually `docs/README.md`.
2. Read the feature design entry, usually `docs/06_FEATURE_DESIGN.md`, plus the specific feature doc or template involved.
3. If gameplay facts are needed, read the project's game design authority source instead of guessing.
4. Create, patch, review, or hand off the feature doc using the smallest relevant references below.
5. If the feature's form is ambiguous enough to change core rules, data, UI, or authority, ask a short intake question with concrete choices before drafting.
6. If remaining information is incomplete but the feature form is clear, produce a Draft with assumptions and Open Questions.

## Inputs This Skill Expects

- A vague gameplay idea or system request.
- A UI, HUD, menu, interaction, networking, persistence, AI, economy, tooling, audio, or visual feedback requirement.
- A Godot scene, node, Autoload, input map, Resource/config, Control UI, signal/group, export, or MultiplayerAPI requirement.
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
3. Before writing, classify whether the request is only incomplete or whether its feature form is ambiguous. If the form is ambiguous, run the Feature Form Intake workflow below.
4. Include metadata expected by the current project, then Goal, Non-goals, Player/User Flow, Rules and Behaviors, Layer Boundaries, Data/Config, UI/UX, Network/Sync, Edge Cases, Acceptance Criteria, Test Plan, Implementation Notes, Open Questions, and Handoff.
5. If the idea is vague after the required form intake, set status to Draft/Idea according to local convention and write assumptions plainly.
6. Do not copy full game-design rules into the feature doc. Link or cite the authority source.
7. If the project has feature index tooling, run or report the relevant command; do not hand-edit generated JSON/HTML.

For the full standard and template, read `references/feature-doc-standard.md` and `references/feature-doc-template.md`.

## Feature Form Intake Workflow

Use this before drafting when a one-line feature request could describe multiple different systems. Ask one to three concise questions, provide concrete examples or choices, and wait for the user's answer if the answer changes core behavior, UI structure, persistence, economy, multiplayer authority, or implementation slices.

For example, if the user says "I want an inventory system" or "I want a backpack system", do not immediately write `Fxxx-inventory.md`. First ask what kind of inventory/backpack it is, with choices such as:

- Grid backpack: items occupy slots or shapes, like Resident Evil or Diablo-style grids.
- List backpack: items are rows with stack counts, sorting, and filters.
- Weight/capacity backpack: items consume weight or volume, common in survival RPGs.
- Equipment-focused inventory: weapons, armor, consumables, and gear slots are central.
- Hotbar plus bag: quick-use slots are primary, with a secondary storage panel.
- Container/storage system: player bag, chests, loot containers, and transfer rules matter.
- Resource wallet: materials, currencies, or ammo are counted without individual item objects.

Prefer a question like: "Which backpack form should the Fxxx doc describe: grid slots, list/stack inventory, weight-based capacity, equipment panel, hotbar plus bag, container transfer, or resource wallet?" Add only the next most important question, such as whether items are persistent, stackable, usable/equippable, multiplayer-visible, or tied to economy/crafting.

After the user chooses the form, create the Fxxx doc. If the user refuses to choose, write a Draft that explicitly scopes the first slice to the safest selected assumption and leaves alternatives in Open Questions.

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

High-risk features must say which layer decides outcomes, what clients/users may request, and which layers are forbidden from deciding results. Godot example only: a Control, input adapter, or RPC sends intent; a host/server/runtime authority validates it; Core/domain owns deterministic rules; MultiplayerAPI/RPC, MultiplayerSynchronizer, or explicit snapshots synchronize state; Node/Control scenes present results.

Read `references/layer-boundary-rules.md` and `references/authority-risk-checklist.md`.

## Godot-Specific Guidance

- Treat `project.godot`, `README.md`, `docs/`, and local feature templates as project truth before using this skill's generic template.
- Name Godot surfaces explicitly in docs when relevant: `Node`, `Node2D`, `Node3D`, `Control`, `CanvasLayer`, `SceneTree`, `PackedScene`, `Resource`, `InputMap`, signals, groups, Autoloads, and `MultiplayerAPI`.
- Keep reusable rule decisions out of scene scripts, Control UI, animation/audio, RPC handlers, MultiplayerSynchronizer setup, and editor tooling. Those layers should translate, display, or wire behavior.
- Use Autoloads only when the feature truly needs globally loaded state, scene switching, or a project-wide service. Prefer regular scene nodes or injected references for local behavior.
- Document signal/group usage as decoupling or discovery mechanisms, not as hidden authority channels.
- Treat `.tscn`, `.tres`, imported assets, export presets, and editor plugin changes as Engine/Tools/Resource effects that need manual Godot validation.

## Acceptance Criteria Workflow

Make acceptance criteria observable and verifiable. Prefer Given / When / Then, state changes, authority decisions, UI results, network sync results, failure cases, and validation methods. Avoid empty phrases such as "works correctly" unless backed by a concrete check.

Read `references/acceptance-criteria-patterns.md`.

## Implementation Handoff Workflow

Turn a feature doc into a narrow implementation prompt, not a request to build everything at once. Include feature path, goal, non-goals, affected layers, authority rules, likely files to inspect, expected implementation slices, tests to add/run, manual validation, what not to change, and required final report.

Read `references/implementation-handoff.md`.

## What Not To Do

- Do not use this skill for project-wide milestone execution, backlog ownership, task logs, commits, or validation orchestration; use a project orchestrator skill for that.
- Do not treat this skill's templates as current project facts.
- Do not treat form-defining ambiguity as a normal missing detail; ask a targeted intake question before drafting.
- Do not stop just because non-blocking details are incomplete; produce a Draft and Open Questions once the feature form is clear.
- Do not hand-edit generated feature indexes, boards, or HTML unless project docs explicitly require it.
- Do not move authority decisions into Control UI, CanvasLayer/HUD, view/presentation scripts, Node scene scripts, Autoload convenience services, RPC handlers, MultiplayerSpawner/MultiplayerSynchronizer setup, PackedScene composition, `.tscn` scenes, or editor tooling.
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
