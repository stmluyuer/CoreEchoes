# Feature Intake Questions

Do not over-question. If the user already gave enough information, write the feature doc. If information is missing, write a Draft and put only blocking or useful questions in Open Questions.

Exception: if the feature's basic form is ambiguous and that choice changes rules, data, UI, persistence, economy, multiplayer authority, or implementation slices, ask a short form-intake question before drafting.

## Form-First Intake

Ask one to three concise questions and include concrete choices when a one-line request can mean different feature families.

Use this for requests such as:

- "I want an inventory system."
- "I want a backpack system."
- "Make an equipment system."
- "Add crafting."
- "Add quests."
- "Add combat."

For inventory/backpack requests, first ask which form the user wants:

| Option | Meaning |
|---|---|
| Grid backpack | Items occupy slots or shapes; placement and space management matter. |
| List backpack | Items appear as rows with stack counts, sorting, filters, and details. |
| Weight/capacity backpack | Items consume weight, volume, or capacity points. |
| Equipment inventory | Gear slots, weapons, armor, and equip/unequip rules are central. |
| Hotbar plus bag | Quick-use slots are primary, with a secondary bag or list. |
| Container transfer | Player bag, chests, loot containers, and move/split/transfer rules matter. |
| Resource wallet | Materials, currencies, keys, ammo, or tokens are counted without item placement. |

Good first question:

"Which backpack form should the Fxxx doc describe: grid slots, list/stack inventory, weight-based capacity, equipment panel, hotbar plus bag, container transfer, or resource wallet?"

Then ask only the next most important question if needed:

- Are items persistent across save/load?
- Are items stackable, usable, equippable, droppable, tradable, or craft materials?
- Is the feature single-player only, multiplayer-visible, or authority-sensitive?
- What is explicitly out of scope for the first slice?

If the user does not choose, state one conservative assumption, write status as Draft/Idea, and list the unchosen forms in Open Questions.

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
| Godot surface | Does it touch scenes/nodes, Control UI, Autoloads, InputMap, signals/groups, Resources, export, or editor tooling? |
| Config / data | Are there tunable values, saved settings, item data, map data, Resources, or authoring assets? |
| Tests | What should be automatically tested and what needs manual playtest? |
| Out of scope | What should this feature explicitly not include? |

## Draft-First Rule

When answers are unknown:

- Make conservative assumptions.
- Mark status as Draft/Idea according to the project convention.
- Keep broad claims out of Rules and Behaviors.
- Add a short Open Questions section.
- Do not invent specific gameplay values unless the project docs provide them.

Do not apply Draft-First to form-defining ambiguity until the Form-First Intake has been attempted.

## Good Open Questions

- Which layer should own the authoritative decision for this outcome?
- Should this be available in offline mode, online mode, or both?
- What visible feedback should a rejected request show?
- Are values fixed by game design or tunable config?
- Should the Godot integration be a regular scene node, Control scene, Autoload, Resource, signal/group contract, or editor tool?
- Which edge case blocks implementation of the first slice?

## Questions To Avoid

- Asking for every possible value before a Draft exists.
- Asking about implementation class names before the behavior is clear.
- Asking for scheduling details unless the user requested task planning.
- Asking about polish if the feature is still at authority or rules definition stage.
