# Code ledger: Mods.GTFO.EZ.AbsurdWeapons

Every tracked source file and the ticket in this repo's tree that accounts for it (MAT-T484; method:
`mindattic-agent-standard/docs/build-up.md`). Regenerate with
`tickets ledger Mods.GTFO.EZ.AbsurdWeapons`. Rows marked `assigned`
are written by agents and kept on regeneration; a folder row (ending in `/`) covers every file under it.

**Accounted: 41 of 41 files (100%).** Unseated: 0. Unaccounted: 0.

## Assigned

| Path | Ticket | How | Note |
|---|---|---|---|
| `.github/` | G.AWPN-T271 | assigned | vendor: Agency brochure workflow |
| `.gitmodules` | G.AWPN-T273 | assigned | the Shared submodule |
| `build.ps1` | G.AWPN-T272 | assigned | builds the Thunderstore zip; sweep credits discounted |
| `package/manifest.json` | G.AWPN-T272 | assigned | listing metadata |
| `src/GTFO.EZ.AbsurdWeapons/BladeStretcher.cs` | G.AWPN-T252 | assigned | stretches the four melee blades; fix credit G.AWPN-T226 discounted |
| `src/GTFO.EZ.AbsurdWeapons/ChainLightning.cs` | G.AWPN-T284 | assigned | debt: NearestLimb and Pulse serve guns and melee |
| `src/GTFO.EZ.AbsurdWeapons/ConfigMigrations.cs` | G.AWPN-T279 | assigned | debt: a near-copy of Shared ConfigDefaults; the table is G.AWPN-T276 |
| `src/GTFO.EZ.AbsurdWeapons/DataBlocks.cs` | G.AWPN-T274 | assigned | lookup, registered categories and gear JSON on Shared's DataBlockCopy and ModdedName |
| `src/GTFO.EZ.AbsurdWeapons/GearCycler.cs` | G.AWPN-T282 | assigned | debt: a player-name copy; the cycler is G.AWPN-T268, T269 |
| `src/GTFO.EZ.AbsurdWeapons/GrenadeLauncher.cs` | G.AWPN-T274 | assigned | Explosion; the gun is G.AWPN-T262 after (R68) |
| `src/GTFO.EZ.AbsurdWeapons/GTFO.EZ.AbsurdWeapons.csproj` | G.AWPN-T278 | assigned | build: links the Shared files |
| `src/GTFO.EZ.AbsurdWeapons/GunInjector.cs` | G.AWPN-T283 | assigned | the guns' ids and order, and what their recipes share |
| `src/GTFO.EZ.AbsurdWeapons/HiveLocks.cs` | G.AWPN-T259 | assigned | sweep and fix credits discounted |
| `src/GTFO.EZ.AbsurdWeapons/HostLevelSettings.cs` | G.AWPN-T280 | assigned | debt: a copy of Shared HostValues; the behaviour is G.AWPN-T277 |
| `src/GTFO.EZ.AbsurdWeapons/ImpactBursts.cs` | G.AWPN-T274 | assigned | the hammer bursts and the flash, on Shared's Blast |
| `src/GTFO.EZ.AbsurdWeapons/InfiniteAmmo.cs` | G.AWPN-T176 | assigned | credit stood; G.AWPN-T176 now seated under Guns |
| `src/GTFO.EZ.AbsurdWeapons/KatanaDash.cs` | G.AWPN-T253 | assigned | sweep credits discounted (R22) |
| `src/GTFO.EZ.AbsurdWeapons/Knockback.cs` | G.AWPN-T255 | assigned | pushes and flings, carried out on the host |
| `src/GTFO.EZ.AbsurdWeapons/LaserGuns.cs` | G.AWPN-T284 | assigned | debt: shared gun helpers inside one weapon |
| `src/GTFO.EZ.AbsurdWeapons/LoadoutFilter.cs` | G.AWPN-T236 | assigned | credit stood |
| `src/GTFO.EZ.AbsurdWeapons/LockDamage.cs` | G.AWPN-T274 | assigned | direct hits on door locks; a blast's locks are Shared's Blast.Locks |
| `src/GTFO.EZ.AbsurdWeapons/MeleeInjector.cs` | G.AWPN-T283 | assigned | the melee weapons' ids and order, overrides and tempo |
| `src/GTFO.EZ.AbsurdWeapons/MjolnirThrow.cs` | G.AWPN-T254 | assigned | credit to G.AWPN-T235 (message fields only) discounted |
| `src/GTFO.EZ.AbsurdWeapons/NetSync.cs` | G.AWPN-T285 | assigned | the versioned wire (G.AWPN-T235) and its player lookups |
| `src/GTFO.EZ.AbsurdWeapons/Plugin.cs` | G.AWPN-T278 | assigned | built membrane of E1; credit to G.AWPN-T235 discounted |
| `src/GTFO.EZ.AbsurdWeapons/PlasmaGuns.cs` | G.AWPN-T258 | assigned | the plasma guns' recipe |
| `src/GTFO.EZ.AbsurdWeapons/ProjectileHits.cs` | G.AWPN-T257 | assigned | one reason: what rockets, grenades and Barrel may hit, all under Guns |
| `src/GTFO.EZ.AbsurdWeapons/Pure/Formulas.cs` | G.AWPN-T274 | assigned | the weapons' numbers (falloff is Shared's BlastFalloff); split by G.AWPN-T288 |
| `src/GTFO.EZ.AbsurdWeapons/Pure/GearJson.cs` | G.AWPN-T274 | assigned | gear-JSON reading and rewriting |
| `src/GTFO.EZ.AbsurdWeapons/Railgun.cs` | G.AWPN-T263 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/RocketLauncher.cs` | G.AWPN-T265 | assigned | flight, sparks and detonation; the blast is Shared's |
| `src/GTFO.EZ.AbsurdWeapons/SeekerGuns.cs` | G.AWPN-T284 | assigned | debt: shared gun helpers inside one weapon |
| `src/GTFO.EZ.AbsurdWeapons/SeekerProjectile.cs` | G.AWPN-T291 | assigned | dead shard code |
| `src/GTFO.EZ.AbsurdWeapons/ShadowDagger.cs` | G.AWPN-T256 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/ShrinkBeam.cs` | G.AWPN-T266 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/Sounds.cs` | G.AWPN-T281 | assigned | debt: copies of Shared GameSounds and LoopSoundSet |
| `src/GTFO.EZ.AbsurdWeapons/SwordTempo.cs` | G.AWPN-T252 | assigned | melee tempo for Katana and Dagger |
| `src/GTFO.EZ.AbsurdWeapons/TentacleCannon.cs` | G.AWPN-T274 | assigned | an idle lash passes over the dead (G.AWPN-T289); helper move G.AWPN-T284 follows |
| `src/GTFO.EZ.AbsurdWeapons/TentaclePool.cs` | G.AWPN-T261 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/VictoryBanner.cs` | G.AWPN-T270 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/WarhammerSlam.cs` | G.AWPN-T255 | assigned | fix credit discounted |
| `src/GTFO.EZ.AbsurdWeapons/WeaponRegistrar.cs` | G.AWPN-T283 | assigned | the one way a weapon enters the game's data |
| `src/GTFO.EZ.AbsurdWeapons/WeaponSettings.cs` | G.AWPN-T252 | assigned | melee settings; credit to G.AWPN-T236 (Enabled text only) discounted |
| `tests/GTFO.EZ.AbsurdWeapons.Tests/FormulasTests.cs` | G.AWPN-T274 | assigned |  |
| `tests/GTFO.EZ.AbsurdWeapons.Tests/GearJsonTests.cs` | G.AWPN-T274 | assigned |  |
| `tests/GTFO.EZ.AbsurdWeapons.Tests/GTFO.EZ.AbsurdWeapons.Tests.csproj` | G.AWPN-T278 | assigned | build |
| `thunderstore.toml` | G.AWPN-T272 | assigned | listing metadata |

## Every file

| Path | Status | Ticket | From | Other tickets in its history |
|---|---|---|---|---|
| `build.ps1` | accounted | G.AWPN-T272 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/BladeStretcher.cs` | accounted | G.AWPN-T252 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/ChainLightning.cs` | accounted | G.AWPN-T284 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/ConfigMigrations.cs` | accounted | G.AWPN-T279 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/DataBlocks.cs` | accounted | G.AWPN-T274 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/GearCycler.cs` | accounted | G.AWPN-T282 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/GrenadeLauncher.cs` | accounted | G.AWPN-T274 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/GunInjector.cs` | accounted | G.AWPN-T283 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/HiveLocks.cs` | accounted | G.AWPN-T259 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/HostLevelSettings.cs` | accounted | G.AWPN-T280 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/ImpactBursts.cs` | accounted | G.AWPN-T274 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/InfiniteAmmo.cs` | accounted | G.AWPN-T176 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/KatanaDash.cs` | accounted | G.AWPN-T253 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/Knockback.cs` | accounted | G.AWPN-T255 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/LaserGuns.cs` | accounted | G.AWPN-T284 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/LoadoutFilter.cs` | accounted | G.AWPN-T236 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/LockDamage.cs` | accounted | G.AWPN-T274 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/MeleeInjector.cs` | accounted | G.AWPN-T283 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/MjolnirThrow.cs` | accounted | G.AWPN-T254 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/NetSync.cs` | accounted | G.AWPN-T285 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/Plugin.cs` | accounted | G.AWPN-T278 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/PlasmaGuns.cs` | accounted | G.AWPN-T258 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/ProjectileHits.cs` | accounted | G.AWPN-T257 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/Pure/Formulas.cs` | accounted | G.AWPN-T274 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/Pure/GearJson.cs` | accounted | G.AWPN-T274 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/Railgun.cs` | accounted | G.AWPN-T263 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/RocketLauncher.cs` | accounted | G.AWPN-T265 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/SeekerGuns.cs` | accounted | G.AWPN-T284 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/SeekerProjectile.cs` | accounted | G.AWPN-T291 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/ShadowDagger.cs` | accounted | G.AWPN-T256 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/ShrinkBeam.cs` | accounted | G.AWPN-T266 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/Sounds.cs` | accounted | G.AWPN-T281 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/SwordTempo.cs` | accounted | G.AWPN-T252 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/TentacleCannon.cs` | accounted | G.AWPN-T274 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/TentaclePool.cs` | accounted | G.AWPN-T261 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/VictoryBanner.cs` | accounted | G.AWPN-T270 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/WarhammerSlam.cs` | accounted | G.AWPN-T255 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/WeaponRegistrar.cs` | accounted | G.AWPN-T283 | assigned |  |
| `src/GTFO.EZ.AbsurdWeapons/WeaponSettings.cs` | accounted | G.AWPN-T252 | assigned |  |
| `tests/GTFO.EZ.AbsurdWeapons.Tests/FormulasTests.cs` | accounted | G.AWPN-T274 | assigned |  |
| `tests/GTFO.EZ.AbsurdWeapons.Tests/GearJsonTests.cs` | accounted | G.AWPN-T274 | assigned |  |
