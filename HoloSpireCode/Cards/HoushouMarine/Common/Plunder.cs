using BaseLib.Abstracts;
using BaseLib.Extensions;

using HoloSpire.HoloSpireCode.Powers;
using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class PlunderMarine() : CardMarine(0, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<BountyPower>(2), new PowerVar<VulnerablePower>(1), new DynamicVar("Coin", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VulnerablePower>()];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgrade()
    {
        DynamicVars["Coin"].UpgradeValueBy(5);
        DynamicVars.Power<VulnerablePower>().UpgradeValueBy(1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        CustomResources<PirateCoin>.Get(Owner.PlayerCombatState!).ModifyAmount(DynamicVars["Coin"].IntValue);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, DynamicVars.Power<VulnerablePower>().BaseValue, Owner.Creature, this);
    }
}