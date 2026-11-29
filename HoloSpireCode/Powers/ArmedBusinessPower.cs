using HoloSpire.HoloSpireCode.Marine.Cards;
using HoloSpire.HoloSpireCode.Resources;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class ArmedBusinessPower : PowerMarine
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<DynamicVar> CanonicalVars => PirateCoin.CoinIconVar;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<BulletMarine>(), HoverTipFactory.FromCard<CannonBallMarine>()];


    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (cardSource != null && (cardSource.GetType() == typeof(BulletMarine) || cardSource.GetType() == typeof(CannonBallMarine)))
            if (dealer == Owner && props.IsPoweredAttack() && result.UnblockedDamage > 0)
            {
                await MarineCmd.CoinModify(choiceContext, dealer.Player!, Amount, null);
            }
    }
}
