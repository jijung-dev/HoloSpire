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

    protected override void OnUpgrade()
    {
        MarineCmd.UpgradeCostBy(-5, this);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BulletFreeDoubleDamagePower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        await MarineCmd.CoinModify(choiceContext, Owner, -MarineCmd.GetCost(this), this);
    }
}