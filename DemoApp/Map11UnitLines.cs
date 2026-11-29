using BattleCore;
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// =====================================================================================
// 駒の要約の文（第484期 追記 1）——駒の札と呼ぶカードに出す マイナス 1 行・プラス 1 行。
//
// 文はコードに埋めない——`DemoApp/story/unit_lines.txt`（UTF-8）を読む（ポンがテキストだけ直して試せる）。
//   書式: 駒の id｜マイナス｜プラス　　（// で始まる行と空行は読み飛ばす・どちらかが空でもよい）
//   1 行は全角 24 字まで（半角は 0.5 字）。超えた行・知らない id・同じ id の 2 度書きは `--form-relation-smoke` が落とす。
// ファイルに無い駒（と、空にした側）は、説明の全文の頭を 20 字で切ったもの（`Map11FormHints.Short20`）。
// **表示だけ**——この文を読んで分岐する規則は 0 件。
// =====================================================================================

public static class Map11UnitLines
{
    /// <summary>要約の置き場（`res://` からの相対）。</summary>
    public const string File = "story/unit_lines.txt";
    /// <summary>1 行の長さの上限（全角で数える・半角は 0.5）。</summary>
    public const int MaxWidth = 24;

    public readonly record struct Line(string Minus, string Plus);

    private static Dictionary<string, Line>? _lines;

    /// <summary>全角で数えた長さ（台本と同じ数え方）。</summary>
    public static double WidthOf(string text) => StoryScript.WidthOf(text);

    /// <summary>テキストを読む。読めない行は <paramref name="errors"/> に足して飛ばす。</summary>
    public static Dictionary<string, Line> Parse(string text, List<string> errors)
    {
        var lines = new Dictionary<string, Line>(StringComparer.Ordinal);
        string[] rows = text.Replace("\r\n", "\n").Split('\n');
        for (int i = 0; i < rows.Length; i++)
        {
            string row = rows[i].Trim().TrimStart('﻿');
            if (row.Length == 0 || row.StartsWith("//", StringComparison.Ordinal)) continue;
            string[] p = row.Split('｜');
            if (p.Length != 3) { errors.Add($"{i + 1} 行目: 「駒の id｜マイナス｜プラス」の形でない: {row}"); continue; }
            string id = p[0].Trim(), minus = p[1].Trim(), plus = p[2].Trim();
            if (UnitCatalog.Everyone.All(d => d.Id != id)) { errors.Add($"{i + 1} 行目: 駒の id「{id}」を知らない"); continue; }
            if (lines.ContainsKey(id)) { errors.Add($"{i + 1} 行目: 駒の id「{id}」が 2 度書いてある"); continue; }
            foreach ((string what, string s) in new[] { ("マイナス", minus), ("プラス", plus) })
                if (WidthOf(s) > MaxWidth) errors.Add($"{i + 1} 行目: {id} の{what}が全角 {WidthOf(s):0.#} 字（{MaxWidth} 字まで）: {s}");
            lines[id] = new Line(minus, plus);
        }
        return lines;
    }

    /// <summary>置いてあるファイルを読む（無ければ空・1 度だけ）。</summary>
    public static IReadOnlyDictionary<string, Line> Lines
    {
        get
        {
            if (_lines is not null) return _lines;
            string path = "res://" + File;
            try { _lines = Godot.FileAccess.FileExists(path) ? Parse(Godot.FileAccess.GetFileAsString(path), new List<string>()) : new(); }
            catch (Exception) { _lines = new(); }
            return _lines;
        }
    }

    /// <summary>読み直す（検査が使う）。</summary>
    public static void Forget() => _lines = null;

    /// <summary>ファイルに要約があるか（マイナス ／ プラスのどちらか）。</summary>
    public static bool Has(UnitDef def) => Lines.ContainsKey(BaseId(def));

    /// <summary>マイナスの 1 行（ファイルに無ければ全文の頭 20 字・全文が空なら空）。</summary>
    public static string Minus(UnitDef def) => Pick(def, minus: true, Lines);
    /// <summary>プラスの 1 行。</summary>
    public static string Plus(UnitDef def) => Pick(def, minus: false, Lines);

    internal static string Pick(UnitDef def, bool minus, IReadOnlyDictionary<string, Line> lines)
    {
        if (lines.TryGetValue(BaseId(def), out Line l))
        {
            string s = minus ? l.Minus : l.Plus;
            if (s.Length > 0) return s;
        }
        return Map11FormHints.Short20(minus ? def.MinusText : def.PlusText);
    }

    /// <summary>1 章で使う駒（遊ぶ 1 章の加入の表: 始めの 6 枚 ＋ 盤ごとに呼べるようになる駒）。表の並びのまま。</summary>
    public static IReadOnlyList<(UnitDef Def, string From)> ChapterUnits()
    {
        RosterRule roster = Chapter1.Default.Roster ?? RosterRule.Off;
        var list = new List<(UnitDef, string)>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (string n in roster.Start) if (seen.Add(n)) list.Add((RosterRule.Find(n), "始めの 6 枚"));
        foreach ((string stage, IReadOnlyList<string> units) in roster.Joins)
            foreach (string n in units) if (seen.Add(n)) list.Add((RosterRule.Find(n), stage + " から"));
        return list;
    }

    /// <summary>
    /// 書き出し（`--unit-text-export`・第484期 追記 1 の 7）: 1 章で使う駒の id・名前・二つ名・今のマイナスの全文・プラスの全文・軸 を Markdown の表にする。
    /// 要約の下書き（Web 側）に使う。今ファイルにある要約も並べる。
    /// </summary>
    public static string Export()
    {
        var units = ChapterUnits();
        static string Cell(string s) => s.Replace("|", "／").Replace("\r", "").Replace("\n", " ");
        var sb = new System.Text.StringBuilder();
        sb.Append($"# 1 章で使う {units.Count} 体の文（要約の下書き用）\n\n");
        sb.Append("生成物（`Godot_console.exe --path DemoApp --headless -- --unit-text-export`）。手で直さない——駒の文が変わったら吐き直す。\n");
        sb.Append($"遊ぶ 1 章の加入の表（{(Chapter1.Default.Roster ?? RosterRule.Off).Name}）の並び。\n\n");
        sb.Append($"要約は `DemoApp/{File}` に `駒の id｜マイナス｜プラス` で書く（1 行は全角 {MaxWidth} 字まで・半角は 0.5 字）。ファイルに無い駒は、全文の頭を 20 字で切ったものが出る（下の表の「今出る 1 行」）。\n\n");
        sb.Append("| 駒の id | 名前 | 二つ名 | 軸 | いつから | マイナスの全文 | プラスの全文 | 今出る 1 行（－） | 今出る 1 行（＋） |\n|---|---|---|---|---|---|---|---|---|\n");
        foreach ((UnitDef d, string from) in units)
        {
            // 名前 ＝ 後ろのカタカナの並び・二つ名 ＝ その前（「墓守リィカ」→ 墓守 ／ リィカ・「のろまの巨兵ドルガ」→ のろまの巨兵 ／ ドルガ）。
            int tail = d.Name.Length;
            while (tail > 0 && (d.Name[tail - 1] is >= 'ァ' and <= 'ヶ' || d.Name[tail - 1] == 'ー')) tail--;
            string name = tail < d.Name.Length ? d.Name[tail..] : d.Name;
            string title = tail < d.Name.Length ? d.Name[..tail] : "";
            sb.Append($"| `{d.Id}` | {Cell(name)} | {Cell(title.Length > 0 ? title : "—")} | {Cell(string.Join("・", d.Tags))} | {from} | {Cell(d.MinusText)} | {Cell(d.PlusText)} | {Cell(Minus(d))}{(Has(d) ? "" : "（切った）")} | {Cell(Plus(d))}{(Has(d) ? "" : "（切った）")} |\n");
        }
        sb.Append($"\n全文の長さ: マイナス 平均 {units.Average(u => u.Def.MinusText.Length):F0} 字（最長 {units.Max(u => u.Def.MinusText.Length)}）・プラス 平均 {units.Average(u => u.Def.PlusText.Length):F0} 字（最長 {units.Max(u => u.Def.PlusText.Length)}）。要約がファイルにある駒 {units.Count(u => Has(u.Def))} ／ {units.Count}。\n");
        return sb.ToString();
    }

    /// <summary>☆で強くなった写しも、元の駒の id で引く（☆の写しは id の後ろに印が付くことがある）。</summary>
    private static string BaseId(UnitDef def)
    {
        if (UnitCatalog.Everyone.Any(d => d.Id == def.Id)) return def.Id;
        return UnitCatalog.Everyone.FirstOrDefault(d => d.Name == def.Name)?.Id ?? def.Id;
    }
}
