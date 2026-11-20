using BattleCore;
using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

// =====================================================================================
// 編成の札の部品（第483期）。**描くだけ・押された場所を答えるだけ**——判定は 1 つも持たない。
//   FormBoard   隊の 5 席の台（戦闘・会戦の台と同じ並び: 味方は左・前列が右側）。駒を持っているあいだ、席が 得 ＝ 緑 ／ 損 ＝ 赤 ／ 両方 ＝ 金 に光る
//   FormFaces   顔の丸と名前の並び（手札・呼べる駒）。枚数に合わせて顔を小さくして収める
//   FormPortrait 駒の札の立ち絵（顔の位置で切り出す）
// =====================================================================================

/// <summary>隊の 5 席の台。席に顔・HP の棒・☆・レリックの印。隣どうしの関係の線（会戦の台と同じ色）。持っているあいだは席の光と、元になる線の語。</summary>
public partial class FormBoard : Control
{
    public readonly record struct Seat(int Slot, UnitDef Def, int Hp, int Max, bool Alive, int Star, bool Relic);

    internal const float Face = 62, StepX = 104, StepY = 74;
    private static readonly (int Col, int Row)[] Grid = { (0, 0), (0, 2), (1, 1), (2, 0), (2, 2) };

    private readonly Color _tint;
    private List<Seat> _seats = new();
    private List<Map11Relations.Link> _links = new();
    private Dictionary<int, Map11FormHints.Hint>? _hints;
    private int _held = -1;
    private bool _open;
    private float _beat;
    private readonly List<UnitFaceIcon> _faces = new();
    private readonly Control _over = new() { MouseFilter = MouseFilterEnum.Ignore };

    public FormBoard(Color tint)
    {
        _tint = tint;
        CustomMinimumSize = new Vector2(StepX * 2 + Face + 34, StepY * 2 + Face + 40);
        SizeFlagsVertical = SizeFlags.ShrinkCenter;
        MouseFilter = MouseFilterEnum.Stop;
        MouseDefaultCursorShape = CursorShape.PointingHand;
        _over.SetAnchorsPreset(LayoutPreset.FullRect);
        _over.Draw += DrawOver;
        AddChild(_over);
    }

    internal int LinkCount => _links.Count;
    internal IReadOnlyList<Map11Relations.Link> Links => _links;
    internal IReadOnlyDictionary<int, Map11FormHints.Hint>? Hints => _hints;
    /// <summary>光の色は関係の線の色と同じ出どころ（`SeatLinks.ColorOf`）。</summary>
    internal static Color ColorOf(Map11Relations.LinkSign sign) => SeatLinks.ColorOf(sign);

    internal Vector2 Centre(int slot)
    {
        var (col, row) = Grid[Math.Clamp(slot, 0, Grid.Length - 1)];
        return new Vector2(Size.X - 17 - Face / 2 - col * StepX, 12 + Face / 2 + row * StepY);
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

    /// <summary>中身を入れる。<paramref name="hints"/> が null でなければ駒を持っている（席が光る）。<paramref name="held"/> は持っている駒の席（この隊の中から持ったとき）。</summary>
    internal void Set(List<Seat> seats, List<Map11Relations.Link> links, Dictionary<int, Map11FormHints.Hint>? hints, int held, bool open)
    {
        _seats = seats; _links = links; _hints = hints; _held = held; _open = open;
        foreach (UnitFaceIcon f in _faces) { RemoveChild(f); f.QueueFree(); }
        _faces.Clear();
        foreach (Seat s in seats)
        {
            var face = new UnitFaceIcon { CustomMinimumSize = new Vector2(Face, Face), Size = new Vector2(Face, Face), MouseFilter = MouseFilterEnum.Ignore };
            face.SetUnit(s.Def);
            face.TooltipText = "";
            face.Modulate = !s.Alive ? new Color(0.28f, 0.28f, 0.30f) : s.Slot == held ? new Color(1f, 1f, 1f, 0.55f) : Colors.White;
            AddChild(face);
            _faces.Add(face);
        }
        MoveChild(_over, -1);
        Place();
        QueueRedraw();
        _over.QueueRedraw();
    }

    /// <summary>光の脈（毎フレーム・持っているあいだだけ描き直す）。</summary>
    internal void Beat(float clock)
    {
        if (_hints is null) return;
        _beat = clock;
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
        if (what == NotificationResized) { Place(); QueueRedraw(); _over.QueueRedraw(); }
    }

    public override void _Draw()
    {
        float pulse = 0.5f + 0.5f * Mathf.Sin(_beat * 5f);
        for (int slot = 0; slot < Grid.Length; slot++)
        {
            Rect2 tile = Tile(slot);
            bool empty = _seats.All(s => s.Slot != slot);
            DrawRect(tile, new Color(_tint.R * 0.22f, _tint.G * 0.22f, _tint.B * 0.22f, empty ? (_open ? 0.42f : 0.22f) : 0.85f));
            DrawRect(tile, new Color(_tint.R, _tint.G, _tint.B, empty ? (_open ? 0.38f : 0.14f) : 0.45f), false, empty ? 1f : 1.5f);
            // 空席には席の名前を薄く（前1 ／ 前3 ／ 中央 ／ 後1 ／ 後3——戦闘・会戦の台と同じ呼び方）。
            if (empty) DrawString(SeatLinks.LabelFont, new Vector2(tile.Position.X, tile.GetCenter().Y + 5), FormationRules.SeatNames[slot], HorizontalAlignment.Center, tile.Size.X, 14, new Color(_tint.R, _tint.G, _tint.B, _open ? 0.55f : 0.25f));
            if (_hints is null || !_hints.TryGetValue(slot, out Map11FormHints.Hint? h)) continue;
            // 持っているあいだ: 置ける席が光る。線が立たない席は白く薄く。
            if (h.Sign is { } sign)
            {
                Color c = ColorOf(sign);
                DrawRect(tile.Grow(3), new Color(c.R, c.G, c.B, 0.20f + 0.20f * pulse));
            }
            else DrawRect(tile, new Color(1, 1, 1, 0.04f + 0.04f * pulse));
        }
        // 隣どうしの関係の線（得 ＝ 緑・損 ＝ 赤・両方 ＝ 金——会戦の台と同じ色）。条件つきは細く。持っているあいだは薄く。
        foreach (Map11Relations.Link l in _links)
        {
            Color c = SeatLinks.ColorOf(l.Sign);
            DrawLine(Centre(l.From), Centre(l.To), new Color(c.R, c.G, c.B, _hints is null ? 0.9f : 0.3f), l.Conditional ? 2f : 4f, true);
        }
        Font font = SeatLinks.LabelFont;
        foreach (Seat s in _seats)
        {
            Vector2 c = Centre(s.Slot);
            var bar = new Rect2(c.X - Face / 2, c.Y + Face / 2 + 4, Face, 6);
            DrawRect(bar, new Color(0, 0, 0, 0.6f));
            if (s.Alive) DrawRect(new Rect2(bar.Position, new Vector2(bar.Size.X * Mathf.Clamp((float)s.Hp / Math.Max(1, s.Max), 0, 1), bar.Size.Y)), Color.FromHtml("#71d7a1"));
            if (s.Star > 0 && _hints is null)
                DrawString(font, new Vector2(c.X - Face / 2, c.Y + Face / 2 + 23), new string('★', s.Star), HorizontalAlignment.Left, -1, 12, s.Alive ? Color.FromHtml("#ffd874") : new Color(0.5f, 0.5f, 0.5f));
        }
    }

    /// <summary>顔の上に描くもの: 光る席の縁・元になる線の語（席の下の端に小さく）・レリックの印。</summary>
    private void DrawOver()
    {
        Font font = SeatLinks.LabelFont;
        float pulse = 0.5f + 0.5f * Mathf.Sin(_beat * 5f);
        foreach (Seat s in _seats)
        {
            if (!s.Relic) continue;
            // レリックの印（顔の左上・金の菱）。
            Vector2 c = Centre(s.Slot) + new Vector2(-Face / 2 + 7, -Face / 2 + 7);
            var gem = new[] { c + new Vector2(0, -9), c + new Vector2(8, 0), c + new Vector2(0, 9), c + new Vector2(-8, 0) };
            _over.DrawColoredPolygon(gem, Color.FromHtml("#ffd24a"));
            _over.DrawPolyline(gem.Append(gem[0]).ToArray(), Color.FromHtml("#5a3d05"), 1.5f, true);
        }
        if (_held >= 0) _over.DrawRect(Tile(_held).Grow(1), new Color(1f, 0.90f, 0.62f, 0.9f), false, 2.5f);
        if (_hints is null) return;
        foreach (var (slot, h) in _hints)
        {
            Rect2 tile = Tile(slot);
            if (h.Sign is not { } sign)
            {
                _over.DrawRect(tile, new Color(1, 1, 1, 0.25f + 0.2f * pulse), false, 1.5f);
                continue;
            }
            Color c = ColorOf(sign);
            _over.DrawRect(tile.Grow(3), new Color(c.R, c.G, c.B, 0.75f + 0.25f * pulse), false, 3.5f);
            // 元になっている線の語（2 つまで）。席の下の端に、語ごとの色で。
            float y = tile.End.Y + 2;
            foreach (var (word, ws) in h.Words.Take(2).Reverse())
            {
                Color wc = ColorOf(ws);
                float w = Math.Min(tile.Size.X + 14, font.GetStringSize(word, HorizontalAlignment.Left, -1, 12).X + 8);
                var chip = new Rect2(tile.GetCenter().X - w / 2, y - 17, w, 17);
                _over.DrawRect(chip, new Color(0.05f, 0.06f, 0.08f, 0.94f));
                _over.DrawRect(chip, wc, false, 1.5f);
                _over.DrawString(font, new Vector2(chip.Position.X, y - 4), word, HorizontalAlignment.Center, w, 12, wc.Lightened(0.25f));
                y -= 18;
            }
        }
    }
}

/// <summary>顔の丸と名前の並び（手札・呼べる駒）。枚数に合わせて顔を小さくして、入れ物に収める。</summary>
public partial class FormFaces : Control
{
    /// <summary>札 1 枚。<c>Sub</c> は名前の下の 1 語（値段など）・<c>Tag</c> は顔の右上の小さな印（軸の 1 字）。</summary>
    public readonly record struct Card(UnitDef Def, string Name, string Sub, Color SubColor, bool Dark, bool Held, int Star, bool Relic, string Tag, Color TagColor, bool Off);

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
    /// <summary>並べた札が全部、入れ物の中に収まっているか（検査が読む）。</summary>
    internal bool Fits => _cards.Count == 0 || Cell(_cards.Count - 1).End.Y <= Size.Y + 0.5f;

    /// <summary>この大きさの入れ物に、<paramref name="count"/> 枚が収まるか（いちばん小さい顔で）。</summary>
    internal bool FitsCount(int count, bool sub)
    {
        var (_, _, cols, rows) = Layout(count, sub);
        return cols * rows >= count;
    }

    private (float Face, Vector2 Cell, int Cols, int Rows) Layout(int count, bool sub)
    {
        (float, Vector2, int, int) last = default;
        foreach (float face in FaceSizes.Where(f => f <= MaxFace))
        {
            var cell = new Vector2(face + 12, face + (face >= 40 ? 17 : 13) + (sub ? 15 : 0));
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
            face.Modulate = c.Dark ? new Color(0.30f, 0.30f, 0.33f) : c.Off ? new Color(0.62f, 0.62f, 0.64f) : Colors.White;
            AddChild(face);
            _faces.Add(face);
        }
        MoveChild(_over, -1);
        Place();
    }

    private void Place()
    {
        var (face, cell, cols, _) = Layout(_cards.Count, _cards.Any(c => c.Sub.Length > 0));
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

    private void DrawOver()
    {
        Font font = SeatLinks.LabelFont;
        int nameSize = _face >= 46 ? 12 : _face >= 34 ? 10 : 9;
        for (int i = 0; i < _cards.Count; i++)
        {
            Card c = _cards[i];
            Rect2 cell = Cell(i);
            Vector2 centre = cell.Position + new Vector2(_cellW / 2, 2 + _face / 2);
            if (c.Held) _over.DrawArc(centre, _face / 2 + 2, 0, Mathf.Tau, 40, new Color(1f, 0.90f, 0.62f), 3f, true);
            Color ink = c.Dark ? new Color(0.55f, 0.55f, 0.58f) : c.Held ? new Color(1f, 0.93f, 0.7f) : UiKit.Ink;
            _over.DrawString(font, new Vector2(cell.Position.X, cell.Position.Y + _face + 2 + nameSize), c.Name, HorizontalAlignment.Center, _cellW, nameSize, ink);
            if (c.Sub.Length > 0)
                _over.DrawString(font, new Vector2(cell.Position.X, cell.Position.Y + _face + 3 + nameSize + 13), c.Sub, HorizontalAlignment.Center, _cellW, 12, c.SubColor);
            if (c.Star > 1)
                _over.DrawString(font, new Vector2(cell.Position.X + (_cellW - _face) / 2 - 1, cell.Position.Y + _face + 1), new string('★', c.Star), HorizontalAlignment.Left, -1, 10, Color.FromHtml("#ffd874"));
            if (c.Relic)
            {
                Vector2 g = centre + new Vector2(-_face / 2 + 6, -_face / 2 + 7);
                _over.DrawColoredPolygon(new[] { g + new Vector2(0, -7), g + new Vector2(6, 0), g + new Vector2(0, 7), g + new Vector2(-6, 0) }, Color.FromHtml("#ffd24a"));
            }
            if (c.Tag.Length > 0)
            {
                Vector2 t = centre + new Vector2(_face / 2 - 7, -_face / 2 + 8);
                _over.DrawCircle(t, 9, new Color(0.05f, 0.06f, 0.08f, 0.95f));
                _over.DrawArc(t, 9, 0, Mathf.Tau, 20, c.TagColor, 1.5f, true);
                _over.DrawString(font, t + new Vector2(-9, 4), c.Tag, HorizontalAlignment.Center, 18, 11, c.TagColor.Lightened(0.2f));
            }
            if (c.Dark)
            {
                _over.DrawLine(centre + new Vector2(-9, -9), centre + new Vector2(9, 9), new Color(1f, 0.42f, 0.37f, 0.9f), 3f, true);
                _over.DrawLine(centre + new Vector2(9, -9), centre + new Vector2(-9, 9), new Color(1f, 0.42f, 0.37f, 0.9f), 3f, true);
            }
        }
    }
}

/// <summary>駒の札の立ち絵。顔が上の 1／4 あたりに来るように切り出して描く（絵には書き込まない）。</summary>
public partial class FormPortrait : Control
{
    private Texture2D? _tex;
    private Vector3 _frame;

    public FormPortrait() { MouseFilter = MouseFilterEnum.Ignore; ClipContents = true; }

    internal bool HasArt => _tex is not null;

    internal void SetUnit(UnitDef? def)
    {
        _tex = null;
        Material = null;
        if (def is not null)
        {
            try
            {
                _tex = UiKit.HasCustomBattlePortrait(def.Id) ? UiKit.BattlePortrait(null!, def.Id) : UiKit.HasCustomPortrait(def.Id) ? UiKit.Portrait(null!, def.Id) : null;
                if (_tex is not null) Material = UiKit.PortraitCanvasMaterial(def.Id);
            }
            catch (Exception) { _tex = null; }
            _frame = UnitFaceIcon.FrameOf(def.Id);
        }
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_tex is null || Size.X < 2 || Size.Y < 2) return;
        float tw = _tex.GetWidth(), th = _tex.GetHeight();
        // 顔の四角（幅の _frame.Z）の 2.6 倍の幅を切り出す。顔の真ん中が、札の上から 30% に来るように。
        float w = Math.Min(tw, tw * _frame.Z * 2.6f), h = w * Size.Y / Size.X;
        if (h > th) { h = th; w = h * Size.X / Size.Y; }
        float x = Math.Clamp(tw * _frame.X - w / 2, 0, tw - w), y = Math.Clamp(th * _frame.Y - h * 0.30f, 0, th - h);
        DrawTextureRectRegion(_tex, new Rect2(Vector2.Zero, Size), new Rect2(x, y, w, h));
    }
}
