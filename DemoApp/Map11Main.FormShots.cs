using BattleCore;
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// =====================================================================================
// 編成の札の検査（第483期・指示書 design/PHASE483_FORMATION_SCREEN_SPEC.md §4）。
//
//   場面の検査   --map11-capture=<置き場（絶対パス）>/f.png,form-all     （`--map3d --form3d --map-chapter=7`・1-2 ／ 1-3 は `--map-chapter-play=7 --map-chapter-stop=1|2`）
//                 1-1: 始め（6 枚）・駒を選んだ（光）・置いた後（線とひとこと）・駒の札・既定の組み方・作戦中の拠点
//                 1-2: 始め（持ち越し・金の札）・呼ぶ・強化・レリック・作戦中の中間拠点       1-3: 手札が 25 枚
//                 合否は `FORM_SCENES_COMPLETE ok=` の行。
//   操作の門     --map11-capture=<…>/o.png,form-ops   同じ操作を 新しい札（本物のクリック）と 今の 2D の編成画面の口 で 1 通しずつ行い、操作ごとの隊と金を比べる。`FORM_OPS_COMPLETE ok=`
//   光の門       --form-hint-smoke（頭なし）           得・損の光の答えと、本当に置いた後の台の線（会戦の台と同じ読み方）を、全部の置き方で比べる。`FORM_HINT_SMOKE_COMPLETE ok=`
//   今の画面の写し --map11-capture=<png>,form-old ／ form-old-mid（Phase 0 の写し・`--form-old`）
// =====================================================================================
public partial class Map11Main
{
    private static List<string>? _formOpsFirst;

    private void FormCloseCovers()
    {
        if (_introOverlay is not null) _introOverlay.Visible = false;
        if (_investOverlay is not null) _investOverlay.Visible = false;
        if (Chapter1.Active && Chapter1.InvestPending) Chapter1.AutoInvest();
    }

    /// <summary>作戦の画面へ出て、主力を最初の中間拠点（無い盤は拠点のまま）まで進め、その隊で編成を開く。戦闘は器具が決着。開けたか。</summary>
    private bool FormOpenInField()
    {
        if (Map11Session.Drafting)
        {
            if (!St.Squads.Any(q => q.Units is { Count: > 0 }) && St.Bench.Count > 0)
                foreach (int seat in FormationRules.PlayableSlots)
                    if (St.Bench.Count > 0) St.SwapWithBench(0, seat, 0);
            Map11Session.TakeOpening();
        }
        _reform = false;
        ClearHold();
        int main = Enumerable.Range(0, St.SquadCap).Where(i => St.Squads[i].Units is { Count: > 0 }).OrderByDescending(i => St.Squads[i].Units!.Count).DefaultIfEmpty(0).First();
        MapGraph g = St.Graph;
        int post = g.Lanes.Count > 1 ? g.Lanes[1].Where(c => g.IsOutpost(c)).DefaultIfEmpty(-1).First() : -1;
        if (post >= 0 && St.Stage.OutpostRewards is not null)
            for (int k = 0; k < 8 && !St.Finished && !St.Squads[main].Lost && !St.HeldOutposts.Contains(post); k++)
            {
                Map11Session.SetDestination(main, Dest.Of(g, post));
                HeadlessTurn3D();
            }
        if (St.RelicOffer.Count > 0) St.ChooseRelic(0);
        _selected = main;
        _guideSquadChosen = true;
        Refresh();
        if (!St.CanReform(main) || St.Finished) return false;
        ToggleReform();
        return _reform;
    }

    /// <summary>札の置き方の検査: 盤の 50% 以上が見えている・下 1／3 に収まる・部品どうしが重ならない・画面からはみ出さない・手札が収まる。</summary>
    private void FormLayoutCheck(string scene, List<string> fails)
    {
        Vector2 view = GetViewport().GetVisibleRect().Size;
        var screen = new Rect2(0, 0, view.X, view.Y);
        if (!FormShown) { fails.Add($"{scene}: 編成の札が出ていない"); return; }
        Rect2 tray = FormRect, card = FormCardRect;
        float covered = (tray.Intersection(screen).Area + (card.Size.X > 0 ? card.Intersection(screen).Area - Overlap(card, tray) : 0)) / (view.X * view.Y);
        bool dim = _formationScreen.Visible || _headerBand is { Visible: true };
        GD.Print($"FORM_LAYOUT {scene} 画面 {view.X:F0}x{view.Y:F0} 札 {tray.Position.X:F0},{tray.Position.Y:F0} {tray.Size.X:F0}x{tray.Size.Y:F0} 駒の札 {(card.Size.X > 0 ? $"{card.Position.X:F0},{card.Position.Y:F0} {card.Size.X:F0}x{card.Size.Y:F0}" : "—")} "
            + $"隠れている {covered * 100:F1}% 手札 {_formHand.Count} 枚（顔 {_formHand.FaceSize:F0}px・{(_formHand.Fits ? "収まる" : "はみ出す")}）呼ぶ {_formOffers.Count} 枚（{(_formOffers.Fits ? "収まる" : "はみ出す")}）今の編成画面 {(dim ? "出ている" : "出ていない")}");
        if (covered > 0.5f) fails.Add($"{scene}: 盤の {covered * 100:F1}% が隠れている（50% まで）");
        if (dim) fails.Add($"{scene}: 今の編成画面（盤を隠す）が出たまま");
        if (tray.Position.Y < view.Y * 2f / 3f - 3) fails.Add($"{scene}: 札が画面の下 1／3 を超えている");
        if (!screen.Grow(1).Encloses(tray)) fails.Add($"{scene}: 札が画面からはみ出す");
        if (card.Size.X > 0 && !screen.Grow(1).Encloses(card)) fails.Add($"{scene}: 駒の札が画面からはみ出す（{card}）");
        if (card.Size.X > 0 && Overlap(card, tray) > 4) fails.Add($"{scene}: 駒の札が札に重なる");
        var parts = FormParts();
        for (int i = 0; i < parts.Count; i++)
        {
            if (!tray.Grow(1).Encloses(parts[i].Rect)) fails.Add($"{scene}: {parts[i].Name} が札からはみ出す（{parts[i].Rect}）");
            for (int j = i + 1; j < parts.Count; j++)
                if (!(parts[i].Name == "呼ぶ" && parts[j].Name == "出撃") && Overlap(parts[i].Rect, parts[j].Rect) > 4) fails.Add($"{scene}: {parts[i].Name} が {parts[j].Name} に重なる");
        }
        if (!_formHand.Fits) fails.Add($"{scene}: 手札 {_formHand.Count} 枚が収まらない");
        if (_formCallBox.Visible && !_formOffers.Fits) fails.Add($"{scene}: 呼べる駒 {_formOffers.Count} 枚が収まらない");
    }

    private string FormSig()
        => $"金{St.Gold}｜手札 {string.Join(",", St.Bench.Select(u => $"{u.Def.Id}{St.StarText(u.Def)}{(u.Relic is { } r ? "◆" + r : "")}"))}｜"
           + string.Join("｜", St.Squads.Where(q => !St.IsLocked(q.Index)).Select(q => q.Label + ":" + string.Join(",", (q.Units ?? new List<UnitState>()).OrderBy(u => u.Slot).Select(u => $"{u.Slot}={u.Def.Id}{St.StarText(u.Def)}{(u.Relic is { } r ? "◆" + r : "")}"))))
           + $"｜札 {string.Join(",", St.RelicHand)}";

    private async Task FormCapture(string mode, string path)
    {
        try
        {
            if (mode == "form-all") { await FormScenes(path); return; }
            if (mode == "form-ops") { await FormOps(); return; }
            if (mode == "form-swap") { await FormSwap(); return; }
            // 今の画面（か新しい札）を、開いたところで 1 枚。`form-old-mid` ／ `form-mid` は作戦中の中間拠点で開いたところ。
            FormCloseCovers();
            bool ok = true;
            if (mode.EndsWith("-mid", StringComparison.Ordinal)) ok = FormOpenInField();
            else { _reform = true; ClearHold(); Refresh(); }
            await ToSignal(GetTree().CreateTimer(1.6), SceneTreeTimer.SignalName.Timeout);
            Error error = GetViewport().GetTexture().GetImage().SavePng(path);
            GD.Print($"FORM_CAPTURE mode={mode} ok={ok && error == Error.Ok} stage={St.Stage.Id} 新しい札={Form3DOn} 手札={St.Bench.Count} 金={St.Gold} 作戦ターン={St.Turn} path={path}");
            GetTree().Quit(error == Error.Ok ? 0 : 1);
        }
        catch (Exception e)
        {
            GD.PrintErr($"FORM_CAPTURE_FAILED mode={mode} {e}");
            GetTree().Quit(1);
        }
    }

    // =================================================================================
    // 場面の検査
    // =================================================================================

    private async Task FormScenes(string basePath)
    {
        var fails = new List<string>();
        string stem = basePath.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? basePath[..^4] : basePath;
        int shot = 0;
        async Task Frames(int n = 4) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        async Task Settle() { await ToSignal(GetTree().CreateTimer(0.5), SceneTreeTimer.SignalName.Timeout); await Frames(); }
        async Task Shot(string name)
        {
            await Settle();
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            string file = $"{stem}_{St.Stage.Id}_{++shot:00}_{name}.png";
            Error e = GetViewport().GetTexture().GetImage().SavePng(file);
            GD.Print($"FORM_SCENE_SHOT {name} error={e} path={file}");
            FormLayoutCheck(name, fails);
        }
        void Req(bool ok, string what) { GD.Print($"FORM_SCENE_CHECK {(ok ? "○" : "×")} {what}"); if (!ok) fails.Add(what); }
        Vector2 At(Rect2 layerRect) => GetViewport().GetFinalTransform() * (layerRect.GetCenter() * _uiScale);
        void Send(InputEvent e) => Input.ParseInputEvent(e);
        async Task Click(Rect2 layerRect)
        {
            Vector2 p = At(layerRect);
            Send(new InputEventMouseMotion { Position = p, GlobalPosition = p });
            await Frames(2);
            Send(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = p, GlobalPosition = p });
            await Frames(2);
            Send(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = p, GlobalPosition = p });
            await Frames(3);
        }
        async Task Drag(Rect2 fromRect, Rect2 toRect)
        {
            Vector2 a = At(fromRect), b = At(toRect);
            Send(new InputEventMouseMotion { Position = a, GlobalPosition = a });
            await Frames(2);
            Send(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = a, GlobalPosition = a });
            await Frames(2);
            for (int i = 1; i <= 6; i++)
            {
                Vector2 p = a.Lerp(b, i / 6f);
                Send(new InputEventMouseMotion { Position = p, GlobalPosition = p, ButtonMask = MouseButtonMask.Left, Relative = (b - a) / 6f });
                await Frames(2);
            }
            Send(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = b, GlobalPosition = b });
            await Frames(3);
        }
        Rect2 HandCard(UnitState u) => _formHand.CardRect(St.Bench.IndexOf(u));
        async Task Hover(Rect2 layerRect) { Vector2 p = At(layerRect); Send(new InputEventMouseMotion { Position = p, GlobalPosition = p }); await Frames(3); }
        async Task Away() { Vector2 p = GetViewport().GetFinalTransform() * new Vector2(GetViewport().GetVisibleRect().Size.X / 2, 80); Send(new InputEventMouseMotion { Position = p, GlobalPosition = p }); await Frames(3); }
        string HintText() => _formBoard.Hints is not { } h ? "（持っていない）"
            : string.Join(" ", h.OrderBy(kv => kv.Key).Select(kv => $"{FormationRules.SeatNames[kv.Key]}={(kv.Value.Sign is { } sg ? Map11Relations.LabelOf(sg) + "(" + string.Join("・", kv.Value.Words.Select(w => w.Word)) + ")" : "—")}"));

        try
        {
            await Frames(20);
            Req(Form3DOn, "新しい編成の札が入っている（3D ＋ `--form3d` か既定）");
            FormCloseCovers();
            if (!_reform) { _reform = true; ClearHold(); }
            Refresh();
            await Settle();
            Req(FormShown && !_formationScreen.Visible, "ステージの前: 編成の札が出ていて、今の編成画面（盤を隠す）は出ていない");
            string stage = St.Stage.Id;

            if (stage == "1-1")
            {
                // =========================== 始め（6 枚） ===========================
                Req(_formHand.Count == St.Bench.Count && St.Bench.Count >= 6, $"始め: 手札に {St.Bench.Count} 枚が顔と名前で並ぶ（{string.Join("・", St.Bench.Select(u => Map11FormHints.ShortName(u.Def.Name)))}）");
                Req(_formDefault.Visible && _formGo.Text == "出撃", "始め: 「既定の組み方」と「出撃」が出ている");
                await Shot("始め");

                // =========================== 駒を選んだ（緑と赤） ===========================
                // 光がいちばん多く出る置き方を探す（探すのは検査・置くのは本物のクリック）: 3 枚を前1・前3・中央に置いて、残りの 1 枚を持つ。
                var defs = St.Bench.ToList();
                (UnitState A, UnitState B, UnitState C, UnitState X, int Score) best = default;
                foreach (UnitState a in defs) foreach (UnitState b in defs) foreach (UnitState c in defs) foreach (UnitState x in defs)
                {
                    if (new[] { a, b, c, x }.Distinct().Count() < 4) continue;
                    var seats = new Dictionary<int, UnitDef> { [0] = a.Def, [1] = b.Def, [2] = c.Def };
                    var h = Map11FormHints.All(seats, x.Def, -1);
                    bool gain = h.Values.Any(v => v.Sign == Map11Relations.LinkSign.Gain), loss = h.Values.Any(v => v.Sign == Map11Relations.LinkSign.Loss);
                    int score = (gain ? 10 : 0) + (loss ? 10 : 0) + h.Values.Count(v => v.Sign is not null);
                    if (score > best.Score) best = (a, b, c, x, score);
                }
                Req(best.Score > 0, "駒を選んだ: 始めの 6 枚の中に、隣どうしの関係の立つ置き方がある");
                if (best.Score > 0)
                {
                    int presses = 0;
                    foreach (var (u, seat) in new[] { (best.A, 0), (best.B, 1), (best.C, 2) })
                    {
                        await Click(HandCard(u)); presses++;
                        Req(Holding && _formBoard.Hints is not null, $"置く: {u.Def.Name} を押すと持ち上がり、席が光る");
                        await Click(_formBoard.SeatRect(seat)); presses++;
                        Req(St.UnitAt(_selected, seat) == u && !Holding, $"置く: {FormationRules.SeatNames[seat]} を押すと {u.Def.Name} が置かれる");
                    }
                    await Click(HandCard(best.X));
                    var hints = _formBoard.Hints;
                    int green = hints?.Values.Count(v => v.Sign == Map11Relations.LinkSign.Gain) ?? 0, red = hints?.Values.Count(v => v.Sign == Map11Relations.LinkSign.Loss) ?? 0,
                        gold = hints?.Values.Count(v => v.Sign == Map11Relations.LinkSign.Both) ?? 0;
                    GD.Print($"FORM_SCENE 駒を選んだ {best.X.Def.Name} を持った: {HintText()}　緑 {green} 赤 {red} 金 {gold}");
                    Req(hints is not null && green + red + gold > 0, $"駒を選んだ: 置ける席が光る（緑 {green}・赤 {red}・金 {gold}）");
                    Req(hints is not null && hints.Values.Where(v => v.Sign is not null).All(v => v.Words.Count > 0 && v.Words.All(w => w.Word.Length is > 0 and <= 6)), "駒を選んだ: 光る席に、元になっている線の語が付く（6 字まで）");
                    Req(FormCardUnit?.Id == best.X.Def.Id && FormCardRect.Size.X > 0, "駒を選んだ: 選んだ駒の札が開く");
                    await Shot("駒を選んだ");

                    // =========================== 置いた後（線とひとこと） ===========================
                    int to = hints!.OrderBy(kv => kv.Value.Sign == Map11Relations.LinkSign.Gain ? 0 : kv.Value.Sign == Map11Relations.LinkSign.Both ? 1 : kv.Value.Sign is null ? 3 : 2)
                        .ThenBy(kv => St.UnitAt(_selected, kv.Key) is null ? 0 : 1).First().Key;
                    Map11FormHints.Hint said = hints[to];
                    await Drag(HandCard(best.X), _formBoard.SeatRect(to));
                    Req(St.UnitAt(_selected, to) == best.X && !Holding, $"置く（引いて離す）: {best.X.Def.Name} を {FormationRules.SeatNames[to]} まで引いて離すと置かれる");
                    Map11FormHints.Hint drawn = Map11FormHints.At(_formBoard.Links, to);
                    Req(drawn.Sign == said.Sign && drawn.Words.SequenceEqual(said.Words), $"置いた後: 光の答え（{(said.Sign is { } s1 ? Map11Relations.LabelOf(s1) : "—")}）と、台に出た線（{(drawn.Sign is { } s2 ? Map11Relations.LabelOf(s2) : "—")}）が同じ");
                    Req(_formBoard.LinkCount > 0, $"置いた後: 隣どうしに関係の線が出る（{_formBoard.LinkCount} 本）");
                    Req(FormSayText.Length > 0 && FormSayText.Length <= 20 + 8, $"置いた後: 先頭の駒のひとこと {FormSayText}（鍵 {FormSayKey}）");
                    await Away();
                    await Shot("置いた後");

                    // =========================== 入れ替える・外す ===========================
                    UnitState s0 = St.UnitAt(_selected, 0)!, s1u = St.UnitAt(_selected, 1)!;
                    await Click(_formBoard.SeatRect(0));
                    await Click(_formBoard.SeatRect(1));
                    Req(St.UnitAt(_selected, 0) == s1u && St.UnitAt(_selected, 1) == s0, "入れ替える: 席を押して、もう 1 つの席を押すと入れ替わる");
                    int benchBefore = St.Bench.Count;
                    await Click(_formBoard.SeatRect(2));
                    Rect2 handRect = _formHand.GetGlobalRect();
                    await Click(new Rect2(handRect.End - new Vector2(30, 30), new Vector2(10, 10)));
                    Req(St.UnitAt(_selected, 2) is null && St.Bench.Count == benchBefore + 1, "外す: 席の駒を押して、手札の空いた所を押すと手札へ下がる");

                    // =========================== 駒の札 ===========================
                    await Click(_formBoard.SeatRect(0));
                    UnitDef? shown = FormCardUnit;
                    Req(shown is not null && FormCardRect.Size.X > 0, $"駒の札: 席の駒を押すと開く（{shown?.Name}）");
                    Req(_formArt.Visible && _formArt.HasArt, "駒の札: 立ち絵が出る");
                    Req(FormCardPlus.Length is > 0 and <= 20 && FormCardMinus.Length <= 20, $"駒の札: マイナス「{FormCardMinus}」とプラス「{FormCardPlus}」が 1 行ずつ（全角 20 字まで）");
                    Req((St.Stage.Stars.EnhancePrice > 0) == (FormEnhanceButton is not null), $"駒の札: 「強化（金 n）」のボタン（{FormEnhanceButton?.Text ?? "この盤は強化なし"}）");
                    await Shot("駒の札");
                    _formMore = true; RefreshFormCard();
                    await Shot("駒の札_くわしく");
                    _formMore = false;
                    await Click(_formBoard.SeatRect(0));   // 離す
                    await Away();
                    Req(!Holding && FormCardRect.Size.X == 0, "駒の札: 同じ駒をもう 1 度押すと離れて、札が閉じる");
                    GD.Print($"FORM_SCENE 押した回数 1 隊（4 枚）を組むのに {presses + 2} 回（1 枚につき 2 回: 駒 → 席。引いて離せば 1 回）");
                }

                // =========================== 既定の組み方 ===========================
                await Click(_formDefault.GetGlobalRect());
                int placed = St.Squads.Sum(q => q.Units?.Count ?? 0);
                Req(placed > 0 && St.Bench.Count == 0, $"既定の組み方: 押すと手札が全部配られる（{string.Join("／", St.Squads.Where(q => !St.IsLocked(q.Index)).Select(q => $"{q.Label} {q.Units?.Count ?? 0}"))}）");
                Req(FormShown, "既定の組み方: 押した後も編成の札のまま（得・損の線がそのまま見える）");
                await Away();
                await Shot("既定の組み方");

                // =========================== 出撃 → 作戦中に拠点で開く ===========================
                await Click(_formGo.GetGlobalRect());
                await Settle();
                Req(!_reform && !FormShown && _hud3d!.Visible, "出撃: 札が閉じて作戦の画面（四隅の UI）に戻る");
                Map11Session.TakeOpening();   // 作戦が始まった形にする（1 刻目を進める前でも「出撃」の後）
                Select(0);
                ToggleReform();
                await Settle();
                Req(FormShown && _formGo.Text == "作戦に戻る" && !_formDefault.Visible && !Map11Clock.Running, "作戦中の拠点: 札が開く・時計は止まっている・「作戦に戻る」");
                Req(_ringForm is { Visible: true }, "作戦中の拠点: 組んでいる隊の足元に青い輪");
                await Shot("作戦中の拠点");
            }
            else if (stage == "1-2")
            {
                // =========================== 始め（持ち越し）・金の札 ===========================
                var (call, enh, rev) = FormUses();
                await Settle();
                GD.Print($"FORM_SCENE 1-2 の始め 金 {St.Gold} 使いどころ: 呼べる {call}・強化できる {enh}・呼び戻せる {rev}　金の札「{_formGoldNum.Text}　{_formGoldUses.Text}」光 {FormGoldGlow}");
                Req(_formGold.Visible && _formGoldNum.Text == $"金 {St.Gold}", $"金の札: 金 {St.Gold} が出ている");
                Req((call > 0) == _formGoldUses.Text.Contains("呼べる") && (enh > 0) == _formGoldUses.Text.Contains("強化できる"), $"金の札: 使いどころの数「{_formGoldUses.Text}」");
                Req(FormGoldGlow == (St.Gold >= 8 && call + enh + rev > 0), $"金の札: 金が 8 以上で 1 つも使っていなければ光る（金 {St.Gold}・光 {FormGoldGlow}）");
                await Shot("始め_持ち越し");

                // =========================== 呼ぶ ===========================
                Req(_formCallBox.Visible && _formOffers.Count == St.Offers.Count && St.Offers.Count > 0, $"呼ぶ: 呼べる駒の顔が並ぶ（{string.Join("・", St.Offers.Select(d => Map11FormHints.ShortName(d.Name)))}・値段 金 {St.RecruitPrice}）");
                Req(St.Offers.Any(d => AxisMarkOf(d).Mark.Length > 0), $"呼ぶ: 軸の印（{string.Join("", St.Offers.Select(d => AxisMarkOf(d).Mark))}）");
                if (St.Offers.Count > 0)
                {
                    await Hover(_formOffers.CardRect(0));
                    Req(FormCardUnit is not null && FormCardRect.Size.X > 0, $"呼ぶ: 触れると駒の札が開く（{FormCardUnit?.Name}・「{_formOfferNote.Text}」）");
                    await Shot("呼ぶ");
                    int gold = St.Gold, hand = St.Bench.Count, price = St.RecruitPrice;
                    UnitDef want = St.Offers[0];
                    bool could = St.CanRecruit(0);
                    await Click(_formOffers.CardRect(0));
                    Req(!could || (St.Gold == gold - price && St.Bench.Count == hand + 1 && St.Bench[^1].Def.Name == St.OfferDef(want).Name), $"呼ぶ: 押すと {want.Name} が手札に入り、金が {price} 減る（金 {gold} → {St.Gold}）");
                    await Frames(6);
                    Req(!could || !FormGoldGlow, "金の札: 1 つ使ったら光は消える");
                    // =========================== 強化 ===========================
                    if (could && St.Stage.Stars.EnhancePrice > 0)
                    {
                        UnitState fresh = St.Bench[^1];
                        await Click(HandCard(fresh));
                        Req(FormEnhanceButton is { Disabled: false } || St.EnhanceBlock(fresh) is not null, $"強化: 駒の札に「{FormEnhanceButton?.Text}」（{St.EnhanceBlock(fresh) ?? "押せる"}）");
                        if (FormEnhanceButton is { Disabled: false } en)
                        {
                            int g0 = St.Gold, cost = St.EnhancePrice;
                            string before = St.StarText(fresh.Def);
                            await Click(en.GetGlobalRect());
                            Req(St.Gold == g0 - cost, $"強化: 押すと金が {cost} 減り、☆が進む（{before} → {(St.Bench.Count > 0 ? St.StarText(St.Bench[^1].Def) : "?")}）");
                            await Shot("強化");
                        }
                        ClearHold(); Refresh();
                    }
                }

                // =========================== レリック ===========================
                if (St.Stage.Relic.On)
                {
                    if (St.RelicHand.Count == 0)
                    {
                        TraitId give = RelicCatalog.All.First(i => St.RelicHolder(i.Id) is null).Id;
                        St.RelicHand.Add(give);
                        GD.Print($"FORM_SCENE レリック 手持ちが無いので、検査の仮の 1 枚を足した（{RelicCatalog.Info(give).Name}）");
                        Refresh();
                    }
                    await Click(_formTabRelic.GetGlobalRect());
                    Req(_formRelicBox.Visible && _formRelics.GetChildCount() > 0, $"レリック: 持っている札が並ぶ（{string.Join("・", St.RelicHand.Select(r => RelicCatalog.Info(r).Name))}）");
                    TraitId relic = St.RelicHand[0];
                    await Click(((Control)_formRelics.GetChild(0)).GetGlobalRect());
                    Req(_holdRelic == relic, $"レリック: 札を押すとつまむ（{RelicCatalog.Info(relic).Name}）");
                    await Shot("レリック");
                    int seat = SeatsOf(_selected).Keys.DefaultIfEmpty(-1).Min();
                    if (seat >= 0)
                    {
                        await Click(_formBoard.SeatRect(seat));
                        UnitState? holder = St.UnitAt(_selected, seat);
                        Req(holder?.Relic == relic && _holdRelic is null, $"レリック: 駒を押すと持たせる（{holder?.Def.Name} に {RelicCatalog.Info(relic).Name}）");
                        await Away();
                        await Shot("レリック_付けた");
                    }
                    await Click(_formTabCall.GetGlobalRect());
                }

                // =========================== 作戦中の中間拠点 ===========================
                bool opened = FormOpenInField();
                await Settle();
                Req(opened && FormShown, $"作戦中の中間拠点: {PlaceName(St.Squads[_selected].Pos)} で札が開く（作戦ターン {Map11Session.ShownTurn}）");
                Req(!Map11Clock.Running, "作戦中の中間拠点: 時計は止まっている");
                Req(!_formationScreen.Visible && !CoverShown, "作戦中の中間拠点: 盤はそのまま見える（暗幕・盤を隠す窓なし）");
                await Shot("作戦中の中間拠点");
            }
            else
            {
                // =========================== 手札が多い（25 枚） ===========================
                await Shot("始め_持ち越し");
                var own = St.Bench.Concat(St.Squads.SelectMany(q => q.Units ?? new List<UnitState>())).Select(u => St.Stage.Stars.On ? St.Stage.Stars.BaseOf(u.Def).Id : u.Def.Id).ToHashSet();
                int added = 0;
                foreach (UnitDef d in UnitCatalog.All)
                {
                    if (St.Bench.Count >= 25) break;
                    if (!own.Add(d.Id)) continue;
                    St.Bench.Add(BattleEngine.Materialize(Formation.Build(front1: d), BattleContext.PlayerTeam)[0]);
                    added++;
                }
                Refresh();
                await Settle();
                GD.Print($"FORM_SCENE 手札が多い 検査の仮の駒を {added} 枚足して手札 {St.Bench.Count} 枚");
                Req(_formHand.Count >= 25 && _formHand.Fits, $"手札が多い: {_formHand.Count} 枚が札の中に収まる（顔 {_formHand.FaceSize:F0}px）");
                await Shot("手札25枚");
                await Click(HandCard(St.Bench[^1]));
                Req(Holding && FormCardUnit is not null, "手札が多い: いちばん後ろの 1 枚も押せる");
                await Shot("手札25枚_選んだ");
            }
        }
        catch (Exception e) { fails.Add("例外: " + e.Message); GD.PrintErr(e.ToString()); }
        foreach (string f in fails) GD.Print("FORM_SCENE_FAIL " + f);
        Vector2 size = GetViewport().GetVisibleRect().Size;
        GD.Print($"FORM_SCENES_COMPLETE stage={St.Stage.Id} view={size.X:F0}x{size.Y:F0} shots={shot} ok={fails.Count == 0} failed={fails.Count}");
        GetTree().Quit(fails.Count == 0 ? 0 : 1);
    }

    // =================================================================================
    // 操作の門: 新しい札（本物のクリック）と、今の 2D の編成画面の口で、同じ操作の後の隊と金が同じ
    // =================================================================================

    private async Task FormOps()
    {
        async Task Frames(int n = 4) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        Vector2 At(Rect2 layerRect) => GetViewport().GetFinalTransform() * (layerRect.GetCenter() * _uiScale);
        async Task Click(Rect2 layerRect)
        {
            Vector2 p = At(layerRect);
            Input.ParseInputEvent(new InputEventMouseMotion { Position = p, GlobalPosition = p });
            await Frames(2);
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = p, GlobalPosition = p });
            await Frames(2);
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = p, GlobalPosition = p });
            await Frames(3);
        }
        bool tray = _formOpsFirst is null;
        var log = new List<string>();
        try
        {
            await Frames(20);
            if (!tray) _form3dFlag = false;   // 2 通し目は今の編成画面の口
            FormCloseCovers();
            _reform = true; ClearHold(); _selected = 0;
            if (St.Stage.Relic.On && St.RelicHand.Count == 0) St.RelicHand.Add(RelicCatalog.All.First(i => St.RelicHolder(i.Id) is null).Id);
            Refresh();
            await Frames(10);
            if (tray && !FormShown) throw new InvalidOperationException("新しい編成の札が出ていない（`--map3d --form3d` で起動する）");
            log.Add("始め ｜ " + FormSig());
            void Note(string op) { log.Add(op + " ｜ " + FormSig()); GD.Print($"FORM_OPS {(tray ? "札" : "2D")} {log[^1]}"); }

            // 駒が 1 枚も席に無ければ、先に手札の頭を前1 へ（どちらの通しも同じ）。
            if (SeatsOf(0).Count == 0 && St.Bench.Count > 0)
            {
                if (tray) { await Click(_formHand.CardRect(0)); await Click(_formBoard.SeatRect(0)); } else { OnBenchPressed(0); OnSquadSlot(0); }
                Note("置く（頭の 1 枚を前1 へ）");
            }
            // ---- 外す: いちばん後ろの席の駒を手札へ ----
            int off = SeatsOf(0).Keys.Max();
            if (tray) { await Click(_formBoard.SeatRect(off)); Rect2 h = _formHand.GetGlobalRect(); await Click(new Rect2(h.End - new Vector2(30, 30), new Vector2(10, 10))); }
            else { OnSquadSlot(off); OnBenchPressed(St.Bench.Count); }
            Note($"外す（{FormationRules.SeatNames[off]}）");
            // ---- 置く: 手札の最後の駒を、空いている席のうち番号の若い席へ ----
            int empty = FormationRules.PlayableSlots.First(x => St.UnitAt(0, x) is null);
            int last = St.Bench.Count - 1;
            if (tray) { await Click(_formHand.CardRect(last)); await Click(_formBoard.SeatRect(empty)); } else { OnBenchPressed(last); OnSquadSlot(empty); }
            Note($"置く（手札の最後 → {FormationRules.SeatNames[empty]}）");
            // ---- 入れ替える: 駒のいる席のうち番号の若い 2 つ ----
            var two = SeatsOf(0).Keys.OrderBy(x => x).Take(2).ToList();
            if (two.Count == 2)
            {
                if (tray) { await Click(_formBoard.SeatRect(two[0])); await Click(_formBoard.SeatRect(two[1])); } else { OnSquadSlot(two[0]); OnSquadSlot(two[1]); }
                Note($"入れ替える（{FormationRules.SeatNames[two[0]]} ⇔ {FormationRules.SeatNames[two[1]]}）");
            }
            // ---- 呼ぶ: 候補の頭 ----
            if (St.Stage.Gold.On && St.CanRecruit(0))
            {
                if (tray) await Click(_formOffers.CardRect(0));
                else
                {
                    Button call = _benchList.GetChildren().OfType<Button>().First(b => b.Text.StartsWith("呼ぶ", StringComparison.Ordinal) || b.Text.StartsWith("無料", StringComparison.Ordinal));
                    call.EmitSignal(BaseButton.SignalName.Pressed);
                    await Frames();
                }
                Note("呼ぶ（候補の頭）");
            }
            else log.Add("呼ぶ ｜ 押せない（金が足りない ／ 候補が無い）");
            // ---- 強化: 手札の最後の駒 ----
            if (St.Bench.Count > 0 && St.Stage.Stars.EnhancePrice > 0 && St.CanEnhance(St.Bench[^1]))
            {
                int at = St.Bench.Count - 1;
                if (tray) { await Click(_formHand.CardRect(at)); await Click(FormEnhanceButton!.GetGlobalRect()); }
                else { OnBenchPressed(at); PressEnhance(St.Bench[at]); }
                ClearHold(); Refresh(); await Frames();
                Note("強化（手札の最後）");
            }
            else log.Add("強化 ｜ 押せない");
            // ---- レリックを付ける: 手持ちの頭の札を、駒のいる席のうち番号の若い席の駒へ ----
            if (St.Stage.Relic.On && St.RelicHand.Count > 0)
            {
                TraitId r = St.RelicHand[0];
                int seat = SeatsOf(0).Keys.Min();
                if (tray) { await Click(_formTabRelic.GetGlobalRect()); await Click(((Control)_formRelics.GetChild(0)).GetGlobalRect()); await Click(_formBoard.SeatRect(seat)); }
                else { _holdRelic = r; OnSquadSlot(seat); }
                Note($"レリックを付ける（{RelicCatalog.Info(r).Name} → {FormationRules.SeatNames[seat]}）");
            }
            else log.Add("レリック ｜ この盤には無い");
        }
        catch (Exception e) { log.Add("例外: " + e.Message); GD.PrintErr(e.ToString()); }

        if (tray)
        {
            // 1 通し目（札）を覚えて、場面を読み直す——同じ seed で同じ所まで器具が通し直すので、同じ始めから 2 通し目（2D の口）が走る。
            _formOpsFirst = log;
            GetTree().ReloadCurrentScene();
            return;
        }
        List<string> first = _formOpsFirst!;
        int same = Enumerable.Range(0, Math.Min(first.Count, log.Count)).Count(i => first[i] == log[i]);
        bool ok = first.Count == log.Count && same == log.Count && !log.Any(l => l.StartsWith("例外", StringComparison.Ordinal)) && log.Count(l => !l.Contains("押せない") && !l.Contains("無い")) >= 5;
        for (int i = 0; i < Math.Max(first.Count, log.Count); i++)
        {
            string a = i < first.Count ? first[i] : "（無い）", b = i < log.Count ? log[i] : "（無い）";
            GD.Print($"FORM_OPS_ROW {(a == b ? "○" : "×")} {a}" + (a == b ? "" : $"\n            2D: {b}"));
        }
        GD.Print($"FORM_OPS_COMPLETE stage={St.Stage.Id} ops={log.Count - 1} same={same}/{log.Count} ok={ok}");
        GetTree().Quit(ok ? 0 : 1);
    }

    /// <summary>
    /// 測りの口（`,form-swap`・レビュー用）: いまの各隊について、損の線がいちばん少ない（同じなら得の線が多い）並べ替えを全部の席の入れ替えから探し、
    /// 今の並びと比べて、各道の先頭の敵との勝ち目（会戦の台と同じ 20 回）がどう変わるかを出す。盤は動かさない。
    /// </summary>
    private async Task FormSwap()
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        static IEnumerable<int[]> Perms(int[] items, int k)
        {
            if (k == 0) { yield return Array.Empty<int>(); yield break; }
            foreach (int x in items)
                foreach (int[] rest in Perms(items.Where(y => y != x).ToArray(), k - 1))
                    yield return rest.Prepend(x).ToArray();
        }
        (int Wins, string Fell) Odds(List<UnitState> own, Dictionary<UnitState, int> seatOf, Map11State.Node node)
        {
            int wins = 0;
            var fell = new Dictionary<string, int>();
            for (int k = 0; k < OddsRuns; k++)
            {
                var mine = own.Select(u => { UnitState c = Map11State.CloneForOdds(u); c.Slot = seatOf[u]; return c; }).OrderBy(c => c.Slot).ToList();
                BattleResult run = BattleEngine.Run(mine, St.PeekFoe(node).Where(u => u.IsAlive).Select(Map11State.CloneForOdds).ToList(), 7919 * k + 13, verbose: false);
                if (run.PlayerWon) wins++;
                foreach (UnitState u in mine) if (!u.IsAlive) fell[u.Def.Name] = fell.GetValueOrDefault(u.Def.Name) + 1;
            }
            return (wins, string.Join("・", fell.OrderByDescending(kv => kv.Value).Select(kv => $"{kv.Key} {kv.Value}")));
        }
        var foes = Enumerable.Range(0, St.Stage.LaneCount).Select(r => St.Nodes[r].FirstOrDefault(n => !n.Cleared)).Where(n => n is not null).Select(n => n!).ToList();
        foreach (Map11State.Squad q in St.Squads.Where(q => !St.IsLocked(q.Index) && q.Units is { Count: > 1 }))
        {
            var own = q.Units!.Where(u => u.IsAlive).ToList();
            var now = own.ToDictionary(u => u, u => u.Slot);
            (int Loss, int Gain) Score(Dictionary<UnitState, int> seatOf)
            {
                var links = Map11Relations.Of(seatOf.ToDictionary(kv => kv.Value, kv => kv.Key.Def));
                return (links.Count(l => l.Sign == Map11Relations.LinkSign.Loss), links.Count(l => l.Sign == Map11Relations.LinkSign.Gain));
            }
            var best = now; var bestScore = Score(now);
            foreach (int[] p in Perms(FormationRules.PlayableSlots.ToArray(), own.Count))
            {
                var seatOf = own.Select((u, i) => (u, p[i])).ToDictionary(x => x.u, x => x.Item2);
                var s = Score(seatOf);
                if (s.Loss < bestScore.Loss || (s.Loss == bestScore.Loss && s.Gain > bestScore.Gain)) { best = seatOf; bestScore = s; }
            }
            string Show(Dictionary<UnitState, int> seatOf) => string.Join(" ", seatOf.OrderBy(kv => kv.Value).Select(kv => $"{FormationRules.SeatNames[kv.Value]}={Map11FormHints.ShortName(kv.Key.Def.Name)}"));
            var s0 = Score(now);
            GD.Print($"FORM_SWAP {St.Stage.Id} {q.Label} 今: {Show(now)}（損 {s0.Loss}・得 {s0.Gain}）→ 置き直し: {Show(best)}（損 {bestScore.Loss}・得 {bestScore.Gain}）");
            foreach (Map11State.Node node in foes)
            {
                var a = Odds(own, now, node); var b = Odds(own, best, node);
                GD.Print($"FORM_SWAP   対 {node.Def.Name}: {a.Wins}／{OddsRuns} → {b.Wins}／{OddsRuns}　倒れた: 今 [{a.Fell}] ／ 置き直し [{b.Fell}]");
            }
        }
        GD.Print("FORM_SWAP_COMPLETE");
        GetTree().Quit(0);
    }

    // =================================================================================
    // 光の門（頭なし）: 得・損の光の答えが、本当に置いた後の台の線と同じ
    // =================================================================================

    private async Task FormHintSmoke()
    {
        int checkedCount = 0, lit = 0, wrong = 0, lineups = 0;
        var signs = new Dictionary<string, int> { ["得"] = 0, ["損"] = 0, ["両方"] = 0, ["—"] = 0 };
        var words = new SortedDictionary<string, int>(StringComparer.Ordinal);
        try
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            FormCloseCovers();
            _reform = true; _selected = 0;
            // 手札を「編成に選べる全部の駒」にする（検査の仮の駒・盤は進めない）。
            foreach (Map11State.Squad q in St.Squads)
                if (St.CanReform(q.Index) && q.Units is { } us)
                    foreach (UnitState u in us.ToList()) St.SwapWithBench(q.Index, u.Slot, -1);
            var have = St.Bench.Select(u => u.Def.Id).ToHashSet();
            foreach (UnitDef d in UnitCatalog.All)
                if (have.Add(d.Id)) St.Bench.Add(BattleEngine.Materialize(Formation.Build(front1: d), BattleContext.PlayerTeam)[0]);
            // 会戦の台と同じ読み方: 隊の生きている駒を席で引いて `Map11Relations.Of`（`FillClash` と同じ式）。
            List<Map11Relations.Link> Stand() => Map11Relations.Of(St.PeekSquad(0).Where(u => u.IsAlive).GroupBy(u => u.Slot).ToDictionary(grp => grp.Key, grp => grp.First().Def));
            void Compare(Map11FormHints.Hint hint, int slot, string what)
            {
                Map11FormHints.Hint drawn = Map11FormHints.At(Stand(), slot);
                checkedCount++;
                string label = hint.Sign is { } sg ? Map11Relations.LabelOf(sg) : "—";
                signs[label]++;
                if (hint.Sign is not null) lit++;
                foreach (var (w, _) in hint.Words) words[w] = words.GetValueOrDefault(w) + 1;
                if (hint.Sign == drawn.Sign && hint.Words.SequenceEqual(drawn.Words)) return;
                wrong++;
                if (wrong <= 12) GD.Print($"FORM_HINT_FAIL {what}: 光 {label}({string.Join("・", hint.Words.Select(x => x.Word))}) ≠ 台 {(drawn.Sign is { } d2 ? Map11Relations.LabelOf(d2) : "—")}({string.Join("・", drawn.Words.Select(x => x.Word))})");
            }
            var rng = new Random(483);
            int[] seatsAll = FormationRules.PlayableSlots.ToArray();
            for (int round = 0; round < 60; round++)
            {
                // 並びを作る: 0〜4 枚を無作為の席へ（前の並びは手札へ戻す）。
                foreach (UnitState u in St.PeekSquad(0).ToList()) St.SwapWithBench(0, u.Slot, -1);
                int n = round % 5;
                foreach (int seat in seatsAll.OrderBy(_ => rng.Next()).Take(n)) St.SwapWithBench(0, seat, rng.Next(St.Bench.Count));
                lineups++;
                var before = SeatsOf(0);
                // (1) 手札の駒を各席へ: 光の答え → 本当に置く → 台の線 → 戻す。
                foreach (UnitState held in St.Bench.OrderBy(_ => rng.Next()).Take(14).ToList())
                    foreach (int to in seatsAll)
                    {
                        Map11FormHints.Hint hint = Map11FormHints.Of(before, held.Def, to, -1);
                        int index = St.Bench.IndexOf(held);
                        bool occupied = St.UnitAt(0, to) is not null;
                        if (!St.SwapWithBench(0, to, index)) { wrong++; continue; }
                        Compare(hint, to, $"手札の {held.Def.Name} → {FormationRules.SeatNames[to]}（並び {string.Join("・", before.OrderBy(kv => kv.Key).Select(kv => $"{FormationRules.SeatNames[kv.Key]}={kv.Value.Name}"))}）");
                        St.SwapWithBench(0, to, occupied ? index : -1);
                    }
                // (2) 席の駒をほかの席へ（入れ替え）。
                foreach (int from in before.Keys.ToList())
                    foreach (int to in seatsAll)
                    {
                        if (to == from) continue;
                        Map11FormHints.Hint hint = Map11FormHints.Of(before, before[from], to, from);
                        if (!St.SwapSeats(0, from, 0, to)) { wrong++; continue; }
                        Compare(hint, to, $"{FormationRules.SeatNames[from]} の {before[from].Name} → {FormationRules.SeatNames[to]}");
                        St.SwapSeats(0, from, 0, to);
                    }
            }
        }
        catch (Exception e) { wrong++; GD.PrintErr("FORM_HINT_SMOKE 例外 " + e); }
        GD.Print($"FORM_HINT_SMOKE 光の内訳 {string.Join(" ", signs.Select(kv => $"{kv.Key} {kv.Value}"))}　線の語 {string.Join(" ", words.Select(kv => $"{kv.Key} {kv.Value}"))}");
        // Phase 0 の表に使う: 席から引ける関係の表（札 → 語・得 ／ 損・形）。
        foreach (var (id, rule) in Map11Relations.Table.OrderBy(x => x.Rule.Sign).ThenBy(x => x.Rule.Word, StringComparer.Ordinal))
            GD.Print($"FORM_HINT_RULE {Map11Relations.LabelOf(rule.Sign)}\t{rule.Word}\t{rule.Shape}\t{(rule.Conditional ? "条件つき" : "いつも")}\t{id}\t{string.Join("・", UnitCatalog.All.Where(d => d.Traits.Contains(id)).Select(d => d.Name))}\t{rule.Mean}");
        bool ok = wrong == 0 && checkedCount > 2000 && lit > 100;
        GD.Print($"FORM_HINT_SMOKE_COMPLETE stage={St.Stage.Id} lineups={lineups} checked={checkedCount} lit={lit} wrong={wrong} ok={ok}");
        GetTree().Quit(ok ? 0 : 1);
    }
}
