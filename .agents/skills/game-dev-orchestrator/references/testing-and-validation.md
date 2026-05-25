# Testing and Validation

Use the project's actual commands. This reference gives the validation strategy to adapt.

## Core / domain tests

Core tests are the first line for deterministic gameplay rules.

Use them for:

- Command validation.
- State transitions.
- Resource/economy/inventory rules.
- Combat, damage, healing, death, victory.
- Cooldowns, status effects, progression.
- AI decision rules when they affect game state.
- Tick order and edge cases.

## Narrative TDD

For Core/rules work:

1. Red: write a failing behavior test first.
2. Include Given / When / Then comments in the real test method.
3. Keep Arrange / Act / Assert and real assertions in the same method.
4. Green: implement the smallest code needed to pass.
5. Refactor only after tests pass.
6. Rerun tests after refactor.

Do not create empty `*BddTests` files. BDD is the behavior narrative style, not a separate placeholder suite.

## Godot/editor tests

Use for:

- Adapter mapping.
- Asset, scene, or PackedScene references.
- Scene setup and node wiring.
- Resource/config conversion.
- Godot lifecycle wrappers.
- Boundary checks that Core does not depend on scene tree, node, network, input, UI, rendering, audio, or physics APIs.

For Godot 4 projects, prefer the project's chosen runner rather than inventing one mid-task:

- GUT when the repo already uses GUT or needs lightweight GDScript tests.
- GdUnit4 when the repo already uses GdUnit4 or needs richer GDScript/C# assertions, mocking, or scene tests.
- Godot `--headless --path <project>` smoke checks for project load, scene startup, and export validation.

## Network smoke tests

For multiplayer/network work, prefer runnable smoke tests that prove:

- Host/server can start.
- Client can join.
- Player/session objects spawn.
- Client sends intent to authority.
- Authority processes and synchronizes state.
- Events relay back to clients.
- Disconnect/end conditions do not crash the session.

Network smoke tests should not replace Core rule tests for rule correctness.

## Manual playtest

Record manual checks for:

- Input feel.
- Camera.
- Animation/audio/VFX timing.
- UI readability and layout.
- Multiplayer latency feel.
- Encounter pacing.
- Tutorial or player comprehension.

Manual checks should include environment, scenario, observed result, and unresolved issues.

## Boundary checks

Adapt checks to the stack. Common examples:

- Search Core for forbidden imports such as Godot scene, UI, networking, transport, input, audio, rendering, or physics APIs.
- Search UI/presentation folders for authoritative outcome methods.
- Check adapters only translate input/state/events.
- Confirm generated files are reproducible by tools.

## Reporting validation

For each command or manual check, record:

- Command or scenario.
- Result.
- Log/result file path if applicable.
- Counts for automated tests when available.
- Whether failure is a product defect, environment blocker, missing test infrastructure, or expected gap.
