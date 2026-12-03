using BaseLib.Extensions;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class HighStakesGambleMarine() : CardMarine(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<StrengthPower>()];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VulnerablePower>(3), new PowerVar<StrengthPower>(3)];

    protected override void OnUpgradeMarine() => DynamicVars.Power<VulnerablePower>().UpgradeValueBy(-1);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int num = MarineCmd.GetCoinAmount(Owner.PlayerCombatState!);
        if (num > 0)
        {
            await MarineCmd.CoinModify(choiceContext, Owner, num, this);
        }
        await PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, -DynamicVars.Power<StrengthPower>().BaseValue, Owner.Creature, this);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, Owner.Creature, DynamicVars.Power<VulnerablePower>().BaseValue, Owner.Creature, this);
    }
}