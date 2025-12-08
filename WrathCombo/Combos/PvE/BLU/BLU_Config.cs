using System;
using System.Collections.Generic;
using System.Linq;
using WrathCombo.Attributes;
using WrathCombo.CustomComboNS.Functions;
using static WrathCombo.Window.Functions.SliderIncrements;
using static WrathCombo.Window.Functions.UserConfig;

namespace WrathCombo.Combos.PvE;

internal partial class BLU
{
    internal static class Config
    {
        // List of filler ST GCDs, limited to those that are most useful or have more common usecases
        public static Dictionary<string, uint> ST_filler_spells = new() {
            ["Automatic"] = 0,
            ["Sonic Boom"] = SonicBoom,
            ["Abyssal Transfixion"] = AbyssalTransfixion,
            ["Water Cannon"] = WaterCannon,
            ["Goblin Punch"] = GoblinPunch,
        };

        // List of filler AoE GCDs, limited to those that are most useful or have more common usecases
        public static Dictionary<string, uint> AOE_filler_spells = new()
        {
            ["Automatic"] = 0,
            ["Mind Blast"] = MindBlast,
            ["Ram's Voice"] = RamsVoice,
            ["Fire Angon"] = FireAngon,
            ["Blaze"] = Blaze,
        };

        // This is a fallback list.
        public static Dictionary<string, uint> all_filler_spells = new()
        {
            ["Water Cannon"] = WaterCannon,
            ["Flame Thrower"] = FlameThrower,
            ["Aqua Breath"] = AquaBreath,
            ["Drill Cannons"] = DrillCannons,
            ["High Voltage"] = HighVoltage,
            ["Glower"] = Glower,
            ["Plaincracker"] = Plaincracker,
            ["Bomb Toss"] = BombToss,
            ["4 Tonze Weight"] = FourTonzeWeight,
            ["The Look"] = TheLook,
            ["Ram's Voice"] = RamsVoice,
            ["Ink Jet"] = InkJet,
            ["Fire Angon"] = FireAngon,
            ["Mind Blast"] = MindBlast,
            ["Alpine Draft"] = AlpineDraft,
            ["Protean Wave"] = ProteanWave,
            ["Northerlies"] = Northerlies,
            ["Electrogenesis"] = Electrogenesis,
            ["Kaltstrahl"] = Kaltstrahl,
            ["Abyssal Transfixion"] = AbyssalTransfixion,
            ["Sonic Boom"] = SonicBoom,
            ["White Knight's Tour"] = WhiteKnightsTour,
            ["Black Knight's Tour"] = BlackKnightsTour,
            ["Perpetual Ray"] = PerpetualRay,
            ["Reflux"] = Reflux,
            ["Tatami-Gaeshi"] = TatamiGaeshi,
            ["Stotram"] = Stotram,
            ["Saintly Beam"] = SaintlyBeam,
            ["Feculent Flood"] = FeculentFlood,
            ["Blaze"] = Blaze,
            ["Mustard Bomb"] = MustardBomb,
            ["Hydro Pull"] = HydroPull,
            ["Malediction of Water"] = MaledictionOfWater,
            ["Choco Meteor"] = ChocoMeteor,
            ["Peripheral Synthesis"] = PeripheralSynthesis,
            ["Right Round"] = RightRound,
            ["Peat Pelt"] = PeatPelt,
            ["Deep Clean"] = DeepClean,
            ["Divination Rune"] = DivinationRune,
            ["Laser Eye"] = LaserEye,
            // Weak or niche use, lower priority for Automatic filtering
            ["Blood Drain"] = BloodDrain,
            ["Tingle"] = Tingle,
            ["Sharpened Knife"] = SharpenedKnife,
            ["Goblin Punch"] = GoblinPunch,
        };

        public static UserInt
            BLU_ST_Filler = new("BLU_ST_Filler", 0),
            BLU_AOE_Filler = new ("BLU_AOE_Filler", 0),
            BLU_ST_OffLightBossCheck = new ("BLU_ST_OffLightBossCheck", 0),
            BLU_ST_DPS_Lucid = new("BLU_ST_DPS_Lucid", 8000),
            BLU_ST_DPS_BloodDrain = new("BLU_ST_DPS_BloodDrain", 5000),
            BLU_ST_BadBreathBossCheck = new("BLU_ST_BadBreathBossCheck", 0),
            BLU_ST_BreathOfMagic_Reapply = new("BLU_ST_BreathOfMagic_Reapply", 6),
            BLU_ST_BreathOfMagic_HPThreshold = new("BLU_ST_BreathOfMagic_HPThreshold", 5),
            BLU_ST_SongOfTorment_Reapply = new("BLU_ST_SongOfTorment_Reapply", 6),
            BLU_ST_SongOfTorment_HPThreshold = new("BLU_ST_SongOfTorment_HPThreshold", 5),
            BLU_ST_MortalFlame_BossCheck = new("BLU_ST_MortalFlame_BossCheck", 0),
            BLU_ST_MoonFlute_BossCheck = new("BLU_ST_MoonFlute_BossCheck", 0);

        public static UserBool
            BLU_ST_AuspiciousTrance = new("BLU_ST_AuspiciousTrance", true),
            BLU_ST_PhantomFinisher = new("BLU_ST_PhantomFinisher", true),
            BLU_ST_PhantomFinisherCast = new("BLU_ST_PhantomFinisherCast", true),
            BLU_ST_Tingle = new("BLU_ST_Tingle", true),
            BLU_ST_MoonFlute_OddMinute = new("BLU_ST_MoonFlute_OddMinute", false);

        internal static void Draw(Preset preset)
        {
            switch (preset)
            {
                //Presets
                case Preset.BLU_ST_DPS:
                    // Saved to remember format if I decide to bring this back
                    /*DrawListDropdown(BLU_ST_Filler,
                        "Filler Spell", "Select a Single Target Filler spell, make sure it is active in your spellbook.\n'Automatic' will search your active spells for something to use.\nIf the spell you select is unavaliable, we will try to find one.",
                        BLU_ST_Filler, ST_filler_spells.Keys.ToArray(), 150, default, true);*/
                    break;
                case Preset.BLU_ST_DivineCataract:
                    DrawAdditionalBoolChoice(BLU_ST_AuspiciousTrance,
                        "Channel Chelonian Gate", "Change actions to Savage Blade to prevent cancelling out of Auspicious Trance.");
                    break;
                case Preset.BLU_ST_PhantomFlurry:
                    DrawAdditionalBoolChoice(BLU_ST_PhantomFinisher,
                        "Phantom Flurry Finisher", "Adds Phantom Flurry's Finisher to the rotation at the end of the cast.");
                    DrawAdditionalBoolChoice(BLU_ST_PhantomFinisherCast,
                        "Channel Phantom Flurry", "Change actions to Savage Blade to prevent cancelling out of Phantom Flurry.");
                    break;
                case Preset.BLU_ST_OffLight:
                    DrawHorizontalRadioButton(BLU_ST_OffLightBossCheck,
                        "All Enemies", $"Use regardless of targeted enemy type", 0);
                    DrawHorizontalRadioButton(BLU_ST_OffLightBossCheck,
                        "Bosses Only", $"Only use when the targeted enemy is a boss", 1);
                    break;
                case Preset.BLU_ST_DPS_Lucid:
                    DrawSliderInt(4000, 9500, BLU_ST_DPS_Lucid, "Set value for your MP to be at or under for this feature to work", 150, Hundreds);
                    break;
                case Preset.BLU_ST_DPS_BloodDrain:
                    DrawSliderInt(4000, 9500, BLU_ST_DPS_BloodDrain, "Set value for your MP to be at or under for this feature to work", 150, Hundreds);
                    break;
                case Preset.BLU_ST_BadBreath:
                    DrawHorizontalRadioButton(BLU_ST_BadBreathBossCheck,
                        "All Enemies", "Use regardless of targeted enemy type", 0);
                    DrawHorizontalRadioButton(BLU_ST_BadBreathBossCheck,
                        "Bosses Only", "Only use when the targeted enemy is a boss", 1);
                    break;
                case Preset.BLU_ST_TripleTrident:
                    DrawAdditionalBoolChoice(BLU_ST_Tingle,
                        "Include Tingle", "Use Tingle to boost Triple Trident.");
                    break;
                case Preset.BLU_ST_BreathOfMagic:
                    DrawSliderInt(0, 100, BLU_ST_BreathOfMagic_HPThreshold, "Target HP% to stop using (0 = Use Always, 100 = Never)");
                    ImGui.Indent();
                    DrawRoundedSliderFloat(0, 10, BLU_ST_BreathOfMagic_Reapply, "Seconds remaining before reapplying (0 = Do not reapply early)", digits: 1);
                    break;
                case Preset.BLU_ST_SongOfTorment:
                    DrawSliderInt(0, 100, BLU_ST_SongOfTorment_HPThreshold, "Target HP% to stop using (0 = Use Always, 100 = Never)");
                    ImGui.Indent();
                    DrawRoundedSliderFloat(0, 10, BLU_ST_SongOfTorment_Reapply, "Seconds remaining before reapplying (0 = Do not reapply early)", digits: 1);
                    break;
                case Preset.BLU_ST_MortalFlame:
                    DrawHorizontalRadioButton(BLU_ST_MortalFlame_BossCheck,
                        "All Enemies", "Use regardless of targeted enemy type", 0);
                    DrawHorizontalRadioButton(BLU_ST_MortalFlame_BossCheck,
                        "Bosses Only", "Only use when the targeted enemy is a boss", 1);
                    break;
                case Preset.BLU_ST_MoonFlute:
                    DrawHorizontalRadioButton(BLU_ST_MoonFlute_BossCheck,
                        "All Enemies", $"Use regardless of targeted enemy type", 0);
                    DrawHorizontalRadioButton(BLU_ST_MoonFlute_BossCheck,
                        "Bosses Only", $"Only use when the targeted enemy is a boss", 1);
                    DrawAdditionalBoolChoice(BLU_ST_MoonFlute_OddMinute,
                        "Odd Minute Option", "Use Moon Flute during the Odd Minute burst window as well.");
                    break;


            }
        }
    }
}
