# Feature Index Workflow

Many game projects generate feature boards from `docs/features/Fxxx-*.md` metadata. Treat generated indexes as outputs, not hand-written truth.

## Generated Outputs

Common generated files:

- `docs/features/feature-index.json`
- `docs/features/FEATURES.html`
- `docs/features/index.json`
- `docs/features/feature-board.html`
- Any local dashboard or static board built from feature docs.

Do not hand-edit generated JSON/HTML unless the project docs explicitly require it.

## How To Discover Current Project Tooling

1. Read the feature entry doc, often `docs/06_FEATURE_DESIGN.md`.
2. Read `docs/features/README.md`.
3. Search for tools:

```powershell
rg --files tools | rg "feature|features|doc"
```

4. Look for script names such as:

```text
generate_feature_docs.py
update_feature_docs.py
validate_feature_docs.py
test_feature_docs.py
feature_doc_lib.py
```

5. Inspect script help or top-level argparse descriptions before running:

```powershell
python tools/update_feature_docs.py --help
```

If a script has no `--help`, read the script and run the command documented by the project docs.

## After Updating Feature Docs

- Run the documented feature index/update command when available.
- If the command has check mode, use it for validation after generation.
- Report generated files changed by the tool.
- If the command cannot run, report the exact reason in the final response or handoff.
- Do not substitute task log or changelog tools for feature index tools.

## When Not To Copy Scripts Into A Skill

Do not bundle project scripts when they:

- Embed a project title, local paths, or project-specific status values.
- Depend on historical logs or generated boards.
- Write unrelated task logs or AI changelogs.
- Require current repository structure that may not exist elsewhere.

In those cases, keep the skill instruction-only and tell future agents how to discover and run the target project's own tooling.
