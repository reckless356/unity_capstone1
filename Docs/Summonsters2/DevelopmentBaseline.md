# Summonsters 2 — development baseline

Working title only; this branch is an independent development experiment based on the pre-release Capstone1 snapshot. The original main branch remains unchanged. Do not publish a successor or redistribute third-party assets until the original team and applicable rights holders have agreed.

## Scope and principles
- Preserve existing sprites, animation controllers, prefabs, .meta GUIDs and Main scene during the first phase.
- Keep the original summoner-centered army, purchases, merging, relic combinations and enemy waves as a playable reference before altering gameplay.
- Use versioned local data, no runtime calls to the former team's balance sheets or play-log endpoint.
- Target Unity 6000.2.14f1 after a real editor migration and package/scene verification. Do not fake migration by editing ProjectVersion.txt alone. Current project remains 2022.3.11f1; do not distribute a build from this unpatched editor.
- No GitHub Actions or Codex is required for this branch.

## V0.1 local data bootstrap
Place authorized UTF-8 TSV snapshots (with .txt extensions for Unity TextAsset import) in Assets/Resources/Summonsters2/Data/:
| Name | Original table | Legacy structure |
| --- | --- | --- |
| Summons.txt | Summon | Header + 21 rows, original index order |
| Shop.txt | Shop | Header + 20 levels |
| Enemies.txt | Enemy | Header + 20 rows |
| Relics.txt | Relic | Header + 135 rows for indices 3–137 |
| TimeData.txt | TimeData | 31 positional key/value rows, no header |
| Ascension.txt | Other | Header + 6–10 tiers |

These are compatibility constraints inferred from the existing parser, not verified exports. Do not fabricate missing numerical balance data. Check header names, row identity, formulas, parameters and culture-sensitive numeric parsing against actual exports; adapt the loader if the authorized exports differ. All six snapshots must exist and pass basic validation; the game deliberately does not start otherwise. This patch is a transitional adapter, not the final data schema. Local telemetry counters and the legacy class names remain for scene compatibility.

## Roadmap and gates
1. V0.1 — authorized data recovery, complete schema validation, local boot, disable old network dependencies, then verify Unity migration and import.
2. V0.2 — restore 1–3 star merging, population, shop, targeting and combat using existing assets; verify death and pooled-object reset.
3. V0.3 — split pure economy/stat/relic logic from scene and UI as needed; fixed identifiers and deterministic, isolated rule tests.
4. V0.4 — baseline complete 30-minute run; profile representative enemy and projectile counts before optimizing.
5. V0.5 — verify successor-specific mechanics with narrow prototypes (summoner archetypes, formation decisions, enemy roles); do not lock design before play tests.
6. Later — visual overhaul, additional content, accessibility, release rights and distribution review.

## Manual smoke checks
- No snapshots: one actionable startup failure, no gameplay timer/shop startup.
- Invalid/missing table: no gameplay start; fix the named table and restart the scene.
- All valid snapshots: main menu opens; start game, buy/reroll/merge, obtain a relic, fight enemies and end a run; no external play-log request.
- Check all six TSV imports and inspect scene and prefab references after Unity migration. No Unity editor compile/play test has been performed by this commit.
