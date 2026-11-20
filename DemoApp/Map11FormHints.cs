using BattleCore;
using System;
using System.Collections.Generic;
using System.Linq;

// =====================================================================================
// 編成の札の「得・損の光」（第483期・指示書 design/PHASE483_FORMATION_SCREEN_SPEC.md §2-3）。**Godot の型は 1 つも使わない。**
//
// 駒を持ち上げたとき、「その駒をこの席に置いたら、隣どうしの関係はどうなるか」を席ごとに答える。
// **判定は持たない**——置いた後の並びを作って `Map11Relations.Of`（会戦の台の関係の線と同じ口）に聞き、その席に触れる線を集めるだけ。
// だから光の色は、置いた後に台に出る線の色と必ず同じになる（門 `--form-hint-smoke` が、本当に置いて台の読み方と比べる）。
// =====================================================================================
public static class Map11FormHints
{
    /// <summary>席 1 つの答え。<c>Sign</c> が null なら、その席に置いても誰とも線が立たない。<c>Words</c> は線の語（損 → 両方 → 得 の順・同じ語は 1 つ）。</summary>
    public sealed record Hint(Map11Relations.LinkSign? Sign, IReadOnlyList<(string Word, Map11Relations.LinkSign Sign)> Words);

    /// <summary>
    /// 置いた後の並び。<paramref name="fromSlot"/> が 0 以上なら同じ隊の中の入れ替え（元の席には、置く先にいた駒が入る・空なら空く）。
    /// −1 なら手札 ／ ほかの隊から（置く先にいた駒は出ていく）。
    /// </summary>
    public static Dictionary<int, UnitDef> After(IReadOnlyDictionary<int, UnitDef> seats, UnitDef held, int toSlot, int fromSlot)
    {
        var after = seats.ToDictionary(kv => kv.Key, kv => kv.Value);
        seats.TryGetValue(toSlot, out UnitDef? there);
        if (fromSlot >= 0)
        {
            after.Remove(fromSlot);
            if (there is not null && fromSlot != toSlot) after[fromSlot] = there;
        }
        after[toSlot] = held;
        return after;
    }

    /// <summary>線の集まりから、その席に触れる線だけを 1 つの答えにする（会戦の台の線の読み方と同じ集め方・門もこれを使う）。</summary>
    public static Hint At(IEnumerable<Map11Relations.Link> links, int slot)
    {
        var mine = links.Where(l => l.From == slot || l.To == slot).ToList();
        if (mine.Count == 0) return new Hint(null, Array.Empty<(string, Map11Relations.LinkSign)>());
        bool gain = mine.Any(l => l.Sign == Map11Relations.LinkSign.Gain), loss = mine.Any(l => l.Sign == Map11Relations.LinkSign.Loss),
             both = mine.Any(l => l.Sign == Map11Relations.LinkSign.Both);
        Map11Relations.LinkSign sign = both || (gain && loss) ? Map11Relations.LinkSign.Both : loss ? Map11Relations.LinkSign.Loss : Map11Relations.LinkSign.Gain;
        var words = mine.OrderBy(l => l.Sign == Map11Relations.LinkSign.Loss ? 0 : l.Sign == Map11Relations.LinkSign.Both ? 1 : 2)
            .Select(l => (l.Word, l.Sign)).Distinct().ToList();
        return new Hint(sign, words);
    }

    /// <summary>その駒を <paramref name="toSlot"/> に置いたときの答え。</summary>
    public static Hint Of(IReadOnlyDictionary<int, UnitDef> seats, UnitDef held, int toSlot, int fromSlot)
        => At(Map11Relations.Of(After(seats, held, toSlot, fromSlot)), toSlot);

    /// <summary>編成の 5 席ぶんの答え。</summary>
    public static Dictionary<int, Hint> All(IReadOnlyDictionary<int, UnitDef> seats, UnitDef held, int fromSlot)
        => FormationRules.PlayableSlots.ToDictionary(s => s, s => Of(seats, held, s, fromSlot));

    // ---------------------------------------------------------------------------------
    // 文（すべて仮・表示だけ）
    // ---------------------------------------------------------------------------------

    /// <summary>駒の短い名前（「見境なしのミサ」→「ミサ」・「廃棄聖騎士ガルド」はそのまま後ろ 4 字）。札の下の名前に使う。</summary>
    public static string ShortName(string name)
    {
        int cut = name.LastIndexOf('の');
        string s = cut >= 0 && cut < name.Length - 1 ? name[(cut + 1)..] : name;
        return s.Length > 5 ? s[^4..] : s;
    }

    /// <summary>1 行（全角 20 字まで）に切る——最初の句（「。」「（」まで）を取り、長ければ 19 字 ＋「…」。詳しい文は折りたたみの中に全部出す。</summary>
    public static string Short20(string text)
    {
        if (text.Length == 0) return "";
        int cut = text.IndexOfAny(new[] { '。', '（', '\n' });
        string s = (cut > 0 ? text[..cut] : text).Trim();
        return s.Length > 20 ? s[..19] + "…" : s;
    }

    /// <summary>
    /// 隊のひとこと（置いた後・先頭の駒が 1 行・仮の文・20 字まで）。損を先に言う（置く前に気づきたいのは損の側）。
    /// 返す鍵は検査が読む（lead.loss ／ other.loss ／ lead.both ／ lead.gain ／ other.gain ／ empty ／ none）。
    /// </summary>
    public static (string Key, string Text) SquadLine(IReadOnlyDictionary<int, UnitDef> seats)
    {
        if (seats.Count == 0) return ("", "");
        int lead = seats.Keys.Min();
        var links = Map11Relations.Of(seats);
        string N(int slot) => ShortName(seats[slot].Name);
        Map11Relations.Link? Touch(Map11Relations.LinkSign sign) => links.FirstOrDefault(l => l.Sign == sign && (l.From == lead || l.To == lead));
        Map11Relations.Link? Any(Map11Relations.LinkSign sign) => links.FirstOrDefault(l => l.Sign == sign);
        string Other(Map11Relations.Link l) => N(l.From == lead ? l.To : l.From);
        (string, string) Cut(string key, string text) => (key, text.Length > 20 ? text[..20] : text);
        if (Touch(Map11Relations.LinkSign.Loss) is { } a) return Cut("lead.loss", $"{Other(a)}の隣は、やりにくい");
        if (Any(Map11Relations.LinkSign.Loss) is { } b) return Cut("other.loss", $"{N(b.From)}と{N(b.To)}は離せ");
        if (Touch(Map11Relations.LinkSign.Both) is { } c) return Cut("lead.both", $"隣が{Other(c)}。……悪くない");
        if (Touch(Map11Relations.LinkSign.Gain) is { } d) return Cut("lead.gain", $"{Other(d)}の隣なら、やれる");
        if (Any(Map11Relations.LinkSign.Both) is { } e) return Cut("other.gain", $"{N(e.From)}と{N(e.To)}、噛み合ってる");
        if (Any(Map11Relations.LinkSign.Gain) is { } f) return Cut("other.gain", $"{N(f.From)}と{N(f.To)}、噛み合ってる");
        return seats.Count < FormationRules.PlayableSlots.Length ? ("empty", "席が空いてる。まだ置ける") : ("none", "誰とも噛み合ってないな");
    }
}
