using BattleCore;
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// =====================================================================================
// 編成の札の検査（第483期 → 第484期に矢印の見せ方へ合わせて直した・指示書 design/PHASE484_FORMATION_RELATIONS_SPEC.md §5）。
//
//   関係の門     --form-relation-smoke（頭なし）       特性の 4 分けに抜けが無い・表どうしが合っている・画面の矢印が、本当に置いた後の台の線と食い違わない。
//                                                      `FORM_RELATION_SMOKE_COMPLETE ok=`（`--form-hint-smoke` も同じ門を回す）
//   場面の検査   --map11-capture=<置き場（絶対パス）>/f.png,form-all     （`--map3d --map-chapter=7`・1-2 ／ 1-3 は `--map-chapter-play=7 --map-chapter-stop=1|2`）
//                 1-1: 4 列・隊の一覧・マップの名札と敵の旗・始め・駒を持った・駒を運んだ（矢印）・置いた後・駒に触れた・駒の札（全文・数値・強化後）・既定の組み方・作戦中の拠点
//                 1-2: 金の札・関係のある手札・「活きる」の印・呼ぶカード・強化・レリック・作戦中の中間拠点       1-3: 手札 25 枚・並び替え・矢印が多い隊
//                 合否は `FORM_SCENES_COMPLETE ok=` の行。
//   操作の門     --map11-capture=<…>/o.png,form-ops   同じ操作を 新しい札（本物のクリック）と 今の 2D の編成画面の口 で 1 通しずつ行い、操作ごとの隊と金を比べる。`FORM_OPS_COMPLETE ok=`
//   今の画面の写し --map11-capture=<png>,form-old ／ form-old-mid（`--form-old`）・測りの口 ,form-swap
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

    /// <summary>
    /// 札の置き方の検査: 札は画面の 40%・駒の札を開いても盤の 55% 以上が見えている（「くわしく」を開いても同じ大きさ）・部品どうしが重ならない・画面からはみ出さない・手札が収まる・
    /// 矢印の語が席や顔に重ならない・語は全角 6 字以内・席を赤や緑で塗っていない。
    /// </summary>
    /// <summary>札（40%）と駒の札を合わせて、盤を隠してよい割合（第484期 追記 1 で 50% → 45%）。</summary>
    internal const float FormCoverMax = 0.45f;

    private void FormLayoutCheck(string scene, List<string> fails)
    {
        Vector2 view = GetViewport().GetVisibleRect().Size;
        var screen = new Rect2(0, 0, view.X, view.Y);
        if (!FormShown) { fails.Add($"{scene}: 編成の札が出ていない"); return; }
        Rect2 tray = FormRect, card = FormCardRect;
        float covered = (tray.Intersection(screen).Area + (card.Size.X > 0 ? card.Intersection(screen).Area - Overlap(card, tray) : 0)) / (view.X * view.Y);
        bool dim = _formationScreen.Visible || _headerBand is { Visible: true };
        var labels = _formBoard.Labels;
        GD.Print($"FORM_LAYOUT {scene} 画面 {view.X:F0}x{view.Y:F0} 札 {tray.Position.X:F0},{tray.Position.Y:F0} {tray.Size.X:F0}x{tray.Size.Y:F0}（高さ {tray.Size.Y / view.Y * 100:F1}%）駒の札 {(card.Size.X > 0 ? $"{card.Position.X:F0},{card.Position.Y:F0} {card.Size.X:F0}x{card.Size.Y:F0}" : "—")} "
            + $"隠れている {covered * 100:F1}% 手札 {_formHand.Count} 枚（顔 {_formHand.FaceSize:F0}px・{(_formHand.Fits ? "収まる" : "はみ出す")}）呼ぶカード {_formOffers.Count} 枚 矢印 {_formBoard.Arrows.Count} 本（濃い {_formBoard.Arrows.Count(a => a.Bold)}）語 {string.Join("・", labels.Select(l => l.Text))} 今の編成画面 {(dim ? "出ている" : "出ていない")}");
        if (Math.Abs(tray.Size.Y / view.Y - FormShare) > 0.01f) fails.Add($"{scene}: 札の高さが画面の {tray.Size.Y / view.Y * 100:F1}%（{FormShare * 100:F0}% で固定）");
        if (covered > FormCoverMax) fails.Add($"{scene}: 盤の {covered * 100:F1}% が隠れている（{FormCoverMax * 100:F0}% まで）");
        // 駒の札の立ち絵: 顔の四角が切れていない・顔の真ん中が札の上半分より上（狙いは上 1／3）。
        if (card.Size.X > 0 && _formArt.Visible && _formCardTop.Visible && _formArt.Framed)
        {
            Rect2 face = _formArt.FaceBox;
            Vector2 art = _formArt.Size;
            GD.Print($"FORM_FACE {scene} {FormCardUnit?.Name} 立ち絵 {art.X:F0}x{art.Y:F0} 顔 {face.Position.X:F0},{face.Position.Y:F0} {face.Size.X:F0}x{face.Size.Y:F0}（真ん中は上から {face.GetCenter().Y / art.Y * 100:F0}%）");
            if (face.Position.Y < -1 || face.Position.X < -1 || face.End.X > art.X + 1 || face.End.Y > art.Y + 1) fails.Add($"{scene}: 駒の札の立ち絵で {FormCardUnit?.Name} の顔が切れている（{face}）");
            // 顔の真ん中は上 1／3（顔の四角が大きくて 1／3 に置くと上が切れる駒は、切れないいちばん上・体ぜんぶが顔の駒（ムグ）は絵ぜんぶ）。
            if (face.GetCenter().Y > art.Y * 0.36f && face.Position.Y > art.Y * 0.04f && face.Size.Y < art.Y * 0.6f) fails.Add($"{scene}: 駒の札の立ち絵で {FormCardUnit?.Name} の顔が下にある（上から {face.GetCenter().Y / art.Y * 100:F0}%）");
        }
        if (dim) fails.Add($"{scene}: 今の編成画面（盤を隠す）が出たまま");
        if (!screen.Grow(1).Encloses(tray)) fails.Add($"{scene}: 札が画面からはみ出す");
        if (card.Size.X > 0 && !screen.Grow(1).Encloses(card)) fails.Add($"{scene}: 駒の札が画面からはみ出す（{card}）");
        if (card.Size.X > 0 && Overlap(card, tray) > 4) fails.Add($"{scene}: 駒の札が札に重なる");
        var parts = FormParts();
        for (int i = 0; i < parts.Count; i++)
        {
            if (!tray.Grow(1).Encloses(parts[i].Rect)) fails.Add($"{scene}: {parts[i].Name} が札からはみ出す（{parts[i].Rect}）");
            for (int j = i + 1; j < parts.Count; j++)
                if (Overlap(parts[i].Rect, parts[j].Rect) > 4) fails.Add($"{scene}: {parts[i].Name} が {parts[j].Name} に重なる");
        }
        if (!_formHand.Fits) fails.Add($"{scene}: 手札 {_formHand.Count} 枚が収まらない");
        if (_formCallBox.Visible && !_formOffers.Fits) fails.Add($"{scene}: 呼ぶカード {_formOffers.Count} 枚が収まらない");
        // 矢印の語: 席（顔を含む床の四角）に重ならない・語どうしが重ならない・全角 6 字以内（まとめた矢印は語 1 つごと）。
        for (int i = 0; i < labels.Count; i++)
        {
            foreach (int slot in FormationRules.PlayableSlots)
                if (Overlap(labels[i].Rect, _formBoard.Tile(slot)) > 4) fails.Add($"{scene}: 矢印の語「{labels[i].Text}」が {FormationRules.SeatNames[slot]} の席に重なる");
            for (int j = i + 1; j < labels.Count; j++)
                if (Overlap(labels[i].Rect, labels[j].Rect) > 4) fails.Add($"{scene}: 矢印の語「{labels[i].Text}」と「{labels[j].Text}」が重なる");
        }
        foreach (Map11Carry.Flow f in _formBoard.Flows)
            if (f.Word.Length is 0 or > 6) fails.Add($"{scene}: 矢印の語「{f.Word}」が全角 6 字を超える");
        // 色の検査: 席を塗る色は 1 つ（置ける席の淡い色）だけで、得 ／ 損 の色（緑 ／ 赤）ではない。
        Color gain = SeatLinks.ColorOf(Map11Relations.LinkSign.Gain), loss = SeatLinks.ColorOf(Map11Relations.LinkSign.Loss);
        if (FormBoard.SeatFills.Length != 1 || FormBoard.SeatFills.Any(c => c.IsEqualApprox(gain) || c.IsEqualApprox(loss)))
            fails.Add($"{scene}: 席を赤か緑で塗っている");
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
            if (mode == "form-portraits") { await FormPortraitSheet(path); return; }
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
    // 見比べの絵（第484期 追記 2）: 1 章で使う駒ぜんぶの 駒の札の立ち絵 と 呼ぶカード を 1 枚に並べる（`,form-portraits`）。
    // 大きさは今の画面の札から測る（駒の札の立ち絵・呼ぶカードの幅と高さ）。顔の四角が切れていないか・要約のプラスが 2 段に入るかも数える。
    // =================================================================================

    private async Task FormPortraitSheet(string path)
    {
        async Task Frames(int n = 4) { for (int i = 0; i < n; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
        var fails = new List<string>();
        await Frames(20);
        FormCloseCovers();
        if (!_reform) { _reform = true; ClearHold(); }
        Refresh();
        await ToSignal(GetTree().CreateTimer(1.0), SceneTreeTimer.SignalName.Timeout);
        Vector2 cardArt = _formArt.CustomMinimumSize;
        float callW = _formOffers.Count > 0 ? _formOffers.CardWide : 140;
        float callH = Math.Max(120, _formOffers.Size.Y);
        var units = Map11UnitLines.ChapterUnits().Select(u => u.Def).ToList();
        const int cols = 7;
        int rows = (units.Count + cols - 1) / cols;
        float cellW = cardArt.X + callW + 30, cellH = Math.Max(cardArt.Y, callH) + 34;
        var view = new SubViewport { Size = new Vector2I((int)(cols * cellW) + 10, (int)(rows * cellH) + 10), RenderTargetUpdateMode = SubViewport.UpdateMode.Always, TransparentBg = false, Disable3D = true };
        AddChild(view);
        view.AddChild(new ColorRect { Color = new Color(0.045f, 0.055f, 0.075f), Size = view.Size });
        var arts = new List<(UnitDef Def, FormPortrait Card, FormPortrait Call)>();
        var calls = new List<FormCallCards>();
        for (int i = 0; i < units.Count; i++)
        {
            UnitDef d = units[i];
            var at = new Vector2(10 + (i % cols) * cellW, 10 + (i / cols) * cellH);
            Label name = UiKit.Text($"{d.Name}（{d.Id}）", 13, UiKit.Ink);
            name.Position = at;
            view.AddChild(name);
            var card = new FormPortrait { Wide = 2.1f, Position = at + new Vector2(0, 22), Size = cardArt };
            card.SetUnit(d);
            view.AddChild(card);
            // 呼ぶカードは、画面と同じ部品を 1 枚だけ入れて描く（立ち絵・名前・要約のプラス・値段）。
            var call = new FormCallCards { Position = at + new Vector2(cardArt.X + 12, 22), Size = new Vector2(callW * 3 + 16, callH) };
            view.AddChild(call);
            call.Set(new List<FormCallCards.Card> { new(d, Map11FormHints.ShortName(d.Name), "金 —", true, "", Colors.White, Map11UnitLines.Plus(d)) });
            call.Size = new Vector2(callW * 3 + 16, callH);
            calls.Add(call);
            arts.Add((d, card, call.Art(0)!));
        }
        await Frames(8);
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        int cutFaces = 0, dots = 0;
        for (int i = 0; i < arts.Count; i++)
        {
            (UnitDef d, FormPortrait card, FormPortrait call) = arts[i];
            string Check(FormPortrait p, string where)
            {
                if (!p.Framed) return $"{where}: 顔の位置を引けない絵";
                Rect2 f = p.FaceBox;
                // 顔の四角が絵そのものの上の端より上に出ている駒（ドルガ・ガルド: 元の絵が頭のすぐ上で終わっている）は 4 px まで許す。
                bool cut = f.Position.Y < -4 || f.Position.X < -1 || f.End.X > p.Size.X + 1 || f.End.Y > p.Size.Y + 1;
                return cut ? $"{where}: 顔の四角が切れている（{f.Position.X:F0},{f.Position.Y:F0} {f.Size.X:F0}x{f.Size.Y:F0} ／ 絵 {p.Size.X:F0}x{p.Size.Y:F0}）" : "";
            }
            string a = Check(card, "駒の札"), b = Check(call, "呼ぶカード");
            var plusRows = calls[i].PlusRows(0);
            bool fits = calls[i].PlusFits(0);
            if (a.Length > 0 || b.Length > 0) { cutFaces++; fails.Add($"{d.Name}: {a} {b}"); }
            float share = call.FaceBox.Size.X / Math.Max(1, call.Size.X);
            if (call.HeadMode && share < 0.45f) fails.Add($"{d.Name}: 呼ぶカードの頭の幅が {share * 100:F0}%（45% 以上）");
            if (call.HeadMode != !FormPortrait.NoHead.Contains(d.Id)) fails.Add($"{d.Name}: 呼ぶカードの寄せ方が違う");
            if (Map11FormHints.ShortName(d.Name).Length > 5 || d.Name.Length > Map11FormHints.ShortName(d.Name).Length && !d.Name.EndsWith(Map11FormHints.ShortName(d.Name), StringComparison.Ordinal)) fails.Add($"{d.Name}: 短い名前が変");
            GD.Print($"FORM_PORTRAIT_CALL {d.Id} 短い名前「{Map11FormHints.ShortName(d.Name)}」 頭の幅 {share * 100:F0}%{(call.HeadMode ? "" : "（人の形でない・体ぜんぶ）")}");
            if (!fits) { dots++; fails.Add($"{d.Name}: 呼ぶカードのプラスが 2 段に入らない「{string.Join("｜", plusRows)}」"); }
            GD.Print($"FORM_PORTRAIT {d.Id} {d.Name} 背景を抜いた={(FormPortraitCut.CutIds.Contains(d.Id) ? "○" : "—")} 顔={(a.Length + b.Length == 0 ? "○" : "×")} プラス {plusRows.Count} 段{(fits ? "" : "（…）")}「{string.Join("｜", plusRows)}」 要約={(Map11UnitLines.Has(d) ? "ファイル" : "頭 20 字")}");
        }
        Error error = view.GetTexture().GetImage().SavePng(path);
        foreach (string f in fails) GD.Print($"FORM_PORTRAIT_FAIL {f}");
        GD.Print($"FORM_PORTRAITS_COMPLETE ok={error == Error.Ok && fails.Count == 0} {units.Count} 体・顔が切れた {cutFaces}・プラスに「…」 {dots}・呼ぶカードの幅 {callW:F0} 高さ {callH:F0}・背景を抜いた {FormPortraitCut.CutIds.Count} 体（{string.Join(" ", FormPortraitCut.CutIds.OrderBy(x => x))}） path={path}");
        GetTree().Quit(error == Error.Ok && fails.Count == 0 ? 0 : 1);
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
        // 押したまま持つ（少し引く）→ 運ぶ → 離す。場面の途中で写しを撮るために分けてある。
        async Task Grab(Rect2 fromRect)
        {
            Vector2 a = At(fromRect);
            Send(new InputEventMouseMotion { Position = a, GlobalPosition = a });
            await Frames(2);
            Send(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = a, GlobalPosition = a });
            await Frames(2);
            for (int i = 1; i <= 2; i++)
            {
                Vector2 p = a + new Vector2(0, -10 * i);
                Send(new InputEventMouseMotion { Position = p, GlobalPosition = p, ButtonMask = MouseButtonMask.Left, Relative = new Vector2(0, -10) });
                await Frames(2);
            }
        }
        async Task Carry(Rect2 toRect)
        {
            Vector2 b = At(toRect);
            for (int i = 0; i < 2; i++)
            {
                Vector2 p = b + new Vector2(i == 0 ? -6 : 0, 0);
                Send(new InputEventMouseMotion { Position = p, GlobalPosition = p, ButtonMask = MouseButtonMask.Left, Relative = new Vector2(3, 0) });
                await Frames(3);
            }
        }
        async Task Release(Rect2 atRect)
        {
            Vector2 b = At(atRect);
            Send(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = b, GlobalPosition = b });
            await Frames(3);
        }
        Rect2 HandCard(UnitState u) => _formHand.CardRect(FormHandShown(u));
        async Task Hover(Rect2 layerRect) { Vector2 p = At(layerRect); Send(new InputEventMouseMotion { Position = p, GlobalPosition = p }); await Frames(3); }
        async Task Away() { Vector2 p = GetViewport().GetFinalTransform() * new Vector2(GetViewport().GetVisibleRect().Size.X / 2, 80); Send(new InputEventMouseMotion { Position = p, GlobalPosition = p }); await Frames(3); }
        string Arrows() => _formBoard.Arrows.Count == 0 ? "（矢印なし）"
            : string.Join(" ", _formBoard.Arrows.Select(a => $"{FormationRules.SeatNames[a.From]}→{FormationRules.SeatNames[a.To]}「{a.Text}」{Map11Carry.KindLabel(a.Kind)}{(a.Alive ? "▲" : "")}{(a.Bold ? "" : "（薄）")}"));
        UnitState Fixture(UnitDef d)
        {
            UnitState u = BattleEngine.Materialize(Formation.Build(front1: d), BattleContext.PlayerTeam)[0];
            St.Bench.Add(u);
            return u;
        }

        try
        {
            await Frames(20);
            Req(Form3DOn, "新しい編成の札が入っている（3D の既定）");
            FormCloseCovers();
            if (!_reform) { _reform = true; ClearHold(); }
            Refresh();
            await Settle();
            Req(FormShown && !_formationScreen.Visible, "ステージの前: 編成の札が出ていて、今の編成画面（盤を隠す）は出ていない");
            string stage = St.Stage.Id;
            // 4 列: 隊の一覧 ｜ 編成 ｜ 手札 ｜ 仲間を呼ぶ（左から・重ならない）。
            var cols = new[] { _formSquadList.GetGlobalRect(), _formBoard.GetGlobalRect(), _formHand.GetGlobalRect(), _formGo.GetGlobalRect() };
            Req(cols[0].End.X <= cols[1].Position.X + 1 && cols[1].End.X <= cols[2].Position.X + 1 && cols[2].End.X <= cols[3].Position.X + 1, "4 列: 隊の一覧 ｜ 編成 ｜ 手札 ｜ 仲間を呼ぶ が左から並ぶ");
            int open = Enumerable.Range(0, St.Squads.Length).Count(i => !St.IsLocked(i));
            Req(_formSquadList.Lines.Count == open && _formSquadList.Lines.All(l => l.Faces.Length == 5 && l.Faces.Count(f => f is not null) == (St.Squads[l.Squad].Lost ? 0 : SeatsOf(l.Squad).Count)),
                $"隊の一覧: 1 隊 1 行（{open} 行）に、5 体の顔が席の順に並ぶ（空席は空の丸）——{string.Join(" ／ ", _formSquadList.Lines.Select(l => $"{l.Label} {string.Join("", l.Faces.Select(f => f is null ? "○" : Map11FormHints.ShortName(f.Name)[..1]))}"))}");
            // 編成のあいだも、盤の上に隊の番号と敵の名札が出ている。
            await Frames(10);
            int foePlates = _plateRects3d.Count;
            Req(_hud3d!.Visible && _hud3d.Plates.Visible && foePlates > 0, $"マップ: 編成のあいだも駒の名札が出ている（{foePlates} 枚: {string.Join("・", _plateRects3d.Select(p => p.Name).Take(6))}）");
            Req(!_hud3d.CornersShown, "マップ: 作戦の UI（隊の札・刻のボタン）は編成のあいだ隠す");
            Req(_plateRects3d.All(p => Overlap(p.Rect, FormRect) < 4), "マップ: 名札は編成の札の下に入らない");
            var anyFoe = _mapPicks.Where(p => p.Foe is { Cleared: false } && _pieces3d.TryGetValue(p.Marker, out Map3DPiece? pc) && pc.Shown && pc.ScreenRect(_camera).End.Y < GetViewport().GetVisibleRect().Size.Y * (1 - FormShare)).Select(p => p.Foe!).FirstOrDefault();
            if (anyFoe is not null)
            {
                FormFoeHover = anyFoe;
                await Frames(4);
                Req(FormFoeTipCount > 0, $"マップ: 敵の旗に触れると中身が出る（{anyFoe.Def.Name}・顔 {FormFoeTipCount} 種）");
                if (stage == "1-1") await Shot("敵の旗に触れた");
                FormFoeHover = null;
                await Frames(3);
            }

            if (stage == "1-1")
            {
                // =========================== 始め（6 枚） ===========================
                Req(_formHand.Count == St.Bench.Count && St.Bench.Count >= 6, $"始め: 手札に {St.Bench.Count} 枚が顔と名前で並ぶ（{string.Join("・", St.Bench.Select(u => Map11FormHints.ShortName(u.Def.Name)))}）");
                Req(_formDefault.Visible && _formGo.Text == "出撃", "始め: 「既定の組み方」と「出撃」が出ている");
                Req(_formOffers.Count == St.Offers.Count && Enumerable.Range(0, _formOffers.Count).All(_formOffers.HasArt), $"呼ぶカード: 候補 {_formOffers.Count} 枚が立ち絵つきの縦長のカードで並ぶ");
                await Shot("始め");

                // =========================== 駒を運んだときの矢印 ===========================
                // 矢印がいちばん多く出る置き方を探す（探すのは検査・置くのは本物のクリック）: 3 枚を前1・前3・中央に置いて、残りの 1 枚を持つ。
                var defs = St.Bench.ToList();
                (UnitState A, UnitState B, UnitState C, UnitState X, int Seat, int Score) best = default;
                foreach (UnitState a in defs) foreach (UnitState b in defs) foreach (UnitState c in defs) foreach (UnitState x in defs)
                {
                    if (new[] { a, b, c, x }.Distinct().Count() < 4) continue;
                    var seats = new Dictionary<int, UnitDef> { [0] = a.Def, [1] = b.Def, [2] = c.Def };
                    foreach (int to in new[] { 3, 4 })
                    {
                        var touch = Map11FormHints.Touching(Map11FormHints.Preview(seats, x.Def, to, -1), to);
                        int score = touch.Count + touch.Select(f => f.Kind).Distinct().Count() * 3 + (touch.Any(f => f.Alive) ? 10 : 0) + (x.Def.Id == "mudo" ? 5 : 0);
                        if (touch.Count > 0 && score > best.Score) best = (a, b, c, x, to, score);
                    }
                }
                Req(best.Score > 0, "駒を運ぶ: 始めの 6 枚の中に、矢印の立つ置き方がある");
                if (best.Score > 0)
                {
                    int presses = 0;
                    foreach (var (u, seat) in new[] { (best.A, 0), (best.B, 1), (best.C, 2) })
                    {
                        if (seat == 0)
                        {
                            // 押す ＝ 選ぶだけ（第484期 追記 4）: 手札の駒を押し、席を押しても、置かれない。
                            await Click(HandCard(u));
                            Req(Holding && !_formBoard.Placing && FormCardPinned && FormCardUnit?.Id == u.Def.Id, $"押す: {u.Def.Name} を押すと選ばれて駒の札が固定で出る（席は光らない）");
                            await Click(_formBoard.SeatRect(seat));
                            Req(St.UnitAt(_selected, seat) is null && St.Bench.Contains(u) && !Holding, $"押す → 押す: 手札の駒を押して席を押しても、置かれない（何も無い所を押したので選択は外れる）");
                        }
                        await Drag(HandCard(u), _formBoard.SeatRect(seat)); presses++;
                        Req(St.UnitAt(_selected, seat) == u && !Holding, $"置く: {u.Def.Name} を {FormationRules.SeatNames[seat]} まで引いて離すと置かれる");
                    }
                    await Away();
                    await Grab(HandCard(best.X));
                    Req(Holding && _formBoard.Placing && _formBoard.Arrows.All(a => !a.Bold), $"駒を持った: {best.X.Def.Name} を押したまま引くと持ち上がる——席は淡い色で光るだけ（良し悪しでは塗らない）・矢印はまだ薄い");
                    Req(FormCardUnit?.Id == best.X.Def.Id && FormCardRect.Size.X > 0 && FormCardPinned, "駒を持った: 持った駒の札が開いて固定される");
                    await Shot("駒を持った");
                    await Carry(_formBoard.SeatRect(best.Seat));
                    var want = Map11FormHints.Touching(Map11FormHints.Preview(SeatsOf(_selected), best.X.Def, best.Seat, -1), best.Seat);
                    var bold = _formBoard.Arrows.Where(a => a.Bold).ToList();
                    GD.Print($"FORM_SCENE 駒を運んだ {best.X.Def.Name} を {FormationRules.SeatNames[best.Seat]} の上へ: {Arrows()}");
                    Req(_formBoard.Focus == best.Seat && bold.Count > 0 && bold.All(a => a.From == best.Seat || a.To == best.Seat), $"駒を運んだ: その席に置いた場合の矢印が濃く出る（{bold.Count} 本・出どころ → 届く先）");
                    Req(_formBoard.Labels.Count == bold.Count && _formBoard.Labels.All(l => l.Text.Length > 0), $"駒を運んだ: 矢印の途中に語（{string.Join("・", _formBoard.Labels.Select(l => l.Text))}）");
                    Req(want.Select(Map11FormHints.Key).OrderBy(k => k).SequenceEqual(Map11FormHints.Touching(_formBoard.Flows, best.Seat).Select(Map11FormHints.Key).OrderBy(k => k)), "駒を運んだ: 画面の矢印は、置いた後の並びから引いたものと同じ");
                    await Shot("駒を運んだ");

                    // =========================== 置いた後 ===========================
                    var before = _formBoard.Flows.Select(Map11FormHints.Key).OrderBy(k => k).ToList();
                    await Release(_formBoard.SeatRect(best.Seat));
                    Req(St.UnitAt(_selected, best.Seat) == best.X && !Holding, $"置く（引いて離す）: {best.X.Def.Name} を {FormationRules.SeatNames[best.Seat]} まで引いて離すと置かれる");
                    await Away();
                    Req(_formBoard.Flows.Select(Map11FormHints.Key).OrderBy(k => k).SequenceEqual(before), $"置いた後: 運んだときの矢印と、置いた後の矢印が同じ（{before.Count} 本）");
                    Req(_formBoard.Arrows.Count > 0 && _formBoard.Arrows.All(a => !a.Bold) && _formBoard.Labels.Count == 0, "置いた後: 隊の矢印は薄く残る（語は出さない）");
                    Req(FormSayText.Length > 0 && FormSayText.Length <= 20 + 8, $"置いた後: ひとこと {FormSayText}（鍵 {FormSayKey}）");
                    await Shot("置いた後");
                    await Hover(_formBoard.SeatRect(best.Seat));
                    Req(_formBoard.Arrows.Any(a => a.Bold) && _formBoard.Arrows.Where(a => a.Bold).All(a => a.From == best.Seat || a.To == best.Seat), "駒に触れた: その駒が出す線と受ける線だけが濃くなる");
                    Req(FormCardUnit?.Id == best.X.Def.Id && !FormCardPinned, "駒に触れた: 駒の札が一時表示される（固定ではない）");
                    await Shot("駒に触れた");
                    await Away();

                    // =========================== 入れ替える・外す ===========================
                    UnitState s0 = St.UnitAt(_selected, 0)!, s1u = St.UnitAt(_selected, 1)!;
                    await Click(_formBoard.SeatRect(0));
                    await Away();
                    Req(_holdSlot == 0 && _formBoard.Arrows.Where(a => a.Bold).All(a => a.From == 0 || a.To == 0) && !_formBoard.Placing, "押す: 席の駒を押すと選ばれ、その駒の矢印だけが濃い（席は光らない）");
                    await Click(_formBoard.SeatRect(1));
                    Req(St.UnitAt(_selected, 0) == s0 && St.UnitAt(_selected, 1) == s1u && _holdSlot == 1, "押す → 押す: 席を押して、もう 1 つの席を押しても入れ替わらない（選ぶ駒が替わるだけ）");
                    int benchBefore = St.Bench.Count;
                    Rect2 handRect = _formHand.GetGlobalRect();
                    await Click(new Rect2(handRect.End - new Vector2(30, 30), new Vector2(10, 10)));
                    Req(St.Bench.Count == benchBefore && St.UnitAt(_selected, 1) == s1u && !Holding, "押す → 押す: 席の駒を押して手札の空いた所を押しても、下がらない（選択が外れるだけ）");
                    await Drag(_formBoard.SeatRect(0), _formBoard.SeatRect(1));
                    Req(St.UnitAt(_selected, 0) == s1u && St.UnitAt(_selected, 1) == s0, "入れ替える: 席の駒を、もう 1 つの席まで引いて離すと入れ替わる");
                    await Drag(_formBoard.SeatRect(2), new Rect2(handRect.End - new Vector2(30, 30), new Vector2(10, 10)));
                    Req(St.UnitAt(_selected, 2) is null && St.Bench.Count == benchBefore + 1, "外す: 席の駒を、手札の空いた所まで引いて離すと手札へ下がる");
                    // 隊をまたいで移す: 席の駒を、隊の一覧の別の隊の丸まで引いて離す（戻す）。
                    int other = Enumerable.Range(0, _formSquadList.Lines.Count).FirstOrDefault(r => _formSquadList.Lines[r].Squad != _selected && St.CanReform(_formSquadList.Lines[r].Squad), -1);
                    if (other >= 0)
                    {
                        int oq = _formSquadList.Lines[other].Squad, k0 = Array.IndexOf(FormSquadList.SeatOrder, 0);
                        UnitState mover = St.UnitAt(_selected, 0)!;
                        UnitState? there = St.UnitAt(oq, 0);
                        await Drag(_formBoard.SeatRect(0), _formSquadList.SpotRect(other, k0));
                        Req(St.UnitAt(oq, 0) == mover && St.UnitAt(_selected, 0) == there, $"隊をまたぐ: 席の駒を、隊の一覧の {St.Squads[oq].Label} の丸まで引いて離すと移る（{mover.Def.Name}）");
                        St.SwapSeats(oq, 0, _selected, 0); ClearHold(); Refresh(); await Frames();
                    }
                    // 下げるのボタン: ドラッグしなくても手札へ戻せる。下げた駒は選んだまま。
                    {
                        UnitState low = St.UnitAt(_selected, 1)!;
                        await Click(_formBoard.SeatRect(1));
                        await Away();
                        Button? down = _formCardBody.FindChildren("*", "Button", true, false).OfType<Button>().FirstOrDefault(b => b.Text == "下げる");
                        Req(down is not null, "下げる: 駒の札に「下げる」のボタンがある");
                        if (down is not null)
                        {
                            await Click(down.GetGlobalRect());
                            await Away();
                            Req(St.Bench.Contains(low) && _holdBench == St.Bench.IndexOf(low) && FormCardUnit?.Id == low.Def.Id, $"下げる: ボタンで {low.Def.Name} が手札へ戻り、選んだまま残る");
                            await Drag(HandCard(low), _formBoard.SeatRect(1));
                            Req(St.UnitAt(_selected, 1) == low, "下げる: 引いて元の席へ戻した");
                        }
                    }

                    // =========================== 駒の札（全文・数値・強化後） ===========================
                    await Click(_formBoard.SeatRect(0));
                    await Away();
                    UnitDef? shown = FormCardUnit;
                    Req(shown is not null && FormCardRect.Size.X > 0 && FormCardPinned, $"駒の札: 席の駒を押すと開いて固定される（{shown?.Name}）");
                    Req(_formArt.Visible && _formArt.HasArt, "駒の札: 立ち絵が出る");
                    Req(shown is not null && (RoleOf(shown).Length == 0 || FormCardTags.Count > 0 && FormCardTags[^1] == RoleOf(shown)) && FormCardTags.Count == shown!.Tags.Count(t => AxisMarks.ContainsKey(t) || RoleMarks.ContainsKey(t)),
                        $"駒の札: 軸の印（丸）と役割の印（四角）が並ぶ（{string.Join("・", FormCardTags)}）");
                    Req(shown is not null && FormCardPlus == Map11UnitLines.Plus(shown) && FormCardMinus == Map11UnitLines.Minus(shown)
                        && Map11UnitLines.WidthOf(FormCardPlus) <= Map11UnitLines.MaxWidth && Map11UnitLines.WidthOf(FormCardMinus) <= Map11UnitLines.MaxWidth,
                        $"駒の札: 要約 1 行ずつ（－「{FormCardMinus}」＋「{FormCardPlus}」・{(Map11UnitLines.Has(shown!) ? "ファイルから" : "ファイルに無い → 全文の頭 20 字")}）");
                    Req(!FormCardMore && FormMoreButton is not null && FormCardFull.Length == 0, "駒の札: 全文は畳んである（「くわしく」のボタンがある）");
                    Req(FormCardStats.Contains("HP") && FormCardStats.Contains("攻撃") && FormCardStats.Contains("速さ"), $"駒の札: 数値「{FormCardStats}」");
                    Req((St.Stage.Stars.EnhancePrice > 0) == (FormCardEnhance.Contains("→")), $"駒の札: 強化すると何が変わるか「{FormCardEnhance}」");
                    Req((St.Stage.Stars.EnhancePrice > 0) == (FormEnhanceButton is not null), $"駒の札: 強化のボタン（{FormEnhanceButton?.Text ?? "この盤は強化なし"}）");
                    await Shot("駒の札");
                    // 「くわしく」: 全文が切らずに出る・札の大きさは（ほぼ）変わらない・もう 1 度押すと畳む。
                    if (FormMoreButton is { } moreButton && shown is not null)
                    {
                        Rect2 cardWas = FormCardRect;
                        await Click(moreButton.GetGlobalRect());
                        await Away();
                        Req(FormCardMore && FormCardFull == shown.MinusText + "\n" + shown.PlusText && FormCardPinned, $"駒の札「くわしく」: マイナス（{shown.MinusText.Length} 字）とプラス（{shown.PlusText.Length} 字）を切らずに全文");
                        Req(FormCardRect.Area <= cardWas.Area * 1.12f, $"駒の札「くわしく」: 札の大きさは変わらない（{cardWas.Size.X:F0}x{cardWas.Size.Y:F0} → {FormCardRect.Size.X:F0}x{FormCardRect.Size.Y:F0}）");
                        await Shot("駒の札_くわしく");
                        if (FormMoreButton is { } fold) await Click(fold.GetGlobalRect());
                        await Away();
                        Req(!FormCardMore, "駒の札「くわしく」: もう 1 度押すと畳む");
                    }
                    await Click(_formBoard.SeatRect(0));   // 離す
                    await Away();
                    Req(!Holding && FormCardRect.Size.X == 0, "駒の札: 同じ駒をもう 1 度押すと離れて、札が閉じる");
                    GD.Print($"FORM_SCENE 1 隊（4 枚）を組むのに、引いて離す {presses + 1} 回（1 枚につき 1 回）");
                }

                // =========================== 既定の組み方 ===========================
                await Click(_formDefault.GetGlobalRect());
                int placed = St.Squads.Sum(q => q.Units?.Count ?? 0);
                Req(placed > 0 && St.Bench.Count == 0, $"既定の組み方: 押すと手札が全部配られる（{string.Join("／", St.Squads.Where(q => !St.IsLocked(q.Index)).Select(q => $"{q.Label} {q.Units?.Count ?? 0}"))}）");
                Req(FormShown, "既定の組み方: 押した後も編成の札のまま（隊の矢印がそのまま見える）");
                await Away();
                await Shot("既定の組み方");

                // =========================== 出撃 → 作戦中に拠点で開く ===========================
                await Click(_formGo.GetGlobalRect());
                await Settle();
                Req(!_reform && !FormShown && _hud3d.Visible && _hud3d.CornersShown, "出撃: 札が閉じて作戦の画面（四隅の UI）に戻る");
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
                int times = FormGoldTimes();
                await Settle();
                GD.Print($"FORM_SCENE 1-2 の始め 金 {St.Gold} あと {times} 回　金の札「{_formGoldNum.Text}　{_formGoldUses.Text}」光 {FormGoldGlow}");
                Req(_formGold.Visible && _formGoldNum.Text == $"金 {St.Gold}", $"金の札: 金 {St.Gold} が出ている");
                Req(_formGoldUses.Text == (times > 0 ? $"あと {times} 回" : "") && !_formGoldUses.Text.Contains("強化できる"), $"金の札: 「{_formGoldUses.Text}」（呼ぶ・強化のどちらかができる回数）");
                Req(FormGoldGlow == (St.Gold >= 8 && times > 0), $"金の札: 金が 8 以上で 1 つも使っていなければ光る（金 {St.Gold}・光 {FormGoldGlow}）");
                await Shot("始め_持ち越し");

                // =========================== 「活きる」の印: 呪いが届く先が、呪いを使う駒 ===========================
                // 呪いを隣へ運ぶ駒（特性 HexLeak の持ち主）のいる隊を選ぶ。いなければ検査の仮の駒で 1 隊作る。駒は特性から引く（名前では引かない）。
                int squad = Enumerable.Range(0, St.SquadCap).FirstOrDefault(i => St.CanReform(i) && SeatsOf(i).Values.Any(d => d.Traits.Contains(TraitId.HexLeak)), -1);
                UnitDef leaker = UnitCatalog.All.First(d => d.Traits.Contains(TraitId.HexLeak));
                if (squad < 0)
                {
                    squad = Enumerable.Range(0, St.SquadCap).First(St.CanReform);
                    UnitState l = Fixture(leaker);
                    St.SwapWithBench(squad, 2, St.Bench.IndexOf(l));
                    GD.Print($"FORM_SCENE 活きる 呪いを運ぶ駒が隊にいないので、検査の仮の駒（{leaker.Name}）を {St.Squads[squad].Label} の中央へ置いた");
                }
                Select(squad);
                await Settle();
                var seatsNow = SeatsOf(squad);
                int leakSeat = seatsNow.First(kv => kv.Value.Traits.Contains(TraitId.HexLeak)).Key;
                var live = _formBoard.Flows.Where(f => f.From == leakSeat && f.Cargo == Map11Carry.Cargo.Dull && f.Alive).ToList();
                GD.Print($"FORM_SCENE 活きる {St.Squads[squad].Label}: {string.Join(" ", seatsNow.OrderBy(kv => kv.Key).Select(kv => $"{FormationRules.SeatNames[kv.Key]}={Map11FormHints.ShortName(kv.Value.Name)}"))}　呪いが活きる先: {(live.Count > 0 ? string.Join("・", live.Select(f => seatsNow[f.To].Name)) : "—")}");
                // 呪いを使う駒（特性から）を手札に用意して、呪いを運ぶ駒の隣へ運ぶ。
                UnitDef user = UnitCatalog.All.First(d => Map11Carry.UseOf(d, Map11Carry.Cargo.Dull, squad: false) is not null && d.Traits.Contains(TraitId.Perverse));
                UnitState? userUnit = St.Bench.FirstOrDefault(u => St.Stage.Stars.BaseOf(u.Def).Id == user.Id);
                if (userUnit is null && !St.Squads.Any(q => q.Units is { } us && us.Any(u => St.Stage.Stars.BaseOf(u.Def).Id == user.Id)))
                {
                    userUnit = Fixture(user);
                    GD.Print($"FORM_SCENE 活きる 呪いを使う駒が手札にいないので、検査の仮の駒（{user.Name}）を足した");
                    Refresh();
                    await Settle();
                }
                if (userUnit is not null)
                {
                    // 呪いを運ぶ駒を選ぶと、手札の「それを使う駒」の縁が光る。
                    await Click(_formBoard.SeatRect(leakSeat));
                    await Away();
                    Req(_formHand.LitCount > 0 && FormHandShown(userUnit) >= 0, $"関係のある手札: {seatsNow[leakSeat].Name} を選ぶと、手札の {user.Name} の縁が光る（光った手札 {_formHand.LitCount} 枚・ほかの駒は隠さない ＝ {_formHand.Count} 枚のまま）");
                    await Shot("関係のある手札");
                    await Click(_formBoard.SeatRect(leakSeat));   // 離す
                    await Away();
                    int to = FormationRules.PlayableSlots.Where(x => x != leakSeat && FormationRules.AreAdjacent(leakSeat, x)).OrderBy(x => seatsNow.ContainsKey(x) ? 1 : 0).ThenBy(x => x).First();
                    await Grab(HandCard(userUnit));
                    Req(_formBoard.Placing, $"活きる: {user.Name} を持った（押したまま引く）");
                    await Carry(_formBoard.SeatRect(to));
                    var arrow = _formBoard.Arrows.FirstOrDefault(a => a.From == leakSeat && a.To == to && a.Bold);
                    GD.Print($"FORM_SCENE 活きる {user.Name} を {FormationRules.SeatNames[to]}（{seatsNow[leakSeat].Name} の隣）の上へ: {Arrows()}");
                    Req(arrow.Text is { Length: > 0 } && arrow.Alive, $"活きる: 呪いを運ぶ駒の隣に、呪いを使う駒を運ぶと、矢印「{arrow.Text}」の先に印（上向きの三角）が付く");
                    Req(_formBoard.Flashing(to), "活きる: 使う駒の顔が 1 回光る");
                    Req(FormSayKey == "alive" && FormSayText.Contains(Map11FormHints.ShortName(user.Name)) || _formBoard.Flows.First(f => f.Alive).UsedBy[0] != to, $"活きる: 受けて使う側の駒がひとこと {FormSayText}");
                    await Shot("活きる");
                    await Release(_formBoard.SeatRect(to));
                    await Away();
                    Req(St.UnitAt(squad, to) == userUnit, $"活きる: 置いた（{FormationRules.SeatNames[to]}）");
                    await Hover(_formBoard.SeatRect(to));
                    await Shot("活きる_置いた後");
                    await Away();
                }

                // =========================== 呼ぶカード ===========================
                Req(_formCallBox.Visible && _formOffers.Count == St.Offers.Count && St.Offers.Count > 0, $"呼ぶカード: 候補が並ぶ（{string.Join("・", St.Offers.Select(d => Map11FormHints.ShortName(d.Name)))}・値段 金 {St.RecruitPrice}）");
                Req(Enumerable.Range(0, _formOffers.Count).All(_formOffers.HasArt), "呼ぶカード: どのカードにも立ち絵");
                Req(Enumerable.Range(0, _formOffers.Count).All(i => _formOffers.RoleOfCard(i) == RoleMarkOf(St.Offers[i]).Mark && _formOffers.RoleOfCard(i).Length > 0
                        && _formOffers._GetTooltip(_formOffers.RoleBoxLocal(i).GetCenter()).StartsWith(RoleOf(St.Offers[i]), StringComparison.Ordinal)),
                    $"呼ぶカード: 軸の印（丸）の左に役割の印（四角）・触れると語（{string.Join(" ／ ", Enumerable.Range(0, _formOffers.Count).Select(i => _formOffers._GetTooltip(_formOffers.RoleBoxLocal(i).GetCenter())))}）");
                Req(Enumerable.Range(0, _formHand.Count).All(i => _formHand.RoleOfCard(i).Length > 0 && _formHand._GetTooltip(_formHand.RoleBox(i).GetCenter()).Length > 0),
                    $"手札: 顔に小さな役割の印（{string.Join("", Enumerable.Range(0, _formHand.Count).Select(_formHand.RoleOfCard))}）・触れると語");
                {
                    // 並び替え「役割の順」: 手札が役割の並び（タンク → アタッカー → サポート → ヒーラー → 付与 → 活用）になる。
                    int sortWas = _formSort;
                    _formSort = Array.IndexOf(FormSortNames, "役割の順"); Refresh(); await Frames();
                    var ranks = _formHandMap.Where(i => i < St.Bench.Count).Select(i => RoleRank(St.Bench[i].Def)).ToList();
                    Req(_formSort >= 0 && ranks.SequenceEqual(ranks.OrderBy(x => x)), $"並び替え: 「役割の順」（{string.Join("・", _formHandMap.Where(i => i < St.Bench.Count).Select(i => RoleOf(St.Bench[i].Def)))}）");
                    _formSort = sortWas; Refresh(); await Frames();
                }
                for (int oc = 0; oc < _formOffers.Count; oc++)
                {
                    FormPortrait pa = _formOffers.Art(oc)!;
                    Rect2 face = pa.FaceBox;
                    string plus = Map11UnitLines.Plus(St.Offers[oc]);
                    Req(!pa.Framed || (face.Position.Y >= -1 && face.Position.X >= -1 && face.End.X <= pa.Size.X + 1 && face.GetCenter().Y <= pa.Size.Y * 0.5f && (!pa.HeadMode || face.Size.X >= pa.Size.X * 0.45f)),
                        $"呼ぶカード: {St.Offers[oc].Name} は{(pa.HeadMode ? "頭の幅がカードの 45% 以上" : "体ぜんぶ（人の形でない）")}（頭 {face.Size.X:F0}px ／ カードの絵 {pa.Size.X:F0}x{pa.Size.Y:F0}・真ん中は上から {face.GetCenter().Y / Math.Max(1, pa.Size.Y) * 100:F0}%）");
                    Req(plus.Length == 0 || _formOffers.PlusFits(oc), $"呼ぶカード: 名前の下に要約のプラス「{string.Join("｜", _formOffers.PlusRows(oc))}」（切れていない）");
                }
                Req(St.Offers.Any(d => AxisMarkOf(d).Mark.Length > 0), $"呼ぶカード: 軸の印（{string.Join("", St.Offers.Select(d => AxisMarkOf(d).Mark))}）");
                if (St.Offers.Count > 0)
                {
                    await Hover(_formOffers.CardRect(0));
                    Req(FormCardUnit is not null && FormCardRect.Size.X > 0 && !FormCardPinned, $"呼ぶカード: 触れると駒の札が一時表示（{FormCardUnit?.Name}・「{_formOfferNote.Text}」）");
                    await Shot("呼ぶカード");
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
                        await Away();
                        Req(FormEnhanceButton is { Disabled: false } || St.EnhanceBlock(fresh) is not null, $"強化: 駒の札に「{FormEnhanceButton?.Text}」と「{FormCardEnhance}」（{St.EnhanceBlock(fresh) ?? "押せる"}）");
                        if (FormEnhanceButton is { Disabled: false } en)
                        {
                            int g0 = St.Gold, cost = St.EnhancePrice;
                            string beforeStar = St.StarText(fresh.Def);
                            await Click(en.GetGlobalRect());
                            await Away();
                            Req(Holding && FormCardPinned && FormCardUnit?.Id == fresh.Def.Id, "強化: 押しても選んだ状態はそのまま（続けて強化できる）");
                            Req(St.Gold == g0 - cost, $"強化: 押すと金が {cost} 減り、☆が進む（{beforeStar} → {(St.Bench.Count > 0 ? St.StarText(St.Bench[^1].Def) : "?")}）");
                            await Shot("強化");
                        }
                        ClearHold(); Refresh();
                    }
                    // 金が足りないカードは暗い。
                    await Settle();
                    Req(Enumerable.Range(0, _formOffers.Count).All(i => _formOffers.IsDark(i) == !St.CanRecruit(i)), $"呼ぶカード: 金が足りないカードは暗く（金 {St.Gold}・暗い {Enumerable.Range(0, _formOffers.Count).Count(_formOffers.IsDark)} 枚）");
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
                    }
                    await Click(_formTabRelic.GetGlobalRect());
                }

                // =========================== 作戦中の中間拠点 ===========================
                bool opened = FormOpenInField();
                await Settle();
                Req(opened && FormShown, $"作戦中の中間拠点: {PlaceName(St.Squads[_selected].Pos)} で札が開く（作戦ターン {Map11Session.ShownTurn}）");
                Req(!Map11Clock.Running, "作戦中の中間拠点: 時計は止まっている");
                Req(!_formationScreen.Visible && !CoverShown, "作戦中の中間拠点: 盤はそのまま見える（暗幕・盤を隠す窓なし）");
                Req(_formSquadList.Lines.Any(l => l.Dim) || St.Squads.Take(St.SquadCap).All(q => St.CanReform(q.Index)), "作戦中の中間拠点: 道の上の隊は、隊の一覧で「道の上」と出る");
                await Shot("作戦中の中間拠点");
            }
            else
            {
                // =========================== 手札が多い（25 枚）・並び替え ===========================
                await Shot("始め_持ち越し");
                var own = St.Bench.Concat(St.Squads.SelectMany(q => q.Units ?? new List<UnitState>())).Select(u => St.Stage.Stars.On ? St.Stage.Stars.BaseOf(u.Def).Id : u.Def.Id).ToHashSet();
                int added = 0;
                foreach (UnitDef d in UnitCatalog.All)
                {
                    if (St.Bench.Count >= 25) break;
                    if (!own.Add(d.Id)) continue;
                    Fixture(d);
                    added++;
                }
                Refresh();
                await Settle();
                GD.Print($"FORM_SCENE 手札が多い 検査の仮の駒を {added} 枚足して手札 {St.Bench.Count} 枚");
                Req(_formHand.Count >= 25 && _formHand.Fits, $"手札が多い: {_formHand.Count} 枚が札の中に収まる（顔 {_formHand.FaceSize:F0}px）");
                await Shot("手札25枚");
                UnitState lastUnit = St.Bench[^1];
                await Click(_formSortButton.GetGlobalRect());
                await Click(_formSortButton.GetGlobalRect());
                Req(_formSortButton.Text.Contains("名前") && _formHand.Count == St.Bench.Count && FormHandShown(lastUnit) >= 0, $"並び替え: 「{_formSortButton.Text}」——並びが替わるだけで、枚数は同じ（絞り込みではない）");
                await Click(HandCard(lastUnit));
                await Away();
                Req(Holding && FormCardUnit?.Id == lastUnit.Def.Id, $"並び替え: 並び替えた後も、押した駒が持ち上がる（{lastUnit.Def.Name}）");
                // 矢印が多い隊（8 本以上）: 触れた駒の線だけ濃く・ほかは薄く。
                ClearHold(); Refresh();
                int busy = Enumerable.Range(0, St.SquadCap).OrderByDescending(i => Map11Carry.Flows(SeatsOf(i)).Count).First();
                Select(busy);
                await Settle();
                int total = _formBoard.Flows.Count;
                int hot = SeatsOf(busy).Keys.OrderByDescending(x => Map11FormHints.Touching(_formBoard.Flows, x).Count).First();
                await Shot("矢印が多い隊");
                await Hover(_formBoard.SeatRect(hot));
                GD.Print($"FORM_SCENE 矢印が多い隊 {St.Squads[busy].Label}: 線 {total} 本 → 描く矢印 {_formBoard.Arrows.Count} 本（同じ向き・同じ種類はまとめる）・{FormationRules.SeatNames[hot]} に触れて濃い {_formBoard.Arrows.Count(a => a.Bold)} 本: {Arrows()}");
                Req(_formBoard.Arrows.Count <= total && _formBoard.Arrows.Where(a => a.Bold).All(a => a.From == hot || a.To == hot), $"矢印が多い隊: 触れた駒の線だけ濃くなる（線 {total} 本）");
                await Shot("矢印が多い隊_駒に触れた");
                await Away();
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
        async Task Drag(Rect2 fromRect, Rect2 toRect)
        {
            Vector2 a = At(fromRect), b = At(toRect);
            Input.ParseInputEvent(new InputEventMouseMotion { Position = a, GlobalPosition = a });
            await Frames(2);
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, Position = a, GlobalPosition = a });
            await Frames(2);
            for (int i = 1; i <= 6; i++)
            {
                Vector2 p = a.Lerp(b, i / 6f);
                Input.ParseInputEvent(new InputEventMouseMotion { Position = p, GlobalPosition = p, ButtonMask = MouseButtonMask.Left, Relative = (b - a) / 6f });
                await Frames(2);
            }
            Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, Position = b, GlobalPosition = b });
            await Frames(3);
        }
        Rect2 HandEnd() { Rect2 h = _formHand.GetGlobalRect(); return new Rect2(h.End - new Vector2(30, 30), new Vector2(10, 10)); }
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
                if (tray) await Drag(_formHand.CardRect(0), _formBoard.SeatRect(0)); else { OnBenchPressed(0); OnSquadSlot(0); }
                Note("置く（頭の 1 枚を前1 へ）");
            }
            // ---- 外す: いちばん後ろの席の駒を手札へ ----
            // ---- 押す → 押す: 札では何も動かない（第484期 追記 4）。2D の口では何もしない——だから 2 通しの署名が同じなら「動いていない」 ----
            {
                var seatsNow = SeatsOf(0).Keys.OrderBy(x => x).ToList();
                if (tray)
                {
                    if (seatsNow.Count >= 2) { await Click(_formBoard.SeatRect(seatsNow[0])); await Click(_formBoard.SeatRect(seatsNow[1])); }
                    if (seatsNow.Count >= 1) { await Click(_formBoard.SeatRect(seatsNow[0])); await Click(HandEnd()); }
                    if (St.Bench.Count > 0 && FormationRules.PlayableSlots.Any(x => St.UnitAt(0, x) is null))
                    { await Click(_formHand.CardRect(0)); await Click(_formBoard.SeatRect(FormationRules.PlayableSlots.First(x => St.UnitAt(0, x) is null))); }
                    ClearHold(); Refresh(); await Frames();
                }
                Note("押す → 押す（席 → 席・席 → 手札・手札 → 席: 何も動かない）");
            }
            int off = SeatsOf(0).Keys.Max();
            if (tray) await Drag(_formBoard.SeatRect(off), HandEnd());
            else { OnSquadSlot(off); OnBenchPressed(St.Bench.Count); }
            Note($"外す（{FormationRules.SeatNames[off]}）");
            // ---- 置く: 手札の最後の駒を、空いている席のうち番号の若い席へ ----
            int empty = FormationRules.PlayableSlots.First(x => St.UnitAt(0, x) is null);
            int last = St.Bench.Count - 1;
            if (tray) await Drag(_formHand.CardRect(last), _formBoard.SeatRect(empty)); else { OnBenchPressed(last); OnSquadSlot(empty); }
            Note($"置く（手札の最後 → {FormationRules.SeatNames[empty]}）");
            // ---- 入れ替える: 駒のいる席のうち番号の若い 2 つ ----
            var two = SeatsOf(0).Keys.OrderBy(x => x).Take(2).ToList();
            if (two.Count == 2)
            {
                if (tray) await Drag(_formBoard.SeatRect(two[0]), _formBoard.SeatRect(two[1])); else { OnSquadSlot(two[0]); OnSquadSlot(two[1]); }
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
    // 関係の門（頭なし・`--form-relation-smoke`・第483期の `--form-hint-smoke` を矢印に合わせて作り直した）
    //   (a) 駒の持つ特性はどれも「線を出す ／ 運ばれたものを使う ／ 列で変わる ／ 席に関係しない」のどれかに分けてある
    //   (b) 関係の表（`Map11Relations`）の線を出す札と、運ぶものの表（`Map11Carry.Lines`）の鍵が同じ・語は全角 6 字以内・「使う特性」に持ち主がいる
    //   (c) 全部の駒 × 60 通りの並びで、画面の矢印（置く前に見せるもの）が、本当に置いた後の台の読み方（会戦の台と同じ式）と食い違わない
    // =================================================================================

    private async Task FormRelationSmoke()
    {
        var fails = new List<string>();
        int checkedCount = 0, arrows = 0, alive = 0, wrong = 0, lineups = 0;
        var words = new SortedDictionary<string, int>(StringComparer.Ordinal);
        var kinds = new SortedDictionary<string, int>(StringComparer.Ordinal);
        try
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            // ---- (a) 特性の 4 分け ----
            var held = UnitCatalog.All.SelectMany(d => d.Traits).Distinct().ToList();
            var none = Map11Carry.Unclassified(UnitCatalog.All);
            var byClass = new SortedDictionary<string, int>(StringComparer.Ordinal);
            foreach (TraitId t in held)
                foreach (string c in Map11Carry.ClassesOf(t)) byClass[c] = byClass.GetValueOrDefault(c) + 1;
            GD.Print($"FORM_RELATION (a) 駒 {UnitCatalog.All.Count()} 体の持つ特性 {held.Count} 種: {string.Join("・", byClass.Select(kv => $"{kv.Key} {kv.Value}"))}（重なりあり）・分けていない {none.Count}");
            foreach (var (t, who) in none) { GD.Print($"FORM_RELATION_FAIL 分けていない特性 {t}（持ち主: {who}）——`Map11Carry` の 線 ／ 使う ／ 列 ／ 席に関係しない のどれかに足す"); fails.Add($"分けていない特性 {t}"); }
            // ---- (b) 表どうしの突き合わせ ----
            var ruleKeys = Map11Relations.Table.Select(x => x.Id).ToHashSet();
            foreach (TraitId t in ruleKeys.Where(t => !Map11Carry.Lines.ContainsKey(t))) fails.Add($"線を出す札 {t} に、運ぶものが書いていない");
            foreach (TraitId t in Map11Carry.Lines.Keys.Where(t => !ruleKeys.Contains(t))) fails.Add($"運ぶものの表の {t} は、関係の表に線が無い");
            foreach (var (t, line) in Map11Carry.Lines) if (line.Word.Length is 0 or > 6) fails.Add($"矢印の語「{line.Word}」（{t}）が全角 6 字を超える");
            foreach (var (cargo, list) in Map11Carry.Users)
                foreach (Map11Carry.Use u in list)
                {
                    var who = UnitCatalog.All.Where(d => d.Traits.Contains(u.Trait)).Select(d => d.Name).ToList();
                    GD.Print($"FORM_RELATION_USE {Map11Carry.CargoLabel(cargo)}\t{u.Trait}\t{(u.Squad ? "隊にいれば" : "受けた本人")}\t{string.Join("・", who)}\t{u.Why}");
                    if (who.Count == 0) fails.Add($"「使う特性」{u.Trait}（{Map11Carry.CargoLabel(cargo)}）の持ち主が 1 体もいない");
                }
            foreach (var (t, line) in Map11Carry.Lines.OrderBy(kv => kv.Value.Cargo).ThenBy(kv => kv.Key.ToString(), StringComparer.Ordinal))
                GD.Print($"FORM_RELATION_LINE {Map11Carry.CargoLabel(line.Cargo)}\t{Map11Carry.KindLabel(line.Kind)}\t{line.Word}\t{t}\t{string.Join("・", UnitCatalog.All.Where(d => d.Traits.Contains(t)).Select(d => d.Name))}");
            foreach (var (t, row) in Map11Carry.Rows)
                GD.Print($"FORM_RELATION_ROW {row.Row}\t{row.Word}\t{t}\t{string.Join("・", UnitCatalog.All.Where(d => d.Traits.Contains(t)).Select(d => d.Name))}\t{row.Why}");
            // 指示書の例: 呪いを隣へ運ぶ駒の隣に、呪いを力にする駒 → 「活きる」。駒は特性から引く。
            UnitDef leak = UnitCatalog.All.First(d => d.Traits.Contains(TraitId.HexLeak));
            foreach (UnitDef user in UnitCatalog.All.Where(d => Map11Carry.UseOf(d, Map11Carry.Cargo.Dull, squad: false) is not null))
            {
                var f = Map11Carry.Flows(new Dictionary<int, UnitDef> { [2] = leak, [0] = user }).FirstOrDefault(x => x.From == 2 && x.To == 0 && x.Trait == TraitId.HexLeak);
                GD.Print($"FORM_RELATION 例 {leak.Name}（中央）の隣に {user.Name}（前1）: {(f is null ? "線なし" : $"「{f.Word}」{Map11Carry.KindLabel(f.Kind)}・活きる {f.Alive}")}");
                if (f is not { Alive: true }) fails.Add($"{leak.Name} の隣の {user.Name} に「活きる」の印が付かない");
            }

            // ---- (c) 画面の矢印 ＝ 本当に置いた後の台の線 ----
            FormCloseCovers();
            _reform = true; _selected = 0;
            foreach (Map11State.Squad q in St.Squads)
                if (St.CanReform(q.Index) && q.Units is { } us)
                    foreach (UnitState u in us.ToList()) St.SwapWithBench(q.Index, u.Slot, -1);
            var have = St.Bench.Select(u => u.Def.Id).ToHashSet();
            foreach (UnitDef d in UnitCatalog.All)
                if (have.Add(d.Id)) St.Bench.Add(BattleEngine.Materialize(Formation.Build(front1: d), BattleContext.PlayerTeam)[0]);
            // 会戦の台と同じ読み方: 隊の生きている駒を席で引いて線を引く（`FillClash` と同じ式）。運ぶものと「活きる」は `Map11Carry` が足す。
            Dictionary<int, UnitDef> StandSeats() => St.PeekSquad(0).Where(u => u.IsAlive).GroupBy(u => u.Slot).ToDictionary(grp => grp.Key, grp => grp.First().Def);
            void Compare(List<Map11Carry.Flow> shown, string what)
            {
                var seats = StandSeats();
                var drawn = Map11Carry.Flows(seats);
                var clash = Map11Relations.Of(seats);
                checkedCount++;
                arrows += shown.Count;
                alive += shown.Count(f => f.Alive);
                foreach (Map11Carry.Flow f in shown) { words[f.Word] = words.GetValueOrDefault(f.Word) + 1; string k = Map11Carry.KindLabel(f.Kind); kinds[k] = kinds.GetValueOrDefault(k) + 1; }
                bool same = shown.Select(Map11FormHints.Key).OrderBy(k => k, StringComparer.Ordinal).SequenceEqual(drawn.Select(Map11FormHints.Key).OrderBy(k => k, StringComparer.Ordinal))
                    // 会戦の台の線（色つきの線）と、矢印の（出どころ・届く先・札）が 1 本ずつ対応する。
                    && shown.Select(f => $"{f.From}>{f.To}:{f.Trait}").OrderBy(k => k, StringComparer.Ordinal).SequenceEqual(clash.Select(l => $"{l.From}>{l.To}:{l.Trait}").OrderBy(k => k, StringComparer.Ordinal));
                if (same) return;
                wrong++;
                if (wrong <= 12) GD.Print($"FORM_RELATION_FAIL {what}: 画面 [{string.Join(" ", shown.Select(Map11FormHints.Key))}] ≠ 台 [{string.Join(" ", drawn.Select(Map11FormHints.Key))}]");
            }
            var rng = new Random(484);
            int[] seatsAll = FormationRules.PlayableSlots.ToArray();
            var seen = new HashSet<string>();
            for (int round = 0; round < 60; round++)
            {
                foreach (UnitState u in St.PeekSquad(0).ToList()) St.SwapWithBench(0, u.Slot, -1);
                int n = round % 5;
                foreach (int seat in seatsAll.OrderBy(_ => rng.Next()).Take(n)) St.SwapWithBench(0, seat, rng.Next(St.Bench.Count));
                lineups++;
                var before = SeatsOf(0);
                // (1) 手札の駒を各席へ——全部の駒が 60 通りのどこかで必ず持たれるよう、並びごとに 14 体ずつ順に回す。
                var bench = St.Bench.OrderBy(u => u.Def.Id, StringComparer.Ordinal).ToList();
                foreach (UnitState heldUnit in Enumerable.Range(0, 14).Select(k => bench[(round * 14 + k) % bench.Count]).Distinct().ToList())
                    foreach (int to in seatsAll)
                    {
                        seen.Add(heldUnit.Def.Id);
                        var shown = Map11FormHints.Preview(before, heldUnit.Def, to, -1);
                        int index = St.Bench.IndexOf(heldUnit);
                        bool occupied = St.UnitAt(0, to) is not null;
                        if (!St.SwapWithBench(0, to, index)) { wrong++; continue; }
                        Compare(shown, $"手札の {heldUnit.Def.Name} → {FormationRules.SeatNames[to]}（並び {string.Join("・", before.OrderBy(kv => kv.Key).Select(kv => $"{FormationRules.SeatNames[kv.Key]}={kv.Value.Name}"))}）");
                        St.SwapWithBench(0, to, occupied ? index : -1);
                    }
                // (2) 席の駒をほかの席へ（入れ替え）。
                foreach (int from in before.Keys.ToList())
                    foreach (int to in seatsAll)
                    {
                        if (to == from) continue;
                        var shown = Map11FormHints.Preview(before, before[from], to, from);
                        if (!St.SwapSeats(0, from, 0, to)) { wrong++; continue; }
                        Compare(shown, $"{FormationRules.SeatNames[from]} の {before[from].Name} → {FormationRules.SeatNames[to]}");
                        St.SwapSeats(0, from, 0, to);
                    }
            }
            // ---- (d) 要約の文（`story/unit_lines.txt`・第484期 追記 1）: 読める・知らない id が無い・1 行は全角 24 字まで・無い駒は全文の頭 20 字 ----
            {
                string path = "res://" + Map11UnitLines.File;
                var errs = new List<string>();
                var read = Godot.FileAccess.FileExists(path) ? Map11UnitLines.Parse(Godot.FileAccess.GetFileAsString(path), errs) : null;
                if (read is null) fails.Add($"(d) 要約のファイルが無い（{path}）");
                foreach (string e in errs) fails.Add("(d) " + e);
                var chapter = Map11UnitLines.ChapterUnits();
                GD.Print($"FORM_RELATION (d) 要約のファイル {read?.Count ?? 0} 体（1 章で使う {chapter.Count} 体のうち {chapter.Count(u => read is not null && read.ContainsKey(u.Def.Id))} 体）・読めない行 {errs.Count}");
                // 読み口そのもの: 書いた駒は書いた文・片方だけ書いた駒は残りが全文の頭・書いていない駒は両方とも全文の頭・長い行と知らない id は落ちる。
                UnitDef a = chapter[0].Def, b = chapter[1].Def, c = chapter[2].Def;
                var probeErrs = new List<string>();
                var probe = Map11UnitLines.Parse($"// 試し\n{a.Id}｜遅い｜硬い\n\n{b.Id}｜｜隣を守る\nnobody｜あ｜い\n{c.Id}｜{new string('あ', Map11UnitLines.MaxWidth + 1)}｜い\n{a.Id}｜二度目｜二度目\n形が違う行", probeErrs);
                bool readOk = Map11UnitLines.Pick(a, true, probe) == "遅い" && Map11UnitLines.Pick(a, false, probe) == "硬い"
                    && Map11UnitLines.Pick(b, true, probe) == Map11FormHints.Short20(b.MinusText) && Map11UnitLines.Pick(b, false, probe) == "隣を守る"
                    && probeErrs.Count == 4;
                UnitDef free = chapter.Select(u => u.Def).First(d => d.Id != a.Id && d.Id != b.Id && d.Id != c.Id);
                readOk &= Map11UnitLines.Pick(free, false, probe) == Map11FormHints.Short20(free.PlusText);
                GD.Print($"FORM_RELATION (d) 読み口の試し: {(readOk ? "○" : "×")}（落とした行 {probeErrs.Count}: {string.Join(" ／ ", probeErrs)}）");
                if (!readOk) fails.Add("(d) 要約の読み口の試しが合わない");
                foreach ((UnitDef d, _) in chapter)
                    foreach (string line in new[] { Map11UnitLines.Minus(d), Map11UnitLines.Plus(d) })
                        if (Map11UnitLines.WidthOf(line) > Map11UnitLines.MaxWidth) fails.Add($"(d) {d.Name} の 1 行が全角 {Map11UnitLines.MaxWidth} 字を超える: {line}");
            }
            var missed = UnitCatalog.All.Where(d => !seen.Contains(d.Id)).Select(d => d.Name).ToList();
            if (missed.Count > 0) fails.Add($"(c) 1 度も持たれなかった駒: {string.Join("・", missed)}");
            if (wrong > 0) fails.Add($"(c) 画面の矢印と台の線の食い違い {wrong}");
        }
        catch (Exception e) { fails.Add("例外: " + e.Message); GD.PrintErr("FORM_RELATION_SMOKE 例外 " + e); }
        GD.Print($"FORM_RELATION (c) 矢印の種類 {string.Join(" ", kinds.Select(kv => $"{kv.Key} {kv.Value}"))}　語 {string.Join(" ", words.Select(kv => $"{kv.Key} {kv.Value}"))}");
        foreach (string f in fails) GD.Print("FORM_RELATION_FAIL " + f);
        bool ok = fails.Count == 0 && checkedCount > 2000 && arrows > 1000;
        GD.Print($"FORM_RELATION_SMOKE_COMPLETE units={UnitCatalog.All.Count()} lineups={lineups} checked={checkedCount} arrows={arrows} alive={alive} wrong={wrong} ok={ok} failed={fails.Count}");
        GetTree().Quit(ok ? 0 : 1);
    }
}
