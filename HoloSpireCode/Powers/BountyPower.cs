using HoloSpire.HoloSpireCode.Character;
using HoloSpire.HoloSpireCode.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class BountyPower : PowerMarine
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("BountyAmount", 0), new StringVar("MoneyOwner", "Houshou Marine")];

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        DisplayAmountChanged += UpdateBountyAmount;
        UpdateBountyAmount();

        if (applier != null && applier.Name != HoushouMarine.CharacterId)
            ((StringVar)DynamicVars["MoneyOwner"]).StringValue = applier.Name;

        return Task.CompletedTask;
    }

    private int CalculateBounty()
    {
        bool hasDoubleTrouble = Applier?.Player?.GetRelic<DoubleTroubleMarine>() != null;
        return hasDoubleTrouble ? Amount * 2 : Amount;
    }

    private void UpdateBountyAmount()
    {
        int bounty = CalculateBounty();
        DynamicVars["BountyAmount"].BaseValue = bounty;
        DynamicVars["BountyAmount"].PreviewValue = bounty;
    }

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (wasRemovalPrevented || creature != Owner) return;

        var player = Applier?.Player;
        if (player == null) return;

        int bounty = CalculateBounty();
        await PlayerCmd.GainGold(bounty, player);
        await MarineCmd.GainedGoldFromBounty(choiceContext, player, creature, bounty);
    }
}