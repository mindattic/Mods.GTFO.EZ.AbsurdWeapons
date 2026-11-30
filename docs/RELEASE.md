---
layer: release
status: living
---
# GTFO.EZ.AbsurdWeapons — Release charter

> The one finish line this repo is working toward. Every open ticket in this repo sits under one of the epics
> below, and every epic is part of the milestone. Work that does not fit is out of scope until this milestone is
> reached (owner, 2026-11-27, MAT-T319).

## 1. What this is
A GTFO.EZ companion mod that adds eighteen over-the-top weapons for GTFO players.

## 2. The milestone: AbsurdWeapons team-ready release {#milestone}
- **Milestone:** MS-56, "Mods.GTFO.EZ.AbsurdWeapons team-ready release"
- **Published means:** GtfoEZAbsurdWeapons on Thunderstore
  (https://thunderstore.io/c/gtfo/p/MindAttic/GtfoEZAbsurdWeapons/), shipped by the family `/publish`.
- **The natural stopping point:** every weapon works for players and bots alike, and the listing and README
  are current. The arsenal is complete; nothing new is added.

## 3. Done when (acceptance checks)
1. build — `src/GTFO.EZ.AbsurdWeapons/GTFO.EZ.AbsurdWeapons.csproj` builds clean with `build.ps1` on main.
2. exists — the Thunderstore listing shows the release carrying the bot beam fix.
3. signoff — the owner sees a bot fire the Laser Rifle and Shrink Beam in a co-op drop.

## 4. Epics, in priority order
| Priority | Epic (ticket) | What it delivers | Features |
|---|---|---|---|
| 900 | G.AWPN-T242 Bots use beam weapons | Bots fire the Laser Pistol, Laser Rifle and Shrink Beam | G.AWPN-T243 Host-driven beam firing (990): G.AWPN-T216 |
| 800 | G.AWPN-T244 Thunderstore release | Current README, fix shipped | G.AWPN-T245 README and publish (890): G.AWPN-T247, G.AWPN-T246 |

G.AWPN-T246 (ship) requires G.AWPN-T216 and G.AWPN-T247. The whole product, built and unbuilt, is in
[`SPEC.md`](SPEC.md); this milestone is its last.

## 5. Out of scope (not before this milestone)
None: this milestone finishes the product. Ideas rejected for good are in `docs/SPEC.md` §2.2 "Never in the
product".

## 6. Current verified state
- GtfoEZAbsurdWeapons 21.0.0 is live on Thunderstore (API, 2026-11-27).
- Host weapon and melee settings apply on clients (364501b G.EZ-T145, 061eb6e G.EZ-T146); versioned team
  events carry the shooter's numbers (454b4fd).

## 7. Decision record
- 2026-11-27 — charter drafted from README/AGENTS/git log/tickets; Legion vote: Approve, plurality quorum
  reached, 5 of 9 voters answered, consensus 1.0, no dissent.
- Triage (G.EZ-T147): 4 open → done 2 (T232, T233), duplicate 0, wont-do 1 (T241), kept 1 (T216), new tasks 2
  (T246, T247).
- 2026-11-30 — MAT-T360 consolidation: 7 open → done 0, superseded 0, wont-do 0, kept 7 (README targets reworded
  to `docs/overview.md` and `package/README.md`); spec: built 19, active 3, next milestones 0 stories (MS-56 is
  the finished product).
