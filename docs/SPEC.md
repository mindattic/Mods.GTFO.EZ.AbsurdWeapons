---
layer: spec
status: living
---
# Mods.GTFO.EZ.AbsurdWeapons — Product specification

> The complete product, written down before it is built (owner, 2026-11-30, MAT-T360). Every epic, feature and
> story the finished product will have is listed here, built or not. The ticket tree mirrors this file one to one:
> every ID below is a ticket. Nothing gets built unless it is here, and anything taken out of here is closed wont-do
> in the tree. `docs/RELEASE.md` says which part of this the current milestone delivers.

## 1. Product definition
In `docs/ECOSYSTEM.md` (the workspace's source), this repo is a product in the Mods family, a GTFO.EZ family member built on Mods.GTFO.EZ.Shared and released with the family by Mods.GTFO.EZ.

GTFO.EZ.AbsurdWeapons is a GTFO.EZ companion mod that adds fourteen absurd weapons and a Victory Banner to GTFO's
loadout: four melee weapons (Katana, Mjolnir, Warhammer, Shadow Dagger), nine guns (Plasma, Hive, Laser, Tentacle
Cannon, Grenade, Railgun, Chain Lightning, Rocket Launcher, Shrink Beam) and a healing banner, behind an End toggle
that starts every level off. The finished product: every weapon works for players and bots alike in a multiplayer
lobby, and the Thunderstore listing and docs are current. The arsenal is complete; nothing new is added.

## 2. Scope boundary
### 2.1 In the product
- The fourteen weapons and the Victory Banner, in the vanilla loadout screen.
- The End toggle, mid-level swaps and full-charge specials.
- Multiplayer: teammates see the shooter's values, everyone holds the same datablocks, the host's settings win.
- Bots fire every weapon they are given.
### 2.2 Never in the product
- New weapons or weapon mechanics: the arsenal is complete.
- Syncing cosmetic per-machine differences (blade length, tentacle pool size; GTFO.EZ `docs/LOCAL_ONLY_AUDIT.md` §D).
- Open-ended bug hunts or soaks; a real bug is filed as its own ticket.

## 3. Users and roles
- **Player:** picks absurd weapons in the loadout and plays solo or with friends.
- **Host:** runs the mod so knockback, stealth and slowdown work for everyone; the host's settings apply in their lobby.
- **Bots:** carry and fire the weapons they are given, on the host.

## 4. Requirements

### E1. The Absurd arsenal — G.AWPN-T251 — built
#### F1.1 Melee weapons — G.AWPN-T252 — built
- **S1.1.1 Katana** — G.AWPN-T253 — built. A 1.85 m blade that cleaves the arc; a full charge dashes up to 10 m.
- **S1.1.2 Mjolnir** — G.AWPN-T254 — built. Every landed hit releases a thunderclap; a full charge throws it 25 m and back.
- **S1.1.3 Warhammer** — G.AWPN-T255 — built. A 500-damage charged blow that flings enemies.
- **S1.1.4 Shadow Dagger** — G.AWPN-T256 — built. Stabs 2.5x as fast; a full-charge hit makes you invisible to enemies for 3 s.
  Acceptance (each): Given the weapon equipped and Absurd Weapons on, when I land a hit or a 95% charge, then its effect happens.

#### F1.2 Guns — G.AWPN-T257 — built
- **S1.2.1 Plasma Pistol and Rifle** — G.AWPN-T258 — built. Rapid blue plasma balls with a small shock.
- **S1.2.2 Hive Pistol and Rifle** — G.AWPN-T259 — built. Rounds curve onto enemies locked near the crosshair.
- **S1.2.3 Laser Pistol and Rifle** — G.AWPN-T260 — built. One continuous 70 m beam while the trigger is held.
- **S1.2.4 Tentacle Cannon** — G.AWPN-T261 — built. Striker tentacles lash out of the floor and bite.
- **S1.2.5 Grenade Pistol and Rifle** — G.AWPN-T262 — built. Lobbed grenades that bounce and blow after 2.5 s or on an enemy.
- **S1.2.6 Railgun** — G.AWPN-T263 — built. A hitscan slug through every enemy on the line, walls included.
- **S1.2.7 Chain Lightning Gun** — G.AWPN-T264 — built. Lightning that jumps up to five times.
- **S1.2.8 Rocket Launcher** — G.AWPN-T265 — built. A dead-straight rocket, detonated mid-air with a right-click.
- **S1.2.9 Shrink Beam** — G.AWPN-T266 — built. Shrinks what it holds until it gibs.
  Acceptance (each): Given the gun in hand, when I fire, then it behaves as described and spends ammo like vanilla (magazine or by time).

#### F1.3 Using the arsenal — G.AWPN-T267 — built
- **S1.3.1 Loadout and End toggle** — G.AWPN-T268 — built
  Acceptance: Given a new level, when it starts, then Absurd Weapons is off until End is pressed.
- **S1.3.2 Mid-level swap and full charges** — G.AWPN-T269 — built
- **S1.3.3 Victory Banner** — G.AWPN-T270 — built
  Acceptance: Given a planted banner, when teammates stand within 8 m, then they heal; Use within 2.5 m picks it up.

#### F1.4 Weapons in multiplayer — G.AWPN-T271 — built
- **S1.4.1 Teammates use the shooter's values** — G.AWPN-T235 — built. Evidence: 454b4fd.
- **S1.4.2 Same datablocks on every machine** — G.AWPN-T236 — built. Evidence: a859ff5.
- **S1.4.3 GtfoEZAbsurdWeapons on Thunderstore** — G.AWPN-T272 — built. Evidence: v21.0.0 (5cd2ea6).
- **S1.4.4 Weapon settings follow the host** — G.AWPN-T277 — built. Evidence: 364501b, 061eb6e.
#### F1.5 Configured from its cfg — G.AWPN-T275 — built
- **S1.5.1 Master switch** — G.AWPN-T154 — built. Evidence: b297737.
- **S1.5.2 Changed defaults move once** — G.AWPN-T276 — built. Evidence: 1a73999.
- **Built membrane of E1**: G.AWPN-T278 (`Plugin.Load` binds, migrates, registers, patches and starts every feature).
- **Debt (build-up comb, MAT-T484)**: onto Mods.GTFO.EZ.Shared, each after G.AWPN-T274 (the blast and helpers;
  built, in-game check open): T279 (ConfigDefaults, GES-T30), T280 (HostValues, GES-T31), T281 (GameSounds, GES-T32), T282 (player names,
  GES-T43); in this repo: T283 (registration apart from recipes; built), T284 (gun helpers apart from the guns),
  T285 (the wire owns player lookups; built), T288 (formulas by feature); removals T286 (agent session files; done), T287 (the publish
  command copy; done), T290 (stale comments and listing URL; done), T291 (unused seeker shard, after T216); built: fix T289 (idle lash skips
  dead enemies). G.AWPN-T176 seated under F1.2.

### E2. Bots fire beam weapons — G.AWPN-T242 — MS-56
#### F2.1 Beam drivers run from the bot's firing — G.AWPN-T243 — MS-56
- **S2.1.1 Bots use the Laser Pistol, Laser Rifle and Shrink Beam** — G.AWPN-T216 — MS-56 — built with the Chain
  Lightning Gun, in-game check open
  As a player, I want a bot given a beam weapon to fire it like a player does.
  Acceptance: Given a bot holding a Laser or Shrink Beam on the host, when it fires, then the beam is drawn and deals damage on every machine.

### E3. Current docs and release — G.AWPN-T244 — MS-56
#### F3.1 Docs match the live listing; the release carries the bot fix — G.AWPN-T245 — MS-56
- **S3.1.1 Docs current** — G.AWPN-T247 — MS-56 — built
  Acceptance: Given `docs/overview.md` and `package/README.md`, when read, then they link the listing, show the current version and describe HostLevelSettings.
- **S3.1.2 Family release with the bot beam fix** — G.AWPN-T246 — MS-56 (requires G.AWPN-T216, G.AWPN-T247, G.EZ-T143): confirms the fix is live; the family publishes once, from Mods.GTFO.EZ
- **Membrane** — G.AWPN-T292: the live listing serves the v22 build with the fix and the committed README.
  Acceptance: Given the family `/publish` from Mods.GTFO.EZ, when it runs, then the listing shows the new version.

## 5. Non-functional requirements
- BepInExPack_GTFO and GTFO-API on the current GTFO build. Only the shooter's copy deals damage.
- Every Absurd datablock is registered whatever its Enabled setting, so lobbies stay consistent.

## 6. Interfaces and dependencies
- **Platform (per `docs/ECOSYSTEM.md`):** common code: Mods.GTFO.EZ.Shared; shipping: the family release in Mods.GTFO.EZ (G.EZ-T143), published once for every member; the plan: MindAttic.Tickets.
- **Compiles in:** Mods.GTFO.EZ.Shared. **Receives settings from:** GTFO.EZ (`HostLevelSettings.Set`).
- **Released by:** the lockstep family `/publish` in Mods.GTFO.EZ.

## 7. Release sequence
1. **MS-56 — AbsurdWeapons team-ready release** (active): E2, E3. This is the finished product: every weapon works for
   players and bots, and the listing is current.

## 8. Change log
| Date | Change to scope | Ticket |
|---|---|---|
| 2026-11-30 | Specification written from overview, BIBLE, RELEASE, code and ticket history | MAT-T399 |
| 2026-11-30 | MAT-T462 single-source pass: 1 renamed (G.AWPN-T216), G.AWPN-T246 reworded to confirm the family release instead of publishing separately, 0 buckets dissolved, 1 requires added (cross-repo, on G.EZ-T143), 0 platform re-points | MAT-T474 |
| 2026-12-01 | Build-up plan phase: comb 15 of 39 to 39 of 39 by reading; built G.AWPN-T275 to T278; debt T279 to T288, T290, T291 (G.AWPN-T274 reused); fix T289; membrane T292 | MAT-T484 |
