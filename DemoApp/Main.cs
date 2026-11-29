using BattleCore;
using Godot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

public partial class Main : Control
{
    private readonly UnitDef?[] _formation = new UnitDef?[FormationRules.PlayableSlotCount];
    private readonly Dictionary<string, RosterCard> _rosterCards = new(StringComparer.Ordinal);
    private readonly Dictionary<int, Dictionary<string, int>> _statusByPawn = new();
    private readonly HashSet<int> _burningSnapshot = new();
    private readonly Dictionary<int, (int Marked, int Stunned, int Armor)> _statusEffectSnapshot = new();
    private readonly HashSet<int> _poisonedSnapshot = new();
    private readonly Dictionary<int, DemoOpening> _openingById = new();
    private readonly Dictionary<int, string> _statusCauseByDamageIndex = new();
    private readonly HashSet<int> _linkedStatusEventIndices = new();
    private MudoPresentation _mudo = new();

    /// <summary>
    /// 同時着弾（第124期 3-a）で<b>攻撃の側がまとめて描いた</b> <c>Damage</c> の添字。
    /// 本体のループがここへ来たら<b>もう一度描かない</b>。
    /// </summary>
    private readonly HashSet<int> _batchedDamageIndices = new();
    private readonly HashSet<int> _shownYokeIndices = new();

    // =====================================================================================
    // 第125期 段2 —— 手番の外を「手番の外」として見せる。**`BattleCore` を1行も触らない。**
    //
    // 情報は台本にもう全部載っている（Phase 0 Q0-3 / Q0-4 と段1 の `Intercept`）。
    // 足りなかったのは**いつ起きたか**で、いまの再生は `_result.Events` を1本の列として
    // 先頭から流すだけなので、**割り込みも肩代わりもターン頭の一括も「そういう順番で起きた1件」**
    // に潰れていた（Q0-8）。ここで拍（`Beat`）を1本の前処理で割り当て、
    // 再生の側は**その境目でだけ**絵を変える。
    // =====================================================================================

    /// <summary>再生の拍（第125期 段2）。<b>台本は1件も並べ替えない。</b></summary>
    private enum Beat
    {
        /// <summary>誰の手番でもない時間（`TurnStart` 〜 最初の手番の行動）。ターン頭の一括がここに落ちる。</summary>
        TurnOpen,
        /// <summary>手番の中。</summary>
        InTurn,
        /// <summary>手番の外（割り込み・肩代わり・介入）。</summary>
        OffTurn,
    }

    private readonly List<Beat> _beatByIndex = new();
    private readonly List<int> _ownerByIndex = new();

    /// <summary>中継された段（`Relayed`）の<b>本来の標的</b>。台本の前方走査で引く。</summary>
    private readonly Dictionary<int, int> _relayVictimByIndex = new();

    private Beat _shownBeat = Beat.TurnOpen;
    private int _shownOwner = -1;

    /// <summary>
    /// 溜めの予告を出したまま次の一撃を待っている駒（第125期 段3-b）。
    /// <c>Charge</c> は次の倍率・攻撃型・名前を全部持っているので、<b>台本だけで予告が書ける。</b>
    /// </summary>

    /// <summary>
    /// 全体に落ちた一撃（第125期 段3-a）。<c>Highlight</c> の側でまとめて描いた <c>Damage</c> の添字。
    /// <b>ゾトの破裂は `Attack` を1件も出さない</b>ので、同時着弾（3-a・第124期）の経路に乗らない。
    /// </summary>
    private readonly HashSet<int> _burstDamageIndices = new();

    private Texture2D _atlas = null!;
    private BattlefieldView _field = null!;
    private BattlefieldView3D _battleField = null!;
    private BattleMusic _battleMusic = null!;
    private PanelContainer _rosterPanel = null!;
    private PanelContainer _detailPanel = null!;
    private PanelContainer _battlePanel = null!;
    private VBoxContainer _rosterList = null!;
    private LineEdit _search = null!;
    private RichTextLabel _detail = null!;
    private RichTextLabel _battleLog = null!;
    private Label _count = null!;
    private Label _notice = null!;
    private Label _battleSummary = null!;
    private OptionButton _stagePicker = null!;
    private OptionButton _presetPicker = null!;
    private Label _presetState = null!;
    private SpinBox _seed = null!;
    private SpinBox _enemyHp = null!;
    private SpinBox _enemyAttack = null!;
    private HBoxContainer _enemyScaleSettings = null!;
    private EnemyScaleRule? _battleEnemyScale;
    private string _battleTitle = "";
    private int _battleStageIndex;

    // 区切りの1項目を飛ばして、検証の波だけ別のカタログを引く。
    private EnemyCatalog.TestStage? SelectedTestStage =>
        _stagePicker.Selected > EnemyCatalog.Stages.Count && _stagePicker.Selected < PlaytestStageBase - 1
            ? EnemyCatalog.TestStages[_stagePicker.Selected - EnemyCatalog.Stages.Count - 1]
            : null;
    // 第291期: 試遊の波（ボス規定形・精鋭）。検証の波の後ろに区切りをもう1つ置いて並べる。倍率は波ごとに固定。
    private static int PlaytestStageBase => EnemyCatalog.Stages.Count + 1 + EnemyCatalog.TestStages.Count + 1;
    private EnemyCatalog.PlaytestStage? SelectedPlaytestStage =>
        _stagePicker.Selected >= PlaytestStageBase
            ? DemoPlaytestWaves.All[_stagePicker.Selected - PlaytestStageBase]   // 第452期: 作戦マップの敵部隊を末尾に
            : null;
    private string SelectedStageName => SelectedPlaytestStage?.Name ?? SelectedTestStage?.Name
        ?? EnemyCatalog.Stages[_stagePicker.Selected].Name;
    private HBoxContainer _setupActions = null!;
    private HBoxContainer _battleActions = null!;
    private Button _deploy = null!;
    private Button _pause = null!;
    private Button _back = null!;
    private Button _replay = null!;
    private Button _battleLogToggle = null!;
    private Button _campaignSetup = null!;
    /// <summary>作戦マップのステージの選択（第440期 §3-2・1-1 ／ 1-2・既定 1-1）。</summary>
    private Button _stagePick = null!;

    /// <summary>
    /// 「作戦マップへ」の戻り先。入場時に1回だけ決める（第169期）。
    /// 既定は検証用マップ 1-1 で、既存の作戦マップから来たときだけそちらを指す。
    /// </summary>
    private string _returnScene = Map11Session.Scene;
    private Button _campaignBattle = null!;
    private Button _score = null!;
    private OptionButton _speedPicker = null!;
    private ScorePanel _scorePanel = null!;
    private PartyBar _partyBar = null!;

    /// <summary>
    /// 編成プリセット（第123期）。<b><c>Presets</c> を直に引くだけで写しを持たない</b>
    /// ——<c>GodotApp/Main.cs</c> の <c>Builds()</c> と同じ引き方（第97期 D6）。
    /// <b>表示名は行名そのもの</b>で、番号も帯名も前置しない
    /// （<c>docs/watch.md</c> の行名と完全一致させるため。第123期 §6 C5）。
    /// </summary>
    private static (string Name, Formation F)[]? _presetRows;

    private static (string Name, Formation F)[] PresetRows() =>
        _presetRows ??= Presets.Compare.Concat(Presets.Cross).Concat(Presets.Playtest).Concat(Presets.Versions).Concat(Presets.MapBoards).ToArray();   // 第452期: 作戦マップの敵と当てる台を末尾に   // 第291期: 試遊の行を末尾に・第327期: 版の台（「版・」）をさらに後ろに

    private int _presetIndex;
    private bool _presetDirty;

    private UnitDef? _inspected;
    private string? _armedUnitId;
    private BattleResult? _result;
    private List<DemoOpening> _battleOpening = new();
    /// <summary>第202期（表示専用）: いま再生している戦の味方の隊の陣形。味方の召喚の席札に使う。</summary>
    private FormationShape _playerShape = FormationShape.X;
    private int _eventIndex;
    private int _playToken;
    private bool _battleMode;
    private bool _playing;
    private bool _paused;
    private double _speed = SpeedOf(_keptSpeed);   // 第479期: 選んだ速さは次の戦闘へ持ち越す（`Main.MapResult.cs`）
    private bool _quitAfterPlayback;

    /// <summary>
    /// 第178期 自己検査 (e)。<b>再生側が「1手番の連撃」を何回の絵に割ったか</b>を数える。
    /// <b>表示専用で、再生にも盤面にも1ビットも影響しない</b>——`--demo-quit` の最後の1行に出すだけ。
    /// <para>数えるのは <c>Attack</c> の絵を実際に流した瞬間（＝<c>_battleField.Attack</c> の直後）で、
    /// <b>同じ駒が `TurnStart` を挟まずに連続で振った最大回数</b>を控える。
    /// 1発ずつ別の絵・別の音になっていれば、その回数がそのまま発数になる。</para>
    /// </summary>
    private int _attackPlays, _attackRun, _attackRunActor = -1, _attackRunMax;
    private int _poisonSpreadPlays, _poisonLeakPlays;
    private string _attackRunName = "";
    private readonly Dictionary<BattlePawn3D, int> _comboEnds = new();
    private bool _fastSmoke;
    private bool _campaignFlowSmoke;
    private bool _map11FlowSmoke;

    private sealed record PendingOpening(
        UnitState Unit,
        int Slot,
        int Hp,
        int MaxHp,
        int Attack,
        AttackPattern Pattern);

    /// <summary>
    /// 検証用マップ 1-1 の通し確認の札（第177期に1箇所へ寄せた）。
    /// <b>この一覧に無い札で通しを回すと、戦闘の再生が等速で止まる。</b>
    /// </summary>
    private static readonly string[] Map11Smokes =
    {
        "--map11-flow-smoke", "--map11-time-smoke",
        "--map11-portal-smoke", "--map11-draft-smoke", "--map11-run-smoke",
    };

    public override void _Ready()
    {
        // 第169期 自己検査 (c)。**画面を1つも作らずに `Map11State` だけを回す。**
        // 通常起動では 1 ビットも走らない。
        string[] bootArgs = OS.GetCmdlineUserArgs();
        Chapter1.ReadPlayRuleArg(bootArgs);   // 第474期: `--chapter1-rule=V474`（まだ既定にしていない版の 1 章を遊ぶ・無ければ何もしない）
        // 第481期 §5: 台本の門（`DemoApp/story/chapter1.txt` が全部読める・話者が引ける・1 行 46 字以内・1 場面 14 行以内・`?` の 3 つがそろっている）。画面なし。
        if (bootArgs.Contains("--story-smoke", StringComparer.Ordinal))
        {
            bool okStory = false;
            try
            {
                string storyPath = "res://" + StoryScript.File;
                if (!Godot.FileAccess.FileExists(storyPath)) GD.Print($"STORY_CHECK × 台本が無い（{storyPath}）");
                else
                {
                    string storyText = Godot.FileAccess.GetFileAsString(storyPath);
                    okStory = StoryScript.Check(storyText, GD.Print);
                    var storyScenes = StoryScript.Parse(storyText, new List<string>());
                    foreach (StoryScript.Scene scene in storyScenes)
                        GD.Print($"STORY_CHECK 　場面 {scene.No}「{scene.Title}」（{scene.When}）ふつうに読んで {StoryScene.ReadSeconds(scene.For(StoryScript.Context.Plain(storyScenes))):F0} 秒の見積もり（全員が生きている・生還率 100% のとき）");
                }
            }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okStory = false; }
            GD.Print($"STORY_SMOKE_COMPLETE ok={okStory}");
            GetTree().Quit(okStory ? 0 : 1);
            return;
        }
        // 第481期 §4-3: 遊ぶ起動（門・器具・遊ぶ口でない起動）は、ステージの札の既定を「1 章」に（起動 1 回につき 1 度・札を替えた後は触らない）。
        if (!StoryScript.Automated(bootArgs)) Map11Session.DefaultToChapter();
        // 第466期 §1: 遊ぶ起動（引数なし）だけ、1 章の遊びの写しを design/plays に書く（門・器具・絵の口では書かない）。
        if (bootArgs.Length == 0 && !PlayLog.Enabled) PlayLog.Enable(PlayLog.DefaultRoot(ProjectSettings.GlobalizePath("res://")));
        // 第466期 §3 ／ §5: 敵の重さの表（`--foe-weight`）と、試遊を減らす道具の門（`--tuning-tools-smoke`・`-quick` は §(d) の表を 1-2 だけ）。画面なし。
        if (bootArgs.Contains("--foe-weight", StringComparer.Ordinal) || bootArgs.Contains("--tuning-tools-smoke", StringComparer.Ordinal) || bootArgs.Contains("--tuning-tools-quick", StringComparer.Ordinal))
        {
            bool okT;
            string demoDir = ProjectSettings.GlobalizePath("res://");
            try
            {
                okT = bootArgs.Contains("--foe-weight", StringComparer.Ordinal)
                    ? FoeWeight.Main(GD.Print, bootArgs, demoDir)
                    : TuningToolsSmoke.Run(GD.Print, demoDir, quick: bootArgs.Contains("--tuning-tools-quick", StringComparer.Ordinal));
            }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okT = false; }
            GD.Print($"{(bootArgs.Contains("--foe-weight", StringComparer.Ordinal) ? "FOE_WEIGHT" : "TUNING_TOOLS_SMOKE")}_COMPLETE ok={okT}");
            GetTree().Quit(okT ? 0 : 1);
            return;
        }
        // 第484期 追記 1: 1 章で使う駒の文の書き出し（`--unit-text-export[=<書き出し先>]`・既定は design/phase484/unit_text_35.md）。画面なし。
        if (bootArgs.FirstOrDefault(a => a == "--unit-text-export" || a.StartsWith("--unit-text-export=", StringComparison.Ordinal)) is { } exportArg)
        {
            bool okU = false;
            try
            {
                string outPath = exportArg.Contains('=') ? exportArg[(exportArg.IndexOf('=') + 1)..] : System.IO.Path.Combine(ProjectSettings.GlobalizePath("res://"), "..", "design", "phase484", "unit_text_35.md");
                string md = Map11UnitLines.Export();
                System.IO.File.WriteAllText(outPath, md, new System.Text.UTF8Encoding(false));
                int count = Map11UnitLines.ChapterUnits().Count;
                GD.Print($"UNIT_TEXT_EXPORT {count} 体 → {System.IO.Path.GetFullPath(outPath)}");
                okU = count > 0;
            }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); }
            GD.Print($"UNIT_TEXT_EXPORT_COMPLETE ok={okU}");
            GetTree().Quit(okU ? 0 : 1);
            return;
        }
        // 第472期 §1: 弱い 4 軸の診断（`--axis-diag`・design/weights/axis_diag.md を書く・`--axis-diag-quick` は seed 2 ・軸 2 つ）。画面なし。
        if (bootArgs.Contains("--axis-diag", StringComparer.Ordinal) || bootArgs.Contains("--axis-diag-quick", StringComparer.Ordinal))
        {
            bool okX;
            try { okX = AxisDiag.Main(GD.Print, bootArgs, ProjectSettings.GlobalizePath("res://")); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okX = false; }
            GD.Print($"AXIS_DIAG_COMPLETE ok={okX}");
            GetTree().Quit(okX ? 0 : 1);
            return;
        }
        // 第473期 §1-1 ／ §2: ネルの漏れの測り（`--nel-leak`・design/weights/nel_leak.md を書く・`--nel-leak-quick` は seed 2 ・☆1 ・代表の隊だけ）。画面なし。
        if (bootArgs.Contains("--nel-leak", StringComparer.Ordinal) || bootArgs.Contains("--nel-leak-quick", StringComparer.Ordinal))
        {
            bool okN;
            try { okN = AxisDiag.NelMain(GD.Print, bootArgs, ProjectSettings.GlobalizePath("res://")); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okN = false; }
            GD.Print($"NEL_LEAK_COMPLETE ok={okN}");
            GetTree().Quit(okN ? 0 : 1);
            return;
        }
        // 第471期 §2: 33 体の棚卸しの表（`--roster33-audit`・design/ROSTER33_AUDIT.md を書く・`--no-bots` ／ `--no-weights` で省く）。画面なし。
        if (bootArgs.Contains("--roster33-audit", StringComparer.Ordinal))
        {
            bool okA;
            try { okA = Roster33Audit.Main(GD.Print, bootArgs, ProjectSettings.GlobalizePath("res://")); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okA = false; }
            GD.Print($"ROSTER33_AUDIT_COMPLETE ok={okA}");
            GetTree().Quit(okA ? 0 : 1);
            return;
        }
        // 第475期 §4: 加入の表の直しの門（1-1 で呼べるのは 5 体・ハギは 1-3 から・ウツ ／ ワタは 1-2 から・体験版は 35 体・第461〜474期と単発は今のまま）。画面なし。
        // ハギ抜きの 1-1 の通し（北だけ ／ 南だけ ／ 2 隊に分ける × 100 seed・報告だけ）つき。`--chapter1-roster35-quick` は通しと棚卸しの表を省く。
        if (bootArgs.Contains("--chapter1-roster35-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-roster35-quick", StringComparer.Ordinal))
        {
            bool okR;
            try { okR = Chapter1Roster35Smoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), full: !bootArgs.Contains("--chapter1-roster35-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okR = false; }
            GD.Print($"CHAPTER1_ROSTER35_SMOKE_COMPLETE ok={okR}");
            GetTree().Quit(okR ? 0 : 1);
            return;
        }
        // 第467期 §5: 軸への投資の門（札 3 枚・持ち越して重なる・候補の寄せ 25% ／ 50% ／ 上限 60%・味方の雷で倒れた記録・単発と第460〜465期は今のまま）。画面なし。`--chapter1-invest-quick` は §7 の器具の通しを省く。
        if (bootArgs.Contains("--chapter1-invest-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-invest-quick", StringComparer.Ordinal))
        {
            bool okI;
            try { okI = Chapter1InvestSmoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), bots: !bootArgs.Contains("--chapter1-invest-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okI = false; }
            GD.Print($"CHAPTER1_INVEST_SMOKE_COMPLETE ok={okI}");
            GetTree().Quit(okI ? 0 : 1);
            return;
        }
        // 第468期 §4: 盤の札・金の札の門（札 3 枚の組・2 度出ない・開戦時の席の数値・金の出入り・単発と第460〜467期は今のまま・道具の直し）。画面なし。`--chapter1-doctrine-quick` は §3 の器具の通しを省く。
        if (bootArgs.Contains("--chapter1-doctrine-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-doctrine-quick", StringComparer.Ordinal))
        {
            bool okD;
            try { okD = Chapter1DoctrineSmoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), bots: !bootArgs.Contains("--chapter1-doctrine-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okD = false; }
            GD.Print($"CHAPTER1_DOCTRINE_SMOKE_COMPLETE ok={okD}");
            GetTree().Quit(okD ? 0 : 1);
            return;
        }
        // 第469期 §4: 体験版の加入の表の門（始めの 6 枚・呼ぶ候補は表の駒だけ・2 体 ／ 0 体・軸の札・第468期のまま・単発と第460〜468期は今のまま）。画面なし。`--chapter1-roster-quick` は §6 の器具の通しを省く。
        if (bootArgs.Contains("--chapter1-roster-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-roster-quick", StringComparer.Ordinal))
        {
            bool okR;
            try { okR = Chapter1RosterSmoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), bots: !bootArgs.Contains("--chapter1-roster-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okR = false; }
            GD.Print($"CHAPTER1_ROSTER_SMOKE_COMPLETE ok={okR}");
            GetTree().Quit(okR ? 0 : 1);
            return;
        }
        // 第470期 §4: 1 章の手直しの門（投資の札は 1-2 から・取った軸は出さない・1-1 の先頭・頭の札の文と顔の段・第460〜469期は今のまま）。画面なし。
        // §3 の器具の通しと §2 の調べ（報告だけ）つき。`--chapter1-polish-quick` は器具の通しと §2 を省く。
        if (bootArgs.Contains("--chapter1-polish-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-polish-quick", StringComparer.Ordinal))
        {
            bool okP;
            try { okP = Chapter1PolishSmoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), bots: !bootArgs.Contains("--chapter1-polish-quick", StringComparer.Ordinal), iso: bootArgs.Contains("--chapter1-polish-iso", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okP = false; }
            GD.Print($"CHAPTER1_POLISH_SMOKE_COMPLETE ok={okP}");
            GetTree().Quit(okP ? 0 : 1);
            return;
        }
        // 第471期 §4: 1-1 を教習の重さにする門（始めの 6 枚・1-1 の奥と湧き・単発と第461〜470期は今のまま・棚卸しの表）。画面なし。`--chapter1-stage11-quick` は棚卸しの表を省く。
        if (bootArgs.Contains("--chapter1-stage11-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-stage11-quick", StringComparer.Ordinal))
        {
            bool okS;
            try { okS = Chapter1Stage11Smoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), audit: !bootArgs.Contains("--chapter1-stage11-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okS = false; }
            GD.Print($"CHAPTER1_STAGE11_SMOKE_COMPLETE ok={okS}");
            GetTree().Quit(okS ? 0 : 1);
            return;
        }
        // 第480期 §5: 1-3「狩る者」の門（盤・門が開いた刻に勇者・目標の差し替え・2 歩で追う・勝ち A ／ B ／ 負け・V461〜V479 と単発は今のまま）。画面なし。
        // §4 の測り（前半・勇者の重さ・撤退の方針 a〜d × 100 seed・線）つき。`--chapter1-hunter-quick` は測りを省く。
        if (bootArgs.Contains("--chapter1-hunter-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-hunter-quick", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-hunter-sweep", StringComparer.Ordinal))
        {
            bool okH;
            try { okH = Chapter1HunterSmoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), bots: !bootArgs.Contains("--chapter1-hunter-quick", StringComparer.Ordinal), sweep: bootArgs.Contains("--chapter1-hunter-sweep", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okH = false; }
            GD.Print($"CHAPTER1_HUNTER_SMOKE_COMPLETE ok={okH}");
            GetTree().Quit(okH ? 0 : 1);
            return;
        }
        // 第479期 §7: 本陣を重くする版の門（V479 の本陣の中身と重さ・引いた隊は待つ・V461〜V478 と単発は今のまま）。画面なし。
        // §6 の測り（守将 ／ 本陣の守りの候補 × 写しの隊と通し × 100 seed・線）つき。`--chapter1-keep-quick` は測りを省く。
        if (bootArgs.Contains("--chapter1-keep-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-keep-quick", StringComparer.Ordinal))
        {
            bool okK;
            try { okK = Chapter1KeepSmoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), bots: !bootArgs.Contains("--chapter1-keep-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okK = false; }
            GD.Print($"CHAPTER1_KEEP_SMOKE_COMPLETE ok={okK}");
            GetTree().Quit(okK ? 0 : 1);
            return;
        }
        // 第478期 §5: 1-2 から勇者を外す門（門が開いても勇者が出ない・本陣は 守り → 砦の守将・守将を抜いた刻に制圧・1-3 と単発と V461〜V477 は今のまま）。画面なし。
        // §3 の測り（守将の重さ・通し × 100 seed・線・候補と期限を振った表）つき。`--chapter1-nohero-quick` は測りを省く。
        if (bootArgs.Contains("--chapter1-nohero-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-nohero-quick", StringComparer.Ordinal))
        {
            bool okN;
            try { okN = Chapter1NoheroSmoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), bots: !bootArgs.Contains("--chapter1-nohero-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okN = false; }
            GD.Print($"CHAPTER1_NOHERO_SMOKE_COMPLETE ok={okN}");
            GetTree().Quit(okN ? 0 : 1);
            return;
        }
        // 第477期 §5: 1-2 の盤の作り直しの門（道の長さ 4 ／ 3 ／ 6・中間拠点ごとの見返り・どの 2 つでも門が開く・予備隊と湧きの道・ほかは今のまま）。画面なし。
        // §3 の測り（重さ・通し 方針 4 つ × 留守番 × 100 seed・線・振った表）つき。`--chapter1-stage12-quick` は測りを省く。
        if (bootArgs.Contains("--chapter1-stage12-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-stage12-quick", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-stage12-sweep", StringComparer.Ordinal))
        {
            bool okW;
            try { okW = Chapter1Stage12Smoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), bots: !bootArgs.Contains("--chapter1-stage12-quick", StringComparer.Ordinal), sweepOnly: bootArgs.Contains("--chapter1-stage12-sweep", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okW = false; }
            GD.Print($"CHAPTER1_STAGE12_SMOKE_COMPLETE ok={okW}");
            GetTree().Quit(okW ? 0 : 1);
            return;
        }
        // 第476期 §5: 1-1 に「道を選ぶ理由」の門（賞金 ＋4 ／ ＋14 ／ ＋4・始めの 4 部隊は動かない・湧きは 6 刻目から歩く・本陣の守り・峠の関の名前と頭の札の 3 行・ほかは今のまま）。画面なし。
        // §3 の測り（`--foe-weight` の式の重さ・通し 北だけ ／ 南だけ ／ 2 隊に分ける × 100 seed・線）つき。`--chapter1-reason-quick` は測りを省く。
        if (bootArgs.Contains("--chapter1-reason-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-reason-quick", StringComparer.Ordinal))
        {
            bool okZ;
            try { okZ = Chapter1ReasonSmoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), bots: !bootArgs.Contains("--chapter1-reason-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okZ = false; }
            GD.Print($"CHAPTER1_REASON_SMOKE_COMPLETE ok={okZ}");
            GetTree().Quit(okZ ? 0 : 1);
            return;
        }
        // 第474期 §4: 1-1 の盤を非対称にする門（北 2 マス・南 4 マス・湧きは北が先・行き先までの作戦ターン・単発と第461〜471期は今のまま）。画面なし。
        // §1 の重さの調べ（峠の関の候補）と通し（北だけ ／ 南だけ ／ 2 隊に分ける）つき（報告だけ）。`--chapter1-asym-quick` は報告だけの 2 つを省く。
        if (bootArgs.Contains("--chapter1-asym-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-asym-quick", StringComparer.Ordinal))
        {
            bool okY;
            try { okY = Chapter1AsymSmoke.Run(GD.Print, ProjectSettings.GlobalizePath("res://"), bots: !bootArgs.Contains("--chapter1-asym-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okY = false; }
            GD.Print($"CHAPTER1_ASYM_SMOKE_COMPLETE ok={okY}");
            GetTree().Quit(okY ? 0 : 1);
            return;
        }
        if (bootArgs.Contains("--map11-phase0", StringComparer.Ordinal))
        {
            bool p0 = Map11Verify.Phase0(GD.Print);
            GD.Print($"MAP11_PHASE0_COMPLETE ok={p0}");
            GetTree().Quit(p0 ? 0 : 1);
            return;
        }
        // 第171期 Phase 0。**ソースの中身はここで読んで渡す**——`Map11Phase171` に
        // Godot の型を入れないため（`Map11` / `Map11Verify` と同じ扱い）。
        if (bootArgs.Contains("--map11-phase171", StringComparer.Ordinal))
        {
            string root = ProjectSettings.GlobalizePath("res://") + "../BattleCore/";
            string Read(string name)
            {
                try { return System.IO.File.ReadAllText(root + name); }
                catch (Exception ex) { GD.Print($"（{name} を読めなかった: {ex.Message}）"); return ""; }
            }
            bool p171 = Map11Phase171.Run(GD.Print, Read("Traits.cs"), Read("BattleEngine.cs"));
            GD.Print($"MAP11_PHASE171_COMPLETE ok={p171}");
            GetTree().Quit(p171 ? 0 : 1);
            return;
        }
        // 第172期 Phase 0。**ソースの中身はここで読んで渡す**（`Map11Phase172` に Godot の型を入れない）。
        if (bootArgs.Contains("--map11-phase172", StringComparer.Ordinal))
        {
            string core = ProjectSettings.GlobalizePath("res://") + "../BattleCore/";
            string demo = ProjectSettings.GlobalizePath("res://");
            string Read172(string path)
            {
                try { return System.IO.File.ReadAllText(path); }
                catch (Exception ex) { GD.Print($"（{path} を読めなかった: {ex.Message}）"); return ""; }
            }
            bool p172 = Map11Phase172.Run(GD.Print, Read172(core + "Traits.cs"),
                                          Read172(core + "Models.cs"),
                                          Read172(demo + "BattlefieldView.cs"));
            GD.Print($"MAP11_PHASE172_COMPLETE ok={p172}");
            GetTree().Quit(p172 ? 0 : 1);
            return;
        }
        // 第173期 Phase 0。**ソースの中身はここで読んで渡す**（`Map11Phase173` に Godot の型を入れない）。
        if (bootArgs.Contains("--map11-phase173", StringComparer.Ordinal))
        {
            string core173 = ProjectSettings.GlobalizePath("res://") + "../BattleCore/";
            string traits173 = "";
            try { traits173 = System.IO.File.ReadAllText(core173 + "Traits.cs"); }
            catch (Exception ex) { GD.Print($"（Traits.cs を読めなかった: {ex.Message}）"); }
            bool p173 = Map11Phase173.Run(GD.Print, traits173);
            GD.Print($"MAP11_PHASE173_COMPLETE ok={p173}");
            GetTree().Quit(p173 ? 0 : 1);
            return;
        }
        // 第171期 部C —— 演出の穴の棚卸し（**調べて表にするだけ**）。
        if (bootArgs.Contains("--map11-artgap", StringComparer.Ordinal))
        {
            string main = "";
            try { main = System.IO.File.ReadAllText(ProjectSettings.GlobalizePath("res://") + "Main.cs"); }
            catch (Exception ex) { GD.Print($"（Main.cs を読めなかった: {ex.Message}）"); }
            bool gap = Map11ArtGap.Run(GD.Print, main);
            GD.Print($"MAP11_ARTGAP_COMPLETE ok={gap}");
            GetTree().Quit(gap ? 0 : 1);
            return;
        }
        // 第174期 段B1。**画面を1つも作らずに `Map11State` を時間ありで回す。**
        // **完全一致か `=` 付きだけ**を受ける（`--map11-time-smoke` は別物・R231）。
        string? timeArg = bootArgs.FirstOrDefault(a => a == "--map11-time"
            || a.StartsWith("--map11-time=", StringComparison.Ordinal));
        if (timeArg is not null)
        {
            // 書式は `--map11-time[=<seed 本数>[,<起点>]]`（起点は帯B の追試に使う）。
            string[] parts = (timeArg.Length > "--map11-time=".Length
                ? timeArg["--map11-time=".Length..] : "").Split(',');
            int tn = int.TryParse(parts[0], out int tw) && tw > 0 ? tw : Map11Time.DefaultSeeds;
            int t0 = parts.Length > 1 && int.TryParse(parts[1], out int ts) && ts >= 0 ? ts : 0;
            bool tok = Map11Time.Report(tn, GD.Print, t0);
            GD.Print($"MAP11_TIME_COMPLETE seeds={tn} seed0={t0} ok={tok}");
            GetTree().Quit(tok ? 0 : 1);
            return;
        }
        // 第176期 Phase 0 / 段1。**画面を1つも作らずに `Map11State` を敵の拠点ありで回す。**
        if (bootArgs.Contains("--map11-phase176", StringComparer.Ordinal))
        {
            bool p176 = Map11Portal.Phase0(200, GD.Print);
            GD.Print($"MAP11_PHASE176_COMPLETE ok={p176}");
            GetTree().Quit(p176 ? 0 : 1);
            return;
        }
        if (bootArgs.Contains("--map11-portal-scan", StringComparer.Ordinal))
        {
            bool sc = Map11Portal.Scan(Map11Portal.DefaultSeeds, GD.Print);
            GD.Print($"MAP11_PORTAL_SCAN_COMPLETE ok={sc}");
            GetTree().Quit(sc ? 0 : 1);
            return;
        }
        // 第177期 自己検査 (c) —— 通る seed を頭なしで探す（**`--map11-portal` より先に見る**
        // ——`--map11-portal-seed` は `StartsWith("--map11-portal=")` には当たらないが、
        // 札を増やすたびに前後関係を確かめること・R231）。
        string? smokeSeedArg = bootArgs.FirstOrDefault(a => a == "--map11-portal-seed"
            || a.StartsWith("--map11-portal-seed=", StringComparison.Ordinal));
        if (smokeSeedArg is not null)
        {
            int sn = smokeSeedArg.Length > "--map11-portal-seed=".Length
                && int.TryParse(smokeSeedArg["--map11-portal-seed=".Length..], out int sw) && sw > 0 ? sw : 64;
            bool sok = Map11Smoke.Probe(sn, GD.Print);
            GD.Print($"MAP11_PORTAL_SEED_COMPLETE seeds={sn} ok={sok}");
            GetTree().Quit(sok ? 0 : 1);
            return;
        }
        // **完全一致か `=` 付きだけ**を受ける（R231 の再発防止）。
        string? portalArg = bootArgs.FirstOrDefault(a => a == "--map11-portal"
            || a.StartsWith("--map11-portal=", StringComparison.Ordinal));
        if (portalArg is not null)
        {
            string[] pp = (portalArg.Length > "--map11-portal=".Length
                ? portalArg["--map11-portal=".Length..] : "").Split(',');
            int pn = int.TryParse(pp[0], out int pw) && pw > 0 ? pw : Map11Portal.DefaultSeeds;
            int p0s = pp.Length > 1 && int.TryParse(pp[1], out int ps) && ps >= 0 ? ps : 0;
            bool pok = Map11Portal.Report(pn, GD.Print, p0s);
            GD.Print($"MAP11_PORTAL_COMPLETE seeds={pn} seed0={p0s} ok={pok}");
            GetTree().Quit(pok ? 0 : 1);
            return;
        }
        // 第438期 §5-2: 盤（マスのグラフ）の門。**画面を1つも作らない**（`MapGraphSmoke` に Godot の型は無い）。
        if (bootArgs.Contains("--map11-graph-smoke", StringComparer.Ordinal))
        {
            bool gok = MapGraphSmoke.Run(GD.Print);
            GD.Print($"MAP11_GRAPH_SMOKE_COMPLETE ok={gok}");
            GetTree().Quit(gok ? 0 : 1);
            return;
        }
        // 第440期 §5-2: 1-2 の門。**画面を1つも作らない**（`Map12Smoke` に Godot の型は無い）。
        if (bootArgs.Contains("--map12-smoke", StringComparer.Ordinal))
        {
            bool mok = Map12Smoke.Run(GD.Print);
            GD.Print($"MAP12_SMOKE_COMPLETE ok={mok}");
            GetTree().Quit(mok ? 0 : 1);
            return;
        }
        // 第458期 §1-2: 1-3 の門（盤・横の辺・帯 B の残り 2 体・大群の連戦・本陣の守り（重）・期限 18）。画面なし。
        if (bootArgs.Contains("--map13-smoke", StringComparer.Ordinal))
        {
            bool ok13 = Map13Smoke.Run(GD.Print);
            GD.Print($"MAP13_SMOKE_COMPLETE ok={ok13}");
            GetTree().Quit(ok13 ? 0 : 1);
            return;
        }
        // 第459期 §4: 1-3 の追ってくる勇者の門（現れる・拠点へ・迎撃・拠点が落ちる・追う・勝ち・表示の作戦ターン）。画面なし。
        if (bootArgs.Contains("--map13-hero-smoke", StringComparer.Ordinal) || bootArgs.Contains("--map13-hero-quick", StringComparer.Ordinal))
        {
            bool okH;
            // 例外で止まると Godot が終わらずに残る——門の中の例外は落ちたとして書いて抜ける。
            try { okH = Map13HeroSmoke.Run(GD.Print, bots: !bootArgs.Contains("--map13-hero-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okH = false; }
            GD.Print($"MAP13_HERO_SMOKE_COMPLETE ok={okH}");
            GetTree().Quit(okH ? 0 : 1);
            return;
        }
        // 第460期 §2: 1 章の門（札の回り方・連なり・やり直し・1 章の結果・横の辺の穴）。画面なし。`--chapter1-quick` は器具の表を省く。
        if (bootArgs.Contains("--chapter1-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-quick", StringComparer.Ordinal))
        {
            bool okC;
            try { okC = Chapter1Smoke.Run(GD.Print, bots: !bootArgs.Contains("--chapter1-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okC = false; }
            GD.Print($"CHAPTER1_SMOKE_COMPLETE ok={okC}");
            GetTree().Quit(okC ? 0 : 1);
            return;
        }
        // 第465期 §3: 1 章の勇者の回復を外す門（1-2 ・ 1-3 の勇者は回復の札なし・HP は持ち越して戦闘の中で増えない・1-3 ×1.6・単発は今のまま）。画面なし。`--chapter1-nomend-quick` は §5 の器具の通しを省く。
        if (bootArgs.Contains("--chapter1-nomend-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-nomend-quick", StringComparer.Ordinal))
        {
            bool okN;
            try { okN = Chapter1NomendSmoke.Run(GD.Print, bots: !bootArgs.Contains("--chapter1-nomend-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okN = false; }
            GD.Print($"CHAPTER1_NOMEND_SMOKE_COMPLETE ok={okN}");
            GetTree().Quit(okN ? 0 : 1);
            return;
        }
        // 第464期 §3: ☆を金で直に重ねる門（強化 4 金・候補に持っている駒は出ない・1-2 ×0.9 ／ 1-3 ×1.3・1-1 の配りの軸の保証・単発は今のまま）。画面なし。`--chapter1-star2-quick` は §5 の器具の通しを省く。
        if (bootArgs.Contains("--chapter1-star2-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-star2-quick", StringComparer.Ordinal))
        {
            bool okS;
            try { okS = Chapter1Star2Smoke.Run(GD.Print, bots: !bootArgs.Contains("--chapter1-star2-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okS = false; }
            GD.Print($"CHAPTER1_STAR2_SMOKE_COMPLETE ok={okS}");
            GetTree().Quit(okS ? 0 : 1);
            return;
        }
        // 第463期 §3: ☆の重ねの門（☆1 から重ねて☆3・持ち越し・売値・ハギの線の上限・1-1 ×0.6・単発は今のまま）。画面なし。`--chapter1-star-quick` は §5 の器具の通しを省く。
        if (bootArgs.Contains("--chapter1-star-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-star-quick", StringComparer.Ordinal))
        {
            bool okR;
            try { okR = Chapter1StarSmoke.Run(GD.Print, bots: !bootArgs.Contains("--chapter1-star-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okR = false; }
            GD.Print($"CHAPTER1_STAR_SMOKE_COMPLETE ok={okR}");
            GetTree().Quit(okR ? 0 : 1);
            return;
        }
        // 第462期 §4: 1 章の敵の倍率の門（1-2 ×1.3 ／ 1-3 ×1.6・勇者の固定回復も・単発は今のまま）。画面なし。`--chapter1-scale-quick` は §6 の器具の表を省く。
        if (bootArgs.Contains("--chapter1-scale-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-scale-quick", StringComparer.Ordinal))
        {
            bool okS;
            try { okS = Chapter1ScaleSmoke.Run(GD.Print, bots: !bootArgs.Contains("--chapter1-scale-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okS = false; }
            GD.Print($"CHAPTER1_SCALE_SMOKE_COMPLETE ok={okS}");
            GetTree().Quit(okS ? 0 : 1);
            return;
        }
        // 第461期 §3: 1 章の持ち越しの門（1-1 は小さく始める・持ち越し・やり直しの写し・結果の「育った」列）。画面なし。`--chapter1-carry-quick` は器具の表を省く。
        if (bootArgs.Contains("--chapter1-carry-smoke", StringComparer.Ordinal) || bootArgs.Contains("--chapter1-carry-quick", StringComparer.Ordinal))
        {
            bool okK;
            try { okK = Chapter1CarrySmoke.Run(GD.Print, bots: !bootArgs.Contains("--chapter1-carry-quick", StringComparer.Ordinal)); }
            catch (System.Exception ex) { GD.PrintErr(ex.ToString()); okK = false; }
            GD.Print($"CHAPTER1_CARRY_SMOKE_COMPLETE ok={okK}");
            GetTree().Quit(okK ? 0 : 1);
            return;
        }
        // 第441期 §5-3: 1-2 に「盤の上で変わるもの」（途中到着・予備隊・湧き S=2）を足した門。画面なし。
        if (bootArgs.Contains("--map12-change-smoke", StringComparer.Ordinal))
        {
            bool cok = Map12ChangeSmoke.Run(GD.Print);
            GD.Print($"MAP12_CHANGE_SMOKE_COMPLETE ok={cok}");
            GetTree().Quit(cok ? 0 : 1);
            return;
        }
        string? verifyArg = bootArgs.FirstOrDefault(a => a.StartsWith("--map11-verify", StringComparison.Ordinal));
        if (verifyArg is not null)
        {
            int n = verifyArg.Length > "--map11-verify=".Length
                && int.TryParse(verifyArg["--map11-verify=".Length..], out int want) && want > 0
                ? want : Map11Verify.DefaultSeeds;
            bool ok = Map11Verify.Report(n, GD.Print);
            GD.Print($"MAP11_VERIFY_COMPLETE seeds={n} ok={ok}");
            GetTree().Quit(ok ? 0 : 1);
            return;
        }

        Theme = new Theme
        {
            DefaultFont = new SystemFont
            {
                FontNames = new[] { "Yu Gothic UI", "Meiryo", "Noto Sans CJK JP", "Segoe UI" },
                AllowSystemFallback = true,
            },
            DefaultFontSize = 14,
        };

        _atlas = UiKit.LoadTexture("res://assets/outcast_atlas.png");
        BuildUi();
        if (ViewerMode) return;
        BuildRoster();

        _field.SetupSlotClicked = OnSetupSlotClicked;
        _field.SetupSlotRemoveRequested = RemoveSlot;
        _field.SetupUnitDropped = DropUnit;

        string[] userArgs = OS.GetCmdlineUserArgs();
        if (CampaignSession.HasPendingEncounter)
            _stagePicker.Selected = CampaignSession.PendingStageIndex;
        string? stageArg = userArgs.FirstOrDefault(arg => arg.StartsWith("--demo-stage=", StringComparison.Ordinal));
        if (stageArg is not null
            && int.TryParse(stageArg["--demo-stage=".Length..], out int requestedStage)
            && requestedStage >= 0
            && requestedStage < EnemyCatalog.Stages.Count)
            _stagePicker.Selected = requestedStage;

        string? testStageArg = userArgs.FirstOrDefault(arg => arg.StartsWith("--demo-test-stage=", StringComparison.Ordinal));
        if (testStageArg is not null
            && int.TryParse(testStageArg["--demo-test-stage=".Length..], out int requestedTestStage)
            && requestedTestStage >= 0
            && requestedTestStage < EnemyCatalog.TestStages.Count
            && !CampaignSession.HasPendingEncounter && !CampaignSession.HasCarriedBattle)
            _stagePicker.Selected = EnemyCatalog.Stages.Count + 1 + requestedTestStage;

        // 第291期: 試遊の波（0 ボス規定形 ／ 1 精鋭・近衛 ／ 2 精鋭・大隊）。
        string? playtestStageArg = userArgs.FirstOrDefault(arg => arg.StartsWith("--demo-playtest-stage=", StringComparison.Ordinal));
        if (playtestStageArg is not null
            && int.TryParse(playtestStageArg["--demo-playtest-stage=".Length..], out int requestedPlaytestStage)
            && requestedPlaytestStage >= 0
            && requestedPlaytestStage < DemoPlaytestWaves.All.Count
            && !CampaignSession.HasPendingEncounter && !CampaignSession.HasCarriedBattle)
            _stagePicker.Selected = PlaytestStageBase + requestedPlaytestStage;

        // 行と seed をコマンドラインからも指定できるようにする（第124期 段1）。
        // **`docs/watch.md` の推奨12戦をそのまま再現するため**——行名は部分一致で、
        // `Presets.Compare` ＋ `Presets.Cross` の並び（＝プリセットの一覧）から先頭の一致を採る。
        // 画面から選ぶ手順（README）は今までどおり。
        string? presetArg = userArgs.FirstOrDefault(arg => arg.StartsWith("--demo-preset=", StringComparison.Ordinal));
        if (presetArg is not null)
        {
            string want = presetArg["--demo-preset=".Length..];
            var rows = PresetRows();
            int hit = Array.FindIndex(rows, r => r.Name.Contains(want, StringComparison.Ordinal));
            if (hit >= 0) _presetIndex = hit;
            GD.Print($"DEMO_PRESET query=\"{want}\" index={hit} name={(hit >= 0 ? rows[hit].Name : "(no match)")}");
        }
        string? seedArg = userArgs.FirstOrDefault(arg => arg.StartsWith("--demo-seed=", StringComparison.Ordinal));
        if (seedArg is not null && int.TryParse(seedArg["--demo-seed=".Length..], out int wantSeed))
            _seed.Value = wantSeed;

        AutoFormation();
        // 第201期: 編成画面の陣形を起動引数でも選べる（ボタンと同じ `SetShape` を通す）。
        if (userArgs.Contains("--demo-setup-shape=p2", StringComparer.Ordinal)) SetShape(FormationShape.Diamond);
        UpdateStageHeader();
        ShowEnemyDetails();

        // 画面検証用。通常起動では使われず、`-- --demo-autoplay` を付けたときだけ出撃する。
        _quitAfterPlayback = userArgs.Contains("--demo-quit", StringComparer.Ordinal);
        _fastSmoke = userArgs.Contains("--demo-fast", StringComparer.Ordinal);
        _campaignFlowSmoke = userArgs.Contains("--campaign-flow-smoke", StringComparer.Ordinal);
        // 第169期。検証用マップ 1-1 の通し確認（画面あり・頭なし）。
        // **第177期に (c)(d) の2本を足した**——ここへ足し忘れると、
        // 戦闘の再生が等速のまま止まらず、**通しが1戦目から先へ進まない**（実際に踏んだ）。
        _map11FlowSmoke = Map11Smokes.Any(f => userArgs.Contains(f, StringComparer.Ordinal))
                          || Map11Main.Play3DRequested(userArgs);   // 第476期: 3D を本物のクリックで通す口（`--map3d-play=`）も戦闘は早回しで戻る
        if (_map11FlowSmoke) _fastSmoke = true;
        if (_fastSmoke) _speed = 1000.0;
        // 第172期 部B。**編成画面の当たりを1枚だけ撮る**（見た目の確認だけ。判定には使わない）。
        // 書式は `--demo-setup-capture=<path>[,<席>]`。
        if (userArgs.FirstOrDefault(a => a.StartsWith("--demo-setup-capture=", StringComparison.Ordinal))
            is { } setupShot)
            _ = CaptureSetup(setupShot["--demo-setup-capture=".Length..]);
        string? captureArg = userArgs.FirstOrDefault(arg => arg.StartsWith("--demo-capture-dir=", StringComparison.Ordinal));
        string? captureDirectory = captureArg?["--demo-capture-dir=".Length..];
        if (userArgs.Contains("--demo-autoplay", StringComparer.Ordinal))
            _ = AutoplayForCapture(captureDirectory);

        // 第169期。戻り先は入場時に決める（勝敗で `HasPendingEncounter` が落ちても揺れない）。
        if (CampaignSession.HasPendingEncounter) _returnScene = CampaignSession.CampaignScene;

        // 第169期。検証用マップ 1-1 から接敵して来たときは、**編成を挟まずそのまま出撃する。**
        if (CampaignSession.HasCarriedBattle) StartCarriedBattle();
    }

    /// <summary>編成画面（関係の線つき）の絵を1枚撮って終わる。第172期 部B の見た目の確認用。</summary>
    private async Task CaptureSetup(string spec)
    {
        string[] parts = spec.Split(',');
        await Delay(0.4, raw: true);
        if (parts.Length > 1 && int.TryParse(parts[1], out int slot)) OnSetupSlotClicked(slot);
        await Delay(0.3, raw: true);
        Error error = GetViewport().GetTexture().GetImage().SavePng(parts[0]);
        GD.Print($"DEMO_SETUP_CAPTURE error={error} path={parts[0]}");
        GetTree().Quit(error == Error.Ok ? 0 : 1);
    }

    private async Task AutoplayForCapture(string? captureDirectory)
    {
        await Delay(0.2, raw: true);
        StartBattle();
        if (string.IsNullOrWhiteSpace(captureDirectory)) return;
        Directory.CreateDirectory(captureDirectory);
        await Delay(0.65, raw: true);
        for (int i = 0; i < 6; i++)
        {
            Image frame = GetViewport().GetTexture().GetImage();
            string path = Path.Combine(captureDirectory, $"battle-2_5d-{i + 1:00}.png");
            Error error = frame.SavePng(path);
            GD.Print($"DEMO_CAPTURE_FRAME index={i + 1} error={error} path={path}");
            await Delay(0.48, raw: true);
        }
        GD.Print("DEMO_CAPTURE_COMPLETE");
        GetTree().Quit();
    }

    private void BuildUi()
    {
        _battleMusic = new BattleMusic();
        AddChild(_battleMusic);

        var page = new ColorRect { Color = Color.FromHtml("#0b1110") };
        page.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(page);

        var root = new VBoxContainer();
        root.SetAnchorsPreset(LayoutPreset.FullRect);
        root.AddThemeConstantOverride("separation", 0);
        AddChild(root);

        root.AddChild(BuildHeader());

        var body = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        body.AddThemeConstantOverride("separation", 0);
        root.AddChild(body);

        _rosterPanel = BuildRosterPanel();
        body.AddChild(_rosterPanel);

        var fieldFrame = new MarginContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        fieldFrame.AddThemeConstantOverride("margin_left", 8);
        fieldFrame.AddThemeConstantOverride("margin_right", 8);
        fieldFrame.AddThemeConstantOverride("margin_top", 8);
        fieldFrame.AddThemeConstantOverride("margin_bottom", 8);
        var fieldStack = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        _field = new BattlefieldView { Visible = true };
        _field.SetAnchorsPreset(LayoutPreset.FullRect);
        fieldStack.AddChild(_field);
        _battleField = new BattlefieldView3D { Visible = false };
        _battleField.SetAnchorsPreset(LayoutPreset.FullRect);
        fieldStack.AddChild(_battleField);
        // 画面下の固定の一覧（第125期 段3-e）。**盤面の上に重ねるが、席が変わっても動かない。**
        // 盤面上のゲージは消していない（指示書 §6 の 3-e: 「両方出して構わない」）。
        _partyBar = new PartyBar
        {
            AnchorLeft = 0, AnchorRight = 1, AnchorTop = 1, AnchorBottom = 1,
            OffsetLeft = 8, OffsetRight = -8, OffsetTop = -88, OffsetBottom = -8,
        };
        fieldStack.AddChild(_partyBar);
        // 戦績パネル（第124期 段1）は盤面の上に重ねる。**戦況ログを潰さない**（§4-2）。
        _scorePanel = new ScorePanel();
        _scorePanel.SetAnchorsPreset(LayoutPreset.FullRect);
        fieldStack.AddChild(_scorePanel);
        fieldFrame.AddChild(fieldStack);
        body.AddChild(fieldFrame);

        _detailPanel = BuildDetailPanel();
        body.AddChild(_detailPanel);
        _battlePanel = BuildBattlePanel();
        _battlePanel.Visible = false;
        body.AddChild(_battlePanel);

        root.AddChild(BuildFooter());
        if (ViewerMode)
        {
            root.GetChild<Control>(0).Hide();
            root.GetChild<Control>(root.GetChildCount() - 1).Hide();
            _rosterPanel.Hide();
            _detailPanel.Hide();
        }
    }

    private Control BuildHeader()
    {
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(0, 74) };
        panel.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.055f, 0.085f, 0.075f, 1), UiKit.Line, 0, 0));
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 14);
        var headerRows = new VBoxContainer();
        panel.AddChild(headerRows);
        headerRows.AddChild(row);

        var brand = new VBoxContainer { CustomMinimumSize = new Vector2(210, 0), SizeFlagsHorizontal = SizeFlags.ExpandFill };
        brand.AddThemeConstantOverride("separation", 0);
        brand.AddChild(UiKit.Text("VILLAIN PROTO", 11, UiKit.Gold));
        brand.AddChild(UiKit.Text("追放者たちの戦場", 24, Colors.White));
        row.AddChild(brand);

        // 編成プリセット（第123期）。`docs/watch.md` が「この行のこの波のこの seed」を指すので、
        // **任意の行をそのままの席で再現できる**必要がある。
        var presetBox = new VBoxContainer();
        presetBox.AddThemeConstantOverride("separation", 0);
        presetBox.AddChild(HeaderCaption("編成プリセット"));
        _presetState = UiKit.Text("", 10, UiKit.Muted);
        presetBox.AddChild(_presetState);
        row.AddChild(presetBox);
        _verifyControls.Add(presetBox);

        var rows = PresetRows();
        _presetPicker = new OptionButton { CustomMinimumSize = new Vector2(300, 40), FocusMode = FocusModeEnum.None };
        _presetPicker.AddThemeFontSizeOverride("font_size", 12);
        for (int i = 0; i < rows.Length; i++) _presetPicker.AddItem(rows[i].Name, i);
        _presetPicker.ItemSelected += index => ApplyPreset((int)index);
        row.AddChild(_presetPicker);
        _verifyControls.Add(_presetPicker);

        Control waveCaption = HeaderCaption("敵ウェーブ");
        row.AddChild(waveCaption);
        _verifyControls.Add(waveCaption);
        _stagePicker = new OptionButton { CustomMinimumSize = new Vector2(230, 40), FocusMode = FocusModeEnum.None };
        for (int i = 0; i < EnemyCatalog.Stages.Count; i++) _stagePicker.AddItem(EnemyCatalog.Stages[i].Name, i);
        _stagePicker.AddSeparator("── 検証 ──");
        foreach (var stage in EnemyCatalog.TestStages) _stagePicker.AddItem(stage.Name);
        _stagePicker.AddSeparator("── 試遊 ──");   // 第291期
        foreach (var stage in DemoPlaytestWaves.All) _stagePicker.AddItem(stage.Name);   // 第452期: 作戦マップの敵部隊を末尾に
        _stagePicker.ItemSelected += index =>
        {
            UpdateStageHeader();
            if (!_battleMode) ShowEnemyDetails();
        };
        row.AddChild(_stagePicker);
        _verifyControls.Add(_stagePicker);

        Control seedCaption = HeaderCaption("戦闘 seed");
        row.AddChild(seedCaption);
        _verifyControls.Add(seedCaption);
        _seed = new SpinBox
        {
            MinValue = 0,
            MaxValue = 9999,
            Step = 1,
            Value = 7,
            CustomMinimumSize = new Vector2(105, 40),
        };
        row.AddChild(_seed);

        var badge = new PanelContainer { CustomMinimumSize = new Vector2(132, 40) };
        badge.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(UiKit.Player, 0.12f), UiKit.Player, 1, 18));
        var badgeText = UiKit.Text("ACTUAL CORE", 10, UiKit.Player.Lightened(0.22f));
        badgeText.HorizontalAlignment = HorizontalAlignment.Center;
        badgeText.VerticalAlignment = VerticalAlignment.Center;
        badge.AddChild(badgeText);
        row.AddChild(badge);
        _verifyControls.Add(_seed);
        _verifyControls.Add(badge);
        // 波・seed の下に置き、既存のヘッダーを横へ押し広げない。
        _enemyScaleSettings = new HBoxContainer { Alignment = BoxContainer.AlignmentMode.End };
        _enemyScaleSettings.AddThemeConstantOverride("separation", 14);
        headerRows.AddChild(_enemyScaleSettings);
        _enemyScaleSettings.AddChild(HeaderCaption("敵のHP"));
        _enemyHp = EnemyScaleInput(EnemyScaleRule.Default.HpPercent);
        _enemyScaleSettings.AddChild(_enemyHp);
        _enemyScaleSettings.AddChild(HeaderCaption("敵の攻撃"));
        _enemyAttack = EnemyScaleInput(EnemyScaleRule.Default.AtkPercent);
        _enemyScaleSettings.AddChild(_enemyAttack);
        var resetScale = new Button { Text = "115 に戻す", FocusMode = FocusModeEnum.None };
        resetScale.Pressed += () =>
        {
            _enemyHp.Value = EnemyScaleRule.Default.HpPercent;
            _enemyAttack.Value = EnemyScaleRule.Default.AtkPercent;
        };
        _enemyScaleSettings.AddChild(resetScale);
        return panel;
    }

    private static SpinBox EnemyScaleInput(int value) => new()
    {
        MinValue = 50,
        MaxValue = 1000,
        Step = 5,
        Value = value,
        Suffix = "%",
        CustomMinimumSize = new Vector2(110, 36),
    };

    private static Label HeaderCaption(string value)
    {
        var label = UiKit.Text(value, 10, UiKit.Faint);
        label.VerticalAlignment = VerticalAlignment.Center;
        return label;
    }

    private PanelContainer BuildRosterPanel()
    {
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(322, 0) };
        panel.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.045f, 0.07f, 0.06f, 1), UiKit.Line, 0, 0));
        var col = new VBoxContainer();
        col.AddThemeConstantOverride("separation", 8);
        panel.AddChild(col);

        var titleRow = new HBoxContainer();
        var title = UiKit.Text("ロスター", 17, Colors.White);
        title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        titleRow.AddChild(title);
        titleRow.AddChild(UiKit.Text($"{UnitCatalog.All.Count}体", 11, UiKit.Faint));
        col.AddChild(titleRow);

        _search = new LineEdit
        {
            PlaceholderText = "名前・能力で検索",
            ClearButtonEnabled = true,
            CustomMinimumSize = new Vector2(0, 38),
        };
        _search.TextChanged += FilterRoster;
        col.AddChild(_search);

        col.AddChild(BuildRelicStrip());   // 第454期 段0: レリック（試遊だけ）
        var hint = UiKit.Text("クリックで空席へ / ドラッグで席を指定", 10, UiKit.Muted);
        col.AddChild(hint);

        var scroll = new ScrollContainer
        {
            SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        };
        _rosterList = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _rosterList.AddThemeConstantOverride("separation", 6);
        scroll.AddChild(_rosterList);
        col.AddChild(scroll);
        return panel;
    }

    private PanelContainer BuildDetailPanel()
    {
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(292, 0) };
        panel.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.045f, 0.07f, 0.06f, 1), UiKit.Line, 0, 0));
        var col = new VBoxContainer();
        col.AddThemeConstantOverride("separation", 10);
        panel.AddChild(col);

        var header = new HBoxContainer();
        var title = UiKit.Text("作戦情報", 17, Colors.White);
        title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        header.AddChild(title);
        var enemy = UiKit.ActionButton("敵を見る", UiKit.Enemy);
        enemy.Pressed += ShowEnemyDetails;
        header.AddChild(enemy);
        col.AddChild(header);

        _detail = new RichTextLabel
        {
            BbcodeEnabled = true,
            FitContent = false,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            ScrollActive = true,
            SelectionEnabled = true,
        };
        col.AddChild(_detail);
        return panel;
    }

    private PanelContainer BuildBattlePanel()
    {
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(302, 0) };
        panel.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.035f, 0.055f, 0.05f, 1), UiKit.Line, 0, 0));
        var col = new VBoxContainer();
        col.AddThemeConstantOverride("separation", 8);
        panel.AddChild(col);
        col.AddChild(UiKit.Text("戦況ログ", 17, Colors.White));
        _battleSummary = UiKit.Text("", 11, UiKit.Muted);
        _battleSummary.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        col.AddChild(_battleSummary);
        var legend = UiKit.Text(
            "攻/薙/貫/全＝攻撃の型  ・  特＝特性が直に削った  ・  毒/燃＝継続ダメージ\n"
            + "巻込＝味方の刃（足元が紫の輪）  ・  反撃＝手番外の攻撃  ・  肩代＝肩代わりの中継\n"
            + "放電＝感電が弾けた駒から隣へ\n"
            + "細い線＝誰の仕業か（回復・蘇生・召喚・移動・見せ場・状態）  ・  戦績 (T) で数字",
            10, UiKit.Faint);
        legend.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        col.AddChild(legend);
        col.AddChild(new HSeparator());
        _battleLog = new RichTextLabel
        {
            BbcodeEnabled = true,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            ScrollFollowing = true,
            SelectionEnabled = true,
        };
        col.AddChild(_battleLog);
        return panel;
    }

    private Control BuildFooter()
    {
        var panel = new PanelContainer { CustomMinimumSize = new Vector2(0, 72) };
        panel.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.055f, 0.085f, 0.075f, 1), UiKit.Line, 0, 0));
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 10);
        panel.AddChild(row);

        _notice = UiKit.Text("", 11, UiKit.Muted);
        _notice.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _notice.VerticalAlignment = VerticalAlignment.Center;
        row.AddChild(_notice);

        _setupActions = new HBoxContainer();
        _setupActions.AddThemeConstantOverride("separation", 8);
        _count = UiKit.Text("0 / 5", 16, UiKit.Gold);
        _count.VerticalAlignment = VerticalAlignment.Center;
        _setupActions.AddChild(_count);
        var auto = UiKit.ActionButton("プリセットを再配置", UiKit.Player);
        auto.Pressed += AutoFormation;
        _setupActions.AddChild(auto);
        var clear = UiKit.ActionButton("全解除");
        clear.Pressed += ClearFormation;
        _setupActions.AddChild(clear);
        // 第201期: 陣形の切り替え（X 字 ⇔ パターン2）。
        _shapeButton = UiKit.ActionButton(ShapeButtonText(), UiKit.Player);
        _shapeButton.Pressed += ToggleShape;
        _setupActions.AddChild(_shapeButton);
        // 第440期 §3-2: 「作戦マップへ」の隣にステージの選択（押すたびに 1-1 ⇔ 1-2）。
        // **替えると、次に作戦マップへ入ったときに新しい通しになる**（同じステージなら通しは続く）。
        _stagePick = UiKit.ActionButton(StagePickText());
        _stagePick.TooltipText = "作戦マップのステージ（替えると次に入ったとき新しい通しになる）";
        _stagePick.Pressed += () =>
        {
            // 第460期 §A-1: 1-1 → 1-2 → 1-3 → 1 章 → 1-1（回り方は `Map11Session.CyclePick` の 1 箇所）。
            Map11Session.CyclePick();
            _stagePick.Text = StagePickText();
        };
        _setupActions.AddChild(_stagePick);
        _campaignSetup = UiKit.ActionButton("作戦マップへ");
        _campaignSetup.Pressed += GoToCampaign;
        _setupActions.AddChild(_campaignSetup);
        _deploy = UiKit.ActionButton("この配置で出撃", UiKit.Gold);
        _deploy.CustomMinimumSize = new Vector2(180, 46);
        _deploy.Pressed += StartBattle;
        _setupActions.AddChild(_deploy);
        row.AddChild(_setupActions);

        _battleActions = new HBoxContainer { Visible = false };
        _battleActions.AddThemeConstantOverride("separation", 8);
        _back = UiKit.ActionButton("編成に戻る");
        _back.Pressed += ReturnToFormation;
        _battleActions.AddChild(_back);
        _pause = UiKit.ActionButton("一時停止", UiKit.Player);
        _pause.Pressed += TogglePause;
        _battleActions.AddChild(_pause);
        _replay = UiKit.ActionButton("最初から", UiKit.Gold);
        _replay.Pressed += ReplayBattle;
        _battleActions.AddChild(_replay);
        _battleLogToggle = UiKit.ActionButton("ログを表示");
        _battleLogToggle.Pressed += ToggleBattleLog;
        _battleActions.AddChild(_battleLogToggle);
        _campaignBattle = UiKit.ActionButton("作戦マップへ", UiKit.Player);
        _campaignBattle.Pressed += GoToCampaign;
        _battleActions.AddChild(_campaignBattle);
        // 戦績（第124期 段1）。**戦闘中も開ける**（§4-2）。キーは T。
        _score = UiKit.ActionButton("戦績 (T)", UiKit.Gold);
        _score.Pressed += ToggleScore;
        _battleActions.AddChild(_score);
        _speedPicker = new OptionButton { CustomMinimumSize = new Vector2(112, 42), FocusMode = FocusModeEnum.None };
        foreach ((string label, int id) in new[] { ("×0.5", 0), ("×1", 1), ("×2", 2), ("×4", 3) })
            _speedPicker.AddItem(label, id);
        _speedPicker.Selected = _keptSpeed;
        _speedPicker.ItemSelected += i => SetSpeed((int)i);
        _battleActions.AddChild(_speedPicker);
        row.AddChild(_battleActions);
        return panel;
    }

    private void BuildRoster()
    {
        foreach (UnitDef def in UnitCatalog.All.OrderByDescending(u => u.Speed).ThenBy(u => u.Name, StringComparer.Ordinal))
        {
            var card = new RosterCard();
            card.Configure(def, _atlas);
            card.Chosen = ToggleUnit;
            card.Inspected = ShowUnitDetails;
            _rosterList.AddChild(card);
            _rosterCards[def.Id] = card;
        }
    }

    private void FilterRoster(string query)
    {
        string needle = query.Trim();
        foreach (RosterCard card in _rosterCards.Values)
        {
            UnitDef def = card.Definition!;
            card.Visible = needle.Length == 0
                || def.Name.Contains(needle, StringComparison.OrdinalIgnoreCase)
                || def.PlusText.Contains(needle, StringComparison.OrdinalIgnoreCase)
                || def.MinusText.Contains(needle, StringComparison.OrdinalIgnoreCase)
                || UiKit.PatternLabel(def.Pattern).Contains(needle, StringComparison.OrdinalIgnoreCase);
        }
    }

    private void ToggleUnit(UnitDef def)
    {
        if (_battleMode) return;
        _armedUnitId = def.Id;
        int existing = Array.FindIndex(_formation, u => u?.Id == def.Id);
        if (existing >= 0)
        {
            _formation[existing] = null;
            Notice($"{def.Name} を編成から外しました");
        }
        else
        {
            int empty = Array.FindIndex(_formation, u => u is null);
            if (empty < 0)
            {
                Notice("編成は5体までです。席の駒を右クリックして外すか、上へドラッグして交換してください。", UiKit.Hurt);
                return;
            }
            _formation[empty] = def;
            Notice($"{def.Name} を {SeatLabel(empty)} に配置しました");
        }
        RefreshFormation();
    }

    private void DropUnit(int slot, string unitId)
    {
        if (_battleMode) return;
        UnitDef? incoming = UnitCatalog.All.FirstOrDefault(u => u.Id == unitId);
        if (incoming is null) return;
        int source = Array.FindIndex(_formation, u => u?.Id == unitId);
        UnitDef? displaced = _formation[slot];
        if (source >= 0 && source != slot)
        {
            _formation[source] = displaced;
            _formation[slot] = incoming;
            Notice(displaced is null
                ? $"{incoming.Name} を {SeatLabel(slot)} へ移動しました"
                : $"{SeatLabel(source)} と {SeatLabel(slot)} を入れ替えました");
        }
        else if (source < 0)
        {
            _formation[slot] = incoming;
            Notice(displaced is null
                ? $"{incoming.Name} を {SeatLabel(slot)} に配置しました"
                : $"{displaced.Name} と交代して {incoming.Name} を配置しました");
        }
        _armedUnitId = incoming.Id;
        MarkPresetDirty();
        ShowUnitDetails(incoming);
        RefreshFormation();
    }

    private void OnSetupSlotClicked(int slot)
    {
        if (_battleMode) return;
        if (TryPlaceRelic(slot)) return;   // 第454期 段0: レリックをつまんでいれば持たせる
        if (_formation[slot] is { } current)
        {
            _armedUnitId = current.Id;
            _field.SetSetupSelection(slot);
            ShowUnitDetails(current);
            Notice($"{current.Name}: ドラッグで別の席へ移動、右クリックで外せます");
            return;
        }
        if (_armedUnitId is null) return;
        UnitDef? armed = UnitCatalog.All.FirstOrDefault(u => u.Id == _armedUnitId);
        if (armed is not null) DropUnit(slot, armed.Id);
    }

    private void RemoveSlot(int slot)
    {
        if (_battleMode || _formation[slot] is not { } def) return;
        _formation[slot] = null;
        MarkPresetDirty();
        Notice($"{def.Name} を編成から外しました");
        RefreshFormation();
    }

    private void ClearFormation()
    {
        Array.Fill(_formation, null);
        _armedUnitId = null;
        MarkPresetDirty();
        Notice("編成を空にしました");
        RefreshFormation();
    }

    private void AutoFormation() => ApplyPreset(_presetIndex);

    /// <summary>
    /// プリセットの行を<b>その席のまま</b>盤面に置く（第123期）。
    /// ドラッグでの組み替えはそのまま残り、組み替えた時点で「変更あり」に変わる。
    /// </summary>
    private void ApplyPreset(int index)
    {
        if (_battleMode) return;
        var rows = PresetRows();
        _presetIndex = Math.Clamp(index, 0, rows.Length - 1);
        var preset = rows[_presetIndex];
        for (int i = 0; i < _formation.Length; i++) _formation[i] = preset.F[i];
        // 第201期: パターン2のときは X 字の行を前1 → 前衛の規則で詰め替える（`XToDiamond`）。
        if (ReferenceEquals(_shape, FormationShape.Diamond)) XToDiamond(_formation);
        _presetDirty = false;
        ClearRelics();   // 第454期 段0: 行を選び直すとレリックは外れる
        if (_presetPicker.Selected != _presetIndex) _presetPicker.Selected = _presetIndex;
        _armedUnitId = _formation.FirstOrDefault()?.Id;
        Notice($"プリセット「{preset.Name}」を席ごと配置しました");
        RefreshFormation();
        if (_formation.FirstOrDefault() is { } first) ShowUnitDetails(first);
    }

    private void MarkPresetDirty()
    {
        _presetDirty = true;
        UpdatePresetState();
    }

    private void UpdatePresetState()
    {
        if (_presetState is null) return;
        var rows = PresetRows();
        string band = _presetIndex < Presets.Compare.Length
            ? $"compare {_presetIndex + 1}/{Presets.Compare.Length}"
            : _presetIndex < Presets.Compare.Length + Presets.Cross.Length
            ? $"交差帯 {_presetIndex - Presets.Compare.Length + 1}/{Presets.Cross.Length}"
            : _presetIndex < Presets.Compare.Length + Presets.Cross.Length + Presets.Playtest.Length
            ? $"試遊 {_presetIndex - Presets.Compare.Length - Presets.Cross.Length + 1}/{Presets.Playtest.Length}"   // 第291期
            : $"追加 {_presetIndex - Presets.Compare.Length - Presets.Cross.Length - Presets.Playtest.Length + 1}/{Presets.Versions.Length + Presets.MapBoards.Length}";   // 第327期（版の台）・第328期: 試遊の台も置くので「追加」
        _presetState.Text = _presetDirty
            ? $"{band}・プリセットから変更あり"
            : $"{band}・プリセット通り（全 {rows.Length} 行）";
        _presetState.AddThemeColorOverride("font_color", _presetDirty ? UiKit.Gold : UiKit.Muted);
    }

    private void RefreshFormation()
    {
        // 第172期 部B。**選んでいる駒の席**を渡して、その駒に関わる線だけ濃くする。
        _field.UpdateFormation(_formation, _armedUnitId is null
            ? -1 : Array.FindIndex(_formation, u => u?.Id == _armedUnitId));
        int count = _formation.Count(u => u is not null);
        _count.Text = $"{count} / {FormationRules.PlayableSlotCount}";
        _count.AddThemeColorOverride("font_color", count == FormationRules.PlayableSlotCount ? UiKit.Heal : UiKit.Gold);
        _deploy.Disabled = count != FormationRules.PlayableSlotCount;
        UpdatePresetState();
        foreach ((string id, RosterCard card) in _rosterCards)
            card.SetSelected(_formation.Any(u => u?.Id == id));
    }

    private void ShowUnitDetails(UnitDef def)
    {
        _inspected = def;
        _detail.Text =
            $"[color=#efc66a][font_size=11]UNIT DOSSIER[/font_size][/color]\n" +
            $"[font_size=24][b]{def.Name}[/b][/font_size]\n" +
            $"[color=#a9b3a8]HP {def.MaxHp}   攻撃 {def.Attack}   速度 {def.Speed}   {UiKit.PatternLabel(def.Pattern)}[/color]\n\n" +
            $"[color=#efc66a][b]◇ 手番[/b][/color]\n{TurnTextOf(def)}\n\n" +
            $"[color=#71d7a1][b]＋ 強み[/b][/color]\n{def.PlusText}\n\n" +
            $"[color=#ff766b][b]− 欠点[/b][/color]\n{def.MinusText}\n\n" +
            $"[color=#6f7f76][i]{def.Flavor}[/i][/color]\n\n" +
            $"[color=#a9b3a8]配置: {PlacementOf(def)}[/color]" + RelationTextOf(def);
    }

    /// <summary>
    /// 「手番」欄の文（第127期 段0-1）。<b>文は書き足さず、実装から組み立てる</b>
    /// ——`Pattern` ＋ `Actions` ＋ 手番そのものを変える札（のろま・不動・追い打ち・軋み）だけを読む。
    /// <c>PlusText</c> / <c>MinusText</c> は1文字も触らない。
    ///
    /// <para><b>欄の名前を「アクティブスキル」にしない。</b> <c>Actions</c> を持つのは 52 枚中 5 枚なので
    /// （第126期に実測）、そう名付けると 47 枚が空欄になる。<b>「手番」なら常に埋まる</b>
    /// ——`—`（計数が無い）と `0`（やっていない）を描き分ける第124期 段1 と同じ判断。</para>
    /// </summary>
    private static string TurnTextOf(UnitDef def)
    {
        var lines = new List<string>();

        if (def.Actions is null || def.Actions.Count == 0)
        {
            lines.Add($"通常攻撃（{UiKit.PatternLabel(def.Pattern)}）");
        }
        else
        {
            for (int i = 0; i < def.Actions.Count; i++)
            {
                UnitAction a = def.Actions[i];
                string head = def.Actions.Count == 1 ? "" : $"{i + 1}周目: ";
                lines.Add(head + a.Kind switch
                {
                    ActionKind.Charge => "溜める（攻撃しない）",
                    ActionKind.Skill => "術を使う（攻撃しない）",
                    _ => $"攻撃（{UiKit.PatternLabel(a.PatternOverride ?? def.Pattern)}"
                         + (a.AttackPercent == 100 ? "" : $"・威力 {a.AttackPercent}%") + "）",
                });
            }
        }

        if (def.Traits.Contains(TraitId.Sluggish)) lines.Add("2ターンに1回しか動かない");
        if (def.Traits.Contains(TraitId.Immobile)) lines.Add("自分からは攻撃しない");
        if (def.Traits.Contains(TraitId.Pursuer)) lines.Add("味方が敵を倒すとターン外に割り込む");
        if (def.Traits.Contains(TraitId.Displaced)) lines.Add("動かされた直後にターン外に割り込む");

        return string.Join("\n", lines);
    }

    /// <summary>
    /// いまの編成で、その駒から出ている／その駒に入っている関係（第172期 部B）。
    /// <b>線と同じ元データ（`Map11Relations`）から引くだけ</b>——写しを持たない（自己検査 (e)）。
    /// 編成に入っていない駒では空。
    /// </summary>
    private string RelationTextOf(UnitDef def)
    {
        int slot = Array.FindIndex(_formation, u => u?.Id == def.Id);
        if (slot < 0) return "";
        var seats = new Dictionary<int, UnitDef>();
        for (int i = 0; i < _formation.Length; i++)
            if (_formation[i] is { } d) seats[i] = d;

        var lines = new List<string>();
        foreach (Map11Relations.Link l in Map11Relations.Of(seats, _shape))
        {
            bool from = l.From == slot, to = l.To == slot;
            if (!from && !to) continue;
            string other = seats[from ? l.To : l.From].Name;
            string mean = Map11Relations.MeanOf(l.Trait) is { Length: > 0 } m
                ? $"\n   [color=#6f7f76]{m}[/color]" : "";
            // **得／損／両方 と、条件つき（点線）かを文にも出す**（第173期 §1-1）。
            // 色の出どころは線と同じ `SeatLinks.ColorOf` の1本（写しを持たない）。
            string tint = SeatLinks.ColorOf(l.Sign).ToHtml(false);
            string dash = l.Conditional ? "[color=#6f7f76]（条件つき）[/color]" : "";
            lines.Add($"[color=#{tint}][{Map11Relations.LabelOf(l.Sign)}] {(from ? "→" : "←")}[/color]"
                + $" {other}：[b][color=#{tint}]{l.Word}[/color][/b]{dash}{mean}");
        }
        return lines.Count == 0
            ? "\n\n[color=#6f7f76]この席から出ている関係はありません[/color]"
            : "\n\n[color=#efc66a][b]◇ この席の関係[/b][/color]\n" + string.Join("\n", lines);
    }

    private string PlacementOf(UnitDef def)
    {
        int slot = Array.FindIndex(_formation, u => u?.Id == def.Id);
        return slot < 0 ? "未編成" : SeatLabel(slot);
    }

    private void ShowEnemyDetails()
    {
        var occupied = SelectedPlaytestStage is { } playtest
            ? playtest.Enemy.Occupied().Select(x => (Slot: x.Seat, Def: playtest.Scale.Apply(x.Def)))   // 第291期: 倍率を掛けた後の値を見せる
            : SelectedTestStage is { } testStage
            ? testStage.Enemy.Occupied().Select(x => (Slot: x.Seat, x.Def))
            : EnemyCatalog.Stages[_stagePicker.Selected].Enemy.Occupied();
        string rows = string.Join("\n", occupied.Select(x =>
            $"[color=#ee7962]◆[/color] [b]{FormationRules.SeatNames[x.Slot]}[/b]  {x.Def.Name}\n" +
            $"   [color=#a9b3a8]HP {x.Def.MaxHp} / 攻 {x.Def.Attack} / 速 {x.Def.Speed} / {UiKit.PatternLabel(x.Def.Pattern)}[/color]"));
        _detail.Text =
            $"[color=#ee7962][font_size=11]{(SelectedPlaytestStage is not null ? "PLAYTEST WAVE" : SelectedTestStage is null ? $"ENEMY WAVE {_stagePicker.Selected + 1}" : "TEST WAVE")}[/font_size][/color]\n" +
            $"[font_size=22][b]{SelectedStageName}[/b][/font_size]\n\n{rows}\n\n" +
            "[color=#6f7f76]敵の編成と戦闘ルールは、元の GodotApp が参照する EnemyCatalog と同じです。[/color]";
    }

    private void UpdateStageHeader()
    {
        if (_field is null) return;
        _field.SetSetupHeader(SelectedStageName);
    }

    private void Notice(string value, Color? color = null)
    {
        _notice.Text = value;
        _notice.AddThemeColorOverride("font_color", color ?? UiKit.Muted);
    }

    private void StartBattle()
    {
        if (_battleMode || _formation.Any(u => u is null)) return;

        var formation = new Formation { Shape = _shape };   // 第201期: 編成画面で選んだ陣形
        for (int i = 0; i < _formation.Length; i++) formation[i] = _formation[i];
        if (ReferenceEquals(_shape, FormationShape.X))
            formation = ApplyDemoShape(formation);   // 第200期: `--demo-shape=p2`（再生の確認用）
        else
            GD.Print($"DEMO_SHAPE shape={formation.Shape.Name} source=setup " + string.Join(" ",
                formation.Occupied().Select(o => $"{formation.Shape.FrameNames[o.Slot]}:{o.Def.Name}")));
        ApplyRelics(formation);   // 第454期 段0: 試遊だけのレリック（行には記録しない）
        int stageIndex = _stagePicker.Selected;
        int seed = (int)_seed.Value;

        List<UnitState> players = BattleEngine.Materialize(formation, BattleContext.PlayerTeam);
        _enemyHp.Apply();
        _enemyAttack.Apply();
        _battleEnemyScale = new EnemyScaleRule((int)_enemyHp.Value, (int)_enemyAttack.Value);
        List<UnitState> enemies;
        string enemyName;
        if (SelectedPlaytestStage is { } playtest)
        {
            // 第291期: 試遊の波は倍率を波ごとに固定する（ボス ＝ 素の値・精鋭 ＝ HP 1000% ／ 攻 300%）。画面の倍率の欄は読まない。
            _battleEnemyScale = playtest.Scale;
            enemies = BattleEngine.MaterializeEnemy(playtest.Enemy, playtest.Scale);
            enemyName = playtest.Name;
            stageIndex = playtest.Name.StartsWith("ボス", StringComparison.Ordinal) ? EnemyCatalog.Stages.Count - 1 : 0;   // ボスは最終波の背景・精鋭は第一波の背景
        }
        else if (SelectedTestStage is { } testStage)
        {
            enemies = BattleEngine.MaterializeEnemy(testStage.Enemy, _battleEnemyScale.Value);
            enemyName = testStage.Name;
            stageIndex = 0; // 検証の波の背景とBGMは第一波を使う。
        }
        else
        {
            (Formation enemyFormation, string name) = DemoEnemyFormation(stageIndex); // 第203期: `--demo-enemy-p3`
            enemies = BattleEngine.Materialize(enemyFormation, BattleContext.EnemyTeam, _battleEnemyScale.Value);
            enemyName = name;
        }
        EnterBattle(players, enemies, seed, stageIndex, enemyName);
    }

    /// <summary>
    /// <b>第169期</b> —— 検証用マップ 1-1 から入る戦闘。<b>編成画面を経由しない。</b>
    ///
    /// <para>渡された <see cref="UnitState"/> のリストを<b>写さずにそのまま</b>
    /// <see cref="BattleEngine.Run"/> へ入れる（傷・死者・最大HPの損耗がそのまま盤面に立つ）。
    /// <c>stageIndex</c> は背景の選択にしか使わない。</para>
    /// </summary>
    private void StartCarriedBattle()
    {
        if (_battleMode || !CampaignSession.HasCarriedBattle) return;
        List<UnitState> players = CampaignSession.CarriedPlayers!;
        List<UnitState> enemies = CampaignSession.CarriedEnemies!;
        _battleEnemyScale = null; // 持ち込み戦の倍率は作戦マップが管理する。
        int stageIndex = CampaignSession.CarriedStageIndex;
        string title = CampaignSession.CarriedEnemyName ?? EnemyCatalog.Stages[stageIndex].Name;
        _stagePicker.Selected = stageIndex;
        _seed.Value = CampaignSession.CarriedSeed;
        // 編成画面へは戻さない（この戦闘の編成は作戦マップが持っている）。
        _back.Visible = false;
        HideVerifyForMapBattle();   // 第479期の続き 2: 3D の作戦マップから来た戦闘では検証の欄とボタンを隠す（倍速と一時停止は残す）
        EnterBattle(players, enemies, CampaignSession.CarriedSeed, stageIndex, title);
    }

    private void EnterBattle(List<UnitState> players, List<UnitState> enemies,
                             int seed, int stageIndex, string title)
    {
        _battleTitle = title;
        _battleStageIndex = stageIndex;
        List<PendingOpening> pending = players.Concat(enemies)
            .Select(u => new PendingOpening(u, u.Slot, u.Hp, u.MaxHp, u.CurrentAttack, u.CurrentPattern))
            .ToList();

        _death = DeathPresentation.Record(players, enemies, seed, out var deathResult);
        _result = deathResult;
        _battleOpening = pending.Select(x => new DemoOpening(
            x.Unit.InstanceId,
            x.Unit.TeamId,
            x.Unit.Def.Id,
            x.Unit.Def.Name,
            x.Slot,
            x.Hp,
            x.MaxHp,
            x.Attack,
            x.Pattern,
            x.Unit.Def.Advances,
            // 第171期 §2-2。**盤面ルールの保持者の札**を再生側が出すための1フィールド。
            x.Unit.Def.Traits,
            // 第202期（表示専用）: 隊の陣形。パターン2の席札を編成画面と同じ名前にする
            x.Unit.Shape)).ToList();
        _playerShape = players.FirstOrDefault()?.Shape ?? FormationShape.X;

        PreparePlayback(title, stageIndex, seed);
    }

    // 実戦と手組みは、索引・盤面・ApplyEvent をすべて共用する。
    private void PreparePlayback(string title, int stageIndex, int seed)
    {
        ++_playToken;
        _seekCompletion?.TrySetCanceled();
        _seekCompletion = null;
        _seekTarget = null;
        if (_result is null) return;
        _debuffPlayback = new DebuffPlayback(_result, _battleOpening, mayReorder: _death?.Frames.Count is not > 0);
        _result = _debuffPlayback.Result;
        _chiri = ChiriPresentation.Build(_result.Events);
        IndexStatusDamageEvents(_result.Events);
        _ticks = TickPresentation.Build(_result.Events);
        _turnTicks = TurnTickPresentation.Build(_result.Events);
        IndexBeniMio(_result.Events);
        IndexThunder(_result.Events);
        _misa = MisaPresentation.Build(_result.Events);
        _golm = GolmPresentation.Build(_result.Events);
        _markRally = MarkRallyPresentation.Build(_result.Events);
        _markLoop = MarkLoopPresentation.Build(_result.Events);
        _dohaShares = DohaSharePresentation.Build(_result.Events);
        _hisaCommand = HisaCommandPresentation.Build(_result.Events);
        _mireBurstsShown.Clear();
        IndexTimeline(_result.Events);
        _openingById.Clear();
        foreach (DemoOpening opening in _battleOpening) _openingById[opening.InstanceId] = opening;
        _zan = ZanPresentation.Build(_result.Events, _battleOpening, _markRally);
        _hush = HushPresentation.Build(_result.Events, _battleOpening);
        _hagi = HagiPresentation.Build(_result.Events, _battleOpening, _death?.Hagi);
        _utsu = UtsuPresentation.Build(_result.Events, _battleOpening);
        _mudo = MudoPresentation.Build(_result.Events, _battleOpening);
        _hagiFrame = -1;
        _shownHagiDamage.Clear();

        _battleMode = true;
        _rosterPanel.Visible = false;
        _detailPanel.Visible = false;
        SetBattleLogVisible(false);
        _setupActions.Visible = false;
        _battleActions.Visible = true;
        _stagePicker.Disabled = true;
        _presetPicker.Disabled = true;
        _seed.Editable = false;
        _enemyScaleSettings.Visible = false;
        _battleSummary.Text = $"{title}\nseed {seed} ・ 予測済み台本 {_result.Events.Count}イベント";
        _battleLog.Clear();
        _field.Visible = false;
        _battleField.Visible = true;
        _battleField.BeginBattle(_battleOpening, title, stageIndex);
        ApplyViewerRicaStage();
        if (ViewerMode) _battleField.SetSubline("Space：一時停止／再開   1–4：再生速度   Alt／カーソル：詳細   一覧から選択して再生");
        _battleField.SetHushLimits(_result.Events);
        if (_quitAfterPlayback) PrintSeats("start");
        _battleMusic.PlayWave(stageIndex);
        _partyBar.Begin(_battleOpening);
        _partyBar.Sync(_battleField, -1);
        _partyBar.Visible = true;
        SetScoreVisible(false);
        _eventIndex = 0;
        _statusByPawn.Clear();
        _batchedDamageIndices.Clear();
        _shownYokeIndices.Clear();
        _burstDamageIndices.Clear();
        _shownBeat = Beat.TurnOpen;
        _shownOwner = -1;
        Notice("BattleCore が計算したイベント列を再生中", UiKit.Player);
        BeginPlayback();
    }

    private int _finishSoundIndex = -1;

    private void BeginPlayback() => _playbackTask = PlayEvents();

    private async Task PlayEvents()
    {
        if (_result is null) return;
        IndexDebuffs();
        _finishSoundIndex = FinishSoundCue.Find(_result.PlayerWon, _battleOpening, _result.Events);
        _movement = new MovementPresentation(_result.Events);
        _firePresentation = new FirePresentation(_result.Events);
        IndexFireHits(_result.Events);
        ResetSekkiPlayback(_result.Events);
        _fireFastEvent = false;
        _misaFastEvent = false;
        _golmFastEvent = false;
        _zanFastEvent = false;
        _dohaFastEvent = false;
        int token = ++_playToken;
        _comboEnds.Clear();
        _hexMarksShown = _hexSharePlays = _hexShareHits = 0;
        _poisonSpreadPlays = _poisonLeakPlays = 0;
        _poisonDrainIndices.Clear();
        _poisonAxisShown.Clear();
        _poisonDrainPlays = _poisonDrainHits = 0;
        _tickPlays = _inverseTickPlays = 0;
        _tickDelayBudget = null;
        _beniMioShown.Clear();
        _mireBurstsShown.Clear();
        _specialShown.Clear(); _riposteDamage.Clear(); _numbDamage.Clear();
        _liliGiven.Clear(); _liliTransfers = _liliDrains = _liliGifts = 0;
        ResetLiliRitePlayback();
        ResetPlankPlayback();
        ResetSomPlayback();
        _chiriFastEvent = false;
        _beniGiftGains.Clear();
        _playing = true;
        _paused = false;
        _hagiFastEvent = false;
        _utsuFastEvent = false;
        _battleField.SetDeathClock(false, _speed);
        _battleField.SetMudoClock(false, _speed);
        _pause.Text = "一時停止";
        if (ViewerMode && ViewerLeadInSeconds > 0) await HoldViewerLeadIn(token);
        if (token != _playToken || !_battleMode) return;
        if (ViewerMode && _result.Events.Count == 0)
            await HoldViewerIdle(token);
        else
        {
            _battleField.PlayBattleStartSound();
            _battleField.ShowBanner("BATTLE START", UiKit.Gold, 0.8);
            await Delay(0.62);
        }

        // T0の封印通知より先に、誰が沈黙を広げたのかを見せる。
        if (token != _playToken || !_battleMode) return;
        await _battleField.WaitForHushOpening();

        while (token == _playToken && _battleMode && _eventIndex < _result.Events.Count)
        {
            CompleteViewerSeek();
            while (_paused && token == _playToken && _battleMode) await Delay(0.06, raw: true);
            if (token != _playToken || !_battleMode) return;
            int eventIndex = _eventIndex++;
            BattleEvent e = _result.Events[eventIndex];
            if (_turnTicks.Starts.TryGetValue(eventIndex, out var ticks)
                && (_seekTarget is null || ticks.End <= _seekTarget))
                await PlayTurnTicks(ticks, token);
            else await ApplyEvent(e, eventIndex);
            _chiriFastEvent = false;
            await FinishDustBurst(eventIndex);
            _dohaFastEvent = false;
            if (token != _playToken || !_battleMode) return;
            if (_mudo.Ends.TryGetValue(_eventIndex, out var mudoOwners))
                foreach (int owner in mudoOwners) _battleField.FindPawn(owner)?.SetMudoErupting(false);
            await FinishZan(eventIndex);
            if (token != _playToken || !_battleMode) return;
            await FinishMarkLoop(eventIndex);
            if (token != _playToken || !_battleMode) return;
            if (_golm.ReturnAfterDeath.TryGetValue(eventIndex, out int golmOwner))
                await _battleField.ReturnGolmAfterDeath(golmOwner);
            if (_hisaCommand.CoverEnds.TryGetValue(eventIndex, out int coverId))
                _battleField.FindPawn(coverId)?.ReturnFromHisaCover();
            if (token != _playToken || !_battleMode) return;
            _tickDelayBudget = null;
            _fireFastEvent = false;
            _misaFastEvent = false;
            _golmFastEvent = false;
            _zanFastEvent = false;
            if (_utsu.Ends.TryGetValue(_eventIndex, out var utsuOwners))
                foreach (int owner in utsuOwners) await _battleField.FinishUtsuMotion(owner);
            if (token != _playToken || !_battleMode) return;
            _utsuFastEvent = false;
            foreach (var combo in _comboEnds.Where(pair => _eventIndex >= pair.Value).ToArray())
            {
                if (combo.Key.UnitId == "rica") _battleField.FinishComboMotion(combo.Key);
                else combo.Key.ReturnFromAttack();
                _comboEnds.Remove(combo.Key);
                await Delay(0.255);
            }
            // 第125期 段3-e: 画面下の一覧を引き直す。**数字の出どころは盤面の駒だけ**で、
            // 台本からは数え直さない（同じ言葉の表を2つ作らない・第124期 §4）。
            _partyBar.Sync(_battleField, _shownOwner);
            _hagiFastEvent = false;
        }

        if (token != _playToken || !_battleMode) return;
        CompleteViewerSeek();
        ApplyDeathFrames(_result.Events.Count);
        await _battleField.FinishRicaMotions();
        await _battleField.FinishUtsuMotions();
        if (token != _playToken || !_battleMode) return;
        FinishSekkiPlayback();
        _battleField.ClearDirgeAuras();
        await _battleField.FinishChiriEffects();
        if (token != _playToken || !_battleMode) return;
        _battleField.EndChiriPresentation();
        _playing = false;
        if (ViewerMode) return;
        _battleField.EndGolmPresentation();
        string verdict = _result.PlayerWon ? "VICTORY" : "DEFEAT";
        _battleField.ResetBindings();
        _battleField.EndShockMarkPresentation();
        _battleField.EndGatherPresentation();
        foreach (var pawn in _battleField.Pawns.Values) pawn.SetFrightened(false);
        foreach (var pawn in _battleField.Pawns.Values) pawn.SetStatusIcon(StatusKeys.Cowed, false);
        foreach (var pawn in _battleField.Pawns.Values)
        {
            pawn.CancelCharge();
            pawn.SetThrustCharge(0);
        }
        Color color = _result.PlayerWon ? UiKit.Heal : UiKit.Hurt;
        if (_result.PlayerWon) _battleField.ShowVictoryPortraits();
        if (!_mapBattle3D) _battleField.ShowBanner(verdict, color, 2.2);   // 第479期の続き 2: 3D の作戦マップの戦闘は、画面を横切る帯（`ShowMapBattleResult`）だけ
        _battleField.SetSubline($"{(_result.PlayerWon ? "勝利" : "敗北")} ・ {_result.Turns}ターン ・ 生存 {_result.PlayerSurvivors}体 ・ 最大連鎖 {_result.MaxEnemyKillsInOneTurn}");
        AppendLog($"[color=#{color.ToHtml(false)}][b]{verdict}[/b][/color]  {_result.Turns}ターン");
        // 第479期: 3D の作戦マップから来た戦闘は、終わりの札（勝敗と「作戦マップへ」）だけ。戦績の表は「詳細」の奥。
        bool leanEnd = Map11Session.HasPendingBattle && Map3DMode.Active;
        int goldBefore = Map11Session.State?.Gold ?? 0;
        if (!leanEnd) SetScoreVisible(true);
        bool returnsToCampaign = CampaignSession.HasPendingEncounter || Map11Session.HasPendingBattle;
        // 第169期。**精算はここ1箇所**。`Map11Session` 側が「戻った1回だけ」に絞っているので、
        // 「最初から」で台本を再生し直しても二度は走らない。
        Map11Session.CompleteBattle(_result.PlayerWon, _result);
        CampaignSession.ClearCarriedBattle();
        CampaignSession.CompleteBattle(_result.PlayerWon);
        if (leanEnd) ShowMapBattleResult(_result, auto: !_map11FlowSmoke);
        Notice(returnsToCampaign
            ? "戦闘終了。結果を持って作戦マップへ戻れます。"
            : "戦闘終了。配置を変えるか、同じ台本をもう一度再生できます。", color);
        if (_map11FlowSmoke)
        {
            GD.Print($"MAP11_BATTLE_DONE won={_result.PlayerWon} turns={_result.Turns}");
            if (leanEnd) await ShotMapBattleEnd();   // 第479期: 絵の口（`--map3d-end-shot=<置き場>`・負けた戦闘と最初の勝った戦闘を 1 枚ずつ）
            GetTree().ChangeSceneToFile(Map11Session.Scene);
        }
        else if (_campaignFlowSmoke)
        {
            CampaignSession.FlowSmokeReturning = true;
            GetTree().ChangeSceneToFile(CampaignSession.CampaignScene);
        }
        else if (_quitAfterPlayback)
        {
            PrintSeats("end");
            GD.Print($"DEMO_SMOKE_COMPLETE events={_eventIndex} turns={_result.Turns} won={_result.PlayerWon}"
                     + $" attackPlays={_attackPlays} maxRun={_attackRunMax} maxRunBy={_attackRunName}"
                     + $" hexMarks={_hexMarksShown} hexBatches={_hexSharePlays} hexHits={_hexShareHits}"
                     + $" poisonSpreads={_poisonSpreadPlays} poisonLeaks={_poisonLeakPlays}"
                     + $" poisonDrains={_poisonDrainPlays} poisonDrainHits={_poisonDrainHits}"
                     + $" poisonVents={_battleField.PoisonVents} poisonBacklashes={_battleField.PoisonBacklashes} poisonRetorts={_battleField.PoisonRetorts}"
                     + $" poisonBites={_battleField.PoisonBites} bloodSips={_battleField.BloodSips} poisonWaves={_battleField.PoisonTickWaves}"
                     + $" shieldShares={_shieldShown.Count} cowedGains={_cowedShown.Count} cowedLost={_cowedLostPlays} cowedAbsorbed={_cowedAbsorbed}"
                     + $" whetLogs={_whetLogs} whetRelayed={_whetRelayedLogs} healBlocked={_healBlockedLogs} reveille={_reveilleLogs}");
            await QuitAfterPresentation();
        }
    }

    /// <summary>第202期（頭なしの門）: 味方の席札。パターン2なら編成画面と同じ名前が並ぶはず。`end` は戦闘中の移動の後。</summary>
    private void PrintSeats(string when) =>
        GD.Print($"DEMO_SEATS {when} " + string.Join(" ", _battleField.Pawns.Values
            .Where(p => p.Team == BattleContext.PlayerTeam && _battleOpening.Any(o => o.InstanceId == p.InstanceId))
            .OrderBy(p => p.InstanceId).Select(p => p.UnitName + "=" + p.SeatText.Replace(" ", ""))));

    // 台本の連撃を先読みする。通常連撃と割り込む反撃連撃は別々に位置を保持し、
    // 最後の一撃のダメージまで出してから帰還する。回数や駒名は決め打ちしない。
    private int? FindComboEnd(int index, BattleEvent attack)
    {
        if (attack.Relayed || _result is null) return null;
        int hits = 1;
        int end = index + 1;
        for (; end < _result.Events.Count; end++)
        {
            BattleEvent next = _result.Events[end];
            if (next.Kind == BattleEventKind.TurnStart) break;
            // 反撃は通常進行へ戻る地点で区切り、次の発動と束ねない。
            // 回復・強化などには Reaction が付かないので、攻撃と着弾だけで判定する。
            if (attack.Reaction && !next.Reaction
                && next.Kind is BattleEventKind.Attack or BattleEventKind.Damage or BattleEventKind.Parry) break;
            if (next.Relayed || (!attack.Reaction && next.Reaction)) continue;
            if (next.Kind is BattleEventKind.Skill or BattleEventKind.Charge) break;
            if (next.Kind != BattleEventKind.Attack) continue;
            if (next.ActorId != attack.ActorId) break;
            hits++;
        }
        return hits > 1 ? end : null;
    }

    // 打撃・ダメージ・自己回復の待ちが積み重ならないよう、ムドの連撃中だけ詰める。
    private bool IsMudoCombo(BattlePawn3D? pawn)
        => pawn?.UnitId == "mudo" && _comboEnds.ContainsKey(pawn);

    private async Task ApplyEvent(BattleEvent e, int eventIndex)
    {
        if (_debuffPlayback?.FinishUtsuBefore.Contains(eventIndex) == true || _mudo.Starts.ContainsKey(eventIndex))
        {
            int rhythmToken = _playToken;
            await _battleField.FinishUtsuMotions();
            if (rhythmToken != _playToken || !_battleMode) return;
        }
        _utsuFastEvent = _utsu.FastEvents.Contains(eventIndex);
        ObserveSekkiEvent(e, eventIndex);
        StartDustBurst(eventIndex);
        _dohaFastEvent = _dohaShares.FastEvents.Contains(eventIndex);
        BattlePawn3D? actor = _battleField.FindPawn(e.ActorId);
        BattlePawn3D? target = _battleField.FindPawn(e.TargetId);
        ObserveRelicCue(e, actor);
        ReadDebuffReadout(e, target);
        if (actor is not null) actor.AnimationSpeed = Math.Max(0.1, _speed);
        if (target is not null) target.AnimationSpeed = Math.Max(0.1, _speed);
        _chiriFastEvent = _chiri.DamageOwners.ContainsKey(eventIndex) || _chiri.FuseHits.Contains(eventIndex);
        if (await PlayHagiEvent(e, eventIndex, actor, target)) return;
        if (await PlayDeathAxis(e, eventIndex, actor, target)) return;
        // 第125期 段2: 拍の境目でだけ画面を変える。**ここでは待たない**（間は下の switch の中だけ）。
        ObserveSomEvent(e, eventIndex);
        EnterBeat(eventIndex, e);
        if (_collectingTurnTicks is { } collecting && collecting.Primary.ContainsKey(eventIndex))
        {
            CollectTurnTick(e, actor, target);
            return;
        }
        _tickDelayBudget = _collectingTurnTicks is not null ? 0
            : _ticks.Budgets.TryGetValue(eventIndex, out double tickBudget) ? tickBudget : null;
        _fireFastEvent = _firePresentation.FastEvents.Contains(eventIndex);
        _misaFastEvent = _misa.FastEvents.Contains(eventIndex);
        _golmFastEvent = _golm.FastEvents.Contains(eventIndex);
        _zanFastEvent = _zan.FastEvents.Contains(eventIndex);
        int hushToken = _playToken;
        if (_chiri.DamageOwners.TryGetValue(eventIndex, out var bombDamage)) _battleField.ShowChiriDamage(bombDamage, target);
        if (await PlayChiri(e, eventIndex, actor, target) || hushToken != _playToken || !_battleMode) return;
        ObserveKubiBell(e, eventIndex, actor);
        if (await PlayDebuffCast(e, eventIndex, actor, target) || hushToken != _playToken || !_battleMode) return;
        if (await PlaySom(e, eventIndex, actor, target) || hushToken != _playToken || !_battleMode) return;
        if (await PlayHush(e, eventIndex, actor, target) || hushToken != _playToken || !_battleMode) return;
        if (await PlayHisaCommand(e, eventIndex, actor, target)) return;
        if (await PlayMarkLoop(e, eventIndex, actor, target)) return;
        if (await PlayZan(e, eventIndex, actor, target)) return;
        if (PlayFireHitSource(e, eventIndex, actor, target)) return;
        _fireFastEvent |= e.Kind == BattleEventKind.Attack && _fireHits.Contacts.ContainsKey(eventIndex);
        if (e.Kind == BattleEventKind.Spring)
        {
            int contactToken = _playToken;
            _battleField.AttackContact = pawn => {
                if (contactToken == _playToken && _battleMode) FireHitContact(eventIndex, pawn);
            };
        }
        if (await PlayMarkRally(e, eventIndex, actor, target)) return;
        if (await PlayShockMark(e, eventIndex, actor, target)) return;
        if (await PlayMisa(e, eventIndex, actor, target)) return;
        if (await PlayGolm(e, actor, target) || hushToken != _playToken || !_battleMode) return;
        if (await PlayFire(e, eventIndex, actor, target)) return;
        if (await PlayEreGift(e, eventIndex, actor, target)) return;
        if (await PlayMovement(e, eventIndex, actor, target)) return;
        if (await PlayThunder(e, eventIndex, actor, target)) return;
        if (await PlayMire(e, eventIndex, actor, target)) return;
        if (await PlayPlank(e, eventIndex, actor, target)) return;
        if (await PlayLili(e, eventIndex, actor, target)) return;
        if (await PlayPoisonAxis(e, eventIndex, actor, target) || hushToken != _playToken || !_battleMode) return;
        if (await PlaySpecial(e, eventIndex, actor, target)) return;
        if (await PlayBeniMio(e, eventIndex, actor, target)) return;
        if (await PlayTickEvent(e, eventIndex, target)) return;
        if (await PlayGatherCast(e, eventIndex, actor, target)) return;
        switch (e.Kind)
        {
            case BattleEventKind.TurnStart:
                _attackRun = 0; _attackRunActor = -1;   // 第178期 (e)。連撃の数え直しはターン境界で
                _battleField.EndGuards();
                _burningSnapshot.Clear();
                _statusEffectSnapshot.Clear();
                _poisonedSnapshot.Clear();
                _statusByPawn.Clear();
                _battleField.SetTurn(e.Turn);
                AppendLog($"\n[color=#efc66a][b]── TURN {e.Turn} ──[/b][/color]");
                await Delay(0.22);
                break;

            case BattleEventKind.StatusSnapshot:
                if (target is not null && e.Text is { } key && e.Amount > 0)
                {
                    target.ReadStatusSnapshot(key, e.Amount);
                    if (key == StatusKeys.LabelOf(StatusKeys.Burn)) _burningSnapshot.Add(target.InstanceId);
                    var effects = _statusEffectSnapshot.GetValueOrDefault(target.InstanceId);
                    if (key == StatusKeys.LabelOf(StatusKeys.Marked)) effects.Marked = e.Amount;
                    if (key == StatusKeys.LabelOf(StatusKeys.Stun)) effects.Stunned = e.Amount;
                    if (key == StatusKeys.LabelOf(StatusKeys.Armor)) effects.Armor = e.Amount;
                    _statusEffectSnapshot[target.InstanceId] = effects;
                    if (key == StatusKeys.LabelOf(StatusKeys.Poison)) _poisonedSnapshot.Add(target.InstanceId);
                    string label = DisplayStatusKey(key);
                    SetDisplayedStatus(target, label, e.Amount);
                }
                break;

            case BattleEventKind.StatSnapshot:
                target?.CommitStatusSnapshot();
                // 各駒の状態一覧の直後。最後の燃焼ダメージを見せてから消火する。
                if (target is not null) target.SetBurning(_burningSnapshot.Contains(target.InstanceId));
                if (target is not null)
                {
                    var effects = _statusEffectSnapshot.GetValueOrDefault(target.InstanceId);
                    target.SetStatusEffects(effects.Marked, effects.Stunned, effects.Armor);
                }
                if (target is not null) target.SetPoisoned(_poisonedSnapshot.Contains(target.InstanceId));
                int attackChange = target is null ? 0 : e.Amount - target.AttackValue;
                target?.SetAttack(e.Amount, e.Pattern);
                _battleField.PlayAttackChangeSound(attackChange);
                break;

            case BattleEventKind.Attack:
            {
                int attackToken = _playToken;
                AttackPattern pattern = e.Pattern ?? AttackPattern.Single;
                IReadOnlyList<BattlePawn3D> impactTargets = FindAttackTargets(eventIndex, e);
                IndexNumbDamage(eventIndex, e);
                if (e.ThrustCharge is not null)
                    impactTargets = ThrustDamageIndices(eventIndex, e)
                        .Select(i => _battleField.FindPawn(_result!.Events[i].TargetId))
                        .OfType<BattlePawn3D>().Distinct().ToArray();
                var shieldShares = FindShieldShares(eventIndex);
                if (_fireHits.Contacts.TryGetValue(eventIndex, out var fireContacts))
                    impactTargets = impactTargets.Concat(fireContacts.Select(c => _battleField.FindPawn(c.Target))
                        .OfType<BattlePawn3D>()).Distinct().ToArray();
                bool insightShown = false;
                impactTargets = SomImpactTargets(e, impactTargets);
                void InsightContact()
                {
                    if (insightShown || attackToken != _playToken || !_battleMode) return;
                    insightShown = true;
                    if (_markRally.Insights.TryGetValue(eventIndex, out var insights))
                        foreach (var cue in insights) _battleField.ShowInsightImpact(cue, impactTargets, _speed);
                }
                _battleField.AttackContact = pawn => {
                    if (attackToken != _playToken || !_battleMode) return;
                    FireHitContact(eventIndex, pawn);
                    SomAttackContact(eventIndex, pawn);
                    InsightContact();
                };
                // 溜めの解放は踏み込み後の着弾で行う。手番外の攻撃では消費しない。
                bool continuingCombo = actor is not null && _comboEnds.ContainsKey(actor);
                _movement.Attacks.TryGetValue(eventIndex, out var movementCue);
                bool misaAttack = _misa.Attacks.Contains(eventIndex) || _markLoop.FeatherAttacks.Contains(eventIndex);
                bool golmAttack = _golm.Attacks.ContainsKey(eventIndex);
                bool flowingAttack = golmAttack || misaAttack || actor?.UnitId is "shiga" or "hagi" or "utsu" || movementCue is not null || actor?.UnitId == "sero"
                    || actor?.UnitId == "basa" && e.Pattern == AttackPattern.Sweep;
                if (e.Reaction && !continuingCombo && !flowingAttack)
                    await _battleField.ShowBonusAttack(actor);
                // 責め苦も位置保持だけを共用する。Attackの回数・連撃の計数は増やさない。
                int? holdEnd = misaAttack || golmAttack || actor?.UnitId is "hagi" or "utsu" ? null : FindComboEnd(eventIndex, e)
                    ?? (actor?.UnitId == "shiga" && _result is not null ? FindTormentEnd(_result.Events, eventIndex) : null);
                if (!continuingCombo && actor is not null && holdEnd is { } comboEnd)
                {
                    _comboEnds[actor] = comboEnd;
                }
                if (actor?.UnitId == "hagi")
                    await PlayHagiAttack(eventIndex, actor, target);
                else if (actor?.UnitId == "utsu")
                    await PlayUtsuAttack(eventIndex, actor, impactTargets);
                else if (golmAttack)
                    await _battleField.PlayGolmImpact(actor, target, e, _golm.Attacks[eventIndex] == GolmArmLabels.Stomp,
                        captureFollows: _golm.CapturingAttacks.Contains(eventIndex));
                else if (misaAttack)
                {
                    // 射出は直前のFeatherで再生済み。通常斬撃を重ねず、接触通知だけ渡す。
                    foreach (var hit in impactTargets) FireHitContact(eventIndex, hit);
                }
                else if (_firePresentation.Attacks.TryGetValue(eventIndex, out var fireAttack))
                    await _battleField.PlayFireAttack(actor, target, impactTargets, fireAttack, _speed);
                else await _battleField.Attack(actor, target, pattern, impactTargets, e.Reaction, e.FriendlyFire,
                    advance: !continuingCombo, holdPosition: actor is not null && _comboEnds.ContainsKey(actor),
                    shieldImpact: shieldShares.Count == 0 ? null :
                        () => _battleField.ShowRangeShield(actor, impactTargets, shieldShares, pattern, _speed),
                    numbPercent: e.NumbPercent ?? 0,
                    thrustCharge: e.ThrustCharge,
                    thrustImpact: pawn => {
                        if (attackToken == _playToken) ApplyThrustDamage(eventIndex, e, pawn);
                    },
                    whipImpact: pawn => {
                        if (attackToken == _playToken) ApplyThrustDamage(eventIndex, e, pawn);
                    }, movementCue: movementCue, arrowStates: _movement.ArrowStates.GetValueOrDefault(eventIndex),
                    attackPower: e.Amount, blastDestination: movementCue?.TargetId == target?.InstanceId
                        ? _movement.BlastDestinations.GetValueOrDefault(eventIndex) : null);
                if (attackToken != _playToken || !_battleMode) return;
                InsightContact();
                foreach (var hit in impactTargets) SomAttackContact(eventIndex, hit);
                // 第178期 自己検査 (e)。**計数だけ**（上の1行が「1発ぶんの絵と音」なので、ここで数える）。
                _attackPlays++;
                _attackRun = e.ActorId == _attackRunActor ? _attackRun + 1 : 1;
                _attackRunActor = e.ActorId ?? -1;
                if (_attackRun > _attackRunMax) { _attackRunMax = _attackRun; _attackRunName = NameOf(e.ActorId); }
                AppendLog($"[color=#{(actor?.Team == 0 ? UiKit.Player : UiKit.Enemy).ToHtml(false)}]{NameOf(e.ActorId)}[/color] → {NameOf(e.TargetId)}  [color=#a9b3a8]{UiKit.PatternLabel(e.Pattern ?? AttackPattern.Single)} {e.Amount}[/color]");
                // 第125期 段2: 手番の外の一撃（棘・仇討ち・軋み）は**流れを一度止める**。
                // **手番の中は詰めてある**（0.16 → 0.14）ので、合計はほぼ動かない（§5-2）。
                if (e.Reaction && !continuingCombo && !IsMudoCombo(actor) && !flowingAttack && actor?.UnitId != "yomi") await Delay(0.24);
                // 標撃ちの光線は既に着弾している。HP表示との間に通常攻撃の待ちを挟まない。
                if (!_markLoop.FeatherAttacks.Contains(eventIndex))
                    await Delay(actor?.UnitId == "yomi" ? 0.045 : flowingAttack ? 0.045 : IsMudoCombo(actor) ? 0.08 : 0.14);

                // 第124期 3-a: 「薙ぎやゾトの全体攻撃は一斉に入ったほうが爽快感ある」への直答。
                // **範囲の巻き込みだけを同時着弾にする。単体は現状のまま**
                // ——単体は1件しか無いので、まとめても絵が変わらない。
                // ハギの薙ぎは各命中の間に返し刃が入る。後続の刈り取りを一括で先取りしない。
                if (actor?.UnitId != "hagi" && pattern != AttackPattern.Single && ApplyLinkedDamageAtOnce(eventIndex, e) > 0)
                {
                    await Delay(0.30);
                    _battleField.EndGuards();
                }
                break;
            }

            case BattleEventKind.Parry:
                if (_batchedDamageIndices.Contains(eventIndex)) break;
                if (_burstDamageIndices.Contains(eventIndex)) break;
                await PlayTormentHit(eventIndex, actor, target);
                if (e.Reaction && actor?.UnitId != "knight_g" && !_markLoop.FeatherHits.Contains(eventIndex) && !_riposteDamage.Contains(eventIndex) && StartsDirectReaction(eventIndex, e))
                {
                    int reactionToken = _playToken;
                    if (actor?.UnitId == "zan" && target is not null && !e.FriendlyFire)
                    {
                        _battleField.ShowVengeance(actor, target, _speed);
                        await Delay(0.18);
                    }
                    else
                    {
                        await _battleField.ShowBonusAttack(actor);
                        _battleField.PlayDirectReactionSound(actor);
                    }
                    if (reactionToken != _playToken || !_battleMode) return;
                }
                ShowParry(e);
                await Delay(_markLoop.FeatherHits.Contains(eventIndex) ? 0.10 : 0.30);
                _battleField.EndGuards();
                break;

            case BattleEventKind.Damage:
                if (_debuff.Costs.Contains(eventIndex) && target is not null) _battleField.ShowDebuffCost(target);
                if (_batchedDamageIndices.Contains(eventIndex) || _burstDamageIndices.Contains(eventIndex))
                {
                    // 数字は同時着弾で先に描くが、HPは元の位置でも同期する。
                    // 間に回復があると、先取りした後続ダメージのHPを回復表示が上書きするため。
                    target?.SetHp(e.HpAfter);
                    break;
                }
                if (e.ShareFromId is not null)
                {
                    await PlayHexShares(eventIndex);
                    break;
                }
                if (e.DeflectFromId is not null)
                {
                    int deflectToken = _playToken;
                    await _battleField.ShowDeflection(actor, _battleField.FindPawn(e.DeflectFromId), target, _speed);
                    if (deflectToken != _playToken || !_battleMode) return;
                    if (e.ThrustCharge is int stacks) _battleField.FindPawn(e.DeflectFromId)?.SetThrustCharge(stacks);
                    ShowDamage(eventIndex, e, actor, target, withSource: false);
                    await Delay(0.10);
                    break;
                }
                // 棘（カド）・仇討ちは PerformAttack を通らず、Reaction 付き Damage から始まる。
                // ヨミのように Reaction 付き Attack を持つ段は上で既にカットイン済みなので二重に出さない。
                if (e.Reaction && actor?.UnitId != "knight_g" && !_markLoop.FeatherHits.Contains(eventIndex) && !_riposteDamage.Contains(eventIndex) && StartsDirectReaction(eventIndex, e))
                {
                    int reactionToken = _playToken;
                    if (actor?.UnitId == "zan" && target is not null && !e.FriendlyFire)
                    {
                        _battleField.ShowVengeance(actor, target, _speed);
                        await Delay(0.18);
                    }
                    else
                    {
                        await _battleField.ShowBonusAttack(actor);
                        _battleField.PlayDirectReactionSound(actor);
                    }
                    if (reactionToken != _playToken || !_battleMode) return;
                }
                await PlayTormentHit(eventIndex, actor, target);
                ShowDamage(eventIndex, e, actor, target);
                await Delay(actor?.UnitId == "hagi" ? 0.025 : _markLoop.FeatherHits.Contains(eventIndex) ? 0.09 : IsMudoCombo(actor) ? 0.10 : 0.16);
                if (!e.Relayed && target?.IsGuarding == true)
                {
                    await Delay(0.10);
                    _battleField.EndGuards();
                }
                break;

            // 第125期 段1・段2 —— 介入が主目標を差し替えた。**この期に台本へ足した唯一の種類。**
            // `ActorId` = 割り込んだ駒 ／ `TargetId` = **本来の標的**なので、
            // 線は「本来の標的 → 割り込んだ駒」に折れる（§5-1 の 4）。
            case BattleEventKind.Intercept:
                if (e.Text == InterceptLabels.RangeShield)
                {
                    if (!_shieldShown.Contains(eventIndex) && actor is not null && target is not null)
                        await _battleField.ShowRangeShield(null, new[] { actor }, new[] { (target, actor) },
                            AttackPattern.All, _speed);
                    break;
                }
                // 標的は引き寄せなので踏み込まない。庇いの各段だけを動かす。
                if (e.Text is InterceptLabels.Guardian or InterceptLabels.ThornGuard
                    or InterceptLabels.RearGuard or InterceptLabels.Martyr)
                    _battleField.Guard(target, actor);
                _battleField.Divert(target, actor, e.Text ?? "介入", UiKit.Gold);
                AppendLog($"  [color=#{UiKit.Gold.ToHtml(false)}][b]{NameOf(e.ActorId)} が {NameOf(e.TargetId)} の前に出た[/b][/color]"
                          + $"  [color=#a9b3a8]（{e.Text ?? "介入"}）[/color]");
                await Delay(0.30);
                break;

            // 第145期 —— 転倒。**付与と消費は別の拍で来る**（付与はターン頭の
            // `ShufflerTrait`、消費は行動順ループの中）ので、2本とも出す。
            // `StatusSnapshot` には一度も載らない（写しは `OnTurnStart` より前に撮る）。
            case BattleEventKind.Stagger:
                target?.SetStatusIcon(StatusKeys.Stagger, e.Text == StaggerLabels.Fell);
                Color fallTint = StatusColor(StatusKeys.LabelOf(StatusKeys.Stagger));
                if (e.Text == StaggerLabels.Fell)
                {
                    _battleField.PlayStatusGainSound(StatusKeys.Stagger);
                    _battleField.StaggerFall(target, fallTint);
                    if (e.ActorId is not null) _battleField.Link(actor, target, fallTint, "引きずり出した");
                    AppendLog($"  [color=#{fallTint.ToHtml(false)}][b]{NameOf(e.TargetId)} は前へ引きずり出されて転んだ[/b][/color]"
                              + $"  [color=#a9b3a8]（次の手番を失う）[/color]{WriterSuffix(e.ActorId, e.TargetId)}");
                    await Delay(0.34);
                }
                else
                {
                    _battleField.StaggerLost(target, fallTint);
                    AppendLog($"  [color=#{fallTint.ToHtml(false)}]{NameOf(e.TargetId)} は転んだまま手番を失った[/color]");
                    await Delay(0.30);
                }
                break;

            // 第146期 段0 —— 痺れ。転倒と同じ形で**付与と消費の2本**を出す。
            // 痺れは転倒と違ってターンをまたぐので `StatusSnapshot` には載る
            // ——欠けていたのは「いつ誰に付けられたか」と「その手番が実際に潰れたか」。
            case BattleEventKind.Stun:
                // 責め苦の自分由来の痺れだけを怖気づきの絵にする。
                if (e.Text == StunLabels.Struck && actor == target && target?.UnitId == "shiga")
                    target.SetFrightened(true);
                // 手番喪失は残量ゼロを意味しない。解除は次の残量通知で読む。
                if (e.Text == StunLabels.Struck) target?.SetStatusIcon(StatusKeys.Stun, true);
                Color stunTint = StatusColor(StatusKeys.LabelOf(StatusKeys.Stun));
                if (e.Text == StunLabels.Struck)
                {
                    if (e.ActorId is not null) _battleField.Link(actor, target, stunTint, "痺れさせた");
                    AppendLog($"  [color=#{stunTint.ToHtml(false)}][b]{NameOf(e.TargetId)} が痺れた[/b][/color]"
                              + $"  [color=#a9b3a8]（次の手番を失う）[/color]{WriterSuffix(e.ActorId, e.TargetId)}");
                    await Delay(0.26);
                }
                else
                {
                    AppendLog($"  [color=#{stunTint.ToHtml(false)}]{NameOf(e.TargetId)} は痺れたまま手番を失った[/color]");
                    await Delay(0.24);
                    target?.SetFrightened(false);
                }
                break;

            // 第147期 —— 混乱。転倒・痺れと同じ形で**付与と発動の2本**を出すが、理由が違う:
            // 混乱した駒は**振る**ので `Attack` は出る——出ないのは「なぜ味方を殴ったのか」のほう。
            // 付与から発動まで何ターンも空きうるので、2本とも無いと因果が画面で繋がらない。
            case BattleEventKind.Confused:
                target?.SetStatusIcon(StatusKeys.Confused, e.Text == ConfusedLabels.Lost);
                Color madTint = StatusColor(StatusKeys.LabelOf(StatusKeys.Confused));
                if (e.Text == ConfusedLabels.Lost)
                {
                    _battleField.PlayStatusGainSound(StatusKeys.Confused);
                    if (e.ActorId is not null) _battleField.Link(actor, target, madTint, "正気を奪った");
                    AppendLog($"  [color=#{madTint.ToHtml(false)}][b]{NameOf(e.TargetId)} は正気を失った[/b][/color]"
                              + $"  [color=#a9b3a8]（次の攻撃を自軍へ向ける）[/color]{WriterSuffix(e.ActorId, e.TargetId)}");
                    await Delay(0.32);
                }
                else
                {
                    AppendLog($"  [color=#{madTint.ToHtml(false)}]{NameOf(e.TargetId)} は自軍へ振った[/color]");
                    await Delay(0.24);
                }
                break;

            // 封じは色と動きで示す。説明文はログにだけ残す。
            case BattleEventKind.Sealed:
                string sealWord = e.Text ?? "封じ";
                Color sealTint = BattlefieldView3D.RuleColor(sealWord);
                if (sealWord == SealedLabels.Hush)
                    await _battleField.ShowHushSeal(target);
                else if (sealWord == SealedLabels.Yoke && _shownYokeIndices.Add(eventIndex))
                    _battleField.ShowYokeSeal(target, e.Amount);
                else if (sealWord == SealedLabels.Drought)
                    _battleField.ShowDroughtSeal(target, e.Amount);
                AppendLog($"  [color=#{sealTint.ToHtml(false)}]{NameOf(e.TargetId)} は{SealLogText(sealWord, e.Amount)}[/color]"
                          + $"  [color=#a9b3a8]（{sealWord}）[/color]");
                break;

            case BattleEventKind.Heal:
                target?.SetHp(e.HpAfter);
                target?.AnimateHeal();
                // 第125期 3-c: 「回復はもっと緑文字ではっきり出したほうが良い」への直答。
                // **ダメージと同じ大きさ・同じ形**で出す（ナラ・ゴルムの還しに効く）。
                _battleField.HealPopup(target, e.Amount);
                // 第124期 3-h: 段2 で載った書き手から線を引く。
                if (actor?.UnitId == "shio" && target is not null)
                    _battleField.ShowShioHealing(actor, target, e.Amount, _speed);
                else _battleField.HealingLight(actor, target, e.Amount);
                AppendLog((DischargePresentation.Cause(_result!.Events, eventIndex) is not null
                              ? $"  [color=#{ThunderFx.Cyan.ToHtml(false)}][放電→回復][/color] " : "  ")
                          + $"[color=#{UiKit.Heal.ToHtml(false)}]＋{e.Amount} 回復[/color] "
                          + $"{NameOf(e.TargetId)}{WriterSuffix(e.ActorId, e.TargetId)}");
                await Delay(IsMudoCombo(actor) && actor == target ? 0.05 : 0.15);
                break;

            case BattleEventKind.Death:
                ShowAkaFallout(eventIndex, target);
                if (target is not null) _battleField.ClearGatherPawn(target);
                target?.SetFrightened(false);
                _battleField.CutWebFor(target);
                _battleField.ClearBindingsFor(target);
                _battleField.PlayDeath(target, eventIndex == _finishSoundIndex);
                if (target is not null && _plankKnockouts.Remove(target.InstanceId))
                {
                    _battleField.PlankImpact(target, 100, _speed);
                    target.PlankKnockout();
                }
                AppendLog($"  [color=#{UiKit.Hurt.ToHtml(false)}][b]{NameOf(e.TargetId)} 撃破[/b][/color]");
                if (!InLiliRite(eventIndex)) await Delay(target?.HagiReaped == true ? 0.045 : MireFollowsDeath(eventIndex, e.TargetId) ? 0.06 : 0.36);
                break;

            case BattleEventKind.Summon:
                if (e.TargetId is { } summonId)
                {
                    UnitDef? def = FindDefByName(e.Text);
                    var opening = new DemoOpening(
                        summonId,
                        e.Team ?? BattleContext.PlayerTeam,
                        def?.Id ?? $"summon-{e.Text}",
                        e.Text ?? "召喚体",
                        e.Slot,
                        e.HpAfter,
                        Math.Max(e.HpAfter, def?.MaxHp ?? e.HpAfter),
                        def?.Attack ?? 0,
                        def?.Pattern ?? AttackPattern.Single,
                        def?.Advances ?? true,
                        def?.Traits,
                        (e.Team ?? BattleContext.PlayerTeam) == BattleContext.PlayerTeam ? _playerShape : FormationShape.X);
                    _openingById[summonId] = opening;
                    _battleField.AddSummon(opening);
                    if (_battleField.FindPawn(summonId) is { } summoned && summoned.UnitId is "wight" or "spore")
                        _battleField.ShowDeathSummon(actor, summoned);
                    else if (e.ActorId is not null)
                        _battleField.Link(actor, _battleField.FindPawn(summonId), UiKit.Violet, "呼んだ");
                }
                AppendLog($"  [color=#{UiKit.Violet.ToHtml(false)}]{e.Text ?? "召喚体"} が出現[/color]"
                          + $"{WriterSuffix(e.ActorId, e.TargetId)}");
                await Delay(0.34);
                break;

            case BattleEventKind.Revive:
                target?.SetFrightened(false);
                if (target is not null)
                {
                    target.SetHp(e.HpAfter);
                    _battleField.MovePawn(target, e.Slot);
                    _battleField.RevivePawn(target);
                    _battleField.SealPawnRevived(target);
                    if (e.Text == BattleContext.SoulRiseText) _battleField.ShowSoulRise(target);
                    else if (e.ActorId is not null) _battleField.Link(actor, target, UiKit.Heal, "繋ぎ直した");
                }
                AppendLog($"  [color=#{UiKit.Heal.ToHtml(false)}]{NameOf(e.TargetId)} が復帰[/color]"
                          + $"{WriterSuffix(e.ActorId, e.TargetId)}");
                await Delay(0.38);
                break;

            case BattleEventKind.StatusDrain:
                if (!_poisonDrainIndices.Contains(eventIndex) && e.Text == StatusKeys.Poison)
                    await PlayPoisonDrain(eventIndex);
                break;

            case BattleEventKind.Cowed:
                if (target is not null)
                {
                    if (e.Text == CowedLabels.Lost)
                    {
                        _cowedLostPlays++;
                        target.PulseCowedLost();
                        await Delay(0.64);
                    }
                    else if (e.Text == CowedLabels.Absorbed) _cowedAbsorbed++;
                    target.SetStatusIcon(StatusKeys.Cowed, false);
                    SetDisplayedStatus(target, DisplayStatusKey(StatusKeys.Cowed), 0);
                }
                break;

            case BattleEventKind.CursePass:
                await PlayDebuffPass(eventIndex);
                break;

            case BattleEventKind.StatusGain:
                ReadUtsuDebuff(e, target);
                if (_debuff.DeliveredDulls.Contains(eventIndex)) break;
                if (e.Text == "dull" && target?.UnitId == "utsu")
                {
                    await Delay(0.08);
                    break;
                }
                if (e.Text == "dull" && e.Amount == 1 && actor?.UnitId == "mudo"
                    && target is not null && actor.Team != target.Team)
                {
                    _battleField.ShowMudoDull(target);
                    AppendLog($"  {NameOf(e.ActorId)} → {NameOf(e.TargetId)}：攻撃 −1");
                    await Delay(0.08);
                    break;
                }
                if (e.Text == StatusKeys.Cowed)
                {
                    await PlayCowedGain(eventIndex);
                    break;
                }
                if (e.Text == StatusKeys.Footing && target is not null)
                {
                    target.AddFooting(e.Amount);
                    _battleField.ShowFooting(target);
                    await Delay(0.20);
                    break;
                }
                if (e.Text == StatusKeys.Grappled && target is not null)
                {
                    _battleField.SetBinding(actor, target, e.Amount > 0);
                    AppendLog($"  {NameOf(e.ActorId)} → {NameOf(e.TargetId)}：{(e.Amount > 0 ? "糸で拘束" : "拘束解除")}");
                    await Delay(e.Amount > 0 ? 0.28 : 0.12);
                    break;
                }
                if (e.Text == StatusKeys.Curse && target is not null)
                {
                    int token = _playToken;
                    if (e.Amount > 0)
                        await _battleField.ShowCurseApplication(actor, target, _speed);
                    if (token != _playToken || !_battleMode) return;
                    target.SetStatusIcon(StatusKeys.Curse, e.Amount > 0);
                    if (e.Amount > 0) _hexMarksShown++;
                    break;
                }
                if (target is not null && e.Text is { } statusKey)
                {
                    bool poisonTransfer = statusKey == StatusKeys.Poison
                        && RauPresentation.IsTransfer(e);
                    if (poisonTransfer && e.Amount > 0)
                    {
                        int token = _playToken;
                        await PlayRauTransfers(e, eventIndex, actor);
                        if (token != _playToken || !_battleMode) return;
                    }
                    if (e.Amount > 0) _battleField.PlayStatusGainSound(statusKey);
                    // 層で鳴った初回付与は重ねず、味方・自分への標はこの音の対象外。
                    if (statusKey == StatusKeys.Marked && e.Amount > 0 && target.MarkLayers == 0
                        && actor is not null && actor.Team != target.Team)
                        _battleField.PlayMarkAdded(target);
                    if (statusKey == StatusKeys.Poison)
                    {
                        target.AddPoisonIconAmount(e.Amount);
                        SetDisplayedStatus(target, DisplayStatusKey(statusKey), target.PoisonIconAmount);
                    }
                    else target.SetStatusIcon(statusKey, e.Amount > 0);
                    if (statusKey == StatusKeys.Burn) target.SetBurning(e.Amount > 0);
                    if (statusKey == StatusKeys.Poison && e.Amount > 0) target.SetPoisoned(true);
                    // 第124期 3-g: 「テロップは出たが効果量が分からない」（ノミ）への直答。
                    // **量を先に、通貨名を次に、書き手は線で出す**——札の中へ駒名を畳むと、
                    // 読みたい量が名前の長さに埋もれる（3-b と同じ理由）。
                    string label = DisplayStatusKey(statusKey);
                    Color tint = StatusColor(label);
                    if (StatusIconArt.KeyOf(statusKey) is null)
                        _battleField.Float(target, $"＋{e.Amount} {label}", tint, e.Amount >= 2);
                    if (!poisonTransfer && !_beniGiftGains.Contains(eventIndex) && e.ActorId is not null && e.ActorId != e.TargetId)
                        _battleField.Link(actor, target, tint, $"{label}を書いた");
                    AppendLog($"  [color=#{tint.ToHtml(false)}]＋{e.Amount} {label}[/color] → {NameOf(e.TargetId)}"
                              + $"{WriterSuffix(e.ActorId, e.TargetId)}");
                }
                await Delay(0.08);
                break;

            case BattleEventKind.Status:
                string statusName = AkaPresentation.Text(e.Text ?? "状態効果");
                Color statusColor = StatusColor(statusName);
                if (!_linkedStatusEventIndices.Contains(eventIndex))
                    _battleField.Float(target, $"[{statusName}] 発動", statusColor);
                AppendLog($"  [color=#{statusColor.ToHtml(false)}][{statusName}] 発動[/color] → {NameOf(e.TargetId)}");
                await Delay(_linkedStatusEventIndices.Contains(eventIndex) ? 0.05 : 0.15);
                break;

            case BattleEventKind.Highlight:
                if (actor?.UnitId == "mudo" && DeferredMudoBursts > 0
                    && _battleField.Pawns.Values.Any(p => p.UnitId == "utsu" && p.Team == actor.Team && p.AttackClipPlaying))
                    MudoBurstPoseConflicts++;
                if (actor?.UnitId == "mudo" && _mudo.Starts.ContainsKey(eventIndex)) _battleField.ShowMudoBurst(actor);
                if (_result is not null && ErePresentation.IsGiftHighlight(_result.Events, eventIndex))
                { AppendLog(e.Text ?? ""); break; }
                // 大鎌の見せ場は絵で伝える。字幕の待ちで連続する振りを切らない。
                if (actor?.UnitId == "hagi") { AppendLog(e.Text ?? ""); break; }
                // 第124期 3-e: 「テロップは1倍速でも読むのが難しい」「『火のそばを見ている』
                // だけではなんのことやら」への直答。**段2 で書き手が載ったので駒に紐づけて出せる。**
                // 中央のバナーは**誰の見せ場か**を前置し、駒の頭上にも札を置く
                // ——中央だけだと、5体のどれの話なのかが画面から引けない。
                // **駒名が本文に既に入っているなら前置しない**——見せ場の文はほとんどが
                // 「{名前} が〜した」なので、素直に前置すると「粛の伝令 — 粛の伝令 が…」になる。
                string cue = AkaPresentation.Text(e.Text ?? "発動");
                string banner = actor is null || cue.Contains(actor.UnitName, StringComparison.Ordinal)
                    ? cue : $"{actor.UnitName} — {cue}";
                _battleField.ShowBanner(banner, UiKit.Gold, 0.92);
                if (actor is not null) _battleField.Link(actor, null, UiKit.Gold, "★ 見せ場");
                AppendLog($"  [color=#{UiKit.Gold.ToHtml(false)}][b]{banner}[/b][/color]");
                // 第125期 3-a: 「ゾトの爆発が全体攻撃に見えない」への直答。
                // **破裂は `Attack` を1件も出さない**（Q0-6）ので同時着弾（3-a・第124期）の
                // 経路に乗らず、`Pattern` が null の `Damage` が人数ぶん並ぶだけだった。
                if (ApplyBurstAtOnce(eventIndex, e) > 0) await Delay(0.34);
                await Delay(0.42);
                actor?.EndAshRelease();
                break;

            case BattleEventKind.Charge:
            {
                // 第125期 3-b: 「ドルガの一撃の重さが表現できていない」への直答。
                // **`Charge` は次の倍率・攻撃型・溜めの名前を全部持っている**
                // （`BattleEventKind.Charge` の明文）ので、予告は台本だけで書ける。
                // 溜めは画面上「何も起きないターン」なので、予告が無いとただの空白になる。
                string forecast = e.Text == AshActionLabels.Hold ? "貯めた血を全体へ放つ準備"
                    : $"次 ×{e.Amount / 100.0:0.#} {UiKit.PatternLabel(e.Pattern ?? AttackPattern.Single)}";
                _battleField.BeginCharge(actor, e.Amount);
                if (e.Text == AshActionLabels.Hold) ShowAkaGather(eventIndex, actor);
                AppendLog($"[color=#{UiKit.Gold.ToHtml(false)}]{NameOf(e.ActorId)} — {e.Text ?? "力を溜める"}"
                          + $"　（{forecast}）[/color]");
                await Delay(0.34);
                break;
            }

            case BattleEventKind.Skill:
            {
                // ススの周期は推測しない。特性が出す溜め・放出の通知に従う。
                if (!e.Reaction && (actor?.UnitId != "susu" || e.Text == AshActionLabels.Release))
                    _battleField.ReleaseChargedSkill(actor);
                if (e.Text == AshActionLabels.Release) actor?.BeginAshRelease();
                // エレの歌は音符と身体の光で伝える。術名のテロップは重ねない。
                if (actor?.UnitId != "ere" && !_debuff.CastSkills.Contains(eventIndex))
                    _battleField.Float(actor, AkaPresentation.Text(e.Text ?? "SKILL"), actor?.UnitId == "susu" ? AkaPresentation.Blood : UiKit.Heal, true);
                AppendLog($"[color=#{UiKit.Heal.ToHtml(false)}]{NameOf(e.ActorId)} — {e.Text ?? "術"}[/color]");
                bool singing = actor?.UnitId == "ere" && _result is not null
                    && ErePresentation.IsSongSkill(_result.Events, eventIndex);
                int songToken = _playToken;
                if (singing) actor!.SetDirgeSinging(true);
                try
                {
                    if (singing) await HoldDirgeSong(songToken, actor!);
                    else await Delay(0.22);
                }
                finally
                {
                    bool sustain = songToken == _playToken && _battleMode && actor?.IdleLoopPlaying == true
                        && _result is not null && ErePresentation.HasFollowingGift(_result.Events, eventIndex, e.ActorId);
                    if (singing && !sustain && GodotObject.IsInstanceValid(actor)) actor!.SetDirgeSinging(false);
                }
                break;
            }

            // 支援拒否の分配と回復拒否を台本から描く。号令単体と叩き起こしはログのみ。
            case BattleEventKind.Whet:
                ReadUtsuDebuff(e, target);
                _whetLogs++;
                if (e.IntendedId is { } via && via != e.TargetId) _whetRelayedLogs++;
                AppendLog(WhetLogText(e));
                if (actor is not null && target is not null
                    && _battleField.ShowShioStrength(actor, target, e, _speed))
                    await Delay(0.14);
                // 一連の終端で束ね、盾から全員へ同時に分岐させる。
                if (e.SupportLast && e.IntendedId != e.TargetId
                    && _battleField.FindPawn(e.IntendedId) is { UnitId: "gald" } relay
                    && _result is not null)
                {
                    var deliveries = _result.Events.Take(eventIndex + 1)
                        .Where(x => x.Kind == BattleEventKind.Whet && x.SupportSeq == e.SupportSeq
                            && x.IntendedId == e.IntendedId)
                        .ToArray();
                    await _battleField.ShowStoicSupport(actor, relay, deliveries, _speed);
                }
                break;

            case BattleEventKind.HealBlocked:
                _healBlockedLogs++;
                if (target is { UnitId: "gald" })
                    await _battleField.ShowStoicSupport(actor, target, Array.Empty<BattleEvent>(), _speed);
                AppendLog($"  [color=#{UiKit.Muted.ToHtml(false)}]{NameOf(e.TargetId)} は回復 {e.Amount} を弾いた（隣へは流れない）[/color]"
                          + WriterSuffix(e.ActorId, e.TargetId));
                break;

            case BattleEventKind.Reveille:
                _reveilleLogs++;
                AppendLog(e.Text == ReveilleLabels.Woken
                    ? $"  [color=#{UiKit.Gold.ToHtml(false)}][b]{NameOf(e.ActorId)} が {NameOf(e.TargetId)} を叩き起こした[/b][/color]"
                    : $"  [color=#{BattlefieldView3D.RuleColor(SealedLabels.Hush).ToHtml(false)}]{NameOf(e.ActorId)} の喝は {NameOf(e.TargetId)} を起こせなかった[/color]"
                      + $"  [color=#a9b3a8]（{e.Text}）[/color]");
                break;
        }
    }

    // スモーク行の計数（表示専用）。号令・支援拒否・叩き起こしのログを書いた件数。
    private int _whetLogs, _whetRelayedLogs, _healBlockedLogs, _reveilleLogs;

    /// <summary>強化の1件をログの1行にする。本来の対象と受け手が違えば「弾いて隣へ流した」と書く。</summary>
    private string WhetLogText(BattleEvent e)
    {
        string route = e.WhetRoute is { } r && (int)r < WhetRoutes.Count ? WhetRoutes.Names[(int)r] : "強化";
        string after = e.AttackAfter is { } a ? $"（攻撃 {a}）" : "";
        string gain = $"[color=#{UiKit.Gold.ToHtml(false)}]攻撃 +{e.Amount}[/color]";
        string head = e.ActorId is null ? route : $"{NameOf(e.ActorId)} の{route}";
        return e.IntendedId is { } intended && intended != e.TargetId
            ? $"  {head} → [color=#{UiKit.Muted.ToHtml(false)}]{NameOf(intended)} が弾いて[/color] {NameOf(e.TargetId)} へ流した  {gain}{after}"
            : $"  {head} → {NameOf(e.TargetId)}  {gain}{after}";
    }

    /// <summary>
    /// 1件のダメージを描く（間は置かない）。<b>本体のループからも、同時着弾（3-a）からも同じ絵を出す</b>
    /// ——2箇所に書くと、範囲攻撃だけ描き方がずれる。
    /// </summary>
    private void ShowDamage(int eventIndex, BattleEvent e, BattlePawn3D? actor, BattlePawn3D? target,
                            bool withSource = true)
    {
        ShowSekkiWrapDamage(eventIndex);
        if (ShowHagiDamage(eventIndex, e, actor, target)) return;
        // 範囲攻撃は着弾を前へ寄せるので、直前の軛も同じ拍へ寄せる。
        if (_result is not null)
        for (int i = eventIndex - 1; i >= 0; i--)
        {
            BattleEvent prior = _result.Events[i];
            if (prior.Kind is BattleEventKind.Damage or BattleEventKind.Parry or BattleEventKind.Attack
                or BattleEventKind.TurnStart or BattleEventKind.Death) break;
            if (prior.Kind != BattleEventKind.Sealed || prior.Text != SealedLabels.Yoke
                || prior.TargetId != e.TargetId || prior.ActorId != e.ActorId) continue;
            if (_shownYokeIndices.Add(i)) _battleField.ShowYokeSeal(target, prior.Amount);
            break;
        }
        target?.SetHp(e.HpAfter);
        if (ShowDustDamage(eventIndex, e)) return;
        bool poison = _statusCauseByDamageIndex.TryGetValue(eventIndex, out string? status)
            && status == StatusKeys.LabelOf(StatusKeys.Poison);
        bool utsuImpact = !poison && actor?.UnitId == "utsu" && _utsu.FastEvents.Contains(eventIndex)
            && !e.Relayed && e.ShareFromId is null && actor != target;
        Vector3? utsuDirection = utsuImpact && target is not null ? target.RestPosition - actor!.RestPosition : null;
        target?.AnimateHit(poison, _numbDamage.GetValueOrDefault(eventIndex, 1f) * (utsuImpact ? 1.35f : 1f), utsuDirection);
        if (actor?.UnitId == "shiga" && e.Pattern == AttackPattern.Sweep && target is not null)
            _battleField.ShowWhipFlash(target, e.Amount, _speed);
        if (e.Amount > 0) _battleField.PlayStatusDamageSound(status);
        // 毒・燃焼などの継続ダメージや自傷では金属の被弾音を鳴らさない。
        if (e.ShareFromId is null && e.Amount > 0 && actor is not null && actor != target
            && !_statusCauseByDamageIndex.ContainsKey(eventIndex))
            _battleField.PlayHitSound(target);
        // 第125期 段2（§5-1 の 5）: **1発が分割されて中継された**ことを線で出す。
        // ゴルムの「耐久している感がない」への直答——中継の段はいままで
        // 「なぜかゴルムが殴られた」としか見えなかった。
        if (e.Relayed && e.ShareFromId is null)
            _battleField.Split(
                _relayVictimByIndex.TryGetValue(eventIndex, out int victimId) ? _battleField.FindPawn(victimId) : null,
                target, e.Amount, "肩代わり", UiKit.Muted);
        (string source, Color sourceColor) = DamageSource(eventIndex, e, actor);
        if (e.ShareFromId is not null) sourceColor = HexMudFx.Tint;
        if (e.DeflectFromId is not null) sourceColor = new Color("ffe3a0");
        _battleField.DamagePopup(target, e.Amount, source, sourceColor, e.Amount >= 25, withSource, poison,
            brittle: e.BrittleExtra > 0);
        if (!poison && e.ShareFromId is null)
            _battleField.Impact(target, sourceColor,
                                _statusCauseByDamageIndex.ContainsKey(eventIndex), e.FriendlyFire && e.DeflectFromId is null);
        AppendLog($"  [color=#{sourceColor.ToHtml(false)}]{source}[/color] → {NameOf(e.TargetId)}  "
                  + $"[color=#{(poison ? UiKit.Poison : UiKit.Hurt).ToHtml(false)}]−{e.Amount}[/color]");
        FireHitDamage(eventIndex, target);
    }

    private void ShowParry(BattleEvent e)
    {
        var defender = _battleField.FindPawn(e.TargetId);
        if (defender is not null) defender.AnimationSpeed = Math.Max(0.1, _speed);
        _battleField.Parry(_battleField.FindPawn(e.ActorId), defender);
        AppendLog($"  [color=#8ce6ff][b]{NameOf(e.TargetId)} が {NameOf(e.ActorId)} の一撃を受け流した[/b]（{e.Amount} を無効化）[/color]");
    }

    /// <summary>
    /// 同時着弾（第124期 3-a）。その一振りに<b>紐づく</b> Damage / Parry をまとめて描き、
    /// 描いた添字を控える。戻り値は描いた件数。
    ///
    /// <para><b>紐づけの規則は <see cref="FindAttackTargets"/> と同じ</b>
    /// （同じ <c>ActorId</c>・同じ <c>Pattern</c>・次の <c>TurnStart</c> か
    /// 同じ駒の次の <c>Attack</c> まで）——**2つの規則を持つと、線を引いた相手と
    /// 数字を出す相手が食い違う。**</para>
    ///
    /// <para><b>台本は1件も並べ替えない。</b> 描く順を前へ寄せるだけで、
    /// <c>Death</c> や <c>StatusGain</c> は今までどおりその後に流れる。</para>
    /// </summary>
    private int ApplyLinkedDamageAtOnce(int attackIndex, BattleEvent attack)
    {
        if (_result is null) return 0;
        int landed = 0;
        for (int i = attackIndex + 1; i < _result.Events.Count; i++)
        {
            if (!CanPreviewViewerEvent(i)) break;
            BattleEvent candidate = _result.Events[i];
            if (candidate.Kind is BattleEventKind.TurnStart or BattleEventKind.HushState) break;
            if (candidate.Kind == BattleEventKind.Attack && candidate.ActorId == attack.ActorId) break;
            if (candidate.Kind is not (BattleEventKind.Damage or BattleEventKind.Parry)) continue;
            if (candidate.DeflectFromId is not null) continue; // 逸らしはマントからの飛行を待つ。
            if (_invertedDamage.Contains(i)) continue;
            if (candidate.ActorId != attack.ActorId || candidate.Pattern != attack.Pattern) continue;
            if (!_batchedDamageIndices.Add(i)) continue;
            if (candidate.Kind == BattleEventKind.Parry) ShowParry(candidate);
            else ShowDamage(i, candidate, _battleField.FindPawn(candidate.ActorId),
                       _battleField.FindPawn(candidate.TargetId),
                       withSource: candidate.TargetId == attack.TargetId);
            landed++;
        }
        return landed;
    }

    /// <summary>
    /// 破裂を「全体に落ちた1発」として描く（第125期 3-a）。戻り値は描いた件数。
    ///
    /// <para><b>ゾトの破裂は <c>Attack</c> を1件も出さない</b>——敵全員・味方全員へ
    /// 1体ずつ <c>ApplyDamage</c> を呼ぶだけなので、台本には <c>Pattern</c> が <c>null</c> の
    /// <c>Damage</c> が人数ぶん並ぶ（Phase 0 Q0-6）。第124期の同時着弾は <c>Attack</c> を起点に
    /// 紐づけるので、この形はどちらの経路にも乗っていなかった。</para>
    ///
    /// <para><b>紐づけは構造だけで決める</b>（文字列は1文字も見ない・`LogKind` の原則）:
    /// その見せ場と<b>同じ書き手</b>の、<b>攻撃型を持たない</b> <c>Damage</c> を、
    /// 次の <c>TurnStart</c> / <c>Attack</c> / <c>Highlight</c> まで拾う。
    /// <b>2体以上に落ちたときだけ</b>「全体」として描く——1体なら普通の一撃と変わらない。</para>
    ///
    /// <para><b>台本は1件も並べ替えない。</b> 描く順を前へ寄せるだけで、
    /// <c>Death</c> や <c>StatusGain</c> は今までどおりその後に流れる。</para>
    /// </summary>
    private int ApplyBurstAtOnce(int highlightIndex, BattleEvent highlight)
    {
        if (_result is null || highlight.ActorId is null) return 0;
        // 責め苦の2発目は個別の鞭。全体攻撃の先取りに吸わせない。
        if (_battleField.FindPawn(highlight.ActorId)?.UnitId == "shiga") return 0;

        var hits = new List<int>();
        for (int i = highlightIndex + 1; i < _result.Events.Count; i++)
        {
            if (!CanPreviewViewerEvent(i)) break;
            BattleEvent candidate = _result.Events[i];
            if (candidate.Kind is BattleEventKind.TurnStart or BattleEventKind.Attack or BattleEventKind.Highlight
                or BattleEventKind.HushState) break;
            if (candidate.Kind is not (BattleEventKind.Damage or BattleEventKind.Parry)) continue;
            if (candidate.ActorId != highlight.ActorId) continue;
            if (_burstDamageIndices.Contains(i)) continue;
            bool bloodRelease = _battleField.FindPawn(highlight.ActorId)?.IsAshReleasing == true;
            if (candidate.Pattern is not null && !(bloodRelease && candidate.Pattern == AttackPattern.All)) continue;
            if (candidate.Relayed || candidate.ShareFromId is not null || candidate.DeflectFromId is not null) continue;
            if (_invertedDamage.Contains(i)) continue;
            hits.Add(i);
        }
        // 灰は敵が最後の1体でも、放つ絵の表示中に着弾まで描く。
        if (hits.Count == 0 || (hits.Count < 2
            && _battleField.FindPawn(highlight.ActorId)?.IsAshReleasing != true)) return 0;

        var sourcePawn = _battleField.FindPawn(highlight.ActorId);
        var hitPawns = hits.Select(i => _battleField.FindPawn(_result.Events[i].TargetId)).OfType<BattlePawn3D>().ToList();
        if (sourcePawn?.UnitId == "susu" && sourcePawn.IsAshReleasing)
            _battleField.ShowBloodRelease(sourcePawn, hitPawns, _speed);
        else _battleField.Burst(sourcePawn, hitPawns, UiKit.Burn);

        int landed = 0;
        foreach (int i in hits)
        {
            if (!_burstDamageIndices.Add(i)) continue;
            BattleEvent damage = _result.Events[i];
            if (damage.Kind == BattleEventKind.Parry) ShowParry(damage);
            else ShowDamage(i, damage, _battleField.FindPawn(damage.ActorId), _battleField.FindPawn(damage.TargetId),
                       withSource: landed == 0);
            landed++;
        }
        return landed;
    }

    /// <summary>同・ログ側の一文。<b>評価の言葉は書かない</b>（起きたことだけ）。</summary>
    private static string SealLogText(string rule, int amount) => rule switch
    {
        SealedLabels.Hush => "ターン外に動けなかった",
        SealedLabels.Drought => $"回復が通らなかった（{amount} 点）",
        SealedLabels.Yoke => $"受けた一撃が 25 で切られた（{amount} 点ぶん）",
        _ => "封じられた",
    };

    /// <summary>
    /// 戦況ログに付ける「誰の仕業か」（第124期 3-h）。<b>書き手が居ないときは何も書かない</b>
    /// ——「盤面」と書くと、書き手が居ないことと書き手が盤面であることの区別が消える。
    /// </summary>
    private string WriterSuffix(int? actorId, int? targetId)
        => actorId is null || actorId == targetId
            ? ""
            : $"  [color=#{UiKit.Faint.ToHtml(false)}]← {NameOf(actorId)}[/color]";

    /// <summary>
    /// 拍を割り当てる前処理（第125期 段2）。<b>台本は1件も並べ替えない。</b>
    ///
    /// <para>規則は3つだけ:</para>
    /// <list type="number">
    /// <item><c>TurnStart</c> が来たら<b>誰の手番でもない時間</b>に戻る（主は居ない）。
    /// `BattleEngine.Run` は <c>EmitTurnStart</c> → <c>TickStatuses</c> → <b><c>OnTurnStart</c> の全駒ループ</b>
    /// → 行動順ループ、の順に走るので、ターン頭の一括（味方 19 体・Q0-5）は全部ここに落ちる。</item>
    /// <item>手番の外<b>ではない</b> <c>Attack</c> / <c>Skill</c> / <c>Charge</c> が来たら、
    /// その <c>ActorId</c> が<b>手番の主</b>になる。</item>
    /// <item><c>Reaction</c>（棘・仇討ち・軋み）・<c>Relayed</c>（巨躯・分かち）・
    /// <c>Intercept</c>（鎖の全段）は<b>手番の外</b>。</item>
    /// </list>
    ///
    /// <para><b>介入だけは攻撃の手前に出る</b>——<c>PerformAttack</c> は
    /// <c>SelectTargetCore</c> を先に呼ぶので、台本では <c>Intercept</c> が <c>Attack</c> より前に来る。
    /// そのままだと「前の駒の手番を止めた」ことになるので、<b>次の <c>Attack</c> を先読みして
    /// 主を先に立てる</b>。</para>
    ///
    /// <para><b>追い打ち（ハギ）はここでも手番の外にならない</b>——<c>OnAnyDeath</c> から
    /// <c>ctx.PerformAttack</c> を直に呼ぶので <c>Reaction</c> が立たず、台本の上では
    /// 普通の一振りと区別が付かない（`Models.cs` の明文。Phase 0 Q0-3 で今も正しいことを確かめた）。
    /// <b>この期では直さない</b>——包むと発火条件に触れる恐れがある（指示書 §0-4）。</para>
    /// </summary>
    private void IndexTimeline(IReadOnlyList<BattleEvent> events)
    {
        _beatByIndex.Clear();
        _shieldShown.Clear();
        _cowedShown.Clear();
        _cowedLostPlays = _cowedAbsorbed = 0;
        _ownerByIndex.Clear();
        _relayVictimByIndex.Clear();
        _shownBeat = Beat.TurnOpen;
        _shownOwner = -1;

        Beat current = Beat.TurnOpen;
        int owner = -1;
        for (int i = 0; i < events.Count; i++)
        {
            BattleEvent e = events[i];
            bool rangeShield = e.Kind == BattleEventKind.Intercept && e.Text == InterceptLabels.RangeShield;
            bool off = e.Reaction && !IsElectricEffectDamage(i)
                || e.Relayed || (e.Kind == BattleEventKind.Intercept && !rangeShield);

            if (e.Kind == BattleEventKind.TurnStart)
            {
                current = Beat.TurnOpen;
                owner = -1;
            }
            else if (e.Kind == BattleEventKind.Intercept && !rangeShield)
            {
                // 介入は標的選択の中＝これから振る駒の手番の入口。主を先に立てる。
                if (NextAttacker(events, i) is { } next) { owner = next; current = Beat.InTurn; }
            }
            else if (!off
                     && e.Kind is BattleEventKind.Attack or BattleEventKind.Skill or BattleEventKind.Charge
                     && e.ActorId is { } actorId)
            {
                owner = actorId;
                current = Beat.InTurn;
            }
            else if ((e.Kind == BattleEventKind.Stagger && e.Text == StaggerLabels.Lost
                      || e.Kind == BattleEventKind.Cowed)
                     && e.TargetId is { } staggeredId)
            {
                // 転倒で潰れた手番には Attack / Skill / Charge が1件も無い。
                // 消費イベント自身を入口にしないと、直前の駒の手番として表示される。
                owner = staggeredId;
                current = Beat.InTurn;
            }

            _beatByIndex.Add(off ? Beat.OffTurn : current);
            _ownerByIndex.Add(owner);

            if (e.Kind == BattleEventKind.Damage && e.Relayed && RelayVictim(events, i) is { } victim)
                _relayVictimByIndex[i] = victim;
        }
    }

    /// <summary>次に振る駒（手番の中の <c>Attack</c> の書き手）。同じターンの中だけを見る。</summary>
    private static int? NextAttacker(IReadOnlyList<BattleEvent> events, int from)
    {
        for (int i = from + 1; i < events.Count; i++)
        {
            BattleEvent e = events[i];
            if (e.Kind == BattleEventKind.TurnStart) return null;
            if (e.Kind != BattleEventKind.Attack) continue;
            return e.Reaction ? null : e.ActorId;
        }
        return null;
    }

    /// <summary>
    /// 中継された段の<b>本来の標的</b>（第125期 段2）。<c>ApplyDamage</c> は肩代わりを
    /// <b>元の駒の HP を引く前に</b>解決するので、台本では<b>中継の段が先・本来の標的が後</b>に来る。
    /// 同じ書き手の、中継でない次の <c>Damage</c> がそれ。
    /// </summary>
    private static int? RelayVictim(IReadOnlyList<BattleEvent> events, int from)
    {
        for (int i = from + 1; i < events.Count; i++)
        {
            BattleEvent e = events[i];
            if (e.Kind is BattleEventKind.TurnStart or BattleEventKind.Attack) return null;
            if (e.Kind != BattleEventKind.Damage || e.Relayed) continue;
            return e.ActorId == events[from].ActorId ? e.TargetId : null;
        }
        return null;
    }

    /// <summary>
    /// 拍の境目でだけ画面を変える（第125期 段2）。<b>ここでは待たない</b>
    /// ——間は `ApplyEvent` の switch の中だけに置く（そうしないと「1件あたりの間」が測れなくなる）。
    /// </summary>
    /// <returns>拍か主が変わったか。</returns>
    private bool EnterBeat(int index, BattleEvent e)
    {
        if (index >= _beatByIndex.Count) return false;
        Beat beat = _beatByIndex[index];
        int owner = _ownerByIndex[index];
        if (beat == _shownBeat && owner == _shownOwner) return false;

        BattlePawn3D? ownerPawn = owner >= 0 ? _battleField.FindPawn(owner) : null;
        Color ownerColor = ownerPawn?.Team == BattleContext.EnemyTeam ? UiKit.Enemy : UiKit.Player;

        switch (beat)
        {
            case Beat.TurnOpen:
                _battleField.SetTurnOwner(null, "▷ ターン頭 —— 誰の手番でもない時間", UiKit.Violet);
                AppendLog($"  [color=#{UiKit.Violet.ToHtml(false)}]▷ ターン頭（誰の手番でもない）[/color]");
                break;

            case Beat.InTurn:
                if (_shownBeat == Beat.OffTurn && owner == _shownOwner)
                {
                    _battleField.EndInterrupt($"▶ 手番: {NameOf(owner)}", ownerColor);
                    AppendLog($"  [color=#{UiKit.Faint.ToHtml(false)}]└ 手番へ戻る[/color]");
                }
                else
                {
                    _battleField.SetTurnOwner(ownerPawn, $"▶ 手番: {NameOf(owner)}", ownerColor);
                    AppendLog($"  [color=#{ownerColor.ToHtml(false)}]▶ {NameOf(owner)} の手番[/color]");
                }
                break;

            case Beat.OffTurn:
                // 主が先に立っていないと「誰の手番を止めたのか」が読めない。
                if (owner != _shownOwner && ownerPawn is not null)
                    _battleField.SetTurnOwner(ownerPawn, $"▶ 手番: {NameOf(owner)}", ownerColor);
                (string kind, Color tint) = OffTurnLabel(e);
                // 介入は駒の合図を `Divert` が出すので、ここでは帯だけにする（札を二重に出さない）。
                _battleField.BeginInterrupt(
                    e.Kind == BattleEventKind.Intercept ? null : _battleField.FindPawn(e.ActorId), kind, tint,
                    markActor: !e.Reaction);
                AppendLog($"  [color=#{tint.ToHtml(false)}]⚡ {kind}[/color]");
                break;
        }

        _shownBeat = beat;
        _shownOwner = owner;
        return true;
    }

    /// <summary>手番の外の種類（第125期 段2）。<b>台本の札だけで決まる。</b></summary>
    private static (string Kind, Color Tint) OffTurnLabel(BattleEvent e)
        => e.Kind == BattleEventKind.Intercept ? ("介入（狙いが逸れた）", UiKit.Gold)
         : e.Relayed ? ("肩代わり（1発が分けられた）", UiKit.Muted)
         : ("追加攻撃（手番へ割り込み）", UiKit.Gold);

    private void IndexStatusDamageEvents(IReadOnlyList<BattleEvent> events)
    {
        _statusCauseByDamageIndex.Clear();
        _linkedStatusEventIndices.Clear();
        for (int i = 0; i < events.Count; i++)
        {
            BattleEvent status = events[i];
            if (status.Kind != BattleEventKind.Status) continue;

            bool linked = false;
            for (int j = i + 1; j < events.Count && j <= i + 12; j++)
            {
                BattleEvent candidate = events[j];
                if (candidate.Kind is BattleEventKind.TurnStart or BattleEventKind.Attack or BattleEventKind.Status)
                    break;
                if (candidate.Kind != BattleEventKind.Damage || candidate.ActorId is not null) continue;
                _statusCauseByDamageIndex[j] = status.Text ?? "状態効果";
                linked = true;
            }
            if (linked) _linkedStatusEventIndices.Add(i);
        }
    }

    private IReadOnlyList<BattlePawn3D> FindAttackTargets(int attackIndex, BattleEvent attack)
    {
        var ids = new HashSet<int>();
        if (attack.TargetId is { } primary) ids.Add(primary);
        if (_result is null) return ids.Select(id => _battleField.FindPawn(id)).OfType<BattlePawn3D>().ToList();

        AttackPattern pattern = attack.Pattern ?? AttackPattern.Single;
        for (int i = attackIndex + 1; i < _result.Events.Count; i++)
        {
            BattleEvent candidate = _result.Events[i];
            if (candidate.Kind == BattleEventKind.TurnStart) break;
            if (candidate.Kind == BattleEventKind.Attack && candidate.ActorId == attack.ActorId) break;
            if (candidate.Kind is BattleEventKind.Damage or BattleEventKind.Parry
                && candidate.ActorId == attack.ActorId
                && candidate.DeflectFromId is null
                && candidate.Pattern == pattern
                && candidate.TargetId is { } targetId)
                ids.Add(targetId);
        }
        return ids.Select(id => _battleField.FindPawn(id)).OfType<BattlePawn3D>().ToList();
    }

    /// <summary>
    /// <see cref="BattleEventKind.Attack"/> を持たず、Damage / Parry から直接始まる追加攻撃か。
    /// 棘の範囲反撃は Reaction 付き Damage が複数並ぶので、先頭にだけカットインを出す。
    /// Death / StatusGain など反撃中に挟まる表示イベントは読み飛ばす。
    /// </summary>
    private bool StartsDirectReaction(int eventIndex, BattleEvent damage)
    {
        if (IsElectricEffectDamage(eventIndex)) return false;
        for (int i = eventIndex - 1; i >= 0; i--)
        {
            BattleEvent previous = _result!.Events[i];
            if (IsElectricEffectDamage(i)) continue;
            if (previous.Kind == BattleEventKind.TurnStart) return true;
            if (previous.Kind == BattleEventKind.Attack)
                return !(previous.Reaction && previous.ActorId == damage.ActorId);
            if (previous.Kind is BattleEventKind.Damage or BattleEventKind.Parry)
                return !(previous.Reaction && previous.ActorId == damage.ActorId);
        }
        return true;
    }

    private (string Label, Color Color) DamageSource(int eventIndex, BattleEvent damage, BattlePawn3D? actor)
    {
        if (DischargePresentation.Cause(_result!.Events, eventIndex) is not null)
            return ($"[放電] {ShortNameOf(damage.ActorId)}", ThunderFx.Cyan);
        if (_statusCauseByDamageIndex.TryGetValue(eventIndex, out string? status))
            return ($"[{status}] 継続", StatusColor(status));
        if (damage.FriendlyFire)
            return ($"[巻込] {ShortNameOf(damage.ActorId)}", UiKit.Violet);
        if (damage.Reaction)
            return ($"[反撃] {ShortNameOf(damage.ActorId)}", UiKit.Gold);
        if (damage.Relayed)
            return ($"[肩代] {ShortNameOf(damage.ActorId)}", UiKit.Muted);
        if (damage.ActorId is null)
            return ("[効果] 盤面", UiKit.Violet);

        string mark = damage.Pattern switch
        {
            AttackPattern.Sweep => "薙",
            AttackPattern.Pierce => "貫",
            AttackPattern.All => "全",
            AttackPattern.Single => "攻",
            // 第124期 3-g: 型を持たない ＝ `PerformAttack` を通っていない＝**特性が直に削った**。
            // 抉り・断ち・なぞり・追い打ち・破裂がここに来る。
            // 「効果」だと盤面由来（毒・燃焼）と区別が付かなかった。
            _ => "特",
        };
        return ($"[{mark}] {ShortNameOf(damage.ActorId)}", AttackColor(actor, damage));
    }

    private static Color AttackColor(BattlePawn3D? actor, BattleEvent e)
        => actor?.UnitId == "susu" ? AkaPresentation.Blood : e.FriendlyFire ? UiKit.Violet : e.Reaction ? UiKit.Gold : actor?.Team == 0 ? UiKit.Player : UiKit.Enemy;

    private static Color StatusColor(string status) => status switch
    {
        "毒" => UiKit.Poison,
        "灰" or "血" => AkaPresentation.Blood,
        // `StatusGain` は `StatusKeys.LabelOf`（「燃」）、`Status` は特性側の文字列（「燃焼」）で来る。
        // **同じ通貨が2つの名前で来る**ので、両方を同じ色に落とす（第124期 3-g）。
        "燃" or "燃焼" => UiKit.Burn,
        "傷" or "深手" => UiKit.Wound,
        "なまり" => UiKit.Muted,
        "強化" => UiKit.Gold,
        _ => UiKit.Violet,
    };

    private string ShortNameOf(int? id)
    {
        string name = NameOf(id);
        return name.Length <= 8 ? name : name[..7] + "…";
    }

    private static string DisplayStatusKey(string key) => key switch
    {
        StatusKeys.Stigma or "聖" => "聖痕",
        StatusKeys.Ash or "灰" or "血" => "血",
        "dull" => "なまり",
        "whet" => "強化",
        _ => StatusKeys.LabelOf(key),
    };

    private string NameOf(int? id)
    {
        if (id is not { } value) return "盤面";
        BattlePawn3D? pawn = _battleField.FindPawn(value);
        return pawn?.UnitName ?? _openingById.GetValueOrDefault(value)?.Name ?? "？";
    }

    private static UnitDef? FindDefByName(string? name)
    {
        if (name is null) return null;
        static IEnumerable<UnitDef> Fields(Type type) => type
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(UnitDef))
            .Select(f => f.GetValue(null))
            .OfType<UnitDef>();
        return Fields(typeof(UnitCatalog)).Concat(Fields(typeof(EnemyCatalog))).FirstOrDefault(d => d.Name == name);
    }

    private void AppendLog(string bbcode)
    {
        _battleLog.AppendText(AkaPresentation.Text(bbcode) + "\n");
    }

    private async Task Delay(double seconds, bool raw = false)
    {
        if (!raw && _chiriFastEvent) return;
        if (!raw && (_hagiFastEvent || _utsuFastEvent)) return;
        if (!raw && _dustChainFastEvent) return;
        if (!raw && _dohaFastEvent) seconds = Math.Min(seconds, 0.04);
        if (!raw && (_fireFastEvent || _misaFastEvent || _zanFastEvent || _golmFastEvent)) return;
        if (!raw && _tickDelayBudget is double budget)
        {
            seconds = Math.Min(seconds, budget);
            _tickDelayBudget = Math.Max(0, budget - seconds);
            if (seconds <= 0) return;
        }
        if (_fastSmoke && !raw)
        {
            await Task.CompletedTask;
            return;
        }
        double duration = raw ? seconds : seconds / Math.Max(0.1, _speed);
        await ToSignal(GetTree().CreateTimer(Math.Max(0.01, duration)), SceneTreeTimer.SignalName.Timeout);
        while (ViewerMode && _paused)
            await ToSignal(GetTree().CreateTimer(0.03), SceneTreeTimer.SignalName.Timeout);
    }

    private void TogglePause()
    {
        if (!_battleMode || !_playing) return;
        _paused = !_paused;
        _battleField.SetSomClock(_paused, _speed);
        _battleField.SetWhipClock(_paused, _speed);
        _battleField.SetTouPowderClock(_paused, _speed);
        _battleField.SetGolmClock(_paused, _speed);
        _battleField.SetGatherClock(_paused, _speed);
        _battleField.SetPoisonClock(_paused, _speed);
        _battleField.SetDeathClock(_paused, _speed);
        _battleField.SetMudoClock(_paused, _speed);
        _pause.Text = _paused ? "再開" : "一時停止";
        Notice(_paused ? "一時停止中" : "再生中", _paused ? UiKit.Gold : UiKit.Player);
    }

    private void SetSpeed(int index)
    {
        _speed = SpeedOf(index);
        _keptSpeed = index;
        _battleField.SetSomClock(_paused, _speed);
        _battleField.SetWhipClock(_paused, _speed);
        _battleField.SetTouPowderClock(_paused, _speed);
        _battleField.SetGolmClock(_paused, _speed);
        _battleField.SetGatherClock(_paused, _speed);
        _battleField.SetPoisonClock(_paused, _speed);
        _battleField.SetDeathClock(_paused, _speed);
        _battleField.SetMudoClock(_paused, _speed);
        _speedPicker.Selected = index;
        Notice($"再生速度 ×{_speed:0.#}", UiKit.Player);
    }

    private void ReplayBattle()
    {
        if (!_battleMode || _result is null) return;
        ++_playToken;
        _eventIndex = 0;
        _statusByPawn.Clear();
        _batchedDamageIndices.Clear();
        _shownYokeIndices.Clear();
        _burstDamageIndices.Clear();
        _shownBeat = Beat.TurnOpen;
        _shownOwner = -1;
        _battleLog.Clear();
        SetBattleLogVisible(false);
        _battleField.BeginBattle(_battleOpening, _battleTitle, _battleStageIndex);
        ApplyViewerRicaStage();
        if (ViewerMode) _battleField.SetSubline("Space：一時停止／再開   1–4：再生速度   Alt／カーソル：詳細   一覧から選択して再生");
        _battleField.SetHushLimits(_result.Events);
        _battleMusic.PlayWave(_battleStageIndex);
        _partyBar.Begin(_battleOpening);
        _partyBar.Sync(_battleField, -1);
        _partyBar.Visible = true;
        SetScoreVisible(false);
        Notice("同じ計算結果を最初から再生します", UiKit.Player);
        BeginPlayback();
    }

    private void ReturnToFormation()
    {
        if (!_battleMode) return;
        EndSekkiWraps();
        ++_playToken;
        _battleMode = false;
        _playing = false;
        _paused = false;
        _result = null;
        _rosterPanel.Visible = true;
        _detailPanel.Visible = true;
        _battlePanel.Visible = false;
        _setupActions.Visible = true;
        _battleActions.Visible = false;
        _stagePicker.Disabled = false;
        _presetPicker.Disabled = false;
        _seed.Editable = true;
        _enemyScaleSettings.Visible = true;
        _battleField.Visible = false;
        _battleField.EndGatherPresentation();
        _battleField.ResetMudoPresentation();
        _battleMusic.Stop();
        _partyBar.Visible = false;
        SetScoreVisible(false);
        _field.Visible = true;
        _field.UpdateFormation(_formation);
        UpdateStageHeader();
        if (_inspected is { } def) ShowUnitDetails(def); else ShowEnemyDetails();
        Notice("編成と配置を変更できます");
    }

    private void ToggleBattleLog() => SetBattleLogVisible(!_battlePanel.Visible);

    private void SetBattleLogVisible(bool visible)
    {
        _battlePanel.Visible = _battleMode && visible;
        _battleLogToggle.Text = visible ? "ログを隠す" : "ログを表示";
    }

    /// <summary>
    /// 戦績パネルの開け閉め（第124期 段1）。<b><c>BattleCore</c> を1行も触らない。</b>
    ///
    /// <para>出す数字は <see cref="BattleResult.TallyByUnit"/> ——判定を1つも通さずに
    /// 「誰が何をしたか」が引ける（Phase 0 Q0-1 / Q0-2）。<b>台本は開戦前に計算済み</b>なので、
    /// この表は再生位置によらず<b>戦闘全体の最終集計</b>である。</para>
    /// </summary>
    private void ToggleScore() => SetScoreVisible(!_scorePanel.Visible);

    private void SetScoreVisible(bool visible)
    {
        if (visible && _result is not null)
        {
            _scorePanel.Render(
                _result,
                _battleOpening,
                $"{_battleTitle} ・ seed {(int)_seed.Value} ・ "
                + (_battleEnemyScale is { } scale ? $"敵 HP{scale.HpPercent}% / 攻{scale.AtkPercent}% ・ " : "")
                + $"{_result.Turns}ターン ・ {(_result.PlayerWon ? "勝利" : "敗北")}"
                + $"（生存 {_result.PlayerSurvivors}体）。"
                + "台本は開戦前に計算済み。この表は戦闘全体の最終集計で、再生位置によらない。",
                RelicScoreLines());   // 第455期 §1-3: 表の下にレリックの行
        }
        _scorePanel.Visible = visible && _result is not null;
        if (_partyBar is not null && _battleMode) _partyBar.Visible = !_scorePanel.Visible;
        _score.Text = _scorePanel.Visible ? "戦績を閉じる (T)" : "戦績 (T)";
    }

    /// <summary>
    /// 作戦マップへ。<b>第169期から既定は検証用マップ 1-1</b>（<c>Map11Main.tscn</c>）。
    /// 既存の自由移動の作戦マップ（<c>CampaignMain.tscn</c>）から接敵して来たときだけ
    /// そちらへ戻す——戻り先は入場時（<c>_Ready</c>）に決めてあり、
    /// 戦闘の勝敗で <c>HasPendingEncounter</c> が落ちても揺れない。
    /// </summary>
    private static string StagePickText() => Map11Session.PickText;

    private void GoToCampaign()
    {
        ++_playToken;
        GetTree().ChangeSceneToFile(_returnScene);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (ViewerMode) return;
        if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;
        if (!_battleMode) return;
        switch (key.Keycode)
        {
            case Key.Space:
                TogglePause();
                break;
            case Key.Key1:
                SetSpeed(0);
                break;
            case Key.Key2:
                SetSpeed(1);
                break;
            case Key.Key3:
                SetSpeed(2);
                break;
            case Key.Key4:
                SetSpeed(3);
                break;
            case Key.T:
                ToggleScore();
                break;
            case Key.Escape:
                if (_scorePanel.Visible) SetScoreVisible(false); else ReturnToFormation();
                break;
            default:
                return;
        }
        AcceptEvent();
    }
}
