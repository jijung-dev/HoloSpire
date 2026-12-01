using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;

using Godot;

using HoloSpire.HoloSpireCode.Extensions;
using HoloSpire.HoloSpireCode.Marine.Cards;
using HoloSpire.HoloSpireCode.Relics;

using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;

namespace HoloSpire.HoloSpireCode.Character;

public class HoushouMarine : PlaceholderCharacterModel
{
    public const string CharacterId = "houshou_marine";

    public static readonly Color Color = new("A72413");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 60;

    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<GinkoMarine>(),
        ModelDb.Card<PistolBarrageMarine>(),
        ModelDb.Card<StrikeMarine>(),
        ModelDb.Card<StrikeMarine>(),
        ModelDb.Card<StrikeMarine>(),
        ModelDb.Card<StrikeMarine>(),
        ModelDb.Card<DefendMarine>(),
        ModelDb.Card<DefendMarine>(),
        ModelDb.Card<DefendMarine>(),
        ModelDb.Card<DefendMarine>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<GoldenRemedyMarine>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<CardPoolMarine>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<MarineRelicPool>();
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