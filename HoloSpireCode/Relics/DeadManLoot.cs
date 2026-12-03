using HoloSpire.HoloSpireCode.Resources;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace HoloSpire.HoloSpireCode.Relics;

public sealed class DeadManLootMarine : RelicMarine
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        PirateCoin.CoinIconVar,
        new GoldVar(10),
        new DynamicVar("Coins", 20)
    ];

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature target, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (target.Side != Owner.Creature.Side)
        {
            Flash();
            await MarineCmd.CoinModify(choiceContext, Owner, DynamicVars["Coins"].IntValue, null);
            await PlayerCmd.GainGold(DynamicVars.Gold.BaseValue, Owner);
        }
    }
}