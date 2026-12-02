# V0.1 Recovery audit and migration gate

Source: pre-release snapshot, original main 7ffcd01ecba0e62c0e85e51801cb447f613dcfb5; offline baseline 80f34f551a7177bd716afa3897023feaa8de60dc. New repository existed but was empty at inspection. Keep changes on summonsters2 until a full Git copy is pushed privately. Do not copy individual asset files through the contents API.

## Observed inventory
Recursive tree: 5,613 entries, 94 C# files (87 project scripts plus 7 DOTween modules), 167 prefabs, 1,911 PNG, 168 animations, 22 controllers and 40 override controllers. No CSV/TSV/XLSX or balance text snapshots in the tracked tree. PDFs are asset/plugin documentation. GameManager backup prefab has 21 serialized summon references; serialized level and ascension examples are zero/empty, not a usable balance export. The code contains equations, enum order and some default values; those defaults are not evidence of the authoritative sheet values.

## Local table contract (provisional until authorized exports arrive)
All six tables in DevelopmentBaseline.md remain mandatory. Required headers now match the legacy mapping; unmapped metadata columns are allowed. Ascension is 6–10 actual rows; selectable tiers follow loaded data, not the array's capacity. Numeric values must be invariant-culture finite numbers; unknown relic grade is an error. Row order remains legacy positional, not yet verified against source IDs; no fabricated values. TimeData has 31 positional values; confirm keys/order and units against source. The previous code's gold-growth formula divides by log(gold30m/gold0m), so equal endpoints are rejected for now rather than changing the legacy model. Validation catches selected unsafe inputs but is not exhaustive: relic parameter arity, recipes, identity/order, and cross-table semantics still require verification. A failed load may have partially assigned arrays; gameplay start stays blocked and restart is required.

## Offline dependencies
Legacy GoogleSheetManager loads only Resources text; GoogleSheetPlayLog logs local counters. AnalysticManager is commented out but has Unity Services imports; Analytics package remains pending full script/package dependency audit. UnityConnect disabled, automatic analytics/ads startup disabled and former cloud project/organization link removed in sequel branch settings. Local PlayerPrefs username remains; no remote authentication observed in LoginManager. This is not a network capture or complete dependency audit.

## Migration plan
1. Copy the full branch with Git (preserve history, binary files, .meta GUIDs); keep destination private. Secure authorized sheet exports separately.
2. Open with Unity Hub 6000.2.14f1 in a clean checkout; back up before accepting upgrade. Do not edit version marker to fake upgrade. Legacy manifest uses URP 14.0.9, 2D Animation 9.0.4, Tilemap Extras 3.1.2, TMP 3.0.6, Recorder 4.0.1 and DOTween binaries. Resolve packages through editor, inspect migration report and commit manifest/lock together. Preserve legacy Input Manager during restoration.
3. Check compiler errors, missing scripts, render pipeline/materials and sprite sorting; verify Main scene and prefab references, build settings and 21 summon prefabs. Do not reserialize all assets gratuitously.
4. Run missing-data and malformed-data startup cases, then valid authorized export smoke cases: menu, all available ascension tiers, movement, shop, merging, relics, combat and ending. Record Unity version and Console output.
5. Verify full 30-minute run and profile before changing hot paths. Do not treat static review as Unity compile or play validation.

## Remaining blockers
Original exports absent; six tables must be recovered. Unity editor compile/play, asset import, and network capture not performed here. No Actions or Codex used. No original main changes. No official release or redistribution without rights clearance.
