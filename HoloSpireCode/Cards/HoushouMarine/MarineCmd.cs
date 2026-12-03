using System.Diagnostics.CodeAnalysis;

using BaseLib.Abstracts;

using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

public static class MarineCmd
{
    private static readonly AsyncLocal<CardModel?> _currentCard = new();

    public static CardModel? CurrentCard => _currentCard.Value;

    internal static IDisposable BeginCard(CardModel card)
    {
        var previous = _currentCard.Value;
        _currentCard.Value = card;
        return new Scope(() => _currentCard.Value = previous);
    }

    private sealed class Scope(Action onDispose) : IDisposable
    {
        public void Dispose() => onDispose();
    }

    public static void AddThisCombat(int amount)
    {
        var card = CurrentCard;
        if (card == null) return;
        AddThisCombat(amount, card);
    }
    public static void UpgradeCostBy(int amount)
    {
        var card = CurrentCard;
        if (card == null) return;
        UpgradeCostBy(amount, card);
    }
    public static void UpgradeCostBy(int amount, CardModel card)
    {
        CustomResources<PirateCoin>.Cost(card)?.UpgradeCostBy(amount);
    }
    public static void AddThisCombat(int amount, CardModel card)
    {
        CustomResources<PirateCoin>.Cost(card)?.AddThisCombat(amount);
    }
    public static int GetCost(CardModel card)
    {
        return CustomResources<PirateCoin>.Cost(card)?.Base ?? 0;
    }
    public static bool HasCost(CardModel card)
    {
        return CustomResources<PirateCoin>.Cost(card) is not null ? true : false;
    }
    public static int GetCoinSpent(CardPlay cardPlay)
    {
        return CustomResources<PirateCoin>.AmountSpent(cardPlay);
    }
    public static async Task CoinModify(PlayerChoiceContext choiceContext, Player owner, int amount, CardModel? cardSource)
    {
        if (!CombatManager.Instance.IsOverOrEnding)
        {
            if (amount > 0)
                CustomResources<PirateCoin>.Get(owner.PlayerCombatState!).ModifyAmount(amount);

            ICombatState? combatState = owner.Creature.CombatState;
            IRunState? runState = owner.RunState;
            HoloCombatHistory.PiratesCoinModified(combatState!, amount, owner, cardSource);
            await HooksMarine.OnCoinModified(runState!, combatState, choiceContext, owner, cardSource, amount);
        }
    }
    public static async Task GainedGoldFromBounty(PlayerChoiceContext choiceContext, Player owner, Creature? bountySource, int amount)
    {
        if (!CombatManager.Instance.IsOverOrEnding)
        {
            ICombatState? combatState = owner.Creature.CombatState;
            IRunState? runState = owner.RunState;
            await HooksMarine.OnGoldGainFromBounty(runState!, combatState, choiceContext, owner, bountySource, amount);
        }
    }
    public static int GetCoinAmount(PlayerCombatState playerCombatState)
    {
        return CustomResources<PirateCoin>.Get(playerCombatState).Amount;
    }
    public static bool TryGetCoinAmount(PlayerCombatState? playerCombatState, [NotNullWhen(true)] out int? amount)
    {
        amount = null;
        if (CustomResources<PirateCoin>.TryGet(playerCombatState, out PirateCoin? coin))
        {
            amount = coin.Amount;
            return true;
        }
        else
        {
            return false;
        }
    }
}