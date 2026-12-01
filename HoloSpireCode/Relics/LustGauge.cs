using HoloSpire.HoloSpireCode.Resources;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace HoloSpire.HoloSpireCode.Relics;

public sealed class LustGaugeMarine : RelicMarine
{
    private bool _usedThisCombat;
    public bool _isActivating;
    public int _coinSpent;

    public override bool ShowCounter => true;

    public override int DisplayAmount
    {
        get
        {
            if (!IsActivating)
            {
                return CoinSpent % DynamicVars["Coins"].IntValue;
            }

            return DynamicVars["Coins"].IntValue;
        }
    }
    public bool UsedThisCombat
    {
        get
        {
            return _usedThisCombat;
        }
        private set
        {
            if (_usedThisCombat != value)
            {
                AssertMutable();
                _usedThisCombat = value;
            }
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

    public int CoinSpent
    {
        get
        {
            return _coinSpent;
        }
        set
        {
            AssertMutable();
            _coinSpent = value;
            UpdateDisplay();
        }
    }

    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        PirateCoin.CoinIconVar,
        new DynamicVar("Coins", 100),
        new HealVar(4)
    ];

    public void UpdateDisplay()
    {
        if (IsActivating)
        {
            Status = RelicStatus.Normal;
        }
        else
        {
            int intValue = DynamicVars["Coins"].IntValue;
            Status = (CoinSpent == intValue - 1) ? RelicStatus.Active : RelicStatus.Normal;
        }

        InvokeDisplayAmountChanged();
    }
    public override async Task AfterCoinSpent(PlayerChoiceContext choiceContext, CardModel? cardSource, int amount)
    {
        if (UsedThisCombat) return;

        CoinSpent += amount;
        if (CoinSpent >= DynamicVars["Coins"].IntValue)
        {
            _ = TaskHelper.RunSafely(DoActivateVisuals());
            await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
            CoinSpent = 0;
            UsedThisCombat = true;
        }

        InvokeDisplayAmountChanged();
    }

    public async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Cmd.Wait(1f);
        IsActivating = false;
    }
    public override Task AfterRoomEntered(AbstractRoom room)
    {
        if (!(room is CombatRoom))
        {
            return Task.CompletedTask;
        }
        UsedThisCombat = false;
        return Task.CompletedTask;
    }
    public override Task AfterCombatEnd(CombatRoom _)
    {
        UsedThisCombat = false;
        CoinSpent = 0;
        return Task.CompletedTask;
    }
}