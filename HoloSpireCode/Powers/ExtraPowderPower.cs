using HoloSpire.HoloSpireCode.Marine.Cards;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class ExtraPowderPower : HoloSpirePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<BulletMarine>(), HoverTipFactory.FromCard<CannonBallMarine>()];

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? card, CardPlay? cardPlay)
    {
        if (Owner != dealer)
        {
            return 0;
        }
        if (!props.IsPoweredAttack())
        {
            return 0;
        }
        if (card == null)
        {
            return 0;
        }
        if (card.GetType() == typeof(BulletMarine) || card.GetType() == typeof(CannonBallMarine))
        {
            return 0;
        }
        return Amount;
    }
}
