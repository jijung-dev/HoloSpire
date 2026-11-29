using HoloSpire.HoloSpireCode.Marine.Cards;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class CoveringFirePower : PowerMarine
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != Owner)
            return;

        if (!props.IsPoweredAttack())
            return;

        if (result.UnblockedDamage <= 0)
            return;

        if (cardSource == null)
            return;

        if (cardSource.GetType() != typeof(BulletMarine) && cardSource.GetType() != typeof(CannonBallMarine))
            return;

        Flash();
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
    }
}
