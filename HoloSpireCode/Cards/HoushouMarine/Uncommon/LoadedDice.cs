using BaseLib.Abstracts;

using HoloSpire.HoloSpireCode.Powers;
using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class LoadedDiceMarine() : CardMarine(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self, 15)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<BulletMarine>()];

    protected override void OnUpgradeMarine()
    {
        MarineCmd.UpgradeCostBy(-5);
    }

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BulletFreeDoubleDamagePower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }
}