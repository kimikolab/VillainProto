using BattleCore;
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// =====================================================================================
// 編成の札の部品（第483期 → 第484期に作り替えた）。**描くだけ・押された場所を答えるだけ**——判定は 1 つも持たない。
//   FormBoard      隊の 5 席の台（戦闘・会戦の台と同じ並び: 味方は左・前列が右側）。関係は矢印で出す（誰から誰へ・語・線の形で種類・「活きる」の印）。
//                  席を赤・緑で塗らない——駒を持ったとき、置ける席は同じ淡い色で光るだけ
//   FormFaces      顔の丸と名前の並び（手札）。枚数に合わせて顔を小さくして収める。関係のある駒は縁が光る
//   FormSquadList  隊の一覧（1 隊 1 行・5 体の顔を席の順に・空席は空の丸）
//   FormCallCards  仲間を呼ぶ候補の縦長のカード（立ち絵の上半身・名前・軸の印・値段）
//   FormPortrait   立ち絵（顔の位置で切り出す）
// =====================================================================================

/// <summary>隊の 5 席の台。席に顔・HP の棒・☆・レリックの印。関係は矢印。</summary>
public partial class FormBoard : Control
{
    public readonly record struct Seat(int Slot, UnitDef Def, int Hp, int Max, bool Alive, int Star, bool Relic, bool Ghost = false, bool Lit = false);

    internal const float Face = 62, StepX = 160, StepY = 94, Top = 18;
    private static readonly (int Col, int Row)[] Grid = { (0, 0), (0, 2), (1, 1), (2, 0), (2, 2) };
    /// <summary>矢印の墨（種類は線の形で分ける——色では分けない）。</summary>
    internal static readonly Color Ink = Color.FromHtml("#e4ded2");
    /// <summary>「活きる」の印（上向きの三角）と、使う駒の顔が光る色。</summary>
    internal static readonly Color AliveColor = Color.FromHtml("#f1c96b");
    /// <summary>駒を持ったとき、置ける席が光る色（どの席も同じ）。</summary>
    internal static readonly Color PlaceColor = Color.FromHtml("#9fd8ea");

    private readonly Color _tint;
    private List<Seat> _seats = new();
    private List<Map11Carry.Flow> _flows = new();
    private int _focus = -1, _held = -1;
    private bool _open, _placing, _labelsAll;
    private float _beat, _flashAt = -10;
    private HashSet<int> _flash = new();
    private List<(Row Row, string Word)> _rowMarks = new();
    private readonly List<UnitFaceIcon> _faces = new();
    private readonly Control _over = new() { MouseFilter = MouseFilterEnum.Ignore };
    private readonly List<(string Text, Rect2 Rect)> _labels = new();
    private readonly List<Arrow> _arrows = new();

    /// <summary>描いた矢印 1 本（同じ向き・同じ種類の線はまとめる）。検査が読む。</summary>
    internal readonly record struct Arrow(int From, int To, Map11Carry.Kind Kind, string Text, bool Bold, bool Alive, bool Conditional);

    public FormBoard(Color tint)
    {
        _tint = tint;
        CustomMinimumSize = new Vector2(StepX * 2 + Face + 34, Top + StepY * 2 + Face + 40);
        SizeFlagsVertical = SizeFlags.ShrinkCenter;
        MouseFilter = MouseFilterEnum.Stop;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        _over.SetAnchorsPreset(LayoutPreset.FullRect);
        _over.Draw += DrawOver;
        AddChild(_over);
    }

    internal IReadOnlyList<Map11Carry.Flow> Flows => _flows;
    internal IReadOnlyList<Arrow> Arrows => _arrows;
    internal int Focus => _focus;
    internal bool Placing => _placing;
    /// <summary>このフレームに描いた矢印の語の四角（この部品の中の座標・検査が席と顔との重なりを見る）。</summary>
    internal IReadOnlyList<(string Text, Rect2 Rect)> Labels => _labels;
    internal IReadOnlyList<(Row Row, string Word)> RowMarks => _rowMarks;
    internal bool Flashing(int slot) => _flash.Contains(slot);
    /// <summary>席の床の色（検査が「赤・緑で塗っていない」を見る）: 置ける席の光は 1 色だけ。</summary>
    internal static Color[] SeatFills => new[] { PlaceColor };

    internal Vector2 Centre(int slot)
    {
        var (col, row) = Grid[Math.Clamp(slot, 0, Grid.Length - 1)];
        return new Vector2(Size.X - 17 - Face / 2 - col * StepX, Top + 12 + Face / 2 + row * StepY);
    }

    /// <summary>席の床の四角（この部品の中の座標）。</summary>
    internal Rect2 Tile(int slot)
    {
        Vector2 c = Centre(slot);
        return new Rect2(c - new Vector2(Face / 2 + 7, Face / 2 + 7), new Vector2(Face + 14, Face + 26));
    }

    /// <summary>その場所にある席（無ければ −1）。</summary>
    internal int SlotAt(Vector2 local)
    {
        for (int slot = 0; slot < Grid.Length; slot++)
            if (Tile(slot).Grow(4).HasPoint(local)) return slot;
        return -1;
    }

    /// <summary>席の画面の四角（層の座標・検査と遊ぶ口が押す場所）。</summary>
    internal Rect2 SeatRect(int slot) { Rect2 t = Tile(slot); return new Rect2(GlobalPosition + t.Position, t.Size); }

    /// <summary>
    /// 中身を入れる。<paramref name="flows"/> は出す矢印（置いた後の並びのもの）・<paramref name="focus"/> はその席に触れる矢印だけを濃くする席（−1 ＝ 全部薄い）。
    /// <paramref name="placing"/> は駒を持っている（置ける席が同じ淡い色で光る）・<paramref name="held"/> は持っている駒の元の席。
    /// </summary>
    internal void Set(List<Seat> seats, List<Map11Carry.Flow> flows, int focus, int held, bool open, bool placing, List<(Row, string)> rowMarks, bool labelsAll = false)
    {
        _seats = seats; _flows = flows; _focus = focus; _held = held; _open = open; _placing = placing; _rowMarks = rowMarks; _labelsAll = labelsAll;
        foreach (UnitFaceIcon f in _faces) { RemoveChild(f); f.QueueFree(); }
        _faces.Clear();
        foreach (Seat s in seats)
        {
            var face = new UnitFaceIcon { CustomMinimumSize = new Vector2(Face, Face), Size = new Vector2(Face, Face), MouseFilter = MouseFilterEnum.Ignore };
            face.SetUnit(s.Def);
            face.TooltipText = "";
            face.Modulate = !s.Alive ? new Color(0.28f, 0.28f, 0.30f) : s.Ghost ? new Color(1f, 1f, 1f, 0.62f) : s.Slot == held ? new Color(1f, 1f, 1f, 0.55f) : Colors.White;
            AddChild(face);
            _faces.Add(face);
        }
        MoveChild(_over, -1);
        Place();
        Rebuild();
        QueueRedraw();
        _over.QueueRedraw();
    }

    /// <summary>「活きる」矢印の、使う駒の顔を 1 回光らせる（矢印が替わったときに呼ぶ）。</summary>
    internal void FlashUsers(float clock)
    {
        _flash = _flows.Where(f => f.Alive && (_focus < 0 || f.From == _focus || f.To == _focus)).SelectMany(f => f.UsedBy).ToHashSet();
        _flashAt = clock;
        _over.QueueRedraw();
    }

    /// <summary>毎フレーム: 置ける席の光の脈と、顔の光の消え方。</summary>
    internal void Beat(float clock)
    {
        bool live = _placing || clock - _flashAt < 1.0f;
        _beat = clock;
        if (!live) return;
        QueueRedraw();
        _over.QueueRedraw();
    }

    private void Place()
    {
        for (int i = 0; i < _faces.Count && i < _seats.Count; i++)
            _faces[i].Position = Centre(_seats[i].Slot) - new Vector2(Face, Face) / 2;
    }

    public override void _Notification(int what)
    {
        if (what == NotificationResized) { Place(); Rebuild(); QueueRedraw(); _over.QueueRedraw(); }
    }

    /// <summary>矢印をまとめ直す: 同じ向き・同じ種類の線は 1 本に（語は 2 つまで並べ、残りは「＋n」）。</summary>
    private void Rebuild()
    {
        _arrows.Clear();
        foreach (var g in _flows.GroupBy(f => (f.From, f.To, f.Kind)).OrderBy(g => g.Key.From).ThenBy(g => g.Key.To).ThenBy(g => g.Key.Kind))
        {
            var words = g.Select(f => f.Word).Distinct().ToList();
            string text = words[0] + (words.Count > 1 ? $"＋{words.Count - 1}" : "");   // 語は 1 つ（同じ向き・同じ種類の残りは「＋n」——席のあいだに収まる幅にする）
            bool bold = _labelsAll || (_focus >= 0 && (g.Key.From == _focus || g.Key.To == _focus));
            _arrows.Add(new Arrow(g.Key.From, g.Key.To, g.Key.Kind, text, bold, g.Any(f => f.Alive), g.All(f => f.Conditional)));
        }
    }

    public override void _Draw()
    {
        Font font = SeatLinks.LabelFont;
        float pulse = 0.5f + 0.5f * Mathf.Sin(_beat * 5f);
        // 列の札（後衛・中衛・前衛）。列で変わる特性の駒を持っているあいだ、効く列に小さな印と語。
        foreach (var (row, col, name) in new[] { (Row.Back, 2, "後衛"), (Row.Mid, 1, "中衛"), (Row.Front, 0, "前衛") })
        {
            float x = Size.X - 17 - Face / 2 - col * StepX;
            var marks = _rowMarks.Where(m => m.Row == row).Select(m => m.Word).ToList();
            string text = marks.Count > 0 ? $"{name}　▲{string.Join("・", marks)}" : name;
            DrawString(font, new Vector2(x - 80, 13), text, HorizontalAlignment.Center, 160, 13, marks.Count > 0 ? AliveColor : new Color(0.72f, 0.75f, 0.74f));
        }
        for (int slot = 0; slot < Grid.Length; slot++)
        {
            Rect2 tile = Tile(slot);
            bool empty = _seats.All(s => s.Slot != slot || s.Ghost);
            DrawRect(tile, new Color(_tint.R * 0.22f, _tint.G * 0.22f, _tint.B * 0.22f, empty ? (_open ? 0.42f : 0.22f) : 0.85f));
            DrawRect(tile, new Color(_tint.R, _tint.G, _tint.B, empty ? (_open ? 0.38f : 0.14f) : 0.45f), false, empty ? 1f : 1.5f);
            if (_seats.All(s => s.Slot != slot))
                DrawString(font, new Vector2(tile.Position.X, tile.GetCenter().Y + 5), FormationRules.SeatNames[slot], HorizontalAlignment.Center, tile.Size.X, 14, new Color(_tint.R, _tint.G, _tint.B, _open ? 0.55f : 0.25f));
            // 駒を持っているあいだ: 置ける席はどれも同じ淡い色で光る（良し悪しでは塗らない）。
            if (_placing && _open) DrawRect(tile, new Color(PlaceColor.R, PlaceColor.G, PlaceColor.B, 0.16f + 0.14f * pulse));
        }
        foreach (Seat s in _seats)
        {
            Vector2 c = Centre(s.Slot);
            var bar = new Rect2(c.X - Face / 2, c.Y + Face / 2 + 4, Face, 6);
            DrawRect(bar, new Color(0, 0, 0, 0.6f));
            if (s.Alive) DrawRect(new Rect2(bar.Position, new Vector2(bar.Size.X * Mathf.Clamp((float)s.Hp / Math.Max(1, s.Max), 0, 1), bar.Size.Y)), Color.FromHtml("#71d7a1"));
            if (s.Star > 0)
                DrawString(font, new Vector2(c.X - Face / 2, c.Y + Face / 2 + 23), new string('★', s.Star), HorizontalAlignment.Left, -1, 12, s.Alive ? Color.FromHtml("#ffd874") : new Color(0.5f, 0.5f, 0.5f));
        }
    }

    /// <summary>顔の上に描くもの: 置ける席の縁・矢印と語・「活きる」の印・光る顔・レリックの印。</summary>
    private void DrawOver()
    {
        Font font = SeatLinks.LabelFont;
        float pulse = 0.5f + 0.5f * Mathf.Sin(_beat * 5f);
        _labels.Clear();
        if (_placing && _open)
            for (int slot = 0; slot < Grid.Length; slot++)
                _over.DrawRect(Tile(slot), new Color(PlaceColor.R, PlaceColor.G, PlaceColor.B, 0.65f + 0.35f * pulse), false, 2f);
        if (_held >= 0) _over.DrawRect(Tile(_held).Grow(1), new Color(1f, 0.90f, 0.62f, 0.9f), false, 2.5f);
        if (_focus >= 0 && _placing) _over.DrawRect(Tile(_focus).Grow(2), new Color(PlaceColor.R, PlaceColor.G, PlaceColor.B, 0.95f), false, 2.5f);
        foreach (Seat s in _seats)
        {
            Vector2 c = Centre(s.Slot);
            if (s.Relic)
            {
                Vector2 g = c + new Vector2(-Face / 2 + 7, -Face / 2 + 7);
                var gem = new[] { g + new Vector2(0, -9), g + new Vector2(8, 0), g + new Vector2(0, 9), g + new Vector2(-8, 0) };
                _over.DrawColoredPolygon(gem, Color.FromHtml("#ffd24a"));
                _over.DrawPolyline(gem.Append(gem[0]).ToArray(), Color.FromHtml("#5a3d05"), 1.5f, true);
            }
            // 関係のある駒（手札の駒を選んでいるとき）: 顔の縁が光る。
            if (s.Lit) _over.DrawArc(c, Face / 2 + 3, 0, Mathf.Tau, 40, new Color(PlaceColor.R, PlaceColor.G, PlaceColor.B, 0.9f), 2.5f, true);
            // 「活きる」矢印の、使う駒の顔が 1 回光る。
            float age = _beat - _flashAt;
            if (_flash.Contains(s.Slot) && age is >= 0 and < 0.9f)
                _over.DrawArc(c, Face / 2 + 4 + age * 10, 0, Mathf.Tau, 40, new Color(AliveColor.R, AliveColor.G, AliveColor.B, 1f - age / 0.9f), 4f, true);
        }

        // ---- 矢印: 同じ 2 席のあいだに何本もあるときは、横へずらして並べる ----
        var tags = new List<(string Text, Rect2 Box, bool Alive)>();
        foreach (var pair in _arrows.GroupBy(a => (Math.Min(a.From, a.To), Math.Max(a.From, a.To))))
        {
            var list = pair.ToList();
            Vector2 pa = Centre(pair.Key.Item1), pb = Centre(pair.Key.Item2);
            Vector2 dir = (pb - pa).Normalized(), side = new Vector2(-dir.Y, dir.X);
            for (int i = 0; i < list.Count; i++)
            {
                Arrow a = list[i];
                float off = (i - (list.Count - 1) / 2f) * 11f;
                Vector2 from = Centre(a.From) + side * off, to = Centre(a.To) + side * off;
                Vector2 d = (to - from).Normalized();
                Vector2 p0 = from + d * (Face / 2 + 5), p1 = to - d * (Face / 2 + 9);
                float alpha = a.Bold ? 0.96f : 0.26f, width = a.Bold ? 3f : 1.5f;
                var ink = new Color(Ink.R, Ink.G, Ink.B, alpha);
                // 線の形で種類を分ける: 守る・強める ＝ 実線 ／ 渡す ＝ 破線 ／ 奪う ＝ 点線。
                switch (a.Kind)
                {
                    case Map11Carry.Kind.Give: _over.DrawDashedLine(p0, p1, ink, width, 10f, true, true); break;
                    case Map11Carry.Kind.Take: _over.DrawDashedLine(p0, p1, ink, width, 3.5f, true, true); break;
                    default: _over.DrawLine(p0, p1, ink, width, true); break;
                }
                Vector2 n = new(-d.Y, d.X);
                _over.DrawColoredPolygon(new[] { p1 + d * 9, p1 - d * 3 + n * 6, p1 - d * 3 - n * 6 }, ink);
                // 届いた先（か同じ隊）が、運ばれたものを使う: 矢印の先に上向きの三角。
                if (a.Alive)
                {
                    Vector2 m = p1 - d * 16 + n * 13;
                    var tri = new[] { m + new Vector2(0, -8), m + new Vector2(7, 5), m + new Vector2(-7, 5) };
                    _over.DrawColoredPolygon(tri, new Color(AliveColor.R, AliveColor.G, AliveColor.B, a.Bold ? 1f : 0.5f));
                    if (a.Bold) _over.DrawPolyline(tri.Append(tri[0]).ToArray(), Color.FromHtml("#3a2a05"), 1.2f, true);
                }
                if (!a.Bold) continue;
                // 語は 2 席の真ん中に（同じ 2 席に濃い矢印が何本もあれば、縦に積む）。
                int bolds = list.Count(x => x.Bold), k = list.Take(i).Count(x => x.Bold);
                Vector2 mid = (pa + pb) / 2 + new Vector2(0, (k - (bolds - 1) / 2f) * 20f);
                float w = font.GetStringSize(a.Text, HorizontalAlignment.Left, -1, 12).X + 8;
                var box = new Rect2(mid.X - w / 2, mid.Y - 9, w, 18);
                _labels.Add((a.Text, box));
                tags.Add((a.Text, box, a.Alive));
            }
        }
        // 語は最後にまとめて描く（後から引く線が、先の語の上を通らないように）。
        foreach (var (text, box, alive) in tags)
        {
            _over.DrawRect(box, new Color(0.04f, 0.05f, 0.07f, 1f));
            _over.DrawRect(box, alive ? AliveColor : new Color(Ink.R, Ink.G, Ink.B, 0.7f), false, 1f);
            _over.DrawString(font, new Vector2(box.Position.X, box.Position.Y + 13), text, HorizontalAlignment.Center, box.Size.X, 12, alive ? AliveColor.Lightened(0.2f) : Ink);
        }
    }
}

/// <summary>顔の丸と名前の並び（手札）。枚数に合わせて顔を小さくして、入れ物に収める。</summary>
public partial class FormFaces : Control
{
    /// <summary>札 1 枚。<c>Lit</c> は関係のある駒（縁が光る）。</summary>
    public readonly record struct Card(UnitDef Def, string Name, bool Dark, bool Held, int Star, bool Relic, bool Lit, string Role = "", Color RoleColor = default, string RoleTip = "");

    private static readonly float[] FaceSizes = { 58, 52, 46, 40, 34, 28 };
    private List<Card> _cards = new();
    private readonly List<UnitFaceIcon> _faces = new();
    private readonly Control _over = new() { MouseFilter = MouseFilterEnum.Ignore };
    private float _face = 58, _cellW = 70, _cellH = 76;
    private int _cols = 1;
    internal float MaxFace = 58;

    public FormFaces()
    {
        MouseFilter = MouseFilterEnum.Stop;
        ClipContents = true;
        _over.SetAnchorsPreset(LayoutPreset.FullRect);
        _over.Draw += DrawOver;
        AddChild(_over);
    }

    internal int Count => _cards.Count;
    internal float FaceSize => _face;
    internal int LitCount => _cards.Count(c => c.Lit);
    /// <summary>並べた札が全部、入れ物の中に収まっているか（検査が読む）。</summary>
    internal bool Fits => _cards.Count == 0 || Cell(_cards.Count - 1).End.Y <= Size.Y + 0.5f;

    private (float Face, Vector2 Cell, int Cols, int Rows) Layout(int count)
    {
        (float, Vector2, int, int) last = default;
        foreach (float face in FaceSizes.Where(f => f <= MaxFace))
        {
            var cell = new Vector2(face + 12, face + (face >= 40 ? 17 : 13));
            int cols = Math.Max(1, (int)(Size.X / cell.X)), rows = Math.Max(1, (int)(Size.Y / cell.Y));
            last = (face, cell, cols, rows);
            if (cols * rows >= count) return last;
        }
        return last;
    }

    internal Rect2 Cell(int index) => new(index % _cols * _cellW, index / _cols * _cellH, _cellW, _cellH);
    /// <summary>札の画面の四角（層の座標）。</summary>
    internal Rect2 CardRect(int index) { Rect2 c = Cell(index); return new Rect2(GlobalPosition + c.Position, c.Size); }

    internal int IndexAt(Vector2 local)
    {
        for (int i = 0; i < _cards.Count; i++)
            if (Cell(i).HasPoint(local)) return i;
        return -1;
    }

    internal void Set(List<Card> cards)
    {
        _cards = cards;
        foreach (UnitFaceIcon f in _faces) { RemoveChild(f); f.QueueFree(); }
        _faces.Clear();
        foreach (Card c in cards)
        {
            var face = new UnitFaceIcon { MouseFilter = MouseFilterEnum.Ignore };
            face.SetUnit(c.Def);
            face.TooltipText = "";
            face.Modulate = c.Dark ? new Color(0.30f, 0.30f, 0.33f) : Colors.White;
            AddChild(face);
            _faces.Add(face);
        }
        MoveChild(_over, -1);
        Place();
    }

    private void Place()
    {
        var (face, cell, cols, _) = Layout(_cards.Count);
        _face = face; _cellW = cell.X; _cellH = cell.Y; _cols = cols;
        for (int i = 0; i < _faces.Count; i++)
        {
            Rect2 c = Cell(i);
            _faces[i].CustomMinimumSize = _faces[i].Size = new Vector2(_face, _face);
            _faces[i].Position = c.Position + new Vector2((_cellW - _face) / 2, 2);
        }
        QueueRedraw();
        _over.QueueRedraw();
    }

    public override void _Notification(int what)
    {
        if (what == NotificationResized) Place();
    }

    /// <summary>役割の印の四角（この部品の中の座標）。</summary>
    internal Rect2 RoleBox(int i)
    {
        Rect2 cell = Cell(i);
        float side = _face >= 46 ? 16 : _face >= 34 ? 13 : 11;
        Vector2 centre = cell.Position + new Vector2(_cellW / 2, 2 + _face / 2);
        return new Rect2(centre + new Vector2(_face / 2 - side + 2, -_face / 2 - 1), new Vector2(side, side));
    }
    internal string RoleOfCard(int i) => i >= 0 && i < _cards.Count ? _cards[i].Role : "";

    /// <summary>印に触れると語が出る。</summary>
    public override string _GetTooltip(Vector2 atPosition)
    {
        for (int i = 0; i < _cards.Count; i++)
            if (_cards[i].Role.Length > 0 && RoleBox(i).Grow(3).HasPoint(atPosition)) return _cards[i].RoleTip;
        return "";
    }

    private void DrawOver()
    {
        Font font = SeatLinks.LabelFont;
        int nameSize = _face >= 46 ? 12 : _face >= 34 ? 10 : 9;
        for (int i = 0; i < _cards.Count; i++)
        {
            Card c = _cards[i];
            Rect2 cell = Cell(i);
            Vector2 centre = cell.Position + new Vector2(_cellW / 2, 2 + _face / 2);
            if (c.Lit) _over.DrawArc(centre, _face / 2 + 2, 0, Mathf.Tau, 40, new Color(FormBoard.PlaceColor.R, FormBoard.PlaceColor.G, FormBoard.PlaceColor.B, 0.95f), 3f, true);
            if (c.Held) _over.DrawArc(centre, _face / 2 + 2, 0, Mathf.Tau, 40, new Color(1f, 0.90f, 0.62f), 3f, true);
            Color ink = c.Dark ? new Color(0.55f, 0.55f, 0.58f) : c.Held ? new Color(1f, 0.93f, 0.7f) : c.Lit ? FormBoard.PlaceColor.Lightened(0.3f) : UiKit.Ink;
            _over.DrawString(font, new Vector2(cell.Position.X, cell.Position.Y + _face + 2 + nameSize), c.Name, HorizontalAlignment.Center, _cellW, nameSize, ink);
            if (c.Star > 1)
                _over.DrawString(font, new Vector2(cell.Position.X + (_cellW - _face) / 2 - 1, cell.Position.Y + _face + 1), new string('★', c.Star), HorizontalAlignment.Left, -1, 10, Color.FromHtml("#ffd874"));
            if (c.Relic)
            {
                Vector2 g = centre + new Vector2(-_face / 2 + 6, -_face / 2 + 7);
                _over.DrawColoredPolygon(new[] { g + new Vector2(0, -7), g + new Vector2(6, 0), g + new Vector2(0, 7), g + new Vector2(-6, 0) }, Color.FromHtml("#ffd24a"));
            }
            if (c.Role.Length > 0)
            {
                // 役割の印（小さい四角・顔の右上）。
                Rect2 box = RoleBox(i);
                _over.DrawRect(box, new Color(0.05f, 0.06f, 0.08f, 0.95f));
                _over.DrawRect(box, c.Dark ? new Color(0.45f, 0.45f, 0.48f) : c.RoleColor, false, 1.5f);
                int rs = box.Size.X >= 15 ? 10 : 8;
                _over.DrawString(font, new Vector2(box.Position.X, box.Position.Y + box.Size.Y / 2 + rs * 0.38f), c.Role, HorizontalAlignment.Center, box.Size.X, rs, c.Dark ? new Color(0.6f, 0.6f, 0.62f) : c.RoleColor.Lightened(0.25f));
            }
            if (c.Dark)
            {
                _over.DrawLine(centre + new Vector2(-9, -9), centre + new Vector2(9, 9), new Color(1f, 0.42f, 0.37f, 0.9f), 3f, true);
                _over.DrawLine(centre + new Vector2(9, -9), centre + new Vector2(-9, 9), new Color(1f, 0.42f, 0.37f, 0.9f), 3f, true);
            }
        }
    }
}

/// <summary>隊の一覧。1 隊 1 行——「第 n 隊」と 5 体の顔を席の順に（後衛 → 前衛・空席は空の丸）。選んでいる隊に枠。</summary>
public partial class FormSquadList : Control
{
    /// <summary>1 行。<c>Faces</c> は席の順（後1・後3・中央・前1・前3）で 5 つ（空席は null）。</summary>
    public readonly record struct Line(int Squad, string Label, string Note, UnitDef?[] Faces, bool Selected, bool Dim, bool Lost);

    internal const float RowH = 60, FaceSize = 30;
    /// <summary>顔を並べる席の順（台と同じ向き: 左が後衛・右が前衛）。</summary>
    internal static readonly int[] SeatOrder = { 3, 4, 2, 0, 1 };
    private List<Line> _lines = new();
    private readonly List<UnitFaceIcon> _faces = new();

    public FormSquadList()
    {
        MouseFilter = MouseFilterEnum.Stop;
        MouseDefaultCursorShape = CursorShape.PointingHand;
    }

    internal IReadOnlyList<Line> Lines => _lines;
    internal Rect2 RowLocal(int i) => new(0, i * (RowH + 5), Size.X, RowH);
    internal Rect2 RowRect(int i) { Rect2 r = RowLocal(i); return new Rect2(GlobalPosition + r.Position, r.Size); }
    internal int RowAt(Vector2 local)
    {
        for (int i = 0; i < _lines.Count; i++)
            if (RowLocal(i).HasPoint(local)) return i;
        return -1;
    }

    private int _dropRow = -1, _dropSpot = -1;
    /// <summary>行と、その中の丸（席の順の番号・丸の外なら -1）。行の外は (-1, -1)。</summary>
    internal (int Row, int Spot) SpotAt(Vector2 local)
    {
        int row = RowAt(local);
        if (row < 0) return (-1, -1);
        for (int k = 0; k < 5; k++)
            if (Spot(row, k).DistanceTo(local) <= FaceSize / 2 + 3) return (row, k);
        return (row, -1);
    }
    internal Rect2 SpotRect(int row, int k) => new(GlobalPosition + Spot(row, k) - new Vector2(FaceSize, FaceSize) / 2, new Vector2(FaceSize, FaceSize));
    /// <summary>駒を引いて運んでいる先（行と丸）に印を出す。</summary>
    internal void SetDrop(int row, int spot) { if (_dropRow == row && _dropSpot == spot) return; _dropRow = row; _dropSpot = spot; QueueRedraw(); }

    internal void Set(List<Line> lines)
    {
        _lines = lines;
        CustomMinimumSize = new Vector2(196, lines.Count * (RowH + 5));
        foreach (UnitFaceIcon f in _faces) { RemoveChild(f); f.QueueFree(); }
        _faces.Clear();
        for (int i = 0; i < lines.Count; i++)
            for (int k = 0; k < 5; k++)
            {
                if (lines[i].Faces[k] is not { } def) continue;
                var face = new UnitFaceIcon { CustomMinimumSize = new Vector2(FaceSize, FaceSize), Size = new Vector2(FaceSize, FaceSize), MouseFilter = MouseFilterEnum.Ignore };
                face.SetUnit(def);
                face.TooltipText = "";
                face.Position = Spot(i, k) - new Vector2(FaceSize, FaceSize) / 2;
                face.Modulate = lines[i].Lost ? new Color(0.3f, 0.3f, 0.33f) : lines[i].Dim ? new Color(0.72f, 0.72f, 0.75f) : Colors.White;
                AddChild(face);
                _faces.Add(face);
            }
        QueueRedraw();
    }

    private Vector2 Spot(int row, int k) => new(22 + k * (FaceSize + 5), row * (RowH + 5) + 40);

    public override void _Draw()
    {
        Font font = SeatLinks.LabelFont;
        for (int i = 0; i < _lines.Count; i++)
        {
            Line l = _lines[i];
            Rect2 r = RowLocal(i);
            DrawRect(r, l.Selected ? new Color(0.24f, 0.20f, 0.09f, 0.95f) : new Color(0.09f, 0.11f, 0.14f, 0.9f));
            DrawRect(r, l.Selected ? Color.FromHtml("#f1c96b") : new Color(0.30f, 0.35f, 0.40f), false, l.Selected ? 2.5f : 1f);
            Color ink = l.Lost ? new Color(0.5f, 0.5f, 0.52f) : l.Selected ? Color.FromHtml("#fff1c4") : UiKit.Ink;
            DrawString(font, new Vector2(r.Position.X + 8, r.Position.Y + 17), l.Label, HorizontalAlignment.Left, -1, 14, ink);
            DrawString(font, new Vector2(r.Position.X, r.Position.Y + 17), l.Note, HorizontalAlignment.Right, r.Size.X - 8, 13, l.Dim ? new Color(0.62f, 0.64f, 0.66f) : UiKit.Muted);
            for (int k = 0; k < 5; k++)
                if (l.Faces[k] is null)
                    DrawArc(Spot(i, k), FaceSize / 2 - 1, 0, Mathf.Tau, 24, new Color(0.45f, 0.5f, 0.55f, l.Lost ? 0.3f : 0.7f), 1.2f, true);   // 空席 ＝ 空の丸
            if (i == _dropRow)
            {
                DrawRect(r.Grow(-1), FormBoard.PlaceColor, false, 2f);
                if (_dropSpot >= 0) DrawArc(Spot(i, _dropSpot), FaceSize / 2 + 2, 0, Mathf.Tau, 28, FormBoard.PlaceColor, 2.5f, true);
            }
        }
    }
}

/// <summary>仲間を呼ぶ候補の縦長のカード（立ち絵の上半身・名前・軸の印・値段）。金が足りないカードは暗く。</summary>
public partial class FormCallCards : Control
{
    public readonly record struct Card(UnitDef Def, string Name, string Price, bool Can, string Tag, Color TagColor, string Plus = "",
        string Role = "", Color RoleColor = default, string TagTip = "", string RoleTip = "");

    /// <summary>カードの下の字の段の高さ（名前 ・ 要約のプラス（2 段まで）・値段）。</summary>
    private const float Foot = 76;
    private List<Card> _cards = new();
    private readonly List<FormPortrait> _arts = new();
    private readonly Control _over = new() { MouseFilter = MouseFilterEnum.Ignore };
    private int _hover = -1;

    public FormCallCards()
    {
        MouseFilter = MouseFilterEnum.Stop;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        _over.SetAnchorsPreset(LayoutPreset.FullRect);
        _over.Draw += DrawOver;
        AddChild(_over);
    }

    internal int Count => _cards.Count;
    internal bool Fits => _cards.Count == 0 || (CardLocal(_cards.Count - 1).End.X <= Size.X + 0.5f && CardLocal(0).Size.X >= 70);
    internal bool HasArt(int i) => i >= 0 && i < _arts.Count && _arts[i].HasArt;
    internal bool IsDark(int i) => i >= 0 && i < _cards.Count && !_cards[i].Can;

    private float CardW => _cards.Count == 0 ? 0 : Math.Min(140, (Size.X - 8 * (Math.Max(3, _cards.Count) - 1)) / Math.Max(3, _cards.Count));
    internal Rect2 CardLocal(int i) => new(i * (CardW + 8), 0, CardW, Size.Y);
    internal Rect2 CardRect(int i) { Rect2 c = CardLocal(i); return new Rect2(GlobalPosition + c.Position, c.Size); }
    internal int IndexAt(Vector2 local)
    {
        for (int i = 0; i < _cards.Count; i++)
            if (CardLocal(i).HasPoint(local)) return i;
        return -1;
    }

    /// <summary>要約のプラスを、カードの幅で 2 段までに折ったもの（検査も読む）。</summary>
    internal List<string> PlusRows(int i)
    {
        if (i < 0 || i >= _cards.Count) return new List<string>();
        return Fold(_cards[i].Plus, CardW - 8);
    }
    /// <summary>役割の印の四角（軸の印が無いカードでは右上の角）。</summary>
    internal Rect2 RoleBoxLocal(int i)
    {
        Rect2 r = CardLocal(i);
        bool axis = i >= 0 && i < _cards.Count && _cards[i].Tag.Length > 0;
        return new Rect2(r.Position + new Vector2(r.Size.X - (axis ? 51 : 26), 4), new Vector2(22, 22));
    }
    internal string RoleOfCard(int i) => i >= 0 && i < _cards.Count ? _cards[i].Role : "";

    /// <summary>印に触れると語が出る（軸 ＝ 丸・役割 ＝ 四角）。</summary>
    public override string _GetTooltip(Vector2 atPosition)
    {
        for (int i = 0; i < _cards.Count; i++)
        {
            Rect2 r = CardLocal(i);
            if (_cards[i].Role.Length > 0 && RoleBoxLocal(i).Grow(2).HasPoint(atPosition)) return _cards[i].RoleTip;
            if (_cards[i].Tag.Length > 0 && (r.Position + new Vector2(r.Size.X - 15, 15)).DistanceTo(atPosition) <= 13) return _cards[i].TagTip;
        }
        return "";
    }

    /// <summary>今のカードの幅（検査が読む）。</summary>
    internal float CardWide => CardW;
    /// <summary>要約のプラスを、幅 <paramref name="room"/> で 2 段までに折る（入り切らなければ終わりが「…」）。</summary>
    internal static List<string> Fold(string plus, float room)
    {
        var rows = new List<string>();
        if (plus.Length == 0) return rows;
        Font font = SeatLinks.LabelFont;
        string rest = plus;
        while (rest.Length > 0 && rows.Count < 2)
        {
            int n = rest.Length;
            while (n > 1 && font.GetStringSize(rest[..n], HorizontalAlignment.Left, -1, 11).X > room) n--;
            // 次の段の頭に「、」「。」を置かない——この段の終わりにぶら下げる（字の右半分は空きなので枠に収まる）。
            if (n < rest.Length && rest[n] is '、' or '。') n++;
            rows.Add(rest[..n]);
            rest = rest[n..];
        }
        if (rest.Length > 0) rows[^1] = rows[^1][..^1] + "…";
        return rows;
    }
    /// <summary>折った要約が、切れずに全部入ったか。</summary>
    internal bool PlusFits(int i) => string.Concat(PlusRows(i)) == (i >= 0 && i < _cards.Count ? _cards[i].Plus : "");
    internal FormPortrait? Art(int i) => i >= 0 && i < _arts.Count ? _arts[i] : null;

    internal void Hover(int index) { if (_hover == index) return; _hover = index; _over.QueueRedraw(); }

    /// <summary>呼ぶカードの立ち絵で、頭の幅が占める割合（指示は 45% 以上・第484期 追記 3）。</summary>
    internal const float HeadShare = 0.48f;

    internal void Set(List<Card> cards)
    {
        _cards = cards;
        foreach (FormPortrait a in _arts) { RemoveChild(a); a.QueueFree(); }
        _arts.Clear();
        foreach (Card c in cards)
        {
            var art = new FormPortrait { Wide = 2.0f, HeadFill = HeadShare };   // 頭の幅がカードの絵の幅の 48%（人の形でない駒は体ぜんぶ）
            art.SetUnit(c.Def);
            art.Modulate = c.Can ? Colors.White : new Color(0.42f, 0.42f, 0.45f);
            AddChild(art);
            _arts.Add(art);
        }
        MoveChild(_over, -1);
        Place();
    }

    private void Place()
    {
        for (int i = 0; i < _arts.Count; i++)
        {
            Rect2 c = CardLocal(i);
            _arts[i].Position = c.Position + new Vector2(3, 3);
            _arts[i].Size = new Vector2(Math.Max(1, c.Size.X - 6), Math.Max(1, c.Size.Y - Foot));
        }
        QueueRedraw();
        _over.QueueRedraw();
    }

    public override void _Notification(int what)
    {
        if (what == NotificationResized) Place();
    }

    public override void _Draw()
    {
        for (int i = 0; i < _cards.Count; i++)
            DrawRect(CardLocal(i), new Color(0.08f, 0.10f, 0.13f, 0.96f));
    }

    private void DrawOver()
    {
        Font font = SeatLinks.LabelFont;
        for (int i = 0; i < _cards.Count; i++)
        {
            Card c = _cards[i];
            Rect2 r = CardLocal(i);
            Color edge = !c.Can ? new Color(0.30f, 0.32f, 0.35f) : i == _hover ? Color.FromHtml("#fff1c4") : Color.FromHtml("#bea16a");
            _over.DrawRect(r, edge, false, i == _hover && c.Can ? 2.5f : 1.5f);
            Color ink = c.Can ? UiKit.Ink : new Color(0.55f, 0.55f, 0.58f);
            _over.DrawString(font, new Vector2(r.Position.X, r.End.Y - Foot + 17), c.Name, HorizontalAlignment.Center, r.Size.X, 15, ink);
            // 要約のプラス 1 行（全角 24 字まで）。カードが狭いので 2 段に折る——字は 11px。
            var rows = PlusRows(i);
            for (int k = 0; k < rows.Count; k++)
            {
                // 幅を渡すと、段の終わりにぶら下げた「、」「。」が切られる——自分で真ん中に寄せて、切らずに描く。
                string body = rows[k].TrimEnd('、', '。');
                float bw = font.GetStringSize(body, HorizontalAlignment.Left, -1, 11).X;
                _over.DrawString(font, new Vector2(r.GetCenter().X - bw / 2, r.End.Y - Foot + 33 + k * 14), rows[k], HorizontalAlignment.Left, -1, 11, c.Can ? Color.FromHtml("#9cd0ff") : new Color(0.45f, 0.5f, 0.56f));
            }
            _over.DrawString(font, new Vector2(r.Position.X, r.End.Y - 7), c.Price, HorizontalAlignment.Center, r.Size.X, 15, c.Can ? Color.FromHtml("#ffd874") : new Color(0.55f, 0.5f, 0.4f));
            if (c.Tag.Length > 0)
            {
                Vector2 t = r.Position + new Vector2(r.Size.X - 15, 15);
                _over.DrawCircle(t, 11, new Color(0.05f, 0.06f, 0.08f, 0.95f));
                _over.DrawArc(t, 11, 0, Mathf.Tau, 24, c.TagColor, 1.8f, true);
                _over.DrawString(font, t + new Vector2(-11, 5), c.Tag, HorizontalAlignment.Center, 22, 13, c.TagColor.Lightened(0.2f));
            }
            if (c.Role.Length > 0)
            {
                // 役割の印 ＝ 四角（軸の印 ＝ 丸の左）。
                Rect2 box = RoleBoxLocal(i);
                _over.DrawRect(box, new Color(0.05f, 0.06f, 0.08f, 0.95f));
                _over.DrawRect(box, c.RoleColor, false, 1.8f);
                _over.DrawString(font, new Vector2(box.Position.X, box.Position.Y + 16), c.Role, HorizontalAlignment.Center, box.Size.X, 13, c.RoleColor.Lightened(0.2f));
            }
        }
    }
}

/// <summary>
/// 背景つきの立ち姿の絵から、絵の縁につながっている背景だけを抜いた写しを作る（第484期 追記 2・絵のファイルには書き込まない・駒ごとに 1 度）。
/// 背景の色は 4 隅から内挿する。縁からたどれない所（輪郭の内側の淡い肌・白い服）は抜かない。四隅が透けている絵はそのまま返す。
/// </summary>
public static class FormPortraitCut
{
    private static readonly Dictionary<string, Texture2D> Cache = new(StringComparer.Ordinal);
    /// <summary>抜いた駒の id（検査と報告が読む）。</summary>
    internal static readonly HashSet<string> CutIds = new(StringComparer.Ordinal);
    private const int MaxW = 640;
    private const float Hard = 0.10f, Soft = 0.20f;

    public static Texture2D Of(string id, Texture2D src)
    {
        if (Cache.TryGetValue(id, out Texture2D? done)) return done;
        Texture2D result = src;
        try
        {
            Image img = src.GetImage();
            if (img is not null && !img.IsEmpty())
            {
                if (img.IsCompressed()) img.Decompress();
                img.Convert(Image.Format.Rgba8);
                int w0 = img.GetWidth(), h0 = img.GetHeight();
                Color[] corner = { img.GetPixel(2, 2), img.GetPixel(w0 - 3, 2), img.GetPixel(2, h0 - 3), img.GetPixel(w0 - 3, h0 - 3) };
                if (corner.Min(c => c.A) >= 0.08f)
                {
                    if (w0 > MaxW) img.Resize(MaxW, h0 * MaxW / w0, Image.Interpolation.Lanczos);
                    int w = img.GetWidth(), h = img.GetHeight();
                    byte[] px = img.GetData();
                    bool green = corner.All(c => c.G > 0.8f && Math.Max(c.R, c.B) < 0.15f);
                    float Dist(int i)
                    {
                        float u = (i % w) / (float)(w - 1), v = (i / w) / (float)(h - 1);
                        Color bg = corner[0].Lerp(corner[1], u).Lerp(corner[2].Lerp(corner[3], u), v);
                        float r = px[i * 4] / 255f - bg.R, g = px[i * 4 + 1] / 255f - bg.G, b = px[i * 4 + 2] / 255f - bg.B;
                        return MathF.Sqrt(r * r + g * g + b * b);
                    }
                    var gone = new bool[w * h];
                    var stack = new Stack<int>();
                    void Seed(int i) { if (!gone[i] && Dist(i) < Hard) { gone[i] = true; stack.Push(i); } }
                    for (int x = 0; x < w; x++) { Seed(x); Seed((h - 1) * w + x); }
                    for (int y = 0; y < h; y++) { Seed(y * w); Seed(y * w + w - 1); }
                    while (stack.Count > 0)
                    {
                        int i = stack.Pop(), x = i % w, y = i / w;
                        if (x > 0) Seed(i - 1);
                        if (x < w - 1) Seed(i + 1);
                        if (y > 0) Seed(i - w);
                        if (y < h - 1) Seed(i + w);
                    }
                    // 縁: 抜いた所の隣（2 px まで）は、背景の色に近いほど薄くする。緑の絵は輪郭に混じった緑も除く。
                    var near = new byte[w * h];   // 3 ＝ 抜いた所から 1 px 目・4 ＝ 2 px 目
                    for (int pass = 1; pass <= 2; pass++)
                        for (int i = 0; i < near.Length; i++)
                        {
                            if (gone[i] || near[i] != 0) continue;
                            int x = i % w, y = i / w;
                            bool N(int j) => gone[j] || (pass == 2 && near[j] == 3);
                            if ((x > 0 && N(i - 1)) || (x < w - 1 && N(i + 1)) || (y > 0 && N(i - w)) || (y < h - 1 && N(i + w))) near[i] = (byte)(pass + 2);
                        }
                    for (int i = 0; i < near.Length; i++)
                    {
                        if (gone[i]) { px[i * 4 + 3] = 0; continue; }
                        if (green)
                        {
                            // 緑の絵は、輪郭に混じった緑がどこにあっても除く（髪の間の緑は縁からたどれない）。
                            float over = (px[i * 4 + 1] - Math.Max(px[i * 4], px[i * 4 + 2])) / 255f;
                            if (over > 0.02f)
                            {
                                px[i * 4 + 3] = (byte)(px[i * 4 + 3] * (1f - Mathf.SmoothStep(0.02f, 0.18f, over)));
                                px[i * 4 + 1] = Math.Max(px[i * 4], px[i * 4 + 2]);
                            }
                        }
                        if (near[i] == 0) continue;
                        float a = Mathf.SmoothStep(Hard * 0.75f, Soft, Dist(i));
                        if (near[i] == 4) a = Math.Max(a, 0.6f);
                        px[i * 4 + 3] = (byte)(px[i * 4 + 3] * a);
                    }
                    result = ImageTexture.CreateFromImage(Image.CreateFromData(w, h, false, Image.Format.Rgba8, px));
                    CutIds.Add(id);
                }
            }
        }
        catch (Exception) { result = src; }
        Cache[id] = result;
        return result;
    }
}

/// <summary>
/// 立ち絵。顔の位置を顔のアイコンの切り出し表（`UnitFaceIcon.FrameOf`）から引き、顔の真ん中が札の上 1／3 に来るように切り出して描く（絵には書き込まない）。
/// 表は立ち姿の絵（`assets/portraits/<id>.png`）の構図なので、絵もそれを先に使う（第484期 追記 1——前は戦闘の絵に同じ表を当てて、顔が切れる駒があった）。
/// </summary>
public partial class FormPortrait : Control
{
    private Texture2D? _tex;
    private Vector3 _frame;
    private bool _framed;
    /// <summary>切り出す幅（顔の四角の何倍か・小さいほど顔に寄る）。</summary>
    internal float Wide = 2.1f;
    /// <summary>
    /// 0 より大きければ「頭の幅が、絵の幅のこの割合になる」ように寄せる（呼ぶカード・第484期 追記 3）。`Wide` より先に効く。
    /// 人の形でない駒（`NoHead`）には効かない——`Wide` のまま。
    /// </summary>
    internal float HeadFill;
    /// <summary>
    /// 顔のアイコンの四角（`UnitFaceIcon.FrameOf` の Z）のうち、頭（髪まで・帽子や耳や角は入れない）が占める幅の割合。見比べの絵から目で測った値。
    /// 表に無い駒は <see cref="HeadOfBoxDefault"/>。
    /// </summary>
    private static readonly Dictionary<string, float> HeadOfBox = new(StringComparer.Ordinal)
    {
        ["rica"] = .55f, ["dolga"] = .47f, ["gan"] = .55f, ["lili"] = .51f, ["mudo"] = .72f, ["vel"] = .34f, ["doha"] = .42f,
        ["tome"] = .41f, ["nel"] = .41f, ["shiga"] = .46f, ["kugu"] = .45f, ["tou"] = .55f, ["som"] = .46f, ["borg"] = .46f,
        ["hota"] = .35f, ["hiyo"] = .50f, ["hane"] = .50f, ["yomi"] = .45f, ["basa"] = .50f, ["hisa"] = .46f, ["gald"] = .41f,
        ["zan"] = .51f, ["nomi"] = .51f, ["utsu"] = .48f, ["wata"] = .48f, ["sid"] = .37f, ["hibi"] = .40f, ["tsugi"] = .52f,
        ["gare"] = .51f, ["sasa"] = .56f, ["hagi"] = .50f,
    };
    private const float HeadOfBoxDefault = .46f;
    /// <summary>頭に寄せるときの真ん中のずらし（切り出す幅に対する割合・右と下が正）。顔のアイコンの表の真ん中が顔からずれている駒だけ（見比べの絵から目で）。</summary>
    private static readonly Dictionary<string, Vector2> HeadShift = new(StringComparer.Ordinal)
    {
        ["vel"] = new(-.18f, 0), ["hibi"] = new(-.18f, 0), ["sid"] = new(-.12f, 0), ["doha"] = new(-.08f, 0), ["mudo"] = new(.14f, -.10f),
    };
    /// <summary>人の形でない駒（体ぜんぶを見せる・頭に寄せない）。</summary>
    internal static readonly HashSet<string> NoHead = new(StringComparer.Ordinal) { "mug", "zoto", "guza", "vio", "spore" };
    private string _id = "";
    /// <summary>頭に寄せて切っているか。</summary>
    internal bool HeadMode => HeadFill > 0 && _framed && !NoHead.Contains(_id);
    /// <summary>頭の幅（絵の px）。</summary>
    private float HeadPx => _tex!.GetWidth() * _frame.Z * HeadOfBox.GetValueOrDefault(_id, HeadOfBoxDefault);

    public FormPortrait() { MouseFilter = MouseFilterEnum.Ignore; ClipContents = true; }

    internal bool HasArt => _tex is not null;
    /// <summary>立ち姿の絵の下に敷く台紙（札の地より少しだけ明るい紺・第484期 追記 2——前は絵の背景に合わせた明るい灰色）。</summary>
    internal static readonly Color Backing = Color.FromHtml("#1b2436");

    internal void SetUnit(UnitDef? def)
    {
        _tex = null;
        Material = null;
        _framed = false;
        _id = def?.Id ?? "";
        if (def is not null)
        {
            try
            {
                // 立ち姿の絵は背景つき（灰色・緑）と透けた背景が混ざっている。色の差だけで抜くと、肌の淡い駒（ネル・ヴェル）の顔まで抜けるので、
                // 絵の縁からつながっている背景だけを抜く（`FormPortraitCut`）。その下に紺の台紙を敷いて、どの駒も同じ見え方にする。
                if (UiKit.HasCustomPortrait(def.Id)) { _tex = FormPortraitCut.Of(def.Id, UiKit.Portrait(null!, def.Id)); _framed = true; }
                else if (UiKit.HasCustomBattlePortrait(def.Id)) { _tex = UiKit.BattlePortrait(null!, def.Id); Material = UiKit.PortraitCanvasMaterial(def.Id); }
            }
            catch (Exception) { _tex = null; }
            _frame = UnitFaceIcon.FrameOf(def.Id);
        }
        QueueRedraw();
    }

    public override void _Notification(int what)
    {
        if (what == NotificationResized) QueueRedraw();
    }

    /// <summary>絵のどこを切り出すか（絵の px）。</summary>
    private Rect2 Region()
    {
        float tw = _tex!.GetWidth(), th = _tex.GetHeight();
        if (HeadMode)
        {
            // 頭の幅が絵の幅の HeadFill。頭の真ん中は上から 45%（頭の上に半分ほどの空き——帽子・耳・角は切れてよい）。
            float hw = Math.Min(tw, HeadPx / HeadFill), hh = hw * Size.Y / Size.X;
            if (hh > th) { hh = th; hw = hh * Size.X / Size.Y; }
            Vector2 shift = HeadShift.GetValueOrDefault(_id);
            return new Rect2(Math.Clamp(tw * _frame.X + shift.X * hw - hw / 2, 0, tw - hw), Math.Clamp(th * _frame.Y + shift.Y * hw - hh * 0.45f, 0, th - hh), hw, hh);
        }
        float w = Math.Min(tw, tw * _frame.Z * Wide), h = w * Size.Y / Size.X;
        if (h > th) { h = th; w = h * Size.X / Size.Y; }
        // 顔の真ん中が、札の上から 1／3。顔の四角が上に切れるなら、切れない所まで下げる。
        float face = tw * _frame.Z, up = Math.Max(h / 3f, face / 2f + h * 0.02f);
        float x = Math.Clamp(tw * _frame.X - w / 2, 0, tw - w), y = Math.Clamp(th * _frame.Y - up, 0, th - h);
        return new Rect2(x, y, w, h);
    }

    /// <summary>顔の四角が、札の中のどこに来るか（札の px・検査が「顔が切れていない・上 1／3 にある」を見る）。絵が無ければ空。</summary>
    internal Rect2 FaceBox
    {
        get
        {
            if (_tex is null || Size.X < 2 || Size.Y < 2) return default;
            Rect2 r = Region();
            float tw = _tex.GetWidth(), th = _tex.GetHeight(), k = Size.X / r.Size.X, side = (HeadMode ? HeadPx : tw * _frame.Z) * k;
            Vector2 shift = HeadMode ? HeadShift.GetValueOrDefault(_id) * r.Size.X : Vector2.Zero;
            return new Rect2((tw * _frame.X + shift.X - r.Position.X) * k - side / 2, (th * _frame.Y + shift.Y - r.Position.Y) * k - side / 2, side, side);
        }
    }
    /// <summary>顔の位置を表から引けた絵か（戦闘の絵しか無い駒は引けない）。</summary>
    internal bool Framed => _framed;

    public override void _Draw()
    {
        if (_tex is null || Size.X < 2 || Size.Y < 2) return;
        if (_framed) DrawRect(new Rect2(Vector2.Zero, Size), Backing);
        DrawTextureRectRegion(_tex, new Rect2(Vector2.Zero, Size), Region());
    }
}
