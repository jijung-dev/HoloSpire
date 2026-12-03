using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class BulletFrenzyMarine() : CardMarine(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override bool HasEnergyCostX => true;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<CannonBallMarine>()];
    protected override void OnUpgradeMarine()
    {
    }

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var count = ResolveEnergyXValue();
        if (IsUpgraded)
        {
            count++;
        }
        for (int i = 0; i < count; i++)
        {
            await CannonBallMarine.CreateInHand(Owner, CombatState!);
        }
    }
}