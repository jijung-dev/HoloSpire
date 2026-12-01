
using BaseLib.Abstracts;
using BaseLib.BaseLibScenes;
using BaseLib.Utils;

using HarmonyLib;

using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

using MegaCrit.Sts2.addons.mega_text;

namespace HoloSpire.HoloSpireCode.Patches;

public static class PirateCoinXCost
{
    private static readonly SpireField<CardModel, int> Costs = new SpireField<CardModel, int>(() => 1).CopyOnClone();
    public static void SetXCost(this CardModel card, int stepCost)
    {
        if (stepCost <= 0)
            throw new ArgumentOutOfRangeException(nameof(stepCost));

        CustomResources<PirateCoin>.SetXCost(card);

        Costs[card] = stepCost;
    }

    internal static int GetStepCost(CardModel card)
    {
        return Costs[card];
    }
}

[HarmonyPatch(typeof(CustomResourceCost<PirateCoin>), nameof(CustomResourceCost<PirateCoin>.GetAmountToSpend))]
public static class PirateCoinXCostPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        CustomResourceCost<PirateCoin> __instance,
        ref int __result)
    {
        if (!__instance.CostsX)
            return;

        CardModel card = Traverse
            .Create(__instance)
            .Field<CardModel>("_card")
            .Value;

        int stepCost = PirateCoinXCost.GetStepCost(card);

        __result = (__result / stepCost) * stepCost;
    }
}

[HarmonyPatch(typeof(NAdditionalCostDisplay), nameof(NAdditionalCostDisplay.UpdateCostVisual))]
public static class PirateCoinXCostDisplayPatch
{
    [HarmonyPostfix]
    public static void Postfix(NAdditionalCostDisplay __instance, NCard card, ICustomResourceCost cost)
    {
        if (cost is not CustomResourceCost<PirateCoin> || !cost.CostsX || card.Model == null)
            return;

        int stepCost = PirateCoinXCost.GetStepCost(card.Model);

        MegaLabel label = Traverse.Create(__instance).Field<MegaLabel>("_label").Value;
        label.SetTextAutoSize($"{stepCost}X");
    }
}
