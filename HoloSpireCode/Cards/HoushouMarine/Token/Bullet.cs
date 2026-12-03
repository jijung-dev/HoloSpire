using BaseLib.Utils;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

[Pool(typeof(TokenCardPool))]
public class BulletMarine() : CardMarine(1, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];
    protected override void OnUpgradeMarine() => DynamicVars.Damage.UpgradeValueBy(2);

    protected override async Task OnPlayMarine(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
    }
    public override Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner) return Task.CompletedTask;
        DynamicVars.Damage.UpgradeValueBy(1);
        return Task.CompletedTask;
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
            shivs.Add(combatState.CreateCard<BulletMarine>(owner));
        }

        await CardPileCmd.AddGeneratedCardsToCombat(shivs, PileType.Hand, creator ?? owner);
        return shivs;
    }
}