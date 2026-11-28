using BaseLib.Abstracts;

using HoloSpire.HoloSpireCode.Powers;
using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

public class LoadedDiceMarine : CardMarine
{
    public LoadedDiceMarine() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        CustomResources<PirateCoin>.SetCanonicalCost(this, 15);
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<BulletMarine>()];

    protected override void OnUpgrade()
    {
        CustomResources<PirateCoin>.Cost(this)?.UpgradeCostBy(-5);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BulletFreeExtraDamagePower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }
}