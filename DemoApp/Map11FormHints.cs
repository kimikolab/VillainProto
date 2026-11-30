using BattleCore;
using System;
using System.Collections.Generic;
using System.Linq;

// =====================================================================================
// 編成の札の「置いたらどうなるか」（第483期 → 第484期に矢印へ作り替えた）。**Godot の型は 1 つも使わない。**
//
// 第483期は席を 得 ＝ 緑 ／ 損 ＝ 赤 に塗っていた。第484期は良し悪しを言わない——「その席に置いたら、誰から誰へ、何が運ばれるか」を矢印で答える。
// **判定は持たない**——置いた後の並びを作って `Map11Carry.Flows`（中は `Map11Relations.Of` ＝ 会戦の台の線と同じ口）に聞くだけ。
// 門 `--form-relation-smoke` が、本当に置いた後の台の読み方と比べる。
// =====================================================================================
public static class Map11FormHints
{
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

    /// <summary>その駒を <paramref name="toSlot"/> に置いた後の、隊の矢印ぜんぶ（濃く出すのは <paramref name="toSlot"/> に触れる矢印）。</summary>
    public static List<Map11Carry.Flow> Preview(IReadOnlyDictionary<int, UnitDef> seats, UnitDef held, int toSlot, int fromSlot)
        => Map11Carry.Flows(After(seats, held, toSlot, fromSlot));

    /// <summary>矢印の集まりのうち、その席に触れるもの（出す線と受ける線）。</summary>
    public static List<Map11Carry.Flow> Touching(IEnumerable<Map11Carry.Flow> flows, int slot)
        => flows.Where(f => f.From == slot || f.To == slot).ToList();

    /// <summary>比べるための 1 行（門と検査が使う・席 → 席・札・活きる席）。</summary>
    public static string Key(Map11Carry.Flow f) => $"{f.From}>{f.To}:{f.Trait}:{f.Word}:{string.Join(",", f.UsedBy)}";

    // ---------------------------------------------------------------------------------
    // 文（すべて仮・表示だけ）
    // ---------------------------------------------------------------------------------

    /// <summary>
    /// 駒の短い名前 ＝ 二つ名を付けない名前（「見境なしのミサ」→「ミサ」・「廃棄聖騎士ガルド」→「ガルド」・「墓守リィカ」→「リィカ」）。
    /// 名前の終わりのカタカナの並びを引く（第484期 追記 3——前は「の」の後ろ ／ 後ろ 4 字で切っていて「士ガルド」「巨兵ドルガ」が出た）。
    /// 呼ぶカード・手札・セリフの話し手に使う。二つ名つきの名前は駒の札と会話の画面だけ。カタカナで終わらない名前はそのまま。
    /// </summary>
    public static string ShortName(string name)
    {
        int tail = name.Length;
        while (tail > 0 && (name[tail - 1] is >= 'ァ' and <= 'ヶ' || name[tail - 1] == 'ー')) tail--;
        return tail < name.Length ? name[tail..] : name;
    }

    /// <summary>1 行（全角 20 字まで）に切る——レリックの札の 1 行にだけ使う（駒の札は第484期から全文）。</summary>
    public static string Short20(string text)
    {
        if (text.Length == 0) return "";
        int cut = text.IndexOfAny(new[] { '。', '（', '\n' });
        string s = (cut > 0 ? text[..cut] : text).Trim();
        return s.Length > 20 ? s[..19] + "…" : s;
    }

    /// <summary>
    /// 隊のひとこと（置いた後・1 行・仮の文・20 字まで）。良し悪しは言わない。
    /// 「活きる」の印が付いた矢印があれば、受けて使う側の駒が言う（鍵 alive）。無ければ先頭の駒が、自分に触れる矢印を 1 本言う（鍵 lead）。
    /// 矢印が 1 本も無ければ 空席あり（empty）／ 誰とも繋がっていない（none）。返す <c>Speaker</c> は話す駒の席。
    /// </summary>
    public static (string Key, int Speaker, string Text) SquadLine(IReadOnlyDictionary<int, UnitDef> seats)
    {
        if (seats.Count == 0) return ("", -1, "");
        int lead = seats.Keys.Min();
        var flows = Map11Carry.Flows(seats);
        string N(int slot) => ShortName(seats[slot].Name);
        (string, int, string) Cut(string key, int who, string text) => (key, who, text.Length > 20 ? text[..20] : text);
        if (flows.FirstOrDefault(f => f.Alive) is { } a)
            return Cut("alive", a.UsedBy[0], $"{a.Word}が来る。……ありがたい");
        if (flows.FirstOrDefault(f => f.To == lead) is { } b) return Cut("lead", lead, $"{N(b.From)}から{b.Word}が来る");
        if (flows.FirstOrDefault(f => f.From == lead) is { } c) return Cut("lead", lead, $"{N(c.To)}に{c.Word}が行く");
        if (flows.Count > 0) return Cut("other", lead, $"{N(flows[0].From)}から{N(flows[0].To)}へ{flows[0].Word}");
        return seats.Count < FormationRules.PlayableSlots.Length ? ("empty", lead, "席が空いてる。まだ置ける") : ("none", lead, "誰とも繋がってないな");
    }
}
