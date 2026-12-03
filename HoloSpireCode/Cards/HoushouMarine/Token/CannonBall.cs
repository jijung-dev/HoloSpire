using BaseLib.Utils;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

[Pool(typeof(TokenCardPool))]
public class CannonBallMarine() : CardMarine(1, CardType.Attack, CardRarity.Token, TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3, ValueProp.Move),
        new CalculationBaseVar(0),
        new CalculationExtraVar(1),
        new CalculatedVar("CalculatedCannonBall").WithMultiplier((CardModel card, Creature? _) => Enumerable.Count(PileType.Exhaust.GetPile(card.Owner).Cards, (CardModel c) => c is CannonBallMarine))
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override void OnUpgradeMarine() => DynamicVars.Damage.UpgradeValueBy(1);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Attack", Owner.Character.AttackAnimDelay);

        int num = (int)((CalculatedVar)DynamicVars["CalculatedCannonBall"]).Calculate(Owner.Creature);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .TargetingAllOpponents(CombatState!)
            .WithHitCount(num)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
    public static async Task<CardModel?> CreateInHand(Player owner, ICombatState combatState, Player? creator = null)
    {
        return (await CreateInHand(owner, 1, combatState, creator)).FirstOrDefault();
    }
    public static async Task<IEnumerable<CardModel>> CreateInHand(Player owner, int count, ICombatState combatState, Player? creator = null)
    {
        if (count == 0)
        {
            return Array.Empty<CardModel>();
        }

        if (CombatManager.Instance.IsOverOrEnding)
        {
            return Array.Empty<CardModel>();
        }

        List<CardModel> shivs = new List<CardModel>();
        for (int i = 0; i < count; i++)
        {
            shivs.Add(combatState.CreateCard<CannonBallMarine>(owner));
        }

        await CardPileCmd.AddGeneratedCardsToCombat(shivs, PileType.Hand, creator ?? owner);
        return shivs;
    }
}