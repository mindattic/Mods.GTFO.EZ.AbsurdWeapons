using System;
using BepInEx.Configuration;
using GameData;
using Localization;
using MindAttic.GTFO.Shared;
using static GTFO.EZ.AbsurdWeapons.DataBlocks;
using static MindAttic.GTFO.Shared.DataBlockCopy;

namespace GTFO.EZ.AbsurdWeapons;

/// <summary>
/// Puts this mod's weapons among the game's own: the one way in for guns, melee weapons and tools.
/// What a weapon is built from is its recipe, beside the weapon itself.
/// </summary>
internal static class WeaponRegistrar
{
    // Runs a weapon's recipe, unless its id is taken. `TArchetype` is the kind of archetype it has.
    internal static void TryAdd<TArchetype>(string name, uint id, ConfigEntry<bool> enabled, Action<string, uint> add)
        where TArchetype : GameDataBlockBase<TArchetype>
    {
        try
        {
            // Registered even when disabled (G.AWPN-T236): every machine in a lobby then holds the
            // same blocks whatever its own config says; Enabled only keeps it out of the loadout.
            InLoadout[id] = () => enabled.Value;
            if (!enabled.Value)
                Plugin.Logger.LogInfo($"GTFO.EZ.AbsurdWeapons: {name} disabled in the config - registered, but left out of the loadout.");
            // Already added by this mod (the game initialized its data again): nothing to do.
            if (AddedCategories.Contains(id) && GameDataBlockBase<GearCategoryDataBlock>.HasBlock(id)) return;
            if (GameDataBlockBase<TArchetype>.HasBlock(id)
                || GameDataBlockBase<GearCategoryDataBlock>.HasBlock(id)
                || GameDataBlockBase<PlayerOfflineGearDataBlock>.HasBlock(id))
            {
                Plugin.Logger.LogError($"GTFO.EZ.AbsurdWeapons: id {id} is already taken by another mod's datablock - not adding the {name}.");
                return;
            }

            add(name, id);
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError($"GTFO.EZ.AbsurdWeapons failed to add the {name}: {e}");
        }
    }

    // Registers a copy of `sourceCategory` and of the model's gear (its JSON re-pointed from
    // `modelCategoryId` at the new category) under the weapon's id and name. `addArchetype`, given the
    // new category and the weapon's block name, points the category at its archetype and registers that
    // first; a tool has none. False when the gear couldn't be re-pointed: nothing is added then.
    internal static bool Register(string name, uint id, GearCategoryDataBlock sourceCategory, uint modelCategoryId,
        PlayerOfflineGearDataBlock modelGear, string description, string blocks, Action<GearCategoryDataBlock, string>? addArchetype = null)
    {
        var gearJson = RewriteGearJson(modelGear.GearJSON, modelCategoryId, id, ModdedName.Mark(name));
        if (gearJson == null)
        {
            Plugin.Logger.LogError($"GTFO.EZ.AbsurdWeapons: couldn't find category {modelCategoryId} in '{modelGear.name}' gear JSON - not adding the {name}.");
            return false;
        }

        // Block names are lookup keys; the display name (which may have spaces) goes in PublicName.
        var blockName = name.Replace(" ", "");
        var category = Clone(sourceCategory);
        category.persistentID = id;
        category.name = blockName;
        // Fresh instances: the cloned PublicName/Description still point at the source weapon's,
        // and editing those would rename it too.
        category.PublicName = new LocalizedText { Id = 0, UntranslatedText = ModdedName.Mark(name) };
        category.Description = new LocalizedText { Id = 0, UntranslatedText = description };

        var gear = Clone(modelGear);
        gear.persistentID = id;
        gear.name = blockName;
        gear.GearJSON = gearJson;

        addArchetype?.Invoke(category, blockName);
        GameDataBlockBase<GearCategoryDataBlock>.AddBlock(category, -1);
        AddedCategories.Add(id);
        GameDataBlockBase<PlayerOfflineGearDataBlock>.AddBlock(gear, -1);

        Plugin.Logger.LogInfo($"GTFO.EZ.AbsurdWeapons added the {name} ({blocks} id {id}).");
        return true;
    }
}
