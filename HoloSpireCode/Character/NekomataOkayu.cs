using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using HoloSpire.HoloSpireCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using HoloSpire.HoloSpireCode.Okayu.Cards;

namespace HoloSpire.HoloSpireCode.Character;

public class NekomataOkayu : PlaceholderCharacterModel
{
    public const string CharacterId = "nekomata_okayu";
    
    public static readonly Color Color = new("ffffff");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 70;
    
    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<CatBiteOkayu>(),
        ModelDb.Card<CookingOkayu>(),
        ModelDb.Card<StrikeOkayu>(),
        ModelDb.Card<StrikeOkayu>(),
        ModelDb.Card<StrikeOkayu>(),
        ModelDb.Card<StrikeOkayu>(),
        ModelDb.Card<DefendOkayu>(),
        ModelDb.Card<DefendOkayu>(),
        ModelDb.Card<DefendOkayu>(),
        ModelDb.Card<DefendOkayu>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<BurningBlood>()
    ];
    
    public override CardPoolModel CardPool => ModelDb.CardPool<CardPoolOkayu>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<HoloSpireRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<HoloSpirePotionPool>();
    
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }
    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
}