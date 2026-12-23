using AjamaEurekaOrthos.AjamaEurekaOrthosCode.Acts;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;

namespace AjamaEurekaOrthos.AjamaEurekaOrthosCode.Patches;

[HarmonyPatch(typeof(NMapScreen), nameof(NMapScreen.ToCenterAnchoredPosition))]
public static class MapNodePlacementPatch
{
    [HarmonyPrefix]
    private static void MoveToTheRightPrefix(ref Vector2 layoutPosition)
    {
        if (NRun.Instance?._state.Act is not EurekaOrthos) return;
        layoutPosition += new Vector2(54, 0);
    }
}