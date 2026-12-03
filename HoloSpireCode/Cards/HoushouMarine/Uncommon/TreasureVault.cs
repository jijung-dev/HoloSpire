using BaseLib.Extensions;

using HoloSpire.HoloSpireCode.Powers;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class TreasureVaultMarine() : CardMarine(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<CoinNextTurnPower>(10)];
    protected override void OnUpgradeMarine() => DynamicVars.Power<CoinNextTurnPower>().UpgradeValueBy(5);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await MarineCmd.CoinModify(choiceContext, Owner, 10, this);
        await PowerCmd.Apply<CoinNextTurnPower>(choiceContext, Owner.Creature, DynamicVars.Power<CoinNextTurnPower>().IntValue, Owner.Creature, this);
    }
}