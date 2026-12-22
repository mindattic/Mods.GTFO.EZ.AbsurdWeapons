using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using GameData;
using HarmonyLib;
using MindAttic.GTFO.Shared;
using static GTFO.EZ.AbsurdWeapons.DataBlocks;
using static MindAttic.GTFO.Shared.DataBlockCopy;

namespace GTFO.EZ.AbsurdWeapons;

/// <summary>
/// Adds this mod's melee weapons as new selectable loadout entries. Each one is three new
/// datablocks registered right after the game loads its own: a melee archetype (stats + which
/// animation/sound set to use), a gear category pointing at it, and an offline-gear entry (what
/// appears in the loadout screen, and which model it carries). Nothing vanilla is modified.
/// What each is built from is its recipe, in the weapon's own file.
/// <list type="bullet">
/// <item>Katana - the Mastaba Fixed Blade with a ~1.85 m blade, wielded like the bat; full-charge dash.</item>
/// <item>Mjolnir - the Santonian Mallet hammer model wielded exactly like the bat.</item>
/// <item>Warhammer - the Kovac Sledgehammer with a giant head: enormous hits and knockback.</item>
/// <item>Shadow Dagger - the Mastaba Fixed Blade as a knife; a fully charged hit makes you unseen for 3 s (StealthSeconds).</item>
/// </list>
/// </summary>
[HarmonyPatch(typeof(GameDataInit), nameof(GameDataInit.Initialize))]
internal static class MeleeInjector
{
    // Fixed rather than "max existing + 1" so every player in a lobby agrees on them - gear syncs
    // by category id. Vanilla uses 1-4 for melee archetypes and two-digit ids for the rest. Each
    // weapon uses the same id for all three of its blocks.
    // 1001 was the Yari (once the Glaive; removed); left unused so old loadouts never pick up a different weapon.
    internal const uint KatanaId = 1002;
    internal const uint MjolnirId = 1003;
    // 1004 was the Rapier (removed); left unused so old loadouts never pick up a different weapon.
    internal const uint WarhammerId = 1005;
    internal const uint ShadowDaggerId = 1006;
    // 1007-1009 were the Wakizashi, Odachi and Tanto (removed); left unused for the same reason.
    // 1010 was the Gravity Hammer (removed); left unused for the same reason.

    // After GTFO.EZ (if installed) has tuned the vanilla weapons, so ours start from its tuned
    // values and EZ - which keys its tuning on vanilla names and ids - never touches ours.
    [HarmonyPostfix]
    [HarmonyAfter(Plugin.GtfoEzGuid)]
    private static void Postfix()
    {
        TryAdd("Katana", KatanaId, WeaponSettings.Katana, KatanaRecipe.Add);
        TryAdd("Mjolnir", MjolnirId, WeaponSettings.Mjolnir, MjolnirRecipe.Add);
        TryAdd("Warhammer", WarhammerId, WeaponSettings.Warhammer, WarhammerRecipe.Add);
        TryAdd("Shadow Dagger", ShadowDaggerId, WeaponSettings.ShadowDagger, ShadowDaggerRecipe.Add);
    }

    private static void TryAdd(string name, uint id, WeaponSettings settings, Action<string, uint> add) =>
        WeaponRegistrar.TryAdd<MeleeArchetypeDataBlock>(name, id, settings.Enabled, (_, _) =>
        {
            add(name, id);

            var archetype = GameDataBlockBase<MeleeArchetypeDataBlock>.GetBlock(id);
            if (archetype == null) return;
            Baselines[id] = new Baseline(archetype);
            ApplyOverrides(archetype, settings);
            ApplyTempo(archetype, id, Baselines[id].AnimationSet);
        });

    // The built-in numbers each weapon's archetype started with (after GTFO.EZ's tuning, before any
    // override), so a host's overrides can be applied over them and later reverted.
    private sealed record Baseline(MeleeArchetypeDataBlock Archetype, float Reach, float LightAttackDamage, float ChargedAttackDamage,
        float LightStaggerMulti, float ChargedStaggerMulti, float ChargedEnvironmentMulti, float AttackSphereRadius, float ChargeSpeedMulti, uint AnimationSet)
    {
        internal Baseline(MeleeArchetypeDataBlock a) : this(a, a.CameraDamageRayLength, a.LightAttackDamage, a.ChargedAttackDamage,
            a.LightStaggerMulti, a.ChargedStaggerMulti, a.ChargedEnvironmentMulti, a.AttackSphereRadius, a.PlayerRunSpeedMultiWhileCharging, a.MeleeAnimationSet) { }

        internal void Restore()
        {
            Archetype.CameraDamageRayLength = Reach;
            Archetype.LightAttackDamage = LightAttackDamage;
            Archetype.ChargedAttackDamage = ChargedAttackDamage;
            Archetype.LightStaggerMulti = LightStaggerMulti;
            Archetype.ChargedStaggerMulti = ChargedStaggerMulti;
            Archetype.ChargedEnvironmentMulti = ChargedEnvironmentMulti;
            Archetype.AttackSphereRadius = AttackSphereRadius;
            Archetype.PlayerRunSpeedMultiWhileCharging = ChargeSpeedMulti;
        }
    }

    private static readonly Dictionary<uint, Baseline> Baselines = new();

    // G.EZ-T146: the melee numbers again from the settings as they stand now (the host's while
    // HostLevelSettings holds them): the built-in values back, then the overrides and attack speeds over them.
    internal static void RefreshStats()
    {
        foreach (var (id, baseline) in Baselines)
        {
            try
            {
                var settings = WeaponSettings.ForCategory(id);
                if (settings == null) continue;
                baseline.Restore();
                ApplyOverrides(baseline.Archetype, settings);
                ApplyTempo(baseline.Archetype, id, baseline.AnimationSet);
            }
            catch (Exception e)
            {
                Plugin.Logger.LogWarning($"GTFO.EZ.AbsurdWeapons: couldn't refresh the melee stats of weapon {id}: {e.Message}");
            }
        }
    }

    // Every non-zero number in the weapon's config section replaces the built-in one.
    private static void ApplyOverrides(MeleeArchetypeDataBlock archetype, WeaponSettings settings)
    {
        static void Set(ConfigEntry<float> entry, Action<float> apply)
        {
            if (entry.Value > 0f) apply(entry.Value);
        }
        Set(settings.Reach, v => archetype.CameraDamageRayLength = v);
        Set(settings.LightAttackDamage, v => archetype.LightAttackDamage = v);
        Set(settings.ChargedAttackDamage, v => archetype.ChargedAttackDamage = v);
        Set(settings.LightStaggerMulti, v => archetype.LightStaggerMulti = v);
        Set(settings.ChargedStaggerMulti, v => archetype.ChargedStaggerMulti = v);
        Set(settings.ChargedEnvironmentMulti, v => archetype.ChargedEnvironmentMulti = v);
        Set(settings.AttackSphereRadius, v => archetype.AttackSphereRadius = v);
        Set(settings.ChargeSpeedMulti, v => archetype.PlayerRunSpeedMultiWhileCharging = v);
    }

    // The weapon gets its own copy of its animation set (id = the weapon's id) with the light
    // attacks' timings - hit, damage window, combo, length - divided by `light`, and the charged
    // swing's release and hit divided by `charged` (not the charge-up, which the full-charge checks
    // time). SwordTempo speeds the animation itself up to match.
    // Called again by RefreshStats: the weapon's own set is then rebuilt in place from the source set.
    private static void ApplyTempo(MeleeArchetypeDataBlock archetype, uint id, uint sourceSetId)
    {
        var light = SwordTempo.SpeedFor(id);
        var charged = SwordTempo.ChargedSpeedFor(id);
        var own = AddedAnimationSets.Contains(id);
        if (light != 1f || charged != 1f || own)
        {
            var source = GameDataBlockBase<MeleeAnimationSetDataBlock>.GetBlock(sourceSetId)
                ?? throw new InvalidOperationException($"melee animation set {sourceSetId} wasn't found");
            MeleeAnimationSetDataBlock set;
            if (own)
                set = GameDataBlockBase<MeleeAnimationSetDataBlock>.GetBlock(id);
            else
            {
                if (GameDataBlockBase<MeleeAnimationSetDataBlock>.HasBlock(id))
                    throw new InvalidOperationException($"melee animation set id {id} is taken by another mod");
                set = Clone(source);
                set.persistentID = id;
                set.name = archetype.name + "_Tempo";
            }
            set.FPAttackMissRight = Faster(source.FPAttackMissRight, light);
            set.FPAttackMissLeft = Faster(source.FPAttackMissLeft, light);
            set.FPAttackHitRight = Faster(source.FPAttackHitRight, light);
            set.FPAttackHitLeft = Faster(source.FPAttackHitLeft, light);
            set.FPAttackChargeUpReleaseLeft = Faster(source.FPAttackChargeUpReleaseLeft, charged);
            set.FPAttackChargeUpReleaseRight = Faster(source.FPAttackChargeUpReleaseRight, charged);
            set.FPAttackChargeUpHitLeft = Faster(source.FPAttackChargeUpHitLeft, charged);
            set.FPAttackChargeUpHitRight = Faster(source.FPAttackChargeUpHitRight, charged);
            if (!own)
            {
                GameDataBlockBase<MeleeAnimationSetDataBlock>.AddBlock(set, -1);
                AddedAnimationSets.Add(id);
                archetype.MeleeAnimationSet = id;
            }
        }
        SwordTempo.Baked(id, light, charged); // only once the timings really are at this pace
    }

    private static readonly HashSet<uint> AddedAnimationSets = new();

    private static MeleeAnimationSetDataBlock.MeleeAttackData Faster(MeleeAnimationSetDataBlock.MeleeAttackData data, float speed)
    {
        // Each timing is stored twice - in seconds (AttackHitTime, ...) and in frames
        // (m_attackHitFrameTime, ...) - and the native AttackHitFrameTime-style properties read and
        // write those same frame fields. So: scale the seconds and m_ frame fields, each once, from
        // the original values, and leave the native properties alone.
        var copy = CopyObject(data);
        var timings = new System.Collections.Generic.List<(System.Reflection.PropertyInfo Property, float Value)>();
        foreach (var property in typeof(MeleeAnimationSetDataBlock.MeleeAttackData).GetProperties())
        {
            if (property.PropertyType != typeof(float) || !property.CanWrite || !property.Name.EndsWith("Time")) continue;
            if (property.Name.EndsWith("FrameTime") && !property.Name.StartsWith("m_")) continue;
            timings.Add((property, (float)property.GetValue(copy)!));
        }
        foreach (var (property, value) in timings) property.SetValue(copy, Formulas.ScaledTiming(value, speed));
        return copy;
    }

    // Gives the cloned archetype the weapon's id and name and registers it with a copy of `sourceCategory`
    // and the model's gear (re-pointed at the new category).
    internal static void Register(string name, uint id, MeleeArchetypeDataBlock archetype, GearCategoryDataBlock sourceCategory,
        uint modelCategoryId, PlayerOfflineGearDataBlock modelGear, string description) =>
        WeaponRegistrar.Register(name, id, sourceCategory, modelCategoryId, modelGear, description,
            "archetype, category and gear", (category, blockName) =>
            {
                archetype.persistentID = id;
                archetype.name = blockName;
                archetype.PublicName = ModdedName.Mark(name);
                category.name = "Melee" + blockName;
                category.MeleeArchetype = id;
                GameDataBlockBase<MeleeArchetypeDataBlock>.AddBlock(archetype, -1);
            });
}
