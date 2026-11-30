using BattleCore;
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// =====================================================================================
// 編成の札（第483期 → 第484期に作り替えた・3D の層だけ）。
// 指示書 design/PHASE483_FORMATION_SCREEN_SPEC.md ／ design/PHASE484_FORMATION_RELATIONS_SPEC.md。
//
// 盤を隠さない。編成・呼ぶ・強化・レリックを、画面の下 40% の札 1 枚で行う（会戦の台と同じ並び——味方は左・前列が右側）。
//
//   左から 4 列   隊の一覧（1 隊 1 行・5 体の顔）｜ 編成（5 席・列の札・矢印）｜ 手札（顔と名前・並び替え）｜ 仲間を呼ぶ（金の札・縦長のカード・レリック・既定の組み方・出撃）
//   右上          駒の札（触れると一時表示・押すと固定: 立ち絵・名前・☆・HP／攻撃／速さ・マイナスとプラスの全文・強化で何が変わるか・強化 ほか）
//   盤の上        いま組んでいる隊の足元に青い輪。隊の番号と敵の名札は出したまま・敵の旗に触れると中身
//
// 関係は矢印で見せる（第484期）。席を赤・緑で塗らない——駒を持つと置ける席は同じ淡い色で光るだけ。
// 持った駒を席の上へ運ぶと、そこに置いた場合の矢印（誰から誰へ・語・線の形で種類）。届いた先がそれを使う駒なら「活きる」の印（上向きの三角）。
// 矢印の出どころは `Map11Carry.Flows`（中は `Map11Relations.Of` ＝ 会戦の台の線と同じ口）。
//
// **画面は判定を 1 つも持たない。** 置く・外す・入れ替える・呼ぶ・強化・レリックは、今の 2D の編成画面と同じ口
// （`OnSquadSlot` ／ `OnBenchPressed` ／ `PressEnhance` ／ `Map11State` の `Recruit` ほか）を呼ぶだけ。
// 今の 2D の編成画面は残す（F2 で 2D に戻したとき・門と器具・`--form-old`）。
// =====================================================================================
public partial class Map11Main
{
    /// <summary>3D のとき、新しい編成の札を既定で使うか（`--form-old` で今の画面）。</summary>
    internal const bool Form3DDefault = true;
    /// <summary>札の高さ（画面の高さに対して・固定）。</summary>
    internal const float FormShare = 0.40f;
    private static bool _form3dFlag = ReadForm3DFlag();
    private static bool ReadForm3DFlag()
    {
        string[] a = OS.GetCmdlineUserArgs();
        return !a.Contains("--form-old") && (a.Contains("--form3d") || Form3DDefault);
    }
    /// <summary>新しい編成の札を使うか（3D のときだけ）。</summary>
    internal static bool Form3DOn => Map3DMode.Active && _form3dFlag;

    private Control? _form;
    private PanelContainer _formPanel = null!, _formCard = null!, _formGold = null!, _formFoeTip = null!;
    private FormBoard _formBoard = null!;
    private FormFaces _formHand = null!;
    private FormSquadList _formSquadList = null!;
    private FormCallCards _formOffers = null!;
    private FormPortrait _formArt = null!;
    private UnitFaceIcon _formGhost = null!;
    private Label _formSay = null!, _formToast = null!, _formHandTitle = null!, _formGoldNum = null!, _formGoldUses = null!, _formOfferNote = null!, _formBoardTitle = null!;
    private VBoxContainer _formRelics = null!, _formCardBody = null!, _formCallBox = null!, _formCardSide = null!;
    private HBoxContainer _formCardTop = null!;
    /// <summary>駒の札の幅（要約 1 行 ＝ 全角 24 字が 12px で収まる幅 ＋ 縁）。</summary>
    private const float FormCardWide = 312;
    /// <summary>駒の札の「くわしく」（全文）を開いているか。札の大きさは変えず、上の段（立ち絵）と入れ替える。</summary>
    private bool _formMore;
    private UnitDef? _formCardLast;
    internal bool FormCardMore => _formMore;
    internal Button? FormMoreButton { get; private set; }
    internal string FormCardFull { get; private set; } = "";
    internal FormPortrait FormCardArt => _formArt;
    private HBoxContainer _formFoeTipRow = null!;
    private ScrollContainer _formRelicBox = null!;
    private Button _formTabRelic = null!, _formDefault = null!, _formGo = null!, _formReroll = null!, _formSlot = null!, _formSortButton = null!;
    private readonly List<int> _formHandMap = new();
    private int _formTab, _formFallen = -1, _formGoldLast, _formFrames, _formSort, _formPreview = -1, _formHoverSeat = -1;
    private bool _formSpent, _formWasShown, _formPressed, _formDragLive;
    private Vector2 _formPressAt, _formMouseAt;
    private UnitDef? _formPeek;
    private string _formPeekNote = "", _formSayKey = "", _formFlowKey = "";
    private MeshInstance3D? _ringForm;
    private Vector3 _formCamShift;
    private Map11State.Node? _formFoeShown;

    /// <summary>編成の札が出ているか（検査・遊ぶ口が読む）。</summary>
    internal bool FormShown => _form is { Visible: true };
    /// <summary>札の四角（画面の座標）。</summary>
    internal Rect2 FormRect => Scaled(_formPanel.GetGlobalRect());
    /// <summary>駒の札の四角（画面の座標・出ていなければ空）。</summary>
    internal Rect2 FormCardRect => _formCard.Visible ? Scaled(_formCard.GetGlobalRect()) : default;
    internal bool FormGoldGlow { get; private set; }
    internal string FormSayText => _formSay.SelfModulate.A > 0 ? _formSay.Text : "";
    internal string FormSayKey => _formSayKey;
    private Rect2 Scaled(Rect2 r) => new(r.Position * _uiScale, r.Size * _uiScale);
    private static readonly string[] FormSortNames = { "呼んだ順", "☆の順", "名前の順", "役割の順" };

    private static readonly Dictionary<string, (string Mark, string Color)> AxisMarks = new(StringComparer.Ordinal)
    {
        ["燃焼"] = ("燃", "#ff9a55"), ["毒"] = ("毒", "#ce83ff"), ["感電"] = ("電", "#ffe27a"), ["呪い"] = ("呪", "#bf91f3"), ["移動"] = ("移", "#8fd3ff"),
        ["標"] = ("標", "#ff766b"), ["生贄"] = ("贄", "#c9c9c9"), ["破片"] = ("片", "#9fe0d0"), ["自傷"] = ("傷", "#ef6f91"), ["手番"] = ("番", "#f1c96b"),
    };

    /// <summary>
    /// 役割の印（第484期 追記 4）: 駒のタグ（`UnitDef.Tags`）の後ろの語（`UnitTags.Roles`）を 1 字と色にする。**新しい表ではない**——語は `UnitTags` のまま、ここは見せ方だけ。
    /// 軸の印は丸・役割の印は四角（形で分ける）。
    /// </summary>
    internal static readonly Dictionary<string, (string Mark, string Color)> RoleMarks = new(StringComparer.Ordinal)
    {
        ["タンク"] = ("盾", "#8fb4d9"), ["アタッカー"] = ("攻", "#ff8f7a"), ["サポート"] = ("援", "#f1c96b"),
        ["ヒーラー"] = ("癒", "#8fe0a8"), ["付与"] = ("付", "#c9a0f0"), ["活用"] = ("活", "#7fd6d6"),
    };

    /// <summary>役割の語（駒のタグのうち役割の語・無ければ空）。</summary>
    internal static string RoleOf(UnitDef d) => d.Tags.FirstOrDefault(t => RoleMarks.ContainsKey(t)) ?? "";
    /// <summary>役割の印（1 字・色）。役割の無い駒は空。</summary>
    internal static (string Mark, Color Color) RoleMarkOf(UnitDef d)
        => RoleMarks.TryGetValue(RoleOf(d), out var m) ? (m.Mark, Color.FromHtml(m.Color)) : ("", Colors.White);
    /// <summary>印に触れると出る 1 行（「アタッカー: 殴って削る」）。</summary>
    internal static string TagTip(string tag) => tag.Length == 0 ? "" : UnitTags.LineOf(tag) is { Length: > 0 } l ? $"{tag}: {l}" : tag;
    /// <summary>役割の順（並び替え）: `UnitTags.Roles` の並び・役割の無い駒は後ろ。</summary>
    private static int RoleRank(UnitDef d) { int i = Array.IndexOf(UnitTags.Roles, RoleOf(d)); return i < 0 ? 99 : i; }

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
            BgColor = new Color(0.035f, 0.045f, 0.06f, 0.95f), BorderColor = Color.FromHtml("#4c5a66"), BorderWidthTop = 3,
            ContentMarginLeft = 16, ContentMarginRight = 16, ContentMarginTop = 8, ContentMarginBottom = 10,
        });
        _formPanel.AnchorLeft = 0; _formPanel.AnchorRight = 1; _formPanel.AnchorTop = 1f - FormShare; _formPanel.AnchorBottom = 1;
        _formPanel.OffsetLeft = _formPanel.OffsetRight = _formPanel.OffsetTop = _formPanel.OffsetBottom = 0;
        _form.AddChild(_formPanel);

        // 札の何も無い所を押すと、選んでいる駒を外す（第484期 追記 4）。
        _formPanel.GuiInput += e => { if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } && _reform && !St.Finished) FormDeselect(); };
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 14);
        _formPanel.AddChild(row);
        Label Head(string text) => UiKit.Text(text, 16, Color.FromHtml("#bea16a"));

        // ---- 1 列目: 隊の一覧 ----
        var squads = new VBoxContainer { CustomMinimumSize = new Vector2(196, 0) };
        squads.AddThemeConstantOverride("separation", 5);
        row.AddChild(squads);
        squads.AddChild(Head("隊の一覧"));
        _formSquadList = new FormSquadList();
        squads.AddChild(_formSquadList);
        _formSquadList.GuiInput += e =>
        {
            if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } mb && _formSquadList.RowAt(mb.Position) is >= 0 and var i)
                Select(_formSquadList.Lines[i].Squad);
        };
        _formSlot = UiKit.ActionButton("＋ 隊の枠", UiKit.Muted);
        _formSlot.CustomMinimumSize = new Vector2(0, 30);
        _formSlot.AddThemeFontSizeOverride("font_size", 14);
        _formSlot.FocusMode = Control.FocusModeEnum.None;
        _formSlot.Pressed += () =>
        {
            int price = St.SlotPrice;
            if (!St.BuySlot()) return;
            ShowToast($"{St.Squads[St.SquadCap - 1].Label} が使える（金 −{price}）" + (St.FreePicks > 0 ? "／無料で 1 枚選ぶ" : ""), GoldColor, 4.0f);
            Select(St.SquadCap - 1);
        };
        squads.AddChild(_formSlot);

        // ---- 2 列目: 編成（5 席・列の札・矢印）とひとこと ----
        var left = new VBoxContainer();
        left.AddThemeConstantOverride("separation", 2);
        row.AddChild(left);
        var boardHead = new HBoxContainer();
        boardHead.AddThemeConstantOverride("separation", 10);
        left.AddChild(boardHead);
        _formBoardTitle = Head("編成");
        boardHead.AddChild(_formBoardTitle);
        _formSay = UiKit.Text("", 14, Colors.White);
        _formSay.AddThemeStyleboxOverride("normal", Map3DHud.Box(new Color(0.09f, 0.12f, 0.16f, 0.96f), PlayerColor.Darkened(0.1f), 2, 9, 4));
        _formSay.SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin;
        boardHead.AddChild(_formSay);
        _formBoard = new FormBoard(PlayerColor);
        left.AddChild(_formBoard);
        _formBoard.GuiInput += e => FormInput(e, board: true);
        _formBoard.MouseExited += () => { FormPeek(null, ""); FormHover(-1); };

        // ---- 3 列目: 手札（並び替えだけ） ----
        var mid = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        mid.AddThemeConstantOverride("separation", 2);
        row.AddChild(mid);
        var head = new HBoxContainer();
        head.AddThemeConstantOverride("separation", 10);
        mid.AddChild(head);
        _formHandTitle = Head("手札");
        head.AddChild(_formHandTitle);
        _formToast = UiKit.Text("", 14, GoldColor);
        _formToast.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _formToast.ClipText = true;
        head.AddChild(_formToast);
        _formSortButton = UiKit.ActionButton("並び: 呼んだ順", UiKit.Muted);
        _formSortButton.CustomMinimumSize = new Vector2(0, 24);
        _formSortButton.AddThemeFontSizeOverride("font_size", 13);
        _formSortButton.FocusMode = Control.FocusModeEnum.None;
        _formSortButton.Pressed += () => { _formSort = (_formSort + 1) % FormSortNames.Length; Refresh(); };
        head.AddChild(_formSortButton);
        _formHand = new FormFaces { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ExpandFill, MouseDefaultCursorShape = Control.CursorShape.PointingHand };
        mid.AddChild(_formHand);
        _formHand.GuiInput += e => FormInput(e, board: false);
        _formHand.MouseExited += () => FormPeek(null, "");

        // ---- 4 列目: 仲間を呼ぶ（金の札・カード・レリック・既定の組み方・出撃） ----
        var right = new VBoxContainer { CustomMinimumSize = new Vector2(420, 0) };
        right.AddThemeConstantOverride("separation", 5);
        row.AddChild(right);
        var callHead = new HBoxContainer();
        callHead.AddThemeConstantOverride("separation", 8);
        right.AddChild(callHead);
        callHead.AddChild(Head("仲間を呼ぶ"));
        _formGold = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _formGold.AddThemeStyleboxOverride("panel", Map3DHud.Box(new Color(0.10f, 0.085f, 0.03f, 0.96f), Color.FromHtml("#f1c96b"), 2, 9, 4));
        callHead.AddChild(_formGold);
        var goldRow = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.Center };
        goldRow.AddThemeConstantOverride("separation", 8);
        _formGold.AddChild(goldRow);
        _formGoldNum = UiKit.Text("金 0", 20, Color.FromHtml("#ffd874"));
        goldRow.AddChild(_formGoldNum);
        _formGoldUses = UiKit.Text("", 15, UiKit.Ink);
        _formGoldUses.VerticalAlignment = VerticalAlignment.Center;
        _formGoldUses.SizeFlagsVertical = Control.SizeFlags.Fill;
        goldRow.AddChild(_formGoldUses);
        _formTabRelic = UiKit.ActionButton("レリック", UiKit.Muted);
        _formTabRelic.CustomMinimumSize = new Vector2(0, 28);
        _formTabRelic.AddThemeFontSizeOverride("font_size", 14);
        _formTabRelic.FocusMode = Control.FocusModeEnum.None;
        _formTabRelic.Pressed += () => { _formTab = _formTab == 1 ? 0 : 1; Refresh(); };
        callHead.AddChild(_formTabRelic);

        _formCallBox = new VBoxContainer { SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        _formCallBox.AddThemeConstantOverride("separation", 3);
        right.AddChild(_formCallBox);
        _formOffers = new FormCallCards { SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        _formCallBox.AddChild(_formOffers);
        _formOffers.GuiInput += FormOfferInput;
        _formOffers.MouseExited += () => { FormPeek(null, ""); _formOffers.Hover(-1); };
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
        _formReroll.FocusMode = Control.FocusModeEnum.None;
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
        _formDefault.FocusMode = Control.FocusModeEnum.None;
        _formDefault.Pressed += UseDefaultSquads;
        foot.AddChild(_formDefault);
        _formGo = UiKit.ActionButton("出撃", GoldColor);
        _formGo.CustomMinimumSize = new Vector2(0, 44);
        _formGo.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _formGo.AddThemeFontSizeOverride("font_size", 20);
        _formGo.FocusMode = Control.FocusModeEnum.None;
        _formGo.Pressed += ToggleReform;
        foot.AddChild(_formGo);

        // ---- 駒の札（札の右上・中身の高さだけ上へ伸びる） ----
        _formCard = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop, Visible = false };
        _formCard.AddThemeStyleboxOverride("panel", Map3DHud.Box(new Color(0.045f, 0.055f, 0.075f, 0.96f), Color.FromHtml("#4c5a66"), 2, 12, 9));
        _formCard.AnchorLeft = _formCard.AnchorRight = 1; _formCard.AnchorTop = _formCard.AnchorBottom = 1f - FormShare;
        _formCard.OffsetLeft = -12 - FormCardWide; _formCard.OffsetRight = -12; _formCard.OffsetTop = _formCard.OffsetBottom = -8;
        _formCard.GrowVertical = Control.GrowDirection.Begin;
        _form.AddChild(_formCard);
        var cardCol = new VBoxContainer();
        cardCol.AddThemeConstantOverride("separation", 5);
        _formCard.AddChild(cardCol);
        // 上の段: 左に立ち絵（顔が上 1／3 に来るよう、顔の表から切る）・右に名前と数値と強化の行。
        _formCardTop = new HBoxContainer();
        _formCardTop.AddThemeConstantOverride("separation", 8);
        cardCol.AddChild(_formCardTop);
        _formArt = new FormPortrait { CustomMinimumSize = new Vector2(96, 118), Wide = 2.1f };
        _formCardTop.AddChild(_formArt);
        _formCardSide = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _formCardSide.AddThemeConstantOverride("separation", 3);
        _formCardTop.AddChild(_formCardSide);
        _formCardBody = new VBoxContainer();
        _formCardBody.AddThemeConstantOverride("separation", 4);
        cardCol.AddChild(_formCardBody);

        // ---- 敵の旗に触れたときの中身（顔と数） ----
        _formFoeTip = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore, Visible = false };
        _formFoeTip.AddThemeStyleboxOverride("panel", Map3DHud.Box(new Color(0.07f, 0.04f, 0.04f, 0.95f), EnemyColor.Darkened(0.2f), 2, 9, 6));
        _form.AddChild(_formFoeTip);
        _formFoeTipRow = new HBoxContainer();
        _formFoeTipRow.AddThemeConstantOverride("separation", 4);
        _formFoeTip.AddChild(_formFoeTipRow);

        _formGhost = new UnitFaceIcon { CustomMinimumSize = new Vector2(56, 56), Size = new Vector2(56, 56), Visible = false, MouseFilter = Control.MouseFilterEnum.Ignore, Modulate = new Color(1, 1, 1, 0.85f) };
        _form.AddChild(_formGhost);
    }

    // =================================================================================
    // 押す・引く
    // =================================================================================

    private UnitDef? FormHeldDef()
        => _holdBench >= 0 && _holdBench < St.Bench.Count ? St.Bench[_holdBench].Def
         : _holdSlot >= 0 && _holdSquad >= 0 ? St.UnitAt(_holdSquad, _holdSlot)?.Def : null;

    /// <summary>手札の並びの番号 → 手札の中の番号（倒れた駒は 手札の枚数 ＋ k）。</summary>
    private int FormHandIndex(int shown) => shown >= 0 && shown < _formHandMap.Count ? _formHandMap[shown] : -1;
    /// <summary>手札の駒の、並びの中の番号（検査と遊ぶ口が押す場所を引く）。</summary>
    internal int FormHandShown(UnitState u) => _formHandMap.IndexOf(St.Bench.IndexOf(u));

    // 第484期 追記 4: **押す ＝ 選ぶだけ・動かす ＝ ドラッグだけ**。
    //   押して離す（引かない）: その駒を選ぶ（駒の札が固定で出る・その駒の矢印が濃い）。選んでいる駒をもう 1 度 ／ 何も無い所 ＝ 外す。置く・入れ替える・下げるは起きない。
    //   押して引く（12 px より先）: その駒を持つ。離した所が 席 ＝ 置く ／ 入れ替える・手札 ＝ 下げる ／ 入れ替える・隊の一覧の丸 ＝ その隊の席へ。どこでもなければ何もしない。
    //   レリックを持っているあいだだけは、押した駒に持たせる（前と同じ）。
    // 「選んでいる駒」は前の「つまんでいる駒」と同じ変数（`_holdSquad` ／ `_holdSlot` ／ `_holdBench`）——駒の札とボタンはそのまま読む。
    private int _formPressSeat = -1, _formPressHand = -1;

    /// <summary>押した駒を選ぶ（置かない）。同じ駒なら外す。</summary>
    private void FormSelectSeat(int slot)
    {
        bool same = _holdSlot == slot && _holdSquad == _selected && _holdRelic is null;
        ClearHold();
        _formFallen = -1; _formPeek = null; _formPreview = -1;
        if (!same && slot >= 0 && St.UnitAt(_selected, slot) is not null) { _holdSquad = _selected; _holdSlot = slot; _squadPick = slot; }
        Refresh();
    }

    private void FormSelectHand(int index)
    {
        _formPeek = null; _formPreview = -1;
        if (index >= St.Bench.Count) { FormHandDown(index); return; }   // 倒れた駒は選ぶだけ（前と同じ）
        bool same = _holdBench == index && _holdRelic is null;
        ClearHold();
        _formFallen = -1;
        if (!same && index >= 0) _holdBench = index;
        Refresh();
    }

    /// <summary>選んでいるものを外す（何も無い所を押した）。</summary>
    private void FormDeselect()
    {
        if (!Holding && _holdRelic is null && _formFallen < 0) return;
        ClearHold(); _formFallen = -1; _formPreview = -1;
        Refresh();
    }

    /// <summary>引き始めた: 押した駒を持つ（選んでいる駒が別でも、押した駒に替える）。動かせない駒なら持たない。</summary>
    private bool FormDragStart()
    {
        if (_holdRelic is not null) return false;
        if (_formPressSeat >= 0)
        {
            if (!St.CanReform(_selected) || St.PickUp(_selected, _formPressSeat) is null) return false;
            ClearHold(); _formFallen = -1; _formPeek = null;
            _holdSquad = _selected; _holdSlot = _formPressSeat; _squadPick = _formPressSeat;
        }
        else if (_formPressHand >= 0 && _formPressHand < St.Bench.Count)
        {
            ClearHold(); _formFallen = -1; _formPeek = null;
            _holdBench = _formPressHand;
        }
        else return false;
        _formDragLive = true;
        Refresh();
        return true;
    }

    private void FormInput(InputEvent e, bool board)
    {
        if (!_reform || St.Finished) return;
        // 指の場所（層の座標）は出来事から読む——押した部品の左上 ＋ 部品の中の位置。
        if (e is InputEventMouse mouse) _formMouseAt = (board ? _formBoard.GlobalPosition : _formHand.GlobalPosition) + mouse.Position;
        if (e is InputEventMouseButton { ButtonIndex: MouseButton.Left } mb)
        {
            if (mb.Pressed)
            {
                _formPressed = true; _formDragLive = false; _formPressAt = mb.GlobalPosition;
                _formPressSeat = board ? _formBoard.SlotAt(mb.Position) : -1;
                _formPressHand = board ? -1 : FormHandIndex(_formHand.IndexAt(mb.Position));
                if (_holdRelic is not null)
                {
                    // レリックを持っている: 押した駒に持たせる（前と同じ口）。何も無い所なら外す。
                    _formPressed = false;
                    if (_formPressSeat >= 0) FormSeatDown(_formPressSeat);
                    else if (_formPressHand >= 0) FormHandDown(_formPressHand);
                    else FormDeselect();
                }
            }
            else if (_formPressed)
            {
                bool dragged = _formDragLive;
                if (dragged) FormDrop();
                else if (_formPressSeat >= 0 && St.UnitAt(_selected, _formPressSeat) is not null) FormSelectSeat(_formPressSeat);
                else if (_formPressHand >= 0) FormSelectHand(_formPressHand);
                else FormDeselect();
                _formPressed = _formDragLive = false;
                _formPressSeat = _formPressHand = -1;
                if (dragged) { _formPreview = -1; _formSquadList.SetDrop(-1, -1); Refresh(); }
            }
        }
        else if (e is InputEventMouseMotion mm)
        {
            if (_formPressed && !_formDragLive && mm.GlobalPosition.DistanceTo(_formPressAt) > 12) FormDragStart();
            // 席の上: 引いていれば「そこに置いた場合」の矢印・引いていなければ、その駒の矢印を濃く。
            if (_formDragLive)
            {
                FormHover(_formBoard.GetGlobalRect().HasPoint(_formMouseAt) ? _formBoard.SlotAt(_formMouseAt - _formBoard.GlobalPosition) : -1);
                var (row, k) = _formSquadList.GetGlobalRect().HasPoint(_formMouseAt) ? _formSquadList.SpotAt(_formMouseAt - _formSquadList.GlobalPosition) : (-1, -1);
                _formSquadList.SetDrop(row, k);
            }
            else if (board) FormHover(_formBoard.SlotAt(mm.Position));
            if (_formPressed) return;
            // 触れている駒（何も選んでいないときだけ、駒の札に出す）。
            if (board) FormPeek(_formBoard.SlotAt(mm.Position) is >= 0 and var s ? St.UnitAt(_selected, s)?.Def ?? SeatsOf(_selected).GetValueOrDefault(s) : null, "");
            else
            {
                int i = FormHandIndex(_formHand.IndexAt(mm.Position));
                FormPeek(i < 0 ? null : i < St.Bench.Count ? St.Bench[i].Def : i - St.Bench.Count < St.FallenUnits.Count ? St.FallenUnits[i - St.Bench.Count].Def : null, "");
            }
        }
    }

    /// <summary>触れている席が替わった（持っていれば置いた場合の矢印・持っていなければその駒の矢印を濃く）。</summary>
    private void FormHover(int slot)
    {
        bool holding = _formDragLive && _holdRelic is null && FormHeldDef() is not null;
        int preview = holding ? slot : -1, hover = holding ? -1 : slot;
        if (preview == _formPreview && hover == _formHoverSeat) return;
        _formPreview = preview;
        _formHoverSeat = hover;
        if (FormShown) RefreshFormBoard();
    }

    /// <summary>席を押した（今の画面の「図の札を押した」と同じ口）。</summary>
    private void FormSeatDown(int slot)
    {
        _formFallen = -1;
        _formPeek = null;
        _formPreview = -1;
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

    /// <summary>押したまま引いて離した所で置く（席 ／ 手札 ／ 隊の一覧の丸）。どこでもなければ何もしない——持っていた駒は選んだまま残る。</summary>
    private void FormDrop()
    {
        if (!Holding) return;
        _enhancedHold = false;   // 強化した後でも、引いて離したら置く
        Vector2 at = _formMouseAt;
        if (_formBoard.GetGlobalRect().HasPoint(at))
        {
            int slot = _formBoard.SlotAt(at - _formBoard.GlobalPosition);
            if (slot >= 0 && !(_holdSlot == slot && _holdSquad == _selected)) FormSeatDown(slot);
        }
        else if (_formHand.GetGlobalRect().HasPoint(at) && _holdSlot >= 0)
        {
            int index = FormHandIndex(_formHand.IndexAt(at - _formHand.GlobalPosition));
            OnBenchPressed(index >= 0 && index < St.Bench.Count ? index : St.Bench.Count);
        }
        else if (_formSquadList.GetGlobalRect().HasPoint(at))
        {
            // 隊をまたいで移す: 隊の一覧の丸（席）の上で離す。行の上（丸の外）なら、その隊の空いている席のうち番号の若い席へ。
            var (row, k) = _formSquadList.SpotAt(at - _formSquadList.GlobalPosition);
            if (row >= 0)
            {
                int squad = _formSquadList.Lines[row].Squad;
                int seat = k >= 0 ? FormSquadList.SeatOrder[k] : -1;
                if (seat < 0)
                    foreach (int x in FormationRules.PlayableSlots)
                        if (!SeatsOf(squad).ContainsKey(x)) { seat = x; break; }
                if (seat < 0) ShowToast($"{St.Squads[squad].Label} に空いている席が無い（入れ替える駒の丸の上で離す）", UiKit.Muted, 3.0f);
                else if (_holdSlot >= 0 && _holdSquad == squad && _holdSlot == seat) { }
                else
                {
                    var before = RelationKeys();
                    bool ok = _holdBench >= 0 ? St.SwapWithBench(squad, seat, _holdBench) : St.SwapSeats(_holdSquad, _holdSlot, squad, seat);
                    if (!ok) ShowToast("その席へは入れられません（拠点にいる隊だけです）", EnemyColor, 3.0f);
                    else { NoteRelationChange(before); ClearHold(); }
                }
            }
        }
        _formPreview = -1;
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
            _formOffers.Hover(k);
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

    /// <summary>駒の札に出ている印の語（軸 → 役割の順・検査が読む）。</summary>
    internal List<string> FormCardTags { get; } = new();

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

    private int FormStarOf(UnitDef d) => St.Stage.Stars.On ? St.StarOf(St.Stage.Stars.BaseOf(d).Id).Star : 0;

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
            _formWasShown = true; _formSpent = false; _formGoldLast = St.Gold; _formFrames = 0; _formFallen = -1; _formPeek = null;
            _formPressed = _formDragLive = false; _formPreview = _formHoverSeat = -1; _formFoeShown = null;
        }
        if (St.Gold < _formGoldLast) _formSpent = true;
        _formGoldLast = St.Gold;
        _form.Visible = true;
        if (_formFallen >= St.FallenUnits.Count) _formFallen = -1;
        if (_holdRelic is not null || FormHeldDef() is null) _formPreview = -1;

        // ---- 隊の一覧: 1 隊 1 行・5 体の顔を席の順に（後衛 → 前衛）。空席は空の丸 ----
        var lines = new List<FormSquadList.Line>();
        for (int i = 0; i < St.Squads.Length && !St.IsLocked(i); i++)
        {
            Map11State.Squad q = St.Squads[i];
            var seats = q.Lost ? new Dictionary<int, UnitDef>() : SeatsOf(i);
            bool can = St.CanReform(i);
            var faces = FormSquadList.SeatOrder.Select(slot => seats.GetValueOrDefault(slot)).ToArray();
            lines.Add(new FormSquadList.Line(i, q.Label, q.Lost ? "全滅" : can ? $"{seats.Count}／{FormationRules.PlayableSlots.Length}" : "道の上", faces, i == _selected, !can, q.Lost));
        }
        _formSquadList.Set(lines);
        bool slotOpen = St.Stage.Gold.On && St.SquadCap < St.Squads.Length;
        _formSlot.Visible = slotOpen;
        if (slotOpen)
        {
            _formSlot.Text = $"＋ 隊の枠　金 {St.SlotPrice}";
            _formSlot.Disabled = !St.CanBuySlot;
            _formSlot.TooltipText = St.Stage.Gold.SlotFreePick ? "隊の枠を開ける（1 枚無料つき）" : "隊の枠を開ける";
        }

        RefreshFormBoard();

        // ---- 手札（倒れた駒は暗く・後ろに）。並び替えだけ——絞り込みはしない ----
        UnitDef? picked = _holdRelic is null ? FormHeldDef() : null;
        bool pickedFromSeat = picked is not null && _holdSlot >= 0;
        var order = Enumerable.Range(0, St.Bench.Count).ToList();
        if (_formSort == 1) order = order.OrderByDescending(i => FormStarOf(St.Bench[i].Def)).ThenBy(i => i).ToList();
        else if (_formSort == 2) order = order.OrderBy(i => St.Bench[i].Def.Name, StringComparer.Ordinal).ThenBy(i => i).ToList();
        else if (_formSort == 3) order = order.OrderBy(i => RoleRank(St.Bench[i].Def)).ThenBy(i => i).ToList();
        _formHandMap.Clear();
        var cards = new List<FormFaces.Card>();
        foreach (int i in order)
        {
            UnitState u = St.Bench[i];
            _formHandMap.Add(i);
            // 関係のある手札の駒: 席の駒を選んでいるとき、その駒が運ぶものを使う駒・その駒に運んでくる駒の縁が光る（隠しはしない）。
            cards.Add(new FormFaces.Card(u.Def, Map11FormHints.ShortName(u.Def.Name), false, _holdBench == i, FormStarOf(u.Def), u.Relic is not null, pickedFromSeat && Map11Carry.Related(picked!, u.Def), RoleMarkOf(u.Def).Mark, RoleMarkOf(u.Def).Color, TagTip(RoleOf(u.Def))));
        }
        for (int k = 0; k < St.FallenUnits.Count; k++)
        {
            UnitState f = St.FallenUnits[k];
            _formHandMap.Add(St.Bench.Count + k);
            cards.Add(new FormFaces.Card(f.Def, Map11FormHints.ShortName(f.Def.Name), true, _formFallen == k, FormStarOf(f.Def), false, false, RoleMarkOf(f.Def).Mark, RoleMarkOf(f.Def).Color, TagTip(RoleOf(f.Def))));
        }
        _formHand.Set(cards);
        _formHandTitle.Text = $"手札 {St.Bench.Count}" + (St.FallenUnits.Count > 0 ? $"　倒れた {St.FallenUnits.Count}" : "");
        _formSortButton.Text = $"並び: {FormSortNames[_formSort]}";

        // ---- 金の札: 「金 n・あと k 回」（呼ぶ・強化のどちらかができる回数） ----
        GoldRule g = St.Stage.Gold;
        _formGold.Visible = g.On;
        _formGoldNum.Text = $"金 {St.Gold}";
        int times = FormGoldTimes();
        _formGoldUses.Text = times > 0 ? $"あと {times} 回" : "";

        // ---- 仲間を呼ぶ: 縦長のカード ／ レリック ----
        bool relicOn = St.Stage.Relic.On;
        if (!relicOn) _formTab = 0;
        if (!g.On && relicOn) _formTab = 1;
        int relicCount = St.RelicHand.Count + RelicCatalog.All.Count(info => St.RelicHolder(info.Id) is not null);
        _formTabRelic.Visible = relicOn;
        _formTabRelic.Text = _formTab == 1 ? "呼ぶ候補へ" : $"レリック {relicCount}";
        _formTabRelic.Modulate = _holdRelic is not null ? new Color(1.0f, 0.90f, 0.62f) : Colors.White;
        _formCallBox.Visible = _formTab == 0 && g.On;
        _formRelicBox.Visible = _formTab == 1 && relicOn;
        var offers = new List<FormCallCards.Card>();
        for (int k = 0; k < St.Offers.Count; k++)
        {
            UnitDef d = St.Offers[k];
            var (mark, tint) = AxisMarkOf(d);
            string price = St.FreePicks > 0 ? "無料" : $"金 {St.RecruitPrice}";
            offers.Add(new FormCallCards.Card(d, Map11FormHints.ShortName(d.Name), (St.Stackable(d) ? "重ね " : "") + price, St.CanRecruit(k), mark, tint, Map11UnitLines.Plus(d),
                RoleMarkOf(d).Mark, RoleMarkOf(d).Color, TagTip(d.Tags.FirstOrDefault(t => AxisMarks.ContainsKey(t)) ?? ""), TagTip(RoleOf(d))));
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

    /// <summary>
    /// 編成の列（5 席・矢印・列の札・ひとこと）を引き直す。
    /// 駒を持って席に触れているあいだは「そこに置いた場合」の並びと矢印（置く駒は薄い顔で出す）。それ以外は今の並びで、矢印は薄く——触れている駒の矢印だけ濃く。
    /// </summary>
    private void RefreshFormBoard()
    {
        Map11State.Squad s = St.Squads[_selected];
        bool canReform = St.CanReform(_selected) && !St.Finished;
        var seatDefs = SeatsOf(_selected);
        UnitDef? held = _holdRelic is null ? FormHeldDef() : null;
        int from = _holdSlot >= 0 && _holdSquad == _selected ? _holdSlot : -1;
        bool placing = held is not null && canReform && _formDragLive;   // 引いているあいだだけ「置く」の見せ方（選んだだけでは席は光らない）
        int preview = placing ? _formPreview : -1;
        bool heldFromHand = held is not null && _holdBench >= 0;

        // 席の駒（今の並び）。置いた場合を見せているあいだは、席を入れ替えた姿にする。
        var units = new List<(int Slot, UnitDef Def, int Hp, int Max, bool Alive, bool Relic)>();
        if (s.Units is { } list)
            foreach (UnitState u in list.Where(u => !u.Def.Traits.Contains(TraitId.Ephemeral) && u.Slot < FormationRules.PlayableSlotCount).OrderBy(u => u.Slot))
                units.Add((u.Slot, u.Def, Math.Max(0, u.Hp), Math.Max(1, u.MaxHp), u.IsAlive, u.Relic is not null));
        else if (!s.Lost)
            foreach ((int slot, UnitDef def) in s.Def.F.Occupied())
                units.Add((slot, def, def.MaxHp, Math.Max(1, def.MaxHp), true, false));

        var seats = new List<FormBoard.Seat>();
        Dictionary<int, UnitDef> shownDefs = seatDefs;
        if (preview >= 0 && held is not null)
        {
            shownDefs = Map11FormHints.After(seatDefs, held, preview, from);
            foreach (var u in units)
            {
                int slot = u.Slot;
                if (from >= 0 && u.Slot == from) slot = preview;                 // 持っている駒（同じ隊の席から）
                else if (u.Slot == preview) { if (from < 0) continue; slot = from; }   // 置く先にいた駒: 入れ替えなら元の席へ・手札からなら出ていく
                seats.Add(new FormBoard.Seat(slot, u.Def, u.Hp, u.Max, u.Alive, FormStarOf(u.Def), u.Relic, Ghost: from >= 0 && u.Slot == from));
            }
            if (from < 0) seats.Add(new FormBoard.Seat(preview, held, held.MaxHp, Math.Max(1, held.MaxHp), true, FormStarOf(held), false, Ghost: true));
        }
        else
            foreach (var u in units)
                seats.Add(new FormBoard.Seat(u.Slot, u.Def, u.Hp, u.Max, u.Alive, FormStarOf(u.Def), u.Relic,
                    Lit: heldFromHand && u.Alive && Map11Carry.Related(held!, u.Def)));   // 手札の駒を選ぶと、隊の中で関係のある席の駒が光る

        var flows = Map11Carry.Flows(shownDefs);
        // 濃くする矢印: 置いた場合を見せていればその席・そうでなければ触れている席・無ければ選んでいる駒の席。
        int focus = preview >= 0 ? preview : placing ? -1 : _formHoverSeat >= 0 ? _formHoverSeat : from;
        var rowMarks = held is null ? new List<(Row, string)>() : Map11Carry.RowsOf(held).Select(r => (r.Row, r.Word)).ToList();
        _formBoard.Set(seats.OrderBy(x => x.Slot).ToList(), flows, focus, preview >= 0 ? -1 : from, canReform, placing, rowMarks);
        // 矢印が替わったら、「活きる」矢印の使う駒の顔を 1 回光らせる。
        string key = focus + "|" + string.Join(";", flows.Select(Map11FormHints.Key));
        if (key != _formFlowKey) { _formFlowKey = key; _formBoard.FlashUsers(_clock3d); }

        // ---- 隊の名前と、ひとこと（「活きる」矢印があれば受けて使う側の駒が・無ければ先頭の駒が 1 行・仮の文） ----
        _formBoardTitle.Text = $"{s.Label} 編成 {seatDefs.Count}／{FormationRules.PlayableSlots.Length}";
        var (sayKey, speaker, say) = Map11FormHints.SquadLine(shownDefs);
        _formSayKey = sayKey;
        _formSay.Text = say.Length > 0 && speaker >= 0 ? $"{Map11FormHints.ShortName(shownDefs[speaker].Name)}「{say}」" : "　";
        _formSay.SelfModulate = say.Length > 0 ? Colors.White : Colors.Transparent;
    }

    /// <summary>金で あと何回使えるか（呼ぶ・強化のどちらかができる回数 ＝ 無料の枚数 ＋ 金 ÷ いちばん安い使い道）。押せるかどうかは `Map11State` に聞くだけ。</summary>
    internal int FormGoldTimes()
    {
        if (!St.Stage.Gold.On || !St.CanTrade) return 0;
        var prices = new List<int>();
        if (St.Offers.Count > 0 && St.RecruitPrice > 0) prices.Add(St.RecruitPrice);
        if (St.Stage.Stars.EnhancePrice > 0)
        {
            var mine = St.Squads.Where(q => St.CanReform(q.Index) && q.Units is not null).SelectMany(q => q.Units!).Where(u => u.IsAlive).Concat(St.Bench).Concat(St.FallenUnits);
            if (mine.Any(u => St.EnhanceBlock(u) is null or "金が足りない")) prices.Add(St.EnhancePrice);
        }
        return (St.Offers.Count > 0 ? St.FreePicks : 0) + (prices.Count > 0 ? St.Gold / prices.Min() : 0);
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
    // 駒の札（触れると一時表示・押すと固定）
    // =================================================================================

    private enum FormCardKind { None, Hand, Seat, Fallen, Peek }

    /// <summary>駒の札に出ている駒（検査が読む）。</summary>
    internal UnitDef? FormCardUnit { get; private set; }
    internal string FormCardMinus { get; private set; } = "";
    internal string FormCardPlus { get; private set; } = "";
    internal string FormCardStats { get; private set; } = "";
    internal string FormCardEnhance { get; private set; } = "";
    internal bool FormCardPinned { get; private set; }
    internal Button? FormEnhanceButton { get; private set; }

    /// <summary>強化すると何が変わるか（今 → 強化後の数値・☆が上がらない 1 枚なら、次の☆の数値と残りの枚数）。数値は `StarRule` から引くだけ。</summary>
    private string FormEnhanceLine(UnitDef def)
    {
        StarRule rule = St.Stage.Stars;
        if (!rule.On || rule.EnhancePrice <= 0) return "";
        UnitDef b = rule.BaseOf(def);
        StarState now = St.StarOf(b.Id);
        if (now.Star >= rule.Max) return $"☆{rule.Max}（これ以上は強化できない）";
        StarState after = rule.Add(now);
        UnitDef cur = rule.Def(def, now.Star), next = rule.Def(def, now.Star + 1);
        string nums = $"HP {cur.MaxHp}→{next.MaxHp}　攻 {cur.Attack}→{next.Attack}" + (next.Speed != cur.Speed ? $"　速 {cur.Speed}→{next.Speed}" : "");
        return after.Star > now.Star ? $"強化で ☆{now.Star}→☆{after.Star}　{nums}"
            : $"強化 あと {rule.NeedAt(now.Star) - now.Pips} 回で ☆{now.Star + 1}　{nums}";
    }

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
        FormCardMinus = FormCardPlus = FormCardStats = FormCardEnhance = "";
        FormCardPinned = unit is not null;
        foreach (Node child in _formCardBody.GetChildren()) { _formCardBody.RemoveChild(child); child.QueueFree(); }
        foreach (Node child in _formCardSide.GetChildren()) { _formCardSide.RemoveChild(child); child.QueueFree(); }
        FormMoreButton = null;
        FormCardFull = "";
        if (def is null || kind == FormCardKind.None) { _formCard.Visible = false; _formMore = false; _formCardLast = null; return; }
        if (!ReferenceEquals(def, _formCardLast)) { _formCardLast = def; _formMore = false; }   // 駒が替わったら「くわしく」は畳む
        _formCard.Visible = true;
        _formArt.SetUnit(def);
        _formArt.Visible = _formArt.HasArt;
        _formCardTop.Visible = !_formMore;
        float inner = FormCardWide - 24;

        // 名前（二つ名つき）と☆
        var nameRow = new HBoxContainer();
        nameRow.AddThemeConstantOverride("separation", 6);
        Label name = UiKit.Text(def.Name, def.Name.Length > 8 ? 15 : 18, Colors.White);
        name.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        name.ClipText = true;
        nameRow.AddChild(name);
        string star = unit is not null ? St.StarText(unit.Def) : St.Stage.Stars.On ? "☆1" : "";
        if (star.Length > 0) nameRow.AddChild(UiKit.Text(star, 14, Color.FromHtml("#ffd874")));

        // HP ／ 攻撃 ／ 速さ
        FormCardStats = $"HP {(unit is not null ? $"{Math.Max(0, unit.Hp)}／{unit.MaxHp}" : def.MaxHp.ToString())}　攻撃 {def.Attack}　速さ {def.Speed}";
        // 強化すると何が変わるか（今 → 強化後）。
        FormCardEnhance = kind == FormCardKind.Peek && unit is null && _formPeekNote.Length > 0 ? "" : FormEnhanceLine(def);
        Label Side(string text, int size, Color color)
        {
            Label l = UiKit.Text(text, size, color);
            l.AutowrapMode = TextServer.AutowrapMode.Arbitrary;
            l.CustomMinimumSize = new Vector2(_formArt.Visible ? inner - 104 : inner, 0);
            return l;
        }
        // 軸の印（丸）と役割の印（四角）。触れると語の 1 行が出る（固定した札で）。
        var marks = new HBoxContainer();
        marks.AddThemeConstantOverride("separation", 5);
        FormCardTags.Clear();
        Label Chip(string mark, Color tint, string tag, bool round)
        {
            Label l = UiKit.Text(mark, 12, tint.Lightened(0.2f));
            l.HorizontalAlignment = HorizontalAlignment.Center;
            l.CustomMinimumSize = new Vector2(22, 22);
            l.AddThemeStyleboxOverride("normal", new StyleBoxFlat
            {
                BgColor = new Color(0.05f, 0.06f, 0.08f, 0.95f), BorderColor = tint,
                BorderWidthLeft = 2, BorderWidthRight = 2, BorderWidthTop = 2, BorderWidthBottom = 2,
                CornerRadiusTopLeft = round ? 11 : 2, CornerRadiusTopRight = round ? 11 : 2, CornerRadiusBottomLeft = round ? 11 : 2, CornerRadiusBottomRight = round ? 11 : 2,
            });
            l.MouseFilter = Control.MouseFilterEnum.Stop;
            l.TooltipText = TagTip(tag);
            FormCardTags.Add(tag);
            return l;
        }
        foreach (string tag in def.Tags)
            if (AxisMarks.TryGetValue(tag, out var am)) marks.AddChild(Chip(am.Mark, Color.FromHtml(am.Color), tag, round: true));
        if (RoleOf(def) is { Length: > 0 } role) marks.AddChild(Chip(RoleMarks[role].Mark, Color.FromHtml(RoleMarks[role].Color), role, round: false));
        if (!_formMore)
        {
            _formCardSide.AddChild(nameRow);
            if (marks.GetChildCount() > 0) _formCardSide.AddChild(marks); else marks.QueueFree();
            _formCardSide.AddChild(Side(FormCardStats.Replace("　攻撃", "\n攻撃"), 13, UiKit.Ink));
            if (FormCardEnhance.Length > 0) _formCardSide.AddChild(Side(FormCardEnhance.Replace("　HP ", "\nHP "), 12, Color.FromHtml("#ffd874")));
            if (kind == FormCardKind.Peek && _formPeekNote.Length > 0) _formCardSide.AddChild(Side(_formPeekNote, 13, GoldColor));
        }
        else
        {
            _formCardBody.AddChild(nameRow);
            marks.QueueFree();
        }

        // マイナス（赤）とプラス（青）は要約 1 行ずつ（`story/unit_lines.txt`・無ければ全文の頭 20 字）。全文は「くわしく」の奥。
        FormCardMinus = Map11UnitLines.Minus(def);
        FormCardPlus = Map11UnitLines.Plus(def);
        Label Wrapped(string text, Color color, bool wrap)
        {
            Label l = UiKit.Text(text, 12, color);
            if (wrap) l.AutowrapMode = TextServer.AutowrapMode.Arbitrary; else l.ClipText = true;
            l.CustomMinimumSize = new Vector2(wrap ? inner - 12 : inner, 0);
            return l;
        }
        if (!_formMore)
        {
            if (FormCardMinus.Length > 0) _formCardBody.AddChild(Wrapped("－ " + FormCardMinus, Color.FromHtml("#ff9d93"), false));
            if (FormCardPlus.Length > 0) _formCardBody.AddChild(Wrapped("＋ " + FormCardPlus, Color.FromHtml("#9cd0ff"), false));
            if (unit?.Relic is TraitId has) _formCardBody.AddChild(Wrapped("◆ " + RelicCatalog.Info(has).Name, Color.FromHtml("#ffd24a"), false));
        }
        else
        {
            // 全文（札の大きさは変えない——上の段の立ち絵と入れ替えて、札の中で送る）。
            var texts = new VBoxContainer();
            texts.AddThemeConstantOverride("separation", 5);
            if (def.MinusText.Length > 0) texts.AddChild(Wrapped("－ " + def.MinusText, Color.FromHtml("#ff9d93"), true));
            if (def.PlusText.Length > 0) texts.AddChild(Wrapped("＋ " + def.PlusText, Color.FromHtml("#9cd0ff"), true));
            if (unit?.Relic is TraitId held) texts.AddChild(Wrapped("◆ " + RelicLine(held), Color.FromHtml("#ffd24a"), true));
            FormCardFull = def.MinusText + "\n" + def.PlusText;
            var scroll = new ScrollContainer { CustomMinimumSize = new Vector2(inner, 136), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
            scroll.AddChild(texts);
            _formCardBody.AddChild(scroll);
        }

        // ボタンの段: 「くわしく ／ たたむ」は、押して固定した駒にだけ出す（触れただけの札には、マウスを載せられない）。
        if (unit is null || !_reform) return;
        var buttons = new HBoxContainer();
        buttons.AddThemeConstantOverride("separation", 6);
        Button Add(string text, Color accent, Action act, string? why = null)
        {
            Button b = UiKit.ActionButton(text, accent);
            b.CustomMinimumSize = new Vector2(0, 32);
            b.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            b.AddThemeFontSizeOverride("font_size", 14);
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
            FormEnhanceButton = Add($"強化 金 {St.EnhancePrice}", GoldColor, () => PressEnhance(target), St.EnhanceBlock(target));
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
            Add("下げる", UiKit.Muted, () =>
            {
                OnBenchPressed(St.Bench.Count);
                // 下げた駒は選んだまま（手札の中で）——続けて強化 ／ 売るができる。
                int now = St.Bench.IndexOf(target);
                if (now >= 0) { ClearHold(); _holdBench = now; Refresh(); }
            });
        if (kind == FormCardKind.Fallen)
        {
            int index = _formFallen;
            Add($"呼び戻す 金 {St.Stage.Gold.Revive}", UiKit.Hurt, () =>
            {
                if (!St.Revive(index)) return;
                ShowToast($"{target.Def.Name} を呼び戻した（金 −{St.Stage.Gold.Revive}）", GoldColor, 3.0f);
                _formFallen = -1;
                Refresh();
            }, St.CanRevive(index) ? null : St.AliveAnywhere(target.Def) ? "同じ駒が生きている" : "金が足りない");
        }
        if (target.Relic is TraitId cur && St.CanEquip(target))
            Add("◆ 外す", UiKit.Muted, () => { if (St.UnequipRelic(target)) { ShowToast($"「{RelicCatalog.Info(cur).Name}」を外した", UiKit.Muted, 2.5f); Refresh(); } });
        if (def.MinusText.Length + def.PlusText.Length > 0)
        {
            Button more = Add(_formMore ? "たたむ" : "くわしく", UiKit.Faint, () => { _formMore = !_formMore; RefreshFormCard(); });
            more.SizeFlagsHorizontal = Control.SizeFlags.ShrinkEnd;
            more.CustomMinimumSize = new Vector2(76, 32);
            FormMoreButton = more;
        }
        _formCardBody.AddChild(buttons);
    }

    // =================================================================================
    // 毎フレーム（光の脈・出来事の 1 行・金の札の光・盤の上の輪・敵の旗の中身）
    // =================================================================================

    /// <summary>検証の層（F3）にだけ出す 1 行（第484期 追記 1）: 「活きる」の印の表は仮。遊ぶ画面には出さない。編成の札が出ていないあいだは空。</summary>
    internal static string FormDebugNote { get; private set; } = "";

    private void ProcessForm3D(float delta)
    {
        if (_form is null) return;
        bool shown = _form.Visible && _reform && Form3DOn;
        FormDebugNote = shown
            ? $"編成の札: 「活きる」の印は仮の表（`Map11Carry.Users`・{Map11Carry.Users.Sum(kv => kv.Value.Length)} 行・説明文から手で分けた・戦闘では未確認）　要約の文 {Map11UnitLines.Lines.Count} 体（`{Map11UnitLines.File}`）"
            : "";
        bool ring = shown && _map3d is not null && !CoverShown && _selected >= 0 && _selected < St.Squads.Length && !St.Squads[_selected].Lost && !St.IsLocked(_selected);
        if (_ringForm is not null) _ringForm.Visible = ring;
        if (!shown) { _formGhost.Visible = false; _formFoeTip.Visible = false; FormGoldGlow = false; return; }

        _formBoard.Beat(_clock3d);
        string toast = _toastClock > 0 ? ShortToast(_toast.Text) : "";
        if (_formToast.Text != toast)
        {
            _formToast.Text = toast;
            _formToast.AddThemeColorOverride("font_color", _toast.GetThemeColor("font_color"));
        }

        // 金の札: 金が 8 以上あり、使いどころがあるのに、この札を開いてから 1 つも使っていなければ光る。
        FormGoldGlow = St.Stage.Gold.On && St.Gold >= 8 && !_formSpent && FormGoldTimes() > 0;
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

        // ---- 視点: 札が下 40% を使うので、見ていた所を画面の上 60% の真ん中へ寄せる（開いて 3 フレーム目に 1 度・閉じたら戻す）。 ----
        if (++_formFrames == 3 && _cam3d is not null && _formCamShift == Vector3.Zero)
        {
            Vector3 focus = _cam3d.Focus;
            float perUnit = _camera.UnprojectPosition(focus + Vector3.Back).Y - _camera.UnprojectPosition(focus).Y;
            if (Mathf.Abs(perUnit) > 0.5f)
            {
                _cam3d.FocusOn(focus + Vector3.Back * (GetViewport().GetVisibleRect().Size.Y * FormShare / 2f / perUnit), snap: true);
                _formCamShift = _cam3d.Focus - focus;   // 動ける範囲で止まった分だけ覚える
            }
        }

        ProcessFormFoeTip();

        // ---- 盤の上: いま組んでいる隊の足元に青い輪。 ----
        if (!ring) return;
        Vector3 at = ClashPos(null, _selected);
        _ringForm ??= ClashRing(Color.FromHtml("#3d8bff"));
        float pulse = 1f + 0.06f * Mathf.Sin(_clock3d * 5f);
        _ringForm.GlobalPosition = at + new Vector3(0, 0.34f, 0);
        _ringForm.Scale = new Vector3(pulse, 1, pulse);
    }

    /// <summary>検査が「触れている」ことにする敵（本物のマウスが無い検査のため・見た目だけ）。</summary>
    internal Map11State.Node? FormFoeHover;
    /// <summary>敵の旗の中身が出ているか・何体出ているか（検査が読む）。</summary>
    internal int FormFoeTipCount => _formFoeTip.Visible ? _formFoeTipRow.GetChildren().OfType<UnitFaceIcon>().Count() : 0;

    /// <summary>編成のあいだ、敵の旗に触れると中身（顔と数）を出す。盤は読むだけ。</summary>
    private void ProcessFormFoeTip()
    {
        Map11State.Node? over = FormFoeHover;
        Vector2 mouse = GetViewport().GetMousePosition();
        Rect2 box = default;
        if (!CoverShown && !FormRect.HasPoint(mouse) && !FormCardRect.HasPoint(mouse) || over is not null)
            foreach (var pick in _mapPicks)
            {
                if (pick.Foe is not { Cleared: false } foe || !_pieces3d.TryGetValue(pick.Marker, out Map3DPiece? piece) || !piece.Shown) continue;
                Rect2 r = piece.ScreenRect(_camera);
                if (over is not null ? ReferenceEquals(over, foe) : r.Grow(10).HasPoint(mouse)) { over = foe; box = r; break; }
            }
        if (over is null || box.Size == Vector2.Zero) { _formFoeTip.Visible = false; _formFoeShown = null; return; }
        if (!ReferenceEquals(_formFoeShown, over))
        {
            _formFoeShown = over;
            foreach (Node child in _formFoeTipRow.GetChildren()) { _formFoeTipRow.RemoveChild(child); child.QueueFree(); }
            var alive = St.PeekFoe(over).Where(u => u.IsAlive).OrderBy(u => u.Slot).ToList();
            _formFoeTipRow.AddChild(UiKit.Text(over.IsHero ? "勇者" : over.Def.Name, 15, Color.FromHtml("#ffb3a6")));
            foreach (var g in alive.GroupBy(u => u.Def.Id))
            {
                var face = new UnitFaceIcon { CustomMinimumSize = new Vector2(38, 38), MouseFilter = Control.MouseFilterEnum.Ignore };
                face.SetUnit(g.First().Def, enemy: true);
                _formFoeTipRow.AddChild(face);
                if (g.Count() > 1) _formFoeTipRow.AddChild(UiKit.Text($"×{g.Count()}", 15, UiKit.Ink));
            }
        }
        _formFoeTip.Visible = true;
        _formFoeTip.ResetSize();
        Vector2 size = _formFoeTip.Size, view = UiViewSize;
        Vector2 at = new((box.GetCenter().X / _uiScale) - size.X / 2, box.End.Y / _uiScale + 6);
        _formFoeTip.Position = new Vector2(Mathf.Clamp(at.X, 6, view.X - size.X - 6), Mathf.Clamp(at.Y, 6, view.Y * (1f - FormShare) - size.Y - 6));
    }

    /// <summary>札の部品の四角（画面の座標・検査が重なりと収まりを見る）。</summary>
    internal List<(string Name, Rect2 Rect)> FormParts()
    {
        var parts = new List<(string, Rect2)>
        {
            ("隊の一覧", Scaled(_formSquadList.GetGlobalRect())), ("編成", Scaled(_formBoard.GetGlobalRect())), ("手札", Scaled(_formHand.GetGlobalRect())),
        };
        if (_formGold.Visible) parts.Add(("金の札", Scaled(_formGold.GetGlobalRect())));
        if (_formCallBox.Visible) parts.Add(("呼ぶカード", Scaled(_formOffers.GetGlobalRect())));
        if (_formRelicBox.Visible) parts.Add(("レリック", Scaled(_formRelicBox.GetGlobalRect())));
        parts.Add(("出撃", Scaled(_formGo.GetGlobalRect())));
        return parts;
    }
}
