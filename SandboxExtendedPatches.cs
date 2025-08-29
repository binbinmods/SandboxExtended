using BepInEx;
using BepInEx.Logging;
using BepInEx.Configuration;
using HarmonyLib;
// using static Obeliskial_Essentials.Essentials;
using System;
using static SandboxExtended.Plugin;
using static SandboxExtended.CustomFunctions;
using static SandboxExtended.SandboxExtendedFunctions;
using System.Collections.Generic;
using static Functions;
using UnityEngine;
// using Photon.Pun;
using TMPro;
using System.Linq;
using System.Xml.Serialization;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Diagnostics;
// using Unity.TextMeshPro;

// Make sure your namespace is the same everywhere
namespace SandboxExtended
{

    [HarmonyPatch] // DO NOT REMOVE/CHANGE - This tells your plugin that this is part of the mod

    public class SandboxExtendedPatches
    {
        public static bool devMode = false; //DevMode.Value;
        public static bool bSelectingPerk = false;
        public static bool IsHost()
        {
            return GameManager.Instance.IsMultiplayer() && NetworkManager.Instance.IsMaster();
        }




        // [HarmonyPostfix]
        // [HarmonyPatch(typeof(PerkTree), "CanModify")]
        [HarmonyPostfix]
        [HarmonyPatch(typeof(NPC), "InitData")]
        public static void InitDataPostfix(ref NPC __instance)
        {

            if (!__instance.IsHero)
            {
                __instance.Hp = __instance.HpCurrent = Mathf.RoundToInt(__instance.Hp * GlobalHealthMultiplier.Value);
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Globals), "CreateGameContent")]
        public static void CreateGameContentPostfix(
            )
        {

            Dictionary<string, SubClassData> subclassSource = Traverse.Create(Globals.Instance).Field("_SubClassSource").GetValue<Dictionary<string, SubClassData>>();
            foreach (SubClassData subclass in subclassSource.Values)
            {
                subclass.Hp = Mathf.RoundToInt(subclass.Hp * GlobalHealthMultiplier.Value);
            }
            Traverse.Create(Globals.Instance).Field("_SubClassSource").SetValue(subclassSource);

            Dictionary<string, SubClassData> subclassDict = Traverse.Create(Globals.Instance).Field("_SubClass").GetValue<Dictionary<string, SubClassData>>();
            foreach (SubClassData subclass in subclassDict.Values)
            {
                if (subclass == null) continue;
                subclass.Hp = Mathf.RoundToInt(subclass.Hp * GlobalHealthMultiplier.Value);
            }
            Traverse.Create(Globals.Instance).Field("_Subclass").SetValue(subclassDict);

        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(Character), "DamageWithCharacterBonus")]
        public static void DamageWithCharacterBonusPostfix(
            Character __instance,
            ref int __result,
            int value,
            Enums.DamageType DT,
            Enums.CardClass CC,
            int energyCost = 0,
            int additionalDamage = -1000)
        {
            float modifier = GlobalDamageMultiplier.Value;
            __result = Mathf.RoundToInt(__result * modifier);

        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SteamManager), "SetObeliskScore")]
        public static bool SetObeliskScorePrefix(ref SteamManager __instance, int score, bool singleplayer = true)
        {
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SteamManager), "SetScore")]
        public static bool SetScorePrefix(ref SteamManager __instance, int score, bool singleplayer = true)
        {
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SteamManager), "SetSingularityScore")]
        public static bool SetSingularityScorePrefix(ref SteamManager __instance, int score, bool singleplayer = true)
        {
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SteamManager), "SetObeliskScoreLeaderboard")]
        public static bool SetObeliskScoreLeaderboardPrefix(ref SteamManager __instance, int score, bool singleplayer = true)
        {
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SteamManager), "SetScoreLeaderboard")]
        public static bool SetScoreLeaderboardPrefix(ref SteamManager __instance, int score, bool singleplayer = true)
        {
            return false;
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(SteamManager), "SetSingularityScoreLeaderboard")]
        public static bool SetSingularityScoreLeaderboardPrefix(ref SteamManager __instance, int score, bool singleplayer = true)
        {
            return false;
        }


    }
}