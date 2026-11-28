using BaseLib.Abstracts;
using HoloSpire.HoloSpireCode.Extensions;
using Godot;

namespace HoloSpire.HoloSpireCode.Character;

public class HoloSpirePotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => NekomataOkayu.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}