using HoloSpire.HoloSpireCode.Marine.Cards;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace HoloSpire.HoloSpireCode.Relics;

public sealed class BottomlessMagazineMarine : RelicMarine
{
    private int _cardsPlayedThisTurn;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override bool ShowCounter
    {
        get
        {
            if (CombatManager.Instance.IsInProgress)
            {
                return CardsPlayedThisTurn < DynamicVars.Cards.IntValue;
            }
            return false;
        }
    }

    public override int DisplayAmount => CardsPlayedThisTurn;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    private int CardsPlayedThisTurn
    {
        get
        {
            return _cardsPlayedThisTurn;
        }
        set
        {
            AssertMutable();
            _cardsPlayedThisTurn = value;
            UpdateDisplay();
        }
    }

    private void UpdateDisplay()
    {
        int intValue = DynamicVars.Cards.IntValue;
        Status = (CardsPlayedThisTurn == intValue - 1) ? RelicStatus.Active : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
    }

    public override bool TryModifyEnergyCostInCombatLate(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (!ShouldModifyCost(card))
        {
            return false;
        }
        modifiedCost = 0m;
        return true;
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(Owner.Creature))
        {
            return Task.CompletedTask;
        }
        CardsPlayedThisTurn = 0;
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!CombatManager.Instance.IsInProgress)
        {
            return Task.CompletedTask;
        }
        if (cardPlay.IsAutoPlay)
        {
            return Task.CompletedTask;
        }
        if (cardPlay.Card.Owner != Owner)
        {
            return Task.CompletedTask;
        }
        if (cardPlay.Card is not BulletMarine)
        {
            return Task.CompletedTask;
        }
        CardsPlayedThisTurn++;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom _)
    {
        CardsPlayedThisTurn = 0;
        return Task.CompletedTask;
    }

    private bool ShouldModifyCost(CardModel card)
    {
        if (!CombatManager.Instance.IsInProgress)
        {
            return false;
        }
        if (card is not BulletMarine)
        {
            return false;
        }
        if (card.Owner.Creature != Owner.Creature)
        {
            return false;
        }
        if (CardsPlayedThisTurn != DynamicVars.Cards.BaseValue)
        {
            return false;
        }
        bool flag;
        switch (card.Pile?.Type)
        {
            case PileType.Hand:
            case PileType.Play:
                flag = true;
                break;
            default:
                flag = false;
                break;
        }
        if (!flag)
        {
            return false;
        }
        return true;
    }
}