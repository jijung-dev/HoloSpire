using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace HoloSpire.HoloSpireCode.Relics;

public sealed class GoldenRemedyMarine : RelicMarine
{
    public bool _isActivating;

    public int _goldSpent;

    public override bool ShowCounter => true;

    public override int DisplayAmount
    {
        get
        {
            if (!IsActivating)
            {
                return GoldSpent % DynamicVars.Gold.IntValue;
            }

            return DynamicVars.Gold.IntValue;
        }
    }

    public bool IsActivating
    {
        get
        {
            return _isActivating;
        }
        set
        {
            AssertMutable();
            _isActivating = value;
            UpdateDisplay();
        }
    }

    [SavedProperty]
    public int GoldSpent
    {
        get
        {
            return _goldSpent;
        }
        set
        {
            AssertMutable();
            _goldSpent = value;
            UpdateDisplay();
        }
    }

    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        PirateCoin.CoinIconVar,
        new GoldVar(100),
        new HealVar(10),
        new DynamicVar("Coins", 10)
    ];

    public void UpdateDisplay()
    {
        if (IsActivating)
        {
            Status = RelicStatus.Normal;
        }
        else
        {
            int intValue = DynamicVars.Gold.IntValue;
            Status = (GoldSpent == intValue - 1) ? RelicStatus.Active : RelicStatus.Normal;
        }

        InvokeDisplayAmountChanged();
    }
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, ICombatState combatState)
    {
        if (player == Owner && Owner.PlayerCombatState!.TurnNumber <= 1)
        {
            Flash();
            await MarineCmd.CoinModify(choiceContext, Owner, DynamicVars["Coins"].IntValue, null);
        }
    }

    public override async Task AfterItemPurchased(Player player, MerchantEntry itemPurchased, int goldSpent)
    {
        if (player == Owner)
        {
            GoldSpent += goldSpent;
            if (GoldSpent >= DynamicVars.Gold.IntValue)
            {
                _ = TaskHelper.RunSafely(DoActivateVisuals());
                await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
                GoldSpent %= DynamicVars.Gold.IntValue;
            }

            InvokeDisplayAmountChanged();
        }
    }

    public async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Cmd.Wait(1f);
        IsActivating = false;
    }
}