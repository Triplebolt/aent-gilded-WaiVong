# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

A training fork of the **Gilded Rose Refactoring Kata** (Emily Bache's version, MIT). It is deliberately a legacy-code exercise: an inventory system that "works" but is thoroughly untidy, and the job is to change it *safely* under a strict behavior-preservation regime. Only the C# variant exists (a TypeScript variant was removed).

## Commands

```bash
# Unit + approval tests
dotnet test csharp/GildedRose.sln

# Run a single test by name
dotnet test csharp/GildedRose.sln --filter "FullyQualifiedName~KeepsItemNameUnchanged"

# Run the simulation for N days (prints day 0 through day N)
dotnet run --project csharp/GildedRose -- 30

# Golden-master check: run the 30-day sim and diff against the canonical fixture
./scripts/golden-master-check.sh csharp
```

CI (`.github/workflows/ci.yml`) runs `dotnet test` plus the golden-master check on every PR; the `ci-ok` job is the merge gate. Green CI is the merge condition.

## The behavior-preservation regime (read before changing anything)

Two independent safety nets guard current behavior. **Any unintended change to output fails one of them — that is the point.**

1. **Golden master** — `texttests/ThirtyDays/stdout.gr` is the canonical 30-day output, checked byte-for-byte (CRLF-normalized) by `scripts/golden-master-check.sh`. Per `texttests/README.md`: never hand-edit this file to make a check pass. When a behavior change is *intended and agreed*, regenerate it deliberately from the program itself:
   ```bash
   dotnet run --project csharp/GildedRose -- 30 > texttests/ThirtyDays/stdout.gr
   ```
   After regenerating, `git diff texttests/` must contain **only** the lines your change was meant to move.

2. **Approval test** — `ApprovalTest.ThirtyDays` (Verify.Xunit) snapshots the same 30-day run against `csharp/GildedRoseTests/ApprovalTest.ThirtyDays.verified.txt`. On a mismatch, Verify writes a `.received.txt`; to accept an intended change, replace the `.verified.txt` with it. This snapshot and the golden-master `.gr` fixture must stay in sync.

The shipped unit tests are intentionally thin (`GildedRoseTest` only asserts the item name is unchanged) — the approval/golden-master pair is what actually protects a refactor.

## Architecture

The whole domain is three small files in `csharp/GildedRose/`:

- **`GildedRose.cs`** — `UpdateQuality()` is the entire business logic and the only thing you refactor. It is a deep nest of name-string comparisons (`"Aged Brie"`, `"Backstage passes to a TAFKAL80ETC concert"`, `"Sulfuras, Hand of Ragnaros"`) that mutate each item's `Quality` and `SellIn` in place, once per day. Rules are documented in `GildedRoseRequirements.md`.
- **`Item.cs`** — plain `Name`/`SellIn`/`Quality` DTO.
- **`Program.cs`** — seeds a fixed inventory, then loops printing each day and calling `UpdateQuality()`. Note the off-by-one on purpose: the CLI arg is incremented (`days = arg + 1`), so `-- 30` prints day 0 through day 30.

### Hard constraint from the kata

Per `GildedRoseRequirements.md`: **do not alter the `Item` class or the `Items` property** — they "belong to the goblin" and are off-limits. You may make `UpdateQuality` and `Items` static, but not change `Item`'s shape. All refactoring must live in `UpdateQuality` and any new code you add around it.

### Business rules that look like bugs but aren't

- **Quality is capped at 50** for all normal items (Aged Brie and Backstage passes rise *up to* 50 and stop). This is intended (`GildedRoseRequirements.md`), not a bug.
- **Sulfuras** is the only item above 50: a fixed legendary Quality of 80 that never changes, and its `SellIn` never decrements.

### Known incomplete feature

"Conjured" items are supposed to degrade twice as fast as normal, but this is not implemented — the seeded "Conjured Mana Cake" currently loses only 1 Quality/day (see the comment in `Program.cs`). Implementing this is the kata's actual task, and doing so *will* change the golden master — so it requires the deliberate regeneration flow above, not a silent edit.
