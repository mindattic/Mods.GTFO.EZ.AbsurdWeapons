using BepInEx.Configuration;
using GameData;
using UnityEngine;
using static GTFO.EZ.AbsurdWeapons.DataBlocks;
using static GTFO.EZ.AbsurdWeapons.GunInjector;
using static MindAttic.GTFO.Shared.DataBlockCopy;

namespace GTFO.EZ.AbsurdWeapons;

/// <summary>What the Plasma Pistol and Rifle are built from: both share one set of stats, the model only decides the look and hold.</summary>
internal static class PlasmaRecipe
{
    private const string Description = "Rapid-fire blue plasma, straight out of Doom: no recoil, no homing, just a stream of energy that shocks whatever it hits.";

    internal static ConfigEntry<float> Damage = null!, ShotDelay = null!;
    internal static ConfigEntry<int> ClipSize = null!;
    internal static ConfigEntry<bool> PistolEnabled = null!, RifleEnabled = null!;

    internal static void Bind(ConfigFile config)
    {
        Damage = config.Bind("Plasma Guns", "Damage", 22.5f, "Average damage per ball (it's actually rolled, 5 x 1d8).");
        ShotDelay = config.Bind("Plasma Guns", "ShotDelay", 3f / 35f, "Seconds between balls (Doom: one every 3 tics, ~11.7 a second).");
        ClipSize = config.Bind("Plasma Guns", "ClipSize", 100, "Magazine size.");
        PistolEnabled = config.Bind("Plasma Guns", "Plasma Pistol Enabled", true, "Adds the Plasma Pistol (main slot) to the loadout screen (it stays registered either way, so lobbies agree on which weapons exist).");
        RifleEnabled = config.Bind("Plasma Guns", "Plasma Rifle Enabled", true, "Adds the Plasma Rifle (special slot) to the loadout screen (it stays registered either way, so lobbies agree on which weapons exist).");
    }

    internal static GunRecipe[] Guns => new GunRecipe[]
    {
        new("Plasma Pistol", PlasmaPistolId, PistolEnabled, (name, id) => Add(name, id, "Autopistol staggering"), Damage, ShotDelay, ClipSize), // Raptus Steigro, main slot
        new("Plasma Rifle", PlasmaRifleId, RifleEnabled, (name, id) => Add(name, id, "HELRifleSemi"), Damage, ShotDelay, ClipSize),            // Omneco LRG, special slot
    };

    // A Doom plasma gun on the given model (gear block name): forced full-auto, no recoil. Damage is
    // rolled per ball (SeekerKind.Plasma, 5 x 1d8); 22.5 is that roll's average, for the loadout
    // screen. Stats come from the Omneco LRG for both plasma guns.
    private static void Add(string name, uint id, string model)
    {
        var gear = Lookup<PlayerOfflineGearDataBlock>(model);
        gear = WithHold(gear, AddLowHold(name, id, gear));
        var archetype = StatsFrom("HELRifleSemi");
        archetype.FireMode = eWeaponFireMode.Auto;
        archetype.ShotgunBulletCount = 1;
        archetype.Damage = Damage.Value;
        archetype.ShotDelay = ShotDelay.Value;
        SetClipSize(archetype, ClipSize.Value);
        archetype.ShellCasingSize = 0f; // plasma, not bullets: no brass ejected
        archetype.HipFireSpread = 0f;   // extremely tight grouping: every ball goes exactly where the crosshair is
        archetype.AimSpread = 0f;
        archetype.RecoilDataID = AddKicklessRecoil(name, id, archetype.RecoilDataID);
        Register(name, id, archetype, CategoryOf(gear), gear, Description);
    }

    // The model's own first-person hold carried lower and tipped up to the crosshair, so what it
    // fires (the plasma balls) shows above it on screen. Registered at the gun's id; null (keep the
    // model's) if that id is taken or the model has no hold.
    private static uint? AddLowHold(string name, uint id, PlayerOfflineGearDataBlock gear)
    {
        var sourceId = GearJson.Component(gear.GearJSON, 4);
        var source = sourceId.HasValue ? GameDataBlockBase<ItemFPSSettingsDataBlock>.GetBlock(sourceId.Value) : null;
        if (source == null || GameDataBlockBase<ItemFPSSettingsDataBlock>.HasBlock(id))
        {
            Plugin.Logger.LogWarning($"GTFO.EZ.AbsurdWeapons: couldn't hold the {name} low - it keeps its model's hold.");
            return null;
        }
        var low = Clone(source);
        low.persistentID = id;
        low.name = name.Replace(" ", "") + "_Low";
        low.localPosHip += new Vector3(0.02f, -0.12f, 0f);
        low.localPosZoom += new Vector3(0.04f, -0.1f, 0f);
        low.localRotHip += new Vector3(-4f, 0f, 0f);
        low.localRotZoom += new Vector3(-3f, 0f, 0f);
        GameDataBlockBase<ItemFPSSettingsDataBlock>.AddBlock(low, -1);
        return id;
    }
}
