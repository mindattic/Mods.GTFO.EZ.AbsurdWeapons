using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using GameData;
using HarmonyLib;
using Localization;
using MindAttic.GTFO.Shared;
using static GTFO.EZ.AbsurdWeapons.DataBlocks;
using static MindAttic.GTFO.Shared.DataBlockCopy;

namespace GTFO.EZ.AbsurdWeapons;

/// <summary>
/// One gun or tool to add: its name and fixed id, its own on/off switch, how its datablocks are built
/// (its recipe, beside the weapon), and the settings its stats are refreshed from (null: none).
/// </summary>
internal sealed record GunRecipe(string Name, uint Id, ConfigEntry<bool> Enabled, Action<string, uint> Add,
    ConfigEntry<float>? Damage, ConfigEntry<float>? ShotDelay, ConfigEntry<int>? ClipSize);

/// <summary>
/// Adds this mod's guns and its tool. Each gun is a cloned archetype (stats), gear category (every
/// fire mode pointed at that archetype) and offline-gear entry (the model, which also decides the
/// slot). What each is built from is its recipe, in the weapon's own file; here is what they share:
/// their ids, the order they're added in, and the pieces a recipe is made of. What they shoot is
/// <see cref="SeekerGuns"/>' job; the datablocks only set ammo, rate of fire and pellet count/spread.
/// </summary>
[HarmonyPatch(typeof(GameDataInit), nameof(GameDataInit.Initialize))]
internal static class GunInjector
{
    // Vanilla archetypes run to the low hundreds at most; melee weapons here use 1001+.
    internal const uint PlasmaPistolId = 1101;
    internal const uint HivePistolId = 1102;
    internal const uint TentacleCannonId = 1103; // the Tentacle Cannon (once named the Tentacle Rifle)
    internal const uint HiveRifleId = 1104;
    internal const uint PlasmaRifleId = 1105;
    internal const uint LaserPistolId = 1106;
    internal const uint LaserRifleId = 1107;
    internal const uint RailgunId = 1108;
    internal const uint ChainLightningId = 1109;
    // 1110 was the Tentacle Pistol (removed); left unused so old loadouts never pick up a different gun.
    // 1111 was the Flamethrower (removed); left unused so old loadouts never pick up a different gun.
    // 1112 was the Flak Cannon (removed); left unused so old loadouts never pick up a different gun.
    // 1113 was the C-Foam Pistol (removed); left unused so old loadouts never pick up a different gun.
    // 1114 was the C-Foam Rifle (removed); left unused so old loadouts never pick up a different gun.
    internal const uint GrenadePistolId = 1115;
    internal const uint GrenadeRifleId = 1116;
    // 1117 was the Gravity Gun (removed); left unused so old loadouts never pick up a different gun.
    internal const uint RocketLauncherId = 1118;
    internal const uint ShrinkBeamId = 1119;
    // 1201 was the Grenade Launcher tool (now the Grenade Pistol/Rifle); left unused.
    internal const uint VictoryBannerId = 1202;   // a tool

    // Each weapon's own stats and its on/off switch (written straight into its archetype, so 0 really
    // is 0). Whether a weapon is on only decides if the loadout screen offers it.
    internal static void Bind(ConfigFile config)
    {
        PlasmaRecipe.Bind(config);
        HiveRecipe.Bind(config);
        LaserRecipe.Bind(config);
        RailgunRecipe.Bind(config);
        ChainLightningRecipe.Bind(config);
        TentacleRecipe.Bind(config);
        GrenadeRecipe.Bind(config);
        RocketRecipe.Bind(config);
        ShrinkBeamRecipe.Bind(config);
        VictoryBannerRecipe.Bind(config);
    }

    // Every gun and tool, in the order they're added.
    private static IEnumerable<GunRecipe> Recipes => PlasmaRecipe.Guns
        .Concat(HiveRecipe.Guns)
        .Append(TentacleRecipe.Gun)
        .Concat(LaserRecipe.Guns)
        .Append(RailgunRecipe.Gun)
        .Append(ChainLightningRecipe.Gun)
        .Concat(GrenadeRecipe.Guns)
        .Append(RocketRecipe.Gun)
        .Append(ShrinkBeamRecipe.Gun)
        .Append(VictoryBannerRecipe.Tool);

    // Every gun this mod adds.
    internal static bool IsOurs(uint id) => GunArchetypes.Contains(id);

    // The gun archetypes this mod registered (melee and the tool have none of these).
    private static readonly HashSet<uint> GunArchetypes = new();

    // After GTFO.EZ (if installed) has tuned the vanilla weapons, so ours start from its tuned
    // values and EZ - which keys its tuning on vanilla names and ids - never touches ours.
    [HarmonyPostfix]
    [HarmonyAfter(Plugin.GtfoEzGuid)]
    private static void Postfix()
    {
        foreach (var gun in Recipes) WeaponRegistrar.TryAdd<ArchetypeDataBlock>(gun.Name, gun.Id, gun.Enabled, gun.Add);
    }

    internal static PlayerOfflineGearDataBlock WithHold(PlayerOfflineGearDataBlock gear, uint? hold)
    {
        if (!hold.HasValue) return gear;
        var held = Clone(gear);
        held.GearJSON = SetGearComponent(gear.GearJSON, 4, hold.Value);
        return held;
    }
    // No recoil at all: the auto pistol's profile (for its crosshair) with every kick, view-push
    // and shake weight zeroed. (The Arid 5's own, High_Cal_Pistol, is one of the game's heaviest -
    // a big rotational kick, double camera rotation and a hard screen shake every shot.)
    // Registered at the gun's id; returns the id to use.
    internal static uint AddKicklessRecoil(string name, uint id, uint modelRecoil)
    {
        if (GameDataBlockBase<RecoilDataBlock>.HasBlock(id))
        {
            Plugin.Logger.LogWarning($"GTFO.EZ.AbsurdWeapons: recoil id {id} is taken by another mod - the {name} keeps its model's recoil.");
            return modelRecoil;
        }

        var recoil = Clone(Lookup<RecoilDataBlock>("PistolAuto"));
        recoil.persistentID = id;
        recoil.name = name.Replace(" ", "") + "_NoKick";
        // MinMaxValue is a shared reference type: fresh instances, so the auto pistol keeps its own.
        recoil.power = new MinMaxValue { Min = 0f, Max = 0f };
        recoil.horizontalScale = new MinMaxValue { Min = 0f, Max = 0f };
        recoil.verticalScale = new MinMaxValue { Min = 0f, Max = 0f };
        recoil.recoilRotImpulseWeight = 0f;
        recoil.recoilPosImpulseWeight = 0f;
        recoil.recoilPosShiftWeight = 0f;
        recoil.recoilCameraRotWeight = 0f;
        recoil.recoilCameraPosWeight = 0f;
        recoil.recoilAimingWeight = 0f;
        recoil.hipFireCrosshairRecoilPop = 0f;
        recoil.concussionIntensity = 0f;
        recoil.concussionDuration = 0f;

        GameDataBlockBase<RecoilDataBlock>.AddBlock(recoil, -1);
        return id;
    }

    internal static (GearCategoryDataBlock Category, ArchetypeDataBlock Archetype) ModelSource(PlayerOfflineGearDataBlock gear)
    {
        var category = CategoryOf(gear);
        var archetypeId = FireModeOf(gear) switch
        {
            eWeaponFireMode.Burst => category.BurstArchetype,
            eWeaponFireMode.Auto => category.AutoArchetype,
            eWeaponFireMode.SemiBurst => category.SemiBurstArchetype,
            _ => category.SemiArchetype,
        };
        var archetype = GameDataBlockBase<ArchetypeDataBlock>.GetBlock(archetypeId)
            ?? throw new InvalidOperationException($"archetype {archetypeId} not found");
        return (category, Clone(archetype));
    }

    // A clone of the archetype the named gear fires with: a pair's shared stat source.
    internal static ArchetypeDataBlock StatsFrom(string gearName) => ModelSource(Lookup<PlayerOfflineGearDataBlock>(gearName)).Archetype;

    // G.EZ-T145: the guns' damage, shot delay and magazine size again, from the settings as they
    // stand now (the host's while HostLevelSettings holds them). Each archetype was built from the same
    // settings at startup; SetClipSize keeps a full magazine's cost the same share of the reserve.
    internal static void RefreshStats()
    {
        foreach (var gun in Recipes)
            if (gun.ShotDelay != null && gun.ClipSize != null) Refresh(gun.Id, gun.Damage, gun.ShotDelay, gun.ClipSize);
    }

    private static void Refresh(uint id, ConfigEntry<float>? damage, ConfigEntry<float> shotDelay, ConfigEntry<int> clipSize)
    {
        try
        {
            if (!AddedCategories.Contains(id)) return;
            var archetype = GameDataBlockBase<ArchetypeDataBlock>.GetBlock(id);
            if (archetype == null) return;
            if (damage != null) archetype.Damage = damage.Value;
            archetype.ShotDelay = shotDelay.Value;
            SetClipSize(archetype, clipSize.Value);
        }
        catch (Exception e)
        {
            Plugin.Logger.LogWarning($"GTFO.EZ.AbsurdWeapons: couldn't refresh the stats of weapon {id}: {e.Message}");
        }
    }

    // A new magazine size, with the cost of a round scaled to match: a full magazine takes the same
    // share of the slot's reserve as the source gun's did. Left at the source's cost, a gun copied
    // from a 5-round heavy weapon with a 60-100 round magazine spent its whole reserve on one fill.
    internal static void SetClipSize(ArchetypeDataBlock archetype, int clipSize)
    {
        clipSize = Math.Max(1, clipSize);
        if (archetype.DefaultClipSize > 0)
            archetype.CostOfBullet *= (float)archetype.DefaultClipSize / clipSize;
        archetype.DefaultClipSize = clipSize;
    }

    internal static GearCategoryDataBlock CategoryOf(PlayerOfflineGearDataBlock gear)
    {
        var categoryId = CategoryIdOf(gear) ?? throw new InvalidOperationException($"no category in '{gear.name}' gear JSON");
        return GameDataBlockBase<GearCategoryDataBlock>.GetBlock(categoryId)
            ?? throw new InvalidOperationException($"gear category {categoryId} not found");
    }

    // Gives the archetype the gun's id and name, points every fire mode of a copy of `sourceCategory` at
    // it, and registers both with the model's gear.
    internal static void Register(string name, uint id, ArchetypeDataBlock archetype, GearCategoryDataBlock sourceCategory,
        PlayerOfflineGearDataBlock modelGear, string description)
    {
        var added = WeaponRegistrar.Register(name, id, sourceCategory, sourceCategory.persistentID, modelGear, description,
            "archetype, category and gear", (category, blockName) =>
            {
                archetype.persistentID = id;
                archetype.name = blockName;
                archetype.PublicName = new LocalizedText { Id = 0, UntranslatedText = ModdedName.Mark(name) };
                // No gun of ours charges up before firing or cools down after: a stat source like the Omneco
                // LRG HEL (the Plasma Pistol/Rifle's) carries a charge-up that would otherwise come along.
                archetype.SpecialChargetupTime = 0f;
                archetype.SpecialCooldownTime = 0f;
                // Whichever fire mode the model's gear asks for, it gets this archetype.
                category.SemiArchetype = id;
                category.BurstArchetype = id;
                category.AutoArchetype = id;
                category.SemiBurstArchetype = id;
                GameDataBlockBase<ArchetypeDataBlock>.AddBlock(archetype, -1);
            });
        if (added) GunArchetypes.Add(id);
    }
}
