using BaseLib.Extensions;
using HoloSpire.HoloSpireCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class GoldenOpportunityMarine() : CardMarine(0, CardType.Skill, CardRarity.Rare, TargetType.Self, 10)
{
    protected override bool HasXCoinCost => true;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<StrengthPower>(0)];

    protected override void OnUpgradeMarine()
    {
        DynamicVars.Power<StrengthPower>().UpgradeValueBy(1);
    }

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int spent = MarineCmd.GetCoinSpent(cardPlay);
        int strength = (spent / 10) + DynamicVars.Power<StrengthPower>().IntValue;

        if (strength <= 0)
            return;

        await PowerCmd.Apply<GoldenOpportunityPower>(choiceContext, Owner.Creature, strength, Owner.Creature, this);
    }
}