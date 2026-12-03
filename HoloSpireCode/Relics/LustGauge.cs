using HoloSpire.HoloSpireCode.Resources;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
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
    private bool _isActivating;
    private int _coinSpent;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool ShowCounter => !UsedThisCombat || IsActivating;

    public override int DisplayAmount =>
        IsActivating ? DynamicVars["Coins"].IntValue : CoinSpent;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        PirateCoin.CoinIconVar,
        new DynamicVar("Coins", 100),
        new HealVar(4)
    ];

    public bool UsedThisCombat
    {
        get => _usedThisCombat;
        private set
        {
            AssertMutable();
            _usedThisCombat = value;
            UpdateDisplay();
        }
    }

    public bool IsActivating
    {
        get => _isActivating;
        private set
        {
            AssertMutable();
            _isActivating = value;
            UpdateDisplay();
        }
    }

    public int CoinSpent
    {
        get => _coinSpent;
        private set
        {
            AssertMutable();
            _coinSpent = value;
            UpdateDisplay();
        }
    }

    private void UpdateDisplay()
    {
        bool almostReady = !UsedThisCombat && !IsActivating
            && CoinSpent >= DynamicVars["Coins"].IntValue - 10;

        Status = almostReady ? RelicStatus.Active : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
    }

    public override async Task AfterCoinSpent(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount)
    {
        if (owner != Owner || UsedThisCombat) return;

        CoinSpent += amount;
        if (CoinSpent < DynamicVars["Coins"].IntValue) return;

        // Update state first, so it stays correct even if something below fails
        UsedThisCombat = true;
        CoinSpent = 0;

        _ = TaskHelper.RunSafely(DoActivateVisuals());
        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
    }

    private async Task DoActivateVisuals()
    {
        IsActivating = true;
        Flash();
        await Cmd.Wait(1f);
        IsActivating = false;
    }

    public override Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is CombatRoom) Reset();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        Reset();
        return Task.CompletedTask;
    }

    private void Reset()
    {
        UsedThisCombat = false;
        CoinSpent = 0;
    }
}