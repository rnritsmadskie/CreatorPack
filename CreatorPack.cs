using System.Collections.Generic;
using System.Linq;
using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.ModOptions;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Data;
using Il2CppAssets.Scripts.Unity;
using Il2CppAssets.Scripts.Unity.Player;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(CreatorPack.CreatorPackMod), "Creator Pack", "1.0.0", "@Real-BananaMC")]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace CreatorPack;

public class CreatorPackMod : BloonsTD6Mod
{
    private const int Amount = 1000000;

    private static readonly ModSettingHotkey CashKey = new(KeyCode.F7)
    {
        displayName = "Add $1,000,000 In-Game Cash"
    };

    private static readonly ModSettingHotkey MonkeyMoneyKey = new(KeyCode.F8)
    {
        displayName = "Add 1,000,000 Monkey Money"
    };

    private static readonly ModSettingHotkey TrophiesKey = new(KeyCode.F9)
    {
        displayName = "Add 1,000,000 Trophies"
    };

    private static readonly ModSettingHotkey InstasKey = new(KeyCode.F10)
    {
        displayName = "Add 1,000,000 of Every Insta-Monkey"
    };

    private static readonly ModSettingHotkey PowersKey = new(KeyCode.F11)
    {
        displayName = "Add 1,000,000 of Every Power"
    };

    private static readonly ModSettingHotkey UnlockAllKey = new(KeyCode.F12)
    {
        displayName = "Unlock Everything (Towers, Heroes, Skins, MK, Store, Maps)"
    };

    public override void OnUpdate()
    {
        // F7: Add $1,000,000 cash in an active match
        if (CashKey.JustPressed() && InGame.instance != null && InGame.instance.bridge != null)
        {
            InGame.instance.AddCash(Amount);
            MelonLogger.Msg($"[Creator Pack] Added ${Amount:N0} in-game cash.");
        }

        var player = Game.instance?.GetBtd6Player();
        if (player?.Data == null) return;

        // F8: Add 1,000,000 Monkey Money
        if (MonkeyMoneyKey.JustPressed())
        {
            player.Data.monkeyMoney.Value += Amount;
            player.Save();
            MelonLogger.Msg($"[Creator Pack] Added {Amount:N0} Monkey Money.");
        }

        // F9: Add 1,000,000 Trophies
        if (TrophiesKey.JustPressed())
        {
            player.GainTrophies(Amount, "event", null);
            player.Save();
            MelonLogger.Msg($"[Creator Pack] Added {Amount:N0} Trophies.");
        }

        // F10: Add 1,000,000 of every Insta-Monkey
        if (InstasKey.JustPressed())
        {
            foreach (var towerName in GetBaseTowerIds())
            {
                AddAllInstasForTower(player, towerName, Amount);
            }
            player.Save();
            MelonLogger.Msg($"[Creator Pack] Added {Amount:N0} of every Insta-Monkey.");
        }

        // F11: Add 1,000,000 of every Power
        if (PowersKey.JustPressed())
        {
            foreach (var power in Game.instance.model.powers)
            {
                if (string.IsNullOrEmpty(power?.name)) continue;
                player.AddPower(power.name, Amount);
            }
            player.Save();
            MelonLogger.Msg($"[Creator Pack] Added {Amount:N0} of every Power.");
        }

        // F12: Unlock Everything
        if (UnlockAllKey.JustPressed())
        {
            UnlockEverything(player);
            player.Save();
            MelonLogger.Msg("[Creator Pack] Unlocked all Towers, Heroes, Skins, Monkey Knowledge, Trophy Store items, and Maps!");
        }
    }

    private static IEnumerable<string> GetBaseTowerIds()
    {
        return Game.instance.model.towers
            .Where(t => t != null && !t.IsHero() && !t.isSubTower && !t.isPowerTower && !string.IsNullOrEmpty(t.baseId))
            .Select(t => t.baseId)
            .Distinct();
    }

    private static void UnlockEverything(Btd6Player player)
    {
        var model = Game.instance.model;

        // 1. Unlock all base towers + grant 10,000,000 XP
        foreach (var towerName in GetBaseTowerIds())
        {
            if (!player.Data.unlockedTowers.Contains(towerName))
                player.Data.unlockedTowers.Add(towerName);

            player.AddTowerXP(towerName, 10000000);
        }

        // 2. Unlock all tower upgrades & Paragons
        foreach (var upgrade in model.upgrades)
        {
            if (!string.IsNullOrEmpty(upgrade?.name) && !player.Data.acquiredUpgrades.Contains(upgrade.name))
            {
                player.Data.acquiredUpgrades.Add(upgrade.name);
            }
        }

        // 3. Unlock all Heroes
        foreach (var tower in model.towers)
        {
            if (tower != null && tower.IsHero() && !string.IsNullOrEmpty(tower.baseId))
            {
                if (!player.Data.unlockedHeroes.Contains(tower.baseId))
                    player.Data.unlockedHeroes.Add(tower.baseId);
            }
        }

        // 4. Unlock all Hero Skins
        if (GameData.Instance?.skinsData?.SkinList?.items != null)
        {
            foreach (var skin in GameData.Instance.skinsData.SkinList.items)
            {
                if (!string.IsNullOrEmpty(skin?.name) && !player.Data.unlockedTowerSkins.Contains(skin.name))
                {
                    player.Data.unlockedTowerSkins.Add(skin.name);
                }
            }
        }

        // 5. Unlock all Monkey Knowledge & grant extra MK points
        player.Data.knowledgePoints.Value += 200;
        foreach (var knowledge in model.allKnowledge)
        {
            if (!string.IsNullOrEmpty(knowledge?.name) && !player.Data.acquiredKnowledge.Contains(knowledge.name))
            {
                player.Data.acquiredKnowledge.Add(knowledge.name);
            }
        }

        // 6. Unlock all Trophy Store cosmetics
        if (GameData.Instance?.trophyStoreItems?.storeItems != null)
        {
            foreach (var item in GameData.Instance.trophyStoreItems.storeItems)
            {
                if (!string.IsNullOrEmpty(item?.name))
                {
                    player.AddTrophyStoreItem(item.name);
                }
            }
        }

        // 7. Unlock all Maps
        if (GameData.Instance?.mapSet?.Maps?.items != null)
        {
            foreach (var map in GameData.Instance.mapSet.Maps.items)
            {
                if (!string.IsNullOrEmpty(map?.id))
                {
                    player.UnlockMap(map.id);
                }
            }
        }
    }

    private static void AddAllInstasForTower(Btd6Player player, string towerName, int count)
    {
        for (int t0 = 0; t0 <= 5; t0++)
        {
            for (int t1 = 0; t1 <= 5; t1++)
            {
                for (int t2 = 0; t2 <= 5; t2++)
                {
                    int nonZeroPaths = (t0 > 0 ? 1 : 0) + (t1 > 0 ? 1 : 0) + (t2 > 0 ? 1 : 0);
                    int highTierPaths = (t0 > 2 ? 1 : 0) + (t1 > 2 ? 1 : 0) + (t2 > 2 ? 1 : 0);

                    if (nonZeroPaths <= 2 && highTierPaths <= 1)
                    {
                        player.AddInstaTower(towerName, new[] { t0, t1, t2 }, count);
                    }
                }
            }
        }
    }
}
