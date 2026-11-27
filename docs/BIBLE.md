---
layer: bible
status: living
---
# GTFO.EZ.AbsurdWeapons — Project Bible

> Single source of truth for what GTFO.EZ.AbsurdWeapons IS, is NOT, and the rules that keep it
> coherent. README says how to build and run it; this says how to think about it. The finish line
> lives in `docs/RELEASE.md`.

## 1. The one sentence {#GAW-§1}
A GTFO.EZ companion mod that adds eighteen over-the-top weapons (four melee, thirteen guns, one
tool), built at load time from the game's own data.

## 2. The product promise {#GAW-§2}
- Weapons GTFO never had, alongside every vanilla weapon, each marked "(!)" in the loadout.
- Swap between them mid-level by pressing a slot's key again; each keeps its own ammo.
- Teammates see the same shots, beams, bolts and blasts; damage goes through the game's own path.
- Every weapon has an `Enabled` switch and 200+ settings retune them.

## 3. What it is NOT {#GAW-§3}
- Not a balance or difficulty mod (that is GTFO.EZ).
- Not a source of new items or consumables (GTFO.EZ.AbsurdItems) or moves (GTFO.EZ.AbsurdMoves).
- Not a data pack: no datablock files are shipped.

## 4. Architecture canon {#GAW-§4}
```
 Plugin.cs ── clones archetype / gear category / offline gear datablocks at startup
     │
 per-weapon behaviours (beams, projectiles, melee, banner) ── versioned GTFO-API events (.v2)
     │                                                  └── NetPresence: warn when host lacks mod
 HostLevelSettings.Set (client takes the host's weapon settings, G.EZ-T145)
     │
 external/GTFO.EZ.Shared (SharedOwner, InfiniteToggles, MessageHelper, RemoteEvents)
```
### 4.1 Projects
`src/GTFO.EZ.AbsurdWeapons` (plugin, `Pure/` game-free logic), `tests/GTFO.EZ.AbsurdWeapons.Tests`,
`package/` (Thunderstore manifest and README).
### 4.2 Domain nouns
Weapon archetype, gear category, offline gear, beam driver, gear cycler, shooter, host.
### 4.3 Key verbs
Register every weapon's datablocks whatever its `Enabled` (so host and clients match); send the
shooter's numbers with each event; apply and revert a host's overrides.

## 5. The Laws {#GAW-§5}
Inherits `MindAttic.HouseRules.md` by reference.
1. {#GAW-LAW-1} Every weapon is cloned from loaded game data; nothing is shipped.
2. {#GAW-LAW-2} Datablocks are registered regardless of `Enabled`; `Enabled` only hides a weapon.
3. {#GAW-LAW-3} Network messages are versioned and carry the acting player and their numbers.
4. {#GAW-LAW-4} Shared code changes in GTFO.EZ.Shared, then the submodule moves.
5. {#GAW-LAW-5} Releases go out in lockstep with the GTFO.EZ family.

## 6. Verified state {#GAW-§6}
GtfoEZAbsurdWeapons 21.0.0 is live on Thunderstore (API, 2026-11-27). Host-setting support for
weapons and melee landed in G.EZ-T145/T146.

## 7. Active frontier {#GAW-§7}
See `docs/RELEASE.md`: bots firing beam weapons, then the next family release.

## 8. Quality bar {#GAW-§8}
Builds clean with `build.ps1`; the weapon behaves the same for every player in a co-op lobby;
`package/README.md` and the CHANGELOG describe it.

## 9. Glossary {#GAW-§9}
- **Beam driver** — the per-frame code that fires a continuous beam weapon.
- **Gear cycling** — a second press of a slot key swaps to that slot's next weapon.
