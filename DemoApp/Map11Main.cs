using BattleCore;
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// =====================================================================================
// 検証用マップ 1-1 の画面（第169期）
//
// **判定は1つも持たない。** 進行の規則は `Map11State` にあり、この画面は
// 「どの隊をどの道へ送るか」を受け取って `Map11Session` を叩くだけ。
//
// 見た目は最小（板とラベルと数字）。演出・アセットは別担当なので `DemoApp/assets/` は触らない。
//
// 既存の自由移動の作戦マップ（`CampaignMain.tscn`）は**壊していない**——別のシーンで、
// `--campaign-*` の各スモークからは今までどおり入れる。
// =====================================================================================

public partial class Map11Main : Node3D
{
    private static readonly Color PlayerColor = Color.FromHtml("#55d5b8");
    private static readonly Color EnemyColor = Color.FromHtml("#e96951");
    private static readonly Color GoldColor = Color.FromHtml("#f1c96b");
    private static readonly Color DeadColor = Color.FromHtml("#6d7370");

    /// <summary>
    /// マスの位置（第438期）。<b>出どころは盤 <see cref="MapGraph"/> の <c>Pos</c> の1本</b>
    /// ——第437期の <c>BasePos</c> ／ <c>NodePos</c> ／ <c>CellPos</c> ／ <c>PortalPos</c> と同じ値を
    /// <see cref="MapGraph.Build11"/> が持つ（北の道が奥（-Z）、南の道が手前（+Z）、敵の拠点は北と南の真ん中）。
    /// </summary>
    private static Vector3 PosOf(int cellId)
    {
        if (_layout3d is { } table) return table.PosOf(cellId);   // 3D のジオラマ: ステージごとの表（`Map3DLayout`）
        var (x, z) = St.Graph[cellId].Pos;
        return new Vector3(x, 0, z);
    }

    /// <summary>拠点。左端（第170期に左のパネルが横に広がったので、拠点をその右へ寄せた）。</summary>
    private static Vector3 BasePos => PosOf(St.Graph.Home);

    /// <summary>
    /// 敵の拠点（ワープポータル・第177期 §2）。<b>北と南はここで合流する</b>ので、
    /// 道ではなく<b>その真ん中</b>に置く（`Map11State.PortalFoe` が道をまたいで数えるのと同じ形）。
    /// </summary>
    private static Vector3 PortalPos => PosOf(St.Graph.Portal);

    /// <summary>
    /// 盤の上で重なる駒をずらす（拠点・敵の拠点は複数の隊が同じ1点に立つ）。
    /// <b>文字を大きくしたぶんだけ間隔も広げる</b>（第177期）——広げないと3 隊の札が重なる。
    /// </summary>
    private static Vector3 Stack(Vector3 at, int index)
        => at + new Vector3(0.6f, 0, (index - 1) * 3.6f * _labelScale - 0.4f);

    private Camera3D _camera = null!;
    private Label3D _homeLabel = null!;
    private readonly List<Marker> _squadMarkers = new();
    private readonly List<Marker> _nodeMarkers = new();

    private BoxContainer _squadList = null!;
    private VBoxContainer _roadList = null!;
    private Label _headline = null!;
    private Label _toast = null!;

    // ---- 第174期 部B: 作戦ターン ／ 第175期 §1-2: 行き先指定 ----

    /// <summary>
    /// 時計の ▶／⏸（第439期）。<b>時計を切ったとき</b>（<see cref="Map11Clock.On"/> が偽）だけは
    /// 第175期の「▶ 進める」と同じく<b>何かが起きるまで</b>作戦ターンを一気に回す。
    /// </summary>
    private Button _run = null!;
    /// <summary>
    /// 時計の速さ 1×／2×（第439期）。<b>第440期 §4-1 から札を 2 枚並べ、今の速さの方を光らせる</b>
    /// （第439期の観察ログ「デフォルトがどっちだったかもわからない」——札 1 枚では状態か行き先か読めなかった）。
    /// </summary>
    private Button _speed1 = null!, _speed2 = null!;
    /// <summary>盤の上の「刻 n」と次の刻までの目盛り（第439期）。</summary>
    private Label _clockLabel = null!;
    private ProgressBar _clockGauge = null!;
    /// <summary>1 作戦ターンだけ進める（慣れた人・検証用。第174期の口をそのまま残す）。</summary>
    private Button _advanceTurn = null!;
    private Label _orderHint = null!;

    /// <summary>
    /// 盤の上の行き先の札（拠点 ＋ 道 × マス）。<b>隊を押してからここを押すと行き先が決まる</b>
    /// ——第174期の命令ボタン列（北へ進む／南へ進む／戻る／休む／待つ）はこれに置き換えた。
    /// </summary>
    private readonly List<DestButton> _destButtons = new();
    /// <summary>隊 → 行き先の矢印（隊ごとに1本）。</summary>
    private readonly List<Arrow> _arrows = new();
    /// <summary>敵の経路の矢印（第440期 §3-2）。次の前進で動く敵部隊 1 つに 1 本・要るだけ足す。</summary>
    private readonly List<Arrow> _foeArrows = new();
    /// <summary>予備隊の行き先の経路（拠点まで）の矢印（第441期 §3）。</summary>
    private readonly List<Arrow> _reserveArrows = new();
    /// <summary>自動で回している最中か。</summary>
    private bool _running;
    /// <summary>最初の引き直しだけは滑らせない（戦闘から戻ってきた直後に盤が動いて見えるため）。</summary>
    private bool _firstRefresh = true;
    private Control _interceptOverlay = null!;
    private Label _interceptTitle = null!;
    private VBoxContainer _interceptList = null!;
    /// <summary>道の上の空きマスの板（位置を教えるためだけの物）。</summary>
    private readonly List<Marker> _cellMarkers = new();

    // ---- 第177期 §2: 敵の拠点（ワープポータル） ----

    /// <summary>敵の拠点の板。<b>湧くまでの残りと、制圧したかを出す。</b></summary>
    private Marker _portalMarker = null!;
    /// <summary>中間拠点の砦の印（第444期 §0-1・マス・台・名札）。<b>持ち主で色を変えるだけ</b>（取り合いの判定は `Map11State.UpdateOutposts`）。</summary>
    private readonly List<(int Cell, Label3D Name)> _outpostMarks = new();
    /// <summary>拠点どうしを結ぶ点線（<b>制圧してから</b>出す＝ワープできる道）。</summary>
    private readonly List<MeshInstance3D> _warpDashes = new();
    /// <summary>湧いた敵部隊の板（足りなくなったら増やす）。</summary>
    private readonly List<Marker> _spawnMarkers = new();

    private VBoxContainer _squadDetail = null!;
    private VBoxContainer _foeDetail = null!;
    private VBoxContainer _history = null!;

    // ---- 第171期 部A: 配置の図 ----
    private SeatDiagram _squadDiagram = null!;
    private SeatDiagram _foeDiagram = null!;
    /// <summary>図の下に<b>常時</b>出す「この隊の関係」（第174期 部A #1・#4）。</summary>
    private VBoxContainer _squadSummary = null!;
    private VBoxContainer _squadFocus = null!;
    private VBoxContainer _foeFocus = null!;
    private Control _squadDetailBox = null!;
    private Control _foeDetailBox = null!;
    private Button _squadMore = null!;
    private Button _foeMore = null!;

    /// <summary>図で選んでいる席（-1 ＝ なし）。<b>隊／部隊を替えたら外す。</b></summary>
    private int _squadPick = -1;
    private int _foePick = -1;

    // ---- 第172期 部A: 拠点での組み直し ----

    /// <summary>組み直しの最中か。<b>拠点にいる隊だけ</b>（判定は `Map11State.CanReform`）。</summary>
    private bool _reform;

    /// <summary>つまんでいる駒。席のときは（隊, 席）、控えのときは番号。どちらも -1 ＝ 何も持っていない。</summary>
    private int _holdSquad = -1;
    private int _holdSlot = -1;
    private int _holdBench = -1;

    private bool Holding => _holdSlot >= 0 || _holdBench >= 0;
    /// <summary>
    /// 第467期 §2: つまんだ駒を強化した直後か。<b>真なら次の 1 押しは入れ替えではなく「押した駒を選び直す」</b>（第465期の観察ログ (6)・
    /// 強化してもつまみが残り、次に押した駒と入れ替わっていた）。つまみが変われば偽に戻る（<see cref="ClearHold"/>）。
    /// </summary>
    private bool _enhancedHold;

    private ScrollContainer _leftScroll = null!;
    private Button _reformButton = null!;
    private Button _resetButton = null!;
    /// <summary>第177期 §3 —— 「既定の3隊で始める」（<b>組み始める前だけ</b>出す逃げ道）。</summary>
    private Button _defaultButton = null!;
    /// <summary>同・手札の見出し（「控えの駒」と「手札」で言葉が変わる）。</summary>
    private Label _benchTitle = null!;
    private VBoxContainer _benchList = null!;
    private Label _reformHint = null!;

    /// <summary>右のパネルで中身を開いている敵の区画（道, 番号）。既定は北の 1 戦目。</summary>
    /// <summary>
    /// <b>第177期に区画そのものへ変えた</b>——湧いた部隊（<see cref="Map11State.Spawns"/>）は
    /// <c>St.Nodes[道][番号]</c> では引けないため（道と番号の組では一意にならない）。
    /// </summary>
    private Map11State.Node? _foeView;

    /// <summary>右のパネルが開いている区画（既定は北の 1 戦目）。</summary>
    private Map11State.Node FoeView => _foeView ??= St.Nodes[0][0];

    /// <summary>右のパネルの中身を差し替える（<b>札の選択は外す</b>——前の部隊の席が残ると読み違える）。</summary>
    private void ShowFoe(Map11State.Node node)
    {
        if (!ReferenceEquals(_foeView, node)) _foePick = -1;
        _foeView = node;
    }

    private Control _encounterOverlay = null!;
    private Label _encounterTitle = null!;
    private RichTextLabel _encounterBody = null!;

    private Control _resultOverlay = null!;
    /// <summary>
    /// 組み終わっていない隊の確認（第440期 §4-2）。<b>1 通しに 1 度だけ</b>出す
    /// ——「このまま出る」を選んだ通しは <see cref="_incompleteOk"/> に覚え、二度と聞かない（シーンが作り直されても）。
    /// </summary>
    private Control _confirmOverlay = null!;
    private Label _confirmBody = null!;
    private System.Action? _confirmGo;
    private static Map11State? _incompleteOk;
    private Label _resultTitle = null!;
    private Label _resultBody = null!;

    private int _selected;
    private float _toastClock;
    private readonly List<Button> _squadButtons = new();

    private static Map11State St => Map11Session.State!;

    // =================================================================================
    // 組み立て
    // =================================================================================

    public override void _Ready()
    {
        Chapter1.ReadPlayRuleArg(OS.GetCmdlineUserArgs());   // 第474期: `--chapter1-rule=V474`（まだ既定にしていない版の 1 章を遊ぶ・無ければ何もしない）
        // 第440期: `--map-stage=1-2` で編成画面を通らずにステージを選ぶ（絵を撮る・頭なしで確かめる口）。
        if (OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--map-stage=", StringComparison.Ordinal)) is { } pick
            && MapStage.All.FirstOrDefault(x => x.Id == pick["--map-stage=".Length..]) is { } chosen)
            Map11Session.Chosen = chosen;
        // 第444期: 絵の口（`--map11-capture=`）だけ `--map-seed=N` で通しの seed を決められる（同じ絵を撮り直すため・遊ぶ起動では読まない）。
        string[] user = OS.GetCmdlineUserArgs();
        // 3D の fps を測る口（`--map3d-fps`）も、絵の口と同じく seed と 1 章を引数で決める（写しと同じ場面で測るため）。
        bool pictured = user.Any(a => a.StartsWith("--map11-capture=", StringComparison.Ordinal)) || user.Contains("--map3d-fps", StringComparer.Ordinal)
            || user.Contains("--map3d-layout-smoke", StringComparer.Ordinal);
        if (pictured) _linesOff = true;   // 第479期: 絵の口・検査は器具が盤を進めるので、セリフは出さない
        if (pictured
            && user.FirstOrDefault(a => a.StartsWith("--map-seed=", StringComparison.Ordinal)) is { } seedArg
            && int.TryParse(seedArg["--map-seed=".Length..], out int capSeed)
            && !(Map11Session.State is { } cur && cur.Seed == capSeed && ReferenceEquals(cur.Stage, Map11Session.Chosen)))
            Map11Session.Reset(capSeed, stage: Map11Session.Chosen);
        // 第460期: 絵の口（`--map11-capture=`）と使う 1 章の口。`--map-chapter=N` は 1 章の seed N で 1-1 から（ステージの頭の札が出る）、
        // `--map-chapter-play=N` はさらに 1 章を器具の方針で 1-3 に勝つまで頭なしで回す（1 章の結果の絵・`Map11Main.Chapter.cs`）。遊ぶ起動では読まない。
        if (pictured)
        {
            if (user.FirstOrDefault(a => a.StartsWith("--map-chapter=", StringComparison.Ordinal)) is { } ch && int.TryParse(ch["--map-chapter=".Length..], out int chSeed))
            {
                // 第468期: `,snap-button` の絵では写しの置き場を読む（書かない）——最初の窓に「写しから始める」が出るように。
                if (user.Any(a => a.StartsWith("--map11-capture=", StringComparison.Ordinal) && a.EndsWith(",snap-button", StringComparison.Ordinal)))
                    PlayLog.UseForReading(PlayLog.DefaultRoot(ProjectSettings.GlobalizePath("res://")));
                Map11Session.PickChapter(chSeed);
            }
            // 第466期: `--map-snap-picker` は「1 章（写しから）」を選んで入ったところ（写しの一覧の窓・design/plays の写しを読む・書かない）。
            if (user.Contains("--map-snap-picker", StringComparer.Ordinal))
                Map11Session.PickSnapList(PlayLog.DefaultRoot(ProjectSettings.GlobalizePath("res://")));
            if (user.FirstOrDefault(a => a.StartsWith("--map-chapter-play=", StringComparison.Ordinal)) is { } cp && int.TryParse(cp["--map-chapter-play=".Length..], out int cpSeed))
            {
                // 第461期: `--map-chapter-stop=K` ならステージ K に入ったところで止める（持ち越して入った組み直しの窓の絵・`Map11Main.Carry.cs`）。
                if (user.FirstOrDefault(a => a.StartsWith("--map-chapter-stop=", StringComparison.Ordinal)) is { } cs && int.TryParse(cs["--map-chapter-stop=".Length..], out int stopAt))
                    PlayChapterUntil(cpSeed, stopAt, keepIntro: user.Any(a => a.StartsWith("--map11-capture=", StringComparison.Ordinal) && a.EndsWith(",card", StringComparison.Ordinal)));   // 第462期: `,card` はステージの頭の札を残す
                else PlayChapterForCapture(cpSeed);
            }
        }
        // 第476期 §3-3: 3D を本物のクリックで通す口（`--map3d-play=<方針>,<置き場>`）。1 章を 1 度だけ始める（戦闘から戻るたびに場面は読み直される）。
        // 第477期: 方針 p1 ／ p2 ／ p3 は 1-2 を遊ぶ——1-1 は器具の方針で通し、持ち越して 1-2 に入ったところから（頭の札は残す）。
        if (Play3DRequested(user) && !Chapter1.Active && user.Any(a => a.StartsWith("--map3d-play=p", StringComparison.Ordinal)))
            PlayChapterUntil(user.FirstOrDefault(a => a.StartsWith("--map-chapter=", StringComparison.Ordinal)) is { } pc12
                             && int.TryParse(pc12["--map-chapter=".Length..], out int playSeed12) ? playSeed12 : 7, 1, keepIntro: true);
        if (Play3DRequested(user) && !Chapter1.Active)
            Map11Session.PickChapter(user.FirstOrDefault(a => a.StartsWith("--map-chapter=", StringComparison.Ordinal)) is { } pc
                                     && int.TryParse(pc["--map-chapter=".Length..], out int playSeed) ? playSeed : 11);
        // 第466期 §2: `--map-chapter-from=<写しのパス>` は写しのステージから 1 章を始める（`--map-chapter-rule=snap` なら写しの版・既定は今の版）。
        // 起動 1 回につき 1 度だけ読む（次のステージ・やり直しでシーンを読み直しても始め直さない）。
        if (!_fromArgRead && user.FirstOrDefault(a => a.StartsWith("--map-chapter-from=", StringComparison.Ordinal)) is { } fromArg)
        {
            _fromArgRead = true;
            PlayLog.Snap snap = PlayLog.Read(fromArg["--map-chapter-from=".Length..].Trim('"'));
            Map11Session.PickChapterFrom(snap, snapRule: user.Contains("--map-chapter-rule=snap", StringComparer.Ordinal));
            GD.Print($"CHAPTER1_FROM {snap.Path} 版 {Chapter1.Rule.Key} ステージ {Chapter1.CurrentStage.Id} seed {Map11Session.State!.Seed}");
        }
        Map11Session.EnsureStarted();
        // 第439期: 時計は通しに結び付ける（別の通しなら止めて目盛りを 0 に）。
        Map11Clock.Bind(St);
        if (OS.GetCmdlineUserArgs().Contains("--map11-no-clock", StringComparer.Ordinal))
            Map11Clock.Disabled = true;

        Map3DMode.ReadArgs();   // 見た目の切り替え（`--map3d` ／ F2）。既定は 2D のまま（`Map11Main.Map3D.cs`）
        BuildWorld();
        BuildUi();
        BuildMap3D();
        Refresh();

        // 第177期 §3: **手札から組むところから始まる**ので、組み直しを最初から開いておく。
        // 第461期 §1-1: 1 章で前のステージから持ち越したときも（手札が空でも）作戦の画面に入る前に 1 度開く。
        if (Map11Session.Drafting && (St.Bench.Count > 0 || St.CarriedIn))
        {
            _reform = true;
            Refresh();
        }

        if (Map11Session.LastOutcome is { } outcome)
        {
            ShowToast(outcome, GoldColor, 6.0f);
            Map11Session.LastOutcome = null;
        }

        if (St.Finished) ShowResult();
        // 第481期 §3: 1 章を始めた直後（1-1 の編成の前）は、先に会話の場面 0（出さない起動・もう見た通しはそのまま頭の札へ）。
        void Opening()
        {
            ShowChapterIntro();   // 第460期 §A-5: 1 章のステージの頭の札（1 章でなければ何もしない）
            if (_introOverlay is not { Visible: true }) ShowInvestPicker();   // 第467期 §1-3: 頭の札が出ていなければ投資の札（出ていれば「始める」の後）
        }
        if (!StoryBeforeStage(Opening)) Opening();
        ShowSnapPicker();     // 第466期 §2: 「1 章（写しから）」の写しの一覧（選ぶところでなければ何もしない）

        // 第169期 自己検査 (d')。**画面を通した通し確認**（頭なしで走る）。
        // 判断だけを器具と同じ固定の割り当てで代行し、戦闘は本物の再生を通す。
        // `_Ready` の中でシーンを替えると木の再入で落ちるので、必ず遅らせる。
        string[] args = OS.GetCmdlineUserArgs();
        // 第172期 自己検査 (c)。**1 回組み直してから出す**通し（組み直した隊で戦って、
        // 持ち越しと結果画面まで通ることを確かめる）。
        bool reformFirst = args.Contains("--map11-reform-smoke", StringComparer.Ordinal);
        // 第173期 自己検査 (d)。**道へ出した隊を拠点へ戻し、組み直してから出す**通し。
        bool recallFirst = args.Contains("--map11-recall-smoke", StringComparer.Ordinal);
        bool timeSmoke = args.Contains("--map11-time-smoke", StringComparer.Ordinal);
        // 第177期 自己検査 (c): **制圧 → ワープ → 第2拠点で組み直し → 勝利**を通す。
        _portalSmoke = args.Contains("--map11-portal-smoke", StringComparer.Ordinal);
        // 第177期 自己検査 (d): **空の手札から3隊を組んで出撃する。**
        _draftSmoke = args.Contains("--map11-draft-smoke", StringComparer.Ordinal);
        // 第177期: **ボタンの経路**（`RunUntilEvent`）を通す門。
        _runSmoke = args.Contains("--map11-run-smoke", StringComparer.Ordinal);
        // 第439期 §5-2: 時計の門（間隔 0 で `_Process` を手で回す）。
        _clockSmoke = args.Contains("--map11-clock-smoke", StringComparer.Ordinal);
        // 第174期 自己検査 (d): **「休む」と「迎撃」を1回ずつ含む走行**。
        // seed を固定して全快方針で回す（傷が残っていれば拠点へ戻って休む）。
        if (timeSmoke && St.Turn == 0 && St.Battles == 0 && !Map11Session.TurnRunning)
            Map11Session.Reset(0);
        if (_portalSmoke && St.Turn == 0 && St.Battles == 0 && !Map11Session.TurnRunning)
            Map11Session.Reset(PortalSmokeSeed);
        if (_draftSmoke && St.Turn == 0 && St.Battles == 0 && !Map11Session.TurnRunning)
            Map11Session.Reset(0);
        StartPlay3D(args);   // 第476期 §3-3（引数が無ければ何もしない）
        if (args.Contains("--form-relation-smoke", StringComparer.Ordinal) || args.Contains("--form-hint-smoke", StringComparer.Ordinal)) Callable.From(() => { _ = FormRelationSmoke(); }).CallDeferred();   // 第484期: 関係の門（頭なし・第483期の `--form-hint-smoke` も同じ門）
        else if (args.Contains("--map-addendum-smoke", StringComparer.Ordinal)) Callable.From(AddendumSmoke).CallDeferred();
        else if (args.Contains("--map-layout-smoke", StringComparer.Ordinal)) Callable.From(LayoutSmoke).CallDeferred();
        else if (args.Contains("--map-guide-smoke", StringComparer.Ordinal)) Callable.From(GuideSmoke).CallDeferred();
        else if (_clockSmoke) Callable.From(ClockSmoke).CallDeferred();
        else if (_runSmoke)
        {
            if (Map11Session.Drafting && St.Bench.Count > 0) St.UseDefaultSquads();
            Callable.From(RunSmokeStep).CallDeferred();
        }
        else if (args.Contains("--map11-flow-smoke", StringComparer.Ordinal)
            || reformFirst || recallFirst || timeSmoke || _portalSmoke || _draftSmoke)
        {
            // 第177期 §3: 通し確認は**手札から始まる**ので、先に配る。
            // `--map11-draft-smoke` だけは**ばらばらに配る**（自分で組めることの確認）。
            if (Map11Session.Drafting && St.Bench.Count > 0)
            {
                if (_draftSmoke) AutoDraft(); else St.UseDefaultSquads();
            }
            // **戻すのは1度だけ**——戦闘のたびにこのシーンへ戻ってくる（`_Ready` が毎回走る）ので、
            // 素通りさせると通しのあいだ毎回組み直してしまう。
            if (recallFirst && St.Battles == 0) AutoRecall();
            if (reformFirst) AutoReform();
            Callable.From(AutoStep).CallDeferred();
        }
        // 戦闘から戻ってきた——作戦ターンの続きを流す（第174期）。
        else if (Map11Session.TurnRunning) Callable.From(Map3DMode.Active ? AfterBattle3D : Pump).CallDeferred();   // 第479期の追記: 3D は結果の帯を出してから続きを流す
        else if (args.FirstOrDefault(a => a.StartsWith("--map11-capture=", StringComparison.Ordinal))
                 is { } shot)
            _ = Capture(shot["--map11-capture=".Length..]);
    }

    /// <summary>
    /// 画面の当たりを1枚だけ撮る（見た目の確認用。判定には一切使わない）。
    /// 書式は <c>--map11-capture=&lt;path&gt;[,detail|encounter]</c>。
    /// </summary>
    /// <summary>絵を撮るためだけの 1 戦（頭なし・戦闘シーンへ行かない）。規則は `Map11State` の `Prepare` ／ `Resolve` のまま。</summary>
    private static void CaptureFight(int squad, Map11State.Node node, bool intercept)
    {
        var prep = intercept ? St.PrepareIntercept(squad, node) : St.Prepare(squad, node);
        if (prep is not { } q) return;
        BattleResult r = BattleEngine.Run(q.Players, q.Enemies, q.Seed, verbose: false);
        St.Resolve(squad, q.Node, r.PlayerWon, intercept, r.Turns);
    }

    private async System.Threading.Tasks.Task Capture(string spec)
    {
        string[] parts = spec.Split(',');
        string path = parts[0];
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        if (parts.Length > 1 && parts[1] == "encounter")
        { PickDestination(Dest.Deep(St.Graph, 1)); AdvanceTurn(); }
        // 第171期: 図の札を1枚選んだ絵（関係の線と「何をする」が出ている状態）。
        else if (parts.Length > 1 && parts[1] == "pick") { _squadPick = 3; _foePick = 2; Refresh(); }
        // 第441期 §7: **予備隊が出発した直後**の絵（`--map-stage=1-2` と使う）。第1隊・第2隊に 5 枚ずつ配り、
        // 第1隊を北へ出して最初の接敵を**頭なしで**決着させ（戦闘シーンへは行かない）、次の刻の終わりに予備隊が出る。
        else if (parts.Length > 1 && parts[1] == "reserve")
        {
            _reform = false;
            for (int sq = 0; sq < 2; sq++)
                foreach (int seat in FormationRules.PlayableSlots)
                    if (St.Bench.Count > 0) St.SwapWithBench(sq, seat, 0);
            Map11Session.TakeOpening();
            Dest north = Dest.Deep(St.Graph, 0);
            Map11Session.SetDestination(0, north);
            Watch before = Take();
            for (int guard = 0; guard < 6 && St.ReserveDepartTurn < 0 && !St.Finished; guard++)
            {
                before = Take();
                if (Map11Orders.Apply(St, 0, north, Map11Orders.Plan(St, 0, north)) is { } met) CaptureFight(0, met, false);
                foreach (Map11State.Encounter e in St.AdvanceFoes())
                    if (e.Intercept) { if (St.NextInterceptor(e.Node) is var j && j >= 0) CaptureFight(j, e.Node, true); St.CloseIntercept(e.Node); }
                    else CaptureFight(e.Squad, e.Node, false);
            }
            Refresh();
            if (StopReason(before) is { } why) ShowToast(why, GoldColor, 30f);
        }
        // 第448期 §3: **1-2 の開始時**（`--map-stage=1-2` と使う）。既定の組み方で組んで作戦の地図へ。敵部隊の一覧を開き、北の弓隊の詳細を出す
        // ——帯 A の部隊の 1 行（`EnemyCatalog.MapSquad.Line`）が一覧・詳細に出ている所。
        else if (parts.Length > 1 && parts[1] == "bands")
        {
            St.UseDefaultSquads();
            Map11Session.TakeOpening();
            _reform = false;
            ClearHold();
            _showFoes = true;
            ShowFoe(St.Nodes[0][0]);
            Refresh();
            GD.Print($"MAP11_CAPTURE_BANDS seed={Map11Session.Seed} foe={St.Nodes[0][0].Def.Name}");
        }
        // 第447期 §3: **呼び戻しの窓**（`--map-stage=1-2` と使う）。既定の組み方で 2 隊を組み、南の先頭を拠点の迎撃で抜いた形にする
        // ——そのとき第1隊の前1 が倒れた形にして、北の先頭も抜いて金を足す（戦闘は回さない・相手を倒した形で精算）。
        else if (parts.Length > 1 && parts[1] == "revive")
        {
            St.UseDefaultSquads();
            Map11Session.TakeOpening();
            void WinAt(Map11State.Node node, int squad, bool loseFront)
            {
                node.Pos = St.Graph.Home;
                if (St.PrepareIntercept(squad, node) is not { } prep) return;
                foreach (UnitState e in prep.Enemies) e.Hp = 0;
                if (loseFront) prep.Players[0].Hp = 0;
                St.Resolve(squad, node, true, intercept: true);
            }
            WinAt(St.Nodes[2][0], 0, loseFront: true);
            WinAt(St.Nodes[0][0], 1, loseFront: false);
            _selected = 0;
            _reform = true;
            ClearHold();
            Refresh();
            GD.Print($"MAP11_CAPTURE_REVIVE seed={Map11Session.Seed} fallen={St.FallenUnits.Count} gold={St.Gold}");
        }
        // 第446期 §3: **枠を買った直後の「無料で 1 枚」**（`--map-stage=1-2` と使う）。開始の金 8 で、出撃前に 3 隊目の枠を買う。
        else if (parts.Length > 1 && parts[1] == "freepick")
        {
            St.UseDefaultSquads();
            _selected = 0;
            _reform = true;
            ClearHold();
            bool bought = St.BuySlot();
            Refresh();
            GD.Print($"MAP11_CAPTURE_FREEPICK seed={Map11Session.Seed} bought={bought} gold={St.Gold} free={St.FreePicks}");
        }
        // 第445期 §3: **組み直しの窓に呼ぶ候補 3 枚が出ている所**（`--map-stage=1-2` と使う）。既定の組み方で 2 隊を組み、第1隊を北へ出して
        // 戦闘は**頭なしで**決着させ（戦闘シーンへは行かない）、金が呼ぶ ＋ 枠のぶん貯まったら、拠点の隊の組み直しを開く。
        else if (parts.Length > 1 && parts[1] == "shop")
        {
            St.UseDefaultSquads();
            Map11Session.TakeOpening();
            Dest north = Dest.Deep(St.Graph, 0);
            Map11Session.SetDestination(0, north);
            int want = St.Stage.Gold.Recruit + St.Stage.Gold.Slot;
            for (int guard = 0; guard < 8 && St.Gold < want && !St.Finished; guard++)
            {
                if (Map11Orders.Apply(St, 0, north, Map11Orders.Plan(St, 0, north)) is { } met) CaptureFight(0, met, false);
                if (St.Gold >= want || St.Finished) break;
                foreach (Map11State.Encounter e in St.AdvanceFoes())
                    if (e.Intercept) { if (St.NextInterceptor(e.Node) is var j && j >= 0) CaptureFight(j, e.Node, true); St.CloseIntercept(e.Node); }
                    else CaptureFight(e.Squad, e.Node, false);
            }
            _selected = Enumerable.Range(0, St.Squads.Length).FirstOrDefault(St.CanReform, 0);
            _reform = St.CanReform(_selected);
            ClearHold();
            Refresh();
            GD.Print($"MAP11_CAPTURE_SHOP seed={Map11Session.Seed} gold={St.Gold} turn={St.Turn} reform={_reform} offers={St.Offers.Count} lost={St.Squads.Count(q => q.Lost)}");
        }
        // 第444期 §3: **中間拠点を取った直後**の絵（`--map-stage=1-2` と使う）。既定の組み方で 2 隊を組み、第1隊を北の砦へ出し、
        // 第2隊は拠点で番をする。戦闘は**頭なしで**決着させ（戦闘シーンへは行かない）、砦を取った刻で止めて止まる理由をトーストに出す。
        else if (parts.Length > 1 && parts[1] == "outpost")
        {
            St.UseDefaultSquads();
            _reform = false;
            ClearHold();
            Map11Session.TakeOpening();
            int fort = St.Graph.Lanes[0][^1];
            Dest to = Dest.Of(St.Graph, fort);
            Map11Session.SetDestination(0, to);
            _selected = 0;
            Watch before = Take();
            for (int guard = 0; guard < 10 && !St.HeldOutposts.Contains(fort) && !St.Finished; guard++)
            {
                before = Take();
                if (Map11Orders.Apply(St, 0, to, Map11Orders.Plan(St, 0, to)) is { } met) CaptureFight(0, met, false);
                if (St.HeldOutposts.Contains(fort)) break;
                foreach (Map11State.Encounter e in St.AdvanceFoes())
                    if (e.Intercept) { if (St.NextInterceptor(e.Node) is var j && j >= 0) CaptureFight(j, e.Node, true); St.CloseIntercept(e.Node); }
                    else CaptureFight(e.Squad, e.Node, false);
            }
            Refresh();
            if (StopReason(before) is { } why) ShowToast(why, GoldColor, 30f);
            GD.Print($"MAP11_CAPTURE_OUTPOST seed={Map11Session.Seed} held={St.HeldOutposts.Contains(fort)} turn={St.Turn} "
                     + $"lost={St.Squads.Count(q => q.Lost)} delivered={St.Deliveries.Count}");
        }
        // 第452期 §4: **レリックを持たせた駒**の絵（`--map-stage=1-2` と使う）。`outpost` と同じ手で北の砦を取り、候補の先頭を得て、
        // 第1隊（砦にいる＝組み直しができる）の前1 の駒に持たせ、その隊の組み直しを開いてその駒を選んだところ。候補の窓の絵は `outpost` で撮る。
        else if (parts.Length > 1 && parts[1] == "relic")
        {
            St.UseDefaultSquads();
            _reform = false;
            ClearHold();
            Map11Session.TakeOpening();
            int fort = St.Graph.Lanes[0][^1];
            Dest to = Dest.Of(St.Graph, fort);
            Map11Session.SetDestination(0, to);
            for (int guard = 0; guard < 10 && !St.HeldOutposts.Contains(fort) && !St.Finished; guard++)
            {
                if (Map11Orders.Apply(St, 0, to, Map11Orders.Plan(St, 0, to)) is { } met) CaptureFight(0, met, false);
                if (St.HeldOutposts.Contains(fort)) break;
                foreach (Map11State.Encounter e in St.AdvanceFoes())
                    if (e.Intercept) { if (St.NextInterceptor(e.Node) is var j && j >= 0) CaptureFight(j, e.Node, true); St.CloseIntercept(e.Node); }
                    else CaptureFight(e.Squad, e.Node, false);
            }
            bool offer = parts.Length > 2 && parts[2] == "offer";
            bool got = !offer && St.ChooseRelic(0);
            UnitState? holder = St.Squads[0].Units?.Where(u => u.IsAlive).OrderBy(u => u.Slot).FirstOrDefault();
            _selected = 0;
            _reform = St.CanReform(0);
            // 第453期: 画面の「つまむ → 駒の札を押す」の作法そのもので持たせる（`OnSquadSlot` を通す）。
            TraitId? picked = got ? St.RelicHand[0] : null;
            _holdRelic = picked;
            if (holder is not null && !offer) OnSquadSlot(holder.Slot);
            bool equipped = picked is TraitId pr && St.RelicHolder(pr) is { } h && h.Def.Id == holder?.Def.Id;
            _squadPick = holder?.Slot ?? -1;
            if (parts.Length > 2 && parts[2] == "book") ShowRelicCatalog();   // 第453期: 一覧の絵（`relic,book`）
            Refresh();
            GD.Print($"MAP11_CAPTURE_RELIC seed={Map11Session.Seed} got={got} equipped={equipped} holder={holder?.Def.Name} reform={_reform} pickPath=True");
            _stageCue?.Dismiss();
        }
        // 第454期 §5: **勇者が現れた直後**の絵（`--map-stage=1-2` と使う）。北の砦を取って候補の先頭を第1隊の前1 に持たせ、野営地も取って門を開け、
        // 勇者が現れるまで刻を進める。戦闘は頭なし（台本つきで回し、レリックが働いた回数を結果画面と同じ帳簿に足す）。
        else if (parts.Length > 1 && parts[1] == "hero")
        {
            St.UseDefaultSquads();
            _reform = false;
            ClearHold();
            Map11Session.TakeOpening();
            void Fight(int squad, Map11State.Node node, bool intercept)
            {
                var prep = intercept ? St.PrepareIntercept(squad, node) : St.Prepare(squad, node);
                if (prep is not { } q) return;
                var before = q.Players.ToList();
                BattleResult r = BattleEngine.Run(q.Players, q.Enemies, q.Seed, verbose: true);
                Map11Session.RelicNotes(r, before);
                St.Resolve(squad, q.Node, r.PlayerWon, intercept, r.Turns);
            }
            void Go(int squad, Dest to)
            {
                for (int guard = 0; guard < 12 && St.Squads[squad].Pos != to.Id && !St.Finished; guard++)
                {
                    if (St.FoeFacing(squad) is { } here) { Fight(squad, here, false); continue; }
                    if (Map11Orders.Apply(St, squad, to, Map11Orders.Plan(St, squad, to)) is { } met) Fight(squad, met, false);
                }
                while (St.FoeFacing(squad) is { } here && !St.Finished) Fight(squad, here, false);
            }
            Go(0, Dest.Of(St.Graph, St.Graph.Lanes[0][^1]));
            if (St.ChooseRelic(0) && St.Squads[0].Units?.Where(u => u.IsAlive).OrderBy(u => u.Slot).FirstOrDefault() is { } holder)
                St.EquipRelic(holder, St.RelicHand[0]);
            Go(1, Dest.Of(St.Graph, St.Graph.Lanes[1][^1]));
            if (St.RelicOffer.Count > 0) St.ChooseRelic(0);
            Go(1, Dest.Home);   // 拠点を空にすると湧いた部隊が着いて陥落するので、第2隊は拠点へ戻して迎え撃たせる
            Watch before = Take();
            // 第455期: 勇者は本陣を制圧した刻に現れる——第1隊で本陣へ入って制圧する（`hero,win` はそのまま勇者を倒すまで回して結果画面）。
            if (St.Stage.Hero.AfterCapture) Go(0, Dest.Portal(St.Graph, 0));
            for (int guard = 0; guard < 8 && St.Hero is null && !St.Finished; guard++)
            {
                before = Take();
                foreach (Map11State.Encounter e in St.AdvanceFoes())
                    if (e.Intercept) { if (St.NextInterceptor(e.Node) is var j && j >= 0) Fight(j, e.Node, true); St.CloseIntercept(e.Node); }
                    else Fight(e.Squad, e.Node, false);
            }
            // 第455期 §4: `hero,win`——勇者を倒すまで（HP の多い隊から 1 隊ずつ勇者のマスへ・敵の前進の戦闘も回す）、倒したら結果画面。
            bool win = parts.Length > 2 && parts[2] == "win";
            for (int guard = 0; win && guard < 40 && !St.Finished; guard++)
            {
                if (St.Hero is not { Cleared: false } foe) break;
                int striker = Enumerable.Range(0, St.Squads.Length).Where(k => !St.Squads[k].Lost && St.CanSend(k))
                    .OrderByDescending(k => St.Squads[k].Units?.Where(x => x.IsAlive).Sum(x => x.Hp) ?? 0).DefaultIfEmpty(-1).First();
                if (striker < 0) break;
                Dest to = foe.Pos == St.Graph.Home ? Dest.Home : Dest.Of(St.Graph, foe.Pos);
                if (St.FoeFacing(striker) is { } here) Fight(striker, here, false);
                else if (Map11Orders.Apply(St, striker, to, Map11Orders.Plan(St, striker, to)) is { } met) Fight(striker, met, false);
                for (int k = 0; k < St.Squads.Length; k++)
                    if (k != striker && St.AtForwardBase(k)) St.Rest(k);
                if (St.Finished) break;
                foreach (Map11State.Encounter e in St.AdvanceFoes())
                    if (e.Intercept) { if (St.NextInterceptor(e.Node) is var j && j >= 0) Fight(j, e.Node, true); St.CloseIntercept(e.Node); }
                    else Fight(e.Squad, e.Node, false);
            }
            Refresh();
            if (win && St.Finished) ShowResult();
            else if (StopReason(before) is { } why) ShowToast(why, GoldColor, 30f);
            GD.Print($"MAP11_CAPTURE_HERO win={win} won={St.Won} trail={string.Join(">", St.HeroHpTrail)} seed={Map11Session.Seed} turn={St.Turn} fallen={St.Fallen} finished={St.Finished} held={St.HeldOutposts.Count} gate={St.GateOpen} gateTurn={St.GateOpenedTurn} heroTurn={St.HeroTurn} hero={(St.Hero is { } h ? PlaceName(h.Pos) : "-")} "
                     + "relics=" + string.Join("/", Map11Session.RelicWorked.Select(kv => $"{RelicCatalog.Info(kv.Key.Relic).Name}({kv.Key.Unit}):{kv.Value}")));
        }
        // 第455期 §4: **勇者を倒した結果画面**の絵（`--map-stage=1-2` と使う）。器具の「分担＋戻り番」で通しを最後まで回す
        // （戦闘は画面の通しと同じ口 `Map11Session.CompleteBattle` に台本つきで渡す——戦闘の記録とレリックの回数が結果画面に載る）。
        else if (parts.Length > 1 && parts[1] == "greedy")
        {
            _reform = false;
            ClearHold();
            Map12ChangeSmoke.FightHook = (st, squad, node, intercept) =>
            {
                bool begun = intercept ? Map11Session.BeginIntercept(squad, node) : Map11Session.BeginBattle(squad, node);
                if (!begun) return;
                BattleResult r = BattleEngine.Run(CampaignSession.CarriedPlayers!, CampaignSession.CarriedEnemies!, CampaignSession.CarriedSeed, verbose: true);
                CampaignSession.ClearCarriedBattle();
                Map11Session.CompleteBattle(r.PlayerWon, r);
            };
            try { Map12ChangeSmoke.Greedy(Map11Session.Seed, St.Stage, guard: true, split: true, state: St); }
            finally { Map12ChangeSmoke.FightHook = null; }
            Refresh();
            if (St.Finished) ShowResult();
            // 金の浮く数字（1.65 秒）が消えるのを待ち、結果の欄を `greedy,<px>` ぶん下へ送る（勇者の行・レリックの行・戦闘の記録を見せる）。
            await ToSignal(GetTree().CreateTimer(2.0), SceneTreeTimer.SignalName.Timeout);
            if (parts.Length > 2 && int.TryParse(parts[2], out int down)) _resultScroll.ScrollVertical = down;
            GD.Print($"MAP11_CAPTURE_GREEDY seed={Map11Session.Seed} won={St.Won} fallen={St.Fallen} heroTurn={St.HeroTurn} hero={St.HeroOutcome} trail={string.Join(">", St.HeroHpTrail)} "
                     + "relics=" + string.Join("/", Map11Session.RelicWorked.Select(kv => $"{RelicCatalog.Info(kv.Key.Relic).Name}({kv.Key.Unit}):{kv.Value}")));
        }
        // 第457期 §3: **本陣の連戦の合間の窓**の絵（`Map11Main.Siege.cs`）。
        else if (parts.Length > 1 && parts[1] == "guard-cue")
        {
            CaptureSiegeSetup();
            _siegeOverlay.Visible = false;
        }
        else if (parts.Length > 1 && parts[1] is "siege" or "horde")
        {
            CaptureSiegeSetup(horde: parts[1] == "horde");   // 第458期: `horde` は 1-3 の大群の連戦の窓
            await ToSignal(GetTree().CreateTimer(2.0), SceneTreeTimer.SignalName.Timeout);   // 浮く金の数字が消えるのを待つ
        }
        // 第459期 §7: **追ってくる勇者が現れた刻 ／ 拠点が落ちた刻**の絵（`--map-stage=1-3` と使う・`Map11Main.Chase.cs`）。
        else if (parts.Length > 1 && parts[1] is "chase" or "chase-lost" or "chase-cue" or "chase-lost-cue")
        {
            CaptureChaseSetup(lost: parts[1].StartsWith("chase-lost", StringComparison.Ordinal));
            if (!parts[1].EndsWith("-cue", StringComparison.Ordinal)) await ToSignal(GetTree().CreateTimer(2.0), SceneTreeTimer.SignalName.Timeout);   // 浮く金の数字が消えるのを待つ
        }
        // 第443期 §0-1: **迎撃の合間**の絵（`--map-stage=1-2` と使う）。既定の組み方で 2 隊を組み、北と南の先頭だけを残して
        // 拠点で待つ。2 刻目に 2 部隊が同時に着くので、1 戦目を**頭なしで**決着させ（戦闘シーンへは行かない）、2 戦目の迎撃の窓を出す。
        else if (parts.Length > 1 && parts[1] == "break")
        {
            St.UseDefaultSquads();
            _reform = false;
            ClearHold();
            Map11Session.TakeOpening();
            foreach (Map11State.Node n in St.Nodes.SelectMany(r => r))
                if (!(n.Def.Index == 0 && n.Def.Road != 1)) n.Cleared = true;
            for (int guard = 0; guard < 12 && !St.Finished; guard++)
            {
                if (!Map11Session.TurnRunning) Map11Session.BeginTurn();
                if (Map11Session.StepTurn() != Map11Session.StepKind.Intercept) continue;
                if (Map11Session.InterceptBreak) break;
                if (!Map11Session.ChooseInterceptor(St.NextInterceptor(Map11Session.InterceptNode!))) break;
                BattleResult r = BattleEngine.Run(CampaignSession.CarriedPlayers!, CampaignSession.CarriedEnemies!,
                                                  CampaignSession.CarriedSeed, verbose: false);
                CampaignSession.ClearCarriedBattle();
                Map11Session.CompleteBattle(r.PlayerWon, r);
            }
            Refresh();
            ShowIntercept();
        }
        // 第440期 §4-2: 組み終わっていない隊の確認の絵（第1隊に 1 枚だけ配って ▶）。
        else if (parts.Length > 1 && parts[1] == "confirm")
        { St.SwapWithBench(0, 3, 0); Refresh(); ToggleClock(); }
        // 第177期: **既定の3隊を配った後**の絵（手札から組む前の画面ではなく、遊んでいる姿）。
        else if (parts.Length > 1 && parts[1] == "default")
        { UseDefaultSquads(); _reform = false; ClearHold(); Refresh(); }
        // 第460期: 1 章の絵。`intro` はステージの頭の札（`--map-chapter=N` と使う・出ているまま撮る）、
        // `chapter-result` は 1-3 の結果画面で「1 章の結果へ」を押した後（`--map-chapter-play=N` と使う）。
        // 第469期: 加入の表のある 1 章では、頭の札の顔の数と「呼べる駒 あと n 体」を 1 行出す（`intro` ／ `card`）。
        else if (parts.Length > 1 && parts[1] is "intro" or "card")
        {
            if (St.Stage.Roster.On)
                GD.Print($"MAP11_CAPTURE_ROSTER stage={St.Stage.Id} faces={_introJoinFaces}{(Chapter1.Rule.Story ? $" groups={_introJoinGroups}" : "")} left={St.RosterLeft.Count} offers={string.Join("/", St.Offers.Select(o => o.Name))} hand={string.Join("/", St.Bench.Select(u => u.Def.Name))}");
        }
        else if (parts.Length > 1 && parts[1] == "map") { _reform = false; ClearHold(); Refresh(); }
        // 第464期: `enhance` は組み直しの窓で手札の 1 枚目（手札が空なら選んでいる隊の前1）を選んだところ（強化のボタン・`--map-chapter-stop=K` と使う）。
        // 第467期 §2: `enhance-press` は強化の後の押し方を画面の口で押して確かめる（門 `--chapter1-invest-smoke` (e)・`--map-chapter-stop=1` と使う）。
        else if (parts.Length > 1 && parts[1] == "enhance-press") CaptureEnhancePress();
        // 第468期 §1-3: `doctrine` は札の盤の札（無ければ金の札）を選んだ後の組み直しの窓（金の段の「投資:」・隊の席の「開戦時 HP 60 → 75」）。
        else if (parts.Length > 1 && parts[1] == "doctrine")
        {
            var cards = Chapter1.InvestCards;
            int at = Enumerable.Range(0, cards.Count).OrderBy(i => Doctrine.Find(cards[i]) is { Kind: DoctrineKind.Board } ? 0 : Doctrine.Find(cards[i]) is not null ? 1 : 2).FirstOrDefault();
            Chapter1.PickInvest(at);
            if (_investOverlay is not null) _investOverlay.Visible = false;
            if (_introOverlay is not null) _introOverlay.Visible = false;
            _reform = true; ClearHold(); Refresh();
            GD.Print($"MAP11_CAPTURE_DOCTRINE cards={string.Join("/", cards)} {St.InvestText} seats={string.Join(" | ", (St.Squads[_selected].Units ?? new List<UnitState>()).Select(u => St.DoctrineText(u.Def, u.Slot)).Where(t => t.Length > 0))}");
        }
        // 第468期 §2-3: `snap-button` は 1 章の最初の窓の「写しから始める」を押して写しの一覧が開くかを確かめる（`--map-chapter=N` と使う・写しは読むだけ）。
        else if (parts.Length > 1 && parts[1] == "snap-button")
        {
            bool had = _snapButton is not null && _introOverlay is { Visible: true };
            _snapButton?.EmitSignal(BaseButton.SignalName.Pressed);
            bool opened = _snapOverlay is { Visible: true } && _introOverlay is { Visible: false };
            GD.Print($"MAP11_CAPTURE_SNAP_BUTTON ok={had && opened} button={had} opened={opened} snaps={PlayLog.Starts().Count} stage={Chapter1.CurrentStage.Id}");
        }
        // 第467期 §1-3: `invest` はステージの始めの投資の札の窓（`--map-chapter-stop=K` と使う・出ているまま撮る）。
        else if (parts.Length > 1 && parts[1] == "invest") { if (_introOverlay is not null) _introOverlay.Visible = false; ShowInvestPicker(); }
        // 第467期 §1-3: `invested` は投資を器具の選び方で選んだ後の組み直しの窓（金の段の「投資:」の 1 行・候補の「◇投資」の印）。
        else if (parts.Length > 1 && parts[1] == "invested") { Chapter1.AutoInvest(); if (_investOverlay is not null) _investOverlay.Visible = false; if (_introOverlay is not null) _introOverlay.Visible = false; _reform = true; ClearHold(); Refresh(); }
        else if (parts.Length > 1 && parts[1] == "enhance") { ClearHold(); if (St.Bench.Count > 0) { _holdBench = 0; Refresh(); } else OnSquadSlot(0); }
        else if (parts.Length > 1 && parts[1] == "chapter-result")
        {
            if (St.Finished && St.Won) OnResultAgain();
            await ToSignal(GetTree().CreateTimer(2.5), SceneTreeTimer.SignalName.Timeout);   // 浮く金の数字が消えるのを待つ
            GD.Print($"MAP11_CAPTURE_CHAPTER over={Chapter1.Over} " + string.Join(" | ", Chapter1.ResultLines()));
        }
        // 第483期: 編成の札の場面の検査 ／ 操作の門 ／ 今の編成画面の写し（`Map11Main.FormShots.cs`・自分で終わる）。
        else if (parts.Length > 1 && parts[1].StartsWith("form-", StringComparison.Ordinal)) { await FormCapture(parts[1], path); await ToSignal(GetTree().CreateTimer(600), SceneTreeTimer.SignalName.Timeout); return; }
        // 3D のジオラマの写しの 3 場面（`m3d-start` ／ `m3d-moved` ／ `m3d-camp`・`Map11Main.Map3DView.cs`）。
        else if (parts.Length > 1 && (parts[1].StartsWith("m3d-", StringComparison.Ordinal) || parts[1] == "story-all")) await Map3DCaptureScene(parts[1]);   // 第481期: `story-all` は会話の場面
        // 第172期: 組み直しの絵（つまんでいる札と控えの駒が出ている状態）。
        else if (parts.Length > 1 && parts[1] == "reform")
        {
            ToggleReform();
            OnSquadSlot(3);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            _leftScroll.ScrollVertical = 10000;
        }
        await ToSignal(GetTree().CreateTimer(0.4), SceneTreeTimer.SignalName.Timeout);
        Error error = GetViewport().GetTexture().GetImage().SavePng(path);
        GD.Print($"MAP11_CAPTURE error={error} path={path}");
        // 第457期 (bl): 敵の拠点の札が盤（画面）の内側に収まっているか。
        if (parts.Length > 1 && parts[1] is "hero" or "siege") GD.Print($"MAP11_CAPTURE_PORTAL {PortalCardsInside()}");
        GetTree().Quit(error == Error.Ok ? 0 : 1);
    }

    /// <summary>
    /// 通し確認の1歩（<b>第174期に作戦ターン制へ作り替えた</b>）。
    /// 正の割り当て（カド隊 → 南 ／ かき回し隊 → 北、控えは空いた道）で命令を置き、
    /// 作戦ターンを進めて、戦闘に当たったら戦闘シーンへ送り出す。
    /// <b>迎撃は拠点にいる隊のうち番号の若いものを選ぶ</b>（器具と同じ）。
    /// </summary>
    private void AutoStep()
    {
        while (true)
        {
            if (St.Finished) { AutoFinish(); return; }

            if (!Map11Session.TurnRunning)
            {
                AutoOrders();
                Map11Session.BeginTurn();
            }

            Map11Session.StepKind kind = Map11Session.StepTurn();
            Refresh();
            switch (kind)
            {
                case Map11Session.StepKind.Battle:
                {
                    Map11State.Node? node = Map11Session.PendingNode;
                    GD.Print($"MAP11_FLOW_SMOKE_STEP turn={St.Turn + 1}"
                        + $" squad={St.Squads[Map11Session.PendingSquad].Label}"
                        + $" foe={node?.Def.Name} battles={St.Battles}");
                    GetTree().ChangeSceneToFile(CampaignSession.BattleScene);
                    return;
                }
                case Map11Session.StepKind.Intercept:
                {
                    if (Map11Session.InterceptNode is not { } node) break;
                    int pick = St.NextInterceptor(node);
                    GD.Print($"MAP11_TIME_SMOKE intercept turn={St.Turn} foe={node.Def.Name}"
                        + $" squad={(pick >= 0 ? St.Squads[pick].Label : "—")}");
                    if (pick >= 0 && Map11Session.ChooseInterceptor(pick))
                    {
                        GetTree().ChangeSceneToFile(CampaignSession.BattleScene);
                        return;
                    }
                    break;
                }
                case Map11Session.StepKind.Fallen:
                    AutoFinish();
                    return;
            }
        }
    }

    private void AutoFinish()
    {
        GD.Print($"MAP11_TIME_SMOKE rests={St.Rests} intercepts={St.Intercepts} fallen={St.Fallen}"
            + $" turns={St.Turn}");
        // 第177期 自己検査 (c)(d)。**合否はこの1行で読む**（終了コードは第169期から 0 にならない）。
        if (_portalSmoke)
            GD.Print($"MAP11_PORTAL_SMOKE_COMPLETE won={St.Won} captured={St.Captured}"
                + $" capturedTurn={St.CapturedTurn + 1} warped={_smoke.Warped}"
                + $" reformedAtSecondBase={_smoke.Reformed} spawned={St.SpawnCount}"
                + $" ok={St.Won && _smoke.Warped && _smoke.Reformed}");
        if (_draftSmoke)
            GD.Print($"MAP11_DRAFT_SMOKE_COMPLETE battles={St.Battles} hand={St.Bench.Count}"
                + $" ok={St.Battles > 0 && St.Bench.Count == 0}");
        GD.Print($"MAP11_FLOW_SMOKE_COMPLETE won={St.Won} cleared={St.ClearedCount}"
            + $"/{St.Stage.TotalNodes} battles={St.Battles} seed={Map11Session.Seed}");
        foreach (Map11Session.Line l in Map11Session.BattleLog)
        {
            GD.Print("MAP11_LOG " + HistoryLine(l));
            foreach (string note in l.Notes) GD.Print("MAP11_LOG     " + note);
        }
        GD.Print($"MAP11_LOG 盤上 {Map11Session.AliveOnMap} 枚 / 未出撃を含む {Map11Session.AliveIncludingReserve} 枚");
        // 第177期 §3: **開始時の編成**（次の期の材料。観察ログにそのまま貼れる形で出す）。
        foreach (string line in Map11Session.OpeningLines) GD.Print("MAP11_LOG 開始 " + line);
        if (OS.GetCmdlineUserArgs()
                .FirstOrDefault(a => a.StartsWith("--map11-capture=", StringComparison.Ordinal))
            is { } shot) { _ = Capture(shot["--map11-capture=".Length..]); return; }
        GetTree().Quit();
    }

    /// <summary>
    /// 通し確認の<b>行き先</b>（第175期 §1-1 に合わせて命令から行き先へ置き換えた）。
    /// <b>器具（`Map11Time`）の方針をそのまま写す</b>——既定は貪欲（休まない・道の奥まで進む）で、
    /// <c>--map11-time-smoke</c> のときだけ全快（傷が残っていれば拠点へ戻って休む）。
    /// <b>命令は <see cref="Map11Orders.Plan"/> が行き先から作る</b>ので、ここは行き先を置くだけ。
    /// </summary>
    // ---- 第177期 §5: 通し確認 (c)(d) ----

    /// <summary>自己検査 (c) の通し（制圧 → ワープ → 第2拠点で組み直し → 勝利）。</summary>
    private bool _portalSmoke;
    /// <summary>自己検査 (d) の通し（空の手札から3隊を組んで出撃する）。</summary>
    private bool _draftSmoke;
    /// <summary>
    /// (c) の方針（<b>頭なしの試し走りと同じクラス</b>）。ワープと組み直しの印もここが持つ。
    /// <b><c>static</c> でなければならない</b>——この画面は戦闘のたびに作り直されるので、
    /// インスタンスの欄に持つと**1戦ごとに印が消える**（実際に踏んだ）。
    /// </summary>
    private static readonly Map11Smoke _smoke = new();

    /// <summary>
    /// 自己検査 (c) の seed。<b>勝つところまで通す</b>必要があるので固定する。
    /// <b>選び方は器具に残した</b>——<c>--map11-portal-seed=64</c> が
    /// 「制圧・ワープ・第2拠点の組み直し・勝利の4つが全部立つ seed」を頭なしで並べる
    /// （64 本中 24 本が通る）。その中で<b>いちばん戦闘の少ない seed</b>を採った
    /// （通しは戦闘を1つずつ再生するので、本数がそのまま所要時間になる）。
    /// </summary>
    private const int PortalSmokeSeed = 20;

    /// <summary>
    /// 自己検査 (d) —— <b>手札 15 枚を3隊へ順番に配る</b>（1 枚ずつ回す）。
    /// <b>既定の3隊とは別の編成になる</b>のが要点で、
    /// 「自分で組んだ隊でも最後まで通る」ことを確かめるためにある。
    /// <b>規則は `Map11State.SwapWithBench` の1本</b>——画面と同じ口を通す。
    /// </summary>
    private void AutoDraft()
    {
        for (int slot = 0; slot < FormationRules.PlayableSlotCount; slot++)
            for (int i = 0; i < St.Squads.Length; i++)
                if (St.Bench.Count > 0) St.SwapWithBench(i, slot, 0);
        GD.Print($"MAP11_DRAFT_SMOKE 手札の残り {St.Bench.Count} 枚");
        for (int i = 0; i < St.Squads.Length; i++)
        {
            Map11State.Squad s = St.Squads[i];
            GD.Print($"MAP11_DRAFT_SMOKE {s.Label}: " + (s.Units is { } u
                ? string.Join(" / ", u.OrderBy(x => x.Slot)
                    .Select(x => $"{FormationRules.SeatNames[x.Slot]} {x.Def.Name}"))
                : "（空）"));
        }
    }

    /// <summary>
    /// 自己検査 (c) の行き先。<b>方針そのものは <see cref="Map11Smoke"/> が持つ</b>
    /// ——seed を選んだ頭なしの試し走り（<c>--map11-portal-seed</c>）と<b>同じ1本</b>を通す（R259）。
    /// ここでするのは、画面側の口（<c>Map11Session.SetDestination</c>）へ渡すことだけ。
    /// </summary>
    private void PortalSmokeOrders()
        => _smoke.Orders(St, Map11Session.SetDestination, m => GD.Print("MAP11_PORTAL_SMOKE " + m));

    private void AutoOrders()
    {
        if (_portalSmoke) { PortalSmokeOrders(); return; }
        bool full = OS.GetCmdlineUserArgs().Contains("--map11-time-smoke", StringComparer.Ordinal);
        int[] home = { 1, 0, -1 };
        bool anyLost = St.Squads.Any(x => x.Lost);
        for (int i = 0; i < St.Squads.Length; i++)
        {
            Map11State.Squad sq = St.Squads[i];
            if (sq.Lost) { Map11Session.SetDestination(i, Dest.Home); continue; }

            // 控えは第169期と同じ——**隊が全滅してから**出す。
            if (i == St.Squads.Length - 1 && !sq.Deployed && !anyLost)
            { Map11Session.SetDestination(i, Dest.Home); continue; }

            if (full && St.Hurt(i)) { Map11Session.SetDestination(i, Dest.Home); continue; }

            int road = home[i];
            if (road < 0 || St.NextNode(road) is null)
            {
                road = -1;
                for (int r = 0; r < St.Stage.LaneCount; r++)
                    if (St.NextNode(r) is not null) { road = r; break; }
            }
            // 第177期 §2: **道を抜き切ったら敵の拠点へ。** 拠点なしの設定では奥が無いので
            // 第175期のまま拠点へ戻る（`CanHead` が偽なら `Plan` も出さない）。
            if (road < 0 && St.Portal.On && !St.Captured)
            { Map11Session.SetDestination(i, Dest.Portal(St.Graph, home[i] < 0 ? 0 : home[i])); continue; }
            Map11Session.SetDestination(i, road < 0 ? Dest.Home : Dest.Deep(St.Graph, road));
        }
    }

    /// <summary>
    /// 自己検査 (c) の組み直し。<b>頭なしで 3 つの操作を1回ずつ通す</b>——
    /// 同じ隊の席の入れ替え ／ 隊どうしの入れ替え ／ 控えの駒との交代。
    /// </summary>
    private void AutoReform()
    {
        bool a = St.SwapSeats(0, 0, 0, 3);                 // カド隊の 前1 ↔ 後1
        bool b = St.SwapSeats(0, 1, 1, 4);                 // カド隊 前3 ↔ かき回し隊 後3
        bool c = St.SwapWithBench(0, 2, 0);                // カド隊 中央 ↔ 控えの 1 枚目
        GD.Print($"MAP11_REFORM_SMOKE seat={a} across={b} bench={c}");
        for (int i = 0; i < St.Squads.Length; i++)
        {
            Map11State.Squad sq = St.Squads[i];
            string body = sq.Units is { } u
                ? string.Join(" / ", u.OrderBy(x => x.Slot)
                    .Select(x => $"{FormationRules.SeatNames[x.Slot]} {x.Def.Name}"))
                : "（定義のまま）";
            GD.Print($"MAP11_REFORM_SMOKE {sq.Label}: {body}");
        }
        GD.Print("MAP11_REFORM_SMOKE 控え: "
            + string.Join(" / ", St.Bench.Select(x => x.Def.Name)));
    }

    /// <summary>
    /// 自己検査 (d) の「拠点へ戻す」（第173期 §1-2）。<b>画面と同じ口を通す</b>
    /// ——`Send` → `Recall` → 組み直し → `CanSend` の順で、道の上の隊が拠点へ戻って
    /// 組み直せることを頭なしで確かめる。<b>盤面には何も残さない</b>（戻した隊はそのまま
    /// 通し確認の <see cref="AutoStep"/> が出し直す）。
    /// </summary>
    private void AutoRecall()
    {
        _selected = 0;
        Map11Session.Send(0, 0);
        bool onRoad = St.CanWithdraw(0) && !St.CanReform(0);
        // 第174期: 戻るのは**1 作戦ターンに1マス**になったので、拠点まで1歩ずつ下げる
        // （第173期の「一瞬で戻す」口＝`Map11State.Withdraw` は時間なしの版のために残してある）。
        while (St.Squads[0].Cell >= 0) St.StepBack(0);
        bool home = St.Squads[0].Road < 0 && St.CanReform(0);
        bool reformed = St.SwapSeats(0, 0, 0, 3);
        bool sendable = St.CanSend(0);
        GD.Print($"MAP11_RECALL_SMOKE onRoad={onRoad} home={home} reformed={reformed} sendable={sendable}");
        GD.Print("MAP11_RECALL_SMOKE " + St.Squads[0].Label + ": "
            + string.Join(" / ", St.Squads[0].Units!.OrderBy(x => x.Slot)
                .Select(x => $"{FormationRules.SeatNames[x.Slot]} {x.Def.Name}")));
    }

    // ---- 第177期: ボタンの経路を通す門（ポンの2巡目で踏んだ穴） ----

    /// <summary>
    /// <b>「▶ 進める」を押す経路</b>を頭なしで通す（<c>--map11-run-smoke</c>）。
    ///
    /// <para><b>既存の通し確認（<c>--map11-flow-smoke</c>）はこれを1度も通っていない</b>
    /// ——あちらは <see cref="AutoStep"/> という別のループで、
    /// <see cref="RunUntilEvent"/> も <see cref="StopReason"/> も呼ばない。
    /// <b>ポンの2巡目は「制圧した瞬間に勝ったのに結果画面が出ず、
    /// 「▶ 進める」も `Finished` で押せなくなって先へ進めない」</b>形で止まった。
    /// **見るのは1つだけ**——<b>終わっているのに結果画面が出ていない状態を作らないこと。</b></para>
    /// </summary>
    private bool _runSmoke;
    private static int _runSteps;

    private void RunSmokeStep()
    {
        if (_runSteps++ > 400)
        {
            GD.Print("MAP11_RUN_SMOKE_COMPLETE ok=False reason=step-limit");
            GetTree().Quit(1);
            return;
        }

        if (_resultOverlay.Visible)
        {
            GD.Print($"MAP11_RUN_SMOKE_COMPLETE won={St.Won} captured={St.Captured}"
                + $" battles={St.Battles} turns={St.Turn} resultShown=True ok=True");
            GetTree().Quit();
            return;
        }
        if (_encounterOverlay.Visible) { Fight(); return; }
        if (_siegeOverlay.Visible) { SiegeContinue(); Callable.From(RunSmokeStep).CallDeferred(); return; }   // 第457期: 通しの門は続けて戦う
        if (_interceptOverlay.Visible)
        {
            if (Map11Session.InterceptNode is { } node && St.NextInterceptor(node) is var pick && pick >= 0)
            { ChooseInterceptor(pick); Callable.From(RunSmokeStep).CallDeferred(); return; }
            _interceptOverlay.Visible = false;
        }

        AutoOrders();
        RunUntilEvent();
        // **これが門**——勝っている／負けているのに結果画面が出ていなければ、そこで詰む。
        if (St.Finished && !_resultOverlay.Visible && !_encounterOverlay.Visible
            && !_interceptOverlay.Visible)
        {
            GD.Print($"MAP11_RUN_SMOKE_COMPLETE ok=False reason=finished-without-result"
                + $" won={St.Won} captured={St.Captured} turns={St.Turn}");
            GetTree().Quit(1);
            return;
        }
        Callable.From(RunSmokeStep).CallDeferred();
    }

    private void BuildWorld()
    {
        _layout3d = null;
        if (Map3DMode.Active) { BuildWorld3D(); return; }   // 3D のジオラマ（`Map11Main.Map3DView.cs`）
        // 敵の拠点があるとカメラを引くので、盤の文字はそのぶん大きくする（距離の比）。
        _labelScale = (St.Stage.LaneCount > 2 ? WideLabelScale : St.Portal.On ? 1.40f : 1.0f) * St.Stage.ViewScale;   // 第458期: 引いた倍率ぶん大きく

        var sky = new ProceduralSkyMaterial
        {
            SkyTopColor = Color.FromHtml("#6d8790"),
            SkyHorizonColor = Color.FromHtml("#cfc5a6"),
            GroundBottomColor = Color.FromHtml("#243a31"),
            GroundHorizonColor = Color.FromHtml("#a7a37f"),
        };
        AddChild(new WorldEnvironment
        {
            Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Sky,
                Sky = new Sky { SkyMaterial = sky },
                AmbientLightSource = Godot.Environment.AmbientSource.Color,
                AmbientLightColor = Color.FromHtml("#a7beb3"),
                AmbientLightEnergy = 0.8f,
                TonemapMode = Godot.Environment.ToneMapper.Filmic,
            },
        });
        AddChild(new DirectionalLight3D
        {
            RotationDegrees = new Vector3(-52, -36, 0),
            LightEnergy = 1.05f,
        });

        AddChild(new MeshInstance3D
        {
            Mesh = new PlaneMesh { Size = new Vector2(90, 60) * (St.Stage.ViewScale == 1f ? 1f : 1.8f) },   // 第458期: 引いた盤（1-3）は地面も広げる
            MaterialOverride = CampaignMain.MakeMaterial(Color.FromHtml("#557343"), roughness: 0.96f),
        });

        // 道（拠点 → 区画0 → 区画1 → 敵の拠点 の帯）。位置を教えるだけの板。
        // **第177期: 道の奥は敵の拠点で合流する**ので、最後の1本は2 本とも同じ点へ伸びる。
        // 第438期: **盤の辺から引く**（1-1 の辺は第437期の帯と同じ順に並んでいる）。
        // 第440期 §3-2: **横の辺（経路をまたぐ・敵は通らない）は色を変えて細く**する。
        // 第442期 §0-5: 色だけでは「行き来できる道」に読めなかった（第441期 問い8）——**点線**にして形で分けた。追記 B4 で床板・欄干のある小橋へ。
        foreach ((int ea, int eb) in St.Graph.Edges)
            if (St.Graph.IsCross(ea, eb)) AddFootbridge(PosOf(ea), PosOf(eb));
            else AddStrip(PosOf(ea), PosOf(eb), Color.FromHtml("#8b7756"));

        // 第177期 §2: 道が1本伸びたぶん、カメラを引いて奥まで入れる。
        // 第177期 §2: 道が1本伸びたぶん、**引いて奥まで入れる**。
        // 左右のパネル（合わせて 800 px 強）に隠れない幅に収める必要がある。
        bool portal = St.Portal.On;
        // 第440期: 経路が 3 本の盤（1-2）は**縦に 1.4 倍広い**ので、さらに引く（1-1 は第439期のまま）。
        bool wide = St.Stage.LaneCount > 2;
        _camera = new Camera3D
        {
            Position = wide ? WideCamera
                     : portal ? new Vector3(9.0f, 45.0f, 35.0f) : new Vector3(8.0f, 31.0f, 26.0f),
            Fov = 50,
        };
        AddChild(_camera);
        _camera.LookAt(wide ? WideLook : new Vector3(portal ? 9.0f : 8.0f, 0, 0), Vector3.Up);

        // 拠点
        var home = new Node3D { Position = BasePos };
        AddChild(home);
        home.AddChild(new MeshInstance3D
        {
            Mesh = new CylinderMesh { TopRadius = 2.4f, BottomRadius = 2.7f, Height = 0.4f, RadialSegments = 12 },
            Position = new Vector3(0, 0.2f, 0),
            MaterialOverride = CampaignMain.MakeMaterial(Color.FromHtml("#6a6b58"), roughness: 0.95f),
        });
        _homeLabel = WorldLabel("拠点", new Vector3(2.4f, 0.9f, 3.1f), 30, PlayerColor);
        home.AddChild(_homeLabel);

        // 空きマス（第174期）。**位置を教えるためだけの薄い板**で、判定は1つも持たない。
        for (int road = 0; road < St.Stage.LaneCount; road++)
        {
            var m = new Marker(this, PosOf(St.Graph.Lanes[road][0]), Color.FromHtml("#6f6a52"), 1.1f);
            m.Set("", Color.FromHtml("#6f6a52"));
            _cellMarkers.Add(m);
        }

        for (int road = 0; road < St.Stage.LaneCount; road++)
            for (int i = 0; i < St.Stage.Lanes[road].Count; i++)
            {
                var m = new Marker(this, PosOf(St.Nodes[road][i].Pos), EnemyColor, 2.0f);   // 第449期: 動かない守備隊は敵の拠点に立つ（盤の出発点の数を超える）
                _nodeMarkers.Add(m);
            }

        for (int s = 0; s < St.Squads.Length; s++)
        {
            _squadMarkers.Add(new Marker(this, BasePos, PlayerColor, 1.3f));
            // 第175期 §1-2 —— 隊から行き先への矢印。**判定は1つも持たない**（見せるだけ）。
            _arrows.Add(new Arrow(this, PlayerColor));
        }

        // ---- 第177期 §2: 敵の拠点（ワープポータル） ----
        if (!portal) return;

        var ring = new Node3D { Position = PortalPos };
        AddChild(ring);
        ring.AddChild(new MeshInstance3D
        {
            Mesh = new TorusMesh { InnerRadius = 2.6f, OuterRadius = 3.4f, RingSegments = 24 },
            Position = new Vector3(0, 0.12f, 0),
            MaterialOverride = CampaignMain.MakeMaterial(Color.FromHtml("#5b4a6b"), roughness: 0.75f),
        });
        _portalMarker = new Marker(this, PortalPos, EnemyColor, 2.2f);

        // 中間拠点は砦・野営地・関所の絵と名札。所有者は State の値だけを読む。
        foreach (MapGraph.Cell c in St.Graph.Cells.Where(c => c.Kind == MapGraph.Kind.Outpost))
        {
            Vector3 at = PosOf(c.Id);
            AddOutpostArt(c.Id);
            Label3D name = WorldLabel(c.Name, new Vector3(at.X - (c.Lane == 1 ? 5.5f : 0), 0.6f, at.Z + 5.8f), 30, EnemyColor);
            AddChild(name);
            _outpostMarks.Add((c.Id, name));
        }

        // 拠点どうしを結ぶ点線。**制圧してから見せる**（それまでは通れない）。
        Vector3 a = BasePos, b = PortalPos;
        const int dashes = 14;
        for (int i = 0; i < dashes; i++)
        {
            Vector3 at = a.Lerp(b, (i + 0.5f) / dashes) + new Vector3(0, 0, i % 2 == 0 ? -0.4f : 0.4f);
            var dash = new MeshInstance3D
            {
                Mesh = new BoxMesh { Size = new Vector3(1.4f, 0.05f, 0.5f) },
                Position = new Vector3(at.X, 0.10f, at.Z),
                MaterialOverride = CampaignMain.MakeMaterial(GoldColor, roughness: 0.6f,
                                                             emission: GoldColor * 0.4f),
                Visible = false,
            };
            AddChild(dash);
            _warpDashes.Add(dash);
        }
    }

    /// <summary>湧いた敵部隊の板を、必要な数だけ用意する（<b>数える以外のことはしない</b>）。</summary>
    private Marker SpawnMarker(int index)
    {
        while (_spawnMarkers.Count <= index)
            _spawnMarkers.Add(new Marker(this, PortalPos, EnemyColor, 1.7f));
        return _spawnMarkers[index];
    }

    // =================================================================================
    // 第175期 §1-2 —— 盤のマスを押して行き先を決める
    //
    // **盤は 3D だが、札は 2D で重ねる**（`Camera3D.UnprojectPosition` で座標を引くだけ）
    // ——当たり判定の体（`Area3D`）と光線を足さずに済み、`_Process` で位置を追うだけで動く。
    // **判定は1つも持たない**: 押されたら `Map11Session.SetDestination` を呼ぶだけ。
    // =================================================================================

    /// <summary>盤の上の行き先の札1枚。</summary>
    private sealed class DestButton
    {
        public required Dest Dest { get; init; }
        public required Button Node { get; init; }
        public required Vector3 World { get; init; }
        /// <summary>札を置く向き（拠点は下、道の上は下）。</summary>
        public required Vector2 Offset { get; init; }
    }

    private void BuildDestButtons(Control root)
    {
        var layer = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        layer.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(layer);

        void Add(Dest dest, Vector3 world, Vector2 offset)
        {
            var b = new Button
            {
                Text = "",
                FocusMode = Control.FocusModeEnum.None,
                Size = new Vector2(140, 26),
                MouseFilter = Control.MouseFilterEnum.Stop,
            };
            b.AddThemeFontSizeOverride("font_size", 12);
            b.Pressed += () => PickDestination(dest);
            layer.AddChild(b);
            var pick = new DestButton { Dest = dest, Node = b, World = world, Offset = offset };
            _destButtons.Add(pick);
            b.MouseEntered += () => _hoverDestination = pick;
            b.MouseExited += () => { if (_hoverDestination == pick) _hoverDestination = null; };
            b.FocusEntered += () => _hoverDestination = pick;
            b.FocusExited += () => { if (_hoverDestination == pick) _hoverDestination = null; };
        }

        // 札は<b>いつも板の真下</b>（道で揃える）。名前は板の上、前進の予告はさらにその上。
        // 第438期: 札は**盤のマス**から引く（経路ごと・拠点の隣から奥へ）。
        Add(Dest.Home, BasePos, new Vector2(-70, 78));
        var added = new HashSet<int>();   // 第458期: 1-3 の分かれ道は 3 本の経路の先頭に重なる——札は 1 枚
        for (int road = 0; road < St.Graph.Lanes.Count; road++)
            for (int cell = 0; cell < St.Graph.Lanes[road].Length; cell++)
                // **空きマス（0）だけ1段下げる**——拠点のすぐ隣なので、同じ段だと札が重なる。
                if (added.Add(St.Graph.Lanes[road][cell]))
                    Add(Dest.Of(St.Graph, St.Graph.Lanes[road][cell]), PosOf(St.Graph.Lanes[road][cell]),
                        new Vector2(-70, cell == 0 ? 62 : 32));

        // 第177期 §2 —— 敵の拠点。**北と南は同じ1点**なので、札は道ごとに縦に並べる
        // （どちらの道を通って向かうかは、行き先ではなく<b>道</b>が決める）。
        // **板の名前より下**に置く（上に置くと「湧くまで あと n」が隠れる）。
        if (!St.Portal.On) return;
        for (int road = 0; road < St.Graph.Lanes.Count; road++)
            Add(Dest.Portal(St.Graph, road), PortalPos, new Vector2(-70, 40 + 30 * road));
    }

    /// <summary>
    /// 行き先を決めた（<b>盤面は1ビットも動かない</b>——動くのは「進める」を押したとき）。
    /// </summary>
    private void PickDestination(Dest dest)
    {
        if (St.Finished || Map11Session.TurnRunning) return;
        Map11State.Squad s = St.Squads[_selected];
        if (s.Lost) { ShowToast($"{s.Label} は失われています", EnemyColor, 3.0f); return; }
        if (!dest.AtHome && !St.CanSend(_selected))
        { ShowToast($"{s.Label} は 0 枚です（1 枚以上にしてください）", EnemyColor, 3.0f); return; }

        if (_reform) { _reform = false; ClearHold(); }
        Map11Session.SetDestination(_selected, dest);
        // 第480期 追記 4: 撤退の局面で勇者のマスを行き先にした隊は殿（行き先が勇者を追う）。
        if (HunterBoard && St.Rout && St.Hero is { Cleared: false } rearHero && dest.Id == rearHero.Pos) Map11Session.SetRear(_selected);
        _guideSquadChosen = _guideDestinationChosen = true;
        _guideEventCell = null;
        // 行き先の道の中身を右に出しておく（決める瞬間の隣に相手を置く・第171期 §1-3）。
        if (!dest.AtHome && (St.FrontFoe(dest.Road) ?? St.PortalFoe()) is { } next)
            ShowFoe(next);
        if (EmptiesHome(_selected, dest) && Map3DMode.Active) { }   // 第479期: 3D は文を出さない（拠点の名札が赤く点滅する・歩いてくる敵の点線が太くなる）
        else if (EmptiesHome(_selected, dest))   // 第476期 §2-2: 止めはしない
            ShowToast($"拠点が空になります（{s.Label}: {Map11Orders.Describe(St, _selected, dest)}）——敵が着けば陥落{NextArrivalText()}", EnemyColor, 5.0f);
        else ShowToast($"{s.Label}: {Map11Orders.Describe(St, _selected, dest)}", PlayerColor, 3.0f);
        Refresh();
    }

    /// <summary>
    /// その行き先を選ぶと拠点に隊が 1 つも残らないか（第476期 §2-2・<b>表示だけ</b>——確かめの 1 行を出す盤 <see cref="MapStage.WarnEmptyHome"/> でだけ真になる）。
    /// 拠点にいて、ほかに拠点で待つ（行き先が拠点の）出せる隊がいないとき。
    /// </summary>
    private static bool EmptiesHome(int squad, Dest dest)
        => St.Stage.WarnEmptyHome && !dest.AtHome && !St.HomeLost && !St.Captured && St.Squads[squad].Pos == St.Graph.Home
           && !Enumerable.Range(0, St.Squads.Length).Any(i => i != squad && St.CanSend(i) && St.Squads[i].Units is { Count: > 0 }
                                                             && St.Squads[i].Pos == St.Graph.Home && Map11Session.Destinations[i].AtHome);

    /// <summary>札の位置と文字を引き直す（カメラは動かないが、画面の大きさは変わる）。</summary>
    private void RefreshDestButtons()
    {
        bool busy = St.Finished || Map11Session.TurnRunning;
        Map11State.Squad sel = St.Squads[_selected];
        // 第177期 §2（第176期 §3-1 #3）——**札に「〈隊名〉をここへ」を出す。**
        // 隊の名前は短くする（盤の上は狭い）——末尾の「隊」を落とすだけ。
        string who = sel.Label.EndsWith("隊", StringComparison.Ordinal)
            ? sel.Label[..^1] : sel.Label;
        foreach (DestButton d in _destButtons)
        {
            d.Node.Visible = !_reform && (_guideSquadChosen || (_guideEventCell is not null && _toastClock > 0));
            Vector2 p = _camera.UnprojectPosition(d.World);
            d.Node.Position = p + d.Offset;
            // **行けない行き先は押せない**——抜け切った道（拠点なしのとき）と、
            // 敵の拠点がない設定での敵の拠点。
            bool cleared = !d.Dest.AtHome && !St.CanHead(d.Dest.Road);
            d.Node.Disabled = busy || sel.Lost || cleared || (!d.Dest.AtHome && !St.CanSend(_selected))
                              || (d.Dest.AtHome && St.HomeLost);   // 第459期 §1-4: 落ちた拠点へは戻れない
            bool here = Map11Session.Destinations[_selected] == d.Dest;
            string place = d.Dest.AtHome ? "拠点"
                : d.Dest.IsPortal ? (St.Captured ? "第2拠点" : "敵の拠点")
                : PlaceName(d.Dest.Id);
            if (d.Dest.IsPortal) place = $"{place}（{St.Stage.LaneMark(d.Dest.Road)}）";
            // 第459期 §2: 選んだ隊がそこまで歩く作戦ターン（横の辺を通る道も同じ数で）。
            string eta = !cleared && TurnsToDest(_selected, d.Dest) is { } steps ? $" ・ あと {steps}" : "";
            d.Node.Text = here ? $"◆ {place}{eta}"
                        : cleared ? place
                        : $"{place} ← {who}{eta}";
            if (d.Dest.AtHome && St.HomeLost) d.Node.Text = "⛓ 拠点 ⛓";
            d.Node.TooltipText = $"{sel.Label} をここへ";
            d.Node.Modulate = here ? new Color(1.0f, 0.90f, 0.62f)
                            : cleared || (d.Dest.AtHome && St.HomeLost) ? new Color(.55f, .55f, .55f, .65f) : Colors.White;
        }
    }

    /// <summary>横の辺の色（第440期・道の土色と見分けが付く青灰）。</summary>
    private static readonly Color CrossColor = Color.FromHtml("#6f8f99");

    /// <summary>1-2（経路 3 本）のカメラと文字の大きさ（第440期・1-1 の値から縦の広さの比で引いた）。</summary>
    private static readonly Vector3 WideCamera = new(9.0f, 48.0f, 38.0f);
    private static readonly Vector3 WideLook = new(9.0f, 0, 1.0f);
    private const float WideLabelScale = 1.45f;

    private void AddStrip(Vector3 from, Vector3 to, Color color, float width = 1.6f)
    {
        Vector3 mid = (from + to) * 0.5f;
        float len = from.DistanceTo(to);
        var node = new MeshInstance3D
        {
            Mesh = new BoxMesh { Size = new Vector3(width, 0.04f, len) },
            Position = new Vector3(mid.X, 0.03f, mid.Z),
            MaterialOverride = CampaignMain.MakeMaterial(color, roughness: 1.0f),
        };
        node.LookAtFromPosition(node.Position, new Vector3(to.X, 0.03f, to.Z), Vector3.Up);
        AddChild(node);
    }

    /// <summary>
    /// 点線の帯（第442期 §0-5・横の辺）。長さ <c>Dash</c> の板を <c>Gap</c> おきに並べる。両端は少し空ける（マスの板に食い込ませない）。
    /// </summary>
    private void AddDashedStrip(Vector3 from, Vector3 to, Color color, float width)
    {
        const float Dash = 1.3f, Gap = 0.8f, Margin = 1.2f;
        float len = from.DistanceTo(to) - 2 * Margin;
        if (len <= Dash) { AddStrip(from, to, color, width); return; }
        Vector3 dir = (to - from).Normalized();
        int n = Math.Max(1, (int)((len + Gap) / (Dash + Gap)));
        float used = n * Dash + (n - 1) * Gap;
        Vector3 start = from + dir * (Margin + (len - used) / 2);
        for (int i = 0; i < n; i++)
        {
            Vector3 a = start + dir * (i * (Dash + Gap));
            AddStrip(a, a + dir * Dash, color, width);
        }
    }

    /// <summary>
    /// 盤の文字の大きさ（第177期 §2）。<b>カメラを引いたぶんだけ戻す</b>——
    /// <see cref="Label3D"/> はワールド座標なので、引くとそのまま小さくなって読めなくなる。
    /// </summary>
    private static float _labelScale = 1.0f;

    private static Label3D WorldLabel(string text, Vector3 offset, int size, Color color) => new()
    {
        Text = text,
        Position = offset,
        Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
        Font = new SystemFont
        {
            FontNames = new[] { "Yu Gothic UI", "Meiryo", "Noto Sans CJK JP", "Segoe UI" },
            AllowSystemFallback = true,
        },
        FontSize = size,
        PixelSize = 0.021f * _labelScale,
        Modulate = color,
        OutlineModulate = new Color(0.01f, 0.015f, 0.012f, 0.95f),
        OutlineSize = 8,
        NoDepthTest = true,
    };

    /// <summary>盤上の札（板1枚 ＋ 文字）。<b>数字を出すためだけの物</b>。</summary>
    private sealed class Marker
    {
        private bool _unitBadge;
        private bool _mapCaption;
        public bool Shown { get; private set; }
        public string Caption => _label.Text;
        public string Note => Shown ? _note.Text : "";
        public Color NoteColor => _note.Modulate;
        public void UseBadge() { _unitBadge = true; _disc.Visible = _label.Visible = _note.Visible = false; }
        public void UseMapCaption() { _mapCaption = true; _label.Visible = _note.Visible = false; }
        private readonly MeshInstance3D _disc;
        private readonly Label3D _label;
        /// <summary>第175期 §1-3 —— 盤の上の「あと n ／ →」。<b>札の下に大きめで出す。</b></summary>
        private readonly Label3D _note;
        private readonly StandardMaterial3D _material;
        private readonly float _radius;
        private Vector3 _from, _to;
        private float _slide, _slideFor;
        private float _clock;
        private bool _pulse;
        /// <summary>第177期 §2（第176期 §3-1 #3）——<b>選んでいる隊を盤の上で光らせる</b>。</summary>
        private bool _glow;
        private Color _color;
        public Node3D Root { get; }

        public Marker(Node parent, Vector3 position, Color color, float radius)
        {
            Root = new Node3D { Position = position };
            _from = _to = position;
            _radius = radius;
            parent.AddChild(Root);
            _material = CampaignMain.MakeMaterial(color, roughness: 0.7f, emission: color * 0.25f);
            _disc = new MeshInstance3D
            {
                Mesh = new CylinderMesh { TopRadius = radius, BottomRadius = radius, Height = 0.3f, RadialSegments = 20 },
                Position = new Vector3(0, 0.16f, 0),
                MaterialOverride = _material,
            };
            Root.AddChild(_disc);
            _label = WorldLabel("", new Vector3(0, radius + 1.9f, 0), 28, Colors.White);
            Root.AddChild(_label);
            _note = WorldLabel("", new Vector3(0, radius + 4.2f, 0), 40, GoldColor);
            _note.Visible = false;
            Root.AddChild(_note);
        }

        public void Set(string text, Color color, bool visible = true)
        {
            _label.Text = text;
            _color = color;
            _material.AlbedoColor = color;
            _material.Emission = color * (_glow ? 0.85f : 0.25f);
            Shown = visible;
            _disc.Visible = visible && !_unitBadge;
            _label.Visible = visible && !_unitBadge && !_mapCaption;
            if (!visible) { _note.Visible = false; _pulse = false; _glow = false; }
        }

        /// <summary>光らせる（<b>見た目だけ</b>——判定は1つも通らない）。</summary>
        public void SetGlow(bool on)
        {
            if (_glow == on) return;
            _glow = on;
            _material.Emission = _color * (on ? 0.85f : 0.25f);
            _label.FontSize = on ? 32 : 28;
            _label.OutlineSize = on ? 14 : 8;
        }

        /// <summary>
        /// 第175期 §1-3 —— <b>「あと n ターンで前進」を盤の上に出す</b>（右のパネルからは消した）。
        /// <paramref name="pulse"/> が真なら札が脈打つ（<c>n = 1</c>）。
        /// </summary>
        public void SetNote(string text, Color color, bool pulse)
        {
            _note.Text = text;
            _note.Modulate = color;
            _note.Visible = text.Length > 0 && Shown && !_unitBadge && !_mapCaption;
            _pulse = pulse && text.Length > 0 && Shown;
        }

        public void MoveTo(Vector3 position)
        {
            Root.Position = _from = _to = position;
            _slide = _slideFor = 0;
        }

        /// <summary>
        /// 第175期 §1-3 —— <b>1 マス滑らせる</b>（瞬間移動させない）。
        /// 行き先が同じなら何もしない。
        /// </summary>
        public void SlideTo(Vector3 position, float seconds = 0.45f)
        {
            if (_to.IsEqualApprox(position)) return;
            if (Root.Position.DistanceTo(position) < 0.01f) { MoveTo(position); return; }
            _from = Root.Position;
            _to = position;
            _slide = _slideFor = seconds;
        }

        public void Tick(double delta)
        {
            _clock += (float)delta;
            if (_slide > 0)
            {
                _slide -= (float)delta;
                float t = _slideFor <= 0 ? 1 : Mathf.Clamp(1 - _slide / _slideFor, 0, 1);
                Root.Position = _from.Lerp(_to, t * t * (3 - 2 * t));   // なめらかに
                if (_slide <= 0) Root.Position = _to;
            }
            float k = _pulse ? 1 + 0.10f * Mathf.Sin(_clock * 6.0f) : 1;
            if (_glow) k *= 1.10f + 0.05f * Mathf.Sin(_clock * 3.2f);
            _disc.Scale = new Vector3(k, 1, k);
        }
    }

    /// <summary>
    /// 第175期 §1-2 —— 隊から行き先への矢印。<b>判定も規則も1つも持たない。</b>
    /// </summary>
    private sealed class Arrow
    {
        private readonly Node3D _root;
        private readonly MeshInstance3D _shaft;
        private readonly MeshInstance3D _head;
        /// <summary>
        /// 第177期 §2（第176期 §3-1 #2）——<b>矢印は途中の敵で止め、その先は点線</b>にする。
        /// 「行き先まで一直線に行ける」と読めてしまうのが第175期の観察ログの宿題2 だった。
        /// </summary>
        private readonly List<MeshInstance3D> _dashes = new();

        private readonly float _y;

        /// <param name="width">太さの倍率（第440期・敵の矢印は太く短く・味方は 1）。</param>
        /// <param name="y">高さ（第440期・敵の矢印は板の上に浮かせる——板の下に隠れて見えなかった）。</param>
        public Arrow(Node parent, Color color, float width = 1.0f, float y = 0.35f)
        {
            _y = y;
            _root = new Node3D();
            parent.AddChild(_root);
            StandardMaterial3D mat = CampaignMain.MakeMaterial(color, roughness: 0.8f,
                                                               emission: color * 0.35f);
            _shaft = new MeshInstance3D
            {
                Mesh = new BoxMesh { Size = new Vector3(0.34f * width, 0.05f, 1) },
                MaterialOverride = mat,
            };
            _root.AddChild(_shaft);
            _head = new MeshInstance3D
            {
                Mesh = new CylinderMesh
                {
                    TopRadius = 0, BottomRadius = 0.52f * width, Height = 1.1f, RadialSegments = 10,
                },
                RotationDegrees = new Vector3(-90, 0, 0),   // +Y を -Z（LookAt の向き）へ倒す
                MaterialOverride = mat,
            };
            _root.AddChild(_head);
            StandardMaterial3D faint = CampaignMain.MakeMaterial(color, roughness: 0.9f,
                                                                 emission: color * 0.18f);
            faint.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
            faint.AlbedoColor = new Color(color.R, color.G, color.B, 0.45f);
            for (int i = 0; i < 10; i++)
            {
                var dash = new MeshInstance3D
                {
                    Mesh = new BoxMesh { Size = new Vector3(0.26f, 0.05f, 0.7f) },
                    MaterialOverride = faint,
                    Visible = false,
                };
                parent.AddChild(dash);
                _dashes.Add(dash);
            }
            _root.Visible = false;
        }

        /// <summary>
        /// <paramref name="stop"/> まで実線、そこから <paramref name="to"/> までを点線で描く。
        /// <paramref name="stop"/> が <paramref name="to"/> と同じなら点線は出ない。
        /// </summary>
        public void Set(Vector3 from, Vector3 stop, Vector3 to)
        {
            float len = from.DistanceTo(stop);
            if (len < 0.5f) _root.Visible = false;
            else
            {
                _root.Visible = true;
                _root.Position = new Vector3(from.X, _y, from.Z);
                _root.LookAt(new Vector3(stop.X, _y, stop.Z), Vector3.Up);
                float body = Math.Max(0.2f, len - 1.1f);
                _shaft.Position = new Vector3(0, 0, -body * 0.5f);
                _shaft.Scale = new Vector3(1, 1, body);
                _head.Position = new Vector3(0, 0, -body - 0.55f);
            }

            float tail = stop.DistanceTo(to);
            for (int i = 0; i < _dashes.Count; i++)
            {
                MeshInstance3D d = _dashes[i];
                if (tail < 1.0f) { d.Visible = false; continue; }
                Vector3 at = stop.Lerp(to, (i + 0.5f) / _dashes.Count);
                d.Visible = true;
                d.Position = new Vector3(at.X, _y - 0.05f, at.Z);
                d.LookAtFromPosition(d.Position, new Vector3(to.X, _y - 0.05f, to.Z), Vector3.Up);
            }
        }

        public void Hide()
        {
            _root.Visible = false;
            foreach (MeshInstance3D d in _dashes) d.Visible = false;
        }
    }

    // =================================================================================
    // UI
    // =================================================================================

    /// <summary>
    /// 控えの駒（第172期 §1-2）。<b>組み直しの最中だけ押せる。</b>
    /// 第177期 §3: 自分で組む通しでは、ここが<b>手札</b>になる（15 枚）。
    /// </summary>
    private void AddBench(VBoxContainer col)
    {
        _benchTitle = UiKit.Text("控えの駒（拠点で交代できます）", 12, UiKit.Faint);
        col.AddChild(_benchTitle);
        _benchList = new VBoxContainer();
        _benchList.AddThemeConstantOverride("separation", 4);
        col.AddChild(Scroll(_benchList, St.Draft ? 190 : 116));
    }

    /// <summary>
    /// 線の凡例（第173期 §1-1）。<b>色の出どころは <see cref="SeatLinks.ColorOf"/> の1本</b>
    /// ——ここで色を書き直さない（同じ言葉の表を2つ作らない・第124期 §4）。
    /// </summary>
    private static Control LinkLegend()
    {
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 10);
        foreach (Map11Relations.LinkSign sign in new[]
                 {
                     Map11Relations.LinkSign.Gain, Map11Relations.LinkSign.Loss,
                     Map11Relations.LinkSign.Both,
                 })
            row.AddChild(UiKit.Text("■ " + Map11Relations.LabelOf(sign), 11, SeatLinks.ColorOf(sign)));
        row.AddChild(UiKit.Text("┄ 条件つき（殴ったとき等）", 11, UiKit.Faint));
        return row;
    }

    /// <summary>中身が溢れても読めるように包む。</summary>
    private static ScrollContainer Scroll(Control content, int height)
    {
        content.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        var scroll = new ScrollContainer
        {
            CustomMinimumSize = new Vector2(0, height),
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        };
        scroll.AddChild(content);
        return scroll;
    }

    private static PanelContainer Panel()
    {
        var panel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop };
        panel.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.03f, 0.05f, 0.043f, 0.94f), UiKit.Line));
        return panel;
    }

    private Control Modal(Control root, int halfWidth, int halfHeight,
                          out VBoxContainer column, string tag, Color tagColor)
    {
        var overlay = new ColorRect
        {
            Color = new Color(0.005f, 0.01f, 0.008f, 0.78f),
            MouseFilter = Control.MouseFilterEnum.Stop,
            Visible = false,
        };
        overlay.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(overlay);
        PanelContainer modal = Panel();
        modal.AnchorLeft = modal.AnchorRight = 0.5f;
        modal.AnchorTop = modal.AnchorBottom = 0.5f;
        modal.OffsetLeft = -halfWidth;
        modal.OffsetRight = halfWidth;
        modal.OffsetTop = -halfHeight;
        modal.OffsetBottom = halfHeight;
        overlay.AddChild(modal);
        column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 10);
        modal.AddChild(column);
        column.AddChild(UiKit.Text(tag, 11, tagColor));
        return overlay;
    }

    private void BuildEncounterOverlay(Control root)
    {
        _encounterOverlay = Modal(root, 360, 200, out VBoxContainer col, "ENCOUNTER", EnemyColor);
        _encounterTitle = UiKit.Text("", 24, Colors.White);
        col.AddChild(_encounterTitle);
        _encounterFaces = new HBoxContainer();
        _encounterFaces.AddThemeConstantOverride("separation", 18);
        col.AddChild(_encounterFaces);
        // 第171期 §1-3 ——「決める瞬間の隣」に、**隊の勝ち筋**と**敵のルール**を上下に並べる。
        // **同じ語は同じ色**（ターン外の行動／回復／1発）。**良し悪しの語は足さない**（案B のまま）。
        _encounterBody = new RichTextLabel
        {
            BbcodeEnabled = true,
            FitContent = true,
            ScrollActive = false,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill,
        };
        _encounterBody.AddThemeFontSizeOverride("normal_font_size", 14);
        _encounterBody.AddThemeColorOverride("default_color", Color.FromHtml("#ccd5cb"));
        col.AddChild(_encounterBody);
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 10);
        col.AddChild(row);
        // 第174期: **引き返す口はここには無い。** 進んだ先に敵がいればその場で戦闘で、
        // 引き返すのは「戻る」という**作戦ターンを1つ使う行動**になった（§2-1）。
        Button fight = UiKit.ActionButton("戦う", GoldColor);
        fight.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        fight.Pressed += Fight;
        row.AddChild(fight);
    }

    /// <summary>
    /// 拠点の迎撃（第174期 §2-1）。<b>敵が拠点まで来たら、拠点にいる隊を1つ選んで戦わせる。</b>
    /// 負ければ次の隊へ。<b>拠点に隊が1つもいなければ陥落</b>——その判定は
    /// <see cref="Map11State.AdvanceFoes"/> / <see cref="Map11State.CloseIntercept"/> が持つ。
    /// </summary>
    private void BuildInterceptOverlay(Control root)
    {
        _interceptOverlay = Modal(root, 330, 190, out VBoxContainer col, "INTERCEPT", EnemyColor);
        _interceptTitle = UiKit.Text("", 22, Colors.White);
        _interceptTitle.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        col.AddChild(_interceptTitle);
        col.AddChild(UiKit.Text(Map3DMode.Active ? "出す隊を選ぶ" : "拠点にいる隊を1つ選んでください（抜けなければ次の隊）", 13, UiKit.Faint));
        _interceptList = new VBoxContainer();
        _interceptList.AddThemeConstantOverride("separation", 6);
        _interceptList.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        col.AddChild(_interceptList);
    }

    private void BuildConfirmOverlay(Control root)
    {
        _confirmOverlay = Modal(root, 300, 72, out VBoxContainer col, "CHECK", GoldColor);
        _confirmBody = UiKit.Text("", 16, Colors.White);
        _confirmBody.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        col.AddChild(_confirmBody);
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 10);
        col.AddChild(row);
        Button go = UiKit.ActionButton("このまま出る", GoldColor);
        go.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        go.Pressed += () =>
        {
            _incompleteOk = St;
            _confirmOverlay.Visible = false;
            System.Action? next = _confirmGo;
            _confirmGo = null;
            next?.Invoke();
        };
        row.AddChild(go);
        Button back = UiKit.ActionButton("組み直す", UiKit.Muted);
        back.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        back.Pressed += () =>
        {
            _confirmOverlay.Visible = false;
            _confirmGo = null;
            _reform = St.CanReform(_selected);
            ClearHold();
            Refresh();
        };
        row.AddChild(back);
    }

    /// <summary>
    /// 第440期 §4-2 —— <b>余りの駒があるのに 5 枚未満の隊がいる</b>まま始めようとしたら、1 度だけ聞く。
    /// 聞いたら true（呼び手はそこで止まり、「このまま出る」で <paramref name="go"/> が呼ばれる）。
    /// <b>1 枚の隊は禁止しない</b>（規則として正しい）。手札から組んでいる間（<see cref="Map11Session.Drafting"/>）だけで、
    /// 「既定の3隊で始める」は余りが 0 枚になるので出ない。<b>1 枚も配っていない手は聞かない</b>
    /// （第439期のまま——時計を動かせば 2 刻で陥落する）。
    /// </summary>
    private bool AskIncomplete(System.Action go)
    {
        if (!Map11Session.Drafting || St.Bench.Count == 0 || ReferenceEquals(_incompleteOk, St)) return false;
        if (!St.Squads.Any(s => s.Units is { Count: > 0 })) return false;
        var thin = St.Squads.Where(s => !s.Lost && (s.Units?.Count ?? 0) < FormationRules.PlayableSlots.Length).ToList();
        if (thin.Count == 0) return false;
        _confirmBody.Text = string.Join("・", thin.Select(s => $"{s.Label}は {s.Units?.Count ?? 0} 枚"))
            + $"です（余り {St.Bench.Count} 枚）。このまま出ますか";
        _confirmGo = go;
        _confirmOverlay.Visible = true;
        return true;
    }

    private void BuildResultOverlay(Control root)
    {
        // 第442期 §0-1: **本文は箱の中でスクロールする**（第441期は本文が伸びて「もう一度」が画面の外へ押し出され、
        // 再起動しないと遊び直せなかった）。箱の高さは固定し、ボタンは常に箱の下。
        _resultOverlay = Modal(root, 340, 300, out VBoxContainer col, "RESULT", GoldColor);
        Control resultPanel = (Control)_resultOverlay.GetChild(0);
        resultPanel.AnchorTop = 0;
        resultPanel.AnchorBottom = 1;
        resultPanel.OffsetTop = 90;
        resultPanel.OffsetBottom = -90;
        _resultTitle = UiKit.Text("", 26, Colors.White);
        col.AddChild(_resultTitle);
        _resultBody = UiKit.Text("", 14, Color.FromHtml("#ccd5cb"));
        _resultBody.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        var resultContent = new VBoxContainer();
        _resultFaces = new VBoxContainer();
        resultContent.AddChild(_resultFaces);
        resultContent.AddChild(_resultBody);
        ScrollContainer bodyScroll = Scroll(resultContent, 0);
        _resultScroll = bodyScroll;
        bodyScroll.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        col.AddChild(bodyScroll);
        Button again = UiKit.ActionButton("もう一度", GoldColor);
        _replayButton = again;
        again.CustomMinimumSize = new Vector2(0, 44);
        again.Pressed += OnResultAgain;   // 第460期: 1 章では「次へ」「やり直す」にもなる（`Map11Main.Chapter.cs`）
        col.AddChild(again);
        // 第460期 §A-3: 1 章で負けたときだけ「やめる（1 章の結果へ）」。
        _resultQuit = UiKit.ActionButton("やめる（1 章の結果へ）", UiKit.Muted);
        _resultQuit.CustomMinimumSize = new Vector2(0, 36);
        _resultQuit.Visible = false;
        _resultQuit.Pressed += OnResultQuit;
        col.AddChild(_resultQuit);
    }

    // =================================================================================
    // 操作
    // =================================================================================

    private void Select(int index)
    {
        _showSquadDetail = !_reform && !Map3DMode.Active;   // 3D では盤を隠さない（配置は「配置を見る」で開く）
        _showFoes = _showHistory = false;
        _guideSquadChosen = true;
        _guideDestinationChosen = false;
        _guideEventCell = null;
        // 隊を替えたら図の選択は外す（前の隊の席が選ばれたまま残ると読み違える）。
        if (_selected != index) _squadPick = -1;
        _selected = index;
        Refresh();
    }

    /// <summary>その隊がこの作戦ターンに何をするか（隊の札と案内に同じものを出す）。</summary>
    /// 第459期 §2: 行き先に着いていなければ「（あと n）」を添える（盤の最短路の歩数 ＝ 作戦ターン数・横の辺も同じ数で・表示だけ）。
    private static string OrderText(int squad)
        => Map11Session.OrderText(squad) + (TurnsToDest(squad, Map11Session.Destinations[squad]) is int n && n > 0 ? $"（あと {n}）" : "");

    /// <summary>
    /// その隊が行き先まで歩く作戦ターン（第459期 §2・<b>表示だけ</b>）。盤の最短路（<see cref="MapGraph.Path"/>・横の辺を含む）の歩数で、
    /// 途中の戦闘は数えない。着いている・道が無い・失った隊は null。
    /// </summary>
    private static int? TurnsToDest(int squad, Dest dest)
    {
        if (!St.Time.On || squad < 0 || squad >= St.Squads.Length) return null;
        Map11State.Squad s = St.Squads[squad];
        if (s.Lost || St.AtDest(squad, dest)) return null;
        if (St.CanWarp(squad, dest)) return 1;
        int n = St.Graph.Path(s.Pos, s.Via, dest.Id, dest.Lane).Count - 1;
        return n > 0 ? n : null;
    }

    // =================================================================================
    // 第174期 部B —— 作戦ターン
    //
    // **判定は1つも持たない。** 順番は `Map11Session.StepTurn` が持ち、規則は `Map11State`。
    // ここがするのは「止まった理由に応じて窓を出す」ことだけ。
    // =================================================================================

    /// <summary>
    /// 第177期 §3 —— <b>1 枚も配らずに始めさせない。</b> 規則の上では「全部待つ」と同じで、
    /// 敵が拠点に着いて陥落するだけだが、<b>事故でそうなるのは操作の穴である。</b>
    /// </summary>
    private bool NothingDeployed()
    {
        if (!Map11Session.Drafting) return false;
        if (St.Squads.Any(s => s.Units is { Count: > 0 })) return false;
        ShowToast($"まだ1枚も配っていません（手札の駒を席へ置くか、「{_defaultButton.Text}」を押してください）",
                  EnemyColor, 5.0f);
        return true;
    }

    private void AdvanceTurn()
    {
        if (HunterBusy) return;   // 第480期: 勇者の登場・退く演出のあいだは刻まない
        if (St.Finished) { ShowResult(); return; }
        if (Map11Session.TurnRunning) return;
        // 第439期 §1: 時計があれば**誰も出ていなくても刻は進む**（門は時計を切ったときだけ）。
        if (!Map11Clock.On && NothingDeployed()) return;
        if (AskIncomplete(AdvanceTurn)) return;
        Map11Clock.Stop();
        if (_reform) { _reform = false; ClearHold(); }
        Map11Session.BeginTurn();
        Pump();
    }

    // ---- 第175期 §1-2: 「▶ 進める」——何かが起きるまで作戦ターンを自動で回す ----

    /// <summary>止まる理由を調べるために、作戦ターンの前に写しておく盤面。</summary>
    private readonly record struct Watch(bool[] Arrived, bool[] Imminent, int Spawns, bool Captured,
                                         int Delivered = 0, int ReserveDepart = -1,
                                         int Rewards = 0, int OutpostCaptures = 0, int OutpostLosses = 0, bool GateOpen = true, int HeroTurn = -1,
                                         bool HomeLost = false);

    private static Watch Take() => new(
        Enumerable.Range(0, St.Squads.Length).Select(AtDest).ToArray(),
        Enumerable.Range(0, St.Stage.LaneCount)
                  .Select(r => St.NextNode(r) is { } n && n.Cell <= 0).ToArray(),
        St.SpawnCount, St.Captured, St.ArrivedCount, St.ReserveDepartTurn,
        St.Deliveries.Count, St.OutpostCaptures, St.OutpostLosses, St.GateOpen, St.HeroTurn, St.HomeLost);

    /// <summary>
    /// 第177期 §2（第176期 §3-1 #2）—— <b>行き先までのあいだに立っている最初の敵のマス。</b>
    /// 無ければ行き先そのもの。<b>盤面は1ビットも読み書きしない</b>（矢印を切る場所を決めるだけ）。
    /// </summary>
    private static int ArrowStopCell(int squad, Dest d)
    {
        Map11State.Squad s = St.Squads[squad];
        if (d.AtHome || d.Road < 0) return d.Id;
        // 別の道へ行くときはいったん拠点まで戻るので、途中の敵では止めない。
        if (s.Cell >= 0 && s.Road != d.Road) return d.Id;
        int from = Math.Max(s.Cell, 0), to = St.Graph.IndexOn(d.Road, d.Id);
        foreach (Map11State.Node n in St.FoesOn(d.Road))
            if (n.Cell >= from && n.Cell <= to) return n.Pos;
        return d.Id;
    }

    /// <summary>その隊は行き先に着いているか（判定は <see cref="Map11State.AtDest"/> の1箇所）。</summary>
    private static bool AtDest(int squad)
        => St.Squads[squad].Lost || St.AtDest(squad, Map11Session.Destinations[squad]);

    /// <summary>
    /// 1 作戦ターンが終わったところで、自動で回すのを止める理由（無ければ null）。
    ///
    /// <para><b>止まるのは4つ</b>（指示書 §1-2）——接敵・迎撃は <see cref="Map11Session.StepKind"/> が
    /// 返すので、ここが見るのは残り2つ:<b>隊が行き先に着いた</b>と
    /// <b>敵が次の前進で拠点に着く</b>。後者を「あと n が 1 になった」と書くと、
    /// <b>K = 1 では毎ターン真になって意味を持たない</b>（<c>TurnsToAdvance</c> は常に 1）ので、
    /// <b>敵のマスで見る</b>。</para>
    /// </summary>
    private static string? StopReason(Watch before)
    {
        // 第441期: **駒が届いた瞬間と、予備隊の行き先が決まった瞬間**も止まる。同じ刻の他の理由とは「／」で並べる
        // （1-1 ではどちらも起きないので、第440期までの文は 1 文字も変わらない）。
        var now = new List<string>();
        if (St.ArrivedCount > before.Delivered && St.LastArrived.Count > 0)
            now.Add($"{string.Join("・", St.LastArrived.Select(u => u.Def.Name))} が拠点に着いた（控え {St.Bench.Count} 枚）");
        // 第444期: 中間拠点を取った・取り返された瞬間と、見返りの駒が届いた瞬間。
        if (St.OutpostCaptures > before.OutpostCaptures)
            now.Add("中間拠点を取った（組み直し・休む・届いた駒を受け取るができる）"
                    + (St.Stage.Gold.On ? $"（金 ＋{St.OutpostGold}）" : ""));   // 第468期: 金の札を掛けた値
        if (St.OutpostLosses > before.OutpostLosses) now.Add("中間拠点を取り返された");
        // 第451期: 本陣の門が開いた・閉じた瞬間（門の無い盤では常に開いているので出ない）。
        if (!before.GateOpen && St.GateOpen) now.Add("本陣の門が開いた（敵の拠点へ入れる）");
        if (before.GateOpen && !St.GateOpen) now.Add($"本陣の門が閉じた（中間拠点 あと {St.GateNeed}）");
        // 第454期 §2-1: 勇者が現れた刻（予告は無い・ここで初めて知らせる）。
        if (before.HeroTurn < 0 && St.HeroTurn >= 0 && St.Hero is { } hero)
            now.Add(St.Stage.Hero.Chaser
                // 第459期 §1-1: 門が開いた刻に、拠点から 3 歩のマスに現れて拠点へ向かってくる（仮の文・台詞は後で Web 側）。
                ? $"勇者が拠点へ向かってくる——あと {St.TurnsToHome(hero) ?? 0} 作戦ターン（{PlaceName(hero.Pos)}・HP {hero.HpNow}・毎ターン 300 回復）"
                  + "。拠点に隊がいれば迎撃、空なら拠点が落ちる（負けではない・本陣を取れば勝ち）"
                : St.Stage.Hero.Gatekeeper
                // 第456期: 門が開いた刻に本陣の前に立つ（門番）。
                ? $"勇者が本陣の前に立った——倒さなければ本陣へ入れない（HP {hero.HpNow}・毎ターン 300 回復・本陣に入ると守り → 勇者の順）"
                : St.Stage.Hero.AfterCapture
                // 第455期: 制圧した刻に、本陣の 1 つ手前へ（倒せば勝ち）。
                ? $"勇者が現れた（{PlaceName(hero.Pos)}・{St.LaneName(hero.Def.Road)}を拠点へ向かう・2 作戦ターンに 1 マス）——倒せば勝ち（HP {hero.HpNow}・毎ターン 300 回復）"
                : $"勇者が現れた（{Map11.PortalName}から{St.LaneName(hero.Def.Road)}へ向かう・2 作戦ターンに 1 マス）");
        // 第459期 §1-4: 拠点が落ちた刻（負けではない）。
        if (!before.HomeLost && St.HomeLost)
            now.Add($"拠点が落ちた（{St.HomeLostBy}）——負けではない。呼ぶ・休む・組み直しは取っている中間拠点でだけ・拠点へは戻れない"
                    + (St.HeroChase() is { } chase ? $"・勇者は {St.Squads[chase.Squad].Label} を追う（あと {chase.Steps}）" : ""));
        if (Map11Session.DeliveryText(St.Deliveries.Skip(before.Rewards)) is { } got) now.Add(got);
        if (St.HeroTurnsLeft is 3 or 1 && St.Turn > 0 && !St.Finished) now.Add($"勇者パーティーが あと {St.HeroTurnsLeft} 作戦ターンで現れる");
        if (St.TimeLimitLeft is 3 or 1 && St.Turn > 0 && !St.Finished) now.Add($"制圧の期限まで あと {St.TimeLimitLeft} 作戦ターン");
        if (before.ReserveDepart < 0 && St.ReserveDepartTurn >= 0 && St.Reserve is { } rv)
            now.Add($"予備隊（{rv.Def.Name}）が {St.LaneName(rv.Def.Road)} へ向かう（拠点まで あと {St.ReserveEta ?? 0} 作戦ターン）");
        string? old = StopReason440(before);
        if (now.Count == 0) return old;
        if (old is not null) now.Add(old);
        return string.Join(" ／ ", now);
    }

    /// <summary>第440期までの止まる理由（1 つだけ返す・文は変えない）。</summary>
    private static string? StopReason440(Watch before)
    {
        // 第177期 §2（第176期 §3 の停止条件）——**湧いた瞬間と制圧した瞬間**。
        if (!before.Captured && St.Captured)
            return $"{Map11.PortalName} を制圧した（湧きが止まり、第2拠点になった）";
        if (St.SpawnCount > before.Spawns)
            return $"{Map11.PortalName} から {St.SpawnCount - before.Spawns} 部隊が湧いた";
        for (int i = 0; i < St.Squads.Length; i++)
            if (!before.Arrived[i] && AtDest(i) && !St.Squads[i].Lost)
                return $"{St.Squads[i].Label} が {Map11Orders.Where(St.Graph, Map11Session.Destinations[i])} に着いた";
        for (int r = 0; r < St.Stage.LaneCount; r++)
            if (!before.Imminent[r] && St.NextNode(r) is { } n && n.Cell <= 0)
                return $"{St.Stage.LaneNames[r]} の {n.Def.Name} が拠点の手前まで来た（次の前進で迎撃）";
        return null;
    }

    /// <summary>
    /// <b>何かが起きるまで</b>作戦ターンを回す。
    /// <b>止まらずに回り続けることはない</b>——作戦ターンの上限（<see cref="Map11.TurnCap"/>）に
    /// 達すると <see cref="Map11State.Finished"/> が真になるので、最悪でもそこで終わる。
    ///
    /// <para><b>第439期: ここを通るのは時計を切ったとき（<see cref="Map11Clock.On"/> が偽）の ▶ と
    /// <c>--map11-run-smoke</c> だけ</b>——1 周ぶんは <see cref="TickOnce"/> に切り出したので、
    /// 時計の 1 刻とこのループの 1 周は同じ1本である。</para>
    /// </summary>
    private void RunUntilEvent()
    {
        if (St.Finished) { ShowResult(); return; }
        if (Map11Session.TurnRunning) { Pump(); return; }
        if (NothingDeployed()) return;
        if (AskIncomplete(RunUntilEvent)) return;
        if (_reform) { _reform = false; ClearHold(); }
        _running = true;

        for (int guard = Map11.TurnCap + 2; guard > 0; guard--)
        {
            if (St.Finished) break;
            if (TickOnce()) return;
        }

        _running = false;
        Refresh();
        if (St.Finished) ShowResult();
    }

    /// <summary>
    /// 1 刻 ＝ 1 作戦ターン（第439期に <see cref="RunUntilEvent"/> の 1 周を切り出した・中身は第438期のまま）。
    /// <b>止まったら true</b>——窓（接敵・迎撃・結果）かトースト（<see cref="StopReason"/>）を出した。
    /// </summary>
    private bool TickOnce()
    {
        Watch before = Take();
        Map11Session.BeginTurn();
        Map11Session.StepKind kind = Map11Session.StepTurn();
        Refresh();
        FocusEvent3D(kind);   // 第477期: 出来事の場所が画面の外なら視点を寄せる（3D の層だけ）
        switch (kind)
        {
            case Map11Session.StepKind.Battle: _running = false; ShowEncounter(); return true;
            case Map11Session.StepKind.Intercept: _running = false; ShowIntercept(); return true;
            case Map11Session.StepKind.Siege: _running = false; ShowSiege(); return true;   // 第457期
            case Map11Session.StepKind.Fallen: _running = false; ShowResult(); return true;
        }
        // **終わったかを、止まる理由より先に見る**（第177期・ポンの2巡目で踏んだ）。
        // 制圧の瞬間は `StopReason` が「制圧した」を返すが、**盤上の敵が 0 なら同時に踏破**である
        // ——止まる理由だけで帰ると、勝っているのに結果画面が出ず、
        // 「▶ 進める」も `Finished` で押せなくなって**先へ進めなくなる**。
        if (St.Finished) { _running = false; Refresh(); ShowResult(); return true; }
        if (StopReason(before) is { } why)
        {
            _running = false;
            ShowToast(why, GoldColor, 5.0f);
            GuideEvent(before);
            Refresh();
            return true;
        }
        return false;
    }

    // ---- 第439期 段A2: 時計 ----

    /// <summary>
    /// ▶／⏸。<b>時計を切っていれば第438期の「▶ 進める」と同じ</b>（出来事まで一気に回す）。
    /// 時計があれば刻むのを始める／止めるだけで、<b>押した瞬間には刻まない</b>（1 刻ぶん待つ）。
    /// </summary>
    private void ToggleClock()
    {
        if (HunterBusy) return;   // 第480期
        _guideEventCell = null;
        if (!Map11Clock.On) { RunUntilEvent(); return; }
        if (St.Finished) { ShowResult(); return; }
        // 戦闘の途中（窓を閉じた）なら作戦ターンの続きを流す（第438期の「▶ 進める」と同じ枝）。
        if (Map11Session.TurnRunning) { Pump(); return; }
        if (Map11Clock.Running) Map11Clock.Stop();
        else
        {
            if (AskIncomplete(ToggleClock)) return;
            if (_reform) { _reform = false; ClearHold(); }
            Map11Clock.Start();
        }
        Refresh();
    }

    /// <summary>刻んでよいか。<b>戦闘の最中・窓が出ている・組み直し中・終わった</b>あいだは刻まない。</summary>
    private bool ClockMayTick()
        => !St.Finished && !Map11Session.TurnRunning && !_reform && !HunterBusy
           && !_encounterOverlay.Visible && !_interceptOverlay.Visible && !_resultOverlay.Visible
           && !_confirmOverlay.Visible && !_siegeOverlay.Visible;

    /// <summary>時計を 1 フレームぶん進める（<c>_Process</c> と時計の門が呼ぶ）。</summary>
    private void ClockStep(double delta)
    {
        if (!Map11Clock.On || !Map11Clock.Running || !ClockMayTick()) return;
        if (Map11Clock.Advance(delta) && TickOnce()) Map11Clock.Stop();
        RefreshClock();
    }

    /// <summary>▶／⏸ ・ 1×／2× ・ 盤の上の「刻 n」と目盛り。</summary>
    private void RefreshClock()
    {
        bool on = Map11Clock.On;
        _run.Text = !on ? "▶ 進める" : Map11Clock.Running ? "⏸ 一時停止" : "▶ 動かす";
        // 第440期 §4-1: **今の速さの札を光らせ、もう一方は沈める**（押せるのは両方）。
        _speed1.Visible = _speed2.Visible = on;
        foreach ((Button b, bool fast) in new[] { (_speed1, false), (_speed2, true) })
        {
            bool now = Map11Clock.Fast == fast;
            b.Text = now ? $"▸{(fast ? "2×" : "1×")}" : fast ? "2×" : "1×";
            b.Modulate = now ? new Color(1.0f, 0.90f, 0.62f) : new Color(1, 1, 1, 0.45f);
        }
        _clockLabel.Visible = _clockGauge.Visible = on && St.Time.On;
        // 第440期 §4-1: **止まっているあいだも速さを出す**。
        // 第459期 §2: 上の帯と同じ数（`Map11Session.ShownTurn`・1 から）。第458期までは「刻 {Turn}」で帯より 1 小さかった。
        _clockLabel.Text = $"作戦ターン {Map11Session.ShownTurn} ・ 速さ {(Map11Clock.Fast ? "2×" : "1×")}"
            + (Map11Session.TurnRunning ? " ・ 戦闘中"
               : Map11Clock.Running ? " ・ ▶ 動いています" : " ・ ⏸ 止まっています");
        _clockGauge.Value = Map11Clock.Fraction;
    }

    public override void _UnhandledInput(InputEvent e)
    {
        // 第439期 §1: **Space でも ▶／⏸**（ボタンと同じ1本）。
        if (e is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Space } && !_run.Disabled
            && !_reform && !_confirmOverlay.Visible && !_encounterOverlay.Visible
            && !_interceptOverlay.Visible && !_resultOverlay.Visible && !_siegeOverlay.Visible)
        {
            ToggleClock();
            GetViewport().SetInputAsHandled();
        }
    }

    /// <summary>作戦ターンの続きを流す。<b>戦闘のところで止まって窓を出す。</b></summary>
    private void Pump()
    {
        Map11Session.StepKind kind = Map11Session.StepTurn();
        Refresh();
        FocusEvent3D(kind);   // 第477期: 出来事の場所が画面の外なら視点を寄せる（3D の層だけ）
        switch (kind)
        {
            case Map11Session.StepKind.Battle: ShowEncounter(); return;
            case Map11Session.StepKind.Intercept: ShowIntercept(); return;
            case Map11Session.StepKind.Siege: ShowSiege(); return;   // 第457期: 本陣の連戦の合間
            case Map11Session.StepKind.Fallen: ShowResult(); return;
            default: if (St.Finished) ShowResult(); return;
        }
    }

    /// <summary>迎撃の窓。<b>拠点にいる隊を1つ選ぶ</b>（判定は `Map11State` が持つ）。</summary>
    private void ShowIntercept()
    {
        if (Map11Session.InterceptNode is not { } node) { Pump(); return; }
        _interceptTitle.Text = Map3DMode.Active ? $"迎撃　{node.Def.Name}" : $"迎撃: {node.Def.Name} が拠点に来た";
        foreach (Node child in _interceptList.GetChildren()) child.QueueFree();
        for (int i = 0; i < St.Squads.Length; i++)
        {
            Map11State.Squad s = St.Squads[i];
            if (s.Lost || s.Cell >= 0 || !St.CanSend(i)) continue;
            if (node.Tried.Contains(i)) continue;
            int index = i;
            string stat = s.Units is { } u
                ? $"{u.Count(x => x.IsAlive)} 枚 ・ HP {SquadHpPercent(s):F0}%"
                : $"{s.Def.F.Occupied().Count()} 枚 ・ HP 100%（未出撃）";
            Button b = UiKit.ActionButton($"{s.Label}  {stat}", GoldColor);
            b.Pressed += () => ChooseInterceptor(index);
            _interceptList.AddChild(b);
        }
        // 第443期 §0-1: **迎撃の合間**（この刻に 1 戦済ませた後）は、時計を止めたまま拠点で組み直せる。
        // 「いまが合間か」は `Map11Session.InterceptBreak`、組み直せる隊は `Map11State.CanReform` が決める（画面は判定を持たない）。
        if (Map11Session.InterceptBreak && Enumerable.Range(0, St.Squads.Length).Any(St.CanReform))
        {
            Button re = UiKit.ActionButton(St.Bench.Count > 0
                ? $"拠点で組み直す（控え {St.Bench.Count} 枚・休むは使えない）"
                : "拠点で組み直す（席・隊を替える・休むは使えない）", UiKit.Muted);
            re.Pressed += OpenBreakReform;
            _interceptList.AddChild(re);
        }
        // 第476期（3D の見せ方 11）: 出せる隊が 1 つで、ほかに選ぶもの（合間の組み直し）も無ければ「隊を選ぶ」を飛ばして遭遇の窓へ。
        if (Map3DMode.Active && _interceptList.GetChildren().Count(c => !c.IsQueuedForDeletion()) == 1
            && Enumerable.Range(0, St.Squads.Length).Where(i => !St.Squads[i].Lost && St.Squads[i].Cell < 0 && St.CanSend(i) && !node.Tried.Contains(i)).ToList() is { Count: 1 } only)
        {
            ChooseInterceptor(only[0]);
            return;
        }
        _interceptOverlay.Visible = true;
        if (Map3DMode.Active) ShowClash(ClashMode.Intercept);   // 第479期の追記: 出す隊は左右の矢印で切り替える
    }

    /// <summary>
    /// 第443期 §0-1 —— 迎撃の合間の組み直しを開く。閉じると（<see cref="ToggleReform"/>）迎撃の窓へ戻る。
    /// 開く隊は拠点にいる隊の若い方（組み直しの中で別の隊へ移れる）。
    /// </summary>
    private void OpenBreakReform()
    {
        int pick = Enumerable.Range(0, St.Squads.Length).FirstOrDefault(St.CanReform, -1);
        if (pick < 0) return;
        _interceptOverlay.Visible = false;
        _selected = pick;
        _squadPick = -1;
        ToggleReform();
    }

    private void ChooseInterceptor(int squad)
    {
        _interceptOverlay.Visible = false;
        if (!Map11Session.ChooseInterceptor(squad))
        {
            ShowToast("その隊は迎撃に出せません", EnemyColor, 3.0f);
            Pump();
            return;
        }
        _selected = squad;
        Refresh();
        ShowEncounter();
    }

    /// <summary>
    /// 接敵の窓。<b>相手はもう決まっている</b>（`Map11Session` が戦闘を用意して止まった）ので、
    /// ここは<b>決める瞬間の隣に勝ち筋と敵のルールを並べる</b>ためだけにある（第171期 §1-3）。
    /// </summary>
    private void ShowEncounter()
    {
        if (Map11Session.PendingNode is not { } node) { Pump(); return; }
        int squad = Map11Session.PendingSquad;
        Map11State.Squad s = St.Squads[squad];
        if (s.Units is null) { Pump(); return; }
        _selected = squad;
        ShowFoe(node);

        int alive = node.Units?.Count(u => u.IsAlive) ?? node.Def.Enemy.Occupied().Count();
        bool athome = node.Cell < 0;
        _encounterTitle.Text = (athome ? "迎撃  " : "") + $"{s.Label} × {node.Def.Name}";
        RefreshEncounterFaces(s, node);
        // 第177期 §3: 自分で組んだ隊には既定の「勝ち筋」が当てはまらないので、そう書く。
        string plan = PlanOf(s).Replace("**", "");
        if (plan.Length == 0) plan = "自分で組んだ隊です。";   // 第476期: 「左の図の線で読めます」は外した（遭遇の窓に図は無い）
        _encounterBody.Text =
            "[color=#8f9b90]" + (athome
                ? "拠点まで来られた。ここで抜けなければ次の隊が出る。"
                : node.IsReserve ? $"{St.LaneName(node.Def.Road)} ・ 敵の予備隊。"
                : node.Def.Stationary ? $"{Map11.PortalName}の守り。抜けば制圧できる。"   // 第476期
                : node.IsHero ? $"{(node.Pos == St.Graph.Portal ? Map11.PortalName : PlaceName(node.Pos))}の勇者。"   // 第477期: 経路の名前と通し番号（「中の街道 4 戦目」）は出さない
                : node.FromPortal ? $"{St.LaneName(node.Def.Road)} ・ {Map11.PortalName}から出てきた部隊。"
                : $"{St.Stage.LaneNames[node.Def.Road]} {node.Def.Index + 1} 戦目。")
            + "戦えば、傷も死者もそのまま持ち込みます。[/color]\n\n"
            + $"[color=#{PlayerColor.ToHtml(false)}]この隊の勝ち筋[/color]"
            + $"　[color=#8f9b90]{s.Units.Count(u => u.IsAlive)} 体 ・ HP {SquadHpPercent(s):F0}%[/color]\n"
            + Shared(plan) + "\n\n"
            + $"[color=#{EnemyColor.ToHtml(false)}]この部隊のルール[/color]"
            + $"　[color=#8f9b90]{alive} 体 ・ HP {NodeHpPercent(node):F0}%[/color]\n"
            // 第476期 §2-4: 硬い部隊（峠の関）と賞金。
            + (node.Def.Tag.Length > 0 ? $"[b][color=#ffd874]{node.Def.Tag}[/color][/b]　{node.Def.Note}\n" : "")
            + (St.Stage.Gold.On && node.Def.Gold >= 0 && St.KillGold(node) > 0
                ? $"[color=#{(node.Def.Tag.Length > 0 ? "ffd874" : "c9b27a")}]賞金 ＋{St.KillGold(node)}[/color]\n" : "")
            // 第448期: 帯 A の部隊は 1 行の説明を先に。
            + (Map11.SquadLineOf(node.Def.Name) is { Length: > 0 } line ? $"[color=#8f9b90]{line}[/color]\n" : "")
            + Shared(Map11.RuleLineOf(node.Def.Enemy));
        _encounterOverlay.Visible = true;
        if (Map3DMode.Active) ShowClash(ClashMode.Encounter);   // 第479期の追記: 3D は遭遇の台（下 1／3）
    }

    /// <summary>
    /// 勝ち筋と敵のルールで<b>同じ語を同じ色にする</b>（第171期 §1-3）。
    ///
    /// <para>対になっているのは <b>ターン外の行動 ＝ 粛 ／ 回復 ＝ 渇き ／ 1発 ＝ 軛</b> の3組。
    /// <b>語そのものは第170期が既に揃えてある</b>（`Map11Info.Plans` と `Map11.RuleLineOf`）ので、
    /// この期に足したのは<b>色と、並べる場所</b>だけ——揃っているのに気づけない、が問い1 の答えだった。</para>
    ///
    /// <para><b>良し悪しの語は足さない</b>（案B）。「困りそうだ」も「相性が悪い」も書かない。</para>
    /// </summary>
    private static readonly (string Word, string Color)[] SharedWords =
    {
        ("ターン外の行動", "#bf91f3"),
        ("回復", "#71d7a1"),
        ("1発", "#efc66a"),
    };

    private static string Shared(string text)
    {
        foreach ((string word, string color) in SharedWords)
            text = text.Replace(word, $"[b][color={color}]{word}[/color][/b]", StringComparison.Ordinal);
        return text;
    }

    // 第175期: 「戻る」のボタンは無い。**盤の拠点を押せば引き返す**（行き先が拠点になる）
    // ——第173期の「一瞬で戻す」口（`Map11State.Withdraw`）は時間なしの版のために残してある。

    /// <summary>戦う。<b>戦闘はもう用意されている</b>（`StepTurn` が止まる前に用意した）。</summary>
    private void Fight()
    {
        _encounterOverlay.Visible = false;
        if (!Map11Session.HasPendingBattle) { ShowToast("出撃できません", EnemyColor, 3.0f); Pump(); return; }
        RememberClash();   // 第479期の追記: 戦闘から戻ったら、同じ台の上に結果を出す（3D だけ）
        GetTree().ChangeSceneToFile(CampaignSession.BattleScene);
    }

    // =================================================================================
    // 第172期 部A —— 拠点での組み直し
    //
    // **画面は判定を1つも持たない。** 「動かせるか」は `Map11State.CanReform` / `SwapSeats` /
    // `SwapWithBench` / `ResetSquad` が全部返す——ここでするのは
    // 「どの札を押したか」を渡して、結果を引き直すことだけ。
    // =================================================================================

    private void ClearHold() { _holdSquad = -1; _holdSlot = -1; _holdBench = -1; _holdRelic = null; _enhancedHold = false; }

    // ---- 第174期 部A #2: 組み直しで関係が変わったら1行出す ----

    /// <summary>その隊のいまの顔ぶれ（盤上の駒があればそれ、無ければ定義）。</summary>
    private static Dictionary<int, UnitDef> SeatsOf(int squad)
    {
        Map11State.Squad s = St.Squads[squad];
        if (s.Units is { } u)
            return u.Where(x => x.IsAlive && !x.Def.Traits.Contains(TraitId.Ephemeral))
                    .ToDictionary(x => x.Slot, x => x.Def);
        return s.Lost ? new Dictionary<int, UnitDef>()
                      : s.Def.F.Occupied().ToDictionary(o => o.Slot, o => o.Def);
    }

    /// <summary>
    /// いま盤面に立っている関係を「語｜誰から｜誰へ」で写す。
    /// <b>3 隊ぶん全部を写す</b>——隊どうしの入れ替えは2つの隊を同時に動かすため。
    /// </summary>
    private static List<string> RelationKeys()
    {
        var list = new List<string>();
        for (int i = 0; i < St.Squads.Length; i++)
        {
            var seats = SeatsOf(i);
            foreach (Map11Relations.Link l in Map11Relations.Of(seats))
                list.Add($"{l.Word}|{seats[l.From].Name}|{seats[l.To].Name}");
        }
        return list;
    }

    /// <summary>
    /// 組み直しの前後で関係の差分を出す（第174期 部A #2）。
    /// <b>判定も計算も持たない</b>——`Map11Relations.Of` を前後で取って引き算するだけ。
    /// </summary>
    private void NoteRelationChange(List<string> before)
    {
        // 第484期 追記 1: 3D の編成の札では出さない——関係は矢印が見せていて、同じことを字で言うだけの 1 行だった（2D の編成画面はそのまま）。
        if (Form3DOn && _reform) return;
        var after = RelationKeys();
        var added = after.Where(x => !before.Contains(x)).ToList();
        var gone = before.Where(x => !after.Contains(x)).ToList();
        if (added.Count == 0 && gone.Count == 0)
        {
            ShowToast("入れ替えた（関係は変わらない）", UiKit.Muted, 3.0f);
            return;
        }
        static string Fmt(string key, bool on)
        {
            string[] p = key.Split('|');
            return on ? $"{p[0]}: {p[1]} → {p[2]}" : $"{p[0]}: 切れた（{p[1]} → {p[2]}）";
        }
        var parts = added.Take(2).Select(x => Fmt(x, true))
            .Concat(gone.Take(2).Select(x => Fmt(x, false)));
        ShowToast(string.Join(" ／ ", parts), GoldColor, 6.0f);
    }

    private void ToggleReform()
    {
        // 第446期: 枠の特典の無料の 1 枚を選ぶまで、組み直しの窓は閉じない。
        if (_reform && St.FreePicks > 0)
        {
            ShowToast("枠の特典の 1 枚を、候補から無料で選んでから戻ってください", GoldColor, 3.0f);
            return;
        }
        if (!_reform && !St.CanReform(_selected))
        {
            ShowToast(St.IsLocked(_selected)
                ? $"{St.Squads[_selected].Label} はまだ使えません（組み直しの窓で枠を開ける: 金 {St.SlotPrice}）"
                : $"{St.Squads[_selected].Label} は拠点にいません（道の上の隊は組み直せません）",
                      EnemyColor, 3.0f);
            return;
        }
        _reform = !_reform;
        _showSquadDetail = _showFoes = _showHistory = false;
        _guideSquadChosen = _guideDestinationChosen = false;
        _guideEventCell = null;
        ClearHold();
        // 第439期 §3: 組み直しを開いたら時計は止まる（閉じても勝手に再開しない）。
        if (_reform) Map11Clock.Stop();
        ShowToast(_reform ? "組み直し中" : "編成を終えました", GoldColor, 3.0f);
        Refresh();
        // 第443期 §0-1: 迎撃の合間に開いた組み直しを閉じたら、待っている迎撃の窓へ戻る。
        if (!_reform && Map11Session.InterceptBreak) ShowIntercept();
    }

    /// <summary>
    /// 第177期 §3 —— 「既定の3隊で始める」。<b>判定は <see cref="Map11State.UseDefaultSquads"/> が持つ</b>
    /// ——ここは押されたことを渡して、結果を引き直すだけ。
    /// </summary>
    private void UseDefaultSquads()
    {
        bool done = St.UseDefaultSquads();
        ShowToast(done
            ? (St.Stage.Arrival.On ? $"既定の組み方で{St.Squads.Count(q => q.Units is { Count: > 0 })}隊を組みました（{(St.Stage.Arrival.Delivers ? "残りの駒は途中で拠点に届きます・" : "")}あとから組み直せます）"
               : $"既定の{St.Squads.Length}隊で始めます（あとから組み直せます）")
            : "駒が拠点に揃っていません（道の上に出した隊があります）",
            done ? PlayerColor : EnemyColor, 4.0f);
        ClearHold();
        Refresh();
    }

    /// <summary>
    /// その隊の勝ち筋の1行（第170期）。<b>自分で組んだ隊では出さない</b>（第177期 §3）
    /// ——「カド隊」の勝ち筋は、カドがいない編成には当てはまらない。
    /// <b>既定の顔ぶれの中だけで組まれている隊</b>（戦死で減った隊も含む）にだけ出す。
    /// </summary>
    private static string PlanOf(Map11State.Squad s)
    {
        var want = s.Def.F.Occupied().Select(o => o.Def.Id).ToHashSet(StringComparer.Ordinal);
        if (s.Units is { } u && (u.Count == 0 || !u.All(x => want.Contains(x.Def.Id)))) return "";
        return Map11Info.PlanOf(s.Def.Id);
    }

    private void ResetSquad()
    {
        Map11State.Squad s = St.Squads[_selected];
        if (!St.CanReform(_selected))
        {
            ShowToast($"{s.Label} は拠点にいません", EnemyColor, 3.0f);
            return;
        }
        ClearHold();
        // **拠点にある駒からしか集められない**（道の上・全滅した隊の駒は戻せない）。
        // **ここでは関係の差分は出さない**（部A #2 は入れ替えの窓口だけ）
        // ——「元に戻す」は5席まとめて動くので、差分の1行にすると読めなくなる。
        bool done = St.ResetSquad(_selected);
        ShowToast(done
            ? $"{s.Label} を既定の編成へ戻しました"
            : $"{s.Label} の駒が拠点に揃っていません（戻せません）",
            done ? PlayerColor : EnemyColor, 3.0f);
        Refresh();
    }

    /// <summary>
    /// 図の札を押した。<b>組み直し中は「1 枚目でつまみ、2 枚目で入れ替える」</b>
    /// ——ドラッグではなく2回押しにしたのは、同じ札が「中身を見る」と
    /// 「つまむ」の両方を担うため（指示書 §1-3 が許している形）。
    /// </summary>
    private void OnSquadSlot(int slot)
    {
        // 第453期 §0-4: レリックをつまんでいれば、押した席の駒に持たせる。
        if (_holdRelic is TraitId hr) { EquipHeldRelic(St.Squads[_selected].Units?.FirstOrDefault(u => u.Slot == slot && u.IsAlive), hr); _squadPick = slot; Refresh(); return; }
        if (!_reform)
        {
            _squadPick = _squadPick == slot ? -1 : slot;
            Refresh();
            return;
        }
        if (!St.CanReform(_selected))
        {
            ShowToast($"{St.Squads[_selected].Label} は拠点にいません", EnemyColor, 3.0f);
            return;
        }
        // 第467期 §2: 強化した直後の 1 押しは選び直し（つまみを外して、押した駒を新しくつまむ）。
        if (_enhancedHold && Holding) ClearHold();

        if (_holdBench >= 0)
        {
            var before = RelationKeys();
            if (!St.SwapWithBench(_selected, slot, _holdBench))
                ShowToast("その席へは入れられません", EnemyColor, 3.0f);
            else NoteRelationChange(before);
            ClearHold();
        }
        else if (_holdSlot >= 0)
        {
            if (_holdSquad == _selected && _holdSlot == slot) ClearHold();
            else
            {
                var before = RelationKeys();
                if (!St.SwapSeats(_holdSquad, _holdSlot, _selected, slot))
                    ShowToast("その2席は入れ替えられません（拠点にいる隊だけです）", EnemyColor, 3.0f);
                else NoteRelationChange(before);
                ClearHold();
            }
        }
        else
        {
            if (St.PickUp(_selected, slot) is null)
            {
                ShowToast("空席です。先に動かしたい駒か控えの駒を押してください", UiKit.Muted, 3.0f);
                return;
            }
            _holdSquad = _selected;
            _holdSlot = slot;
        }
        _squadPick = slot;
        Refresh();
    }

    private void OnBenchPressed(int index)
    {
        // 第453期 §0-4: レリックをつまんでいれば、押した手札の駒に持たせる。
        if (_holdRelic is TraitId hr) { EquipHeldRelic(index >= 0 && index < St.Bench.Count ? St.Bench[index] : null, hr); Refresh(); return; }
        if (!_reform) { ShowToast("「組み直す」を押してから選んでください", UiKit.Muted, 3.0f); return; }
        // 第467期 §2: 強化した直後の 1 押しは選び直し（つまみを外して、押した駒を新しくつまむ）。
        if (_enhancedHold && Holding) ClearHold();
        if (_holdSlot >= 0)
        {
            var before = RelationKeys();
            if (!St.SwapWithBench(_holdSquad, _holdSlot, index))
                ShowToast("その駒は動かせません", EnemyColor, 3.0f);
            else NoteRelationChange(before);
            ClearHold();
        }
        else if (_holdBench == index) ClearHold();
        else if (index < St.Bench.Count) _holdBench = index;
        else ShowToast("先に席の駒を押してください（ここへ下げられます）", UiKit.Muted, 3.0f);
        Refresh();
    }

    /// <summary>控えの駒の一覧。<b>末尾に「ここへ下げる」の枠</b>（席を空にする操作）。</summary>
    private void RefreshBench()
    {
        _guideBenchButtons.Clear();
        _freeOfferButtons.Clear();
        foreach (Node child in _benchList.GetChildren()) child.QueueFree();
        for (int i = 0; i < St.Bench.Count; i++)
        {
            UnitState u = St.Bench[i];
            int index = i;
            var b = new Button
            {
                Text = $"{u.Def.Name}{StarTag(u.Def)}{(u.Relic is TraitId rl ? $"  ◆{RelicCatalog.Info(rl).Name}" : "")}\nHP {u.Hp}/{u.MaxHp} ・ 攻{u.Def.Attack} ・ 速{u.Def.Speed}",   // 第452期: レリックの印・第463期: ☆
                Alignment = HorizontalAlignment.Left,
                FocusMode = Control.FocusModeEnum.None,
                CustomMinimumSize = new Vector2(0, 42),
                Disabled = !_reform || !St.CanReform(_selected),
                Modulate = _holdBench == index ? new Color(1.0f, 0.90f, 0.62f) : Colors.White,
            };
            b.AddThemeFontSizeOverride("font_size", 14);
            b.Pressed += () => OnBenchPressed(index);
            _benchList.AddChild(b);
            AddHandFace(b, u.Def);
            _guideBenchButtons.Add(b);
        }
        int tail = St.Bench.Count;
        var down = new Button
        {
            Text = "＋ ここへ下げる（席を空ける）",
            Alignment = HorizontalAlignment.Left,
            FocusMode = Control.FocusModeEnum.None,
            CustomMinimumSize = new Vector2(0, 26),
            Disabled = !_reform || _holdSlot < 0,
        };
        down.AddThemeFontSizeOverride("font_size", 12);
        down.Pressed += () => OnBenchPressed(tail);
        _benchList.AddChild(down);
        RefreshShop();
    }

    /// <summary>
    /// 第445期 §0-1 —— 金の使い道（呼ぶ・枠・売る）。<b>組み直しの窓の手札の下</b>に並べる。
    /// 押せるかどうかは `Map11State` の `CanRecruit` ／ `CanBuySlot` ／ `CanSell` だけを読む（画面は判定を持たない）。
    /// </summary>
    private void RefreshShop()
    {
        if (!St.Stage.Gold.On) return;
        GoldRule g = St.Stage.Gold;
        bool free = St.FreePicks > 0;
        // 第446期: 押せない理由を 1 語（金が足りない）。押せる・押せないの判定は `Map11State` のまま。
        string Short(int cost) => St.Gold < cost ? "・金が足りない" : "";
        // 手札の列は細いので、札の文字は切り（全文は触れたときの説明）、案内の文は折り返す。
        void Fit(Button b) { b.ClipText = true; b.TooltipText = b.Text; b.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill; b.CustomMinimumSize = new Vector2(0, b.CustomMinimumSize.Y); }
        _benchList.AddChild(UiKit.Text($"金 {St.Gold}", 18, GoldColor));
        // 第467期 §1-3: 投資の 1 行（投資のあるステージ＝1 章だけ）。
        if (St.Stage.Invest.On) _benchList.AddChild(UiKit.Text(St.InvestText, 13, GoldColor));
        // 第459期 §7: 拠点が落ちた後、呼ぶ・組み直しが拠点では押せない理由を 1 行。
        if (St.HomeLost && !St.CanReform(_selected))
        {
            Label lost = UiKit.Text("拠点が落ちた——呼ぶ・休む・組み直しは、取っている中間拠点にいる隊でだけできる", 13, UiKit.Hurt);
            lost.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            _benchList.AddChild(lost);
        }
        if (free)
        {
            Label note = UiKit.Text("枠の特典: 候補から 1 枚を無料で選ぶ（選ぶまで作戦に戻れない）", 13, GoldColor);
            note.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            _benchList.AddChild(note);
        }
        // 第469期 §1-4: 加入の表のある 1 章は「呼べる駒 あと n 体」・候補が 1 枚も無ければ「呼べる駒がいない」（判定は `Map11State`）。
        if (St.Stage.Roster.On)
            _benchList.AddChild(UiKit.Text(St.Offers.Count == 0 ? "呼べる駒がいない（このステージの駒は全部そろった）" : $"呼べる駒 あと {St.RosterLeft.Count} 体", 13, GoldColor));
        for (int k = 0; k < St.Offers.Count; k++)
        {
            UnitDef d = St.Offers[k];
            int index = k;
            string head = free ? "無料" : $"呼ぶ {St.RecruitPrice}";   // 第468期: 金の札を掛けた値
            // 第463期 §1-5: ☆のあるステージは「☆1」か「重ねる ☆1→（1／2）」と、呼んだ後の☆の数値（`Map11State.OfferDef`）。
            UnitDef shown = St.OfferDef(d);
            string star = St.OfferStarText(d) is { Length: > 0 } st ? $"  {st}" : "";
            // 第467期 §1-3: 投資の枠から来た札に小さな印（仮・見た目は Codex）。
            string inv = St.IsInvestOffer(d) ? "  ◇投資" : "";
            Button b = UiKit.ActionButton($"{head}  {d.Name}{star}{inv}  HP{shown.MaxHp} 攻{shown.Attack} 速{shown.Speed}{(free ? "" : Short(St.RecruitPrice))}", GoldColor);
            b.Alignment = HorizontalAlignment.Left;
            Fit(b);
            b.Disabled = !_reform || !St.CanRecruit(index);
            if (free) _freeOfferButtons.Add(b);
            AddHandFace(b, d);
            b.Pressed += () =>
            {
                bool wasFree = St.FreePicks > 0;
                int ups = St.StarUpLog.Count;
                if (!St.Recruit(index)) { ShowToast("いまは呼べません", EnemyColor, 3.0f); return; }
                ShowToast(wasFree ? $"{d.Name} を無料で呼んだ（枠の特典）" : $"{d.Name} を呼んだ（金 −{St.RecruitPrice}・残り {St.Gold}）", GoldColor, 3.0f);
                // 第463期 §1-5: ☆が上がった瞬間の短い印（仮・見た目は Codex）。
                if (St.StarUpLog.Count > ups) ShowToast($"★ {St.StarUpLog[^1].Name} が ☆{St.StarUpLog[^1].Star} に上がった", GoldColor, 3.5f);
                ClearHold();
                Refresh();
            };
            _benchList.AddChild(b);
        }
        if (g.Reroll > 0)
        {
            Button re = UiKit.ActionButton($"リロール {g.Reroll}（候補を引き直す）{Short(g.Reroll)}", UiKit.Muted);
            Fit(re);
            re.Disabled = !_reform || !St.CanReroll;
            re.Pressed += () =>
            {
                if (!St.Reroll()) return;
                ShowToast($"候補を引き直した（金 −{g.Reroll}・残り {St.Gold}）", GoldColor, 2.5f);
                Refresh();
            };
            _benchList.AddChild(re);
        }
        if (St.SquadCap < St.Squads.Length)
        {
            Button slot = UiKit.ActionButton($"{St.SquadCap + 1}隊目の枠 {St.SlotPrice}"
                + (g.SlotFreePick ? "（1 枚無料つき）" : "") + Short(St.SlotPrice), UiKit.Muted);
            Fit(slot);
            slot.Disabled = !_reform || !St.CanBuySlot;
            int price = St.SlotPrice;
            slot.Pressed += () =>
            {
                if (!St.BuySlot()) return;
                ShowToast($"{St.Squads[St.SquadCap - 1].Label} が使えるようになった（金 −{price}・残り {St.Gold}）"
                          + (St.FreePicks > 0 ? "——候補から 1 枚を無料で選んでください" : ""), GoldColor, 4.0f);
                Refresh();
            };
            _benchList.AddChild(slot);
        }
        // 第447期 §0-1: 倒れた駒を呼び戻す（候補とは別の口・HP は半分で手札に戻る）。
        if (g.Revive > 0 && St.FallenUnits.Count > 0)
        {
            _benchList.AddChild(UiKit.Text($"倒れた駒（呼び戻す {g.Revive}・HP {g.RevivePercent}% で戻る）", 13, UiKit.Muted));
            for (int k = 0; k < St.FallenUnits.Count; k++)
            {
                UnitState f = St.FallenUnits[k];
                int index = k;
                string why = St.AliveAnywhere(f.Def) ? "・同じ駒が生きている" : Short(g.Revive);
                Button rv = UiKit.ActionButton($"呼び戻す {g.Revive}  {f.Def.Name}{why}", UiKit.Hurt);
                rv.Alignment = HorizontalAlignment.Left;
                Fit(rv);
                rv.Disabled = !_reform || !St.CanRevive(index);
                rv.Pressed += () =>
                {
                    if (!St.Revive(index)) return;
                    ShowToast($"{f.Def.Name} を呼び戻した（HP {f.Hp}/{f.MaxHp}・金 −{g.Revive}・残り {St.Gold}）", GoldColor, 3.0f);
                    ClearHold();
                    Refresh();
                };
                _benchList.AddChild(rv);
                // 第464期 §1-4: 倒れた駒も強化できる（倒れたまま☆が上がる）。☆3 では出さない。
                if (St.Stage.Stars.EnhancePrice > 0 && St.StarOf(f.Def.Id).Star < St.Stage.Stars.Max)
                    _benchList.AddChild(EnhanceButton(f, Fit));
            }
        }
        AddRelicRows();   // 第452期: 手札の隣の「レリック」の段
        AddEnhanceRow(Fit);   // 第464期 §1-4: 強化（選んだ手札・隊の駒）
        string held = _holdBench >= 0 && _holdBench < St.Bench.Count ? St.Bench[_holdBench].Def.Name : "控えの駒を選んで";
        int sellPrice = _holdBench >= 0 && _holdBench < St.Bench.Count ? St.SellPrice(St.Bench[_holdBench]) : g.Sell;   // 第463期: ＋2 × 重ねた枚数
        Button sell = UiKit.ActionButton($"売る ＋{sellPrice}  {held}", UiKit.Muted);
        Fit(sell);
        sell.Disabled = !_reform || !St.CanSell(_holdBench);
        sell.Pressed += () =>
        {
            string name = St.Bench[_holdBench].Def.Name;
            if (!St.Sell(_holdBench)) return;
            ShowToast($"{name} を手放した（金 ＋{sellPrice}・残り {St.Gold}）", GoldColor, 3.0f);
            ClearHold();
            Refresh();
        };
        _benchList.AddChild(sell);
    }

    /// <summary>
    /// 第464期 §1-4 —— 「強化 4 金（☆1 → 1／2）」のボタン（選んだ手札・隊の駒）。☆3 の駒・強化の無い盤では出さない。
    /// 押せるかどうかと理由の 1 行は `Map11State.EnhanceBlock` だけを読む（画面は判定を持たない）。
    /// </summary>
    private void AddEnhanceRow(Action<Button> fit)
    {
        if (St.Stage.Stars.EnhancePrice <= 0) return;
        UnitState? target = _holdBench >= 0 && _holdBench < St.Bench.Count ? St.Bench[_holdBench]
                          : _holdSquad >= 0 && _holdSlot >= 0 ? St.UnitAt(_holdSquad, _holdSlot) : null;
        if (target is null)
        {
            _benchList.AddChild(UiKit.Text($"強化 {St.EnhancePrice} 金: 手札か隊の駒を選ぶと出る", 13, UiKit.Muted));   // 第468期: 金の札を掛けた値
            return;
        }
        if (St.StarOf(target.Def.Id).Star >= St.Stage.Stars.Max) return;
        _benchList.AddChild(EnhanceButton(target, fit));
    }

    /// <summary>強化のボタン 1 つと、押せないときの理由の 1 行（ボタンの説明にも）。</summary>
    private Control EnhanceButton(UnitState target, Action<Button> fit)
    {
        string? why = !_reform ? "「組み直す」を押してから" : St.EnhanceBlock(target);
        string name = target.Def.Name;
        Button en = UiKit.ActionButton($"{St.EnhanceText(target.Def)}  {name}{(why is null ? "" : $"・{why}")}", GoldColor);
        en.Alignment = HorizontalAlignment.Left;
        fit(en);
        en.Disabled = why is not null;
        en.Pressed += () => PressEnhance(target);
        return en;
    }

    /// <summary>強化のボタンを押した（第467期にボタンの中身を外へ出しただけ・絵の口 `enhance-press` も呼ぶ）。つまんでいた駒なら、次の 1 押しは選び直し。</summary>
    private void PressEnhance(UnitState target)
    {
        string name = target.Def.Name;
        int ups = St.StarUpLog.Count;
        if (St.Enhance(target) is null) { ShowToast("いまは強化できません", EnemyColor, 3.0f); return; }
        if (Holding) _enhancedHold = true;   // 第467期 §2
        ShowToast($"{name} を強化した（金 −{St.EnhancePrice}・残り {St.Gold}）", GoldColor, 3.0f);
        // 第463期 §1-5 と同じ短い印（仮・見た目は Codex）。
        if (St.StarUpLog.Count > ups) ShowToast($"★ {St.StarUpLog[^1].Name} が ☆{St.StarUpLog[^1].Star} に上がった", GoldColor, 3.5f);
        Refresh();
    }

    /// <summary>札の名前の後ろの☆（第463期・☆の無いステージは空）。</summary>
    private string StarTag(UnitDef d) => St.StarText(d) is { Length: > 0 } t ? $"  {t}" : "";

    /// <summary>組み直しの案内（いま何ができるか・何をつまんでいるか）。</summary>
    private void RefreshReform()
    {
        bool can = St.CanReform(_selected) && !St.Finished;
        _reformButton.Disabled = !can && !_reform;
        _reformButton.Text = _reform ? (Map11Session.Drafting ? "出撃" : "作戦に戻る") : "組み直す";
        _resetButton.Disabled = !can;
        // 第177期 §3: 逃げ道は**まだ組み始める前だけ**（出したあとに配り直せると意味が変わる）。
        _defaultButton.Visible = Map11Session.Drafting;
        // 第442期 §0-2・§0-3: 隊の数はステージが持つ。到着のある盤では拠点にある駒だけを配る（まだ届いていない駒は配らない）。
        // 第443期: 配る隊の数は `Map11State.DefaultSquadsFilled`（隊が 3 つでも 10 枚なら 2 隊・3 隊目は届いた駒で組む）。
        _defaultButton.Text = St.Stage.Arrival.On ? $"既定の組み方で{St.DefaultSquadsFilled}隊を組む" : $"既定の{St.Squads.Length}隊で始める";
        _defaultButton.Disabled = St.Squads.Any(x => !St.IsLocked(x.Index) && (x.Lost || !St.CanReform(x.Index)));
        _benchTitle.Text = St.Draft && Map11Session.Drafting
            ? $"手札（残り {St.Bench.Count} 枚）"
            : "控えの駒（拠点で交代できます）";

        string held = _holdBench >= 0 && _holdBench < St.Bench.Count
            ? $"控えの {St.Bench[_holdBench].Def.Name}"
            : _holdSlot >= 0 && St.UnitAt(_holdSquad, _holdSlot) is { } u
                ? $"{St.Squads[_holdSquad].Label} {FormationRules.SeatNames[_holdSlot]} {u.Def.Name}"
                : "";
        _reformHint.Text = !_reform
            ? (can ? "" : $"{St.Squads[_selected].Label} は道の上です（拠点の隊だけ組み直せます）")
            : held.Length > 0
                ? $"選択中: {held}"
                : "";
        _reformHint.AddThemeColorOverride("font_color", can || _reform ? GoldColor : UiKit.Faint);
    }

    // =================================================================================
    // 第171期 部A —— 配置の図
    //
    // **席の意味は `FormationRules` から引くだけ**で、写しを持たない。
    // 図そのものは `SeatDiagram`（判定を1つも持たない Control）。
    // =================================================================================

    /// <summary>隊の 5 席を図にする。盤上に出ていればその現在値、まだなら定義の値。</summary>
    private void RenderSquadDiagram(Map11State.Squad s)
    {
        var cells = new List<SeatDiagram.Cell>();
        if (s.Units is { } units)
            foreach (UnitState u in units.Where(u => !u.Def.Traits.Contains(TraitId.Ephemeral)))
                cells.Add(new SeatDiagram.Cell(u.Slot, u.Def, Math.Max(0, u.Hp), u.MaxHp, u.IsAlive, u.Relic));
        else
            // **失われた隊を満タンの既定編成で描かない**（第173期 §1-3 #3）——全滅すると
            // `Units` が null になるので、第172期はここで定義の値を満タンで描いていた。
            foreach ((int slot, UnitDef def) in s.Def.F.Occupied())
                cells.Add(new SeatDiagram.Cell(slot, def, s.Lost ? 0 : def.MaxHp, def.MaxHp, !s.Lost));

        // **空席も描く**（第172期）——組み直しで控えの駒を入れられる場所だから。
        foreach (int slot in Enumerable.Range(0, FormationRules.PlayableSlotCount))
            if (cells.All(c => c.Slot != slot))
                cells.Add(new SeatDiagram.Cell(slot, null, 0, 0, false));
        cells.Sort((x, y) => x.Slot.CompareTo(y.Slot));

        RenderSquadSummary(cells, s);
        _squadDiagram.AllowEmptyPress = _reform && St.CanReform(_selected);
        _squadDiagram.DeadLabel = s.Lost ? "（失われた）" : "（戦死）";
        _squadDiagram.StarText = St.Stage.Stars.On ? St.StarText : null;   // 第463期: 隊の札にも☆
        _squadDiagram.SeatNote = St.Doctrines.Count > 0 ? St.DoctrineShort : null;   // 第468期: 盤の札の開戦時の数値
        _squadDiagram.Render(cells, _squadPick);

        foreach (Node child in _squadFocus.GetChildren()) child.QueueFree();
        UnitState? held = _reform && _holdBench >= 0 && _holdBench < St.Bench.Count ? St.Bench[_holdBench] : null;
        if (held is null && (_squadPick < 0 || cells.First(c => c.Slot == _squadPick).Def is null))
        {
            FocusHint(_squadFocus, _reform
                ? "札を押すとつまみます。もう1枚押すと入れ替わります"
                : s.Lost
                    ? "（この隊は失われました。もう出せません）"
                    : s.Units is null && !s.Deployed
                        ? "（まだ拠点にいます。数字は定義上の値）"
                        : "札を押すと、その駒が何をするか出ます");
            return;
        }
        SeatDiagram.Cell pick = held is not null
            ? new SeatDiagram.Cell(-1, held.Def, held.Hp, held.MaxHp, held.IsAlive, held.Relic)
            : cells.First(c => c.Slot == _squadPick);
        UnitDef d = pick.Def!;
        _squadFocus.AddChild(UiKit.Text(
            $"{(held is not null ? "手札" : FormationRules.SeatNames[_squadPick])}  {d.Name}"
            + (pick.Alive ? "" : "（戦死）"), 15, pick.Alive ? Colors.White : DeadColor));
        // 第453期 §0-4: レリックを持たせる／外すは説明の「上」に（第452期は下で、説明の長い駒では隠れた）。
        AddRelicButtons(_squadFocus, held ?? s.Units?.FirstOrDefault(x => x.Slot == _squadPick && x.IsAlive));
        FocusLine(_squadFocus, $"何をする: {d.PlusText}", UiKit.Muted);
        if (d.MinusText.Length > 0) FocusLine(_squadFocus, $"代わりに: {d.MinusText}", UiKit.Faint);
        if (Map11.LineOf(d.Id) is { } line) FocusLine(_squadFocus, $"どの道で: {line}", GoldColor);
        // その駒から出ている線の説明（図に描いた語をそのまま文字でも出す）。
        // **色は線と同じ 得／損／両方**（第173期 §1-1・出どころは `SeatLinks.ColorOf` の1本）。
        foreach ((string rel, Color tint) in RelationWordsFor(cells, held is not null ? -1 : _squadPick))
            FocusLine(_squadFocus, rel, tint);
    }

    /// <summary>
    /// 図の下に<b>常時</b>出す2つ（第174期 部A #1・#4）——
    /// <b>(1) この隊の関係を 3〜5 行</b>（押さなくても読める。第173期は札を押さないと1本も出なかった）と、
    /// <b>(2) 隊全体にかかる札</b>（席に紐づかないので線が引けないもの）。
    ///
    /// <para><b>並びは 損 → 両方 → 得。</b> 5 行で切るので、<b>切り落とされるのは必ず得の側</b>
    /// ——置く前に気づきたいのは損のほうである（第173期 §1-1 の色と同じ考え）。</para>
    ///
    /// <para><b>元データは手書きしない</b>——線は <see cref="Map11Relations.Of"/>、
    /// 全体札は <see cref="Map11Relations.GlobalNotes"/>（`Unresolved` の「位置を問わない」から引く）。</para>
    /// </summary>
    private void RenderSquadSummary(IReadOnlyList<SeatDiagram.Cell> cells, Map11State.Squad s)
    {
        foreach (Node child in _squadSummary.GetChildren()) child.QueueFree();
        var seats = cells.Where(c => c.Def is not null && c.Alive)
                         .ToDictionary(c => c.Slot, c => c.Def!);
        var links = Map11Relations.Of(seats)
            .OrderBy(l => l.Sign == Map11Relations.LinkSign.Loss ? 0
                        : l.Sign == Map11Relations.LinkSign.Both ? 1 : 2)
            .ThenBy(l => l.From)
            .ToList();

        _squadSummary.AddChild(UiKit.Text(
            links.Count == 0 ? "この隊の関係: （線は1本も無い）"
                             : $"この隊の関係（{Math.Min(links.Count, SummaryLines)} / {links.Count} 本）",
            12, UiKit.Faint));
        foreach (Map11Relations.Link l in links.Take(SummaryLines))
            FocusLine(_squadSummary,
                $"[{Map11Relations.LabelOf(l.Sign)}] {l.Word}{(l.Conditional ? "（条件つき）" : "")}: "
                + $"{seats[l.From].Name} → {seats[l.To].Name}",
                SeatLinks.ColorOf(l.Sign));

        var globals = Map11Relations.GlobalNotes(seats.Values).Take(2).ToList();
        if (globals.Count == 0) return;
        _squadSummary.AddChild(UiKit.Text("この隊全体にかかるもの", 12, UiKit.Faint));
        foreach ((string unit, string why) in globals)
            FocusLine(_squadSummary, $"{unit}: {why}", GoldColor);
    }

    /// <summary>常時出す関係の行数（指示書 部A #1 は 3〜5 行）。</summary>
    private const int SummaryLines = 4;

    /// <summary>敵部隊の 5 席を図にする。<b>空席は空席として描く</b>（先遣は後1 が空いている）。</summary>
    private void RenderFoeDiagram(Map11State.Node node)
    {
        var cells = new List<SeatDiagram.Cell>();
        if (node.Units is { } units)
            foreach (UnitState u in units)
                cells.Add(new SeatDiagram.Cell(u.Slot, u.Def, Math.Max(0, u.Hp), u.MaxHp,
                                               u.IsAlive && !node.Cleared));
        else
            foreach ((int slot, UnitDef def) in node.Def.Enemy.Occupied())
                cells.Add(new SeatDiagram.Cell(slot, def, def.MaxHp, def.MaxHp, !node.Cleared));

        if (_foePick >= 0 && cells.All(c => c.Slot != _foePick)) _foePick = -1;
        _foeDiagram.DeadLabel = "（倒れた）";
        _foeDiagram.Render(cells, _foePick);

        foreach (Node child in _foeFocus.GetChildren()) child.QueueFree();
        if (_foePick < 0)
        {
            FocusHint(_foeFocus, node.Cleared ? "（撃破済み）" : "札を押すと、その駒が何をするか出ます");
            return;
        }
        SeatDiagram.Cell pick = cells.First(c => c.Slot == _foePick);
        UnitDef d = pick.Def!;
        _foeFocus.AddChild(UiKit.Text($"{FormationRules.SeatNames[_foePick]}  {d.Name}"
            + (pick.Alive ? "" : "（倒れた）"), 15, pick.Alive ? Colors.White : DeadColor));
        // 敵には説明文の元データが1体も無いので、札ごとの1行で埋める（第170期）。
        foreach (string l in Map11Info.LinesOf(d)) FocusLine(_foeFocus, l, UiKit.Muted);
        if (Map11Info.IsBoardRuleHolder(d))
            FocusLine(_foeFocus, "★ この駒が倒れるとルールが消える", GoldColor);
        foreach ((string rel, Color tint) in RelationWordsFor(cells, _foePick))
            FocusLine(_foeFocus, rel, tint);
        // 第174期 部A #4 —— 敵側も同じ「部隊全体にかかるもの」を出す（盤面ルールは別に出ている）。
        foreach ((string unit, string why) in Map11Relations.GlobalNotes(new[] { d }))
            FocusLine(_foeFocus, $"{unit}: {why}", GoldColor);
    }

    /// <summary>
    /// その席から出ている／その席に入っている関係を文にする。
    /// <b>元データは `Map11Relations`（席から機械で引いたもの）そのまま。</b>
    /// </summary>
    private static IEnumerable<(string Text, Color Tint)> RelationWordsFor(
        IReadOnlyList<SeatDiagram.Cell> cells, int slot)
    {
        var seats = cells.Where(c => c.Def is not null && c.Alive)
                         .ToDictionary(c => c.Slot, c => c.Def!);
        foreach (Map11Relations.Link l in Map11Relations.Of(seats))
        {
            // **語に意味の1行を添える**（第172期 §1-3）——第171期の観察ログ
            // 「ヒサの標が**どんな効果なのか分からない**」（問い1）への答え。
            // 文は `Map11Relations.Rules` が持ち、**網羅性は `--map11-phase172` が門にする**。
            string mean = Map11Relations.MeanOf(l.Trait) is { Length: > 0 } m ? $"（{m}）" : "";
            // **得／損／両方 と、条件つき（点線）かを文にも出す**（第173期 §1-1）
            // ——線の色に気づかなくても、押せば同じことが文で読める。
            string sign = $"[{Map11Relations.LabelOf(l.Sign)}]";
            string dash = l.Conditional ? "（条件つき）" : "";
            Color tint = SeatLinks.ColorOf(l.Sign);
            if (l.From == slot) yield return ($"{sign} → {seats[l.To].Name}：{l.Word}{dash}{mean}", tint);
            else if (l.To == slot) yield return ($"{sign} ← {seats[l.From].Name}：{l.Word}{dash}{mean}", tint);
        }
    }

    private static void FocusHint(VBoxContainer box, string text)
        => box.AddChild(UiKit.Text(text, 12, UiKit.Faint));

    private static void FocusLine(VBoxContainer box, string text, Color color)
    {
        Label l = UiKit.Text("　" + text, 12, color);
        l.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        box.AddChild(l);
    }

    /// <summary>
    /// 選んでいる隊の中身。<b>説明文は `UnitDef.PlusText` / `MinusText` から引くだけ</b>
    /// ——`docs/units.md` を生成しているのと同じ元データなので、写しを持たない（自己検査 (e)）。
    ///
    /// <para>見出しを2つに分ける（指示書 §1-2）——<b>「何をする」</b>（全15枚・元データ）と
    /// <b>「どの道で」</b>（第164〜168期で書けた4枚だけ・`Map11.LineOf`）。</para>
    /// </summary>
    private void RefreshSquadDetail()
    {
        foreach (Node child in _squadDetail.GetChildren()) child.QueueFree();
        Map11State.Squad s = St.Squads[_selected];

        RenderSquadDiagram(s);
        _squadMore.Text = _squadDetailBox.Visible ? "文章を畳む" : "くわしく（文章）";

        _squadDetail.AddChild(UiKit.Text($"{s.Label}（{s.Role}）", 17, Colors.White));
        Label plan = UiKit.Text(Map11Info.PlanOf(s.Def.Id).Replace("**", ""), 13, GoldColor);
        plan.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _squadDetail.AddChild(plan);
        _squadDetail.AddChild(UiKit.Text("", 6, UiKit.Faint));

        // 盤上に出ている駒があればその現在値、まだ出ていなければ定義の値を出す。
        var rows = s.Units is { } units
            ? units.Where(u => !u.Def.Traits.Contains(TraitId.Ephemeral))
                   .OrderBy(u => u.Slot)
                   .Select(u => (u.Slot, u.Def, u.Hp, u.MaxHp, Alive: u.IsAlive)).ToList()
            : s.Def.F.Occupied()
                   .Select(o => (o.Slot, o.Def, Hp: o.Def.MaxHp, MaxHp: o.Def.MaxHp, Alive: true)).ToList();

        foreach (var r in rows)
        {
            Color tint = r.Alive ? UiKit.Ink : DeadColor;
            string seat = FormationRules.SeatNames[Math.Clamp(r.Slot, 0, FormationRules.TotalSlots - 1)];
            _squadDetail.AddChild(UiKit.Text(
                r.Alive
                    ? $"{seat}  {r.Def.Name}{StarTag(r.Def)}   HP {r.Hp}/{r.MaxHp} ・ 攻{r.Def.Attack} ・ 速{r.Def.Speed}"
                    : $"{seat}  {r.Def.Name}{StarTag(r.Def)}   （戦死）",
                14, tint));
            // 第468期 §1-3: 盤の札が効く席なら、開戦時の数値（「開戦時 HP 60 → 75・攻 9 → 10（前のめり）」・仮の見た目）。
            if (r.Alive && St.DoctrineText(r.Def, r.Slot) is { Length: > 0 } doc)
                Wrapped($"　{doc}", 12, GoldColor);
            Wrapped($"　何をする: {r.Def.PlusText}", 12, r.Alive ? UiKit.Muted : DeadColor);
            if (r.Def.MinusText.Length > 0)
                Wrapped($"　代わりに: {r.Def.MinusText}", 12, r.Alive ? UiKit.Faint : DeadColor);
            if (Map11.LineOf(r.Def.Id) is { } line)
                Wrapped($"　どの道で: {line}", 12, r.Alive ? GoldColor : DeadColor);
            _squadDetail.AddChild(UiKit.Text("", 4, UiKit.Faint));
        }
        if (s.Units is null && !s.Deployed)
            _squadDetail.AddChild(UiKit.Text("（まだ拠点にいます。数字は定義上の値）", 12, UiKit.Faint));

        void Wrapped(string text, int size, Color color)
        {
            Label l = UiKit.Text(text, size, color);
            l.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            _squadDetail.AddChild(l);
        }
    }

    /// <summary>
    /// 右で選んでいる敵部隊の中身。<b>第173期 §1-4 に敵の <c>UnitDef</c> へ説明文を入れた</b>ので、
    /// 味方と同じ出どころ（<see cref="Map11Info.LinesOf"/>）から引く。
    ///
    /// <para>用語は<b>括弧の中を主、名前を従</b>にしてある（§1-3）——
    /// 観察ログの「()で効果を書いてくれていたからなんとか分かった」に合わせた。</para>
    /// </summary>
    private void RefreshFoeDetail()
    {
        foreach (Node child in _foeDetail.GetChildren()) child.QueueFree();
        Map11State.Node node = FoeView;

        RenderFoeDiagram(node);
        _foeMore.Text = _foeDetailBox.Visible ? "文章を畳む" : "くわしく（文章）";

        _foeDetail.AddChild(UiKit.Text(
            (node.IsReserve ? $"{St.LaneName(node.Def.Road)} ・ 予備隊 ・ {node.Def.Name}"
                : node.Def.Stationary || node.IsHero ? $"{(node.Pos == St.Graph.Portal ? Map11.PortalName : PlaceName(node.Pos))} ・ {node.Def.Name}"   // 第477期
                : node.FromPortal ? $"{St.LaneName(node.Def.Road)} ・ {Map11.PortalName}から出てきた部隊 ・ {node.Def.Name}"
                : $"{St.Stage.LaneNames[node.Def.Road]} {node.Def.Index + 1} 戦目 ・ {node.Def.Name}")
            + (node.Cleared ? "（撃破済み）" : ""), 16, node.Cleared ? DeadColor : Colors.White));

        // 盤上に立っている駒があればその現在値、まだ当たっていなければ定義の値。
        var rows = node.Units is { } units
            ? units.OrderBy(u => u.Slot)
                   .Select(u => (u.Slot, u.Def, u.Hp, u.MaxHp, Alive: u.IsAlive)).ToList()
            : node.Def.Enemy.Occupied()
                   .Select(o => (o.Slot, o.Def, Hp: o.Def.MaxHp, MaxHp: o.Def.MaxHp, Alive: true)).ToList();

        foreach (var r in rows)
        {
            bool live = r.Alive && !node.Cleared;
            Color tint = live ? UiKit.Ink : DeadColor;
            string seat = FormationRules.SeatNames[Math.Clamp(r.Slot, 0, FormationRules.TotalSlots - 1)];
            _foeDetail.AddChild(UiKit.Text(
                live
                    ? $"{seat}  {r.Def.Name}   HP {r.Hp}/{r.MaxHp} ・ 攻{r.Def.Attack} ・ 速{r.Def.Speed}"
                    : $"{seat}  {r.Def.Name}   （倒れた）",
                14, tint));
            foreach (string line in Map11Info.LinesOf(r.Def))
            {
                Label l = UiKit.Text($"　{line}", 12, live ? UiKit.Muted : DeadColor);
                l.AutowrapMode = TextServer.AutowrapMode.WordSmart;
                _foeDetail.AddChild(l);
            }
            if (Map11Info.IsBoardRuleHolder(r.Def))
            {
                Label l = UiKit.Text("　★ この駒が倒れるとルールが消える", 12, live ? GoldColor : DeadColor);
                l.AutowrapMode = TextServer.AutowrapMode.WordSmart;
                _foeDetail.AddChild(l);
            }
            _foeDetail.AddChild(UiKit.Text("", 4, UiKit.Faint));
        }
    }

    /// <summary>戦闘の記録（<b>戦闘1回につき1行</b>）。マップ上と結果画面の両方に同じものを出す。</summary>
    private void RefreshHistory()
    {
        foreach (Node child in _history.GetChildren()) child.QueueFree();
        if (Map11Session.BattleLog.Count == 0)
        {
            _history.AddChild(UiKit.Text("（まだ戦っていません）", 12, UiKit.Faint));
            return;
        }
        foreach (Map11Session.Line l in Map11Session.BattleLog)
        {
            _history.AddChild(UiKit.Text(HistoryLine(l), 13, l.Won ? UiKit.Ink : UiKit.Hurt));
            foreach (string note in l.Notes)
            {
                Label n = UiKit.Text($"　　{note}", 12, GoldColor);
                n.AutowrapMode = TextServer.AutowrapMode.WordSmart;
                _history.AddChild(n);
            }
        }
    }

    /// <summary>戦闘の記録の1行。<b>第174期に「作戦ターン」と「迎撃」の印を足した</b>（§2-2）。第459期: T の数は上の帯と同じ作戦ターン（1 から）。</summary>
    private static string HistoryLine(Map11Session.Line l) =>
        (l.Turn > 0 ? $"T{l.Turn} " : "") + $"{l.No}戦目  "
        + (l.Intercept ? "【迎撃】" : "") + $"{l.Squad} → {l.Road} {l.Foe}"
        + $"  {(l.Won ? "抜いた" : "抜けず")}  （残り {l.Alive}枚 ・ HP {l.HpPercent:F0}%{(l.AllyShock > 0 ? $"（味方の雷で {l.AllyShock} 枚）" : "")}）";   // 第467期 §3

    private void ShowResult()
    {
        if (Map3DMode.Active) MapMusic.Play(this, St.Won ? MapMusic.Track.Win : MapMusic.Track.Lose);   // 第480期: 曲の口（ファイルが無ければ黙る）
        _resultTitle.Text = HunterBoard && St.Rout ? (St.HunterDriven ? HunterGoneText : St.Won ? "生還" : St.HunterLost ? "全滅" : "時間切れ")   // 第480期: 撤退の局面の終わり方
            : St.Won ? "踏破" : St.Fallen ? "拠点 陥落" : St.HeroArrived ? "勇者が到着した" : St.TimeUp ? "時間切れ" : "撤退";
        // **生存枚数は2つ出す**（第169期に画面内で数え方が2通りに割れていた）。
        var lines = new List<string>
        {
            // 第440期 §3-2: **ステージ名**を頭に。
            St.Stage.Title,
            // 第476期: 3D では検証の数（部分点・数え方 2 通り）を出さない——検証の層（F3）が持つ。
            Map3DMode.Active ? $"抜いた敵部隊 {St.ClearedCount} / {St.Stage.TotalNodes}" : $"抜いた敵部隊 {St.ClearedCount} / {St.Stage.TotalNodes}（部分点 {St.Partial():F2}）",
            Map3DMode.Active ? $"生き残った駒 {Map11Session.AliveIncludingReserve} 枚" : $"盤上に残った枚数 {Map11Session.AliveOnMap} 枚"
            + $" ／ 未出撃を含む枚数 {Map11Session.AliveIncludingReserve} 枚",
            $"戦闘回数 {St.Battles} 回",
        };
        // 第177期 §2（第176期 §3）—— **制圧した作戦ターンと、湧いた敵部隊の数。**
        if (St.Portal.On)
        {
            lines.Add(St.Captured
                ? $"{Map11.PortalName} を制圧したのは 作戦ターン {St.CapturedTurn + 1}"
                : $"{Map11.PortalName} は制圧できなかった");
            lines.Add($"{Map11.PortalName} から湧いた敵部隊 {St.SpawnCount} 部隊"
                + $"（うち抜いた {St.Spawns.Count(n => n.Cleared && !n.IsReserve && !n.IsHero && !n.Retreated)} 部隊）");
            // 第441期 §3: 敵の予備隊。
            if (St.Reserve is { } rv)
                lines.Add(rv.Retreated ? $"敵の予備隊（{rv.Def.Name}）は退いた" : rv.Cleared ? $"敵の予備隊（{rv.Def.Name}）を抜いた（{St.LaneName(rv.Def.Road)}）"
                    : St.ReserveWaiting ? $"敵の予備隊（{rv.Def.Name}）は {Map11.PortalName} で待機のまま"
                    : $"敵の予備隊（{rv.Def.Name}）は {St.LaneName(rv.Def.Road)} に残った");
            if (St.SecondBaseFalls > 0) lines.Add($"第2拠点を取り返された {St.SecondBaseFalls} 回");
            // 第444期: 中間拠点と見返りの増援・勇者の予告。
            if (St.Graph.Cells.Any(c => c.Kind == MapGraph.Kind.Outpost))
                lines.Add($"中間拠点を取った {St.OutpostCaptures} 回（取り返された {St.OutpostLosses} 回・いま味方 {St.HeldOutposts.Count} か所）");
            if (St.Deliveries.Count > 0)
                lines.Add("見返りの増援: " + string.Join(" ／ ", St.Deliveries.Select(d => $"{d.Unit.Def.Name}（{d.Reason}・{d.Place}）")));
            if (St.HeroArrived) lines.Add($"作戦ターン {St.Stage.TurnCap} で勇者パーティーが着いた");
            // 第454期: 勇者（現れた刻・その後）とレリックが働いた回数。
            if (St.Stage.Hero.On && St.Stage.Hero.Chaser)
                // 第459期: 追ってくる勇者（現れた作戦ターン・マス・その後・戦った回数・HP の推移）と、拠点が落ちたか。
                lines.Add(St.HeroTurn < 0 ? $"勇者: {St.HeroOutcome}"
                    : $"勇者: 作戦ターン {St.HeroTurn} に現れた・{St.HeroOutcome}（戦った {St.HeroBattles} 回・当てた隊 {St.HeroSquads.Count}・HP {string.Join(" → ", St.HeroHpTrail)}）");
            if (St.HomeLost)
                lines.Add($"拠点が落ちた（作戦ターン {St.HomeLostTurn}・{St.HomeLostBy}）——その後は中間拠点だけで続けた");
            if (St.Stage.Hero.On && St.Stage.Hero.Chaser) { /* 第459期: 上に出した */ }
            else if (St.Stage.Hero.On && St.Stage.Hero.AfterCapture)
                // 第455期: 勇者を倒した（戦った回数・当てた隊・持ち越した HP の推移）。
                lines.Add(St.HeroTurn < 0 ? $"勇者: {St.HeroOutcome}"
                    : $"勇者を{St.HeroOutcome}（作戦ターン {St.HeroTurn} に現れた・戦った {St.HeroBattles} 回・当てた隊 {St.HeroSquads.Count}・HP {string.Join(" → ", St.HeroHpTrail)}）");
            else if (St.Stage.Hero.On && St.Stage.Hero.Gatekeeper)
                // 第456期: 門番の勇者（倒した ／ 立ったまま・戦った回数・当てた隊・HP の推移）。
                lines.Add(St.HeroTurn < 0 ? $"勇者: {St.HeroOutcome}"
                    : $"勇者{(St.Hero is { Cleared: true } ? "を倒した" : ": " + St.HeroOutcome)}（作戦ターン {St.HeroTurn} に本陣の前に立った・戦った {St.HeroBattles} 回・当てた隊 {St.HeroSquads.Count}・HP {string.Join(" → ", St.HeroHpTrail)}）");
            else if (St.Stage.Hero.On)
                lines.Add(St.HeroTurn < 0 ? "勇者: 現れなかった"
                    : $"勇者: 作戦ターン {St.HeroTurn} に現れた・{St.HeroOutcome}（戦った {St.HeroBattles} 回・当てた隊 {St.HeroSquads.Count}）");
            if (St.RetreatedCount > 0) lines.Add($"退いた敵部隊 {St.RetreatedCount}（制圧した作戦ターンに退いた）");
            if (Map11Session.RelicWorked.Count > 0)
                lines.Add("レリックが働いた: " + string.Join(" ／ ", Map11Session.RelicWorked.Select(kv => $"◆{RelicCatalog.Info(kv.Key.Relic).Name}（{kv.Key.Unit}）{kv.Value} 回")));
            // 第459期 §2: 期限は「作戦ターン {TurnCap} が最後」。
            if (St.TimeUp) lines.Add($"作戦ターン {St.Stage.TurnCap} で期限——{Map11.PortalName} を制圧できなかった（時間切れ）");
            // 第445期: 制圧で勝った盤は、掃除をしなかった敵部隊を「退いた」と出す。金の出入り。
            if (St.Stage.WinOnCapture && St.Won && !St.Stage.Hero.AfterCapture) lines.Add($"退いた敵部隊 {St.FoesRemaining}（制圧で勝ち・残りは退いた）");
            if (St.Stage.Gold.On)
                lines.Add($"金: 稼いだ {St.GoldLog.Where(e => e.Amount > 0).Sum(e => e.Amount)} ・ 使った {-St.GoldLog.Where(e => e.Amount < 0).Sum(e => e.Amount)}"
                          + $" ・ 余り {St.Gold} ・ 呼んだ {St.Recruits} 枚 ・ 売った {St.Sold} 枚 ・ 使えた隊 {St.SquadCap}"
                          + (St.Stage.Gold.Reroll > 0 ? $" ・ リロール {St.Rerolls} 回" : "")
                          + (St.Stage.Gold.Revive > 0 ? $" ・ 呼び戻した {St.Revives} 枚" : ""));
        }
        // 第177期 §3 —— **開始時に自分で組んだ編成**（次の期の材料）。
        lines.Add("");
        lines.Add("開始時の編成:");
        if (Map11Session.OpeningLines.Count == 0) lines.Add("　（出撃していません）");
        // 第441期 §2: 途中到着（届いた枚数）と、開始の引きが保証 3 条件を満たせなかった印。
        if (St.Stage.Arrival.On && St.Stage.Arrival.Delivers && St.Draft)
            lines.Add($"　届いた駒 {St.ArrivedCount} 枚（まだ届いていない {St.Arrivals.Count} 枚）"
                + (St.OpeningOk ? "" : $"　※ 開始の 10 枚が保証 3 条件を満たせなかった（引き直し {St.OpeningRerolls} 回）"));
        foreach (string line in Map11Session.OpeningLines) lines.Add("　" + line);
        lines.Add("");
        lines.Add("戦闘の記録:");
        if (Map11Session.BattleLog.Count == 0) lines.Add("　（戦っていません）");
        foreach (Map11Session.Line l in Map11Session.BattleLog)
        {
            lines.Add("　" + HistoryLine(l));
            foreach (string note in l.Notes) lines.Add("　　　" + note);
        }
        lines.Add("");
        lines.Add($"seed {Map11Session.Seed}（この数字を控えれば同じ通しを再現できます）");
        // 第477期 続き 3: 負けた通しでは「どの隊が誰に負けたか」を頭に 1 行（負けた理由が分かるように・戦闘の記録から読むだけ）。
        if (St.Won && St.Stage.WinLine.Length > 0) lines.Insert(0, St.Stage.WinLine + Nl);   // 第478期: 次のステージへの予告の 1 行
        if (!St.Won && Map11Session.BattleLog.Where(l => !l.Won).ToList() is { Count: > 0 } lostFights)
            lines.Insert(0, "負けた戦闘: " + string.Join(" ／ ", lostFights.Select(l =>
                $"{l.Squad} が {System.Text.RegularExpressions.Regex.Replace(l.Foe, @"^\d+\.\s*", "")} に負けた" + (l.Turn > 0 || l.Intercept ? $"（{(l.Turn > 0 ? $"{l.Turn} 刻目" : "")}{(l.Turn > 0 && l.Intercept ? "・" : "")}{(l.Intercept ? "拠点の迎撃" : "")}）" : ""))));
        _resultBody.Text = string.Join("\n", lines);
        RefreshResultFaces();
        LeanResult();   // 第479期: 3D は 踏破・刻・失った駒の顔・金 だけ（細かい戦績は「詳細」の奥）
        _resultScroll.ScrollVertical = 0;
        _resultOverlay.Visible = true;
        ChapterResultView();   // 第460期 §A-3: 1 章ならボタンを替える（単発は「もう一度」のまま）
    }

    // =================================================================================
    // 表示の引き直し
    // =================================================================================

    /// <summary>札の中の改行（この行以外に生の改行文字を書かないための定数）。</summary>
    private static readonly string Nl = "\n";

    /// <summary>マスの名前。<b>出どころは <see cref="Map11Orders.CellName"/> の1本</b>（写しを持たない）。</summary>
    private static string CellName(int road, int cell) => Map11Orders.CellName(cell);

    /// <summary>
    /// 隊の HP 割合。<b>分母は「いまのロスター」</b>（第174期 部A #8）——
    /// 第173期までは<b>定義上の5枚</b>の <c>MaxHp</c> の和だったので、
    /// 控えの駒と入れ替えたり駒が倒れたりした隊で割合が合わなくなっていた。
    /// </summary>
    private static double SquadHpPercent(Map11State.Squad s)
    {
        if (s.Units is not { } u) return 100.0;
        int max = u.Sum(x => x.MaxHp);
        return max == 0 ? 0 : 100.0 * u.Where(x => x.IsAlive).Sum(x => x.Hp) / max;
    }

    private static double NodeHpPercent(Map11State.Node n)
        => n.DefMaxHp == 0 ? 0 : 100.0 * n.HpNow / n.DefMaxHp;

    private void Refresh()
    {
        RefreshRelicOffer();   // 第452期: 中間拠点を取った刻のレリックの候補
        // 第174期 §2-2: **画面上部に「作戦ターン N」**。時間を切った設定では出さない。
        // 第177期 §2: 拠点ありでは**勝ち条件が「制圧 ＋ 盤上の敵 0」**なので、
        // 「抜いた敵部隊 n / 4」だけでは何が残っているか読めない——湧いたぶんも出す。
        int left = St.Nodes.Sum(r => r.Count(x => !x.Cleared)) + St.Spawns.Count(x => !x.Cleared)
                   + (St.ReserveWaiting ? 1 : 0);
        _mapHeadlineText = $"{St.Stage.Title} ・ "
            + (St.Stage.FoeScale.Active ? $"{St.Stage.FoeScale.BarText} ・ " : "")   // 第462期 §1-3: 1 章の敵の倍率（×1.0 は出さない）
            // 第447期 §0-3: 勝ち条件の文（勇者の予告の言い換え）と金は題の直後（長い行の右端は切れるので、seed を最後に回す）。
            + (St.TimeLimitLeft is { } limit ? $"{St.Stage.TurnCap} 作戦ターン以内に{Map11.PortalName}を制圧（あと {limit}） ・ " : "")
            // 第455期: 制圧の後は勇者が時計（期限を外す）。
            + (St.HeroClock && St.Hero is { Cleared: false } hh ? $"勇者を倒せば勝ち（HP {hh.HpNow}） ・ " : "")
            // 第445期 §0-1: 金（金のある盤だけ）。
            + (St.Stage.Gold.On ? $"金 {St.Gold} ・ " : "")
            + (St.Time.On ? $"作戦ターン {Map11Session.ShownTurn} ・ " : "")
            + (St.Portal.On
                ? $"{(St.Captured ? "制圧済み" : Map11.PortalName + "は敵のもの")} ・ 残る敵部隊 {left}"
                : $"抜いた敵部隊 {St.ClearedCount} / {St.Stage.TotalNodes}")
            + $" ・ 戦闘 {St.Battles} 回"
            + $" ・ seed {Map11Session.Seed}";

        for (int i = 0; i < St.Squads.Length; i++)
        {
            Map11State.Squad s = St.Squads[i];
            string where = s.Lost ? "失われた"
                : s.Cell < 0 ? (s.Units is null ? "未出撃（拠点）" : "拠点")
                : $"{St.Stage.LaneNames[s.Road]} {CellName(s.Road, s.Cell)}";
            // 第177期 §3: **1 枚も配っていない隊を「HP 0%」と書かない**（空席である）。
            string stat = s.Units is null
                ? (s.Lost ? "—" : $"{s.Def.F.Occupied().Count()} 枚 ・ HP 100%")
                : s.Units.Count == 0 ? "（空席）"
                : $"{s.Units.Count(u => u.IsAlive)} 枚 ・ HP {SquadHpPercent(s):F0}%";
            _squadButtons[i].Text = $"{s.Label}  ({s.Role})" + Nl + stat + Nl + where
                + (s.Lost || !St.Time.On ? "" : $"　命令: {OrderText(i)}");
            _squadButtons[i].Disabled = s.Lost;
            _squadButtons[i].Modulate = i == _selected ? new Color(0.72f, 1.0f, 0.90f) : Colors.White;

            // **盤上に札を出すのは道へ出ている隊だけ**（第170期）。待機と全滅は左のパネルが持つ
            // ——中身のパネルを常時開いたぶんパネルが伸びて、拠点の札が下に隠れたため。
            // 同じ言葉の表を2つ作らない（第124期 §4）。
            // 第174期: **位置はマス単位**（道の上も拠点も同じ規則で置く）。
            Marker m = _squadMarkers[i];
            if (s.Lost) { m.Set("", PlayerColor, visible: false); _arrows[i].Hide(); }
            else
            {
                int alive = s.Units?.Count(u => u.IsAlive) ?? s.Def.F.Occupied().Count();
                // 拠点にいる隊は**縦に並べる**（3 隊が重なると札が読めない）。
                // **敵の拠点も1点に集まる**ので同じ扱い（第177期）。
                // 敵の拠点は札が重なる（ポータル自身の札・湧いた部隊・複数の隊が同じ1点）ので、
                // **隊は手前（拠点寄り）へずらしてから縦に並べる**（第177期・ポンの2巡目で読めなかった）。
                // 第457期 §0-2: 敵の拠点にいる隊は**そこにいる隊の並び順**で敵の拠点の札の左に縦に並べる（隊の番号で並べると、1 隊だけでも北の砦の脇へずれた）。
                int portalRank = St.Squads.Take(i).Count(q => !q.Lost && q.Pos == St.Graph.Portal);
                int portalCount = St.Squads.Count(q => !q.Lost && q.Pos == St.Graph.Portal);
                Vector3 at = s.Pos == St.Graph.Home ? Stack(BasePos, i)
                    : s.Pos == St.Graph.Portal ? PortalPos + new Vector3(-4.6f, 0, (portalRank - (portalCount - 1) / 2f) * 3.6f * _labelScale)
                    : PosOf(s.Pos) + new Vector3(-3.4f, 0, 0);
                if (_firstRefresh) m.MoveTo(at); else m.SlideTo(at);
                m.Set($"{s.Label}" + Nl
                      + (s.Units is { Count: 0 } ? "（空席）" : $"{alive}枚 {SquadHpPercent(s):F0}%"),
                      PlayerColor);
                // 操作案内の点滅は MapActionGuide の1箇所。隊の選択色は左の札に残す。
                // 第175期 §1-2 —— **隊から行き先へ矢印**。
                // 第177期: **途中に敵がいればそこで止め、その先は点線**（第176期 §3-1 #2）。
                Dest d = Map11Session.Destinations[i];
                bool arrived = AtDest(i);
                // 第459期: 拠点が落ちた後の行き先「拠点」は「その場で待つ」なので矢印を出さない。
                if (arrived || St.Finished || (d.AtHome && St.HomeLost)) _arrows[i].Hide();
                else
                {
                    Vector3 goal = PosOf(d.Id);
                    Vector3 stop = d.AtHome ? goal : PosOf(ArrowStopCell(i, d));
                    _arrows[i].Set(at, stop, goal);
                }
            }
        }

        foreach (Node child in _roadList.GetChildren()) child.QueueFree();
        int marker = 0;
        for (int road = 0; road < St.Stage.LaneCount; road++)
        {
            _roadList.AddChild(UiKit.Text(St.Stage.LaneNames[road], 16, GoldColor));
            for (int i = 0; i < St.Nodes[road].Length; i++)
            {
                Map11State.Node n = St.Nodes[road][i];
                _roadList.AddChild(FoeButton(n, $"{i + 1}. "));

                Marker m = _nodeMarkers[marker++];
                Place(m, n, road);
            }

            // 第177期 §2: **敵の拠点から湧いた部隊**（この道のぶん）。抜いたものは出さない。
            foreach (Map11State.Node n in St.Spawns)
                if (n.Def.Road == road && !n.Cleared)
                    _roadList.AddChild(FoeButton(n, "＋ "));
        }

        // 第441期 §3: 待機中の予備隊（どの経路にも属さないので、経路の一覧の後ろに 1 行）。
        if (St.ReserveWaiting && St.Reserve is { } idle)
        {
            _roadList.AddChild(UiKit.Text(Map11.PortalName, 16, GoldColor));
            _roadList.AddChild(FoeButton(idle, "予備隊 ・ 待機中 ・ "));
        }

        // 盤の上の湧きの板（道をまたいで、湧いた順に並べる）。
        int spawn = 0;
        // 第457期 §0-2: 敵の拠点で重なる札のずらしは**今そこにいる敵の数**で（抜いた湧きを番号に数えない——勇者が盤の外へ押し出された）。
        int atPortal = St.Nodes.Sum(r => r.Count(x => !x.Cleared && x.Pos == St.Graph.Portal));
        foreach (Map11State.Node n in St.Spawns)
        {
            Marker m = SpawnMarker(spawn++);
            int stack = !n.Cleared && n.Pos == St.Graph.Portal ? ++atPortal : 0;
            Place(m, n, n.Def.Road, stackAtPortal: stack);
            // 第441期 §3: **予備隊は行き先の経路と「あと n 刻」**（先頭の「◀ あと」より優先）。
            if (n.IsReserve && !n.Cleared)
            {
                // 第477期: 待ち構える敵の奥で詰まって動かない予備隊は「あと n」ではなく「◯◯の奥で待機」。
                if (StuckBehind(n) is { } wall) m.SetNote($"予備隊 ・ {wall}の奥で待機", GoldColor, false);
                else m.SetNote($"予備隊 → {St.LaneName(n.Def.Road)} ・ 拠点まで あと {St.ReserveEta ?? 0}", UiKit.Hurt, true);
            }
        }
        for (int i = spawn; i < _spawnMarkers.Count; i++) _spawnMarkers[i].Set("", EnemyColor, false);
        RefreshFoeArrows();
        RefreshReserveRoute();

        RefreshPortal();
        RefreshOutposts();

        // 第476期（不具合の直し）: まだ開けていない隊の枠と、駒のいない隊は数えない（「待機 4 隊」と出ていた）。
        // 試遊（2026-11-15）: 行き先を拠点の外に決めた隊も数えていて、「拠点が空になります」の警告と食い違っていた——3D では拠点で待つ隊だけ。
        int waiting = St.Squads.Count(x => !x.Lost && x.Road < 0 && !St.IsLocked(x.Index) && (x.Units is not { } wu || wu.Any(u => u.IsAlive))
                                          && (!Map3DMode.Active || !St.Time.On || Map11Session.Destinations[x.Index].AtHome));
        _homeLabel.Text = St.HomeLost ? "拠点（陥落）"   // 第459期 §7
            : waiting == 0 ? "拠点" : $"拠点（待機 {waiting} 隊）";
        _homeLabel.Modulate = St.HomeLost ? new Color(1.0f, 0.45f, 0.40f) : Colors.White;

        RefreshSquadDetail();
        RefreshFoeDetail();
        RefreshHistory();
        RefreshBench();
        RefreshReform();

        bool busy = St.Finished || Map11Session.TurnRunning;
        Map11State.Squad sel = St.Squads[_selected];
        RefreshDestButtons();
        _run.Disabled = busy;
        _advanceTurn.Disabled = busy;
        RefreshClock();
        // 第175期: **1 行にまとめた**（第174期は「いまの命令」と「行き先」で2行になっていた）。
        _orderHint.Text = St.Time.On
            ? $"{sel.Label} の行き先: {Map11Orders.Where(St.Graph, Map11Session.Destinations[_selected])}"
              + $"　→ この作戦ターン: {OrderText(_selected)}"
            : "";
        RefreshScreen();
        FloatNewGold();
        RefreshGuide();
        RefreshStaging();
        if (Map3DMode.Active) RefreshMap3D();
        RefreshForm3D();   // 第483期: 編成の札（3D の新しい編成画面・`Map11Main.Form3D.cs`）
        _firstRefresh = false;
    }

    /// <summary>
    /// 右のパネルの敵部隊 1 行（押すと中身が下に出る）。
    /// <b>湧いた部隊も最初からいる部隊も同じ1本で書く</b>——同じ言葉の表を2つ作らない（第124期 §4）。
    /// </summary>
    private Button FoeButton(Map11State.Node n, string prefix)
    {
        int alive = n.Cleared ? 0 : n.Units?.Count(u => u.IsAlive) ?? n.Def.Enemy.Occupied().Count();
        // 第175期 §1-3: **「あと n ターンで前進」はパネルから消して盤の上へ移した。**
        string text = n.Cleared
            ? $"{prefix}{n.Def.Name} — 撃破"
            : $"{prefix}{n.Def.Name}" + Nl
              + (Map11.SquadLineOf(n.Def.Name) is { Length: > 0 } line ? line + Nl : "")
              + Map11.RuleLineOf(n.Def.Enemy) + Nl
              + $"{alive} 体 ・ 残り HP {NodeHpPercent(n):F0}%"
              + (n.Def.Road >= 0 && n.Pos == St.Graph.Portal ? $"（{Map11.PortalName}）" : "");   // 第458期: 位置で見る（1-1 ／ 1-2 は同じ結果）
        var button = new Button
        {
            Text = text,
            Alignment = HorizontalAlignment.Left,
            FocusMode = Control.FocusModeEnum.None,
            CustomMinimumSize = new Vector2(0, n.Cleared ? 30 : 62),
            Modulate = ReferenceEquals(_foeView, n) ? new Color(1.0f, 0.86f, 0.80f) : Colors.White,
        };
        button.AddThemeColorOverride("font_color", n.Cleared ? DeadColor : UiKit.Ink);
        button.Pressed += () => { ShowFoe(n); Refresh(); };
        return button;
    }

    /// <summary>
    /// 敵部隊の板を盤の上に置く。<b>湧いた部隊も最初からいる部隊も同じ規則</b>。
    /// <paramref name="stackAtPortal"/> は敵の拠点で重なったときにずらす番号（0 ＝ ずらさない）。
    /// </summary>
    private void Place(Marker m, Map11State.Node n, int road, int stackAtPortal = 0)
    {
        int alive = n.Cleared ? 0 : n.Units?.Count(u => u.IsAlive) ?? n.Def.Enemy.Occupied().Count();
        // 第458期 §0-4: 大群（重なって動かない部隊）は札を 1 枚にまとめる（先頭の 1 部隊だけ出し、名前は「徴募兵 ×3」）。
        if (!n.Cleared && n.Def.Hold && HordeHead(n) is { } head && !ReferenceEquals(head, n))
        {
            m.Set("", EnemyColor, false);
            m.SetNote("", GoldColor, false);
            return;
        }
        if (!n.Cleared)
        {
            var portalFoes = St.Nodes.SelectMany(r => r).Concat(St.Spawns).Where(x => !x.Cleared && x.Pos == St.Graph.Portal).ToList();
            int portalRank = portalFoes.IndexOf(n);
            Vector3 at = n.Pos == St.Graph.Home ? BasePos + new Vector3(4.8f, 0, LaneSide(road) * 3.4f + 3.8f)
                       : n.Pos == St.Graph.Portal
                           ? PortalPos + new Vector3(3.2f, 0,
                                                     (portalRank - (portalFoes.Count - 1) / 2f) * 7.6f)
                       : PosOf(n.Pos) + SharedCellIndex(n, road) * new Vector3(3.6f, 0, 4.8f);
            // 第175期 §1-3: **前進した瞬間は1マス滑らせる**（瞬間移動させない）。
            if (_firstRefresh) m.MoveTo(at); else m.SlideTo(at);
        }
        m.Set(n.Cleared ? "" : $"{n.Def.Name}" + Nl + $"{alive} 体 ・ {NodeHpPercent(n):F0}%",
              EnemyColor, !n.Cleared);
        // 第175期 §1-3: **盤の上に「← あと n」**（拠点の向きの矢印つき）。
        // 第459期 §2: **動く敵すべてに「拠点まで あと n」**（いまの速さで拠点に着くまでの作戦ターン・`TurnsToHome`）。
        // 第458期までは先頭の敵だけに「次に動くまで」を出していた——K = 1 の盤では常に 1 で、着くまでを数えられなかった。
        if (HunterBoard && n.IsHero) m.SetNote("", GoldColor, false);   // 第480期: 狩る者は拠点へ歩かない（追う先は赤い点線と目の印）
        else if (!n.Cleared && n.IsHero && St.Stage.Hero.Chaser && St.HomeLost)
            m.SetNote(St.HeroChase() is { } chase ? $"◀ {St.Squads[chase.Squad].Label}を追う ・ あと {chase.Steps}" : "◀ 追う隊がいない",
                      UiKit.Hurt, St.HeroChase() is { Steps: <= 1 });   // 第459期 §1-4
        else if (!n.Cleared && St.Time.On && n.Pos == St.Graph.Home)
            m.SetNote(St.HomeLost ? "◀ 落ちた拠点に居座る" : "◀ 拠点に到達", UiKit.Hurt, true);
        else if (!n.Cleared && StuckBehind(n) is { } wall)
            m.SetNote($"{wall}の奥で待機", GoldColor, false);   // 第477期
        else if (!n.Cleared && St.TurnsToHome(n) is { } left)
            m.SetNote($"◀ 拠点まで あと {left}", left <= 1 ? UiKit.Hurt : GoldColor, left <= 1);
        else m.SetNote("", GoldColor, false);
    }

    /// <summary>
    /// 同じマスにいる敵部隊のうち、自分より手前に何部隊いるか（0 ＝ ずらさない）。第442期の 1-2 は中の道の 2 戦目の地点に
    /// 物見と先遣が重なって始まるので、後ろの板を斜めにずらして名前も読めるようにする。<b>位置を読むだけ</b>（判定は持たない）。
    /// </summary>
    /// <summary>大群のまとまりの先頭（同じマスの動かない部隊のうち手前の 1 つ）と、そのマスの部隊数（第458期・表示だけ）。</summary>
    internal static Map11State.Node? HordeHead(Map11State.Node n)
        => St.FoesOn(n.Def.Road).FirstOrDefault(x => x.Def.Hold && x.Pos == n.Pos);
    internal static int HordeCount(Map11State.Node n)
        => St.FoesOn(n.Def.Road).Count(x => x.Def.Hold && x.Pos == n.Pos);

    private int SharedCellIndex(Map11State.Node n, int road)
        => St.FoesOn(road).TakeWhile(x => !ReferenceEquals(x, n)).Count(x => x.Pos == n.Pos);

    /// <summary>
    /// 第440期 §3-2 —— <b>敵の経路の矢印</b>。次の前進で動く敵部隊から、入るマスへ短い矢印（敵の色・味方より太い）。
    /// どれが動くかは <see cref="Map11State.PlannedFoeSteps"/> が決める（<b>画面は判定を持たない</b>）。
    /// 矢印は板の上に浮かせ（高さ 1.6）、辺のほぼ全長に引く（隣のマスが近いので、短いと板に隠れる）。
    /// </summary>
    private void RefreshFoeArrows()
    {
        var steps = St.Finished ? new List<(Map11State.Node Node, int To)>() : St.PlannedFoeSteps();
        while (_foeArrows.Count < steps.Count) _foeArrows.Add(new Arrow(this, EnemyColor, 2.6f, y: 1.6f));
        for (int i = 0; i < _foeArrows.Count; i++)
        {
            if (i >= steps.Count) { _foeArrows[i].Hide(); continue; }
            var (n, to) = steps[i];
            Vector3 from = n.Pos == St.Graph.Portal ? PortalPos : PosOf(n.Pos);
            Vector3 goal = PosOf(to);
            _foeArrows[i].Set(from.Lerp(goal, 0.10f), from.Lerp(goal, 0.90f), from.Lerp(goal, 0.90f));
        }
    }

    /// <summary>
    /// 第441期 §3 —— <b>予備隊の行き先の経路を、拠点まで</b>赤い矢印でつなぐ（第440期の敵の矢印は次の 1 マスだけ）。
    /// 経路の辺ごとに 1 本（いまのマス → … → 経路の手前 → 拠点）。待機中・倒した・終わったら消す。
    /// </summary>
    private void RefreshReserveRoute()
    {
        var hops = new List<(Vector3 A, Vector3 B)>();
        if (!St.Finished && St.Reserve is { Cleared: false } r && r.Def.Road >= 0 && r.Pos != St.Graph.Home)
        {
            int at = r.Pos;
            for (int guard = 0; guard < 8 && at != St.Graph.Home; guard++)
            {
                int next = St.Graph.TowardHome(r.Def.Road, at);
                hops.Add((at == St.Graph.Portal ? PortalPos : PosOf(at), PosOf(next)));
                at = next;
            }
        }
        while (_reserveArrows.Count < hops.Count) _reserveArrows.Add(new Arrow(this, EnemyColor, 1.3f, y: 1.2f));
        RefreshChaserRoute();
        for (int i = 0; i < _reserveArrows.Count; i++)
        {
            if (i >= hops.Count) { _reserveArrows[i].Hide(); continue; }
            var (a, b) = hops[i];
            _reserveArrows[i].Set(a.Lerp(b, 0.12f), a.Lerp(b, 0.88f), a.Lerp(b, 0.88f));
        }
    }


    /// <summary>
    /// 第459期 §7 —— <b>追ってくる勇者の進む道</b>を太い矢印でつなぐ（拠点が落ちる前は拠点まで、落ちた後は追う隊まで・仮の見た目）。
    /// 道は `Map11State` の式（経路を拠点へ ／ `HeroChase` の最短路）をなぞるだけ。
    /// </summary>
    private void RefreshChaserRoute()
    {
        var hops = new List<(Vector3 A, Vector3 B)>();
        if (!St.Finished && St.Stage.Hero.Chaser && St.Hero is { Cleared: false } h)
        {
            List<int> path = new();
            if (!St.HomeLost && h.Pos != St.Graph.Home)
            {
                path.Add(h.Pos);
                for (int at = h.Pos, guard = 0; at != St.Graph.Home && guard < 12; guard++) { at = St.Graph.TowardHome(h.Def.Road, at); path.Add(at); }
            }
            else if (St.HeroChase() is { } chase)
            {
                Map11State.Squad s = St.Squads[chase.Squad];
                path = St.Graph.Path(h.Pos, h.Def.Road, s.Pos, s.Pos == St.Graph.Portal ? s.Via : -1);
            }
            for (int i = 0; i + 1 < path.Count; i++)
                hops.Add((path[i] == St.Graph.Portal ? PortalPos : PosOf(path[i]), path[i + 1] == St.Graph.Portal ? PortalPos : PosOf(path[i + 1])));
        }
        _chaseHops.Clear();
        _chaseHops.AddRange(hops);
    }

    /// <summary>
    /// 経路の上下の向き（第440期）。<b>北 −1 ・ 南 +1</b>（1-1 は第439期の <c>road == 0 ? -1 : +1</c> と同じ）、
    /// 経路が 3 本なら中は 0。拠点・敵の拠点に重なった板をずらす向きにだけ使う。
    /// </summary>
    private static float LaneSide(int road)
        => St.Stage.LaneCount <= 1 ? 0f : -1f + 2f * road / (St.Stage.LaneCount - 1);

    /// <summary>
    /// 第177期 §2 —— 敵の拠点（ワープポータル）の板。
    /// <b>湧くまでの残りと、味方のワープが使えるまでの残りは同じ1本のタイマー</b>
    /// （<see cref="Map11State.PortalCooldown"/>）なので、<b>敵側・味方側とも同じ表示</b>にする。
    /// </summary>
    private void RefreshPortal()
    {
        if (!St.Portal.On) return;
        bool mine = St.Captured;
        Color tint = mine ? PlayerColor : new Color(0.72f, 0.55f, 0.92f);
        int wait = St.PortalCooldown;
        string head = mine ? $"{Map11.PortalName}（制圧）" : Map11.PortalName;
        string body = mine
            ? (wait > 0 ? $"ワープまで あと {wait}" : "ワープできる")
            : St.Portal.SpawnEvery <= 0 && HunterBoard ? "敗走した残党"   // 第480期: 湧かない盤に「いつでも湧く」と出ていた
            : (wait > 0 ? $"湧くまで あと {wait}" : "いつでも湧く");
        // 第441期 §3: 待機中の予備隊は敵の拠点の札に 1 行（出発すると湧いた部隊と同じ板に移る）。
        if (St.ReserveWaiting) body += Nl + "予備隊 ・ 待機中";
        // 第451期 §0-1: 本陣の門が閉じている間は「門 ・ 中間拠点 あと n」。
        if (!mine && !St.GateOpen) body += Nl + $"門 ・ 中間拠点 あと {St.GateNeed}";
        // 第444期 §0-3: **勇者の予告**（刻の上限を盤ごとに持つ盤だけ）。上限で負け。
        if (St.HeroTurnsLeft is { } hero) body += Nl + $"勇者パーティー あと {hero} 作戦ターン";
        // 第476期（試遊の問い 3）: 3D では、次に湧く部隊がどの道を通って何刻で拠点に着くかを添える（表示だけ・`Map11State.NextSpawnRoad`）。
        if (Map3DMode.Active && !mine && St.Portal.SpawnEvery > 0 && !St.Fallen)
        {
            int lane = St.NextSpawnRoad;
            int steps = Math.Max(0, St.Graph.Path(St.Graph.Portal, lane, St.Graph.Home, -1).Count - 1);
            body += Nl + $"→ {St.LaneName(lane)}を通り {steps} 刻で拠点";
        }
        _portalMarker.Set(head + Nl + body, tint);
        // **湧く瞬間（＝残り 0）に脈打つ**／制圧したら止める。
        bool spawns = St.Portal.SpawnEvery > 0 || !HunterBoard;
        _portalMarker.SetNote(mine || !spawns ? "" : wait <= 1 ? "◀ 湧く" : "", UiKit.Hurt, true);
        _portalMarker.SetGlow(!mine && spawns && wait <= 1);
        foreach (MeshInstance3D d in _warpDashes) d.Visible = mine;
    }

    /// <summary>金の出入りのうち、浮かせ終えた件数（第447期・戦闘のシーンをまたいで覚える）。</summary>
    private static int _goldShown;
    private static Map11State? _goldOwner;

    /// <summary>
    /// 第447期 §0-2 —— 稼いだ瞬間に、その場所から「＋6」を浮かせて上の行（金 n）へ飛ばす。追記 B2 で金貨が弾けて集まる演出を重ねた。
    /// 金の出入り（`Map11State.GoldLog`）の新しい分だけを読む。場所の無い出入り（呼ぶ・売るなど）は飛ばさない。
    /// </summary>
    private void FloatNewGold()
    {
        if (!St.Stage.Gold.On) return;
        if (!ReferenceEquals(_goldOwner, St)) { _goldOwner = St; _goldShown = 0; }
        if (_goldShown > St.GoldLog.Count) _goldShown = 0;   // 新しい通し
        for (; _goldShown < St.GoldLog.Count; _goldShown++)
        {
            Map11State.GoldEvent e = St.GoldLog[_goldShown];
            if (e.Amount <= 0 || e.Cell < 0 || _camera is null || !IsInstanceValid(_headline)) continue;
            if (Map3DMode.Active) { FloatGold3D(e); continue; }
            Vector2 from = _camera.UnprojectPosition(PosOf(e.Cell) + new Vector3(0, 2.0f, 0));
            Rect2 head = _headline.GetGlobalRect();
            int goldStart = _headline.Text.IndexOf("金 ", StringComparison.Ordinal);
            Font font = _headline.GetThemeFont("font");
            int fontSize = _headline.GetThemeFontSize("font_size");
            float prefix = goldStart < 0 ? 0 : font.GetStringSize(_headline.Text[..goldStart], fontSize: fontSize).X;
            Vector2 to = head.Position + new Vector2(prefix + 24, 16);
            var coins = new MapGoldBurst();
            coins.Start(from, to, e.Amount);
            _uiRoot.AddChild(coins);
            Label label = UiKit.Text($"＋{e.Amount}", 26, GoldColor);
            label.MouseFilter = Control.MouseFilterEnum.Ignore;
            label.Position = from;
            label.ZIndex = 50;
            _uiRoot.AddChild(label);
            Tween tw = label.CreateTween();
            tw.TweenProperty(label, "position", from + new Vector2(0, -36), 0.45);
            tw.TweenProperty(label, "position", to, 0.65).SetTrans(Tween.TransitionType.Cubic).SetEase(Tween.EaseType.In);
            tw.Parallel().TweenProperty(label, "modulate:a", 0.0f, 0.65).SetDelay(0.2);
            tw.TweenCallback(Callable.From(label.QueueFree));
        }
    }

    /// <summary>第444期 §0-1: 中間拠点の印を持ち主の色にする（味方 ＝ 味方の色・敵 ＝ 敵の色）。</summary>
    private void RefreshOutposts()
    {
        foreach (var (cell, name) in _outpostMarks)
        {
            bool mine = St.HeldOutposts.Contains(cell);
            Color c = mine ? PlayerColor : EnemyColor;
            if (_outpostArt.TryGetValue(cell, out var art)) art.Texture = OutpostTexture(cell, mine);
            name.Modulate = c;
            // 第477期: 中間拠点ごとの見返りを持つ盤では「関所　金 ＋8」「見張り台　レリック」（金は金の札を掛けた値）。
            name.Text = PlaceName(cell) + (mine ? "（味方）"
                : St.RewardAt(cell) is { } rw ? "　" + (rw with { Gold = St.OutpostGoldAt(cell) }).Text
                : St.Stage.Gold.On && St.OutpostGold > 0 ? $"  ＋{St.OutpostGold}" : "");   // 第468期: 金の札を掛けた値
        }
    }

    /// <summary>
    /// 待ち構える敵（`Hold`）の奥で詰まって進めない敵なら、その敵のいる場所の名前（第477期・<b>表示だけ</b>）。脇を抜ける盤・詰まっていない敵は null。
    /// </summary>
    internal string? StuckBehind(Map11State.Node n)
    {
        if (St.Stage.SpawnsPassHolds || !n.FromPortal || n.IsHero || n.Cleared || n.Def.Road < 0 || n.Def.Road >= St.Stage.LaneCount) return null;
        int at = St.Graph.IndexOn(n.Def.Road, n.Pos);
        Map11State.Node? wall = St.FoesOn(n.Def.Road).Where(x => !x.Cleared && x.Def.Hold && St.Graph.IndexOn(n.Def.Road, x.Pos) < at)
            .OrderByDescending(x => St.Graph.IndexOn(n.Def.Road, x.Pos)).FirstOrDefault();
        return wall is null ? null : PlaceName(wall.Pos);
    }

    private void ShowToast(string text, Color color, float seconds)
    {
        _toast.Text = text;
        _toast.AddThemeColorOverride("font_color", color);
        _toastClock = seconds;
    }

    public override void _Process(double delta)
    {
        ProcessStory(delta);   // 第481期: 会話のあいだ、背景の視点を流す
        if (Map3DMode.Active) ProcessMap3D(delta);
        if (_layoutSize != UiViewSize) RefreshScreen();
        // 第175期 §1-3: 盤の札を滑らせる／脈打たせる。**判定は1つも通らない**（見た目だけ）。
        foreach (Marker m in _squadMarkers) m.Tick(delta);
        foreach (Marker m in _nodeMarkers) m.Tick(delta);
        foreach (Marker m in _cellMarkers) m.Tick(delta);
        foreach (Marker m in _spawnMarkers) m.Tick(delta);
        _portalMarker?.Tick(delta);
        // 画面の大きさが変わると札の位置がずれるので、毎フレーム引き直す（7 枚だけ）。
        if (!Map3DMode.Active)
            foreach (DestButton d in _destButtons)
                d.Node.Position = _camera.UnprojectPosition(d.World) + d.Offset;
        PositionMapPicks();
        // 第439期: 時計。**時計の門の最中は門が自分で回す**（フレームの分まで刻ませない）。
        if (!_clockSmoke) ClockStep(delta);
        ProcessGuide(delta);
        ProcessStaging(delta);
        UpdateRoutePreview();

        if (_toastClock <= 0) return;
        _toastClock -= (float)delta;
        if (_toastClock <= 0) _toast.Text = "";
    }
}
