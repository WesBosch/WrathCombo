using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.ClientState.Objects.Types;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using WrathCombo.Core;
using WrathCombo.CustomComboNS;
using WrathCombo.Extensions;
using static WrathCombo.Combos.PvE.BLU.Config;

namespace WrathCombo.Combos.PvE;

internal partial class BLU : Caster
{
    public const uint
        // Spell                      Cast  Potency     Target  Range   Aspect      Type        Additional Effects / Notes
        WaterCannon = 11385,        // 2s   200         ST      25y     Water       Magic
        FlameThrower = 11402,       // 2s   220         CONEc   8y      Fire        Magic
        AquaBreath = 11390,         // 2s   220*        CONEc   8y      Water       Magic       Inflicts Dropsy (DoT)
        FlyingFrenzy = 11389,       // 1s   150         STc     20y     Blunt       Physical    Targetted Gap Closer
        DrillCannons = 11398,       // 2s   200         LINEc   20y     Piercing    Physical    600p when target has Petrification, Removes Petrification
        HighVoltage = 11387,        // 2s   180         AOEc    12y     Lightning   Magic       220p when target has Dropsy, Inflicts Paralysis
        Loom = 11401,               // 1s                       15y     None        Magic       Non-targetted Gap Closer
        FinalSting = 11407,         // 2s   2000        ST      3y      Piercing    Physical    Kills User, Inflicts Brush with Death on self
        SongOfTorment = 11386,      // 2s   550*        ST      25y     None        Magic       Inflicts Bleeding (DoT)
        Glower = 11404,             // 2s   220         LINEc   15y     Lightning   Magic       Inflicts Paralysis
        Plaincracker = 11391,       // 2s   220         AOEc    6y      Earth       Magic
        Bristle = 11393,            // 1s                               None        Magic       Grants Boost to self, cannot be stacked with Harmonized
        WhiteWind = 11406,          // 2s               AOE     15y     None        Magic       Heals equal to current HP
        LevelFivePetrify = 11414,   // 2s               CONE    6y      None        Magic       Inflicts Petrification, Low chance to hit, Enemy level must be a multiple of 5, and <= user's
        SharpenedKnife = 11400,     // 1s               ST      3y      Slashing    Physical    400p when target has Stun
        IceSpikes = 11418,          // 2s                               Ice         Magic       Grants Ice Spikes, deals 40p when hit by physical attacks, chance to inflict Slow
        BloodDrain = 11395,         // 2s   50          ST      25y     None        Magic       Restores 400MP
        AcornBomb = 11392,          // 2s               TAOE    25y     None        Magic       Inflicts Sleep
        BombToss = 11396,           // 2s   200         TAOEc   25y     Fire        Magic       Inflicts Stun2
        Offguard = 11411,           // 1s               ST      25y     None        Magic       Inflicts Off-Guard
        Selfdestruct = 11408,       // 2s   1500        AOE     20y     Fire        Magic       1800p when user has Toad Oil, Kills User, Inflicts Brush with Death on self
        Transfusion = 11409,        // 2s                       25y     None        Magic       Fully restores HP/MP to target, Kills User, Inflicts Brush with Death on self
        Faze = 11403,               // 2s               CONE    4y      None        Magic       Inflicts Stun2
        FlyingSardine = 11423,      //      10          ST      25y     Piercing    Physical    Interrupts target
        Snort = 11383,              // 2s               CONE    6y      Wind        Magic       20y knockback
        FourTonzeWeight = 11384,    // 2s   200         TAOEc   25y     Blunt       Physical    Inflicts Heavy
        TheLook = 11399,            // 2s   220         CONEc   6y      None        Magic       Increased enmity
        BadBreath = 11388,          // 2s   100*        CONE    8y      None        Magic       Inflicts Slow, Heavy, Blind, Paralysis, Poison (DoT), Malodorous, and Interrupts target
        Diamondback = 11424,        // 2s                               None        Magic       90% Mitigation and knockback resist
        MightyGuard = 11417,        // 2s                               None        Magic       40% Mitigation, 40% less DPS, increased enmity, prevent interruptions
        StickyTongue = 11412,       // 2s               ST      25y     Blunt       Physical    Draws in target, Inflicts Stun2, increased enmity
        ToadOil = 11410,            // 2s                               None        Magic       Increased evasion
        RamsVoice = 11419,          // 2s   220         AOEc    6y      Ice         Magic       Inflicts Deep Freeze
        DragonsVoice = 11420,       // 2s   200         DONUTc  8-20y   Lightning   Magic       400p when target has Deep Freeze, Inflicts Paralysis, removes Deep Freeze 
        Missile = 11405,            // 2s               ST      25y     None        Magic       Deals 50% of target's current HP, Low chance to hit, Enemy level must be <= user's
        ThousandNeedles = 11397,    // 6s               AOE     4y      Piercing    Physical    Deal 1000HP of damage to all enemies in range
        InkJet = 11422,             // 2s   200         CONEc   6y      None        Magic       Inflicts Blind
        FireAngon = 11425,          // 1s   200         TAOEc   25y     Piercing    Physical    Also counts as Fire aspected
        MoonFlute = 11415,          // 2s                               None        Magic       Grants Waxing Nocturne to self
        TailScrew = 11413,          // 2s               ST      25y     None        Magic       Reduces target's HP to a single digit, Low chance to hit, Enemy level must be <= user's
        MindBlast = 11394,          // 1s   200         AOEc    6y      None        Magic       Inflicts Paralysis
        Doom = 11416,               // 2s               ST      25y     None        Magic       Inflicts Doom, Low chance to hit, Enemy level must be <= user's
        PeculiarLight = 11421,      // 1s               AOE     6y      None        Magic       Inflicts Peculiar Light
        FeatherRain = 11426,        // OGCD 300*        TAOE    30y     Wind        Magic       Inflicts Windburn
        Eruption = 11427,           // OGCD 300         TAOE    25y     Fire        Magic       
        MountainBuster = 11428,     // OGCD 400         CONEc   6y      Blunt       Physical    Also counts as Earth aspected       
        ShockStrike = 11429,        // OGCD 400         TAOEc   25y     Lightning   Magic       
        GlassDance = 11430,         // OGCD 350         ARCc    12y     Ice         Magic
        VeilOfTheWhorl = 11431,     // OGCD                             Water       Magic       Grants Veil of the Whorl to self, deals 50p when hit
        AlpineDraft = 18295,        // 2s   220         LINEc   20y     Wind        Magic
        ProteanWave = 18296,        // 2s   220         CONEc   15y     Water       Magic       15y knockback
        Northerlies = 18297,        // 2s   220         CONEc   6y      Ice         Magic       Inflicts Deep Freeze when target has Dropsy, Removes Dropsy
        Electrogenesis = 18298,     // 2s   220         TAOEc   25y     Lightning   Magic
        Kaltstrahl = 18299,         // 2s   220         CONEc   6y      Slashing    Physical
        AbyssalTransfixion = 18300, // 2s   220         ST      25y     Piercing    Physical    Inflicts Paralysis
        Chirp = 18301,              // 2s               AOE     3y      None        Magic       Inflicts Sleep
        EerieSoundwave = 18302,     // 2s               AOE     6y      None        Magic       Removes one beneficial effect from enemies
        PomCure = 18303,            // 1.5s 100         ST      30y     None        Magic       500p when Healer
        Gobskin = 18304,            // 2s   100         AOE     20y     None        Magic       250p when Healer, Check for Galvanize/E.Diagnosis/E.Prognosis
        MagicHammer = 18305,        // 1s   250         TAOEc   25y     None        Magic       Restores 600MP, Inflicts Conked
        Avail = 18306,              // 1s               ST      10y     None        Magic       Directs damage to another party member
        FrogLegs = 18307,           // 1s               AOE     4y      None        Magic       Provoke
        SonicBoom = 18308,          // 1s   210         ST      25y     Wind        Magic
        Whistle = 18309,            // 1s                               None        Magic       Grants Harmonized to self
        WhiteKnightsTour = 18310,   // 2s   200         LINEc   20y     None        Magic       400p when target has Bind, removes Bind, Inflicts Slow
        BlackKnightsTour = 18311,   // 2s   200         LINEc   20y     None        Magic       400p when target has Slow, removes Slow, Inflicts Bind
        LevelFiveDeath = 18312,     // 2s               AOE     6y      None        Magic       KO all nearby enemies, Low chance to hit, Enemy level must be <= user's
        Launcher = 18313,           // 2s               AOE     15y     None        Magic       Deals (10/20/30/50%) damage to all nearby enemies, Enemy level must be <= user's
        PerpetualRay = 18314,       // 3s   220         ST      25y     None        Magic       Inflicts Stun, Ignores Stun resistance
        Cactguard = 18315,          // 1s               ST      25y     None        Magic       Grants 5% Mitigation to target, 15% if Tank
        RevengeBlast = 18316,       // 2s   50          ST      3y      Blunt       Physical    500p when below 20% HP
        AngelWhisper = 18317,       // 10s              ST      25y     None        Magic       Resurrect Target
        Exuviation = 18318,         // 2s   50          AOE     6y      None        Magic       Group Esuna, 300p when Healer
        Reflux = 18319,             // 2s   220         ST      25y     Lightning   Magic       Inflicts Heavy, Ignores Heavy resistance
        Devour = 18320,             // 1s   250         ST      3y      None        Magic       Increase Max HP by 20%, longer duration if Tank, Restores HP equal to damage dealt
        CondensedLibra = 18321,     // 2s               ST      25y     None        Magic       Inflicts Physical Attenuation, Astral Attenuation, or Umbral Attenuation
        AethericMimicry = 18322,    // 1s               ST      25y     None        Magic       Grants Tank Mimicry, DPS Mimicry or Healer Mimicry to self
        Surpanakha = 18323,         // OGCD 200         CONEc   16y     Earth       Magic       Gains +50% potency per sequential cast
        Quasar = 18324,             // OGCD 300         AOEc    15y     None        Magic       
        JKick = 18325,              // OGCD 300         TAOEc   25y     Blunt       Physical    Gap Closer
        TripleTrident = 23264,      // 2s   540         ST      3y      Piercing    Physical
        Tingle = 23265,             // 2s   100         TAOEc   20y     Lightning   Magic       Increase potency of next Physical spell by +100
        TatamiGaeshi = 23266,       // 2s   220         LINEc   20y     None        Magic       Inflicts Stun
        ColdFog = 23267,            // 2s                               Ice         Magic       Grants Cold Fog to self, becomes White Death if hit
        WhiteDeath = 23268,         //      400         ST      25y     Ice         Magic       Inflicts Deep Freeze
        Stotram = 23269,            // 2s   140         AOE     15y     None        Magic       Instead heals for 300p if Healer
        SaintlyBeam = 23270,        // 2s   100         TAOE    25y     None        Magic       500p if target is undead
        FeculentFlood = 23271,      // 2s   220         LINEc   20y     Earth       Magic
        AngelsSnack = 23272,        // 2s   400         AOE     20y     None        Magic       Grants Angels Snack (HoT) if Healer
        ChelonianGate = 23273,      // 2s                               Water       Magic       20% Mitigation, becomes Divine Cataract after taking enough damage
        DivineCataract = 23274,     //      500         AOEc    10y     Water       Magic       1000p when Tank
        RoseOfDestruction = 23275,  // 2s   400         ST      25y     None        Magic       10y knockback
        BasicInstinct = 23276,      // 2s                               None        Magic       Increase speed 30%, Healing and Damage 100%, ignore damage penalty from Mighty Guard, can only be used when Solo in Duty
        Ultravibration = 23277,     // 2s               AOE     6y      None        Magic       KO all nearby enemies with Deep Freeze or Petrification, Enemy level must be <= user's
        Blaze = 23278,              // 2s   220         STc     25y     Ice         Magic
        MustardBomb = 23279,        // 2s   470*        TAOEc   25y     Fire        Magic       Inflicts Lightheaded (DoT)
        DragonForce = 23280,        // 2s                               None        Magic       20% Mitigation, 40% if Tank
        AetherialSpark = 23281,     // 2s   300*        LINE    20y     None        Magic       Inflicts Bleeding
        HydroPull = 23282,          // 2s   220         AOEc    15y     Water       Magic       Draws in targets
        MaledictionOfWater = 23283, // 2s   200         LINEc   15y     Water       Magic       10y knockback, also hits allies
        ChocoMeteor = 23284,        // 2s   200         TAOEc   25y     None        Magic       300p when Chocobo summoned
        MatraMagic = 23285,         // 2s   400         ST      25y     None        Magic       800p when DPS
        PeripheralSynthesis = 23286,// 2s   220         LINEc   20y     Blunt       Physical    400p when target has Lightheaded, Inflicts Lightheaded
        BothEnds = 23287,           // OGCD 600         AOE     20y     Blunt       Physical
        PhantomFlurry = 23288,      // OGCD 1200*       CONE    8y      Blunt       Physical    Channeled damage, Becomes Finisher
        FlurryFinisher = 23289,     // OGCD 600         CONE    8y      Blunt       Physical    Ends Phantom Flurry channel
        Nightbloom = 23290,         // OGCD 1900*       AOEc    10y     None        Magic       Inflicts Bleeding
        GoblinPunch = 34563,        //      120         ST      3y      Blunt       Physical    +100p front positional, +100 when user has Mighty Guard
        RightRound = 34564,         // 2s   110         AOE     8y      Blunt       Physical    10y knockback, also hits allies
        Schiltron = 34565,          // 2s                               None        Magic       Grants Schiltron, deals 50p when user is hit by physical attacks
        Rehydration = 34566,        // 5s   600                         None        Magic       Self Heal
        BreathOfMagic = 34567,      // 2s   2400*       CONE    10y     None        Magic       Inflicts Breath of Magic (DoT)
        WildRage = 34568,           // 5s   500         AOEc    10y     Blunt       Physical    Costs 50% of user's Max HP
        PeatPelt = 34569,           // 2s   130*        TAOEc   25y     Earth       Magic       Inflicts Begrimed (DoT)
        DeepClean = 34570,          // 2s   220         TAOEc   25y     Blunt       Physical    Removes Begrimed and grants Spik-and-span (HoT) to self
        RubyDynamics = 34571,       // 2s   220         CONE    12y     Slashing    Physical
        DivinationRune = 34572,     // 2s   100         CONE    15y     None        Magic       Restores 200MP per target hit after first
        DimensionalShift = 34573,   // 5s               AOE     10y     None        Magic       Deals 30% of target's Current HP, Enemy level must be <= user's
        ConvictionMarcato = 34574,  // 2s   220         LINEc   25y     None        Magic       440p if user has Winged Redemption
        ForceField = 34575,         // 2s                               None        Magic       Grants Physical/Magic Vulnerability Down
        WingedReprobation = 34576,  // 1s   300         LINEc   25y     Piercing    Physical    Grants Winged Reprobation stack, at 3 stacks +100p, at 4 stacks grants Winged Redemption
        LaserEye = 34577,           // 2s   220         TAOEc   25y     None        Magic       5y knockback
        CandyCane = 34578,          // 1s   250         TAOEc   25y     None        Magic       Restores 600MP, Inflicts Caned
        MortalFlame = 34579,        // 2s   40*         ST      25y     Fire        Magic       Inflicts Mortal Flame (DoT), only works in combat, effect does not expire
        SeaShanty = 34580,          // OGCD 500         AOE     10y     Water       Magic       1000p during rain, showers or thunderstorms
        Apokalypsis = 34581,        // OGCD 1540*       LINE    25y     None        Magic       Channeled damage
        BeingMortal = 34582,        // OGCD 800         AOEc    10y     None        Magic       

        // Role Actions
        Addle = 7560,
        LucidDreaming = 7562,
        Swiftcast = 7561,
        Surecast = 7559,
        Sleep = 25880;

    public static class Buffs
    {
        public const ushort
            AngelSnack = 2495,
            Apokalypsis = 3644,
            AuspiciousTrance = 2497,
            BasicInstinct = 2498,
            Bristle = 1716,
            DPSMimicry = 2125,
            Gobskin = 2114,
            HealerMimicry = 2126,
            MightyGuard = 1719,
            MoonFlute = 1718,
            PhantomFlurry = 2502,
            SurpanakhasFury = 2130,
            Swiftcast = 167,
            Tingle = 2492,
            TankMimicry = 2124,
            ToadOil = 1737,
            WaningNocturne = 1727,
            Whistle = 2118,
            WingedReprobation = 3640,
            WingedRedemption = 3641;
    }

    public static class Debuffs
    {
        public const ushort
            Addle = 1988,
            Begrimed = 3636,
            Bind = 13,
            Bleeding = 1714,
            BreathOfMagic = 3712,
            BrushWithDeath = 2127,
            Caned = 3642,
            Conked = 2115,
            DeepFreeze = 1731,
            Dropsy = 1736,
            Lightheaded = 2501,
            Malodorous = 1715,
            MortalFlame = 3643,
            Offguard = 1717,
            Paralysis = 17,
            PeculiarLight = 1721,
            Petrification = 610,
            Slow = 9,
            SongOfTorment = 273, // Not sure this is used? SoT's Debuff is Bleeding (1714)
            Stun = 142, // StatusID for Perpetual Ray's Stun, non-diminishing
            Stun2 = 2,  // StatusID for Stun from Bomb Toss, Sticky Tongue, Faze, (WHM) Holy, etc...
            WaningNocturne = 1727,
            Windburn = 1723;
    }

    internal class BLU_BuffedSoT : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_BuffedSoT;

        protected override uint Invoke(uint actionID)
        {
            if (actionID is SongOfTorment)
            {
                if (!HasStatusEffect(Buffs.Bristle) && IsSpellActive(Bristle))
                    return Bristle;
                if (IsSpellActive(SongOfTorment))
                    return SongOfTorment;
            }

            return actionID;
        }
    }

    internal class BLU_Opener : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_Opener;

        protected override uint Invoke(uint actionID)
        {
            if (actionID is MoonFlute)
            {
                //If Triple Trident is saved for Crit/Det builds
                if (GetCooldownRemainingTime(TripleTrident) <= 3 && IsSpellActive(TripleTrident))
                {
                    if (!HasStatusEffect(Buffs.Whistle) && IsSpellActive(Whistle) && !WasLastSpell(Whistle) && IsOffCooldown(JKick))
                        return Whistle;
                    if (!HasStatusEffect(Buffs.Tingle) && IsSpellActive(Tingle) && !WasLastSpell(Tingle) && IsOffCooldown(JKick))
                        return Tingle;
                    if (!HasStatusEffect(Buffs.MoonFlute) && !HasStatusEffect(Buffs.WaningNocturne) && IsSpellActive(MoonFlute) && !WasLastSpell(MoonFlute) && !JustUsed(MoonFlute))
                        return MoonFlute;
                    if (IsOffCooldown(JKick) && IsSpellActive(JKick))
                        return JKick;
                    if (IsOffCooldown(TripleTrident))
                        return TripleTrident;
                }

                //If Triple Trident is used on CD for Crit/Sps builds or Triple Trident isn't active
                if ((GetCooldownRemainingTime(TripleTrident) > 3 && IsSpellActive(TripleTrident)) || !IsSpellActive(TripleTrident))
                {
                    if (!HasStatusEffect(Buffs.Whistle) && IsOffCooldown(JKick) && !WasLastSpell(Whistle) && IsSpellActive(Whistle) && IsOffCooldown(JKick))
                        return Whistle;
                    if (!HasStatusEffect(Buffs.Tingle) && IsSpellActive(Tingle) && !WasLastSpell(Tingle) && IsOffCooldown(JKick))
                        return Tingle;
                    if (!HasStatusEffect(Buffs.MoonFlute) && !HasStatusEffect(Buffs.WaningNocturne) && IsSpellActive(MoonFlute) && !JustUsed(MoonFlute))
                        return MoonFlute;
                    if (IsOffCooldown(JKick) && IsSpellActive(JKick))
                        return JKick;
                }

                if (IsOffCooldown(Nightbloom) && IsSpellActive(Nightbloom))
                    return Nightbloom;
                if (IsOffCooldown(RoseOfDestruction) && IsSpellActive(RoseOfDestruction))
                    return RoseOfDestruction;
                if (IsOffCooldown(FeatherRain) && IsSpellActive(FeatherRain))
                    return FeatherRain.Retarget(MoonFlute,
                        SimpleTarget.HardTarget.IfHostile() ??
                        SimpleTarget.LastHostileHardTarget);
                if (IsOffCooldown(Eruption) && IsSpellActive(Eruption))
                    return Eruption;
                if (!HasStatusEffect(Buffs.Bristle) && IsOffCooldown(Role.Swiftcast) && IsSpellActive(Bristle))
                    return Bristle;
                if (IsOffCooldown(Role.Swiftcast) && LevelChecked(Role.Swiftcast))
                    return Role.Swiftcast;
                if (IsOffCooldown(GlassDance) && IsSpellActive(GlassDance))
                    return GlassDance;
                if (GetCooldownRemainingTime(Surpanakha) < 95 && IsSpellActive(Surpanakha))
                    return Surpanakha;
                if (IsOffCooldown(MatraMagic) && HasStatusEffect(Buffs.DPSMimicry) && IsSpellActive(MatraMagic))
                    return MatraMagic;
                if (IsOffCooldown(ShockStrike) && IsSpellActive(ShockStrike))
                    return ShockStrike;
                if ((IsOffCooldown(PhantomFlurry) && IsSpellActive(PhantomFlurry)) || HasStatusEffect(Buffs.PhantomFlurry))
                    return PhantomFlurry;
            }

            return actionID;
        }
    }

    internal class BLU_FinalSting : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_FinalSting;

        protected override uint Invoke(uint actionID)
        {
            if (actionID is FinalSting)
            {
                if (IsEnabled(Preset.BLU_SoloMode) && HasCondition(ConditionFlag.BoundByDuty) && !HasStatusEffect(Buffs.BasicInstinct) && GetPartyMembers().Count == 0 && IsSpellActive(BasicInstinct))
                    return BasicInstinct;
                if (!HasStatusEffect(Buffs.Whistle) && IsSpellActive(Whistle) && !WasLastAction(Whistle))
                    return Whistle;
                if (!HasStatusEffect(Buffs.Tingle) && IsSpellActive(Tingle) && !WasLastSpell(Tingle))
                    return Tingle;
                if (!HasStatusEffect(Buffs.MoonFlute) && !WasLastSpell(MoonFlute) && IsSpellActive(MoonFlute))
                    return MoonFlute;
                if (IsEnabled(Preset.BLU_Primals))
                {
                    if (IsOffCooldown(RoseOfDestruction) && IsSpellActive(RoseOfDestruction))
                        return RoseOfDestruction;
                    if (IsOffCooldown(FeatherRain) && IsSpellActive(FeatherRain))
                        return FeatherRain.Retarget(FinalSting,
                            SimpleTarget.HardTarget.IfHostile() ??
                            SimpleTarget.LastHostileHardTarget);
                    if (IsOffCooldown(Eruption) && IsSpellActive(Eruption))
                        return Eruption;
                    if (IsOffCooldown(MatraMagic) && IsSpellActive(MatraMagic))
                        return MatraMagic;
                    if (IsOffCooldown(GlassDance) && IsSpellActive(GlassDance))
                        return GlassDance;
                    if (IsOffCooldown(ShockStrike) && IsSpellActive(ShockStrike))
                        return ShockStrike;
                }

                if (IsOffCooldown(Role.Swiftcast) && LevelChecked(Role.Swiftcast))
                    return Role.Swiftcast;
                if (IsSpellActive(FinalSting))
                    return FinalSting;
            }

            return actionID;
        }
    }

    internal class BLU_Ultravibrate : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_Ultravibrate;

        protected override uint Invoke(uint actionID)
        {
            if (actionID is Ultravibration)
            {
                if (IsEnabled(Preset.BLU_HydroPull) && !InMeleeRange() && IsSpellActive(HydroPull))
                    return HydroPull;
                if (!HasStatusEffect(Debuffs.DeepFreeze, CurrentTarget, true) && IsOffCooldown(Ultravibration) && IsSpellActive(RamsVoice))
                    return RamsVoice;

                if (HasStatusEffect(Debuffs.DeepFreeze, CurrentTarget, true))
                {
                    if (IsOffCooldown(Role.Swiftcast))
                        return Role.Swiftcast;
                    if (IsSpellActive(Ultravibration) && IsOffCooldown(Ultravibration))
                        return Ultravibration;
                }
            }

            return actionID;
        }
    }

    internal class BLU_DebuffCombo : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_DebuffCombo;

        protected override uint Invoke(uint actionID)
        {
            if (actionID is Devour or Offguard or BadBreath)
            {
                if (!HasStatusEffect(Debuffs.Offguard, CurrentTarget, true) && IsOffCooldown(Offguard) && IsSpellActive(Offguard))
                    return Offguard;
                if (!HasStatusEffect(Debuffs.Malodorous, CurrentTarget, true) && HasStatusEffect(Buffs.TankMimicry) && IsSpellActive(BadBreath))
                    return BadBreath;
                if (IsOffCooldown(Devour) && HasStatusEffect(Buffs.TankMimicry) && IsSpellActive(Devour))
                    return Devour;
                if (Role.CanLucidDream(9000))
                    return Role.LucidDreaming;
            }

            return actionID;
        }
    }

    internal class BLU_Addle : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_Addle;

        protected override uint Invoke(uint actionID) => (actionID is MagicHammer && IsOnCooldown(MagicHammer) && IsOffCooldown(Role.Addle) && !HasStatusEffect(Role.Debuffs.Addle, CurrentTarget) && !HasStatusEffect(Debuffs.Conked, CurrentTarget)) ? Role.Addle : actionID;
    }

    internal class BLU_PrimalCombo : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_PrimalCombo;
        internal static bool surpanakhaReady = false;

        protected override uint Invoke(uint actionID)
        {
            if (actionID is FeatherRain or Eruption)
            {
                if (HasStatusEffect(Buffs.PhantomFlurry))
                    return OriginalHook(PhantomFlurry);

                if (!HasStatusEffect(Buffs.PhantomFlurry))
                {
                    if (IsEnabled(Preset.BLU_PrimalCombo_WingedReprobation) && GetStatusEffect(Buffs.WingedReprobation)?.Param > 1 && IsOffCooldown(WingedReprobation))
                        return OriginalHook(WingedReprobation);

                    if (IsOffCooldown(FeatherRain) && IsSpellActive(FeatherRain) &&
                        (IsNotEnabled(Preset.BLU_PrimalCombo_Pool) || (IsEnabled(Preset.BLU_PrimalCombo_Pool) && (GetCooldownRemainingTime(Nightbloom) > 30 || IsOffCooldown(Nightbloom)))))
                        return FeatherRain.Retarget([FeatherRain, Eruption],
                            SimpleTarget.HardTarget.IfHostile() ??
                            SimpleTarget.LastHostileHardTarget);
                    if (IsOffCooldown(Eruption) && IsSpellActive(Eruption) &&
                        (IsNotEnabled(Preset.BLU_PrimalCombo_Pool) || (IsEnabled(Preset.BLU_PrimalCombo_Pool) && (GetCooldownRemainingTime(Nightbloom) > 30 || IsOffCooldown(Nightbloom)))))
                        return Eruption;
                    if (IsOffCooldown(ShockStrike) && IsSpellActive(ShockStrike) &&
                        (IsNotEnabled(Preset.BLU_PrimalCombo_Pool) || (IsEnabled(Preset.BLU_PrimalCombo_Pool) && (GetCooldownRemainingTime(Nightbloom) > 60 || IsOffCooldown(Nightbloom)))))
                        return ShockStrike;
                    if (IsOffCooldown(RoseOfDestruction) && IsSpellActive(RoseOfDestruction) &&
                        (IsNotEnabled(Preset.BLU_PrimalCombo_Pool) || (IsEnabled(Preset.BLU_PrimalCombo_Pool) && (GetCooldownRemainingTime(Nightbloom) > 30 || IsOffCooldown(Nightbloom)))))
                        return RoseOfDestruction;
                    if (IsOffCooldown(GlassDance) && IsSpellActive(GlassDance) &&
                        (IsNotEnabled(Preset.BLU_PrimalCombo_Pool) || (IsEnabled(Preset.BLU_PrimalCombo_Pool) && (GetCooldownRemainingTime(Nightbloom) > 90 || IsOffCooldown(Nightbloom)))))
                        return GlassDance;
                    if (IsEnabled(Preset.BLU_PrimalCombo_JKick) && IsOffCooldown(JKick) && IsSpellActive(JKick) &&
                        (IsNotEnabled(Preset.BLU_PrimalCombo_Pool) || (IsEnabled(Preset.BLU_PrimalCombo_Pool) && (GetCooldownRemainingTime(Nightbloom) > 60 || IsOffCooldown(Nightbloom)))))
                        return JKick;
                    if (IsEnabled(Preset.BLU_PrimalCombo_Nightbloom) && IsOffCooldown(Nightbloom) && IsSpellActive(Nightbloom))
                        return Nightbloom;
                    if (IsEnabled(Preset.BLU_PrimalCombo_Matra) && IsOffCooldown(MatraMagic) && IsSpellActive(MatraMagic))
                        return MatraMagic;
                    if (IsEnabled(Preset.BLU_PrimalCombo_Suparnakha) && IsSpellActive(Surpanakha))
                    {
                        if (GetRemainingCharges(Surpanakha) == 4)
                            surpanakhaReady = true;
                        if (surpanakhaReady && GetRemainingCharges(Surpanakha) > 0)
                            return Surpanakha;
                        if (GetRemainingCharges(Surpanakha) == 0)
                            surpanakhaReady = false;
                    }

                    if (IsEnabled(Preset.BLU_PrimalCombo_WingedReprobation) && IsSpellActive(WingedReprobation) && IsOffCooldown(WingedReprobation))
                        return OriginalHook(WingedReprobation);

                    if (IsEnabled(Preset.BLU_PrimalCombo_SeaShanty) && IsSpellActive(SeaShanty) && IsOffCooldown(SeaShanty))
                        return SeaShanty;

                    if (IsEnabled(Preset.BLU_PrimalCombo_PhantomFlurry) && IsOffCooldown(PhantomFlurry) && IsSpellActive(PhantomFlurry))
                        return PhantomFlurry;
                }
            }

            return actionID;
        }
    }

    internal class BLU_KnightCombo : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_KnightCombo;

        protected override uint Invoke(uint actionID)
        {
            if (actionID is WhiteKnightsTour or BlackKnightsTour)
            {
                if (HasStatusEffect(Debuffs.Slow, CurrentTarget) && IsSpellActive(BlackKnightsTour))
                    return BlackKnightsTour;
                if (HasStatusEffect(Debuffs.Bind, CurrentTarget) && IsSpellActive(WhiteKnightsTour))
                    return WhiteKnightsTour;
            }

            return actionID;
        }
    }

    internal class BLU_LightHeadedCombo : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_LightHeadedCombo;

        protected override uint Invoke(uint actionID)
        {
            if (actionID is PeripheralSynthesis)
            {
                if (!HasStatusEffect(Debuffs.Lightheaded, CurrentTarget) && IsSpellActive(PeripheralSynthesis))
                    return PeripheralSynthesis;
                if (HasStatusEffect(Debuffs.Lightheaded, CurrentTarget) && IsSpellActive(MustardBomb))
                    return MustardBomb;
            }

            return actionID;
        }
    }

    internal class BLU_PerpetualRayStunCombo : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_PerpetualRayStunCombo;

        protected override uint Invoke(uint actionID) => (actionID is PerpetualRay && (HasStatusEffect(Debuffs.Stun, CurrentTarget, true) || WasLastAction(PerpetualRay)) && IsSpellActive(SharpenedKnife) && InMeleeRange()) ? SharpenedKnife : actionID;
    }

    internal class BLU_MeleeCombo : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_MeleeCombo;

        protected override uint Invoke(uint actionID) => (actionID is SonicBoom && GetTargetDistance() <= 3 && IsSpellActive(SharpenedKnife)) ? SharpenedKnife : actionID;
    }

    internal class BLU_PeatClean : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_PeatClean;

        protected override uint Invoke(uint actionID)
        {
            if (actionID is DeepClean)
            {
                if (IsSpellActive(PeatPelt) && !HasStatusEffect(Debuffs.Begrimed, CurrentTarget))
                    return PeatPelt;
            }

            return actionID;
        }
    }
    internal class BLU_NewMoonFluteOpener : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_NewMoonFluteOpener;

        protected override uint Invoke(uint actionID)
        {
            if (actionID is MoonFlute)
            {
                if (!HasStatusEffect(Buffs.MoonFlute))
                {
                    if (IsSpellActive(Whistle) && !HasStatusEffect(Buffs.Whistle) && !WasLastAction(Whistle))
                        return Whistle;

                    if (IsSpellActive(Tingle) && !HasStatusEffect(Buffs.Tingle))
                        return Tingle;

                    if (IsSpellActive(RoseOfDestruction) && GetCooldown(RoseOfDestruction).CooldownRemaining < 1f)
                        return RoseOfDestruction;

                    if (IsSpellActive(MoonFlute) && !JustUsed(MoonFlute))
                        return MoonFlute;
                }

                if (IsSpellActive(JKick) && IsOffCooldown(JKick))
                    return JKick;

                if (IsSpellActive(TripleTrident) && IsOffCooldown(TripleTrident))
                    return TripleTrident;

                if (IsSpellActive(Nightbloom) && IsOffCooldown(Nightbloom))
                    return Nightbloom;

                if (IsEnabled(Preset.BLU_NewMoonFluteOpener_DoTOpener))
                {
                    if ((!HasStatusEffect(Debuffs.BreathOfMagic, CurrentTarget, true) && IsSpellActive(BreathOfMagic)) || (!HasStatusEffect(Debuffs.MortalFlame, CurrentTarget, true) && IsSpellActive(MortalFlame)))
                    {
                        if (IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Bristle))
                            return Bristle;

                        if (IsSpellActive(FeatherRain) && IsOffCooldown(FeatherRain))
                            return FeatherRain.Retarget(MoonFlute,
                                SimpleTarget.HardTarget.IfHostile() ??
                                SimpleTarget.LastHostileHardTarget);

                        if (IsSpellActive(SeaShanty) && IsOffCooldown(SeaShanty))
                            return SeaShanty;

                        if (IsSpellActive(BreathOfMagic) && !HasStatusEffect(Debuffs.BreathOfMagic, CurrentTarget, true))
                            return BreathOfMagic;
                        else if (IsSpellActive(MortalFlame) && !HasStatusEffect(Debuffs.MortalFlame, CurrentTarget, true))
                            return MortalFlame;
                    }
                }
                else
                {
                    if (IsSpellActive(WingedReprobation) && IsOffCooldown(WingedReprobation) && !WasLastSpell(WingedReprobation) && !WasLastAbility(FeatherRain) && (!HasStatusEffect(Buffs.WingedReprobation) || GetStatusEffect(Buffs.WingedReprobation)?.Param < 2))
                        return WingedReprobation;

                    if (IsSpellActive(FeatherRain) && IsOffCooldown(FeatherRain))
                        return FeatherRain.Retarget(MoonFlute,
                            SimpleTarget.HardTarget.IfHostile() ??
                            SimpleTarget.LastHostileHardTarget);

                    if (IsSpellActive(SeaShanty) && IsOffCooldown(SeaShanty))
                        return SeaShanty;
                }

                if (IsSpellActive(WingedReprobation) && IsOffCooldown(WingedReprobation) && !WasLastAbility(ShockStrike) && GetStatusEffect(Buffs.WingedReprobation)?.Param < 2)
                    return WingedReprobation;

                if (IsSpellActive(ShockStrike) && IsOffCooldown(ShockStrike))
                    return ShockStrike;

                if (IsSpellActive(BeingMortal) && IsOffCooldown(BeingMortal) && IsNotEnabled(Preset.BLU_NewMoonFluteOpener_DoTOpener))
                    return BeingMortal;

                if (IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Bristle) && IsOffCooldown(MatraMagic) && IsSpellActive(MatraMagic))
                    return Bristle;

                if (IsOffCooldown(Role.Swiftcast))
                    return Role.Swiftcast;

                if (IsSpellActive(Surpanakha))
                {
                    if (GetRemainingCharges(Surpanakha) > 0)
                        return Surpanakha;
                }

                if (IsSpellActive(MatraMagic) && HasStatusEffect(Role.Buffs.Swiftcast))
                    return MatraMagic;

                if (IsSpellActive(BeingMortal) && IsOffCooldown(BeingMortal) && IsEnabled(Preset.BLU_NewMoonFluteOpener_DoTOpener))
                    return BeingMortal;

                if (IsSpellActive(PhantomFlurry) && IsOffCooldown(PhantomFlurry))
                    return PhantomFlurry;

                if (HasStatusEffect(Buffs.PhantomFlurry) && GetStatusEffect(Buffs.PhantomFlurry)?.RemainingTime < 2)
                    return OriginalHook(PhantomFlurry);

                if (HasStatusEffect(Buffs.MoonFlute))
                    return All.SavageBlade;
            }

            return actionID;
        }
    }

    #region Simple DPS Combos
    internal class BLU_ST_DPS_Simple : CustomCombo
    {
        bool alreadyDidMortalFlameOpener = false;
        protected internal override Preset Preset => Preset.BLU_ST_DPS_Simple;
        protected override uint Invoke(uint actionID)
        {
            #region Definitions & Functions
            var targetDistance = GetTargetDistance();
            var enemyLevel = GetEnemyLevel(); // This is used for Ultravibration and other Death Spells
            float openerTimer = GetStatusEffectRemainingTime(Buffs.MoonFlute);
            float timeUntilBurst = GetBurstTime(); // Checks enabled actions to determine when/if we can burst, specifically for out-of-burst action usage
            bool holdForOddMinute = false;
            bool oddMinute = false; // timeUntilBurst >= 45 && timeUntilBurst <= 105; // This is admittedly clumsy work... might miss timing
            float targetHp = GetTargetHPPercent();
            bool hasSilence = HasStatusEffect(7); // Prevents Spells
            bool hasPacification = HasStatusEffect(6); // Prevents Weaponskills
            bool hasAmnesia = HasStatusEffect(5); // Prevents Abilities
            uint currentlyCasting = LocalPlayer.CastActionId; // Used to prevent double casting a spell while waiting for it's buff to apply
            float reapplyTime = 6;
            float stopUsingHPP = 5;

            // DoT Management
            bool shouldBreathOfMagic = IsSpellActive(BreathOfMagic) && targetHp >= stopUsingHPP && !WasLastSpell(BreathOfMagic) && IsFacingTarget() &&
                                        (!HasStatusEffect(Debuffs.BreathOfMagic, CurrentTarget, true) || GetStatusEffectRemainingTime(Debuffs.BreathOfMagic, CurrentTarget, true) <= reapplyTime);

            bool shouldMortalFlame = IsSpellActive(MortalFlame) && TargetIsBoss() && !WasLastSpell(MortalFlame) &&
                                        !HasStatusEffect(Debuffs.MortalFlame, CurrentTarget, true);

            // Also check against Nightbloom's existence and cooldown to determine if it is worth applying Song of Torment since they share a debuff, reapply early if using during the oddminute burst window
            bool shouldSongOfTorment = IsSpellActive(SongOfTorment) && targetHp >= stopUsingHPP && !WasLastSpell(SongOfTorment) &&
                                        ((!IsSpellActive(Nightbloom)) || (IsSpellActive(Nightbloom) && GetCooldownRemainingTime(Nightbloom) > 15 && GetCooldownRemainingTime(Nightbloom) < 105)) &&
                                        ((!HasStatusEffect(Debuffs.Bleeding, CurrentTarget, true) || GetStatusEffectRemainingTime(Debuffs.Bleeding, CurrentTarget, true) <= reapplyTime) || (oddMinute && openerTimer > 0));

            // DoT Opener requires SpS of <= 2.2, enforce that here to prevent messing up MoonFlute
            bool dotOpener = (((IsSpellActive(MortalFlame) && TargetIsBoss()) || IsSpellActive(BreathOfMagic)) &&
                              GetCooldown(WaterCannon).BaseCooldownTotal < 2.21);

            // Track if the opener has already been done or reset out of combat. Mortal Flame is done halfway through Moon Flute so this keeps track of which opener we're using
            if (!InCombat()) alreadyDidMortalFlameOpener = false;
            if (HasStatusEffect(Debuffs.MortalFlame, CurrentTarget, true) && HasStatusEffect(Debuffs.WaningNocturne)) alreadyDidMortalFlameOpener = true;

            // Burst Holding option, immediately disregard if the user has manually activated Moon Flute or has toggled this option off
            bool holdingBurst = false;

            // The time offsets here are based on the skill's placement in the burst window, with enough time to have them ready by the time Moon Flute is Cast + Active to avoid ogcd drift in full uptime
            bool moonfluteOpenerReady = (!holdingBurst && (TargetIsBoss() || BLU_ST_MoonFlute_BossCheck == 0) &&
                (((GetCooldownRemainingTime(BLU.JKick) < 5 || GetCooldownRemainingTime(BLU.Quasar) < 5 || ((!IsSpellActive(JKick) && !IsSpellActive(Quasar)))) &&
                (GetCooldownRemainingTime(BLU.TripleTrident) < 5 || (!IsSpellActive(TripleTrident))) &&
                (GetCooldownRemainingTime(BLU.Nightbloom) < 7 || GetCooldownRemainingTime(BLU.BothEnds) < 7 || ((!IsSpellActive(Nightbloom) && !IsSpellActive(BothEnds)))) &&
                (GetCooldownRemainingTime(BLU.Eruption) < 8 || GetCooldownRemainingTime(BLU.FeatherRain) < 8 || ((!IsSpellActive(Eruption) && !IsSpellActive(FeatherRain)))) &&
                (GetCooldownRemainingTime(BLU.SeaShanty) < 9 || (!IsSpellActive(SeaShanty))) &&
                (GetCooldownRemainingTime(BLU.ShockStrike) < 11 || GetCooldownRemainingTime(BLU.MountainBuster) < 11 || ((!IsSpellActive(ShockStrike) && !IsSpellActive(MountainBuster)))) &&
                (GetCooldownRemainingTime(BLU.Swiftcast) < 12) &&
                (GetRemainingCharges(BLU.Surpanakha) == 4 || (GetRemainingCharges(BLU.Surpanakha) >= 3 && GetCooldownRemainingTime(BLU.Surpanakha) <= 15) || (!IsSpellActive(Surpanakha))) &&
                (GetCooldownRemainingTime(BLU.BeingMortal) < 17 || GetCooldownRemainingTime(BLU.Apokalypsis) < 17 || ((!IsSpellActive(Apokalypsis) && !IsSpellActive(BeingMortal)))) &&
                (GetCooldownRemainingTime(BLU.PhantomFlurry) < 18 || (!IsSpellActive(PhantomFlurry))))

                ||

                // Odd Minute Shenanegans
                (holdForOddMinute && oddMinute &&
                (GetCooldownRemainingTime(BLU.JKick) < 5 || GetCooldownRemainingTime(BLU.Quasar) < 5 || ((!IsSpellActive(JKick) && !IsSpellActive(Quasar)))) &&
                (GetCooldownRemainingTime(BLU.Eruption) < 8 || GetCooldownRemainingTime(BLU.FeatherRain) < 8 || ((!IsSpellActive(Eruption) && !IsSpellActive(FeatherRain)))) &&
                (GetCooldownRemainingTime(BLU.TripleTrident) > 15 || (!IsSpellActive(TripleTrident))) &&
                (GetRemainingCharges(BLU.Surpanakha) < 3 || (!IsSpellActive(Surpanakha))))
                ));


            // This spell is outclassed by the other Primals, if any other Primal is not active, this will take their place in the Burst
            // If ALL primals are enabled, move Glass Dance to the Odd Minute window, or just use outside of burst as options allow
            bool roomForGlassDance = (
                (!IsSpellActive(JKick) && !IsSpellActive(Quasar)) ||
                (!IsSpellActive(Nightbloom) && !IsSpellActive(BothEnds)) ||
                (!IsSpellActive(FeatherRain) && !IsSpellActive(Eruption)) ||
                !IsSpellActive(SeaShanty) ||
                (!IsSpellActive(ShockStrike) && !IsSpellActive(MountainBuster)) ||
                !IsSpellActive(Surpanakha) ||
                (!IsSpellActive(BeingMortal) && !IsSpellActive(Apokalypsis)) ||
                !IsSpellActive(PhantomFlurry)
                );

            // Used for death spells
            double GetEnemyLevel()
            {
                if (CurrentTarget != null && CurrentTarget is IBattleChara enemy)
                    return enemy.Level;

                // Intentionally returns higher than the player's level if no target to avoid blowing ultravibration on nothing
                return 101;
            }

            float GetBurstTime()
            {
                // Go through spells with longer cooldowns to determine when the next burst window will be ready, offset by where the spell is in the burst
                // Iterate though a few spells in case users don't have them all yet. If none of these are enabled then are we really even bursting?
                // Don't hold anything if is there is no Moon Flute to buff it, All checks are for > time so making the cooldown 120 is effective
                if (!IsSpellActive(MoonFlute)) return 120;
                if (IsSpellActive(PhantomFlurry) && !IsOffCooldown(PhantomFlurry)) return GetCooldown(PhantomFlurry).CooldownRemaining - 18;
                if (IsSpellActive(BeingMortal) && !IsOffCooldown(BeingMortal)) return GetCooldown(BeingMortal).CooldownRemaining - 17;
                if (IsSpellActive(Apokalypsis) && !IsOffCooldown(Apokalypsis)) return GetCooldown(Apokalypsis).CooldownRemaining - 17;
                if (IsSpellActive(SeaShanty) && !IsOffCooldown(SeaShanty)) return GetCooldown(SeaShanty).CooldownRemaining - 9;
                if (IsSpellActive(Nightbloom) && !IsOffCooldown(Nightbloom)) return GetCooldown(Nightbloom).CooldownRemaining - 7;
                if (IsSpellActive(BothEnds) && !IsOffCooldown(BothEnds)) return GetCooldown(BothEnds).CooldownRemaining - 7;
                if (IsSpellActive(TripleTrident) && !IsOffCooldown(TripleTrident)) return GetCooldown(TripleTrident).CooldownRemaining - 5;
                if (IsSpellActive(ShockStrike) && !IsOffCooldown(ShockStrike)) return GetCooldown(ShockStrike).CooldownRemaining - 11;
                if (IsSpellActive(MountainBuster) && !IsOffCooldown(MountainBuster)) return GetCooldown(MountainBuster).CooldownRemaining - 11;
                if (IsSpellActive(JKick) && !IsOffCooldown(JKick)) return GetCooldown(JKick).CooldownRemaining - 5;
                if (IsSpellActive(Quasar) && !IsOffCooldown(Quasar)) return GetCooldown(Quasar).CooldownRemaining - 5;

                return 0;
            }

            // Breath of Magic, Bad Breath, Surpanakha and a few other spells do not turn the player to face their targets, this helps ensure that spells land.
            bool IsFacingTarget()
            {
                if (LocalPlayer == null || CurrentTarget == null) return false; // Not facing anything if there isnt anything

                Vector2 a = new Vector2(LocalPlayer.Position.X, LocalPlayer.Position.Z); // X.Y of Player
                Vector2 b = new Vector2(CurrentTarget.Position.X, CurrentTarget.Position.Z); // X.Y of Target
                var rot = LocalPlayer.Rotation; // Radian Angle of player's facing direction
                var mag = new Vector2(MathF.Sin(rot), MathF.Cos(rot)); // Magnitude, Rotation converted into Vector2 to be normalized
                var dir = Vector2.Dot(Vector2.Normalize(b - a), Vector2.Normalize(mag)); // This is the dotProduct to determine direction

                if (dir > 0.60) // Range -1 to 1, where negative is facing away. 0.5 is 90 deg; 0.75 is 45 deg, -0.5 is 270, etc.
                {
                    return true;
                }
                // TODO: Force player to face target?? Provide alternate action if not facing??
                else return false;
            }

            var fillerspell = GetFillerSpellST();

            uint GetFillerSpellST()
            {
                // Currently defaulting to 0 for Automatic, but leaving this here for later just in case.
                uint filler_spell_opt = 0; // formerly: ST_filler_spells.Values.ElementAt(BLU_ST_Filler);
                // Get Selected ST Filler Spell from config
                if (filler_spell_opt != 0 && IsSpellActive(filler_spell_opt))
                    return filler_spell_opt;
                // If "Automatic" was selected or the user-defined spell is unavaliable, try to find a spell based on what the user has enabled, or in the event of multiple spells being active, which is better suited to the situation.
                // This is currently the default behavior.
                else
                {
                    // Special Combos - If you have these spells active, and the situation comes up, might as well use them
                    if (IsSpellActive(DrillCannons) && HasStatusEffect(Debuffs.Petrification, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(DrillCannons);
                    if (IsSpellActive(HighVoltage) && HasStatusEffect(Debuffs.Dropsy, CurrentTarget, true) && targetDistance <= 12)
                        return OriginalHook(HighVoltage);
                    if (IsSpellActive(SharpenedKnife) && (HasStatusEffect(Debuffs.Stun, CurrentTarget, true) || HasStatusEffect(Debuffs.Stun2, CurrentTarget, true)) && InMeleeRange())
                        return OriginalHook(SharpenedKnife);
                    if (IsSpellActive(DragonsVoice) && HasStatusEffect(Debuffs.DeepFreeze, CurrentTarget, true) && targetDistance >= 8 && targetDistance <= 20) // Ultravibration options have higher priority than this
                        return OriginalHook(DragonsVoice);
                    if (IsSpellActive(Northerlies) && HasStatusEffect(Debuffs.Dropsy, CurrentTarget, true) && targetDistance <= 6)
                        return OriginalHook(Northerlies);
                    if (IsSpellActive(PeripheralSynthesis) && HasStatusEffect(Debuffs.Lightheaded, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(PeripheralSynthesis);
                    if (IsSpellActive(BlackKnightsTour) && HasStatusEffect(Debuffs.Slow, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(BlackKnightsTour);
                    if (IsSpellActive(WhiteKnightsTour) && HasStatusEffect(Debuffs.Bind, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(WhiteKnightsTour);
                    if (IsSpellActive(DeepClean) && HasStatusEffect(Debuffs.Begrimed, CurrentTarget, true) && targetDistance <= 25)
                        return OriginalHook(DeepClean);
                    if (IsSpellActive(ConvictionMarcato) && HasStatusEffect(Buffs.WingedRedemption))
                        return OriginalHook(ConvictionMarcato);

                    // Melee Check + Moving OR Tanking OR Nothing else to use
                    if (IsSpellActive(GoblinPunch) &&
                       ((InMeleeRange() && (IsMoving() || (OnTargetsFront() || HasStatusEffect(Buffs.TankMimicry) || HasStatusEffect(Buffs.MightyGuard)))) ||
                       (!IsSpellActive(Blaze) && !IsSpellActive(SonicBoom) && !IsSpellActive(FireAngon) && !IsSpellActive(AbyssalTransfixion))))
                        return OriginalHook(GoblinPunch);
                    // The gold standard. Short cast time, damage + range. If this is active, use it by default
                    if (IsSpellActive(SonicBoom))
                        return OriginalHook(SonicBoom);
                    // Physical ST Spell, used on a few Masked Carnivale stages, prio over other fillers if active. Prio over Angon bc of a carnivale interaction
                    if (IsSpellActive(AbyssalTransfixion))
                        return OriginalHook(AbyssalTransfixion);
                    // Has an AOE Component and a short cast time, 10 potency less than SonicBoom but the user has it active so...
                    if (IsSpellActive(FireAngon))
                        return OriginalHook(FireAngon);
                    // Has an AOE Component with niche usecases, only really viable if Nothing better exists
                    if (IsSpellActive(Blaze))
                        return OriginalHook(Blaze);
                    // Worst Case Scenario...... Find something
                    foreach (KeyValuePair<string, uint> entry in all_filler_spells)
                    {
                        if (IsSpellActive(entry.Value))
                            return OriginalHook(entry.Value);
                    }
                    return WaterCannon;
                }
            }
            #endregion

            if (actionID == WaterCannon)
            {
                #region Moon Flute Opener / Burst
                // Enabling or disabling BLU_ST_MoonFlute effective determines if the opener / burst can happen, but resources *won't* be held for it
                // Use BLU_ST_HoldBurst to actually hold everything for manual moon flute usage since a BLU burst hold macro would require more lines than vanilla macros allow
                if (IsSpellActive(MoonFlute) && !holdingBurst)
                {
                    if (!hasAmnesia && !hasSilence && HasBattleTarget())
                    {
                        if (!HasStatusEffect(Buffs.MoonFlute) && moonfluteOpenerReady)
                        {
                            // Pre-Burst Utilities
                            if (IsSpellActive(BLU.Devour) && IsOffCooldown(BLU.Devour) && InMeleeRange() && HasBattleTarget())
                                return OriginalHook(BLU.Devour);


                            // Cooldown check prevents usage in Odd Minute Window when Triple Trident isn't up.
                            if (IsSpellActive(TripleTrident) && GetCooldown(TripleTrident).CooldownRemaining < 5 && currentlyCasting != BLU.Tingle && HasBattleTarget())
                            {
                                if (IsSpellActive(Whistle) && !HasStatusEffect(Buffs.Whistle) && !WasLastAction(Whistle))
                                    return OriginalHook(Whistle);
                                // Use this if user doesn't have Whistle
                                if (IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Whistle) && !HasStatusEffect(Buffs.Bristle) && !WasLastAction(Whistle) && !WasLastAction(Bristle))
                                    return OriginalHook(Bristle);

                                if (IsSpellActive(Tingle) && !HasStatusEffect(Buffs.Tingle) && !WasLastSpell(Tingle))
                                    return OriginalHook(Tingle);
                            }

                            // Standard timing Rose of Destruction
                            if (IsSpellActive(RoseOfDestruction) && GetCooldown(RoseOfDestruction).CooldownRemaining < 1f && HasBattleTarget() && !oddMinute)
                                return OriginalHook(RoseOfDestruction);

                            // Odd Minute Buff for Rose of Destruction
                            if (IsSpellActive(RoseOfDestruction) && GetCooldown(RoseOfDestruction).CooldownRemaining < 2.3f && oddMinute &&
                                IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Whistle) && !HasStatusEffect(Buffs.Bristle) && !WasLastAction(Whistle) && !WasLastAction(Bristle))
                                return OriginalHook(Bristle);

                            // Squeeze this in as close to the burst as possible to maximize usage without sacrificing dps within the burst window
                            if (HasBattleTarget() && TargetIsBoss())
                            {
                                if (IsSpellActive(Offguard) && IsOffCooldown(Offguard) && !HasStatusEffect(Debuffs.Offguard, CurrentTarget, true))
                                    return OriginalHook(Offguard);
                                if (IsSpellActive(PeculiarLight) && IsOffCooldown(PeculiarLight) && !HasStatusEffect(Debuffs.PeculiarLight, CurrentTarget, true))
                                    return OriginalHook(PeculiarLight);
                            }

                            if (IsSpellActive(MoonFlute) && !JustUsed(MoonFlute) && currentlyCasting != MoonFlute)
                                return OriginalHook(MoonFlute);
                        }

                        if (HasStatusEffect(Buffs.MoonFlute) || JustUsed(MoonFlute) || currentlyCasting == MoonFlute)
                        {
                            if (IsSpellActive(JKick) && IsOffCooldown(BLU.JKick))
                                return OriginalHook(JKick);
                            if (IsSpellActive(Quasar) && IsOffCooldown(BLU.Quasar))
                                return OriginalHook(Quasar);

                            // Alternate placement for Rose of Destruction to use under buffs
                            if (oddMinute)
                            {
                                if (IsOffCooldown(Swiftcast) && !HasStatusEffect(Buffs.Swiftcast) && IsSpellActive(RoseOfDestruction) && GetCooldown(RoseOfDestruction).CooldownRemaining < 1f)
                                    return OriginalHook(Swiftcast);

                                if (IsSpellActive(RoseOfDestruction) && GetCooldown(RoseOfDestruction).CooldownRemaining < 1f)
                                    return OriginalHook(RoseOfDestruction);
                            }

                            if (IsSpellActive(TripleTrident) && (IsOffCooldown(TripleTrident) || GetCooldown(TripleTrident).CooldownRemaining < 2f))
                                return OriginalHook(TripleTrident);

                            if (IsSpellActive(Nightbloom) && IsOffCooldown(Nightbloom))
                                return OriginalHook(Nightbloom);
                            if (IsSpellActive(BothEnds) && IsOffCooldown(BothEnds))
                                return OriginalHook(BothEnds);

                            if (dotOpener && (shouldBreathOfMagic || shouldMortalFlame))
                            {
                                if (!IsSpellActive(Bristle) || WasLastSpell(Bristle))
                                {
                                    if (IsSpellActive(FeatherRain) && IsOffCooldown(FeatherRain))
                                        return OriginalHook(FeatherRain).Retarget(MoonFlute,
                                            SimpleTarget.HardTarget.IfHostile() ??
                                            SimpleTarget.LastHostileHardTarget);

                                    if (IsSpellActive(Eruption) && IsOffCooldown(Eruption))
                                        return OriginalHook(Eruption).Retarget(MoonFlute,
                                            SimpleTarget.HardTarget.IfHostile() ??
                                            SimpleTarget.LastHostileHardTarget);

                                    if (IsSpellActive(SeaShanty) && IsOffCooldown(SeaShanty))
                                        return OriginalHook(SeaShanty);
                                }

                                if (IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Bristle) && !WasLastAction(Bristle) && (shouldBreathOfMagic || shouldMortalFlame))
                                    return OriginalHook(Bristle);

                                if (shouldBreathOfMagic)
                                    return OriginalHook(BreathOfMagic);

                                if (shouldMortalFlame)
                                    return OriginalHook(MortalFlame);
                            }
                            // Prevents the Winged Opener from inserting itself into the MF DoT opener after the MF DoT is applied
                            else if ((!dotOpener || alreadyDidMortalFlameOpener || WasLastSpell(WingedReprobation)) && GetStatusEffectStacks(Buffs.WingedReprobation) < 2)
                            {
                                if (!IsSpellActive(WingedReprobation) || WasLastSpell(WingedReprobation))
                                {
                                    if (IsSpellActive(FeatherRain) && IsOffCooldown(FeatherRain))
                                        return OriginalHook(FeatherRain).Retarget(MoonFlute,
                                            SimpleTarget.HardTarget.IfHostile() ??
                                            SimpleTarget.LastHostileHardTarget);

                                    if (IsSpellActive(Eruption) && IsOffCooldown(Eruption))
                                        return OriginalHook(Eruption).Retarget(MoonFlute,
                                            SimpleTarget.HardTarget.IfHostile() ??
                                            SimpleTarget.LastHostileHardTarget);

                                    if (IsSpellActive(SeaShanty) && IsOffCooldown(SeaShanty))
                                        return OriginalHook(SeaShanty);
                                }

                                // Use if 0 or 1 stacks, but not more than that.
                                if (!oddMinute && IsSpellActive(BLU.WingedReprobation) && GetCooldown(WingedReprobation).CooldownRemaining < 2f)
                                    return OriginalHook(BLU.WingedReprobation);
                            }
                            else
                            {
                                if (IsSpellActive(FeatherRain) && IsOffCooldown(FeatherRain))
                                    return OriginalHook(FeatherRain).Retarget(MoonFlute,
                                        SimpleTarget.HardTarget.IfHostile() ??
                                        SimpleTarget.LastHostileHardTarget);

                                if (IsSpellActive(Eruption) && IsOffCooldown(Eruption))
                                    return OriginalHook(Eruption).Retarget(MoonFlute,
                                        SimpleTarget.HardTarget.IfHostile() ??
                                        SimpleTarget.LastHostileHardTarget);

                                if (IsSpellActive(SeaShanty) && IsOffCooldown(SeaShanty))
                                    return OriginalHook(SeaShanty);
                            }

                            // CanWeave prevents this from firing before the GCD and delaying the whole thing. MortalFlame and Breath of Magic don't have a weave window tho
                            if ((CanWeave() || JustUsed(MortalFlame) || JustUsed(BreathOfMagic)))
                            {
                                if (IsSpellActive(ShockStrike) && IsOffCooldown(ShockStrike))
                                    return OriginalHook(ShockStrike);
                                if (IsSpellActive(MountainBuster) && IsOffCooldown(MountainBuster))
                                    return OriginalHook(MountainBuster);
                            }

                            if ((!dotOpener || alreadyDidMortalFlameOpener || WasLastSpell(WingedReprobation)) && IsSpellActive(BeingMortal) && IsOffCooldown(BeingMortal))
                                return OriginalHook(BeingMortal);

                            if ((oddMinute && shouldSongOfTorment))
                            {
                                // Probably got used on Rose of Destruction, but if it missed timing, we can use it here
                                if (IsOffCooldown(BLU.Swiftcast) && !HasStatusEffect(BLU.Buffs.Swiftcast) && (!IsSpellActive(Bristle) || WasLastSpell(Bristle)))
                                    return OriginalHook(BLU.Swiftcast);

                                // if we think theres not enough time to use the rest of the opener, skip bristle
                                if (IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Bristle) && !WasLastAction(Bristle) && openerTimer > 6)
                                    return OriginalHook(Bristle);

                                if (shouldSongOfTorment)
                                    return OriginalHook(SongOfTorment);
                            }

                            if (IsSpellActive(MatraMagic) && GetCooldown(MatraMagic).CooldownRemaining < 3f)
                            {
                                // if we think theres not enough time to use the rest of the opener, skip bristle. Shouldn't happen with proper SpS
                                if (IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Bristle) && !WasLastAction(Bristle) && openerTimer > 7)
                                    return OriginalHook(Bristle);

                                if (IsOffCooldown(BLU.Swiftcast) && !HasStatusEffect(BLU.Buffs.Swiftcast))
                                    return OriginalHook(BLU.Swiftcast);

                                // Cut short to fit Being Mortal and Phantom Flurry in if needed for ping/low sps
                                if (HasCharges(Surpanakha) && IsSpellActive(Surpanakha) && HasBattleTarget())
                                    return OriginalHook(Surpanakha);

                                if (IsOffCooldown(MatraMagic) || GetCooldown(MatraMagic).CooldownRemaining < 1f)
                                    return OriginalHook(MatraMagic);
                            }

                            if (IsSpellActive(BeingMortal) && IsOffCooldown(BeingMortal))
                                return OriginalHook(BeingMortal);

                            // If, somehow, there is still time and room for Glass Dance, do it here. This is non-standard and is expected to miss timing outside of the oddMinute window
                            if ((roomForGlassDance || openerTimer > 2) && IsSpellActive(GlassDance) && IsOffCooldown(GlassDance))
                                return OriginalHook(GlassDance);

                            if (IsSpellActive(BLU.PhantomFlurry) && IsOffCooldown(BLU.PhantomFlurry))
                                return OriginalHook(PhantomFlurry);

                            // The timing shouldn't work out for this... but just in case you got here before waning hits
                            if (HasStatusEffect(BLU.Buffs.PhantomFlurry) && GetStatusEffectRemainingTime(Buffs.PhantomFlurry) <= 1 && !HasStatusEffect(BLU.Debuffs.WaningNocturne))
                                return OriginalHook(PhantomFlurry);

                            // Optionally block cancelling the channel
                            if (HasStatusEffect(BLU.Buffs.PhantomFlurry))
                                return OriginalHook(All.SavageBlade);

                            // Supports alternating with Phantom Flurry during the Odd Minute Windows if Apok is enabled and BeingMortal isn't or if Phantom Flurry just isnt avaliable
                            if (IsSpellActive(Apokalypsis) && (IsOffCooldown(Apokalypsis) || HasStatusEffect(Buffs.Apokalypsis)) &&
                               (!IsSpellActive(PhantomFlurry) || (!IsOffCooldown(PhantomFlurry) && !HasStatusEffect(BLU.Buffs.PhantomFlurry))))
                                return OriginalHook(Apokalypsis);

                            // Block getting to the rest of the combos while bursting, filler spells are ok for Odd Minute or users that dont have everything for a full burst.
                            return OriginalHook(fillerspell);
                        }
                    }
                }
                #endregion

                #region Outside of Opener / Burst
                // Everything below is for when Moon Flute is not Active, or when we're not bursting. AKA most of the time
                if ((!HasStatusEffect(Buffs.MoonFlute) && !WasLastSpell(MoonFlute)) || !IsSpellActive(MoonFlute))
                {
                    #region Channeled Spells
                    if (!hasSilence)
                    {
                        // These two are up here due to the timed nature of their effects
                        if (IsSpellActive(ChelonianGate))
                        {
                            // Cancel Auspicious Trance to use Divine Cataract if it's avaliable
                            if (OriginalHook(ChelonianGate) == DivineCataract)
                                return OriginalHook(ChelonianGate);

                            // Option to hold Auspicious Trance by locking out actions with Savage Blade
                            if ((HasStatusEffect(Buffs.AuspiciousTrance) && GetCooldown(ChelonianGate).CooldownRemaining > (GetCooldown(ChelonianGate).CooldownTotal - 10)) ||
                                (WasLastSpell(ChelonianGate) && GetCooldown(ChelonianGate).CooldownRemaining > (GetCooldown(ChelonianGate).CooldownTotal - 2)))
                                return OriginalHook(All.SavageBlade);
                        }

                        if (IsSpellActive(PhantomFlurry))
                        {
                            // Use the finisher if the time is almost up
                            if (HasStatusEffect(Buffs.PhantomFlurry) && GetStatusEffectRemainingTime(Buffs.PhantomFlurry) <= 1)
                                return OriginalHook(PhantomFlurry);

                            // Option to hold until the last second by locking out actions with Savage Blade
                            if ((HasStatusEffect(Buffs.PhantomFlurry) && GetCooldown(PhantomFlurry).CooldownRemaining > 115) ||
                                (WasLastAbility(PhantomFlurry) && GetCooldown(PhantomFlurry).CooldownRemaining > 118))
                                return OriginalHook(All.SavageBlade);
                        }
                    }
                    #endregion

                    #region Raidwide Protection
                    // Raidwide DPS mits, try not to overlap
                    if (RaidWideCasting())
                    {
                        if (TargetIsCasting() && !JustUsed(Addle) && !JustUsed(CandyCane) && !JustUsed(MagicHammer))
                        {
                            if (IsOffCooldown(Addle) && !HasStatusEffect(Debuffs.Addle, CurrentTarget))
                                return Addle;
                            if (IsSpellActive(MagicHammer) && IsOffCooldown(MagicHammer) && !HasStatusEffect(Debuffs.Conked, CurrentTarget))
                                return MagicHammer;
                            if (IsSpellActive(CandyCane) && IsOffCooldown(CandyCane) && !HasStatusEffect(Debuffs.Caned, CurrentTarget))
                                return CandyCane;
                        }

                        // Try to avoid using right before a burst window since those GCD slots are spoken for
                        if (IsSpellActive(ColdFog) && IsOffCooldown(ColdFog) && ColdFog != WhiteDeath && timeUntilBurst > 22)
                            return ColdFog;
                    }
                    #endregion

                    #region OGCDs
                    // Outside of Burst window OGCDs
                    // A lot of these have funky Ranges so there are check in place to prevent waste

                    // This is high up on the priority chain becuase of how it's buff works to prevent other skills from dropping it
                    // It's going to clip, so skip the weave window check. Only use this here if Moon Flute is not enabled 
                    if (HasCharges(Surpanakha) && IsSpellActive(Surpanakha) && (!IsSpellActive(MoonFlute)) &&
                        HasBattleTarget() && IsFacingTarget() && targetDistance <= 16 && !hasAmnesia && !holdingBurst)
                        return OriginalHook(Surpanakha);

                    if (CanWeave() && !hasAmnesia && HasBattleTarget())
                    {
                        if (IsOffCooldown(LucidDreaming) && LocalPlayer?.CurrentMp <= 8000)
                            return LucidDreaming;

                        // If we're intentionally holding burst, dont use any of these spells
                        if (!holdingBurst)
                        {
                            // Glass dance is special, since it got kicked out of the burst window
                            if (IsSpellActive(GlassDance) && IsOffCooldown(GlassDance) && targetDistance <= 12 &&
                                (!IsSpellActive(MoonFlute) || (!holdForOddMinute && !roomForGlassDance)))
                                return OriginalHook(GlassDance);

                            // 30 second cooldowns
                            if (timeUntilBurst >= 15 || !IsSpellActive(MoonFlute))
                            {
                                if (IsSpellActive(FeatherRain) && IsOffCooldown(FeatherRain))
                                    return OriginalHook(FeatherRain).Retarget(MoonFlute,
                                        SimpleTarget.HardTarget.IfHostile() ??
                                        SimpleTarget.LastHostileHardTarget);

                                if (IsSpellActive(Eruption) && IsOffCooldown(Eruption))
                                    return OriginalHook(Eruption).Retarget(MoonFlute,
                                        SimpleTarget.HardTarget.IfHostile() ??
                                        SimpleTarget.LastHostileHardTarget);
                            }

                            // 60 second cooldowns
                            if ((timeUntilBurst >= 45 || (!IsSpellActive(MoonFlute))) && !holdForOddMinute)
                            {
                                if (IsSpellActive(ShockStrike) && IsOffCooldown(ShockStrike))
                                    return OriginalHook(ShockStrike);
                                if (IsSpellActive(MountainBuster) && IsOffCooldown(MountainBuster) && targetDistance <= 6 && IsFacingTarget())
                                    return OriginalHook(MountainBuster);

                                if (IsSpellActive(JKick) && IsOffCooldown(JKick))
                                    return OriginalHook(JKick);
                                if (IsSpellActive(Quasar) && IsOffCooldown(Quasar) && targetDistance <= 15)
                                    return OriginalHook(Quasar);
                            }

                            // You really shouldn't be using any cooldowns beyond this point......
                            // Hold for Moon Flute if the spell is active
                            if ((!IsSpellActive(MoonFlute)))
                            {
                                if (IsSpellActive(Nightbloom) && IsOffCooldown(Nightbloom) && targetDistance <= 10)
                                    return Nightbloom;
                                if (IsSpellActive(BothEnds) && IsOffCooldown(BothEnds) && targetDistance <= 20)
                                    return BothEnds;

                                if (IsSpellActive(SeaShanty) && IsOffCooldown(SeaShanty) && targetDistance <= 10)
                                    return OriginalHook(SeaShanty);

                                if (IsSpellActive(BeingMortal) && IsOffCooldown(BeingMortal) && targetDistance <= 10)
                                    return OriginalHook(BeingMortal);
                                if (IsSpellActive(Apokalypsis) && IsOffCooldown(Apokalypsis) && IsFacingTarget())
                                    return OriginalHook(Apokalypsis);

                                if (IsSpellActive(PhantomFlurry) && IsOffCooldown(PhantomFlurry) &&
                                    targetDistance <= 8 && IsFacingTarget())
                                    return OriginalHook(PhantomFlurry);

                                if (HasStatusEffect(BLU.Buffs.PhantomFlurry) && GetStatusEffectRemainingTime(Buffs.PhantomFlurry) <= 1 && !HasStatusEffect(BLU.Debuffs.WaningNocturne))
                                    return OriginalHook(PhantomFlurry);

                                if (HasStatusEffect(BLU.Buffs.PhantomFlurry))
                                    return OriginalHook(All.SavageBlade);
                            }

                        }

                    }
                    #endregion

                    #region GCDs & Utility
                    // Filler GCDs, Check for target to prevent spamming GCD buffs on yourself
                    if (!hasSilence && HasBattleTarget() && !HasStatusEffect(Buffs.MoonFlute))
                    {
                        if (IsSpellActive(FlyingSardine) && CanInterruptEnemy())
                            return OriginalHook(FlyingSardine);

                        if (IsSpellActive(Ultravibration) && IsOffCooldown(Ultravibration) &&
                            targetDistance < 6 && HasStatusEffect(Debuffs.DeepFreeze, CurrentTarget, true) && enemyLevel <= LocalPlayer?.Level)
                            return OriginalHook(Ultravibration);

                        if (IsSpellActive(Devour) && IsOffCooldown(Devour) && InMeleeRange())
                            return OriginalHook(Devour);

                        // Using timeUntilBurst to determine Odd Minute timing and avoid wasting before burst is ready
                        if ((!IsSpellActive(MoonFlute) || (IsSpellActive(MoonFlute) && timeUntilBurst >= 55)) && !hasSilence &&
                            TargetIsBoss())
                        {
                            if (IsSpellActive(Offguard) && IsOffCooldown(Offguard) && !HasStatusEffect(Debuffs.Offguard, CurrentTarget, true))
                                return OriginalHook(Offguard);
                            if (IsSpellActive(PeculiarLight) && IsOffCooldown(PeculiarLight) && !HasStatusEffect(Debuffs.PeculiarLight, CurrentTarget, true))
                                return OriginalHook(PeculiarLight);
                        }

                        if (IsSpellActive(BadBreath) && !HasStatusEffect(Debuffs.Malodorous, CurrentTarget, true) &&        // we only care about the mit tbh
                            targetDistance < 8 && IsFacingTarget() &&                                                       // Range checking, ensure it hits. BB doesnt change character rotation
                            TargetIsBoss() && !WasLastSpell(BadBreath))                                                     // Dont waste a GCD on trash unless you really want to && dont spam
                            return OriginalHook(BadBreath);

                        if (!holdingBurst && (timeUntilBurst >= 25 || (!IsSpellActive(MoonFlute))))
                        {
                            if (IsSpellActive(RoseOfDestruction) && IsOffCooldown(RoseOfDestruction))
                                return OriginalHook(RoseOfDestruction);
                        }

                        // Only use outside of Moon Flute is there is no moon flute
                        if (!holdingBurst && (!IsSpellActive(MoonFlute)) && IsOffCooldown(MatraMagic) && IsSpellActive(MatraMagic))
                        {
                            if (!HasStatusEffect(Buffs.Bristle) && !WasLastSpell(Bristle) && IsSpellActive(Bristle))
                                return OriginalHook(Bristle);

                            if (IsOffCooldown(MatraMagic))
                                return OriginalHook(MatraMagic);
                        }

                        if (IsSpellActive(TripleTrident))
                        {
                            if ((timeUntilBurst >= 90 || (!IsSpellActive(MoonFlute))) &&
                                (IsOffCooldown(TripleTrident) || GetCooldown(TripleTrident).CooldownRemaining < 5) && currentlyCasting != Tingle)
                            {
                                // Check for conflicting buffs, buffs take a second to apply so we check the last spell to prevent doublecasting
                                if (!HasStatusEffect(Buffs.Whistle) && !HasStatusEffect(Buffs.Bristle) && !WasLastSpell(Whistle) && !WasLastSpell(Bristle) && IsSpellActive(Whistle))
                                    return OriginalHook(Whistle);

                                // Same as above, but as an alternate case for if Whistle isn't avaliable
                                if (!HasStatusEffect(Buffs.Whistle) && !HasStatusEffect(Buffs.Bristle) && !WasLastSpell(Whistle) && !WasLastSpell(Bristle) && !IsSpellActive(Whistle) && IsSpellActive(Bristle))
                                    return OriginalHook(Bristle);

                                // Same checks as above
                                if (!HasStatusEffect(Buffs.Tingle) && !WasLastSpell(Tingle) && IsSpellActive(Tingle))
                                    return OriginalHook(Tingle);
                            }

                            // In theory, we hold for Moon Flute.. but here we are. Don't check for buffs, they should be applied by the time we reached this code
                            if (IsSpellActive(TripleTrident) && IsOffCooldown(TripleTrident) && (timeUntilBurst >= 90 || !IsSpellActive(MoonFlute)))
                                return OriginalHook(TripleTrident);
                        }

                        // We want to get this off cooldown ASAP, don't hold.
                        if (IsSpellActive(WingedReprobation) && HasStatusEffect(Buffs.WingedReprobation))
                            return OriginalHook(WingedReprobation);

                        // Limited time buff, don't hold.
                        if (IsSpellActive(ColdFog) && OriginalHook(ColdFog) == WhiteDeath)
                            return OriginalHook(ColdFog);

                        #region DoT Maintenence
                        // Lower priority, Inflicting niche statuses like Lightheaded, Dropsy, Petrification - Probably needs method of detecting immunity first

                        // Breath of Magic, Mortal Flame 
                        if ((IsSpellActive(BreathOfMagic) || IsSpellActive(MortalFlame)) && InCombat() && (holdingBurst || timeUntilBurst >= 45))
                        {
                            // Check for overlapping buffs, if DoTs *should* be applied, and try to prevent spamming since the buff doesnt apply instantly
                            if (!HasStatusEffect(Buffs.Bristle) && !HasStatusEffect(Buffs.Whistle) &&
                                (shouldBreathOfMagic || shouldMortalFlame) && !WasLastSpell(BLU.Bristle))
                                return OriginalHook(BLU.Bristle);

                            if (shouldBreathOfMagic)
                                return OriginalHook(BLU.BreathOfMagic);

                            if (shouldMortalFlame)
                                return OriginalHook(BLU.MortalFlame);
                        }

                        // Song of Torment
                        if (IsSpellActive(SongOfTorment) && InCombat() && (holdingBurst || timeUntilBurst >= 15))
                        {
                            if (IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Whistle) && !HasStatusEffect(Buffs.Bristle) &&
                                shouldSongOfTorment && !WasLastSpell(Bristle))
                                return OriginalHook(Bristle);

                            if (shouldSongOfTorment)
                                return OriginalHook(SongOfTorment);
                        }

                        #endregion

                        if (IsSpellActive(BloodDrain) && LocalPlayer.CurrentMp <= BLU_ST_DPS_BloodDrain)
                            return OriginalHook(BloodDrain);
                    }
                    #endregion

                }
                #endregion

                return OriginalHook(fillerspell);
            }

            return actionID;
        }
    }

    #endregion

    #region Advanced DPS Combos
    internal class BLU_ST_DPS : CustomCombo
    {
        bool alreadyDidMortalFlameOpener = false;
        protected internal override Preset Preset => Preset.BLU_ST_DPS;
        protected override uint Invoke(uint actionID)
        {
            #region Definitions & Functions
            var targetDistance = GetTargetDistance();
            var enemyLevel = GetEnemyLevel(); // This is used for Ultravibration and other Death Spells
            float openerTimer = GetStatusEffectRemainingTime(Buffs.MoonFlute);
            float timeUntilBurst = GetBurstTime(); // Checks enabled actions to determine when/if we can burst, specifically for out-of-burst action usage
            bool holdForOddMinute = BLU_ST_MoonFlute_OddMinute; // Do an odd minnute burst?
            bool oddMinute = holdForOddMinute && timeUntilBurst >= 45 && timeUntilBurst <= 105; // This is admittedly clumsy work... might miss timing
            float targetHp = GetTargetHPPercent();
            bool hasSilence = HasStatusEffect(7); // Prevents Spells
            bool hasPacification = HasStatusEffect(6); // Prevents Weaponskills
            bool hasAmnesia = HasStatusEffect(5); // Prevents Abilities
            uint currentlyCasting = LocalPlayer.CastActionId; // Used to prevent double casting a spell while waiting for it's buff to apply

            // DoT Management
            bool shouldBreathOfMagic = IsEnabled(Preset.BLU_ST_BreathOfMagic) && IsSpellActive(BreathOfMagic) && targetHp >= BLU_ST_BreathOfMagic_HPThreshold && !WasLastSpell(BreathOfMagic) && IsFacingTarget() &&
                                        (!HasStatusEffect(Debuffs.BreathOfMagic, CurrentTarget, true) || GetStatusEffectRemainingTime(Debuffs.BreathOfMagic, CurrentTarget, true) <= BLU_ST_BreathOfMagic_Reapply);

            bool shouldMortalFlame = IsEnabled(Preset.BLU_ST_MortalFlame) && IsSpellActive(MortalFlame) && (TargetIsBoss() || BLU_ST_MortalFlame_BossCheck == 0) && !WasLastSpell(MortalFlame) &&
                                        !HasStatusEffect(Debuffs.MortalFlame, CurrentTarget, true);

            // Also check against Nightbloom's existence and cooldown to determine if it is worth applying Song of Torment since they share a debuff, reapply early if using during the oddminute burst window
            bool shouldSongOfTorment = IsEnabled(Preset.BLU_ST_SongOfTorment) && IsSpellActive(SongOfTorment) && targetHp >= BLU_ST_SongOfTorment_HPThreshold && !WasLastSpell(SongOfTorment) &&
                                        ((!IsSpellActive(Nightbloom) || !IsEnabled(Preset.BLU_ST_NightEnds) || IsEnabled(Preset.BLU_ST_HoldBurst)) || (IsSpellActive(Nightbloom) && IsEnabled(Preset.BLU_ST_NightEnds) && GetCooldownRemainingTime(Nightbloom) > 15 && GetCooldownRemainingTime(Nightbloom) < 105)) &&
                                        ((!HasStatusEffect(Debuffs.Bleeding, CurrentTarget, true) || GetStatusEffectRemainingTime(Debuffs.Bleeding, CurrentTarget, true) <= BLU_ST_SongOfTorment_Reapply) || (oddMinute && openerTimer > 0));

            // DoT Opener requires SpS of <= 2.2, enforce that here to prevent messing up MoonFlute
            bool dotOpener = ((IsEnabled(Preset.BLU_ST_MortalFlame) && IsSpellActive(MortalFlame) && (TargetIsBoss() || BLU_ST_MortalFlame_BossCheck == 0)) || (IsEnabled(Preset.BLU_ST_BreathOfMagic) && IsSpellActive(BreathOfMagic)) &&
                              GetCooldown(WaterCannon).BaseCooldownTotal < 2.21);

            // Track if the opener has already been done or reset out of combat. Mortal Flame is done halfway through Moon Flute so this keeps track of which opener we're using
            if (!InCombat()) alreadyDidMortalFlameOpener = false;
            if (HasStatusEffect(Debuffs.MortalFlame, CurrentTarget, true) && HasStatusEffect(Debuffs.WaningNocturne)) alreadyDidMortalFlameOpener = true;

            // Burst Holding option, immediately disregard if the user has manually activated Moon Flute or has toggled this option off
            bool holdingBurst = (IsEnabled(Preset.BLU_ST_HoldBurst) && !HasStatusEffect(Buffs.MoonFlute) && currentlyCasting != MoonFlute);

            // The time offsets here are based on the skill's placement in the burst window, with enough time to have them ready by the time Moon Flute is Cast + Active to avoid ogcd drift in full uptime
            bool moonfluteOpenerReady = (!holdingBurst && (TargetIsBoss() || BLU_ST_MoonFlute_BossCheck == 0) &&
                (((GetCooldownRemainingTime(BLU.JKick) < 5 || GetCooldownRemainingTime(BLU.Quasar) < 5 || ((!IsSpellActive(JKick) && !IsSpellActive(Quasar)) || !IsEnabled(Preset.BLU_ST_JKickQuasar))) &&
                (GetCooldownRemainingTime(BLU.TripleTrident) < 5 || (!IsSpellActive(TripleTrident)) || IsEnabled(Preset.BLU_ST_TripleTrident)) &&
                (GetCooldownRemainingTime(BLU.Nightbloom) < 7 || GetCooldownRemainingTime(BLU.BothEnds) < 7 || ((!IsSpellActive(Nightbloom) && !IsSpellActive(BothEnds)) || !IsEnabled(Preset.BLU_ST_NightEnds))) &&
                (GetCooldownRemainingTime(BLU.Eruption) < 8 || GetCooldownRemainingTime(BLU.FeatherRain) < 8 || ((!IsSpellActive(Eruption) && !IsSpellActive(FeatherRain)) || !IsEnabled(Preset.BLU_ST_FeathEruption))) &&
                (GetCooldownRemainingTime(BLU.SeaShanty) < 9 || (!IsSpellActive(SeaShanty)) || IsEnabled(Preset.BLU_ST_SeaShanty)) &&
                (GetCooldownRemainingTime(BLU.ShockStrike) < 11 || GetCooldownRemainingTime(BLU.MountainBuster) < 11 || ((!IsSpellActive(ShockStrike) && !IsSpellActive(MountainBuster)) || !IsEnabled(Preset.BLU_ST_ShockBuster))) &&
                (GetCooldownRemainingTime(BLU.Swiftcast) < 12) &&
                (GetRemainingCharges(BLU.Surpanakha) == 4 || (GetRemainingCharges(BLU.Surpanakha) >= 3 && GetCooldownRemainingTime(BLU.Surpanakha) <= 15) || (!IsSpellActive(Surpanakha)) || IsEnabled(Preset.BLU_ST_Surpanakha)) &&
                (GetCooldownRemainingTime(BLU.BeingMortal) < 17 || GetCooldownRemainingTime(BLU.Apokalypsis) < 17 || ((!IsSpellActive(Apokalypsis) && !IsSpellActive(BeingMortal)) || !IsEnabled(Preset.BLU_ST_BeingApok))) &&
                (GetCooldownRemainingTime(BLU.PhantomFlurry) < 18 || (!IsSpellActive(PhantomFlurry)) || IsEnabled(Preset.BLU_ST_PhantomFlurry)))

                ||

                // Odd Minute Shenanegans
                (holdForOddMinute && oddMinute &&
                (GetCooldownRemainingTime(BLU.JKick) < 5 || GetCooldownRemainingTime(BLU.Quasar) < 5 || ((!IsSpellActive(JKick) && !IsSpellActive(Quasar)) || !IsEnabled(Preset.BLU_ST_JKickQuasar))) &&
                (GetCooldownRemainingTime(BLU.Eruption) < 8 || GetCooldownRemainingTime(BLU.FeatherRain) < 8 || ((!IsSpellActive(Eruption) && !IsSpellActive(FeatherRain)) || !IsEnabled(Preset.BLU_ST_FeathEruption))) &&
                (GetCooldownRemainingTime(BLU.TripleTrident) > 15 || (!IsSpellActive(TripleTrident)) || IsEnabled(Preset.BLU_ST_TripleTrident)) &&
                (GetRemainingCharges(BLU.Surpanakha) < 3 || (!IsSpellActive(Surpanakha)) || IsEnabled(Preset.BLU_ST_Surpanakha)))
                ));


            // This spell is outclassed by the other Primals, if any other Primal is not active, this will take their place in the Burst
            // If ALL primals are enabled, move Glass Dance to the Odd Minute window, or just use outside of burst as options allow
            bool roomForGlassDance = (
                !IsEnabled(Preset.BLU_ST_JKickQuasar) || (!IsSpellActive(JKick) && !IsSpellActive(Quasar)) ||
                !IsEnabled(Preset.BLU_ST_NightEnds) || (!IsSpellActive(Nightbloom) && !IsSpellActive(BothEnds)) ||
                !IsEnabled(Preset.BLU_ST_FeathEruption) || (!IsSpellActive(FeatherRain) && !IsSpellActive(Eruption)) ||
                !IsEnabled(Preset.BLU_ST_SeaShanty) || !IsSpellActive(SeaShanty) ||
                !IsEnabled(Preset.BLU_ST_ShockBuster) || (!IsSpellActive(ShockStrike) && !IsSpellActive(MountainBuster)) ||
                !IsEnabled(Preset.BLU_ST_Surpanakha) || !IsSpellActive(Surpanakha) ||
                !IsEnabled(Preset.BLU_ST_BeingApok) || (!IsSpellActive(BeingMortal) && !IsSpellActive(Apokalypsis)) ||
                !IsEnabled(Preset.BLU_ST_PhantomFlurry) || !IsSpellActive(PhantomFlurry)
                );

            // Used for death spells
            double GetEnemyLevel()
            {
                if (CurrentTarget != null && CurrentTarget is IBattleChara enemy)
                    return enemy.Level;

                // Intentionally returns higher than the player's level if no target to avoid blowing ultravibration on nothing
                return 101; 
            }

            float GetBurstTime()
            {
                // Go through spells with longer cooldowns to determine when the next burst window will be ready, offset by where the spell is in the burst
                // Iterate though a few spells in case users don't have them all yet. If none of these are enabled then are we really even bursting?
                // Don't hold anything if is there is no Moon Flute to buff it, All checks are for > time so making the cooldown 120 is effective
                if (!IsSpellActive(MoonFlute)) return 120;
                if (IsSpellActive(PhantomFlurry) && !IsOffCooldown(PhantomFlurry)) return GetCooldown(PhantomFlurry).CooldownRemaining - 18;
                if (IsSpellActive(BeingMortal) && !IsOffCooldown(BeingMortal)) return GetCooldown(BeingMortal).CooldownRemaining - 17;
                if (IsSpellActive(Apokalypsis) && !IsOffCooldown(Apokalypsis)) return GetCooldown(Apokalypsis).CooldownRemaining - 17;
                if (IsSpellActive(SeaShanty) && !IsOffCooldown(SeaShanty)) return GetCooldown(SeaShanty).CooldownRemaining - 9;
                if (IsSpellActive(Nightbloom) && !IsOffCooldown(Nightbloom)) return GetCooldown(Nightbloom).CooldownRemaining - 7;
                if (IsSpellActive(BothEnds) && !IsOffCooldown(BothEnds)) return GetCooldown(BothEnds).CooldownRemaining - 7;
                if (IsSpellActive(TripleTrident) && !IsOffCooldown(TripleTrident)) return GetCooldown(TripleTrident).CooldownRemaining - 5;
                if (IsSpellActive(ShockStrike) && !IsOffCooldown(ShockStrike)) return GetCooldown(ShockStrike).CooldownRemaining - 11;
                if (IsSpellActive(MountainBuster) && !IsOffCooldown(MountainBuster)) return GetCooldown(MountainBuster).CooldownRemaining - 11;
                if (IsSpellActive(JKick) && !IsOffCooldown(JKick)) return GetCooldown(JKick).CooldownRemaining - 5;
                if (IsSpellActive(Quasar) && !IsOffCooldown(Quasar)) return GetCooldown(Quasar).CooldownRemaining - 5;

                return 0;
            }

            // Breath of Magic, Bad Breath, Surpanakha and a few other spells do not turn the player to face their targets, this helps ensure that spells land.
            bool IsFacingTarget()
            {
                if (LocalPlayer == null || CurrentTarget == null) return false; // Not facing anything if there isnt anything

                Vector2 a = new Vector2(LocalPlayer.Position.X, LocalPlayer.Position.Z); // X.Y of Player
                Vector2 b = new Vector2(CurrentTarget.Position.X, CurrentTarget.Position.Z); // X.Y of Target
                var rot = LocalPlayer.Rotation; // Radian Angle of player's facing direction
                var mag = new Vector2(MathF.Sin(rot), MathF.Cos(rot)); // Magnitude, Rotation converted into Vector2 to be normalized
                var dir = Vector2.Dot(Vector2.Normalize(b - a), Vector2.Normalize(mag)); // This is the dotProduct to determine direction

                if (dir > 0.60) // Range -1 to 1, where negative is facing away. 0.5 is 90 deg; 0.75 is 45 deg, -0.5 is 270, etc.
                {
                    return true;
                }
                // TODO: Force player to face target?? Provide alternate action if not facing??
                else return false;
            }

            var fillerspell = GetFillerSpellST();

            uint GetFillerSpellST()
            {
                // Currently defaulting to 0 for Automatic, but leaving this here for later just in case.
                uint filler_spell_opt = 0; // formerly: ST_filler_spells.Values.ElementAt(BLU_ST_Filler);
                // Get Selected ST Filler Spell from config
                if (filler_spell_opt != 0 && IsSpellActive(filler_spell_opt))
                    return filler_spell_opt;
                // If "Automatic" was selected or the user-defined spell is unavaliable, try to find a spell based on what the user has enabled, or in the event of multiple spells being active, which is better suited to the situation.
                // This is currently the default behavior.
                else
                {
                    // Special Combos - If you have these spells active, and the situation comes up, might as well use them
                    if (IsSpellActive(DrillCannons) && HasStatusEffect(Debuffs.Petrification, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(DrillCannons);
                    if (IsSpellActive(HighVoltage) && HasStatusEffect(Debuffs.Dropsy, CurrentTarget, true) && targetDistance <= 12)
                        return OriginalHook(HighVoltage);
                    if (IsSpellActive(SharpenedKnife) && (HasStatusEffect(Debuffs.Stun, CurrentTarget, true) || HasStatusEffect(Debuffs.Stun2, CurrentTarget, true)) && InMeleeRange())
                        return OriginalHook(SharpenedKnife);
                    if (IsSpellActive(DragonsVoice) && HasStatusEffect(Debuffs.DeepFreeze, CurrentTarget, true) && targetDistance >= 8 && targetDistance <= 20) // Ultravibration options have higher priority than this
                        return OriginalHook(DragonsVoice);
                    if (IsSpellActive(Northerlies) && HasStatusEffect(Debuffs.Dropsy, CurrentTarget, true) && targetDistance <= 6)
                        return OriginalHook(Northerlies);
                    if (IsSpellActive(PeripheralSynthesis) && HasStatusEffect(Debuffs.Lightheaded, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(PeripheralSynthesis);
                    if (IsSpellActive(BlackKnightsTour) && HasStatusEffect(Debuffs.Slow, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(BlackKnightsTour);
                    if (IsSpellActive(WhiteKnightsTour) && HasStatusEffect(Debuffs.Bind, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(WhiteKnightsTour);
                    if (IsSpellActive(DeepClean) && HasStatusEffect(Debuffs.Begrimed, CurrentTarget, true) && targetDistance <= 25)
                        return OriginalHook(DeepClean);
                    if (IsSpellActive(ConvictionMarcato) && HasStatusEffect(Buffs.WingedRedemption))
                        return OriginalHook(ConvictionMarcato);

                    // Melee Check + Moving OR Tanking OR Nothing else to use
                    if (IsSpellActive(GoblinPunch) &&
                       ((InMeleeRange() && (IsMoving() || (OnTargetsFront() || HasStatusEffect(Buffs.TankMimicry) || HasStatusEffect(Buffs.MightyGuard)))) ||
                       (!IsSpellActive(Blaze) && !IsSpellActive(SonicBoom) && !IsSpellActive(FireAngon) && !IsSpellActive(AbyssalTransfixion))))
                        return OriginalHook(GoblinPunch);
                    // The gold standard. Short cast time, damage + range. If this is active, use it by default
                    if (IsSpellActive(SonicBoom))
                        return OriginalHook(SonicBoom);
                    // Physical ST Spell, used on a few Masked Carnivale stages, prio over other fillers if active. Prio over Angon bc of a carnivale interaction
                    if (IsSpellActive(AbyssalTransfixion))
                        return OriginalHook(AbyssalTransfixion);
                    // Has an AOE Component and a short cast time, 10 potency less than SonicBoom but the user has it active so...
                    if (IsSpellActive(FireAngon))
                        return OriginalHook(FireAngon);
                    // Has an AOE Component with niche usecases, only really viable if Nothing better exists
                    if (IsSpellActive(Blaze))
                        return OriginalHook(Blaze);
                    // Worst Case Scenario...... Find something
                    foreach (KeyValuePair<string, uint> entry in all_filler_spells)
                    {
                        if (IsSpellActive(entry.Value))
                            return OriginalHook(entry.Value);
                    }
                    return WaterCannon;
                }
            }
            #endregion

            if (actionID == WaterCannon)
            {
                #region Moon Flute Opener / Burst
                // Enabling or disabling BLU_ST_MoonFlute effective determines if the opener / burst can happen, but resources *won't* be held for it
                // Use BLU_ST_HoldBurst to actually hold everything for manual moon flute usage since a BLU burst hold macro would require more lines than vanilla macros allow
                if (IsEnabled(Preset.BLU_ST_MoonFlute) && IsSpellActive(MoonFlute) && !holdingBurst)
                {
                    if (!hasAmnesia && !hasSilence && HasBattleTarget())
                    {
                        if (!HasStatusEffect(Buffs.MoonFlute) && moonfluteOpenerReady)
                        {
                            // Pre-Burst Utilities
                            if (IsEnabled(Preset.BLU_ST_Devour) && IsSpellActive(BLU.Devour) && IsOffCooldown(BLU.Devour) && InMeleeRange() && HasBattleTarget())
                                return OriginalHook(BLU.Devour);


                            // Cooldown check prevents usage in Odd Minute Window when Triple Trident isn't up.
                            if (IsEnabled(Preset.BLU_ST_Whistle) && IsEnabled(Preset.BLU_ST_TripleTrident) && IsSpellActive(TripleTrident) && GetCooldown(TripleTrident).CooldownRemaining < 5 && currentlyCasting != BLU.Tingle && HasBattleTarget())
                            {
                                if (IsSpellActive(Whistle) && !HasStatusEffect(Buffs.Whistle) && !WasLastAction(Whistle))
                                    return OriginalHook(Whistle);
                                // Use this if user doesn't have Whistle
                                if (IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Whistle) && !HasStatusEffect(Buffs.Bristle) && !WasLastAction(Whistle) && !WasLastAction(Bristle))
                                    return OriginalHook(Bristle);

                                if (BLU_ST_Tingle && IsSpellActive(Tingle) && !HasStatusEffect(Buffs.Tingle) && !WasLastSpell(Tingle))
                                    return OriginalHook(Tingle);
                            }

                            // Standard timing Rose of Destruction
                            if (IsEnabled(Preset.BLU_ST_RoseofD) && IsSpellActive(RoseOfDestruction) && GetCooldown(RoseOfDestruction).CooldownRemaining < 1f && HasBattleTarget() && !oddMinute)
                                return OriginalHook(RoseOfDestruction);

                            // Odd Minute Buff for Rose of Destruction
                            if (IsEnabled(Preset.BLU_ST_RoseofD) && IsSpellActive(RoseOfDestruction) && GetCooldown(RoseOfDestruction).CooldownRemaining < 2.3f && oddMinute &&
                                IsEnabled(Preset.BLU_ST_Whistle) && IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Whistle) && !HasStatusEffect(Buffs.Bristle) && !WasLastAction(Whistle) && !WasLastAction(Bristle))
                                return OriginalHook(Bristle);

                            // Squeeze this in as close to the burst as possible to maximize usage without sacrificing dps within the burst window
                            if (IsEnabled(Preset.BLU_ST_OffLight) && HasBattleTarget() && (TargetIsBoss() || BLU_ST_OffLightBossCheck == 0))
                            {
                                if (IsSpellActive(Offguard) && IsOffCooldown(Offguard) && !HasStatusEffect(Debuffs.Offguard, CurrentTarget, true))
                                    return OriginalHook(Offguard);
                                if (IsSpellActive(PeculiarLight) && IsOffCooldown(PeculiarLight) && !HasStatusEffect(Debuffs.PeculiarLight, CurrentTarget, true))
                                    return OriginalHook(PeculiarLight);
                            }

                            if (IsSpellActive(MoonFlute) && !JustUsed(MoonFlute) && currentlyCasting != MoonFlute)
                                return OriginalHook(MoonFlute);
                        }

                        if (HasStatusEffect(Buffs.MoonFlute) || JustUsed(MoonFlute) || currentlyCasting == MoonFlute)
                        {
                            if (IsEnabled(Preset.BLU_ST_JKickQuasar))
                            {
                                if (IsSpellActive(JKick) && IsOffCooldown(BLU.JKick))
                                    return OriginalHook(JKick);
                                if (IsSpellActive(Quasar) && IsOffCooldown(BLU.Quasar))
                                    return OriginalHook(Quasar);
                            }

                            // Alternate placement for Rose of Destruction to use under buffs
                            if (oddMinute)
                            {
                                if (IsOffCooldown(Swiftcast) && !HasStatusEffect(Buffs.Swiftcast) && IsEnabled(Preset.BLU_ST_RoseofD) && IsSpellActive(RoseOfDestruction) && GetCooldown(RoseOfDestruction).CooldownRemaining < 1f)
                                    return OriginalHook(Swiftcast);

                                if (IsEnabled(Preset.BLU_ST_RoseofD) && IsSpellActive(RoseOfDestruction) && GetCooldown(RoseOfDestruction).CooldownRemaining < 1f)
                                    return OriginalHook(RoseOfDestruction);
                            }

                            if (IsEnabled(Preset.BLU_ST_TripleTrident) && IsSpellActive(TripleTrident) && (IsOffCooldown(TripleTrident) || GetCooldown(TripleTrident).CooldownRemaining < 2f))
                                return OriginalHook(TripleTrident);

                            if (IsEnabled(Preset.BLU_ST_NightEnds))
                            {
                                if (IsSpellActive(Nightbloom) && IsOffCooldown(Nightbloom))
                                    return OriginalHook(Nightbloom);
                                if (IsSpellActive(BothEnds) && IsOffCooldown(BothEnds))
                                    return OriginalHook(BothEnds);
                            }

                            if (dotOpener && (shouldBreathOfMagic || shouldMortalFlame))
                            {
                                if (IsEnabled(Preset.BLU_ST_FeathEruption) && (!IsEnabled(Preset.BLU_ST_Whistle) || !IsSpellActive(Bristle) || WasLastSpell(Bristle)))
                                {
                                    if (IsSpellActive(FeatherRain) && IsOffCooldown(FeatherRain))
                                        return OriginalHook(FeatherRain).Retarget(MoonFlute,
                                            SimpleTarget.HardTarget.IfHostile() ??
                                            SimpleTarget.LastHostileHardTarget);

                                    if (IsSpellActive(Eruption) && IsOffCooldown(Eruption))
                                        return OriginalHook(Eruption).Retarget(MoonFlute,
                                            SimpleTarget.HardTarget.IfHostile() ??
                                            SimpleTarget.LastHostileHardTarget);

                                    if (IsEnabled(Preset.BLU_ST_SeaShanty) && IsSpellActive(SeaShanty) && IsOffCooldown(SeaShanty))
                                        return OriginalHook(SeaShanty);
                                }

                                if (IsEnabled(Preset.BLU_ST_Whistle) && IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Bristle) && !WasLastAction(Bristle) && (shouldBreathOfMagic || shouldMortalFlame))
                                    return OriginalHook(Bristle);

                                if (shouldBreathOfMagic)
                                    return OriginalHook(BreathOfMagic);

                                if (shouldMortalFlame)
                                    return OriginalHook(MortalFlame);
                            }
                            // Prevents the Winged Opener from inserting itself into the MF DoT opener after the MF DoT is applied
                            else if ((!dotOpener || alreadyDidMortalFlameOpener || WasLastSpell(WingedReprobation)) && GetStatusEffectStacks(Buffs.WingedReprobation) < 2)
                            {
                                if (IsEnabled(Preset.BLU_ST_FeathEruption) && (!IsEnabled(Preset.BLU_ST_Winged) || !IsSpellActive(WingedReprobation) || WasLastSpell(WingedReprobation)))
                                {
                                    if (IsSpellActive(FeatherRain) && IsOffCooldown(FeatherRain))
                                        return OriginalHook(FeatherRain).Retarget(MoonFlute,
                                            SimpleTarget.HardTarget.IfHostile() ??
                                            SimpleTarget.LastHostileHardTarget);

                                    if (IsSpellActive(Eruption) && IsOffCooldown(Eruption))
                                        return OriginalHook(Eruption).Retarget(MoonFlute,
                                            SimpleTarget.HardTarget.IfHostile() ??
                                            SimpleTarget.LastHostileHardTarget);

                                    if (IsEnabled(Preset.BLU_ST_SeaShanty) && IsSpellActive(SeaShanty) && IsOffCooldown(SeaShanty))
                                        return OriginalHook(SeaShanty);
                                }

                                // Use if 0 or 1 stacks, but not more than that.
                                if (!oddMinute && IsSpellActive(BLU.WingedReprobation) && GetCooldown(WingedReprobation).CooldownRemaining < 2f)
                                    return OriginalHook(BLU.WingedReprobation);
                            }
                            else
                            {
                                if (IsEnabled(Preset.BLU_ST_FeathEruption))
                                {
                                    if (IsSpellActive(FeatherRain) && IsOffCooldown(FeatherRain))
                                        return OriginalHook(FeatherRain).Retarget(MoonFlute,
                                            SimpleTarget.HardTarget.IfHostile() ??
                                            SimpleTarget.LastHostileHardTarget);

                                    if (IsSpellActive(Eruption) && IsOffCooldown(Eruption))
                                        return OriginalHook(Eruption).Retarget(MoonFlute,
                                            SimpleTarget.HardTarget.IfHostile() ??
                                            SimpleTarget.LastHostileHardTarget);
                                }

                                if (IsEnabled(Preset.BLU_ST_SeaShanty) && IsSpellActive(SeaShanty) && IsOffCooldown(SeaShanty))
                                    return OriginalHook(SeaShanty);
                            }

                            // CanWeave prevents this from firing before the GCD and delaying the whole thing. MortalFlame and Breath of Magic don't have a weave window tho
                            if (IsEnabled(Preset.BLU_ST_ShockBuster) && (CanWeave() || JustUsed(MortalFlame) || JustUsed(BreathOfMagic)))
                            {
                                if (IsSpellActive(ShockStrike) && IsOffCooldown(ShockStrike))
                                    return OriginalHook(ShockStrike);
                                if (IsSpellActive(MountainBuster) && IsOffCooldown(MountainBuster))
                                    return OriginalHook(MountainBuster);
                            }

                            if ((!dotOpener || alreadyDidMortalFlameOpener || WasLastSpell(WingedReprobation)) && IsEnabled(Preset.BLU_ST_BeingApok) && IsSpellActive(BeingMortal) && IsOffCooldown(BeingMortal))
                                return OriginalHook(BeingMortal);

                            if ((oddMinute && shouldSongOfTorment))
                            {
                                // Probably got used on Rose of Destruction, but if it missed timing, we can use it here
                                if (IsOffCooldown(BLU.Swiftcast) && !HasStatusEffect(BLU.Buffs.Swiftcast) && (!IsEnabled(Preset.BLU_ST_Whistle) || !IsSpellActive(Bristle) || WasLastSpell(Bristle)))
                                    return OriginalHook(BLU.Swiftcast);

                                // if we think theres not enough time to use the rest of the opener, skip bristle
                                if (IsEnabled(Preset.BLU_ST_Whistle) && IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Bristle) && !WasLastAction(Bristle) && openerTimer > 6)
                                    return OriginalHook(Bristle);

                                if (shouldSongOfTorment)
                                    return OriginalHook(SongOfTorment);
                            }

                            if (IsEnabled(Preset.BLU_ST_MatraMagic) && IsSpellActive(MatraMagic) && GetCooldown(MatraMagic).CooldownRemaining < 3f)
                            {
                                // if we think theres not enough time to use the rest of the opener, skip bristle. Shouldn't happen with proper SpS
                                if (IsEnabled(Preset.BLU_ST_Whistle) && IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Bristle) && !WasLastAction(Bristle) && openerTimer > 7)
                                    return OriginalHook(Bristle);

                                if (IsOffCooldown(BLU.Swiftcast) && !HasStatusEffect(BLU.Buffs.Swiftcast))
                                    return OriginalHook(BLU.Swiftcast);

                                if (IsEnabled(Preset.BLU_ST_Surpanakha) && HasCharges(Surpanakha) && IsSpellActive(Surpanakha) && HasBattleTarget())
                                    return OriginalHook(Surpanakha);

                                if (IsOffCooldown(MatraMagic) || GetCooldown(MatraMagic).CooldownRemaining < 1f)
                                    return OriginalHook(MatraMagic);
                            }

                            if (IsEnabled(Preset.BLU_ST_BeingApok) && IsSpellActive(BeingMortal) && IsOffCooldown(BeingMortal))
                                return OriginalHook(BeingMortal);

                            // If, somehow, there is still time and room for Glass Dance, do it here. This is non-standard and is expected to miss timing outside of the oddMinute window
                            if ((roomForGlassDance || openerTimer > 2) && IsEnabled(Preset.BLU_ST_GlassDance) && IsSpellActive(GlassDance) && IsOffCooldown(GlassDance))
                                return OriginalHook(GlassDance);

                            if (IsEnabled(Preset.BLU_ST_PhantomFlurry) && IsSpellActive(BLU.PhantomFlurry) && IsOffCooldown(BLU.PhantomFlurry))
                                return OriginalHook(PhantomFlurry);

                            // The timing shouldn't work out for this... but just in case you got here before waning hits
                            if (BLU_ST_PhantomFinisher && HasStatusEffect(BLU.Buffs.PhantomFlurry) && GetStatusEffectRemainingTime(Buffs.PhantomFlurry) <= 1 && !HasStatusEffect(BLU.Debuffs.WaningNocturne))
                                return OriginalHook(PhantomFlurry);

                            // Optionally block cancelling the channel
                            if (BLU_ST_PhantomFinisherCast && HasStatusEffect(BLU.Buffs.PhantomFlurry))
                                return OriginalHook(All.SavageBlade);

                            // Supports alternating with Phantom Flurry during the Odd Minute Windows if Apok is enabled and BeingMortal isn't or if Phantom Flurry just isnt avaliable
                            if (IsEnabled(Preset.BLU_ST_BeingApok) && IsSpellActive(Apokalypsis) && (IsOffCooldown(Apokalypsis) || HasStatusEffect(Buffs.Apokalypsis)) &&
                               (!IsEnabled(Preset.BLU_ST_PhantomFlurry) || !IsSpellActive(PhantomFlurry) || (!IsOffCooldown(PhantomFlurry) && !HasStatusEffect(BLU.Buffs.PhantomFlurry))))
                                return OriginalHook(Apokalypsis);

                            // Block getting to the rest of the combos while bursting, filler spells are ok for Odd Minute or users that dont have everything for a full burst.
                            return OriginalHook(fillerspell);
                        }
                    }
                }
                #endregion

                #region Outside of Opener / Burst
                // Everything below is for when Moon Flute is not Active, or when we're not bursting. AKA most of the time
                if ((!HasStatusEffect(Buffs.MoonFlute) && !WasLastSpell(MoonFlute)) || !IsSpellActive(MoonFlute) || !IsEnabled(Preset.BLU_ST_MoonFlute))
                {
                    #region Channeled Spells
                    if (!hasSilence)
                    {
                        // These two are up here due to the timed nature of their effects
                        if (IsSpellActive(ChelonianGate) && IsEnabled(Preset.BLU_ST_DivineCataract))
                        {
                            // Cancel Auspicious Trance to use Divine Cataract if it's avaliable
                            if (OriginalHook(ChelonianGate) == DivineCataract)
                                return OriginalHook(ChelonianGate);

                            // Option to hold Auspicious Trance by locking out actions with Savage Blade
                            if (BLU_ST_AuspiciousTrance == true &&
                                (HasStatusEffect(Buffs.AuspiciousTrance) && GetCooldown(ChelonianGate).CooldownRemaining > (GetCooldown(ChelonianGate).CooldownTotal - 10)) ||
                                (WasLastSpell(ChelonianGate) && GetCooldown(ChelonianGate).CooldownRemaining > (GetCooldown(ChelonianGate).CooldownTotal - 2)))
                                return OriginalHook(All.SavageBlade);
                        }

                        if (IsSpellActive(PhantomFlurry) && IsEnabled(Preset.BLU_ST_PhantomFlurry))
                        {
                            // Use the finisher if the time is almost up
                            if (BLU_ST_PhantomFinisher == true &&
                                HasStatusEffect(Buffs.PhantomFlurry) && GetStatusEffectRemainingTime(Buffs.PhantomFlurry) <= 1)
                                return OriginalHook(PhantomFlurry);

                            // Option to hold until the last second by locking out actions with Savage Blade
                            if (BLU_ST_PhantomFinisherCast == true &&
                                (HasStatusEffect(Buffs.PhantomFlurry) && GetCooldown(PhantomFlurry).CooldownRemaining > 115) ||
                                (WasLastAbility(PhantomFlurry) && GetCooldown(PhantomFlurry).CooldownRemaining > 118))
                                return OriginalHook(All.SavageBlade);
                        }
                    }
                    #endregion

                    #region Raidwide Protection
                    // Raidwide DPS mits, try not to overlap
                    if (RaidWideCasting())
                    {
                        if (RaidWideCasting() && TargetIsCasting() && !JustUsed(Addle) && !JustUsed(CandyCane) && !JustUsed(MagicHammer))
                        {
                            if (IsEnabled(Preset.BLU_ST_DPS_Addle) && IsOffCooldown(Addle) && !HasStatusEffect(Debuffs.Addle, CurrentTarget))
                                return Addle;

                            if (IsEnabled(Preset.BLU_ST_DPS_MagicCane))
                            {
                                if (IsSpellActive(MagicHammer) && IsOffCooldown(MagicHammer) && !HasStatusEffect(Debuffs.Conked, CurrentTarget))
                                    return MagicHammer;
                                if (IsSpellActive(CandyCane) && IsOffCooldown(CandyCane) && !HasStatusEffect(Debuffs.Caned, CurrentTarget))
                                    return CandyCane;
                            }
                        }

                        // Try to avoid using right before a burst window since those GCD slots are spoken for
                        if (IsEnabled(Preset.BLU_ST_DPS_ColdFog) && IsSpellActive(ColdFog) && IsOffCooldown(ColdFog) && ColdFog != WhiteDeath && timeUntilBurst > 22)
                            return ColdFog;
                    }
                    #endregion

                    #region OGCDs
                    // Outside of Burst window OGCDs
                    // A lot of these have funky Ranges so there are check in place to prevent waste

                    // This is high up on the priority chain becuase of how it's buff works to prevent other skills from dropping it
                    // It's going to clip, so skip the weave window check. Only use this here if Moon Flute is not enabled 
                    if (IsEnabled(Preset.BLU_ST_Surpanakha) && HasCharges(Surpanakha) && IsSpellActive(Surpanakha) && (!IsSpellActive(MoonFlute) || !IsEnabled(Preset.BLU_ST_MoonFlute)) &&
                        HasBattleTarget() && IsFacingTarget() && targetDistance <= 16 && !hasAmnesia && !holdingBurst)
                        return OriginalHook(Surpanakha);

                    if (CanWeave() && !hasAmnesia && HasBattleTarget())
                    {
                        if (IsOffCooldown(LucidDreaming) && LocalPlayer?.CurrentMp <= BLU_ST_DPS_Lucid && IsEnabled(Preset.BLU_ST_DPS_Lucid))
                            return LucidDreaming;

                        // If we're intentionally holding burst, dont use any of these spells
                        if (!holdingBurst)
                        {
                            // Glass dance is special, since it got kicked out of the burst window
                            if (IsSpellActive(GlassDance) && IsOffCooldown(GlassDance) && IsEnabled(Preset.BLU_ST_GlassDance) && targetDistance <= 12 &&
                                (!IsSpellActive(MoonFlute) || !IsEnabled(Preset.BLU_ST_MoonFlute) || (!holdForOddMinute && !roomForGlassDance)))
                                return OriginalHook(GlassDance);

                            // 30 second cooldowns
                            if ((timeUntilBurst >= 15 || (!IsSpellActive(MoonFlute) || !IsEnabled(Preset.BLU_ST_MoonFlute))) && IsEnabled(Preset.BLU_ST_FeathEruption))
                            {
                                if (IsSpellActive(FeatherRain) && IsOffCooldown(FeatherRain))
                                    return OriginalHook(FeatherRain).Retarget(MoonFlute,
                                        SimpleTarget.HardTarget.IfHostile() ??
                                        SimpleTarget.LastHostileHardTarget);

                                if (IsSpellActive(Eruption) && IsOffCooldown(Eruption))
                                    return OriginalHook(Eruption).Retarget(MoonFlute,
                                        SimpleTarget.HardTarget.IfHostile() ??
                                        SimpleTarget.LastHostileHardTarget);
                            }

                            // 60 second cooldowns
                            if ((timeUntilBurst >= 45 || (!IsSpellActive(MoonFlute) || !IsEnabled(Preset.BLU_ST_MoonFlute))) && !holdForOddMinute)
                            {
                                if (IsEnabled(Preset.BLU_ST_ShockBuster))
                                {
                                    if (IsSpellActive(ShockStrike) && IsOffCooldown(ShockStrike))
                                        return OriginalHook(ShockStrike);
                                    if (IsSpellActive(MountainBuster) && IsOffCooldown(MountainBuster) && targetDistance <= 6 && IsFacingTarget())
                                        return OriginalHook(MountainBuster);
                                }

                                if (IsEnabled(Preset.BLU_ST_JKickQuasar))
                                {
                                    if (IsSpellActive(JKick) && IsOffCooldown(JKick))
                                        return OriginalHook(JKick);
                                    if (IsSpellActive(Quasar) && IsOffCooldown(Quasar) && targetDistance <= 15)
                                        return OriginalHook(Quasar);
                                }
                            }

                            // You really shouldn't be using any cooldowns beyond this point......
                            // Hold for Moon Flute if the spell is active
                            if ((!IsSpellActive(MoonFlute) || !IsEnabled(Preset.BLU_ST_MoonFlute)))
                            {
                                if (IsEnabled(Preset.BLU_ST_NightEnds))
                                {
                                    if (IsSpellActive(Nightbloom) && IsOffCooldown(Nightbloom) && targetDistance <= 10)
                                        return Nightbloom;
                                    if (IsSpellActive(BothEnds) && IsOffCooldown(BothEnds) && targetDistance <= 20)
                                        return BothEnds;
                                }

                                if (IsSpellActive(SeaShanty) && IsOffCooldown(SeaShanty) && IsEnabled(Preset.BLU_ST_SeaShanty) && targetDistance <= 10)
                                    return OriginalHook(SeaShanty);

                                if (IsEnabled(Preset.BLU_ST_BeingApok))
                                {
                                    if (IsSpellActive(BeingMortal) && IsOffCooldown(BeingMortal) && targetDistance <= 10)
                                        return OriginalHook(BeingMortal);
                                    if (IsSpellActive(Apokalypsis) && IsOffCooldown(Apokalypsis) && IsFacingTarget())
                                        return OriginalHook(Apokalypsis);
                                }

                                if (IsSpellActive(PhantomFlurry) && IsOffCooldown(PhantomFlurry) && IsEnabled(Preset.BLU_ST_PhantomFlurry) &&
                                    targetDistance <= 8 && IsFacingTarget())
                                    return OriginalHook(PhantomFlurry);

                                if (BLU_ST_PhantomFinisher && HasStatusEffect(BLU.Buffs.PhantomFlurry) && GetStatusEffectRemainingTime(Buffs.PhantomFlurry) <= 1 && !HasStatusEffect(BLU.Debuffs.WaningNocturne))
                                    return OriginalHook(PhantomFlurry);

                                if (BLU_ST_PhantomFinisherCast && HasStatusEffect(BLU.Buffs.PhantomFlurry))
                                    return OriginalHook(All.SavageBlade);
                            }

                        }

                    }
                    #endregion

                    #region GCDs & Utility
                    // Filler GCDs, Check for target to prevent spamming GCD buffs on yourself
                    if (!hasSilence && HasBattleTarget() && !HasStatusEffect(Buffs.MoonFlute))
                    {
                        if (IsSpellActive(FlyingSardine) && CanInterruptEnemy() && IsEnabled(Preset.BLU_ST_Interrupt))
                            return OriginalHook(FlyingSardine);

                        if (IsEnabled(Preset.BLU_ST_VibeCheck) && IsSpellActive(Ultravibration) && IsOffCooldown(Ultravibration) &&
                            targetDistance < 6 && HasStatusEffect(Debuffs.DeepFreeze, CurrentTarget, true) && enemyLevel <= LocalPlayer?.Level)
                            return OriginalHook(Ultravibration);

                        if (IsSpellActive(Devour) && IsOffCooldown(Devour) && InMeleeRange() && IsEnabled(Preset.BLU_ST_Devour))
                            return OriginalHook(Devour);

                        // Using timeUntilBurst to determine Odd Minute timing and avoid wasting before burst is ready
                        if ((!IsSpellActive(MoonFlute) || (IsSpellActive(MoonFlute) && timeUntilBurst >= 55)) && !hasSilence &&
                            IsEnabled(Preset.BLU_ST_OffLight) && (TargetIsBoss() || BLU_ST_OffLightBossCheck == 0))
                        {
                            if (IsSpellActive(Offguard) && IsOffCooldown(Offguard) && !HasStatusEffect(Debuffs.Offguard, CurrentTarget, true))
                                return OriginalHook(Offguard);
                            if (IsSpellActive(PeculiarLight) && IsOffCooldown(PeculiarLight) && !HasStatusEffect(Debuffs.PeculiarLight, CurrentTarget, true))
                                return OriginalHook(PeculiarLight);
                        }

                        if (IsEnabled(Preset.BLU_ST_BadBreath) &&
                            IsSpellActive(BadBreath) && !HasStatusEffect(Debuffs.Malodorous, CurrentTarget, true) &&        // we only care about the mit tbh
                            targetDistance < 8 && IsFacingTarget() &&                                                       // Range checking, ensure it hits. BB doesnt change character rotation
                            (TargetIsBoss() || BLU_ST_BadBreathBossCheck == 0) && !WasLastSpell(BadBreath))                 // Dont waste a GCD on trash unless you really want to && dont spam
                            return OriginalHook(BadBreath);

                        if (!holdingBurst && (timeUntilBurst >= 25 || (!IsSpellActive(MoonFlute) || !IsEnabled(Preset.BLU_ST_MoonFlute))))
                        {
                            if (IsSpellActive(RoseOfDestruction) && IsOffCooldown(RoseOfDestruction) && IsEnabled(Preset.BLU_ST_RoseofD))
                                return OriginalHook(RoseOfDestruction);
                        }

                        // Only use outside of Moon Flute is there is no moon flute
                        if (!holdingBurst && (!IsSpellActive(MoonFlute) || !IsEnabled(Preset.BLU_ST_MoonFlute)) && IsEnabled(Preset.BLU_ST_MatraMagic) && IsSpellActive(MatraMagic) && IsOffCooldown(MatraMagic))
                        {
                            if (IsEnabled(Preset.BLU_ST_Whistle) && !HasStatusEffect(Buffs.Bristle) && !WasLastSpell(Bristle) && IsSpellActive(Bristle))
                                return OriginalHook(Bristle);

                            if (IsSpellActive(MatraMagic) && IsOffCooldown(MatraMagic))
                                return OriginalHook(MatraMagic);
                        }

                        if (!holdingBurst && IsEnabled(Preset.BLU_ST_TripleTrident))
                        {
                            if (IsSpellActive(TripleTrident) && (timeUntilBurst >= 90 || (!IsSpellActive(MoonFlute) || !IsEnabled(Preset.BLU_ST_MoonFlute))) &&
                                (IsOffCooldown(TripleTrident) || GetCooldown(TripleTrident).CooldownRemaining < 5) && currentlyCasting != Tingle)
                            {
                                if (IsEnabled(Preset.BLU_ST_Whistle))
                                {
                                    // Check for conflicting buffs, buffs take a second to apply so we check the last spell to prevent doublecasting
                                    if (!HasStatusEffect(Buffs.Whistle) && !HasStatusEffect(Buffs.Bristle) && !WasLastSpell(Whistle) && !WasLastSpell(Bristle) && IsSpellActive(Whistle))
                                        return OriginalHook(Whistle);

                                    // Same as above, but as an alternate case for if Whistle isn't avaliable
                                    if (!HasStatusEffect(Buffs.Whistle) && !HasStatusEffect(Buffs.Bristle) && !WasLastSpell(Whistle) && !WasLastSpell(Bristle) && !IsSpellActive(Whistle) && IsSpellActive(Bristle))
                                        return OriginalHook(Bristle);
                                }

                                // Same checks as above
                                if (BLU_ST_Tingle && !HasStatusEffect(Buffs.Tingle) && !WasLastSpell(Tingle) && IsSpellActive(Tingle))
                                    return OriginalHook(Tingle);
                            }

                            // In theory, we hold for Moon Flute.. but here we are. Don't check for buffs, they should be applied by the time we reached this code
                            if (IsSpellActive(TripleTrident) && IsOffCooldown(TripleTrident) && (timeUntilBurst >= 90 || (!IsSpellActive(MoonFlute) || !IsEnabled(Preset.BLU_ST_MoonFlute))))
                                return OriginalHook(TripleTrident);
                        }

                        // We want to get this off cooldown ASAP, don't hold.
                        if (IsEnabled(Preset.BLU_ST_Winged) && IsSpellActive(WingedReprobation) && HasStatusEffect(Buffs.WingedReprobation))
                            return OriginalHook(WingedReprobation);

                        // Limited time buff, don't hold.
                        if (IsEnabled(Preset.BLU_ST_DPS_WhiteDeath) && IsSpellActive(ColdFog) && OriginalHook(ColdFog) == WhiteDeath)
                            return OriginalHook(ColdFog);

                        #region DoT Maintenence
                        // Lower priority, Inflicting niche statuses like Lightheaded, Dropsy, Petrification - Probably needs method of detecting immunity first

                        // Breath of Magic, Mortal Flame 
                        if ((IsSpellActive(BreathOfMagic) || IsSpellActive(MortalFlame)) && InCombat() && (holdingBurst || timeUntilBurst >= 45))
                        {
                            // Check for overlapping buffs, if DoTs *should* be applied, and try to prevent spamming since the buff doesnt apply instantly
                            if (!HasStatusEffect(Buffs.Bristle) && !HasStatusEffect(Buffs.Whistle) &&
                                IsEnabled(Preset.BLU_ST_Whistle) && (shouldBreathOfMagic || shouldMortalFlame) && !WasLastSpell(BLU.Bristle))
                                return OriginalHook(BLU.Bristle);

                            if (shouldBreathOfMagic)
                                return OriginalHook(BLU.BreathOfMagic);

                            if (shouldMortalFlame)
                                return OriginalHook(BLU.MortalFlame);
                        }

                        // Song of Torment
                        if (IsSpellActive(SongOfTorment) && InCombat() && (holdingBurst || timeUntilBurst >= 15))
                        {
                            if (IsSpellActive(Bristle) && !HasStatusEffect(Buffs.Whistle) && !HasStatusEffect(Buffs.Bristle) &&
                                IsEnabled(Preset.BLU_ST_Whistle) && shouldSongOfTorment && !WasLastSpell(Bristle))
                                return OriginalHook(Bristle);

                            if (shouldSongOfTorment)
                                return OriginalHook(SongOfTorment);
                        }

                        #endregion

                        if (IsSpellActive(BloodDrain) && LocalPlayer.CurrentMp <= BLU_ST_DPS_BloodDrain && IsEnabled(Preset.BLU_ST_DPS_BloodDrain))
                            return OriginalHook(BloodDrain);
                    }
                        #endregion

                }
                #endregion

                return OriginalHook(fillerspell);
            }

            return actionID;
        }
    }

    // Get ST working first
    /*
    internal class BLU_AOE_DPS : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_AOE_DPS;
        protected override uint Invoke(uint actionID)
        {
            var targetDistance = GetTargetDistance();

            #region Filler Spells
            var fillerspell = GetFillerSpellAOE();

            uint GetFillerSpellAOE()
            {
                // Currently defaulting to 0 for Automatic, but leaving this here for later just in case.
                uint filler_spell_opt = 0; // AOE_filler_spells.Values.ElementAt(BLU_AOE_Filler);
                // Get Selected ST Filler Spell from config
                if (filler_spell_opt != 0 && IsSpellActive(filler_spell_opt))
                    return filler_spell_opt;
                // If "Automatic" was selected, try to find a spell based on what the user has enabled, or in the event of multiple spells being active, which is better suited to the situation.
                else
                {
                    // Special Combos - If you have these spells active, and the situation comes up, might as well use them
                    if (IsSpellActive(DrillCannons) && HasStatusEffect(Debuffs.Petrification, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(DrillCannons);
                    if (IsSpellActive(HighVoltage) && HasStatusEffect(Debuffs.Dropsy, CurrentTarget, true) && targetDistance <= 12)
                        return OriginalHook(HighVoltage);
                    if (IsSpellActive(SharpenedKnife) && (HasStatusEffect(Debuffs.Stun, CurrentTarget, true) || HasStatusEffect(Debuffs.Stun2, CurrentTarget, true)) && InMeleeRange())
                        return OriginalHook(SharpenedKnife);
                    if (IsSpellActive(DragonsVoice) && HasStatusEffect(Debuffs.DeepFreeze, CurrentTarget, true) && targetDistance >= 8 && targetDistance <= 20)
                        return OriginalHook(DragonsVoice);
                    if (IsSpellActive(Northerlies) && HasStatusEffect(Debuffs.Dropsy, CurrentTarget, true) && targetDistance <= 6)
                        return OriginalHook(Northerlies);
                    if (IsSpellActive(PeripheralSynthesis) && HasStatusEffect(Debuffs.Lightheaded, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(PeripheralSynthesis);
                    if (IsSpellActive(BlackKnightsTour) && HasStatusEffect(Debuffs.Slow, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(BlackKnightsTour);
                    if (IsSpellActive(WhiteKnightsTour) && HasStatusEffect(Debuffs.Bind, CurrentTarget, true) && targetDistance <= 20)
                        return OriginalHook(WhiteKnightsTour);
                    if (IsSpellActive(DeepClean) && HasStatusEffect(Debuffs.Begrimed, CurrentTarget, true) && targetDistance <= 25)
                        return OriginalHook(DeepClean);
                    if (IsSpellActive(ConvictionMarcato) && HasStatusEffect(Buffs.WingedRedemption))
                        return OriginalHook(ConvictionMarcato);

                    // Short cast time + Paralysis. Shorter range than Fire Angon but Paralysis is powerful and works on most adds
                    if (IsSpellActive(MindBlast) && (InMeleeRange() || (!IsSpellActive(FireAngon) && !IsSpellActive(Blaze))))
                        return OriginalHook(MindBlast);
                    // Deep Freeze is powerful mitigation, makes up for the longer cast time, but not all Adds are vulnerable, so lower Prio
                    if (IsSpellActive(RamsVoice) && (InMeleeRange() || (!IsSpellActive(FireAngon) && !IsSpellActive(Blaze))))
                        return OriginalHook(RamsVoice);
                    // Has an AOE Component and a short cast time, same as Mind Blast but better range
                    if (IsSpellActive(FireAngon))
                        return OriginalHook(FireAngon);
                    // Has an AOE Component with niche usecases, only really viable if Nothing better exists
                    if (IsSpellActive(Blaze))
                        return OriginalHook(Blaze);
                    // Worst Case Scenario...... Find something
                    foreach (KeyValuePair<string, uint> entry in all_filler_spells)
                    {
                        if (IsSpellActive(entry.Value))
                            return OriginalHook(entry.Value);
                    }
                    return MindBlast;
                }
            }
            #endregion

            if (actionID == MindBlast)
            {
                #region MoonFlute Opener / Burst
                // Put it here

                #endregion

                return fillerspell;
            }
            return actionID;
        }
    }
    #endregion

    #region Advanced Heal Combos

    internal class BLU_ST_Heal : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_ST_Heal;
        protected override uint Invoke(uint actionID)
        {
            if (actionID == PomCure)
            {
                return PomCure;
            }
            return actionID;
        }
    }

    internal class BLU_AOE_Heal : CustomCombo
    {
        protected internal override Preset Preset => Preset.BLU_AOE_Heal;
        protected override uint Invoke(uint actionID)
        {
            if (actionID == Gobskin)
            {
                return Gobskin;
            }
            return actionID;
        }
    }
    */
    #endregion
}
