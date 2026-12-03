using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;

using HoloSpire.HoloSpireCode.Character;
using HoloSpire.HoloSpireCode.Extensions;
using HoloSpire.HoloSpireCode.Patches;
using HoloSpire.HoloSpireCode.Resources;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace HoloSpire.HoloSpireCode.Marine.Cards;

/// <summary>
/// This is the base class for your mod's cards, which is set up to load the card's images from your mod's resources.
/// When creating a card, right click the Cards folder and create a new file with the Custom Card template.
/// This will generate a class that extends this one.
/// You can also just create the class manually; just make sure to inherit from this class.
/// </summary>
[Pool(typeof(CardPoolMarine))]
public abstract class CardMarine : CustomCardModel, IHookListenerMarine
{
    protected async Task WithCard(Func<Task> action)
    {
        using (MarineCmd.BeginCard(this))
        {
            await action();
        }
    }
    protected void WithCard(Action action)
    {
        using (MarineCmd.BeginCard(this)) action();
    }
    protected CardMarine(int cost, CardType type, CardRarity rarity, TargetType target, int coinCost = 0) : base(cost, type, rarity, target)
    {
        if (coinCost > 0)
            if (HasXCoinCost)
            {
                PirateCoinXCost.SetXCost(this, coinCost);
            }
            else
            {
                CustomResources<PirateCoin>.SetCanonicalCost(this, coinCost);
            }
    }

    protected sealed override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    => WithCard(async () =>
    {
        if (MarineCmd.HasCost(this))
            await MarineCmd.CoinModify(choiceContext, Owner, -MarineCmd.GetCost(this), this);
        await OnPlayMarine(choiceContext, cardPlay);
    });
    protected sealed override void OnUpgrade()
    => WithCard(OnUpgradeMarine);

    protected abstract Task OnPlayMarine(PlayerChoiceContext context, CardPlay play);
    protected abstract void OnUpgradeMarine();

    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190

    //Uses card_portraits/card_name.png as image path. These should be smaller images.
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public virtual Task AfterCoinModified(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount)
    {
        return Task.CompletedTask;
    }
    public virtual Task AfterCoinSpent(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount)
    {
        return Task.CompletedTask;
    }
    public virtual Task AfterCoinGained(PlayerChoiceContext choiceContext, Player owner, CardModel? cardSource, int amount)
    {
        return Task.CompletedTask;
    }
    public virtual Task AfterGoldGainedFromBounty(PlayerChoiceContext choiceContext, Player owner, Creature? bountySource, int amount)
    {
        return Task.CompletedTask;
    }
    protected virtual bool HasXCoinCost => false;

    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);

        description.Add(
            "pirateCoinIcon",
            $"[img]{PirateCoin.CoinIconSmolPath}[/img]"
        );
    }
}