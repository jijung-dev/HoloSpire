using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class GoldenFlurryMarine() : CardMarine(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy, 10)
{
    protected override bool HasXCoinCost => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4, ValueProp.Move)];

    protected override void OnUpgradeMarine()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
    }

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int spent = MarineCmd.GetCoinSpent(cardPlay);
        int amount = spent / 10;

        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(amount).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
    }
}