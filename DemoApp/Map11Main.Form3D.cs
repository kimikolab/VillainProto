using BattleCore;
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// =====================================================================================
// 編成の札（第483期・指示書 design/PHASE483_FORMATION_SCREEN_SPEC.md・3D の層だけ）。
//
// 盤を隠さない。編成・呼ぶ・強化・レリックを、画面の下 1／3 の札 1 枚で行う（会戦の台と同じ場所・同じ並び——味方は左・前列が右側）。
//
//   左から   隊の切り替え ｜ 隊の 5 席の台（ひとこと・関係の線）｜ 手札（顔の丸と名前）｜ 金の札・呼ぶ ／ レリック・既定の組み方・出撃
//   右上     駒の札（駒を押す ／ 触れると開く: 立ち絵・名前・マイナス 1 行・プラス 1 行・☆・強化 ほか・詳しい文は折りたたみ）
//   盤の上   いま組んでいる隊の足元に青い輪
//
// 持ち上げ方は「押して選ぶ → 席を押す」。押したまま席まで引いて離しても同じ（押した所で選び、離した所で置く）。
// 駒を持っているあいだ、置ける席が 得 ＝ 緑 ／ 損 ＝ 赤 ／ 両方 ＝ 金 に光る（`Map11FormHints`——置いた後に台に出る線と同じ口に聞く）。
//
// **画面は判定を 1 つも持たない。** 置く・外す・入れ替える・呼ぶ・強化・レリックは、今の 2D の編成画面と同じ口
// （`OnSquadSlot` ／ `OnBenchPressed` ／ `PressEnhance` ／ `Map11State` の `Recruit` ほか）を呼ぶだけ。
// 今の 2D の編成画面は残す（F2 で 2D に戻したとき・門と器具・`--form-old`）。
// =====================================================================================
public partial class Map11Main
{
    /// <summary>3D のとき、新しい編成の札を既定で使うか（`--form3d` で入れる・`--form-old` で今の画面）。</summary>
    internal const bool Form3DDefault = true;
    private static bool _form3dFlag = ReadForm3DFlag();
    private static bool ReadForm3DFlag()
    {
        string[] a = OS.GetCmdlineUserArgs();
        return !a.Contains("--form-old") && (a.Contains("--form3d") || Form3DDefault);
    }
    /// <summary>新しい編成の札を使うか（3D のときだけ）。</summary>
    internal static bool Form3DOn => Map3DMode.Active && _form3dFlag;

    private Control? _form;
    private PanelContainer _formPanel = null!, _formCard = null!, _formGold = null!;
    private FormBoard _formBoard = null!;
    private FormFaces _formHand = null!, _formOffers = null!;
    private FormPortrait _formArt = null!;
    private UnitFaceIcon _formGhost = null!;
    private Label _formSay = null!, _formToast = null!, _formHandTitle = null!, _formGoldNum = null!, _formGoldUses = null!, _formOfferNote = null!;
    private VBoxContainer _formSquads = null!, _formRelics = null!, _formCardBody = null!, _formCallBox = null!;
    private ScrollContainer _formRelicBox = null!;
    private Button _formTabCall = null!, _formTabRelic = null!, _formDefault = null!, _formGo = null!, _formReroll = null!;
    private readonly List<Button> _formSquadButtons = new();
    private int _formTab, _formFallen = -1, _formGoldLast, _formFrames;
    private bool _formMore, _formSpent, _formWasShown, _formPressed, _formDragLive, _formReleaseOnUp;
    private Vector2 _formPressAt, _formMouseAt;
    private UnitDef? _formPeek;
    private string _formPeekNote = "", _formSayKey = "";
    private MeshInstance3D? _ringForm;
    private Vector3 _formCamShift;

    /// <summary>編成の札が出ているか（検査・遊ぶ口が読む）。</summary>
    internal bool FormShown => _form is { Visible: true };
    /// <summary>札の四角（画面の座標）。</summary>
    internal Rect2 FormRect => Scaled(_formPanel.GetGlobalRect());
    /// <summary>駒の札の四角（画面の座標・出ていなければ空）。</summary>
    internal Rect2 FormCardRect => _formCard.Visible ? Scaled(_formCard.GetGlobalRect()) : default;
    internal bool FormGoldGlow { get; private set; }
    internal string FormSayText => _formSay.Visible ? _formSay.Text : "";
    internal string FormSayKey => _formSayKey;
    private Rect2 Scaled(Rect2 r) => new(r.Position * _uiScale, r.Size * _uiScale);

    private static readonly Dictionary<string, (string Mark, string Color)> AxisMarks = new(StringComparer.Ordinal)
    {
        ["燃焼"] = ("燃", "#ff9a55"), ["毒"] = ("毒", "#ce83ff"), ["感電"] = ("電", "#ffe27a"), ["呪い"] = ("呪", "#bf91f3"), ["移動"] = ("移", "#8fd3ff"),
        ["標"] = ("標", "#ff766b"), ["生贄"] = ("贄", "#c9c9c9"), ["破片"] = ("片", "#9fe0d0"), ["自傷"] = ("傷", "#ef6f91"), ["手番"] = ("番", "#f1c96b"),
    };

    /// <summary>軸の印（駒のタグの最初の軸・無ければ空）。</summary>
    private static (string Mark, Color Color) AxisMarkOf(UnitDef d)
    {
        foreach (string tag in d.Tags)
            if (AxisMarks.TryGetValue(tag, out var m)) return (m.Mark, Color.FromHtml(m.Color));
        return ("", Colors.White);
    }

    // =================================================================================
    // 組み立て
    // =================================================================================

    private void BuildForm3D(Control root)
    {
        if (!Map3DMode.Active) return;
        _form = new Control { MouseFilter = Control.MouseFilterEnum.Ignore, Visible = false };
        _form.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(_form);

        _formPanel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop };
        _formPanel.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = new Color(0.035f, 0.045f, 0.06f, 0.94f), BorderColor = Color.FromHtml("#4c5a66"), BorderWidthTop = 3,
            ContentMarginLeft = 16, ContentMarginRight = 16, ContentMarginTop = 8, ContentMarginBottom = 10,
        });
        _formPanel.AnchorLeft = 0; _formPanel.AnchorRight = 1; _formPanel.AnchorTop = 2f / 3f; _formPanel.AnchorBottom = 1;
        _formPanel.OffsetLeft = _formPanel.OffsetRight = _formPanel.OffsetTop = _formPanel.OffsetBottom = 0;
        _form.AddChild(_formPanel);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 14);
        _formPanel.AddChild(row);

        // ---- 隊の切り替え ----
        _formSquads = new VBoxContainer { CustomMinimumSize = new Vector2(112, 0), Alignment = BoxContainer.AlignmentMode.Center };
        _formSquads.AddThemeConstantOverride("separation", 6);
        row.AddChild(_formSquads);

        // ---- 隊の台（ひとこと・5 席） ----
        var left = new VBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        left.AddThemeConstantOverride("separation", 4);
        row.AddChild(left);
        _formSay = UiKit.Text("", 15, Colors.White);
        _formSay.AddThemeStyleboxOverride("normal", Map3DHud.Box(new Color(0.09f, 0.12f, 0.16f, 0.96f), PlayerColor.Darkened(0.1f), 2, 10, 5));
        _formSay.SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin;
        _formSay.ClipText = false;
        left.AddChild(_formSay);
        _formBoard = new FormBoard(PlayerColor);
        left.AddChild(_formBoard);
        _formBoard.GuiInput += e => FormInput(e, board: true);
        _formBoard.MouseExited += () => FormPeek(null, "");

        // ---- 手札 ----
        var mid = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        mid.AddThemeConstantOverride("separation", 2);
        row.AddChild(mid);
        var head = new HBoxContainer();
        head.AddThemeConstantOverride("separation", 12);
        mid.AddChild(head);
        _formHandTitle = UiKit.Text("手札", 15, UiKit.Muted);
        head.AddChild(_formHandTitle);
        _formToast = UiKit.Text("", 15, GoldColor);
        _formToast.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _formToast.ClipText = true;
        head.AddChild(_formToast);
        _formHand = new FormFaces { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ExpandFill, MouseDefaultCursorShape = Control.CursorShape.PointingHand };
        mid.AddChild(_formHand);
        _formHand.GuiInput += e => FormInput(e, board: false);
        _formHand.MouseExited += () => FormPeek(null, "");

        // ---- 金の札・呼ぶ ／ レリック・既定の組み方・出撃 ----
        var right = new VBoxContainer { CustomMinimumSize = new Vector2(404, 0) };
        right.AddThemeConstantOverride("separation", 5);
        row.AddChild(right);
        _formGold = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        _formGold.AddThemeStyleboxOverride("panel", Map3DHud.Box(new Color(0.10f, 0.085f, 0.03f, 0.96f), Color.FromHtml("#f1c96b"), 2, 10, 6));
        right.AddChild(_formGold);
        var goldRow = new HBoxContainer();
        goldRow.AddThemeConstantOverride("separation", 10);
        _formGold.AddChild(goldRow);
        _formGoldNum = UiKit.Text("金 0", 24, Color.FromHtml("#ffd874"));
        goldRow.AddChild(_formGoldNum);
        _formGoldUses = UiKit.Text("", 15, UiKit.Ink);
        _formGoldUses.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _formGoldUses.VerticalAlignment = VerticalAlignment.Center;
        _formGoldUses.SizeFlagsVertical = Control.SizeFlags.Fill;
        goldRow.AddChild(_formGoldUses);

        var tabs = new HBoxContainer();
        tabs.AddThemeConstantOverride("separation", 6);
        right.AddChild(tabs);
        Button Tab(string text, int index)
        {
            Button b = UiKit.ActionButton(text, UiKit.Muted);
            b.CustomMinimumSize = new Vector2(0, 30);
            b.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            b.Pressed += () => { _formTab = index; Refresh(); };
            tabs.AddChild(b);
            return b;
        }
        _formTabCall = Tab("呼ぶ", 0);
        _formTabRelic = Tab("レリック", 1);

        _formCallBox = new VBoxContainer { SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        _formCallBox.AddThemeConstantOverride("separation", 2);
        right.AddChild(_formCallBox);
        _formOffers = new FormFaces { SizeFlagsVertical = Control.SizeFlags.ExpandFill, MaxFace = 52, MouseDefaultCursorShape = Control.CursorShape.PointingHand };
        _formCallBox.AddChild(_formOffers);
        _formOffers.GuiInput += FormOfferInput;
        _formOffers.MouseExited += () => FormPeek(null, "");
        var callFoot = new HBoxContainer();
        callFoot.AddThemeConstantOverride("separation", 8);
        _formCallBox.AddChild(callFoot);
        _formOfferNote = UiKit.Text("", 13, UiKit.Muted);
        _formOfferNote.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _formOfferNote.ClipText = true;
        callFoot.AddChild(_formOfferNote);
        _formReroll = UiKit.ActionButton("引き直す", UiKit.Muted);
        _formReroll.CustomMinimumSize = new Vector2(0, 26);
        _formReroll.AddThemeFontSizeOverride("font_size", 13);
        _formReroll.Pressed += () =>
        {
            int cost = St.Stage.Gold.Reroll;
            if (!St.Reroll()) return;
            ShowToast($"候補を引き直した（金 −{cost}）", GoldColor, 2.5f);
            Refresh();
        };
        callFoot.AddChild(_formReroll);

        _formRelics = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _formRelics.AddThemeConstantOverride("separation", 4);
        _formRelicBox = new ScrollContainer { SizeFlagsVertical = Control.SizeFlags.ExpandFill, HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        _formRelicBox.AddChild(_formRelics);
        right.AddChild(_formRelicBox);

        var foot = new HBoxContainer();
        foot.AddThemeConstantOverride("separation", 8);
        right.AddChild(foot);
        _formDefault = UiKit.ActionButton("既定の組み方", UiKit.Muted);
        _formDefault.CustomMinimumSize = new Vector2(150, 44);
        _formDefault.Pressed += UseDefaultSquads;
        foot.AddChild(_formDefault);
        _formGo = UiKit.ActionButton("出撃", GoldColor);
        _formGo.CustomMinimumSize = new Vector2(0, 44);
        _formGo.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _formGo.AddThemeFontSizeOverride("font_size", 20);
        _formGo.Pressed += ToggleReform;
        foot.AddChild(_formGo);

        // ---- 駒の札（札の右上・中身の高さだけ上へ伸びる） ----
        _formCard = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop, Visible = false };
        _formCard.AddThemeStyleboxOverride("panel", Map3DHud.Box(new Color(0.045f, 0.055f, 0.075f, 0.95f), Color.FromHtml("#4c5a66"), 2, 12, 10));
        _formCard.AnchorLeft = _formCard.AnchorRight = 1; _formCard.AnchorTop = _formCard.AnchorBottom = 2f / 3f;
        _formCard.OffsetLeft = -344; _formCard.OffsetRight = -14; _formCard.OffsetTop = _formCard.OffsetBottom = -10;
        _formCard.GrowVertical = Control.GrowDirection.Begin;
        _form.AddChild(_formCard);
        var cardCol = new VBoxContainer();
        cardCol.AddThemeConstantOverride("separation", 6);
        _formCard.AddChild(cardCol);
        _formArt = new FormPortrait { CustomMinimumSize = new Vector2(306, 214) };
        cardCol.AddChild(_formArt);
        _formCardBody = new VBoxContainer();
        _formCardBody.AddThemeConstantOverride("separation", 5);
        cardCol.AddChild(_formCardBody);

        _formGhost = new UnitFaceIcon { CustomMinimumSize = new Vector2(56, 56), Size = new Vector2(56, 56), Visible = false, MouseFilter = Control.MouseFilterEnum.Ignore, Modulate = new Color(1, 1, 1, 0.85f) };
        _form.AddChild(_formGhost);
    }

    // =================================================================================
    // 押す・引く
    // =================================================================================

    private UnitDef? FormHeldDef()
        => _holdBench >= 0 && _holdBench < St.Bench.Count ? St.Bench[_holdBench].Def
         : _holdSlot >= 0 && _holdSquad >= 0 ? St.UnitAt(_holdSquad, _holdSlot)?.Def : null;

    private void FormInput(InputEvent e, bool board)
    {
        if (!_reform || St.Finished) return;
        // 指の場所（層の座標）は出来事から読む——押した部品の左上 ＋ 部品の中の位置。
        if (e is InputEventMouse mouse) _formMouseAt = (board ? _formBoard.GlobalPosition : _formHand.GlobalPosition) + mouse.Position;
        if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left } mb)
        {
            if (mb.Pressed)
            {
                _formPressed = true; _formDragLive = _formReleaseOnUp = false; _formPressAt = mb.GlobalPosition;
                if (board)
                {
                    int slot = _formBoard.SlotAt(mb.Position);
                    // もう持っている駒を押した: すぐには離さない（そのまま引けるように）。引かずに指を離したら離す。
                    if (slot >= 0 && _holdRelic is null && !_enhancedHold && _holdSlot == slot && _holdSquad == _selected) _formReleaseOnUp = true;
                    else if (slot >= 0) FormSeatDown(slot);
                }
                else
                {
                    int index = _formHand.IndexAt(mb.Position);
                    if (index >= 0 && _holdRelic is null && !_enhancedHold && index == _holdBench) _formReleaseOnUp = true;
                    else if (index >= 0) FormHandDown(index);
                    else if (_holdSlot >= 0) { _formFallen = -1; OnBenchPressed(St.Bench.Count); }   // 手札の空いた所 ＝ 席の駒を下げる
                    else if (Holding || _holdRelic is not null || _formFallen >= 0) { ClearHold(); _formFallen = -1; Refresh(); }
                }
            }
            else
            {
                if (_formDragLive) FormDrop();
                else if (_formReleaseOnUp && Holding) { ClearHold(); Refresh(); }
                _formPressed = _formDragLive = _formReleaseOnUp = false;
            }
        }
        else if (e is InputEventMouseMotion mm)
        {
            if (_formPressed && !_formDragLive && Holding && mm.GlobalPosition.DistanceTo(_formPressAt) > 12) _formDragLive = true;
            if (_formPressed) return;
            // 触れている駒（何も持っていないときだけ、駒の札に出す）。
            if (board) FormPeek(_formBoard.SlotAt(mm.Position) is >= 0 and var s ? St.UnitAt(_selected, s)?.Def ?? SeatsOf(_selected).GetValueOrDefault(s) : null, "");
            else
            {
                int i = _formHand.IndexAt(mm.Position);
                FormPeek(i < 0 ? null : i < St.Bench.Count ? St.Bench[i].Def : i - St.Bench.Count < St.FallenUnits.Count ? St.FallenUnits[i - St.Bench.Count].Def : null, "");
            }
        }
    }

    /// <summary>席を押した（今の画面の「図の札を押した」と同じ口）。</summary>
    private void FormSeatDown(int slot)
    {
        _formFallen = -1;
        _formPeek = null;
        OnSquadSlot(slot);
    }

    /// <summary>手札の駒を押した。倒れた駒は選ぶだけ（駒の札に「呼び戻す」が出る）。</summary>
    private void FormHandDown(int index)
    {
        _formPeek = null;
        if (index < St.Bench.Count) { _formFallen = -1; OnBenchPressed(index); return; }
        int k = index - St.Bench.Count;
        ClearHold();
        _formFallen = _formFallen == k || k >= St.FallenUnits.Count ? -1 : k;
        Refresh();
    }

    /// <summary>押したまま引いて離した所で置く（離した所の席 ／ 手札を「押した」のと同じ）。</summary>
    private void FormDrop()
    {
        if (!Holding) return;
        Vector2 at = _formMouseAt;
        if (_formBoard.GetGlobalRect().HasPoint(at))
        {
            int slot = _formBoard.SlotAt(at - _formBoard.GlobalPosition);
            if (slot >= 0 && !(_holdSlot == slot && _holdSquad == _selected)) FormSeatDown(slot);
        }
        else if (_formHand.GetGlobalRect().HasPoint(at) && _holdSlot >= 0)
        {
            int index = _formHand.IndexAt(at - _formHand.GlobalPosition);
            OnBenchPressed(index >= 0 && index < St.Bench.Count ? index : St.Bench.Count);
        }
    }

    private void FormOfferInput(InputEvent e)
    {
        if (!_reform || St.Finished) return;
        if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } mb)
        {
            int k = _formOffers.IndexAt(mb.Position);
            if (k >= 0) FormRecruit(k);
        }
        else if (e is InputEventMouseMotion mm)
        {
            int k = _formOffers.IndexAt(mm.Position);
            FormPeek(k >= 0 && k < St.Offers.Count ? St.OfferDef(St.Offers[k]) : null,
                k >= 0 && k < St.Offers.Count ? (St.FreePicks > 0 ? "押すと呼ぶ（無料）" : $"押すと呼ぶ（金 {St.RecruitPrice}）") : "");
        }
    }

    /// <summary>呼ぶ（今の画面の「呼ぶ」のボタンと同じ口）。</summary>
    private void FormRecruit(int index)
    {
        if (index < 0 || index >= St.Offers.Count) return;
        UnitDef d = St.Offers[index];
        bool wasFree = St.FreePicks > 0;
        int ups = St.StarUpLog.Count, price = St.RecruitPrice;
        if (!St.Recruit(index)) { ShowToast(St.Gold < price && !wasFree ? "金が足りない" : "いまは呼べない", EnemyColor, 3.0f); Refresh(); return; }
        ShowToast(wasFree ? $"{d.Name} を無料で呼んだ" : $"{d.Name} を呼んだ（金 −{price}）", GoldColor, 3.0f);
        if (St.StarUpLog.Count > ups) ShowToast($"★ {St.StarUpLog[^1].Name} が ☆{St.StarUpLog[^1].Star} に", GoldColor, 3.5f);
        ClearHold();
        _formPeek = null;
        Refresh();
    }

    private void FormPeek(UnitDef? def, string note)
    {
        if (ReferenceEquals(_formPeek, def) && _formPeekNote == note) return;
        _formPeek = def;
        _formPeekNote = note;
        if (FormShown) { RefreshFormCard(); RefreshOfferNote(); }
    }

    // =================================================================================
    // 引き直す（`Refresh` の最後に 1 度）
    // =================================================================================

    private void RefreshForm3D()
    {
        if (_form is null) return;
        if (!(_reform && Form3DOn))
        {
            _form.Visible = false;
            // 札を閉じたら、盤を上へ寄せていた視点を元へ戻す。
            if (_formWasShown && _formCamShift != Vector3.Zero && _cam3d is not null) { _cam3d.FocusOn(_cam3d.Focus - _formCamShift, snap: true); _formCamShift = Vector3.Zero; }
            _formWasShown = false;
            return;
        }
        if (!_formWasShown)
        {
            _formWasShown = true; _formSpent = false; _formGoldLast = St.Gold; _formFrames = 0; _formFallen = -1; _formMore = false; _formPeek = null;
            _formPressed = _formDragLive = false;
        }
        if (St.Gold < _formGoldLast) _formSpent = true;
        _formGoldLast = St.Gold;
        _form.Visible = true;
        if (_formFallen >= St.FallenUnits.Count) _formFallen = -1;

        // ---- 隊の切り替え ----
        foreach (Button b in _formSquadButtons) { _formSquads.RemoveChild(b); b.QueueFree(); }
        _formSquadButtons.Clear();
        for (int i = 0; i < St.Squads.Length; i++)
        {
            int index = i;
            Map11State.Squad q = St.Squads[i];
            Button b;
            if (St.IsLocked(i))
            {
                if (!St.Stage.Gold.On || i != St.SquadCap) break;
                int price = St.SlotPrice;
                b = UiKit.ActionButton($"＋ 隊の枠\n金 {price}", UiKit.Muted);
                b.Disabled = !St.CanBuySlot;
                b.TooltipText = St.Stage.Gold.SlotFreePick ? "隊の枠を開ける（1 枚無料つき）" : "隊の枠を開ける";
                b.Pressed += () =>
                {
                    if (!St.BuySlot()) return;
                    ShowToast($"{St.Squads[St.SquadCap - 1].Label} が使える（金 −{price}）" + (St.FreePicks > 0 ? "／無料で 1 枚選ぶ" : ""), GoldColor, 4.0f);
                    Select(St.SquadCap - 1);
                };
            }
            else
            {
                int count = q.Lost ? 0 : SeatsOf(i).Count;
                bool can = St.CanReform(i);
                b = UiKit.ActionButton($"{q.Label}\n{(q.Lost ? "全滅" : can ? $"{count}／{FormationRules.PlayableSlots.Length}" : "道の上")}", i == _selected ? GoldColor : UiKit.Line);
                b.Disabled = q.Lost;
                b.Modulate = i == _selected ? new Color(1.0f, 0.95f, 0.72f) : can ? Colors.White : new Color(0.7f, 0.7f, 0.72f);
                b.Pressed += () => Select(index);
            }
            b.CustomMinimumSize = new Vector2(108, 54);
            b.AddThemeFontSizeOverride("font_size", 15);
            b.FocusMode = Control.FocusModeEnum.None;
            _formSquads.AddChild(b);
            _formSquadButtons.Add(b);
        }

        // ---- 隊の台 ----
        Map11State.Squad s = St.Squads[_selected];
        bool canReform = St.CanReform(_selected) && !St.Finished;
        var seatDefs = SeatsOf(_selected);
        var seats = new List<FormBoard.Seat>();
        int StarOf(UnitDef d) => St.Stage.Stars.On ? St.StarOf(St.Stage.Stars.BaseOf(d).Id).Star : 0;
        if (s.Units is { } units)
            foreach (UnitState u in units.Where(u => !u.Def.Traits.Contains(TraitId.Ephemeral) && u.Slot < FormationRules.PlayableSlotCount).OrderBy(u => u.Slot))
                seats.Add(new FormBoard.Seat(u.Slot, u.Def, Math.Max(0, u.Hp), Math.Max(1, u.MaxHp), u.IsAlive, StarOf(u.Def), u.Relic is not null));
        else if (!s.Lost)
            foreach ((int slot, UnitDef def) in s.Def.F.Occupied())
                seats.Add(new FormBoard.Seat(slot, def, def.MaxHp, Math.Max(1, def.MaxHp), true, StarOf(def), false));
        var links = Map11Relations.Of(seatDefs);
        UnitDef? held = _holdRelic is null ? FormHeldDef() : null;
        int from = _holdSlot >= 0 && _holdSquad == _selected ? _holdSlot : -1;
        var hints = held is not null && canReform ? Map11FormHints.All(seatDefs, held, from) : null;
        _formBoard.Set(seats, links, hints, from, canReform);

        // ---- 隊のひとこと（先頭の駒が 1 行・仮の文） ----
        var (sayKey, say) = Map11FormHints.SquadLine(seatDefs);
        _formSayKey = sayKey;
        _formSay.Text = say.Length > 0 ? $"{Map11FormHints.ShortName(seatDefs[seatDefs.Keys.Min()].Name)}「{say}」" : "　";
        _formSay.SelfModulate = say.Length > 0 ? Colors.White : Colors.Transparent;

        // ---- 手札（倒れた駒は暗く・後ろに） ----
        var cards = new List<FormFaces.Card>();
        for (int i = 0; i < St.Bench.Count; i++)
        {
            UnitState u = St.Bench[i];
            cards.Add(new FormFaces.Card(u.Def, Map11FormHints.ShortName(u.Def.Name), "", Colors.White, false, _holdBench == i, StarOf(u.Def), u.Relic is not null, "", Colors.White, false));
        }
        for (int k = 0; k < St.FallenUnits.Count; k++)
        {
            UnitState f = St.FallenUnits[k];
            cards.Add(new FormFaces.Card(f.Def, Map11FormHints.ShortName(f.Def.Name), "", Colors.White, true, _formFallen == k, StarOf(f.Def), false, "", Colors.White, false));
        }
        _formHand.Set(cards);
        _formHandTitle.Text = $"手札 {St.Bench.Count}" + (St.FallenUnits.Count > 0 ? $"　倒れた {St.FallenUnits.Count}" : "");

        // ---- 金の札と、使いどころの数 ----
        GoldRule g = St.Stage.Gold;
        _formGold.Visible = g.On;
        var (callable, enhanceable, revivable) = FormUses();
        _formGoldNum.Text = $"金 {St.Gold}";
        var uses = new List<string>();
        if (callable > 0) uses.Add($"呼べる {callable}");
        if (enhanceable > 0) uses.Add($"強化できる {enhanceable}");
        if (revivable > 0) uses.Add($"呼び戻せる {revivable}");
        _formGoldUses.Text = string.Join("・", uses);

        // ---- 呼ぶ ／ レリック ----
        bool relicOn = St.Stage.Relic.On;
        if (!g.On && relicOn) _formTab = 1;
        if (!relicOn) _formTab = 0;
        _formTabCall.Visible = g.On;
        _formTabRelic.Visible = relicOn;
        int relicCount = St.RelicHand.Count + RelicCatalog.All.Count(info => St.RelicHolder(info.Id) is not null);
        _formTabCall.Text = St.FreePicks > 0 ? "呼ぶ（無料で 1 枚）" : $"呼ぶ {St.Offers.Count}";
        _formTabRelic.Text = $"レリック {relicCount}";
        _formTabCall.Modulate = _formTab == 0 ? new Color(1.0f, 0.95f, 0.72f) : new Color(0.75f, 0.75f, 0.78f);
        _formTabRelic.Modulate = _formTab == 1 ? new Color(1.0f, 0.95f, 0.72f) : new Color(0.75f, 0.75f, 0.78f);
        _formCallBox.Visible = _formTab == 0 && g.On;
        _formRelicBox.Visible = _formTab == 1 && relicOn;
        var offers = new List<FormFaces.Card>();
        for (int k = 0; k < St.Offers.Count; k++)
        {
            UnitDef d = St.Offers[k];
            bool can = St.CanRecruit(k);
            var (mark, tint) = AxisMarkOf(d);
            string price = St.FreePicks > 0 ? "無料" : $"金 {St.RecruitPrice}";
            offers.Add(new FormFaces.Card(d, Map11FormHints.ShortName(d.Name), (St.Stackable(d) ? "重ね " : "") + price, can ? Color.FromHtml("#ffd874") : UiKit.Faint,
                false, false, 0, false, mark, tint, !can));
        }
        _formOffers.Set(offers);
        _formReroll.Visible = g.On && g.Reroll > 0;
        _formReroll.Text = $"引き直す 金 {g.Reroll}";
        _formReroll.Disabled = !St.CanReroll;
        RefreshOfferNote();
        RefreshFormRelics();

        // ---- 既定の組み方・出撃 ----
        _formDefault.Visible = Map11Session.Drafting;
        _formDefault.Disabled = St.Squads.Any(x => !St.IsLocked(x.Index) && (x.Lost || !St.CanReform(x.Index)));
        _formGo.Text = Map11Session.Drafting ? "出撃" : "作戦に戻る";

        RefreshFormCard();
    }

    /// <summary>金の使いどころの数（呼べる・強化できる・呼び戻せる）。押せるかどうかは `Map11State` に聞くだけ。</summary>
    internal (int Call, int Enhance, int Revive) FormUses()
    {
        if (!St.Stage.Gold.On) return default;
        int call = Enumerable.Range(0, St.Offers.Count).Count(St.CanRecruit);
        var mine = St.Squads.Where(q => St.CanReform(q.Index) && q.Units is not null).SelectMany(q => q.Units!).Where(u => u.IsAlive).Concat(St.Bench).Concat(St.FallenUnits);
        int enhance = St.Stage.Stars.EnhancePrice > 0 ? mine.Count(St.CanEnhance) : 0;
        int revive = St.Stage.Gold.Revive > 0 ? Enumerable.Range(0, St.FallenUnits.Count).Count(St.CanRevive) : 0;
        return (call, enhance, revive);
    }

    /// <summary>呼ぶ駒の下の 1 行: 触れている駒が「流れ着いた者」ならその見出し・そうでなければ呼べる駒の残り。</summary>
    private void RefreshOfferNote()
    {
        string note = "";
        if (_formPeek is { } peek && _formPeekNote.Length > 0)
        {
            if (Chapter1.Active && Chapter1.Rule.Story && Chapter1.Tales470.TryGetValue(St.Stage.Id, out Chapter1.Tale? tale) && tale.Drifters is { } drift
                && drift.Contains(St.Stage.Stars.On ? St.Stage.Stars.BaseOf(peek).Name : peek.Name) && tale.DriftHeading is { } heading)
                note = heading;
        }
        if (note.Length == 0 && St.Stage.Roster.On) note = St.Offers.Count == 0 ? "呼べる駒はもういない" : $"呼べる駒 あと {St.RosterLeft.Count}";
        _formOfferNote.Text = note;
    }

    /// <summary>レリックの段: 持っている札（押すとつまむ → 駒を押すと持たせる）と、持たせた札（押すと外す）。</summary>
    private void RefreshFormRelics()
    {
        foreach (Node child in _formRelics.GetChildren()) { _formRelics.RemoveChild(child); child.QueueFree(); }
        if (!St.Stage.Relic.On) return;
        Button Row(string text, Color accent, string help)
        {
            Button b = UiKit.ActionButton(text, accent);
            b.Alignment = HorizontalAlignment.Left;
            b.ClipText = true;
            b.CustomMinimumSize = new Vector2(0, 30);
            b.AddThemeFontSizeOverride("font_size", 14);
            b.TooltipText = help;
            b.FocusMode = Control.FocusModeEnum.None;
            _formRelics.AddChild(b);
            return b;
        }
        foreach (TraitId r in St.RelicHand.Distinct().ToList())
        {
            RelicInfo info = RelicCatalog.Info(r);
            bool holding = _holdRelic == r;
            Button b = Row($"{(holding ? "▶" : "◆")} {info.Name}　{(holding ? "駒を押すと持たせる" : Map11FormHints.Short20(info.Text))}", GoldColor, RelicHelp(r));
            if (holding) b.Modulate = new Color(1.0f, 0.90f, 0.62f);
            b.Pressed += () =>
            {
                _holdRelic = _holdRelic == r ? null : r;
                if (_holdRelic is not null) { _holdBench = -1; _holdSlot = -1; _holdSquad = -1; _formFallen = -1; }
                Refresh();
            };
        }
        foreach (RelicInfo info in RelicCatalog.All)
        {
            if (St.RelicHolder(info.Id) is not UnitState holder) continue;
            Button b = Row($"◆ {info.Name} → {Map11FormHints.ShortName(holder.Def.Name)}　（押すと外す）", UiKit.Muted, RelicHelp(info.Id));
            b.Disabled = !St.CanEquip(holder);
            b.Pressed += () => { if (St.UnequipRelic(holder)) ShowToast($"「{info.Name}」を外した", UiKit.Muted, 2.5f); Refresh(); };
        }
        if (_formRelics.GetChildCount() == 0) _formRelics.AddChild(UiKit.Text("レリックはまだ無い", 13, UiKit.Faint));
    }

    // =================================================================================
    // 駒の札
    // =================================================================================

    private enum FormCardKind { None, Hand, Seat, Fallen, Peek }

    /// <summary>駒の札に出ている駒（検査が読む）。</summary>
    internal UnitDef? FormCardUnit { get; private set; }
    internal string FormCardMinus { get; private set; } = "";
    internal string FormCardPlus { get; private set; } = "";
    internal Button? FormEnhanceButton { get; private set; }

    private void RefreshFormCard()
    {
        UnitState? unit = null;
        UnitDef? def = null;
        FormCardKind kind = FormCardKind.None;
        if (_holdRelic is null && _holdBench >= 0 && _holdBench < St.Bench.Count) { unit = St.Bench[_holdBench]; kind = FormCardKind.Hand; }
        else if (_holdRelic is null && _holdSlot >= 0 && _holdSquad >= 0 && St.UnitAt(_holdSquad, _holdSlot) is { } seated) { unit = seated; kind = FormCardKind.Seat; }
        else if (_formFallen >= 0 && _formFallen < St.FallenUnits.Count) { unit = St.FallenUnits[_formFallen]; kind = FormCardKind.Fallen; }
        else if (_formPeek is not null) { def = _formPeek; kind = FormCardKind.Peek; }
        def ??= unit?.Def;
        FormCardUnit = def;
        FormEnhanceButton = null;
        FormCardMinus = FormCardPlus = "";
        foreach (Node child in _formCardBody.GetChildren()) { _formCardBody.RemoveChild(child); child.QueueFree(); }
        if (def is null || kind == FormCardKind.None) { _formCard.Visible = false; return; }
        _formCard.Visible = true;
        _formArt.SetUnit(def);
        _formArt.Visible = _formArt.HasArt;

        // 名前（二つ名つき）と☆
        var nameRow = new HBoxContainer();
        nameRow.AddThemeConstantOverride("separation", 10);
        Label name = UiKit.Text(def.Name, def.Name.Length > 9 ? 18 : 21, Colors.White);
        name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        name.ClipText = true;
        nameRow.AddChild(name);
        string star = unit is not null ? St.StarText(unit.Def) : St.Stage.Stars.On ? "☆1" : "";
        if (star.Length > 0) nameRow.AddChild(UiKit.Text(star, 17, Color.FromHtml("#ffd874")));
        _formCardBody.AddChild(nameRow);

        // マイナス（赤）とプラス（青）を 1 行ずつ（全角 20 字まで）。
        FormCardMinus = Map11FormHints.Short20(def.MinusText);
        FormCardPlus = Map11FormHints.Short20(def.PlusText);
        if (FormCardMinus.Length > 0) _formCardBody.AddChild(UiKit.Text("－ " + FormCardMinus, 14, Color.FromHtml("#ff8f84")));
        if (FormCardPlus.Length > 0) _formCardBody.AddChild(UiKit.Text("＋ " + FormCardPlus, 14, Color.FromHtml("#8cc8ff")));
        if (unit?.Relic is TraitId has) _formCardBody.AddChild(UiKit.Text("◆ " + RelicCatalog.Info(has).Name, 14, Color.FromHtml("#ffd24a")));
        if (kind == FormCardKind.Peek && _formPeekNote.Length > 0) _formCardBody.AddChild(UiKit.Text(_formPeekNote, 14, GoldColor));

        // ボタン（選んだ駒だけ）
        if (unit is not null && _reform)
        {
            var buttons = new HBoxContainer();
            buttons.AddThemeConstantOverride("separation", 6);
            Button Add(string text, Color accent, Action act, string? why = null)
            {
                Button b = UiKit.ActionButton(text, accent);
                b.CustomMinimumSize = new Vector2(0, 38);
                b.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
                b.AddThemeFontSizeOverride("font_size", 15);
                b.ClipText = true;
                b.Disabled = why is not null;
                b.TooltipText = why ?? "";
                b.FocusMode = Control.FocusModeEnum.None;
                b.Pressed += act;
                buttons.AddChild(b);
                return b;
            }
            UnitState target = unit;
            if (St.Stage.Stars.EnhancePrice > 0 && St.StarOf(target.Def.Id).Star < St.Stage.Stars.Max)
                FormEnhanceButton = Add($"強化（金 {St.EnhancePrice}）", GoldColor, () => PressEnhance(target), St.EnhanceBlock(target));
            if (kind == FormCardKind.Hand && St.Stage.Gold.On)
            {
                int index = _holdBench, price = St.SellPrice(target);
                Add($"売る ＋{price}", UiKit.Muted, () =>
                {
                    string sold = target.Def.Name;
                    if (!St.Sell(index)) return;
                    ShowToast($"{sold} を手放した（金 ＋{price}）", GoldColor, 3.0f);
                    ClearHold();
                    Refresh();
                }, St.CanSell(index) ? null : "いまは売れない");
            }
            if (kind == FormCardKind.Seat && St.CanReform(_holdSquad) && !St.BenchClosed)
                Add("手札へ下げる", UiKit.Muted, () => OnBenchPressed(St.Bench.Count));
            if (kind == FormCardKind.Fallen)
            {
                int index = _formFallen;
                Add($"呼び戻す（金 {St.Stage.Gold.Revive}）", UiKit.Hurt, () =>
                {
                    if (!St.Revive(index)) return;
                    ShowToast($"{target.Def.Name} を呼び戻した（金 −{St.Stage.Gold.Revive}）", GoldColor, 3.0f);
                    _formFallen = -1;
                    Refresh();
                }, St.CanRevive(index) ? null : St.AliveAnywhere(target.Def) ? "同じ駒が生きている" : "金が足りない");
            }
            if (target.Relic is TraitId cur && St.CanEquip(target))
                Add("◆ 外す", UiKit.Muted, () => { if (St.UnequipRelic(target)) { ShowToast($"「{RelicCatalog.Info(cur).Name}」を外した", UiKit.Muted, 2.5f); Refresh(); } });
            if (buttons.GetChildCount() > 0) _formCardBody.AddChild(buttons); else buttons.QueueFree();
        }

        // 詳しい文は折りたたみ（選んだ駒だけ・触れているだけの駒には出さない）。
        if (kind == FormCardKind.Peek) return;
        Button more = UiKit.ActionButton(_formMore ? "たたむ" : "くわしく", UiKit.Faint);
        more.CustomMinimumSize = new Vector2(0, 26);
        more.AddThemeFontSizeOverride("font_size", 13);
        more.FocusMode = Control.FocusModeEnum.None;
        more.Pressed += () => { _formMore = !_formMore; RefreshFormCard(); };
        _formCardBody.AddChild(more);
        if (!_formMore) return;
        var detail = new VBoxContainer();
        detail.AddThemeConstantOverride("separation", 4);
        void Wrapped(string text, Color color)
        {
            Label l = UiKit.Text(text, 12, color);
            l.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            l.CustomMinimumSize = new Vector2(300, 0);
            detail.AddChild(l);
        }
        UnitDef shown = unit?.Def ?? def;
        Wrapped($"HP {(unit is not null ? $"{unit.Hp}/{unit.MaxHp}" : shown.MaxHp.ToString())}　攻 {shown.Attack}　速 {shown.Speed}", UiKit.Muted);
        if (def.MinusText.Length > 0) Wrapped("－ " + def.MinusText, Color.FromHtml("#ff8f84"));
        if (def.PlusText.Length > 0) Wrapped("＋ " + def.PlusText, Color.FromHtml("#8cc8ff"));
        var scroll = new ScrollContainer { CustomMinimumSize = new Vector2(306, 150), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        scroll.AddChild(detail);
        _formCardBody.AddChild(scroll);
    }

    // =================================================================================
    // 毎フレーム（光の脈・出来事の 1 行・金の札の光・盤の上の輪）
    // =================================================================================

    private void ProcessForm3D(float delta)
    {
        if (_form is null) return;
        bool shown = _form.Visible && _reform && Form3DOn;
        bool ring = shown && _map3d is not null && !CoverShown && _selected >= 0 && _selected < St.Squads.Length && !St.Squads[_selected].Lost && !St.IsLocked(_selected);
        if (_ringForm is not null) _ringForm.Visible = ring;
        if (!shown) { _formGhost.Visible = false; FormGoldGlow = false; return; }

        _formBoard.Beat(_clock3d);
        string toast = _toastClock > 0 ? ShortToast(_toast.Text) : "";
        if (_formToast.Text != toast)
        {
            _formToast.Text = toast;
            _formToast.AddThemeColorOverride("font_color", _toast.GetThemeColor("font_color"));
        }

        // 金の札: 金が 8 以上あり、使いどころがあるのに、この札を開いてから 1 つも使っていなければ光る。
        var (call, enhance, revive) = FormUses();
        FormGoldGlow = St.Stage.Gold.On && St.Gold >= 8 && !_formSpent && call + enhance + revive > 0;
        float beat = 0.5f + 0.5f * Mathf.Sin(_clock3d * 6f);
        _formGold.SelfModulate = FormGoldGlow ? new Color(1.25f + 0.75f * beat, 1.2f + 0.6f * beat, 1.0f + 0.3f * beat) : Colors.White;
        _formGoldNum.SelfModulate = FormGoldGlow ? new Color(1f + 0.35f * beat, 1f + 0.35f * beat, 1f + 0.2f * beat) : Colors.White;

        // 引いているあいだ、駒の顔が指に付いてくる。
        UnitDef? held = _formDragLive && _formPressed ? FormHeldDef() : null;
        _formGhost.Visible = held is not null;
        if (held is not null)
        {
            if (_formGhost.UnitId != held.Id) _formGhost.SetUnit(held);
            _formGhost.Position = _formMouseAt - _form.GlobalPosition - new Vector2(28, 28);
        }

        // ---- 視点: 札が下 1／3 を使うので、見ていた所を画面の上 2／3 の真ん中へ寄せる（開いて 3 フレーム目に 1 度・閉じたら戻す）。 ----
        if (++_formFrames == 3 && _cam3d is not null && _formCamShift == Vector3.Zero)
        {
            Vector3 focus = _cam3d.Focus;
            float perUnit = _camera.UnprojectPosition(focus + Vector3.Back).Y - _camera.UnprojectPosition(focus).Y;
            if (Mathf.Abs(perUnit) > 0.5f)
            {
                _cam3d.FocusOn(focus + Vector3.Back * (GetViewport().GetVisibleRect().Size.Y / 6f / perUnit), snap: true);
                _formCamShift = _cam3d.Focus - focus;   // 動ける範囲で止まった分だけ覚える
            }
        }

        // ---- 盤の上: いま組んでいる隊の足元に青い輪。 ----
        if (!ring) return;
        Vector3 at = ClashPos(null, _selected);
        _ringForm ??= ClashRing(Color.FromHtml("#3d8bff"));
        float pulse = 1f + 0.06f * Mathf.Sin(_clock3d * 5f);
        _ringForm.GlobalPosition = at + new Vector3(0, 0.34f, 0);
        _ringForm.Scale = new Vector3(pulse, 1, pulse);
    }

    /// <summary>札の部品の四角（画面の座標・検査が重なりと収まりを見る）。</summary>
    internal List<(string Name, Rect2 Rect)> FormParts()
    {
        var parts = new List<(string, Rect2)>
        {
            ("隊の切り替え", Scaled(_formSquads.GetGlobalRect())), ("隊の台", Scaled(_formBoard.GetGlobalRect())), ("手札", Scaled(_formHand.GetGlobalRect())),
        };
        if (_formGold.Visible) parts.Add(("金の札", Scaled(_formGold.GetGlobalRect())));
        if (_formCallBox.Visible) parts.Add(("呼ぶ", Scaled(_formCallBox.GetGlobalRect())));
        if (_formRelicBox.Visible) parts.Add(("レリック", Scaled(_formRelicBox.GetGlobalRect())));
        parts.Add(("出撃", Scaled(_formGo.GetGlobalRect())));
        return parts;
    }
}
