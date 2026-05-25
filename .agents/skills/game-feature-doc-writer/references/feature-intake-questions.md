# Feature Intake Questions

Do not over-question. If the user already gave enough information, write the feature doc. If information is missing, write a Draft and put only blocking or useful questions in Open Questions.

## Minimal Intake

Use these categories to structure a one-line idea:

| Category | Question |
|---|---|
| Player goal | What player/user problem should this solve? |
| Trigger / entry point | Where does the feature start: menu, HUD, input, world interaction, system event, command, or runtime condition? |
| Success / failure | What counts as success, rejection, cancellation, timeout, or failure? |
| Core rule | Does it change rules, resources, damage, death, victory, AI, economy, spawning, turns, or saved state? |
| UI visibility | What should players see before, during, and after the action? |
| Network authority | Is it multiplayer-visible, and who decides the result? |
| Config / data | Are there tunable values, saved settings, item data, map data, or authoring assets? |
| Tests | What should be automatically tested and what needs manual playtest? |
| Out of scope | What should this feature explicitly not include? |

## Draft-First Rule

When answers are unknown:

- Make conservative assumptions.
- Mark status as Draft/Idea according to the project convention.
- Keep broad claims out of Rules and Behaviors.
- Add a short Open Questions section.
- Do not invent specific gameplay values unless the project docs provide them.

## Good Open Questions

- Which layer should own the authoritative decision for this outcome?
- Should this be available in offline mode, online mode, or both?
- What visible feedback should a rejected request show?
- Are values fixed by game design or tunable config?
- Which edge case blocks implementation of the first slice?

## Questions To Avoid

- Asking for every possible value before a Draft exists.
- Asking about implementation class names before the behavior is clear.
- Asking for scheduling details unless the user requested task planning.
- Asking about polish if the feature is still at authority or rules definition stage.
