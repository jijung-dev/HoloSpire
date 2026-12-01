using HoloSpire.HoloSpireCode.Character;
using HoloSpire.HoloSpireCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class BountyPower : PowerMarine
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("BountyAmount", 0), new StringVar("MoneyOwner", "Houshou Marine")];
    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        int bounty = Amount;

        var doubleTrouble = applier?.Player?.GetRelic<DoubleTroubleMarine>() ?? null;
        if (doubleTrouble != null)
        {
            bounty *= 2;
        }

        DynamicVars["BountyAmount"].BaseValue = bounty;
        DynamicVars["BountyAmount"].PreviewValue = bounty;
        DisplayAmountChanged += UpdateBountyAmount;
        UpdateBountyAmount();

        if (applier != null && applier.Name != HoushouMarine.CharacterId)
        {
            ((StringVar)DynamicVars["MoneyOwner"]).StringValue = applier.Name;
        }
        return Task.CompletedTask;
    }
    private void UpdateBountyAmount()
    {
        int bounty = Amount;
        
        var doubleTrouble = Applier?.Player?.GetRelic<DoubleTroubleMarine>() ?? null;
        if (doubleTrouble != null)
        {
            bounty *= 2;
        }

        DynamicVars["BountyAmount"].BaseValue = bounty;
        DynamicVars["BountyAmount"].PreviewValue = bounty;
    }
    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (wasRemovalPrevented || creature != Owner || Applier == null || Applier.Player == null) return;
        await PlayerCmd.GainGold(Amount, Applier.Player);
        await MarineCmd.GainedGoldFromBounty(choiceContext, Applier.Player, creature, Amount);
    }
    protected override bool IsVisibleInternal => LocalContext.IsMe(Applier?.Player);
}
