using HoloSpire.HoloSpireCode.Marine.Cards;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;

namespace HoloSpire.HoloSpireCode.Powers;

public sealed class CannonBallNextTurnPower : HoloSpirePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<CannonBallMarine>()];

    public override async Task AfterEnergyReset(Player player)
    {
        if (player == base.Owner.Player)
        {
            await CannonBallMarine.CreateInHand(player, player.Creature.CombatState!);
            await PowerCmd.Remove(this);
        }
    }
}
