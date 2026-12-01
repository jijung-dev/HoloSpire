using HoloSpire.HoloSpireCode.Marine.Cards;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Relics;

public sealed class BangMarine : RelicMarine
{
    private bool _usedThisCombat;

    public override RelicRarity Rarity => RelicRarity.Common;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ExtraDamage", 10)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<BulletMarine>()];

    private bool UsedThisCombat
    {
        get
        {
            return _usedThisCombat;
        }
        set
        {
            AssertMutable();
            _usedThisCombat = value;
        }
    }

    public override Task AfterRoomEntered(AbstractRoom room)
    {
        if (!(room is CombatRoom))
        {
            return Task.CompletedTask;
        }
        UsedThisCombat = false;
        Status = RelicStatus.Active;
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (UsedThisCombat)
        {
            return 0;
        }
        if (!props.IsPoweredAttack())
        {
            return 0;
        }
        if (cardSource == null)
        {
            return 0;
        }
        if (cardSource is not BulletMarine)
        {
            return 0;
        }
        if (dealer != Owner.Creature && cardSource.Owner != Owner)
        {
            return 0;
        }
        return DynamicVars["ExtraDamage"].BaseValue;
    }
    public override Task AfterModifyingDamageAmount(CardModel? cardSource)
    {
        UsedThisCombat = true;
        Flash();
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        UsedThisCombat = false;
        Status = RelicStatus.Normal;
        return Task.CompletedTask;
    }
}