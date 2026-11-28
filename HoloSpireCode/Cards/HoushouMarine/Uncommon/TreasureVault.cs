using BaseLib.Abstracts;
using BaseLib.Extensions;

using HoloSpire.HoloSpireCode.Powers;
using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class TreasureVaultMarine() : CardMarine(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<CoinNextTurnPower>(10)];
    protected override void OnUpgrade() => DynamicVars.Power<CoinNextTurnPower>().UpgradeValueBy(5);

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        CustomResources<PirateCoin>.Get(Owner.PlayerCombatState!).ModifyAmount(10);
        await PowerCmd.Apply<CoinNextTurnPower>(choiceContext, cardPlay.Target!, DynamicVars.Power<CoinNextTurnPower>().BaseValue, Owner.Creature, this);
    }
}