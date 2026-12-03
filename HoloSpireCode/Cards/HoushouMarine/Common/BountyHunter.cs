using BaseLib.Extensions;

using HoloSpire.HoloSpireCode.Powers;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class BountyHunterMarine() : CardMarine(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override bool ShouldGlowGoldInternal => CombatState?.HittableEnemies.Any((Creature e) => e.HasPower<BountyPower>()) ?? false;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<VulnerablePower>(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<BountyPower>()];
    protected override void OnUpgradeMarine() => DynamicVars.Power<VulnerablePower>().UpgradeValueBy(1);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
		await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
		if (cardPlay.Target.HasPower<BountyPower>())
		{
			await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, DynamicVars.Vulnerable.BaseValue, Owner.Creature, this);
		}
    }
}