using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Intents;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Patches;

[HarmonyPatch(typeof(NIntent), nameof(NIntent.UpdateVisuals))]
public static class NIntentLabelPatch
{
    [HarmonyPostfix]
    private static void MegaCritWhyUseAnEmptyStringWhenGetIntentLabelAlreadyProvidesFormatEmpty(NIntent __instance)
    {
        if (__instance._intent is not ITargetedIntent) return;

        __instance._valueLabel.Text =
            __instance._intent.GetIntentLabel(__instance._targets, __instance._owner).GetFormattedText();
    }
}