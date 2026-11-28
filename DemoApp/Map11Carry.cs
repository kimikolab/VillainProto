using BattleCore;
using System;
using System.Collections.Generic;
using System.Linq;

// =====================================================================================
// 関係の線が「何を運ぶか」と、「運ばれたものを力にする特性」（第484期・指示書 design/PHASE484_FORMATION_RELATIONS_SPEC.md §2）。
// **Godot の型は 1 つも使わない。盤面も読まない。**
//
// 第483期までの関係の線は 得 ／ 損 を線の札ごとに手で書いていた（`Map11Relations.Rule.Sign`）——受け手が誰かを読まないので、
// 「呪いを力にする駒に呪いが届く」も損と出た。ここでは良し悪しを決めない。線が **何を運ぶか**（呪い・火・毒…）と **種類**（渡す ／ 守る ／ 強める ／ 奪う）だけを持ち、
// 届いた先（か、同じ隊）の駒が「それを使う特性」を持っていれば「活きる」の印を付ける。
//
// **駒の名前の対はどこにも書かない。** 書くのは特性だけ——駒の性能を替えても、特性の付け替えに画面が付いてくる。
// 手で書く表は 4 つ:
//   Lines     線を出す特性 → 運ぶもの・種類・矢印の語（全角 6 字まで）。`Map11Relations.Rules` と同じ鍵（門が突き合わせる）
//   Users     運ぶもの → それを使う特性（受けた本人が使う ／ 同じ隊にいれば使う）
//   Rows      列で変わる特性 → 効く列と語
//   SeatFree  席に関係しない特性（名指し）
// 門 `--form-relation-smoke` が「駒の持つ特性はどれも 4 つのどれか（か `Map11Relations.Unresolved`）に入っている」を見る。
// 新しい特性を駒に付けて、どこにも分けていなければ門が落ちる。
// =====================================================================================
public static class Map11Carry
{
    /// <summary>線が運ぶもの。</summary>
    public enum Cargo
    {
        /// <summary>標（敵の狙いが集まる）。</summary>
        Mark,
        /// <summary>守り（庇う・身代わり・肩代わり・範囲を受ける）。</summary>
        Guard,
        /// <summary>支援（回復・強化が流れてくる）。</summary>
        Support,
        /// <summary>攻撃力を下げるもの（呪い・泥・鈍り）。</summary>
        Dull,
        /// <summary>怯え（次の一撃が半分）。</summary>
        Daunt,
        /// <summary>傷（味方からの打点・HP を削る）。</summary>
        Wound,
        /// <summary>火。</summary>
        Fire,
        /// <summary>毒。</summary>
        Poison,
        /// <summary>感電（粉も）。</summary>
        Shock,
        /// <summary>破片。</summary>
        Shard,
        /// <summary>席の入れ替え（動かされる）。</summary>
        Move,
        /// <summary>魂（起き上がり）。</summary>
        Soul,
        /// <summary>濃縮の印。</summary>
        Stamp,
        /// <summary>毒・火が薬になる。</summary>
        Cure,
        /// <summary>回復が傷になる。</summary>
        HealFlip,
    }

    /// <summary>線の種類（矢印の線の形を分ける——色では分けない）。</summary>
    public enum Kind
    {
        /// <summary>渡す（状態・物を相手に付ける）＝ 破線。</summary>
        Give,
        /// <summary>守る（相手の代わりに受ける）＝ 実線。</summary>
        Guard,
        /// <summary>強める（相手に足す）＝ 実線。</summary>
        Boost,
        /// <summary>奪う（相手の HP・攻撃力を削る）＝ 点線。</summary>
        Take,
    }

    public static string KindLabel(Kind k) => k switch { Kind.Give => "渡す", Kind.Guard => "守る", Kind.Boost => "強める", _ => "奪う" };

    public static string CargoLabel(Cargo c) => c switch
    {
        Cargo.Mark => "標", Cargo.Guard => "守り", Cargo.Support => "支援", Cargo.Dull => "攻撃力低下", Cargo.Daunt => "怯え", Cargo.Wound => "傷",
        Cargo.Fire => "火", Cargo.Poison => "毒", Cargo.Shock => "感電", Cargo.Shard => "破片", Cargo.Move => "入れ替え", Cargo.Soul => "魂",
        Cargo.Stamp => "濃縮の印", Cargo.Cure => "薬", _ => "回復の反転",
    };

    /// <summary>線 1 種（線を出す特性ごと）: 運ぶもの・種類・矢印の語（全角 6 字まで）。</summary>
    public sealed record Line(Cargo Cargo, Kind Kind, string Word);

    /// <summary>線を出す特性 → 運ぶもの。<b>鍵は <see cref="Map11Relations.Table"/> と同じ</b>（門が突き合わせる）。</summary>
    public static readonly IReadOnlyDictionary<TraitId, Line> Lines = new Dictionary<TraitId, Line>
    {
        [TraitId.Marker] = new(Cargo.Mark, Kind.Give, "標"),
        [TraitId.Beckon] = new(Cargo.Mark, Kind.Give, "矢面"),
        [TraitId.Guardian] = new(Cargo.Guard, Kind.Guard, "庇う"),
        [TraitId.ThornGuard] = new(Cargo.Guard, Kind.Guard, "身代わり"),
        [TraitId.Colossus] = new(Cargo.Guard, Kind.Guard, "肩代わり"),
        [TraitId.Footing] = new(Cargo.Guard, Kind.Guard, "範囲受け"),
        [TraitId.Stoic] = new(Cargo.Support, Kind.Boost, "支援"),
        [TraitId.Shove] = new(Cargo.Dull, Kind.Take, "腕が鈍る"),
        [TraitId.Favor] = new(Cargo.Dull, Kind.Take, "鈍る"),
        [TraitId.Smear] = new(Cargo.Dull, Kind.Take, "泥"),
        [TraitId.HexLeak] = new(Cargo.Dull, Kind.Take, "呪い"),
        [TraitId.DauntLeak] = new(Cargo.Daunt, Kind.Take, "怯え"),
        [TraitId.Thorns] = new(Cargo.Wound, Kind.Take, "反撃"),
        [TraitId.Sacrifice] = new(Cargo.Wound, Kind.Take, "開戦の傷"),
        [TraitId.Splash] = new(Cargo.Wound, Kind.Take, "巻き込み"),
        [TraitId.VioBloodSip] = new(Cargo.Wound, Kind.Take, "啜る"),
        [TraitId.BloodRead] = new(Cargo.Wound, Kind.Take, "血"),
        [TraitId.Cinder] = new(Cargo.Fire, Kind.Give, "火"),
        [TraitId.Kindle] = new(Cargo.Fire, Kind.Give, "火"),
        [TraitId.CloakRetort] = new(Cargo.Poison, Kind.Give, "毒"),
        [TraitId.TouchLeak] = new(Cargo.Poison, Kind.Give, "毒"),
        [TraitId.Taint] = new(Cargo.Poison, Kind.Give, "毒"),
        [TraitId.Thunder] = new(Cargo.Shock, Kind.Give, "感電"),
        [TraitId.ChargedPowder] = new(Cargo.Shock, Kind.Give, "粉"),
        [TraitId.BraceWide] = new(Cargo.Shard, Kind.Give, "破片"),
        [TraitId.Flee] = new(Cargo.Move, Kind.Give, "入れ替え"),
        [TraitId.Overrun] = new(Cargo.Move, Kind.Give, "入れ替え"),
        [TraitId.SoulSplitHalf] = new(Cargo.Soul, Kind.Give, "魂"),
        [TraitId.SoulSew] = new(Cargo.Soul, Kind.Boost, "縫う"),
        [TraitId.ConcentrateLeak] = new(Cargo.Stamp, Kind.Give, "印"),
        [TraitId.Inverse] = new(Cargo.Cure, Kind.Boost, "薬"),
        [TraitId.InverseLeak] = new(Cargo.HealFlip, Kind.Take, "逆癒し"),
    };

    /// <summary>運ばれたものを使う特性 1 つ。<c>Squad</c> が真なら、受けた本人でなくても同じ隊にいれば使う。<c>Why</c> は報告と門の出力に出す 1 行。</summary>
    public sealed record Use(TraitId Trait, bool Squad, string Why);

    /// <summary>
    /// 運ぶもの → それを使う特性（手で書く・根拠は駒の説明文と札の注釈）。
    /// 載っていない「運ぶもの」（守り・支援・魂・印・薬・回復の反転）は、使う側を分ける意味が無い（線そのものが効果）。
    /// </summary>
    public static readonly IReadOnlyDictionary<Cargo, Use[]> Users = new Dictionary<Cargo, Use[]>
    {
        [Cargo.Dull] = new[]
        {
            new Use(TraitId.Perverse, false, "弱体化されるほど攻撃力と手数が上がる"),
            new Use(TraitId.PerverseOver, false, "手数が上限に届いた後の下げ幅が、一撃の重さになる"),
            new Use(TraitId.MudoCurseRage, false, "受けた弱体を怒りに溜める"),
            new Use(TraitId.MudoCurseHeavy, false, "呪われているほど殴り返しが重い"),
        },
        [Cargo.Daunt] = new[] { new Use(TraitId.UtsuDauntVolley, false, "萎縮して迎えた一振りは、すべての発が倍") },
        [Cargo.Fire] = new[]
        {
            new Use(TraitId.Pyre, false, "燃えている間だけ本領（自分では火を点けられない）"),
            new Use(TraitId.PyreFed, false, "火をくべられるたび攻撃力が上がる"),
            new Use(TraitId.FireArmor, false, "燃えている間、受ける傷が半分"),
            new Use(TraitId.FireMend, false, "火に焼かれる代わりに癒える"),
            new Use(TraitId.FireConvert, false, "燃えている味方は、火で癒える"),
            new Use(TraitId.Inverse, false, "毒と火で削られる代わりに癒える"),
        },
        [Cargo.Poison] = new[]
        {
            new Use(TraitId.Inverse, false, "毒と火で削られる代わりに癒える"),
            new Use(TraitId.Blightfed, true, "仲間が負った毒を吸い、その分だけ強くなる"),
        },
        [Cargo.Shock] = new[]
        {
            new Use(TraitId.StoredCharge, false, "帯電するたび電気が溜まり、鞭が重くなる"),
            new Use(TraitId.LiveWire, false, "感電していれば怖気づかず、打った敵に感電を移す"),
            new Use(TraitId.SilkBattery, false, "帯電している間、糸玉が帯電し直す"),
            new Use(TraitId.KataRod, false, "感電した身で殴られると、雷が敵に落ちる"),
            new Use(TraitId.ThundercloudAllyPops, true, "味方の感電が弾けても雷雲が育つ"),
        },
        [Cargo.Wound] = new[]
        {
            new Use(TraitId.ThornsWound, false, "負った傷の深さを棘に乗せて返す"),
            new Use(TraitId.Erupt, false, "殴られた回数を溜めて殴り返す（味方の刃も数える）"),
            new Use(TraitId.BloodRead, true, "仲間が負っている傷の深さを詠んで撃つ"),
            new Use(TraitId.DirgeSoundG1, true, "仲間が傷つくたび哀歌の音が溜まる"),
            new Use(TraitId.Kiss, true, "味方が受けた傷の半分を、吸う量にする"),
        },
        [Cargo.Shard] = new[]
        {
            new Use(TraitId.ThornsArmored, false, "破片で受け止めた一撃にも棘を返す"),
            new Use(TraitId.PebbleGather, true, "仲間の欠片が割れるたび礫を拾う"),
            new Use(TraitId.Scrap, true, "味方の破片が砕けると瓦礫を拾い、次の板を厚くする"),
        },
        [Cargo.Move] = new[]
        {
            new Use(TraitId.Displaced, false, "動かされるたび攻撃力が上がり、割り込んで攻撃する"),
            new Use(TraitId.EvadeDrift, false, "動かされるたび攻撃力が上がり、身軽になる"),
            new Use(TraitId.Squall, false, "押しのけられるたび突風を起こす"),
            new Use(TraitId.Drifter, true, "動かされた味方を癒し、攻撃を上げる"),
        },
        [Cargo.Mark] = new[] { new Use(TraitId.Vendetta, true, "標を付けられた味方が殴られるたび、殴った者へ刃を返す") },
    };

    /// <summary>列で変わる特性 1 つ（その駒を持ったとき、効く列の札に印と語）。</summary>
    public sealed record RowUse(Row Row, string Word, string Why);

    /// <summary>列で変わる特性 → 効く列（手で書く）。相手のいる列の関係（巨躯 ＝ 後ろの列を肩代わり）は線の側にある。</summary>
    public static readonly IReadOnlyDictionary<TraitId, RowUse> Rows = new Dictionary<TraitId, RowUse>
    {
        [TraitId.Decoy] = new(Row.Front, "引きつける", "前列にいる間だけ、敵の単体攻撃を引きつける"),
        [TraitId.PlankOpening] = new(Row.Front, "板が付く", "開戦時、一番前の列にいる味方に板を貼る"),
    };

    /// <summary>
    /// 席に関係しない特性（名指し）。<b>ここにも、上の 3 つにも、<see cref="Map11Relations.Unresolved"/> にも無い特性を駒が持つと、門が落ちる。</b>
    /// 新しい特性を足したら、まず「線を出すか・運ばれたものを使うか・列で変わるか」を見て、どれでもなければここに足す。
    /// </summary>
    public static readonly IReadOnlySet<TraitId> SeatFree = new HashSet<TraitId>
    {
        TraitId.Drain, TraitId.Sluggish, TraitId.Splitter, TraitId.Bomber, TraitId.Fixate, TraitId.Necro, TraitId.Contagion,
        TraitId.Miasma, TraitId.Immobile, TraitId.Havoc, TraitId.Sharer, TraitId.Carve, TraitId.Relay, TraitId.Divert,
        TraitId.Hex, TraitId.GradeStep, TraitId.Parry, TraitId.Brace, TraitId.Reveille, TraitId.Recoil, TraitId.Grapple,
        TraitId.Planted, TraitId.Deflect, TraitId.Thrust, TraitId.Spew, TraitId.Numb, TraitId.Guren, TraitId.LastStandHold,
        TraitId.KissSpill, TraitId.KissPain, TraitId.KissVoid, TraitId.KissTier, TraitId.KissTri, TraitId.KissRite5, TraitId.Plank,
        TraitId.PlankRebound, TraitId.PlankScorch, TraitId.SharerArmored, TraitId.PlankThick, TraitId.PlankBase, TraitId.FirstAid, TraitId.PlankNeediest,
        TraitId.FirstAidArmored, TraitId.AidSkill, TraitId.KissSteal, TraitId.ThunderLeak, TraitId.ThunderPath, TraitId.GurenOpeningBurn, TraitId.ShockStunHalf,
        TraitId.Scourge, TraitId.Lash, TraitId.ScourgeShock, TraitId.MireSlam, TraitId.MireConduct, TraitId.MireDull, TraitId.MireCarry,
        TraitId.MireHandoff, TraitId.MireBurstStack, TraitId.CreakSweep, TraitId.Evade, TraitId.EvadeQuick, TraitId.DrifterMend, TraitId.RegroupTend,
        TraitId.RegroupTendSelf, TraitId.ShioStage, TraitId.Retreat, TraitId.Disarray, TraitId.LastDodge, TraitId.Spring, TraitId.Gale,
        TraitId.Tailwind, TraitId.TailwindFighter, TraitId.KillImpact, TraitId.ImpactTailwind, TraitId.DriftSurge, TraitId.RetreatHalf, TraitId.SpringGuard,
        TraitId.SpringStay, TraitId.EvadeMoveShot, TraitId.FireSplash, TraitId.SelfKindle, TraitId.FireFeed, TraitId.SpringRow, TraitId.SpringStrike,
        TraitId.BlastReach, TraitId.BlastStay, TraitId.SpringDaunt, TraitId.FireWardAll, TraitId.FireLevel, TraitId.CinderWide, TraitId.FireKeep,
        TraitId.PyreStage, TraitId.FireStoke, TraitId.TurnGift, TraitId.FireSpreadCap, TraitId.FireUnleash, TraitId.PyreBurnout, TraitId.PyreEmbers,
        TraitId.CallFire, TraitId.StokeStageAtk, TraitId.FoeFireLevel, TraitId.FoeFireTick, TraitId.FoeFireBrittle, TraitId.FoeFireSpread, TraitId.AllyFireTick,
        TraitId.GiftQuiet, TraitId.PyreCritical, TraitId.PyreLance, TraitId.RadiateCall, TraitId.SparkCatch, TraitId.SparkUnleash, TraitId.CallFull,
        TraitId.PyreMend, TraitId.FavorLevel, TraitId.UnleashBlaze, TraitId.EmbersChain, TraitId.PyreOverflow, TraitId.BurnoutHeavy, TraitId.BlazeSolo,
        TraitId.KindleGuard, TraitId.KindleOpen, TraitId.BlazeHoard, TraitId.GiftHoard, TraitId.BlazeFoeSurgeMax, TraitId.GiftOrder, TraitId.BetrayedShockNoThunder,
        TraitId.Pellet, TraitId.ChargedPowderLeak, TraitId.ChargedPowderSpread, TraitId.Rupture, TraitId.RuptureKeep, TraitId.Feathers, TraitId.ShockWhipFlurry,
        TraitId.Thundercloud, TraitId.ThundercloudKeep, TraitId.Thread, TraitId.ThreadCharge, TraitId.ThundercloudUncapped, TraitId.WebCharge, TraitId.ShockWhipChain,
        TraitId.DivertPressure, TraitId.MarkRallyWide, TraitId.ShareBack, TraitId.SharerNoDull, TraitId.FeatherMarkLayer, TraitId.VendettaFrameAll, TraitId.MarkRallySelf,
        TraitId.VendettaRound, TraitId.BeckonFeather, TraitId.DivertKeepBeckon, TraitId.VendettaMarkFirst, TraitId.HisaCover, TraitId.FrameAccuseQuiet, TraitId.RallyQuiet,
        TraitId.CoverSkipLethal, TraitId.SparkRain, TraitId.SparkVeil, TraitId.SparkVeilCap, TraitId.BeastBurstAlways, TraitId.EmergencyCall, TraitId.EmergencyFocus,
        TraitId.SwarmCall, TraitId.ShockDaunt, TraitId.SharePush, TraitId.SharePushPower, TraitId.BeastStand, TraitId.SharePushStrikers, TraitId.FearNoStun,
        TraitId.ScourgeDaunt, TraitId.BeastBetray, TraitId.BeastDeathCount, TraitId.BeastResonance, TraitId.BeastResonanceArc, TraitId.BetrayBackswing, TraitId.BeastThrowBackfire,
        TraitId.ChargeUncapped, TraitId.ChargeKeep, TraitId.CommandBurst3, TraitId.CommandBurstCap9, TraitId.PowderDense, TraitId.PowderDenseKeep, TraitId.PowderDenseBurn,
        TraitId.ThunderPowderReturn, TraitId.ThreadPowderFlow, TraitId.PowderContagion, TraitId.PowderMarkFoeOnly, TraitId.ScourgeFearDoubled, TraitId.DenseConduct, TraitId.DustBurst,
        TraitId.PowderBurstMarked, TraitId.PowderBurstFall, TraitId.ShockStunOnce, TraitId.VendettaDirectOnly, TraitId.DohaSplit, TraitId.MarkInheritSpread, TraitId.FeatherGrowUnmarked,
        TraitId.KataRodChain, TraitId.GolmSwallowSpit, TraitId.GolmSwallowSpend, TraitId.GolmSwallowWeak, TraitId.GolmRocketPunch, TraitId.GolmRocketGrab, TraitId.BurnHitNoMend,
        TraitId.RelayWide, TraitId.RelayFeed, TraitId.CurseScar, TraitId.RelayFeedMudo, TraitId.ShardGift, TraitId.ShardOpen, TraitId.ShardBareNoPlank,
        TraitId.ShardFull, TraitId.BraceHold, TraitId.BraceNear, TraitId.ThornsBare, TraitId.ScatterGather, TraitId.RallyFeatherQuiet, TraitId.PoisonProof,
        TraitId.PoisonCloak, TraitId.BlightfedSkipCloak, TraitId.MiasmaVent, TraitId.MiasmaSplash, TraitId.SplashUncapped, TraitId.StrikePoison, TraitId.VioFlurryA,
        TraitId.SidOpeningCloak10, TraitId.RicaRaiseDeadStack, TraitId.RicaAwakenRaise, TraitId.RicaLayerFlurry, TraitId.MugSowAll, TraitId.DirgeEchoAlways, TraitId.UncapRaise,
        TraitId.MugSporeP, TraitId.HagiReap, TraitId.HagiHalfPursuit, TraitId.HagiDepthSoul, TraitId.HagiSoulMoves, TraitId.HagiReapMark, TraitId.HagiSpillFixed,
        TraitId.HagiPursuitReap, TraitId.HagiPursuitHeavy, TraitId.SluggishShift, TraitId.SlimeWrap, TraitId.SlimeOverflow, TraitId.SlimeMelt, TraitId.SlimeSwell,
        TraitId.SlimeGulpAlly, TraitId.DolgaFocus, TraitId.DolgaHeavy, TraitId.SlimeDeep, TraitId.DolgaWallRetreat, TraitId.DolgaWall, TraitId.TaillightKeep,
        TraitId.TaillightWake, TraitId.TaillightIdleYield, TraitId.TaillightCarry, TraitId.HagiMarkWeight, TraitId.HagiStageMul, TraitId.HagiAllySoul, TraitId.HagiTwinIsolated,
        TraitId.HagiLineCap50, TraitId.HagiReapAfterHit, TraitId.KariMarkDeepen, TraitId.MudoStrikeRage, TraitId.MudoMireDull, TraitId.KissRush, TraitId.KissSpillRushOnly,
        TraitId.KissRushDeduct, TraitId.KissRushNoStigma, TraitId.SlimeGulpLate, TraitId.CarveReadCap, TraitId.BombPlantFoe, TraitId.BombNoTick, TraitId.BombMirror,
        TraitId.VeilShockBreak, TraitId.VeilShockSpareHero, TraitId.VeilShockOnceAll,
    };

    // ---------------------------------------------------------------------------------
    // 引く
    // ---------------------------------------------------------------------------------

    /// <summary>
    /// 矢印 1 本。<c>UsedBy</c> は、運ばれたものを使う駒の席（空なら「活きる」の印なし）——届いた先の本人か、同じ隊で使う駒（線を出した本人は除く）。
    /// </summary>
    public sealed record Flow(int From, int To, TraitId Trait, Cargo Cargo, Kind Kind, string Word, bool Conditional, IReadOnlyList<int> UsedBy)
    {
        public bool Alive => UsedBy.Count > 0;
    }

    /// <summary>その駒が、運ばれた <paramref name="cargo"/> を使うか（<paramref name="squad"/> ＝ 受けた本人でなくても使う特性だけを見る）。</summary>
    public static Use? UseOf(UnitDef def, Cargo cargo, bool squad)
        => Users.TryGetValue(cargo, out Use[]? list) ? list.FirstOrDefault(u => u.Squad == squad && def.Traits.Contains(u.Trait)) : null;

    /// <summary>並びから矢印を引く。<b>線そのものは <see cref="Map11Relations.Of(IReadOnlyDictionary{int, UnitDef})"/> ——会戦の台と同じ口</b>に聞き、運ぶものと「活きる」を足すだけ。</summary>
    public static List<Flow> Flows(IReadOnlyDictionary<int, UnitDef> seats)
    {
        var flows = new List<Flow>();
        foreach (Map11Relations.Link l in Map11Relations.Of(seats))
        {
            if (!Lines.TryGetValue(l.Trait, out Line? line)) continue;   // 門が「線を出す特性は全部 Lines にある」を見る
            var used = new List<int>();
            if (UseOf(seats[l.To], line.Cargo, squad: false) is not null) used.Add(l.To);
            foreach ((int seat, UnitDef def) in seats.OrderBy(kv => kv.Key))
                if (seat != l.From && !used.Contains(seat) && UseOf(def, line.Cargo, squad: true) is not null) used.Add(seat);
            flows.Add(new Flow(l.From, l.To, l.Trait, line.Cargo, line.Kind, line.Word, l.Conditional, used));
        }
        return flows;
    }

    /// <summary>その駒が線で運ぶもの（線を出す特性から）。</summary>
    public static IEnumerable<Cargo> Carries(UnitDef def) => def.Traits.Where(Lines.ContainsKey).Select(t => Lines[t].Cargo).Distinct();

    /// <summary>その駒が使うもの（本人が受けて使う ／ 隊にいれば使う の両方）。</summary>
    public static IEnumerable<Cargo> Uses(UnitDef def) => Users.Where(kv => kv.Value.Any(u => def.Traits.Contains(u.Trait))).Select(kv => kv.Key);

    /// <summary>
    /// 2 体のあいだに「運ぶ → 使う」の関係がありうるか（席は見ない——手札の駒を光らせるのに使う）。
    /// <paramref name="a"/> が運ぶものを <paramref name="b"/> が使う、またはその逆。
    /// </summary>
    public static bool Related(UnitDef a, UnitDef b)
    {
        if (ReferenceEquals(a, b) || a.Id == b.Id) return false;
        var ua = Uses(a).ToHashSet(); var ub = Uses(b).ToHashSet();
        return Carries(a).Any(ub.Contains) || Carries(b).Any(ua.Contains);
    }

    /// <summary>その駒の列で変わる特性（効く列と語）。</summary>
    public static IEnumerable<RowUse> RowsOf(UnitDef def) => def.Traits.Where(Rows.ContainsKey).Select(t => Rows[t]);

    // ---------------------------------------------------------------------------------
    // 門が読む: 特性の 4 分け
    // ---------------------------------------------------------------------------------

    /// <summary>特性がどこに分けてあるか（複数に入っていてよい・空なら分けていない）。</summary>
    public static List<string> ClassesOf(TraitId t)
    {
        var c = new List<string>();
        if (Lines.ContainsKey(t)) c.Add("線を出す");
        if (Users.Values.Any(list => list.Any(u => u.Trait == t))) c.Add("運ばれたものを使う");
        if (Rows.ContainsKey(t)) c.Add("列で変わる");
        if (SeatFree.Contains(t) || Map11Relations.Unresolved.ContainsKey(t)) c.Add("席に関係しない");
        return c;
    }

    /// <summary>駒の持つ特性のうち、どこにも分けていないもの（駒の名前つき）。空でなければ門が落ちる。</summary>
    public static List<(TraitId Trait, string Holders)> Unclassified(IEnumerable<UnitDef> units)
    {
        var holders = new Dictionary<TraitId, List<string>>();
        foreach (UnitDef d in units)
            foreach (TraitId t in d.Traits)
            {
                if (!holders.TryGetValue(t, out List<string>? names)) holders[t] = names = new List<string>();
                if (!names.Contains(d.Name)) names.Add(d.Name);
            }
        return holders.Where(kv => ClassesOf(kv.Key).Count == 0).OrderBy(kv => kv.Key.ToString(), StringComparer.Ordinal)
            .Select(kv => (kv.Key, string.Join("・", kv.Value))).ToList();
    }
}
