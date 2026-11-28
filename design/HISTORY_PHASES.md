# 現状値の履歴（`CLAUDE.md` の「現状値」から移した本文・第259期）

description: 第259期に `CLAUDE.md` の「現状値」節を**逐語で**移したもの。各期が `compare` 61 行の波別平均・主判定19行・情報セルをどう動かしたかの報告が、新しい期から古い期へ並ぶ。**本文は1文字も書き換えていない。**

`CLAUDE.md` には直近の値1ブロックと、歯止め・情報セルの定義（規則）だけが残っている。**以後の期の報告はこのファイルの冒頭（`## 現状値` の直後）に足す**。`CLAUDE.md` の現状値ブロックは差し替える（増やさない）。

**第484期で、編成の札の関係の見せ方を矢印に替えた**（指示書 `PHASE484_FORMATION_RELATIONS_SPEC.md`・報告 `design/PHASE484_FORMATION2.md`）。**画面だけ**——規則・版（`ChapterRule.V480`）・`compare`・`docs/` は動かない。関係のデータは `DemoApp/Map11Carry.cs`（線が運ぶもの・それを使う特性・列で変わる特性・席に関係しない特性の名指し）。**駒に新しい特性を付けたら、この 4 つのどれかに分ける**（門 `--form-relation-smoke`）。`Map11Relations` の得 ／ 損（`Sign`）は 2D の編成画面と会戦の台の線の色のために残っている。

**第483期で、3D の編成画面を「編成の札」（盤を隠さない下 1／3）に替えた**（指示書 `PHASE483_FORMATION_SCREEN_SPEC.md`・報告 `design/PHASE483_FORMATION.md`）。**画面だけ**——規則・版（`ChapterRule.V480`）・`compare`・`docs/` は動かない。3D では新しい札が既定（`Map11Main.Form3DDefault`）・今の 2D の編成画面は `--form-old` ／ F2 で残る。第482期の現状値（素材の道具 `tools/artgen`・1 回 4 枚／期 40 枚・候補は `design/art/_candidates/`・受け口は敵の顔 ／ 人物の絵 ／ 立ち絵の差分）は `design/PHASE482_ART_TOOL.md`。

**第478期で、遊ぶ 1 章の既定を `ChapterRule.V478` にした**（指示書 `PHASE478_STAGE12_NOHERO_SPEC.md`・報告 `design/PHASE478_STAGE12_NOHERO.md`・遊ぶ口のレビュー `design/PHASE478_PLAY_REVIEW.md`）。1-2 から門番の勇者を外し、本陣を 本陣の守り → 砦の守将（本陣の守り（重）×0.8 ／ ×0.8・賞金 ＋20）の連戦にした。期限 16。勇者が初めて現れるのは 1-3。`compare` ／ `docs/` は動いていない（BattleCore は触っていない）。`CLAUDE.md` の現状値から外した第476〜477期の文（逐語）: **最後に動かした期: 第477期**（1-2 の盤の作り直し `ChapterRule.V477` ／ `MapStage.Stage12Ch477`・**遊ぶ 1 章の既定**: 北 4 ／ 中 3 ／ 南 6 マス・中間拠点ごとの見返り（見張り台 レリック ／ 関所 金 ＋8 ／ 渡し場 金 ＋12）・歩くのは中の街道の部隊と湧きと予備隊（徴募兵）・本陣から引く先は取っている中間拠点・期限 14・3D は横に約 2 画面と画面の外の知らせ・`--chapter1-stage12-smoke`・`--map3d-play=p1|p2|p3`。報告は `design/PHASE477_STAGE12_BOARD.md`）。その前は第476期（1-1 に道を選ぶ理由 `ChapterRule.V476` ／ `MapStage.Stage11Ch476`: 関の賞金 ＋14（雑兵 ＋4）・始めの 4 部隊は待ち構える・最初の湧きは 6 刻目（傭兵崩れ・待ち構える敵の脇を抜ける）・本陣の守り ＋4・3D の画面の直し 14 点・`--chapter1-reason-smoke`・`--map3d-play=`。報告は `design/PHASE476_STAGE11_REASON.md`）

**第438期の段0 で、「試遊・呪い」を第437期の「試遊・呪い 萎縮」の並びに入れ替えた**（指示書 `PHASE438_MAP_GRAPH_SPEC.md`・報告 `design/PHASE438_MAP_GRAPH.md`）。ワタ・ムド・ウツ・クビ・ネル（`Presets.CurseDaunt437`）・旧の一覧は `Common.VersionsH437`。`compare` 0 セル・全66行 ／ 主判定19行 ／ 情報セルは動かない・`docs/` 差 0。本体は作戦マップ 1-1 の位置を盤 `MapGraph`（マスのグラフ）に持ち替えた（DemoApp だけ・規則と画面は不変）。

**第437期の段0 で、ウツの萎縮を規定化した**（指示書 `PHASE437_UTSU_DAUNT_SETTLE_SPEC.md`・報告 `design/PHASE437_UTSU_DAUNT_SETTLE.md`・器具 `utsu437`）。規定のウツ ＝ 第436期の U-d2（萎縮して迎えた一振りは全発が倍・旧は `UtsuH435`）。`compare` 0 セル・全66行 ／ 主判定19行 ／ 情報セルは動かない。`elite` は逆しま改 (クビ×ウツ) の近衛 94.0 → 100.0 ／ 大隊 1.0 → 55.5。試遊の台「試遊・呪い 萎縮」（ワタ・ムド・ウツ・クビ・ネル）を足し、「版・萎縮 ウツ」を外した。

**第436期は軽い期で、版 3 つ（規定は動かさない）**（指示書 `PHASE436_UTSU_DAUNT_SPEC.md`・報告 `design/PHASE436_UTSU_DAUNT.md`・器具 `utsu436`）。逆しまのウツが萎縮を読む版 U-d1（一撃が倍）／ U-d2（一振りが倍）／ U-d3（怯えを呪いに）（`UnitCatalog.UtsuUd1` ／ `UtsuUd2` ／ `UtsuUd3`・`All` の外）。クビの隣にいないウツは何も変わらず、推すのは U-d2（台1 大隊 +52・見張りに掛からない）。`compare` 0 セル・`docs/` は `units.md` の札の 3 行だけ・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台「版・萎縮 ウツ」を足した。

**第435期は Phase 0 で、測るだけ（規定も版も engine も動かさない）**（指示書 `PHASE435_BOSS_ZERO_PHASE0_SPEC.md`・報告 `design/PHASE435_BOSS_ZERO_PHASE0.md`・器具 `boss435`）。反撃 ／ 破片 ／ 自傷のボス 0% の理由を 3 軸 × 2 台 ＋ 対照 3 台で並べた。ボスの門（1 手番 1,200 の回復）の抜け道は瞬間の大打点か最大 HP の削り（ネル ／ ウツ）の 2 つだけで、3 軸の主な型は同じ「1 手番に 1,200 を入れられない」。2 つ目の型は軸ごとに違う（反撃 起点が少ない ／ 破片 回復に負ける ／ 自傷 先に崩れる）。`compare` 0 セル・`docs/` は動かない。駒の調整はここで一段落。

**第434期の段0 で、ソムの光の衣の雷の返しを規定化した**（指示書 `PHASE434_SOM_VEIL_SETTLE_SPEC.md`・報告 `design/PHASE434_SOM_VEIL_SETTLE.md`・器具 `som434`）。規定のソム ＝ 第433期の RBb-gx（敵の直の刃が衣を砕いたとき、砕いた敵と両隣が帯電・ソム 1 人につき 1 ターン 1 回・勇者には返さない）。旧は `UnitCatalog.SomH433`。`compare` 1 行 1 セル（感電 (シガ×カタ×ソム) 第5波 99.0 → 100.0）・全66行 100 / 99.3 / 99.5 / 98.5 / 99.0（表示は同じ）・主判定19行は動かない・情報セル 全66行 24 → 23 ／ 主判定 10。照合の差 18 本のうち現役網の内は `spread` だけで固定 0 本・外の 17 本は封印。試遊の台を「試遊・光の衣 ソム」に改めた。

**第433期は軽い期で、版 2 つ（規定は動かさない）**（指示書 `PHASE433_SOM_VEIL_BRAKE2_SPEC.md`・報告 `design/PHASE433_SOM_VEIL_BRAKE2.md`・器具 `som433`）。RB-b ＋ 勇者には返さない（x）に、ソムの全体で 1 ターン 1 回（RBb-gx）／ 左右だけ（RBb-lx）を重ねた版（`UnitCatalog.SomRBbgx` ／ `SomRBblx`・`All` の外）。ボスはどれも規定と同じ。寄せ集めの精鋭 3 セルのうち 2 セル以上を +20〜+40 に収める版は無く（継ぎ当ての近衛が崖）、推すのは gx。`compare` 0 セル・`docs/` は `units.md` の札の 2 行だけ・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台「版・光の衣 ソム」を RBb-gx に差し替えた。

**第432期は軽い期で、版 3 つ（規定は動かさない）**（指示書 `PHASE432_SOM_VEIL_BRAKE_SPEC.md`・報告 `design/PHASE432_SOM_VEIL_BRAKE.md`・器具 `som432`）。第431期の RB-b に歯止めを 1 つずつ重ねた版 RBb-t（味方 1 体 1 ターン 1 回）／ RBb-n（砕いた敵だけ）／ RBb-x（勇者には返さない）（`UnitCatalog.SomRBbt` ／ `SomRBbn` ／ `SomRBbx`・`All` の外）。ボスを規定に戻すのは x だけで、寄せ集めの精鋭は t と n が台ごとに逆向きに外れ、線 1〜4 を全部通る版は無かった。`compare` 0 セル・`docs/` は `units.md` の札の 3 行だけ・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台「版・光の衣 ソム」を RBb-x に差し替えた。

**第431期は軽い期で、版 3 つ（規定は動かさない）**（指示書 `PHASE431_SOM_VEIL_SHOCK_SPEC.md`・報告 `design/PHASE431_SOM_VEIL_SHOCK.md`・器具 `som431`）。ソムの光の衣に雷の返しを足す版 RB-1 ／ RB-b ／ RB-c（`UnitCatalog.SomRB1` ／ `SomRBb` ／ `SomRBc`・`All` の外）——敵の直の刃が衣を削る ／ 砕くと、その敵と隣が帯電する（RB-c は捨てた光を溜めて砕けたときに撒く）。感電の台の精鋭は動かず、寄せ集めの精鋭（0〜9 → 96〜100）と打ち返しの行のボス（3 → 59〜84）が大きく上がった。`compare` 0 セル・`docs/` は `units.md` の札の 3 行だけ・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台「版・光の衣 ソム」を足し、鎖の終端 `VersionsH407` が外す。

**第430期は Phase 0 で、測るだけ（規定も版も動かさない）**（指示書 `PHASE430_SOM_ROBE_PHASE0_SPEC.md`・報告 `design/PHASE430_SOM_ROBE_PHASE0.md`・器具 `som430`）。ソムの光の衣の中身（光の溢れを破片に足す・上限は破片の合計が最大HPの 40%）と、今の戦いで衣がしていることを並べた。衣なしの対照との差 ±10 は 35 セル中 4（感電の台の精鋭 ／ ボス）・本編は差 0。吸うのは敵の直の刃と味方の側の感電の連鎖で、背いた召喚獣からは 0%。溢れの 82% を上限で捨てている。雷の性質を足す 4 方向の口と予測を並べ、方向はポンが選ぶ。engine は計数の枝だけで、`compare` 0 セル・`docs/` は動かない・全66行 ／ 主判定19行 ／ 情報セルは動かない。

**第429期の段0 で、導火線のチリを規定化し、鱗のウロを退役させた**（指示書 `PHASE429_CHIRI_SETTLE_SPEC.md`・報告 `design/PHASE429_CHIRI_SETTLE.md`・器具 `chiri429`）。規定のチリ ＝ 第428期の BM-emx（敵の最前列の 2 体と両隣の味方に仕掛け、敵の爆弾はこちらの直の刃・味方の爆弾は敵の直の刃で 3 度縮んで爆ぜる・味方の爆弾は向かいの敵へ・刻みでは縮まない）。ウロは `Retired` の末尾（旧は `UnitCatalog.UroH428`）で、ウロを使う `compare` ／ 交差帯の 5 行は旧のウロのまま。`compare` 0 セル・`elite` 0 行・全66行 ／ 主判定19行 ／ 情報セルは動かない。ロスターは 52 枚のまま（入れ替え 6 度目）。照合の差 9 本は現役網の外で固定 0 本・封印。試遊の台「版・導火線 チリ」→「試遊・導火線 チリ」。段1 で爆弾の表示専用の出来事を足した（盤面は動かない）。

**第428期は軽い期で、版 1 つ（規定は動かさない）**（指示書 `PHASE428_CHIRI_FINAL_SPEC.md`・報告 `design/PHASE428_CHIRI_FINAL.md`・器具 `chiri428`）。導火線のチリの最終形の候補 BM-emx（`UnitCatalog.ChiriBMemx` ＝ 敵に仕掛ける ＋ 隣の味方の爆弾は向かいの敵へ ＋ 刻みでは縮まない・第427期の札の組み合わせだけ）を測った。寄せ集め 6 行（チリの隣に盾役）で、素体より精鋭で +10 以上が 4 行・−10 は 0 行。燃焼の台の敵の爆弾は BM-em の 4.9 倍重い。ウロの退役の下見では、ウロを素体に替えた差は最大 −8 で、現役網でウロを名で引く器具は 0 本。`compare` 0 セル・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台「版・導火線 チリ」を BM-emx（礫のウロの席）に入れ替えた。

**第427期は軽い期で、版だけ（規定は動かさない）**（指示書 `PHASE427_CHIRI_SPEC.md`・報告 `design/PHASE427_CHIRI.md`・器具 `chiri427`）。第426期の爆弾のウケを「導火線のチリ」（`Id = "chiri"`）に改め、敵にだけ仕掛ける版 BM-e ／ BM-ex ／ BM-em（`UnitCatalog.ChiriBMe` ／ `ChiriBMex` ／ `ChiriBMem`・素体 `ChiriBM0`）を測った。爆弾はこちらの直の一撃（BM-e は刻みも）でしか縮まず、前列が無ければ最も前の列（ボス）にも置く。engine は第426期の窓口に枝を足しただけで、第426期の版の出力は 1 バイトも動かない。4 台の 4 波平均は素体と ±0〜+5（BM-em の刻み ノミだけ +13）で線 1 は通らず、寄せ集めは精鋭で大きく上がった（耐久 大隊 0 → 98）。`compare` 0 セル・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台「版・爆弾 ウケ」を「版・導火線 チリ」に入れ替え、鎖の終端 `VersionsH407` が外す。

**第426期は軽い期で、版だけ（規定は動かさない）**（指示書 `PHASE426_BOMB_SPEC.md`・報告 `design/PHASE426_BOMB.md`・器具 `bomb426`）。ウケの枠の新駒「爆弾」の版 BM-h ／ BM-f ／ BM-hc（`UnitCatalog.UkeBMh` ／ `UkeBMf` ／ `UkeBMhc`・素体 `UkeBM0`・`Id = "uke"`・仮名「爆弾のウケ」・`All` の外）——手番で隣の味方と敵の前列の 1 体に爆弾を置き、持ち主が 3 度 HP を減らされると浴びた量の半分（BM-f は全量）を持ち主と隣に撒く。engine に窓口 2 本（`PlantBombs426` ／ `ApplyDamageCore` の最後の `BombAfterHit426`）。爆弾はよく鳴るが、自爆の戦が 24〜100% で、素体より上なのは「試遊・刻み ノミ」の後1（大隊でノミが敵の爆弾を起爆）だけ。`compare` 0 セル・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台に「版・爆弾 ウケ」を足し、鎖の終端 `VersionsH407` が外す。

---

## 現状値

**第482期の差し替えの前の `CLAUDE.md` の現状値の頭の段落（逐語）**:

**最後に動かした期: 第481期**（**画面だけ**・規則と版は第480期のまま `ChapterRule.V480`: ストーリーパート——会話の画面 `StoryScene`（背景は今の盤を暗く・ぼかす／立ち絵 左右／帯は下 1／4／内心は紺・斜体／影の人物）を 1 章の 4 か所に（1-1 の前・各ステージの結果の後）。台本は `DemoApp/story/chapter1.txt`（コードの外・`StoryScript`）。門・器具・遊ぶ口は既定で飛ばす（`--story` で出す・`--no-story`）。ステージの結果は右 1／3 の札・遊ぶ起動の既定は「1 章」・殿の帯「殿が足を止めた」／「止められなかった」・曲の口 `story.ogg`。門 `--story-smoke`・場面 `,story-all`。報告は `design/PHASE481_STORY_PART.md`・レビュー `PHASE481_PLAY_REVIEW.md`）。その前は第480期（1-3「狩る者」`ChapterRule.V480`・**遊ぶ 1 章の既定**・`--chapter1-hunter-smoke`・`,m3d-h-all`・報告 `design/PHASE480_STAGE13_HUNTER.md`）・第479期（窓を減らした 3D の画面 `ChapterRule.V479`・遭遇の台・説明はセリフ `Map11Lines.cs`・`--chapter1-keep-smoke`）・第478期（1-2 から勇者を外す `ChapterRule.V478`・砦の守将・`--chapter1-nohero-smoke`）・第477期（1-2 の盤 `ChapterRule.V477`・`--chapter1-stage12-smoke`）・第476期（1-1 に道を選ぶ理由 `ChapterRule.V476`・`--chapter1-reason-smoke`）・第475期（加入の表 35 体 `RosterRule.V475`）・第474期（1-1 の盤を非対称に `ChapterRule.V474`・ほかの版は `--chapter1-rule=`）・第473期（ネルの漏れ・**採らなかった**）・第472期（`--axis-diag`）・第471期（1-1 を教習の重さに）・第470期（投資は 1-2 から）・第469期（加入の表）・第468期（盤と金の札）・第467期（軸への投資）・第466期（遊びの写し `PlayLog`・`--foe-weight`）・第465期（勇者の回復なし）・第464〜463期（☆）・第462期（敵の倍率）・第461期（持ち越し）・第460期（1 章の連なり `Chapter1`）。各期の一行は `design/PHASE_INDEX.md`。

### 第480期まで `CLAUDE.md` の「現状値」の頭にあった段落（第481期に逐語で移した）

**最後に動かした期: 第480期**（1-3「狩る者」`ChapterRule.V480` ／ `MapStage.Stage13Ch480` ／ `HeroRule.V480`・**遊ぶ 1 章の既定**: 優勢からの逆転と撤退戦——道 7／6／7・中間拠点 2 つで門が開いた刻の終わりに勇者（HP ×8・攻 ×2.5・1 刻 2 歩）・目標は「生きて拠点へ戻れ」・勝ちは 生還 ／ 勇者は退いた（HP 半分）・殿（自分から入る ／ 行き先が勇者のマス）は戦闘 4 ターン以上で足を止める・撤退中は手札の出し入れなし・前半の期限 12。3D の登場の演出・足止めの印・曲の口 `design/MAP_AUDIO.md`・敵の特徴の印。門 `--chapter1-hunter-smoke`・場面 `,m3d-h-all`・遊ぶ口 `--map3d-play=ha|hb1|hb2|hb3|hc|hd|hn`。報告は `design/PHASE480_STAGE13_HUNTER.md`・レビュー `PHASE480_PLAY_REVIEW.md`）。その前は第479期（窓を減らした 3D の画面 `ChapterRule.V479`・遭遇の台・説明はセリフ `Map11Lines.cs`・`--chapter1-keep-smoke`）・第478期（1-2 から勇者を外す `ChapterRule.V478`・砦の守将・`--chapter1-nohero-smoke`）・第477期（1-2 の盤 `ChapterRule.V477`・`--chapter1-stage12-smoke`）・第476期（1-1 に道を選ぶ理由 `ChapterRule.V476`・`--chapter1-reason-smoke`）・第475期（加入の表 35 体 `RosterRule.V475`）・第474期（1-1 の盤を非対称に `ChapterRule.V474`・ほかの版は `--chapter1-rule=`）・第473期（ネルの漏れ・**採らなかった**）・第472期（`--axis-diag`）・第471期（1-1 を教習の重さに）・第470期（投資は 1-2 から）・第469期（加入の表）・第468期（盤と金の札）・第467期（軸への投資）・第466期（遊びの写し `PlayLog`・`--foe-weight`）・第465期（勇者の回復なし）・第464〜463期（☆）・第462期（敵の倍率）・第461期（持ち越し）・第460期（1 章の連なり `Chapter1`）。各期の一行は `design/PHASE_INDEX.md`。

### 第479期まで `CLAUDE.md` の「現状値」の頭にあった段落（第480期に逐語で移した）

**最後に動かした期: 第479期**（窓を減らした 3D の画面 `ChapterRule.V479`・**遊ぶ 1 章の既定**: 遭遇・連戦・迎撃は盤を隠さない「遭遇の台」（下 1／3・勝ち目の印）・説明はセリフ `Map11Lines.cs`・遭遇で引き返せる・連戦で引いた隊は待つ・本陣は守将 ×1.2・守り ×1.3（線 D・E は外した）・`--chapter1-keep-smoke`。報告は `design/PHASE479_LESS_WINDOWS.md`）。その前は第478期（1-2 から勇者を外す `ChapterRule.V478`・砦の守将・期限 16・`--chapter1-nohero-smoke`）・第477期（1-2 の盤 `ChapterRule.V477`・`--chapter1-stage12-smoke`・`--map3d-play=p1|p2|p3`）・第476期（1-1 に道を選ぶ理由 `ChapterRule.V476` ／ `MapStage.Stage11Ch476`・`--chapter1-reason-smoke`）・第475期（加入の表の直し `RosterRule.V475` ／ `ChapterRule.V475`・体験版は 35 体: ウツ・ワタは 1-2 から・ハギは 1-3 から・`--chapter1-roster35-smoke`・第476期に遊ぶ 1 章の既定へ）・第474期（1-1 の盤を非対称に `ChapterRule.V474` ／ `MapStage.Stage11Ch474`・峠の関は動かない ＋ 制圧したら勝ち・`--chapter1-asym-smoke`・ほかの版は `--chapter1-rule=`）・第473期（ネルの漏れの 3 版 `StarRule.V473f` ほか・**採らなかった**・`--nel-leak`）・第472期（弱い 4 軸の診断 `--axis-diag`）・第471期（1-1 を教習の重さに `ChapterRule.V471`・`RosterRule.V471`・`--roster33-audit`）・第470期（投資は 1-2 から `InvestRule.V470`）・第469期（加入の表 `RosterRule.V469`）・第468期（盤と金の札 `Doctrine`）・第467期（軸への投資）・第466期（遊びの写し `PlayLog`・`--foe-weight`）・第465期（勇者の回復なし）・第464期（☆の強化 `StarRule.V464`）・第463期（☆の重ね）・第462期（1 章の敵の倍率）・第461期（1 章の持ち越し）・第460期（1 章の連なり `Chapter1`）。各期の一行は `design/PHASE_INDEX.md`。

### 第478期まで `CLAUDE.md` の「現状値」の頭にあった段落（第479期に逐語で移した）

**最後に動かした期: 第478期**（1-2 から勇者を外す `ChapterRule.V478` ／ `MapStage.Stage12Ch478`・**遊ぶ 1 章の既定**: 本陣は 本陣の守り → 砦の守将（本陣の守り（重）×0.8 ／ ×0.8・賞金 ＋20・動かない）・期限 16・勇者は 1-3 から・3D は出来事の窓と中間拠点の旗と名札・`--chapter1-nohero-smoke`。報告は `design/PHASE478_STAGE12_NOHERO.md`）。その前は第477期（1-2 の盤 `ChapterRule.V477` ／ `MapStage.Stage12Ch477`: 北 4 ／ 中 3 ／ 南 6 マス・中間拠点ごとの見返り・歩くのは中の街道・`--chapter1-stage12-smoke`・`--map3d-play=p1|p2|p3`）

**第425期の段0 で、ノミを規定化した**（指示書 `PHASE425_NOMI_SETTLE_SPEC.md`・報告 `design/PHASE425_NOMI_SETTLE.md`・器具 `nomi425`）。規定のノミ ＝ 第424期の NM-wc（旧 − `CarveOnce` ＋ `CarveReadCap`・毎発刻み、読みの上乗せは一発に 20 まで）・旧は `UnitCatalog.NomiH424`。`compare` 4 行 4 セル（ノミ単騎 ／ 刻み×抉り ／ 刻み×澱み ／ 見境の第5波がすべて 100 に・期待値と 0 セルで一致・ノミのいない行は 0 セル）・全66行の第五波 98.2 → 99.0・主判定19行の第五波 97.4 → 99.1・情報セル 28 / 11 → 24 / 10（第五波 95% 超の行 59 → 61・(G9) の注意）。`elite` はノミの 7 行（大隊 ノミ単騎 0 → 100・刻み×抉り 0 → 100・逸らし改 58.0 → 98.5・見境 16.0 → 13.0 ほか）。照合 full（docs 再生成の後）の差 34 本のうち現役網の内は `docs/` を今読む `spread` だけ（`shockdigest m218` ／ `m219` は `Common.PinN424f` で固定して一致）・外の 33 本は封印。試遊の台「版・刻み ノミ」→「試遊・刻み ノミ」。

**第424期は軽い期で、版だけ（規定は動かさない）**（指示書 `PHASE424_NOMI_CAP_SPEC.md`・報告 `design/PHASE424_NOMI_CAP.md`・器具 `nomi424`）。刻みのノミの版 NM-wa ／ NM-wc ／ NM-w1（`UnitCatalog.NomiNMwa` ／ `NomiNMwc` ／ `NomiNMw1`）——NM-w の読みに上限を足す。ノミ単騎の 4 波平均は 25.0 ／ 75.0 ／ 100 で、上限の 2 版はボスが 0（ボスは 1 手番の量の門）。`compare` 0 セル・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台「版・刻み ノミ」のノミを NM-w3 から NM-wc に替えた（名前と並びはそのまま）。

**第423期は軽い期で、版だけ（規定は動かさない）**（指示書 `PHASE423_NOMI_WOUND_SPEC.md`・報告 `design/PHASE423_NOMI_WOUND.md`・器具 `nomi423`）。刻みのノミの版 NM-w ／ NM-w3（`UnitCatalog.NomiNMw` ／ `NomiNMw3`）——連打は残し、1 発ごとに傷を刻む。ボスの穴は塞がったが、読みが三角数で伸びて効きすぎた（ノミ単騎 4 波とも 100）。`compare` 0 セル・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台「版・彫り ノミ」を「版・刻み ノミ」（ノミ単騎・NM-w3）に入れ替え、鎖の終端 `VersionsH407` が外す。

**第422期は軽い期で、版だけ（規定は動かさない）**（指示書 `PHASE422_NOMI_CHISEL_SPEC.md`・報告 `design/PHASE422_NOMI_CHISEL.md`・器具 `nomi422`）。刻みのノミの一点彫りの版 NM-c ／ NM-cs ／ NM-cb（`UnitCatalog.NomiNMc` ／ `NomiNMcs` ／ `NomiNMcb`）——連打を外して単発にし、同じ敵を彫るほど一撃が重くなる。ボスは動かず、燃焼×刻みで旧の連打（被弾の燃焼を 1 発ごとに回す）の価値が見えた。`compare` 0 セル・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台に「版・彫り ノミ」を足し、鎖の終端 `VersionsH407` が外す。

**第421期の段0 で、セッキを規定化した**（指示書 `PHASE421_SEKKI_SETTLE_SPEC.md`・報告 `design/PHASE421_SEKKI_SETTLE.md`・器具 `sekki421`）。規定のセッキ ＝ 第420期の SW-n（呑んで庇う・呑んだ仲間は次のターンの終わりまで盤面から外れる）・旧は `UnitCatalog.SekkiH420`。Phase 0 の横並びでは突出しなかった（止める線に当たらない）。`compare` 1 行 1 セル（後衛特化+後備え 第4波 100 → 99.5）・全66行 ／ 主判定19行の丸めは動かない・情報セル 27 / 10 → 28 / 11。`elite` は死の連鎖+後備え 大隊 100 → 68.0。照合の差は現役網の内では `docs/` を今読む 2 本だけで固定 0 本・外の 27 本は封印。試遊の台「版・呑み セッキ」は外した。

**第420期の段0 で、リリの駆け寄りの差し引きを直した**（指示書 `PHASE420_SEKKI_DIGEST_SPEC.md`・報告 `design/PHASE420_SEKKI_DIGEST.md`・器具 `lili420`）。差し引き（`KissRushDeduct`）は注ぎが受け取られた駆け寄りだけにした（支援拒否 ／ 満タン ／ 止められたときは引かない・反転は受け取ったに数える）。旧は `UnitCatalog.LiliH419`（差し引きの札だけを旧の挙動の印 `KissRushDeductAny` に替えた写し・R427）。`compare` 0 セル・全66行 ／ 主判定19行 ／ 情報セルは動かない。`elite` は近衛 5 行（分かち×逆しま 89.5 → 100 ほか）。照合の差は現役網の外の 11 本だけで、固定 0 本・封印。本体は版だけで、セッキの呑みの版 SW-n ／ SW-nd（`UnitCatalog.SekkiSWn` ／ `SekkiSWnd`・札 `SlimeGulpLate` ／ `SlimeDigest`）を測った。どちらも号令 ／ 灯が読む通貨を書かず（0.00 ／戦）、デバフ台の上がり幅が手番台をさらに上回った。試遊の台「版・呑み セッキ」は SW-nd に入れ替えた。

**第419期は軽い期で、版だけ（規定は動かさない）**（指示書 `PHASE419_SEKKI_SWALLOW_SPEC.md`・報告 `design/PHASE419_SEKKI_SWALLOW.md`・器具 `sekki419`）。人呑みのセッキの規定（K1）の上に「呑む」の版 SW-a（仲間を呑んで守る・`SlimeGulpAlly`・倒れる一撃を 1戦2回 呑んで代わりに受け、呑まれた仲間はそのターン動けない）／ SW-e（敵を呑む・`SlimeGulpFoe`・溢れの弾き返しの代わりに最も弱った敵を 2 ターン呑む）／ SW-ae（`UnitCatalog.SekkiSWa` ／ `SekkiSWe` ／ `SekkiSWae`・`All` の外）。SW-a は 芯4枚 4 波平均 76.5 → 84.5・呪いの台（クビ → セッキ）64.2 → 77.8 だが、呑まれた仲間を号令 ／ 灯が読んだのは 0.00〜0.05 ／戦（呑まれるのはガンとトモ）で手番の軸の通貨は書かない・デバフ軸の上がりの方が大きい（ツギ化の疑い）。芯4枚のボスは 61 のまま。SW-e は強4 でしか呑まず（0.37 ／戦・吐き出しの傷は軛で 25）、寄せ集めの 逆しま+後備え を 75.0 → 32.2（溢れの弾き返しが決め手だった・(G2) では制約）。試遊の台「版・呑み セッキ」（芯4枚 × SW-a）。`compare` 0 セル。Phase 0 (c): 分かち×逆しま 近衛の落ちは、支援を拒むガルドへの駆け寄りが痛みを差し引いて口づけ ／ 儀式を縮め、ドハが倒れるため。

**第418期の段0 で、リリを規定化した**（指示書 `PHASE418_LILI_SETTLE_SPEC.md`・報告 `design/PHASE418_LILI_SETTLE.md`・器具 `lili418`）。規定のリリ ＝ 第417期の LK-1m-s（旧の8枚 ＋ 駆け寄る口づけ・手番では移さない・痛みの差し引き・駆け寄りでは聖痕なし）・旧は `UnitCatalog.LiliH417`。`compare` 1 行 1 セル（反撃 (ヒサ×カド) 第2波 99.5 → 100）・全66行 ／ 主判定19行の丸めは動かない・情報セル 28 → 27。R426 で旧に固定したのは現役網の内の `shockdigest` ／ `fireburst digest` ／ `enemyfire digest`（`Common.PinL418` ／ `Pin418`）だけで、外の器具は封印（一覧は報告 §1-2）。試遊の台は「版・LK-1m 呪い」ほか5台を外し、「試遊・リリ 呪い」「試遊・リリ 紅」を足した（鎖の終端 `VersionsH407` が `VersionRows418` で外す）。本体は版だけで、上限2 の LK-2m-s（`UnitCatalog.LiliLk2ms`・試遊の台「版・2回 リリ 呪い」）を測り、反撃が −8.2pt で線を越えたので上限は 1 のまま。

**第417期は軽い期で、版だけ（規定は動かさない）**（指示書 `PHASE417_LILI_RUSH2_SPEC.md`・報告 `design/PHASE417_LILI_RUSH2.md`・器具 `lili417`）。駆け寄る口づけの絞り込みの版 LK-1m-d ／ LK-1m-s ／ LK-1m-p ／ LK-2m（`UnitCatalog.LiliLk1md` ／ `LiliLk1ms` ／ `LiliLk1mp` ／ `LiliLk2m`）——4 版とも LK-1m に「駆け寄った一撃を手番の痛みから引く」を足し、聖痕なし ／ 狙われた仲間だけ ／ 1ターン2回を1つずつ載せた。`compare` 0 セル・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台は「版・LK-1 呪い」「版・LK-1 紅」「版・LK-2 呪い」を外し、「版・LK-1m-s 呪い」「版・LK-1m-s 紅」「版・LK-1m-p 呪い」「版・LK-2m 呪い」を足した（鎖の終端 `VersionsH407` が `VersionRows417` で外す）。engine には `HitFrame.Splash` を足した（読むのは LK-1m-p だけ）。

**第416期は軽い期で、版だけ（規定は動かさない）**（指示書 `PHASE416_LILI_RUSH_SPEC.md`（受け取った名は `PHASE415_LILI_RUSH_SPEC.md`）・報告 `design/PHASE416_LILI_RUSH.md`・器具 `lili416`）。リリの駆け寄る口づけの版 LK-1 ／ LK-2 ／ LK-1m（`UnitCatalog.LiliLk1` ／ `LiliLk2` ／ `LiliLk1m`）——仲間が殴られると殴った敵に駆け寄って吸い、殴られた本人に注ぐ（状態と強弱の移しも本人へ）。`compare` 0 セル・全66行 ／ 主判定19行 ／ 情報セルは動かない。試遊の台に「版・LK-1 呪い」「版・LK-1 紅」「版・LK-2 呪い」「版・LK-1m 呪い」を足し、鎖の終端 `VersionsH407` が `VersionRows416` で外す。engine には `HitFrame` の `BurnTick` ／ `HexShare` と `OutOfTurnRoute.KissRush` を足した（読むのはこの札だけ）。

**第415期は小さな期・表示専用**（指示書 `PHASE415_SCRIPT_EVENTS_SPEC.md`・報告 `design/PHASE415_SCRIPT_EVENTS.md`・盤面は動かさない）。デバフ軸の演出（`CODEX_BRIEF_DEBUFF.md` §4）に要る台本の出来事を3つ足した。カーズの印（`StatusGain` `karz_mark`・カーズの手番の `Skill` にも印の敵）、ウツの手数（`utsu_hits`・手数が変わった瞬間と開戦の初期値）、ワタの引き受け（`wata_take`・新しい欄 `FromId` ＝ 元の受け手）。指示書は「受け手ワタの `StatusGain` に元の受け手を載せる」だったが、その出来事はもともと無かった（渡しはワタの攻撃力を引かない）ので新設した。`compare` 0 セル。`docs/` の差は情報行 2 行（`watch.md` の初期化子の数・`roster_audit.md` の秒数）。`shockdigest` は新しい欄と出来事を数えないようにした（第291期と同じ作法）。器具は `script415`。

**第414期は数えるだけの期**（指示書 `PHASE414_AXES_RECHECK_SPEC.md`・報告 `design/PHASE414_AXES_RECHECK.md`・規則も版も足さない・器具 `inv414`）。第348期 §3 の軸の横並びを、いまの規定（`inv348` の古い期への固定を外した）と、デバフの行を「試遊・呪い」「試遊・カーズ 呪い」に替えた台で取り直した。デバフは勝率の物差しでは並んで1位（単独 0）・ボスで味方が倒れない。速さ ／ 的 ／ 強 2〜5 では上に軸がある。速さの芯はウツとムドの2枚。ムドは呪いの書き手（ネル）とウツのいる台でだけ強く、他の軸の汎用の駒ではない。ワタの死は倒しT に響かず、回復を入れる理由は数字に出ない。第348期の後に規定を作り替えた駒のいない移動 ／ 感電は、第348期の表と1セルも動かない。

**第413期は段0 が規定化、本体が軽い期（版だけ）**（指示書 `PHASE413_WATA_GIFT_SPEC.md`・報告 `design/PHASE413_WATA_GIFT.md`・段0 と本体はコミットを分けた）。段0 は規定のムドを第412期の M-ud（M1＋M2 ＋ 呪いの一撃で怒る ＋ 殴り返しが敵を弱らせる）にした（旧は `UnitCatalog.MudoH412`）。`compare` 0 セル・`elite` 6 セル・`wata413 s0` で台の数字が第412期の M-ud と 8 セル同じ。R426 に従い、旧を読む器具は現役網の内の `shockdigest` だけを `Common.PinM412` で固定し、外の 42 本は封印した（一覧は報告 §1）。DemoApp の `NineWaveCheck` が ×（既定の編成 × 精鋭・近衛の再生が攻撃力 0 の駒の一振りで止まる・エンジンは決着する・DemoApp の演出の不具合）。本体はワタの渡し手番の版 W-u ／ W-m（`WataWu` ／ `WataWm`・`Actions = [Skill]`）と試遊の台「版・W-u 呪い」「版・W-m 呪い」。鳴るのはボスの T2・T3 の2回で、W-u はボスを 6.0 → 4.0T に縮める。精鋭 ／ 強4 では、T1 は配りが重荷を吸い、ワタが T1.6〜2.6 に倒れ、押し付けた敵が後列で届かないので、ほとんど鳴らない。

**第412期は軽い期で、版だけ（規定は動かさない）**（指示書 `PHASE412_MUDO_LOOP_SPEC.md`・報告 `design/PHASE412_MUDO_LOOP.md`）。ムドの見直し①として、規定のムド（M1＋M2）の上に札を足す版 M-u（呪いの一撃で怒る・`MudoStrikeRage`）／ M-d（殴り返しが敵を弱らせる・`MudoMireDull`）／ M-ud を作り、「試遊・呪い」「試遊・カーズ 呪い」× 4 波と、`compare` のムドの 9 行の写しで測った。M-u はウツの発を燃料に毎ターン暴発する（強4 の暴発 4.4 → 12.5 回・ムドが倒れる割合 98% → 3%・試遊・呪いの強4 79 → 100%）。`compare` 0 セル。試遊の台「版・M-ud 呪い」を足し、過去の器具の一覧（`Common.VersionsH407`）からは外した。作法の則 R426 を足した（転生・規定の切替のとき、現役網の外の器具は固定せず封印する）。

**第411期は規定化の期で、カリの転生（第407〜410期）を規定にした**（指示書 `PHASE411_KARZ_SETTLE_SPEC.md`・報告 `design/PHASE411_KARZ_SETTLE.md`）。規定のカリ ＝ 祟りのカーズ（第410期の KZ-90・HP 90 ／ 攻 4 ／ 速 9・札 `KariMarkDeepen`・`Id = "kari"` のまま）、旧の駆り立てのカリは `UnitCatalog.KariH406`。`compare` の2行は新しいカーズで作り替えて「刻み (カーズ×ドルガ)」「刻み改 (カーズ×死軸)」に改名した（刻み 第2波 47.0 → 98.0 ／ 第5波 96.5 → 90.0・刻み改 第3波 77.0 → 94.5 ／ 第5波 90.0 → 98.0・`elite` 3 セル・ほかの行 0）。全66行 100 / 99.3 / 99.5 / 98.5 / 98.2・主判定19行の第五波 97.4% は動かない・情報セル 28 / 10 も動かない。過去の器具は `Common.PinK406`（古い口の終端 `PinS325` ／ `PinH401`〜`PinH404` の後ろ）・`CompareBuildsH410`（旧の行名 ＋ 旧のカリ・`CompareBuildsH384` の根元）・`AllH410` ／ `EveryoneH410`・`CompareT0`・`VersionsH410` で旧に固定し、カリ ／ ロスター ／ `compare` の行を直に読む器具を直した（凍結庫の本は HEAD の worktree と出力を突き合わせた・`docs/` と突き合わせる自己検査だけは今の行のまま）。試遊の台は「試遊・カーズ 呪い」（規定のカーズ）を足し「版・K-k 呪い」を外した。`docs/` は全部再生成した（`checkup` の札の分類に `KariMarkDeepen` を足してから `roster audit`）。

**第410期は軽い期で、規定を動かさず祟りのカーズ（K-d0）の HP を2点で測った**（指示書 `PHASE410_KARZ_HP_SPEC.md`・報告 `design/PHASE410_KARZ_HP.md`）。K-d0 を採って名前を「祟りのカーズ」にし（`Id = "kari"` のまま）、HP 62 ／ 90 の2版（`UnitCatalog.KariKz62` ／ `KariKz90`）を第409期の 25 並びで並べた。KZ-90 はワタ → カーズ前1 で強4 68 → 100（カーズの倒れるT 2.6 → 3.6・印 2.1 → 3.2 体）。素体でも HP 90 で強4 34 → 78 になるので、上がった分の半分以上は体の効き。ボスは札が無いと 0%。寄せ集めは素体 HP 90 と全セル同じ。試遊の台「版・K-d 呪い」を「版・カーズ 呪い」（KZ-90）に改名した。`compare` 0 セル（全66行・主判定19行・情報セル 28 / 10 は第405期のまま）・`docs/` は差 0（札を足していないので `units.md` も動かない）。第408期に試遊の台を足したとき、過去の器具が読む一覧の鎖（`Common.VersionsH404` ほか）の終端からその台を外し忘れていて、`sh384`〜`sh405` の check が × になっていたのを `Common.VersionsH407` で直した（照合は `full` 218 本で × の増え 0）。

**第409期は軽い期で、規定を動かさず K-d を絞り込んだ**（指示書 `PHASE409_KARI_KD_SPEC.md`・報告 `design/PHASE409_KARI_KD.md`）。K-d1 往復止め（`UnitCatalog.KariKd1`）と K-d0 引きずり出し無し（`KariKd0`・累計の大きい呪われた敵に1手番1体ずつ「殴るたび −4」を付ける・的の固定なし）を足し、「試遊・呪い」から1枚を外してカリを5通りに挿した 25 並びで K-d と素体 攻4 と並べた。K-d0 は K-d と同じかそれ以上（ボスは全並びで同じ・強4 の最良 62 → 68）で、引きずり出しは要らなかった。K-d1 は往復を消し、勝率は変わらない。カリ後列の並びは、ワタの前1 以外に挿すと残りの駒が席を離れて崩れ、強4 は最良 7%。寄せ集めは素体と同じ。「版・K-d 呪い」を K-d0 に入れ替えた。`compare` 0 セル（全66行・主判定19行・情報セル 28 / 10 は第405期のまま）・`docs/units.md` に札の 2 行（保持者なし）だけ。

**第408期は軽い期で、規定を動かさずカリの転生の版を 2 つ並べた**（指示書 `PHASE408_KARI_VERSIONS_SPEC.md`・報告 `design/PHASE408_KARI_VERSIONS.md`）。段0 で敵側の弱体の累計を出し（`kari407 cum`）、K-k 刻む（`UnitCatalog.KariKk`・累計 ÷ 4 発・上限 8・攻 6）と K-d 駆り立てる（`KariKd`・後列の呪われた敵を前へ・殴るたび −4・的はカリ・攻 4）を「試遊・呪い」の1席をカリに替えた 5 並びで測った。K-k は開戦の味方への弱体で攻が 0 になり働かない（素体と差 0〜+2）。K-d は −4 がボスに効いて素体 0% → 100%、強4（ワタ → カリ）は素体 34 → 62。寄せ集め（`compare` のカリの2行の写し）はどちらも素体と同じ。試遊の台「版・K-k 呪い」「版・K-d 呪い」を足した（`Presets.Versions`）。`compare` 0 セル（全66行・主判定19行・情報セル 28 / 10 は第405期のまま）・`docs/units.md` に札の 2 行（保持者なし）を足しただけで、ほかの `docs/` は再生成していない。

**第407期は軽い期で、Phase 0 だけをした——規則も版も1つも変えていない**（指示書 `PHASE407_KARI_PHASE0_SPEC.md`・報告 `design/PHASE407_KARI_PHASE0.md`）。カリの転生（デバフ軸へ）の前に、器具 `kari407` でいまの「試遊・呪い」× 4 波（seed 0..99・第357期 §2 の勝率 ／ 倒しT と 4 セル一致）の呪いの鎖・強第4波の中身・カリの現状・ムドの数字を出した。鎖は多体戦でもう直の与ダメと同じくらい出ていて（近衛 83% ／ 大隊 114% ／ 強4 97%）、ボス（1体）と強4の尻尾（最後の1体は軛の重装兵・1発 25 の上限）では空振り。後列の2体は直に殴られることが一度も無く、鎖だけで T5.1 に倒れる。カリは `compare` の2行とも素体より悪い。ムドは素体にすると大隊 ／ 強4が 0% になるが、塗り（Smear）は抜いても差 0。`compare` 0 セル（全66行・主判定19行・情報セル 28 / 10 は第405期のまま）・`docs/` は再生成していない。

**第406期は軽い期・小で、改名だけをした——規則は1ビットも変えていない**（指示書 `PHASE406_RENAME_HAGI_SEKKI_SPEC.md`・報告 `design/PHASE406_RENAME.md`）。追い打ちのハギ → **彼岸花のハギ**・包みのセッキ → **人呑みのセッキ**（規定の `UnitCatalog.Hagi` ／ `Sekki` の名前とフレーバーだけ・旧 ／ 版の駒は旧名のまま・`Common.UnitRenames` に2行）。`compare` 0 セル（全66行・主判定19行・情報セル 28 / 10 は第405期のまま）。`docs/` の差は名前とフレーバーの行だけ（units ／ roster_audit ／ ablation ／ pulse ／ harm ／ layout ／ reseat ／ stock ／ watch）。

**第405期は軽い期で、段0 にハギの R50（第404期の版・斬った直後に刈る ＋ 線の上限 5 割）を規定にし（旧は `UnitCatalog.HagiH404`（H123 ＋ B ＋ T1））、本体でハギの演出のための出来事を 1 種類足した（`BattleEventKind.Reap`・`Text` ＝ `ReapLabels` 刈る ／ 二度斬る ／ 再行動 ／ 追撃 ／ 印 ／ 線 ／ 魂 ／ 段 ／ 段の重み ／ 印の重み・表示専用・盤面は変えない）**（指示書は design/PHASE405_HAGI_SETTLE_SPEC.md・報告は design/PHASE405_HAGI_SETTLE.md）。過去の器具の固定は `Common.PinH404` ／ `Pin404` ／ `VersionsH404`（`PinH403` ／ `PinH402` ／ `PinH401` ／ `PinH391` ／ `PinH389` は H404 も旧へ）。`compare` は 2 行 3 セル（反撃改3 第2波 79.0 → 100・第3波 85.0 → 100・追撃×据え 第5波 89.0 → 91.5——第404期の R50 の列と同じ）で、全 66 行は 100 / 98.5 / 99.2 / 98.5 / 98.1・主判定 19 行は 100 / 98.6 / 99.9 / 99.9 / 97.4・情報セル 30 / 10 → 28 / 10（第五波 95% 超の行 59 のまま）。「版・刈り続け ハギ」を外し（R45 は採らない）、「版・大物 ハギ」は規定 ＋ A（`HagiBigA405`）。Codex 向けの台本の説明は `design/PHASE291_CODEX_MEMO.md` §68。ハギの立て直し（第388〜405期）はここで一区切り。

**第404期は軽い期で、段0 にハギの T1（第403期の版・孤立した敵は二度斬る）を規定にし（旧は `UnitCatalog.HagiH403`（H123 ＋ B））、本体で斬った直後に刈る ＋ 線の上限を下げる版 3 つ（L45 ／ R50 ／ R45）を測った——本体の版は規定にしない**（指示書は design/PHASE404_HAGI_AFTER_REAP_SPEC.md・報告は design/PHASE404_HAGI_AFTER_REAP.md）。`compare` は 0 セル（全 66 行・主判定 19 行・情報セルは第403期のまま）。版のハギは `UnitCatalog.HagiReapL45` ／ `R50` ／ `R45`（札は `HagiLineCap45` ／ `HagiLineCap50` ／ `HagiReapAfterHit`）。「版・二度斬り ハギ」を「試遊・ハギ 哀歌」に改め、「版・大物 ハギ」は規定 ＋ A（`HagiBigA404`）、「版・刈り続け ハギ」を足した。過去の器具の固定は `Common.PinH403` ／ `Pin403` ／ `VersionsH403()`。

**第403期は軽い期で、段0 にハギの B（第402期の版・味方の死でも魂）を規定にし（旧は `UnitCatalog.HagiH402`（H123））、本体で単体の敵を削る版 4 つ（T1 孤立した敵は二度斬る ／ T2 印を深く刻む ／ T12 ／ T12A）を測った——本体の版は規定にしない**（指示書は design/PHASE403_HAGI_SINGLE_SPEC.md・報告は design/PHASE403_HAGI_SINGLE.md）。`compare` は 2 行 3 セル（反撃改3 第2波 77.0 → 79.0・第3波 100 → 85・追撃×据え 第5波 87.5 → 89.0）で、全 66 行は 100 / 98.2 / 99.0 / 98.5 / 98.1・主判定 19 行は 100 / 98.6 / 99.9 / 99.9 / 97.3・情報セル 30 / 10（29 → 30）。版のハギは `UnitCatalog.HagiSingleT1` ／ `T2` ／ `T12` ／ `T12A`（札は `HagiTwinIsolated` ／ `HagiDeepMark`）。「版・大物 ハギ」は規定 ＋ A（`HagiBigA403`）に、「版・二度斬り ハギ」を足した。過去の器具の固定は `Common.PinH402` ／ `Pin402` ／ `VersionsH402()`。

**第402期は軽い期で、段0 にハギの H123（第401期の版・印が重い ＋ 段で倍率）を規定にし（旧は `UnitCatalog.HagiH401`（P1h））、本体でボスで魂を溜める版 4 つ（A 大物の魂 ／ D 印が魂に ／ AD ／ B 味方の死）を測った——本体の版は規定にしない**（指示書は design/PHASE402_HAGI_SOUL_SPEC.md・報告は design/PHASE402_HAGI_SOUL.md）。`compare` は 2 行 2 セル（反撃改3 第2波 73.5 → 77.0・追撃×据え 第5波 86.5 → 87.5）で、全 66 行は 100 / 98.2 / 99.2 / 98.5 / 98.1・主判定 19 行は 100 / 98.6 / 99.9 / 99.9 / 97.2・情報セル 29 / 10 のまま。版のハギは `UnitCatalog.HagiSoulA` ／ `D` ／ `AD` ／ `B`（札は `HagiBigSoul` ／ `HagiMarkSoul` ／ `HagiAllySoul`）。試遊の台「版・死神 キャリー」を「試遊・ハギ キャリー」に改め、「版・大物 ハギ」を足した。過去の器具の固定は `Common.PinH401` ／ `Pin401` ／ `VersionsH401()`（`PinT399` の終端からも通る）。

**第401期は軽い期で、規定を1つも変えず、ハギの版 5 つ（H1 印が重い ／ H2 倒せば動く ／ H3 段で倍率 ／ H123 ／ H123L 線を下げる）を測った**（指示書は design/PHASE401_HAGI_CARRY_SPEC.md・報告は design/PHASE401_HAGI_CARRY.md）。版のハギは `UnitCatalog.HagiCarryH1` ／ `H2` ／ `H3` ／ `H123` ／ `H123L`（`All` の外・札は `HagiMarkWeight` ／ `HagiStageMul` ／ `HagiLineLow`）。**H2 は規定と同じ札**（規定の再行動は第388期から、ふつうの斬撃で倒しても立っていた）。`compare` は規定で 0 セル（版はハギのいる 5 行で +0.2pt まで）。試遊の台に「版・死神 キャリー」（スィド ／ ボルグ ／ ベニ ／ ハギ H123 ／ トウ）を足した。過去の器具の一覧は `Common.VersionsH400()`（`VersionsH399()` はそこから作る）。

**第400期は、段0 でトモの L1 を規定にし（旧は `UnitCatalog.TomoH399`（T3））、本体で手番の軸の演出のための出来事を 3 種類足した（`BattleEventKind.Slime` ／ `Wall` ／ `Lamp`・表示専用・盤面は変えない）**（指示書は design/PHASE400_TEMPO_SETTLE_SPEC.md・報告は design/PHASE400_TEMPO_SETTLE.md）。過去の器具の固定は `Common.PinT399` ／ `Pin399` ／ `VersionsH399`（`PinT393` は H399 も旧へ）。`compare` は 0 セル（全66行 100 / 98.1 / 99.2 / 98.5 / 98.1・主判定19行 100 / 98.6 / 99.9 / 99.9 / 97.1・情報セル 29 / 10 のまま）。試遊の台「版・目覚め ドルガ」を外した。Codex 向けの台本の説明は `design/PHASE291_CODEX_MEMO.md` §67。

**第399期は、段0 でセッキ K1 を規定にし（旧は `UnitCatalog.SekkiH398`（B））、本体で放つターンに 3,000 を出す版（トモ L1 ／ ドルガ X1 ／ X2 と L1+X1 ／ L1+X2）を測った——本体の版はどれも規定にしない**（指示書は design/PHASE399_TEMPO_BURST_SPEC.md・報告は design/PHASE399_TEMPO_BURST.md）。過去の器具の固定は `Common.PinS398` ／ `Pin398` ／ `VersionsH398`（`PinX397` ／ `PinK396` ／ `PinSekki397` は H398 も旧へ）。版の駒は `UnitCatalog.TomoL1` ／ `DolgaX1` ／ `DolgaX2`（`All` の外・札 `TaillightIdleYield` ／ `DolgaWakeDouble` ／ `DolgaWakeStack`・保持者 0 枚）。`compare` は 2 行 2 セル（第398期の K1 の列と同じ）・全66行 100 / 98.1 / 99.2 / 98.5 / 98.1・主判定19行 100 / 98.6 / 99.9 / 99.9 / 97.1・情報セル 29 / 10。試遊の台「版・耐える セッキ」を外し、「版・目覚め ドルガ」を足した。

**第398期は、段0 でセッキ B ／ ドルガ G12 を規定にし（旧は `UnitCatalog.SekkiH397`（S2h）／ `DolgaH397`（E1））、本体でボス戦の数えとセッキの版 3 つ（K1 ゼリーが消す ／ K2 固まる ／ K12 両方）を測った——本体の版はどれも規定にしない**（指示書は design/PHASE398_SLIME_HOLD_SPEC.md・報告は design/PHASE398_SLIME_HOLD.md）。過去の器具の固定は `Common.PinX397` ／ `Pin397` ／ `PinSekki397` ／ `PinDolga397` ／ `VersionsH397`（`PinK396` ／ `PinD395` は H397 の駒も第396 ／ 395期までの旧へ）。版の駒は `UnitCatalog.SekkiK1` ／ `SekkiK2` ／ `SekkiK12`（`All` の外・札 `SlimeMelt` ／ `SlimeHarden`・保持者 0 枚）。`compare` は 6 行 7 セル（第397期の B ＋ G12 の列と同じ）・全66行 100 / 98.1 / 99.2 / 98.5 / 97.9・主判定19行 100 / 98.6 / 99.9 / 99.9 / 97.1・情報セル 31 / 11。試遊の台「版・膨らむ セッキ」を外し、「版・必殺 ドルガ」を「試遊・手番 芯4枚」に改め、「版・耐える セッキ」を足した。

**第397期は、段0 にセッキを第396期の S2h で転生させ（包みのセッキ・旧は `UnitCatalog.SekkiH396`・後備え ＋ 憤怒）、本体でセッキの版 2 つ（B 膨らむ ／ R 避難所）とドルガの版 3 つ（G1 力が一点に集まる ／ G2 大物ほど重い ／ G12 両方）を測った——本体の版はどれも規定にしない**（指示書は design/PHASE397_SLIME_DOLGA_BOSS_SPEC.md・報告は design/PHASE397_SLIME_DOLGA_BOSS.md）。過去の器具の固定は `Common.PinK396` ／ `Pin396` ／ `VersionsH396`（`PinD395` の終端）。版の駒は `UnitCatalog.SekkiB` ／ `SekkiR` ／ `DolgaG1` ／ `DolgaG2` ／ `DolgaG12`（`All` の外・札 `SlimeSwell` ／ `SlimeHaven` ／ `DolgaFocus` ／ `DolgaHeavy`・保持者 0 枚）。`compare` は 2 行 6 セル（第396期の S2h の列と同じ）・全66行 100 / 98.1 / 99.2 / 98.5 / 97.9・主判定19行 100 / 98.5 / 99.9 / 99.9 / 97.0・情報セル 31 / 12。試遊の台「版・包み セッキ」を「試遊・手番 包み」に改め、「版・膨らむ セッキ」「版・必殺 ドルガ」を足した。

**第396期は軽い期で、段0 に第395期の E1 をドルガの規定にし（旧は `UnitCatalog.DolgaH395`・のろま ＋ 段違い）、本体でセッキの転生の版 3 つ（S1 起こされて弾く ／ S2 溢れたら弾く ／ S2h 深く包む——範囲の一撃を包んで溜め、動かされたとき敵全体へ弾き返すスライム）を測った——セッキの規定は変えない**（指示書は design/PHASE396_SEKKI_SLIME_SPEC.md・報告は design/PHASE396_SEKKI_SLIME.md）。過去の器具の固定は `Common.PinD395` ／ `Pin395` ／ `VersionsH395`（`PinT393` の終端）。版のセッキは `UnitCatalog.SekkiS1` ／ `SekkiS2` ／ `SekkiS2h`（`All` の外・札 `SlimeWrap` ／ `SlimeOverflow` ／ `SlimeDeep`・保持者 0 枚）。`compare` は 8 行 15 セル（第395期の E1 の列と同じ）・全66行 100 / 96.6 / 97.7 / 98.5 / 96.4・主判定19行 100 / 98.5 / 99.9 / 99.9 / 96.9・情報セル 32 / 13。試遊の台「版・壁 ドルガ」を外し、「版・壁 E」を「試遊・手番 縛め」に改め、「版・包み セッキ」を足した。

**第395期は軽い期で、規定を1つも変えず、ドルガの版 3 つ（第394期の D2 の上に E1 倒れる前に下がる ／ E2 浅く受ける ／ E12 両方）を測った**（指示書は design/PHASE395_DOLGA_WALL_TRIM_SPEC.md・報告は design/PHASE395_DOLGA_WALL_TRIM.md）。版のドルガは `UnitCatalog.DolgaE1` ／ `DolgaE2` ／ `DolgaE12`（`All` の外）・札 2 枚（`DolgaWallRetreat` ／ `DolgaWallLight`・保持者 0 枚・判定は engine の壁の段）。`compare` は規定で 0 セル（`docs/` は再生成していない）。試遊の台に「版・壁 E」を足した（過去の器具の一覧は `Common.VersionsH394`）。

**第394期は軽い期で、段0 に第393期の T3 をトモの規定にし（旧は `UnitCatalog.TomoH393`・尾灯だけ）、本体でドルガの版 3 つ（D0 開戦で構える ／ D1 休む巨兵は壁 ／ D2 両方）を測った——ドルガの規定は変えない**（指示書は design/PHASE394_DOLGA_WALL_SPEC.md・報告は design/PHASE394_DOLGA_WALL.md）。過去の器具の固定は `Common.PinT393` ／ `Pin393` ／ `VersionsH393`（「版・灯 手番」の名前と T3 を戻す）。版のドルガは `UnitCatalog.DolgaD0` ／ `DolgaD1` ／ `DolgaD2`（`All` の外）・札 2 枚（`SluggishShift` ／ `DolgaWall`・保持者 0 枚）・休み番の判定は `SluggishTrait.Resting` の1か所・壁は `ApplyDamage` の肩代わりの族の先頭。`compare` は 0 セル（第393期の T3 の列と同じ）・全66行 100 / 97.2 / 97.7 / 98.5 / 96.0・主判定19行 100 / 98.9 / 99.9 / 99.9 / 97.3・情報セル 34 / 11——どれも動かない。試遊の台「版・灯 手番」を「試遊・手番 芯3枚」に改め、「版・壁 ドルガ」（芯 3 枚の台に D2）を足した。

**第393期は軽い期で、規定を1つも変えず、トモの版 3 つ（T1 灯を外さない ／ T2 灯が起こす ／ T3 灯が力を運ぶ・積み上げ）を測った**（指示書は design/PHASE393_TEMPO_LAMP_SPEC.md・報告は design/PHASE393_TEMPO_LAMP.md）。版のトモは `UnitCatalog.TomoT1` ／ `TomoT2` ／ `TomoT3`（`All` の外）・札 3 枚（`TaillightKeep` ／ `TaillightWake` ／ `TaillightCarry`・保持者 0 枚・engine は `BattleContext.TaillightWaking` だけ）。`compare` は規定で 0 セル・全66行 100 / 97.2 / 97.7 / 98.5 / 96.0・主判定19行 100 / 98.9 / 99.9 / 99.9 / 97.3・情報セル 34 / 11——どれも動かない。試遊の台に「版・灯 手番」を足した（過去の器具の一覧は `Common.VersionsH392`）。

**第392期は軽い期で、段0 に第391期の P1h をハギの規定にし（旧は `UnitCatalog.HagiH391`・R5m）、本体で手番の軸（トモ ／ ドルガ ／ ガンほか）を棚卸しした（数えるだけ・規則は変えない）**（指示書は design/PHASE392_TEMPO_INVENTORY_SPEC.md・報告は design/PHASE392_TEMPO_INVENTORY.md）。過去の器具の固定は `Common.PinH391` ／ `Pin391` ／ `VersionsH391`。`compare` は 0 セル（第391期の P1h の列と同じ）・全66行 100 / 97.2 / 97.7 / 98.5 / 96.0・主判定19行 100 / 98.9 / 99.9 / 99.9 / 97.3・情報セル 34 / 11——どれも動かない。試遊の台は「版・P1 ハギ」を外し「試遊・手番 探索1位」（ボルグ ／ ドルガ ／ ベニ ／ トモ ／ トウ）を足した。

**第391期は軽い期で、規定を1つも変えず、ハギの版 3 つ（追撃でも刈り取る: P1 ／ P1w 追撃の列ごと ／ P1h 追撃 2 割）を測った**（指示書は design/PHASE391_HAGI_CHASE_REAP_SPEC.md・報告は design/PHASE391_HAGI_CHASE_REAP.md）。版のハギは `UnitCatalog.HagiP1` ／ `HagiP1w` ／ `HagiP1h`（`All` の外・`Id` ＝ hagi）・札 3 枚（`HagiPursuitReap` ／ `HagiPursuitColumn` ／ `HagiPursuitHeavy`・保持者 0 枚・engine の口は `PursuitStrike388` の頭）。`compare` は規定で 0 セル・全66行 100 / 97.2 / 97.7 / 98.5 / 96.0・主判定19行 100 / 98.9 / 99.9 / 99.9 / 97.3・情報セル 34 / 11——どれも動かない。試遊の台は「版・VA ハギ」を外し「版・P1 ハギ」（試遊・ハギ 台B に P1h）を足した（過去の器具の一覧は `Common.VersionsH390`）。

**第390期は軽い期で、段0 に第389期の R5m をハギの規定にし（旧は `UnitCatalog.HagiH389`・追い打ち）、段の動きの版 4 つ（V1 狙いを刈れる敵に ／ V2 列ごと刈るを魂 6 から ／ V3 線を割るたび数える ／ VA 全部）と移動軸の台のハギを測った**（指示書は design/PHASE390_HAGI_MOVE_SPEC.md・報告は design/PHASE390_HAGI_MOVE.md）。版のハギは `UnitCatalog.HagiV1` ／ `HagiV2` ／ `HagiV3` ／ `HagiVA`（`All` の外・`Id` ＝ hagi）・札 3 枚（`HagiAimLine` ／ `HagiColumnEarly` ／ `HagiLineEvery`・保持者 0 枚・engine の口は `ReapAimLine390` と `ReapTurn388` ／ `DepthCross389` の中）。旧の追い打ち（`Pursuer`）の保持者は 0 枚。過去の器具の固定は `Common.PinH389` ／ `Pin389` ／ `VersionsH389`（古い口の終端 `PinV381` と `PinMug386` ／ `PinE385` の後ろ）。`compare` は 2 行 5 セル（反撃改3 (カド×ハギ) 第2波 67.5 → 73.5 ／ 第5波 58.0 → 100・追撃×据え (ハギ×バン) 第5波 83.0 → 86.5 ほか——第389期の R5m の列と同じ）・全66行 100 / 97.2 / 97.7 / 98.5 / 95.3 → 96.0・主判定19行 100 / 98.9 / 99.9 / 99.9 / 97.2 → 97.3・情報セル 36 / 11 → 34 / 11（第五波 95% 超の行 56 → 57）。版 V1〜VA は規定と差が出なかった。試遊の台は「版・R5 ハギ」「版・R5 死神と墓守」を「試遊・ハギ 台B」「試遊・死神と墓守」に改め、「版・VA ハギ」「版・移動 ハギ」を足した。

**第389期は軽い期で、規定を1つも変えず、ハギの版 4 つ（魂は「鎌が届く深さ」: R5 ／ R4 浅い線 ／ R5n 動きの変化なし ／ R5m 刈りの印）を測った**（指示書は design/PHASE389_HAGI_DEPTH_SPEC.md・報告は design/PHASE389_HAGI_DEPTH.md）。版のハギは `UnitCatalog.HagiR5` ／ `HagiR4` ／ `HagiR5n` ／ `HagiR5m`（`All` の外・`Id` ＝ hagi）・札 5 枚（`HagiDepthSoul` ／ `HagiDepthShallow` ／ `HagiSoulMoves` ／ `HagiReapMark` ／ `HagiSpillFixed`・保持者 0 枚・engine の口は `DepthCross389` ／ `ReapMark389` ／ `ReapLineFor389`）。第388期の版は変わらない。`compare` は規定で 0 セル（66 行 330 セル）・全66行 100 / 97.2 / 97.7 / 98.5 / 95.3・主判定19行 100 / 98.9 / 99.9 / 99.9 / 97.2・情報セル 36 / 11——どれも動かない。試遊の台は「版・H3」の2台を外し「版・R5 ハギ」「版・R5 死神と墓守」（どちらも R5m）を足した（過去の器具の一覧は `Common.VersionsH388` ／ `VersionsH387`）。

**第388期は軽い期で、規定を1つも変えず、ハギの版 4 つ（大鎌で刈る死神: H1 刈り取り ＋ 再行動 ／ H2 ＋ 追撃 ／ H3 ＋ 魂の段 ／ H3s ＋ 加速・全版に大鎌の巻き込み）を測った**（指示書は design/PHASE388_HAGI_REAPER_SPEC.md・報告は design/PHASE388_HAGI_REAPER.md）。版のハギは `UnitCatalog.HagiH1` ／ `HagiH2` ／ `HagiH3` ／ `HagiH3s`（`All` の外・`Id` ＝ hagi）・札 5 枚（`HagiReap` ／ `HagiHalfPursuit` ／ `HagiSoul` ／ `HagiHaste` ／ `HagiScytheSpill`・保持者 0 枚・engine の口は `ReapTurn388` ／ `ReapBody388` ／ `HalfCross388` ／ `ScytheSpill388` ／ `TurnSpeed`）。`compare` は規定で 0 セル（66 行 330 セルが docs/balance.md と一致）・全66行 100 / 97.2 / 97.7 / 98.5 / 95.3・主判定19行 100 / 98.9 / 99.9 / 99.9 / 97.2・情報セル 36 / 11——どれも動かない。試遊の台に「版・H3 ハギ」「版・H3 死神と墓守」を足した（過去の器具の一覧は `Common.VersionsH387`）。

**第387期は軽い期で、段0 で胞子の弾けて毒（P）を規定にし、本体で残りの駒 10 枚（カリ ／ ウロ ／ トモ ／ ノミ ／ セッキ ／ ハギ ／ クビ ／ バン ／ ドルガ ／ ガン）を数えた**（指示書は design/PHASE387_ROSTER_LEFTOVERS_SPEC.md・報告は design/PHASE387_ROSTER_LEFTOVERS.md）。規定の胞子 ＝ 第386期の `SporeP`（同じ駒）・規定のムグ ＝ 旧の撒き全 ＋ 印 P（第386期の `MugP` と同じ札と文面）。旧は `SporeH386` ／ `MugH386`（`All` の外・`Common.PinMug386` ／ `Pin386` ／ `VersionsH386`・印の無いムグは旧の胞子を出す・`PinM379` は `MugH386` も第379期までの旧へ）。`compare` は 4 行 5 セル（死の連鎖 (リィカ軸) 第3波 86.0 → 81.5・第5波 73.0 → 72.5・継ぎ当て×死の連鎖 第5波 99.0 → 99.5・鱗 (ウロ×死軸) 第3波 97.0 → 97.5・駆り立て改 (カリ×死軸) 第5波 91.5 → 90.0——第386期の P の列と同じ）。全66行 100 / 97.2 / 97.7 / 98.5 / 95.3・主判定19行 100 / 98.9 / 99.9 / 99.9 / 97.2・第五波 95% 超 56 行・情報セル 36 / 11——どれも動かない。試遊の台は「版・弾け 死の連鎖」を外した（「版・寄生 死の連鎖」は残す）。

**第436期まで `CLAUDE.md` の「最後に `compare` が動いた期」の段落にあった固定の一覧の後半（第437期に逐語で移した・第392〜404期）**: 第404期のハギは `HagiH404`（H123 ＋ B ＋ T1・`Common.PinH404` ／ `Pin404` ／ `VersionsH404`・`PinH403` ／ `PinH402` ／ `PinH401` ／ `PinH391` ／ `PinH389` は `HagiH404` も旧へ・`HagiReapR50` は規定と同じ札の別の定義・第404期の版 L45 ／ R45 ／ `HagiBigA404` は旧から作ったまま）。第403期のハギは `HagiH403`（H123 ＋ B・`Common.PinH403` ／ `Pin403` ／ `VersionsH403`・`PinH402` ／ `PinH401` ／ `PinH391` ／ `PinH389` は `HagiH403` も旧へ・`HagiSingleT1` は規定と同じ札の別の定義・第404期の段0 は `compare` 0 セル）。第402期のハギは `HagiH402`（H123・`Common.PinH402` ／ `Pin402` ／ `VersionsH402`・`PinH401` ／ `PinH391` ／ `PinH389` は `HagiH402` も旧へ・`HagiSoulB` は規定と同じ札の別の定義）。第392〜401期のハギは `HagiH401`（P1h・`Common.PinH401` ／ `Pin401` ／ `VersionsH401`・`PinT399` の終端からも通る・`PinH391` ／ `PinH389` は `HagiH401` も旧へ・`HagiCarryH123` は規定と同じ札の別の定義）。第394〜399期のトモは `TomoH399`（T3・`Common.PinT399` ／ `Pin399` ／ `VersionsH399`・`PinT393` は H399 も第393期までの旧へ・`TomoL1` は規定と同じ札の別の定義）。

**第424期まで `CLAUDE.md` の「最後に `compare` が動いた期」の段落にあった固定の一覧の後半（第425期に逐語で移した・第393〜398期）**: 第398期のセッキは `SekkiH398`（B・`Common.PinS398` ／ `Pin398` ／ `VersionsH398`・`PinX397` ／ `PinK396` は H398 も旧へ・`SekkiK1` は規定と同じ札の別の定義）。第397期までのセッキ ／ 第396〜397期のドルガは `SekkiH397`（S2h）／ `DolgaH397`（E1）（`Common.PinX397` ／ `Pin397` ／ `VersionsH397`・`PinK396` ／ `PinD395` は H397 も第396 ／ 395期までの旧へ・`SekkiB` ／ `DolgaG12` は規定と同じ札の別の定義）。第396期までのセッキは `SekkiH396`（後備え ＋ 憤怒・`Common.PinK396` ／ `Pin396` ／ `VersionsH396`・`PinD395` の終端・第396期の版 `SekkiS1`〜`S2h` は旧の数値から作る・`SekkiS2h` は規定と同じ札の別の定義）。第395期までのドルガは `DolgaH395`（のろま ＋ 段違い・`Common.PinD395` ／ `Pin395` ／ `VersionsH395`・`PinT393` の終端（`PinH389` ／ `PinH391` ／ `Pin393` も通る）・第394〜395期の版 `DolgaD0`〜`DolgaE12` は旧から作る・`DolgaE1` は規定と同じ札の別の定義）。第393期までのトモは `TomoH393`（尾灯だけ・`Common.PinT393` ／ `Pin393` ／ `VersionsH393`・`PinH389` ／ `PinH391` の終端・第393期の版 `TomoT1`〜`T3` は旧から作る・`TomoT3` は規定と同じ札の別の定義）。 第391期以前の固定は `design/HISTORY_PHASES.md`（第405期に移した段落 ／ 第387期に移した段落 ／ それより前も同じファイル）。

**第404期まで `CLAUDE.md` の「最後に `compare` が動いた期」の段落にあった固定の一覧の後半（第405期に逐語で移した・第379〜391期）**: 第390〜391期のハギは `HagiH391`（R5m・`Common.PinH391` ／ `Pin391` ／ `VersionsH391`・`PinH389` は `HagiH391` も第389期までの旧へ）。第389期までのハギは `HagiH389`（追い打ち・`Common.PinH389` ／ `Pin389` ／ `VersionsH389`・古い口の終端 `PinV381` と `PinMug386` ／ `PinE385` の後ろ・第389期の版 `HagiR5m` は規定と同じ札の別の定義）。第386期までの胞子 ／ ムグは `SporeH386` ／ `MugH386`（`Common.PinMug386` ／ `Pin386` ／ `VersionsH386`・印の無いムグは旧の胞子を出す・`PinM379` は `MugH386` も第379期までの旧へ・第386期の版のムグは `MugH386` から作る）。第384期までの器具は `Common.AllH384`（ウケのいる `All`）／ `CompareBuildsH384`（エレの2行の無い 64 行）／ `VersionsH384` ／ `Pin385`（エレ → 版の楽士 `Bard384G1`）で引く。第381期までのヴェルは `VelH381`（`Common.PinV381` ／ `Pin381`・`PinM379` の後ろ・`sh380` ／ `sh381` は台を `Pin381` で組む）。**ヒーラーの一覧は2つ**: 過去の器具は `Boss283Diag.HealPool`（ヴェルを旧として数える）、第382期以降の器具は `HealPoolNow`（規定のヴェルは入らない）。第379期までのムグは `MugH379`（`Common.PinM379` ／ `Pin379`・`PinR378` の後ろ・`sh379` は台を `Pin379` で組む・第377〜379期の版のムグは `MugH379` から作る）。

**第386期まで `CLAUDE.md` の「最後に `compare` が動いた期」の段落にあった固定の一覧の後半（第387期に逐語で移した）**: 第378期までのリィカは `RicaH378`（`Common.PinR378` ／ `Pin378`・古い口の終端 `PinV375` ／ `PinS371` ／ `PinGVS371` の後ろ・`sh377` ／ `sh378` は台を `Pin378` で組む）。第375期までのヴィオは `VioH375`（`Common.PinV375` ／ `Pin375`・`sh375` が通す・`Pin374` ／ `PinV372` ／ `PinGVS371` ／ `PinGVH367` は `VioH375` も旧へ）。第374期までのスィドは `SidH374`（`Common.PinS374` ／ `Pin374`・`sh373` ／ `sh374` が通す・`PinV372` ／ `PinS371` ／ `PinGVS371` は `SidH374` も旧へ）。第372期までのヴィオは `VioH372`（`Common.PinV372` ／ `Pin372`・`sh372` が通す・`PinGVH367` ／ `PinGVS371` は `VioH372` も旧へ）。第371期までのグザ ／ ヴィオ ／ スィドは `GuzaH371` ／ `VioH371` ／ `SidH371`（`Common.PinGVS371` ／ `Pin371`・`sh367`〜`sh371` が通す・古い口の終端 `PinGVH367` の後ろに `PinS371`（スィド）・`PinGVH367` は `*H371` のグザ ／ ヴィオも第367期までへ）。第367期までのグザ ／ ヴィオ ／ ヒサは `GuzaH367` ／ `VioH367` ／ `HisaH367`（`Common.PinGVH367` ／ `Pin367`・古い口の終端 `PinAG364` の後ろ・`IsHisaNow` ／ `PinH337` も `HisaH367` を受ける）。第364期までのアカ ／ ガレは `SusuH364` ／ `GareH364`（`Common.PinAG364` ／ `Pin364`・古い口の終端 `PinKd362` の後ろ・`sh358`〜`sh364` は旧を直に引く）。第362期までのカドは `KadoH362`（`Common.PinKd362` ／ `Pin362`・古い口の終端 `PinSa361` の後ろ・`sh362` の「規定」）。第361期までのササは `SasaH361`（`Common.PinSa361` ／ `Pin361`・古い口の終端 `PinSa360` の後ろ・`sh361` の「規定」）。第360期までのササは `SasaH360`（`Common.PinSa360` ／ `Pin360`・古い口の終端 `PinHB359` の後ろ・規定のササで台を組む古い器具は `SasaH360` を直に引く）。第359期までのヒビは `HibiH359`（`Common.PinHB359` ／ `Pin359`・古い口の終端 `PinR358` の後ろ・`sh358` ／ `sh359` の「規定」・`confirm` ／ `draft` ／ `shard` は `HibiH359` を直に引く）。第358期までのガレは `GareH358`（`Common.PinR358` ／ `Pin358`・古い口の終端 `PinN355` の後ろ・`sh358` の「規定」・規定のガレで台を直に組む古い器具 8 本は `GareH358` を直に引く）。第356期までの「試遊・呪い」の並び（中央 クビ ／ 後1 ネル）は `Common.CurseBoardH356`（`Presets.Versions` を走査する器具は `VersionsH356`・`db351` ／ `db353` ／ `db354` ／ `db355` ／ `db356` ／ `inv348 roster`）。第355期までのネルは `NelH355`（`Common.PinN355` ／ `Pin355`・`db355` の「規定」・古い口の終端 `PinM354` の後ろ・`Pin354` ／ `Pin353` も通る）。第354期までのムド ／ ワタは `MudoH354` ／ `WataH354`（`Common.PinM354` ／ `Pin354`・`db351` ／ `db353` ／ `db354` の「規定」・古い口の終端 `PinU353` の後ろ・`PinW351` は `WataH354` も `WataH351` へ）。第353期までのウツは `UtsuH353`（`Common.PinU353` ／ `Pin353`・`db351` ／ `db353` の「規定」・古い口の終端 `PinW351` の後ろ）。第351期までのワタは `WataH351`（`Common.PinW351` ／ `Pin351`・`db351` の「規定」・`PinB349` の後ろ）。第349期までの燃焼の3枚は `BorgH349` ／ `HotaH349` ／ `HiyoH349`（`Common.PinB349` ／ `Pin349`・`burn349` の「規定」と `inv348`。古い口の終端 `PinG344` と `PinG345` の後ろに `PinB349` を通す）。第345期以前の固定は `design/HISTORY_PHASES.md`（第363期に移した段落 ／ それより前も同じファイル）。

**第386期は軽い期で、規定を変えずに胞子の版 S0（殴らない）／ P（弾けて毒）／ Q（寄生）／ PQ を、死の台 6 と「試遊・毒」のドルガをムグに替えた台で測った**（指示書は design/PHASE386_SPORE_SPEC.md・報告は design/PHASE386_SPORE.md）。版の胞子は `UnitCatalog.SporeS0` ／ `SporeP` ／ `SporeQ` ／ `SporePQ`、版のムグは `MugS0` ／ `MugP` ／ `MugQ` ／ `MugPQ`（`All` の外・札 `SporeIdle` ／ `SporeBurst` ／ `SporeParasite` ／ `ParasiteFeed` ／ `ParasiteBloom` ／ `MugSporeS0`〜`PQ`）。engine に寄生（`BattleContext.Infest`・死ではない・表示専用の出来事 `Parasite`）・自分の死の札の間の撃破者（`DyingKiller`）・寄生の食い（`TickStatuses` の最後）／ 亡骸から湧く（`HandleDeath`）の口（`_parasiteLive`）と毒の経路 `SporeBurst`（`SoakRouteCount` 21 → 22・燃焼の添字 20 → 21）を足した。**`compare` は規定で 0 セル**（66 行 330 セルが `docs/balance.md` と一致・`docs/` は再生成していない）。版で回したムグのいる5行は S0 4 ／ P 5 ／ Q 7 ／ PQ 8 セル（Q ／ PQ の死の連鎖 第3波 86.0 → 68.5・(G2) で制約）。過去の器具の固定は `Common.VersionsH385`（`VersionsH384` はその上に作り直した）。試遊の台は「版・弾け 死の連鎖」「版・寄生 死の連鎖」。

**第385期は軽い期で、段0 で第384期の楽士 G1 を新しい駒「哀歌のエレ」（`UnitCatalog.Ere`・`Id` ＝ `ere`）としてロスターに入れ（ウケの籍・ウケは `Retired`）、`compare` に2行（燃焼×哀歌 (ボルグ×ホタ×エレ) ／ 死軸×哀歌 (リィカ×スィド×エレ)）を足し、本体で死軸のまとめ `design/DEATH_AXIS_SUMMARY.md` を書いた**（指示書は design/PHASE385_ERE_SPEC.md・報告は design/PHASE385_ERE.md）。ウケのいる行（引き受け (ウケ×ドハ)・交差帯の弱体×破片 (ウケ×ネル×ウロ)）は前例（ナタ → カタ）どおり残した。`compare` はもとの 64 行が 1 セルも動かず、全66行 100 / 97.2 / 97.7 / 98.5 / 95.3・主判定19行 100 / 98.9 / 99.9 / 99.9 / 97.2（歯止めの余裕 +64.0pt）・情報セル 36 / 11・第五波 95% 超の行 54 → 56（足した2行）。`docs/` を全部再生成した。過去の器具は `Common.AllH384` ／ `CompareBuildsH384` ／ `VersionsH384` ／ `Pin385` で第384期までに固定。試遊の台「版・楽士 死 ／ 外」→「試遊・死 エレ ／ 試遊・燃焼 エレ」。器具は `sh385`（stage0 / axes / mix / check）。

**第384期は軽い期で、規定を変えずに弔いの楽士の引き金を「哀歌の音が溜まったら」に広げた版 G1 ／ G2（札 `DirgeSoundG1` ／ `DirgeSoundG2`・駒 `UnitCatalog.Bard384G1` ／ `Bard384G2`・奏でる口は `BattleContext.DirgeSing`）を測った**（指示書は design/PHASE384_DIRGE_SOUND_SPEC.md・報告は design/PHASE384_DIRGE_SOUND.md）。死の外でもボスで1戦 1〜3 回奏でるようになり、燃焼の台のガルドの席で強い条件 +16pt。マイナスは死の外でも軽い。死の台では傷だけで音が上限に届くので G1 と G2 が全セル同じ。ボルグの台のボス 4T 未満は G で 42%（D2 90%）・燃焼の台 × G でボス 4T 未満 100%。試遊の台は「版・楽士 死」を G1 に替え、「版・楽士 外」（`Presets.BurnBard384`）を足した。器具は `sh384`（dead / outside / check）・`sh382` ／ `sh383` の check の試遊の台の項目を直した。`docs/` は再生成していない。

**第383期は軽い期で、規定を変えずに弔いの楽士のマイナスを直した版 D2（奏でるたびに、いちばん強い敵も1回動く・札 `DirgeEchoAlways`・駒 `UnitCatalog.Bard383`）を D1n ／ 素体と比べ、死の外の6台で使い道を見た**（指示書は design/PHASE383_DIRGE_ECHO_SPEC.md・報告は design/PHASE383_DIRGE_ECHO.md）。D2 のマイナスはボスでは燃料（勇者の再行動で1戦 4〜5.7 体が倒れて層が積もり、倒しT −0.2〜−1.0T）・精鋭ではほぼ無料・代金は死の連鎖の本編 第5波（82 → 66%）だけ。ボルグの台 × D2 でボス 4T 未満 90%（壊れの兆し）。死の外では楽士が奏でる機会がほぼ無い。試遊の台「版・楽士 死」を D2 に替えた。器具は `sh383`（dead / outside / check）・`sh382 check` の試遊の台の項目を直した。`docs/` は再生成していない。

**第382期は軽い期で、段0 で魂を分けるヴェル（第381期の `VelS2`）を規定にし、本体で弔いの楽士（版 D1 ／ D1n）をトモ ／ ドハ ／ ガン ／ 素体と同じ枠で比べた**（指示書は design/PHASE382_DIRGE_SPEC.md・報告は design/PHASE382_DIRGE.md）。旧のヴェルは `UnitCatalog.VelH381`（`Common.PinV381` ／ `Pin381`・`PinM379` の後ろ）。ヒーラーの一覧は過去の器具の `Boss283Diag.HealPool`（ヴェルを旧として数える）と、この期以降の `HealPoolNow` に分けた。`compare` は段0 で 13 行 33 セル（30 上がり ／ 3 落ち・第381期の S2 の列と同じ）動き、全64行 100 / 97.1 / 97.7 / 98.4 / 95.2・主判定19行 100 / 98.9 / 99.9 / 99.9 / 97.2（歯止めの余裕 +64.0pt）・情報セル 54 / 17 → 36 / 11（(G9) の注意）・第五波 95% 超の行 49 → 54。`docs/` を全部再生成した。作戦マップの関係の表は縫い合わせ（`Stitch`・保持者 0 枚になった）の行を外し、魂を分ける ／ 縫い付けの行を足した。楽士は `UnitCatalog.Bard382` ／ `Bard382n`（`All` の外・札 `Dirge` ／ `DirgeEcho`・手番の口は `_giftQueue`）。試遊の台は「版・S2 ／ S10 死 探索1位」を外し「版・楽士 死」を足した。器具は `sh382`（stage0 / cmp / check）。

**第381期は軽い期で、規定を変えずにヴェルの「魂を分ける」の版 S2 ／ S2n ／ S10 を測った**（指示書は design/PHASE381_VEL_SOUL_SPEC.md・報告は design/PHASE381_VEL_SOUL.md）。版の駒は `UnitCatalog.VelS2` ／ `VelS2n` ／ `VelS10`（`All` の外・札 `SoulSplitHalf` ／ `SoulSplitTen` ／ `SoulSew`）。engine に起き上がり（`HandleDeath` の `SoulRise`・`_soulLive`・台本は `Revive` に `Text` ＝「起き上がり」）を足したが、保持者がいなければ不活性（規定の `compare` 320 セル ずれ 0・`docs/` は再生成していない）。死の台 11 台の強い条件の平均が 44.4 → S2 77.1 ／ S2n 60.7 ／ S10 56.6・死の連鎖の4波 83.0 → S2 93.0。`compare`（版ごと）は S2 で 13 行 33 セル・情報セル 54 / 17 → 36 / 11。試遊の台に「版・S2 死 探索1位」「版・S10 死 探索1位」を足した。器具は `sh381`（dead / heal / outside / compare / check）・`sh380 check` の試遊の台の項目を直した。

**第380期は軽い期で、段0 でムグの「撒き全」（第379期の `MugSowAll`）を規定にし、本体で死の台の席を探した（リィカ ／ ヴェル ／ ムグ ＋ 2枠・全 120 並び）**（指示書は design/PHASE380_DEATH_SEATS_SPEC.md・報告は design/PHASE380_DEATH_SEATS.md）。旧のムグは `UnitCatalog.MugH379`（`Common.PinM379` ／ `Pin379`・`PinR378` の後ろ）。`compare` は段0 で 3 行 6 セル（4 上がり ／ 2 落ち・第379期の撒き全の列と同じ）動き、全64行 100 / 96.8 / 93.5 / 93.6 / 91.1・主判定19行 100 / 98.8 / 98.0 / 94.2 / 93.6（歯止めの余裕 +60.4pt）・情報セル 55 / 17 → 54 / 17・第五波 95% 超の行 49 のまま。`docs/` を全部再生成した。探索のヒーラーは第283期の機械的な定義（ヴェルを数える）で、本体は2枠にヒーラーを入れず、ヒーラー2枚の台は参考の表に分けた。1 位はボルグ ＋ ヒヨ（燃焼）・上位 10 のうち8台にスィド。試遊の台は `Presets.Versions` ＝ 第376期の11台 ＋「試遊・死の連鎖」「試遊・死 ソム」「試遊・死 探索1位」（「版・撒き全 ／ 育つ 死の連鎖」は外した）。器具は `sh380`（stage0 / seats / check）。

**第379期は軽い期で、段0 で目覚めたリィカ（第378期の ELU のリィカ側）を規定にし、本体でムグが胞子を撒く版（撒き1 ／ 撒き全 ／ 育つ）と死・ソムの台を測った**（指示書は design/PHASE379_MUG_SOW_SPEC.md・報告は design/PHASE379_MUG_SOW.md）。旧のリィカは `UnitCatalog.RicaH378`（`Common.PinR378` ／ `Pin378`・古い口の終端 `PinV375` ／ `PinS371` ／ `PinGVS371` の後ろ）。`compare` は段0 で 10 行 31 セル（26 セル上がり ／ 5 セル落ち）動き、全64行 100 / 96.8 / 93.2 / 93.5 / 91.2・主判定19行 100 / 98.8 / 98.0 / 94.2 / 93.6（歯止めの余裕 +60.4pt）・情報セル 60 / 19 → 55 / 17（(G9) の注意）・第五波 95% 超の行 47 → 49。`docs/` を全部再生成した。版のムグは `UnitCatalog.MugSow1` ／ `MugSowAll` ／ `MugSowGrow`（`All` に入れない）。試遊の台は `Presets.Versions` ＝ 第376期の11台 ＋「試遊・死の連鎖」＋「版・撒き全 死の連鎖」「版・育つ 死の連鎖」＋「試遊・死 ソム」（第377 ／ 378期の「版・」の死の台は外した）。器具は `sh379`（stage0 / vers / compare / check）。

**第378期は軽い期で、規定は変えず、第377期の R-積M を土台に目覚めたリィカの版（E 敵の亡骸から亡者 ／ L 層の連撃 ／ U 起こしの上限なし）を E ／ L ／ EL ／ ELU として並べた**（指示書は design/PHASE378_DEATH_AWAKEN_SPEC.md・報告は design/PHASE378_DEATH_AWAKEN.md）。版の駒は `UnitCatalog.RicaE` ／ `RicaL` ／ `RicaEL` ／ `RicaELU` ／ `MugSproutMU`（`All` に入れない）。`compare` は規定で 0 セル（版は主判定19行の第五波 87.3 → 93.2〜93.9・第五波 95% 超の行 47 → 49）で、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` は再生成していない。試遊の台は `Presets.Versions` ＝ 第376期の11台 ＋「試遊・死の連鎖」＋「版・R-積M 死の連鎖」＋「版・E ／ EL ／ ELU 死の連鎖」（「版・R-繋 死の連鎖」は外した）。器具は `sh378`（vers / mix / axes / compare / row / check）。

**第377期は軽い期で、規定は変えず、死軸を数え（本体1）、亡者と増殖の版（リィカの亡者起こし R-繋 繋ぐ ／ R-積 積む・ムグの亡骸の芽吹き M・両方 R-積M）を並べた**（指示書は design/PHASE377_DEATH_INVENTORY_SPEC.md・期の途中で第2版に差し替え・報告は design/PHASE377_DEATH_INVENTORY.md）。版の駒は `UnitCatalog.RicaLink` ／ `RicaStack` ／ `MugSproutM`・起こす駒は `UnitCatalog.Wight`（亡者・どれも `All` に入れない）。`compare` は規定で 0 セル（版は R-積 ／ R-積M で主判定19行の第五波 87.3 → 92.4・R-繋 87.2・M 87.3）で、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` は再生成していない。試遊の台は `Presets.Versions` ＝ 第376期の11台 ＋「試遊・死の連鎖」＋「版・R-繋 死の連鎖」「版・R-積M 死の連鎖」。器具は `sh377`（inv / attrib / vers / mix / compare / row / check）。

**第376期は軽い期で、段0 でヴィオの「飢えると血を啜る」（第374期の版 C）を規定にし、啜りを台本に出す表示専用の出来事 `BloodSip` を足した**（指示書は design/PHASE376_VIO_HUNGER_SPEC.md・報告は design/PHASE376_VIO_HUNGER.md）。旧のヴィオは `UnitCatalog.VioH375`（`Common.PinV375` ／ `Pin375`）。`compare` は段0 で 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` を再生成した。試遊の台は `Presets.Versions` ＝ 試遊の8台 ＋「試遊・毒 席替え」＋「試遊・毒 紅」＋「試遊・ヴィオ 台B」（第375期の「版・」の2台は外した）。器具は `sh376`（check / summary）。

**第375期は軽い期で、段0 でスィドの開戦の衣 S10 を規定にし、毒軸のまとめ（design/POISON_AXIS_SUMMARY.md）を書き、本体で飢えたヴィオ（C）を毒の外の台で数えた**（指示書は design/PHASE375_POISON_CLOSE_SPEC.md・報告は design/PHASE375_POISON_CLOSE.md）。旧のスィドは `UnitCatalog.SidH374`（`Common.PinS374` ／ `Pin374`）。`compare` は段0 で 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` を再生成した。試遊の台は `Presets.Versions` ＝ 試遊の8台 ＋「試遊・毒 席替え」＋「試遊・毒 紅」＋「版・C 自傷にヴィオ」「版・C 台Bにヴィオ」（第374期の「版・」の4台は外した）。器具は `sh375`（boards / summary / check）。

**第374期は軽い期で、規定は変えず、毒の立ち上がりを早める版（スィドの開戦の衣 S10 ／ S20・ヴィオの「飢えると血を啜る」C・両方 S10C）を並べた**（指示書は design/PHASE374_POISON_EARLY_SPEC.md・報告は design/PHASE374_POISON_EARLY.md）。版の駒は `UnitCatalog.SidS10` ／ `SidS20` ／ `VioC`（`All` に入れない）。`compare` は4版とも 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` は再生成していない。試遊の台は `Presets.Versions` ＝ 試遊の8台 ＋「試遊・毒 席替え」＋「試遊・毒 紅」＋「版・S10 開戦の衣」「版・S20 開戦の衣」「版・C 血を啜る」「版・S10C 両方」（第373期の「版・」の3台は外した）。器具は `sh374`（boards / compare / check）。

**第373期は軽い期で、段0 で第372期の Va（ヴィオの連撃の段・散らす）を規定にし、本体でヴィオのマイナス「溢れて吐く」の版（A1 半分 ／ A2 3分の1）と紅の台の確かめを並べた**（指示書は design/PHASE373_VIO_RETCH_SPEC.md・報告は design/PHASE373_VIO_RETCH.md）。旧のヴィオは `UnitCatalog.VioH372`（`Common.PinV372` ／ `Pin372`）。`compare` は段0 で 0 セル・版も2つとも 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` を再生成した。試遊の台は `Presets.Versions` ＝ 試遊の8台 ＋「試遊・毒 席替え」＋「試遊・毒 紅」＋「版・A1 半分を吐く」「版・A2 3分の1を吐く」「版・A1 席替え」（第372期の「版・Va ／ Vb ／ Vc」は外した）。器具は `sh373`（boards / seats / guren / compare / check）。

**第372期は軽い期で、段0 で第371期の W5（グザ W3 ／ ヴィオ W ／ スィド Y）を規定にし、本体でヴィオの連撃の段の版（Va 50 ／ 150 散らす ／ Vb 100 ／ 300 散らす ／ Vc 50 ／ 150 集中）を並べた**（指示書は design/PHASE372_VIO_FLURRY_SPEC.md・報告は design/PHASE372_VIO_FLURRY.md）。旧の3枚は `UnitCatalog.GuzaH371` ／ `VioH371` ／ `SidH371`（`Common.Pin371` ／ 古い口の終端 `PinGVH367` の後ろに `PinS371`）。`compare` は段0 で 0 セル・版も3つとも 0 セル（ヴィオのいる2行は第2〜5波が既に 100）で、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` を再生成した。試遊の台は `Presets.Versions` ＝ 試遊の8台 ＋「試遊・毒 席替え」＋「版・Va 散らす」「版・Vb 高い段」「版・Vc 集中」（第368〜371期の「版・」の台は外した）。器具は `sh372`（boards / compare / check）。

**第371期は軽い期で、規定は変えず、毒軸のループ③の版（W4 ＝ W1 ＋ 返り毒の上限なし ／ W5 ＝ W4 ＋ スィド Y（引き受けをやめる））と、試遊・毒の並べ替え 120 通りの席の確かめを並べた**（指示書は design/PHASE371_POISON_CARRIERS_SPEC.md・報告は design/PHASE371_POISON_CARRIERS.md）。版の駒は `UnitCatalog.SidY`（新）と第368〜370期の版の駒（`All` に入れない）。`compare` は2版とも 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` は再生成していない。試遊の台は `Presets.Versions` の末尾に「版・RCS 吸い分け」（残した）と「版・W4 ヴィオ型」「版・W5 両立」「版・W2 席替え」「版・W5 席替え」（第370期の「版・W」の3台は外した）。器具は `sh371`（boards / seats / compare / check）。

**第370期は軽い期で、規定は変えず、毒軸のループ②の版（グザ W ＝ 返り毒の向きを戻す ／ ヴィオ W ＝ 攻撃力ぶんの毒）を W1 ／ W2 ／ W3 として並べ、第369期のベニの台の 0% を切り分けた**（指示書は design/PHASE370_POISON_SPLASH_SPEC.md・報告は design/PHASE370_POISON_SPLASH.md）。版の駒は `UnitCatalog.GuzaW` ／ `GuzaW3` ／ `VioW`（`All` に入れない）。`compare` は3版とも 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` は再生成していない。試遊の台は `Presets.Versions` の末尾に「版・RCS 吸い分け」（残した）と「版・W1 返り毒＋ヴィオ」「版・W2 三人」「版・W3 上限なし」（第369期の「版・Z」の3台は外した）。器具は `sh370`（boards / beni / compare / check）。

**第369期は軽い期で、規定は変えず、毒軸のループの版（グザの転生 Z ＝ 噴き出し ／ 段 ／ 返り毒・ヴィオ Z ＝ 啜って注ぐ・スィド Z ＝ 引き受け ／ 衣の返し）を Z1 ／ Z2 ／ Z3 として並べた（対照は第368期の RCS）**（指示書は design/PHASE369_POISON_LOOP_SPEC.md・報告は design/PHASE369_POISON_LOOP.md）。版の駒は `UnitCatalog.GuzaZ` ／ `VioZ` ／ `SidZ`（`All` に入れない）。`compare` は4版とも 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` は再生成していない。試遊の台は `Presets.Versions` の末尾に「版・RCS 吸い分け」（残した）と「版・Z1 グザ」「版・Z2 グザ＋ヴィオ」「版・Z3 三人」（第368期の「版・R ／ RC」は外した）。器具は `sh369`（boards / compare / check）。

**第368期は軽い期で、段0 でグザ ＝ 第367期の G・ヴィオ ＝ V・ヒサ ＝ H1 を規定にし、本体で毒特化の耐久の版（R 毒に強い ／ RC ＋ スィドの毒の衣 ／ RCS ＋ ヴィオの吸い分け）を並べた**（指示書は design/PHASE368_POISON_WARD_SPEC.md・報告は design/PHASE368_POISON_WARD.md）。旧は `GuzaH367` ／ `VioH367` ／ `HisaH367`（`Common.PinGVH367` ／ `Pin367`・古い口の終端 `PinAG364` の後ろ）。`compare` は段0 でも版でも 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` は再生成した。版の駒は `UnitCatalog.SidR` ／ `SidRC` ／ `GuzaR` ／ `VioR` ／ `VioRCS`（`All` に入れない）。試遊の台は `Presets.Versions` の末尾に「版・R 毒に強い」「版・RC 毒の衣」「版・RCS 吸い分け」（並びは試遊・毒）。器具は `sh368`（boards / compare / check）。

**第367期は軽い期で、規定は変えず、本体1 で毒軸のテコ入れ①（G グザの集まる瘴気 ／ V ヴィオの触媒 ／ GV）、本体2 で波の規則「軛は刻みを切らない」（Y）、本体3 でヒサ Y1（H1・羽の一撃では叫ばない）の版を並べた**（指示書は design/PHASE367_POISON_LEVERS_SPEC.md・報告は design/PHASE367_POISON_LEVERS.md）。版の駒は `UnitCatalog.GuzaG` ／ `VioV` ／ `HisaY1`（`All` に入れない）・Y は `YokeRule { SparesTicks = true }` を器具が渡す。`compare` は5版とも 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` は再生成していない。試遊の台は `Presets.Versions` の末尾に「試遊・毒」（毒特化・勇者 ＝ ガルド・スィド・グザ・ヴィオ・ドルガ）と「版・G グザ」「版・V ヴィオ」「版・GV」「版・H1 ヒサ」（第366期の「版・」の3台は外した）。器具は `sh367`（pick / poison / yoke / hisa / compare / check）。

**第366期は軽い期で、規定は変えず、本体1 でヒサの玉を持ち越さない版（P-t ／ P-60 ／ P-180）を並べ、本体2 で毒軸を棚卸しした（数えるだけ）**（指示書は design/PHASE366_HISA_POOL_POISON_P0_SPEC.md・報告は design/PHASE366_HISA_POOL_POISON.md）。版の駒は `UnitCatalog.HisaPt` ／ `HisaP60` ／ `HisaP180`（`All` に入れない）。3版とも台 B の勇者 54%・3.0T は変わらず、`compare` も 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` は再生成していない。試遊の台は `Presets.Versions` の末尾に「版・P-t ヒサ」「版・P-60 ヒサ」「版・P-180 ヒサ」（並びは台 B）。器具は `sh366`（boards / compare / flow / swap / check）。

**第365期は軽い期で、段0 でアカ ＝ 第364期の AKn-A・ガレ ＝ GR-A を規定にし、本体でヒサ × ミサの連鎖を数えて解き明かした（規則は変えていない）**（指示書は design/PHASE365_SETTLE_CHAIN_TRACE_SPEC.md・報告は design/PHASE365_SETTLE_CHAIN_TRACE.md）。旧は `SusuH364` ／ `GareH364`（`Common.PinAG364` ／ `Pin364`・古い口の終端 `PinKd362` の後ろ）。`compare` は 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。試遊の台は `Presets.Versions` の末尾に「試遊・自傷」（第364期の「版・」の4台は外した）。自傷軸のまとめは design/SELFHARM_AXIS_SUMMARY.md。

**第364期は軽い期で、規定は変えず、アカの席の確かめと跳ね撃ち（形 A 集まる全体 ／ 形 B 跳ね弾）の版をアカ ／ ガレに並べた**（指示書は design/PHASE364_SCATTER_SHOT_SPEC.md・報告は design/PHASE364_SCATTER_SHOT.md）。`compare` は版でも 0 セルで、全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 60 / 19 のまま。`docs/` は再生成していない。試遊の台は `Presets.Versions` の末尾に「版・AKn-A 自傷」「版・AKn-B 自傷」「版・GR-A 破片」「版・GR-B 破片」（第363期の「版・」の3台は外した）。

**第363期は軽い期で、段0 でカド ＝ 第362期の KD-r を規定にし、本体で自傷軸の立て直し②（アカの作り直し）の版を2つ並べた**（指示書は design/PHASE363_SELFHARM_AKA_SPEC.md・報告は design/PHASE363_SELFHARM_AKA.md）。旧は `KadoH362`（`Common.PinKd362` ／ `Pin362`・古い口の終端 `PinSa361` の後ろ）。`compare` は第362期の KD-r の列と同じ 7 行 16 セル（15 セル上がる・反撃改3 (カド×ハギ) 第5波 82.0 → 58.0 は 30T の打ち切りで (G2) は制約）。全64行 100 / 94.8 / 91.2 / 87.8 / 86.8・主判定19行 100 / 92.7 / 91.5 / 84.8 / 87.3（歯止めの余裕 +54.1pt）・情報セル 66 / 21 → 60 / 19（(G9) の注意・第五波 95% 超の行が新たに 3 行: 溜め改 ／ 反撃改 ／ 反撃改2）。版（AK-n 今の傷を詠む ／ AK-s 溜め血）の `compare` は 0 セル（アカのいる行が無い）。試遊の台は `Presets.Versions` の末尾に「版・AK-n 自傷」「版・AK-s 自傷」「版・AK-s 自傷 リリ」（第362期の「版・」の3台は外した）。

**第363期に `CLAUDE.md` の「現状値」から移した過去の器具の固定（第345期以前・逐語）**: 第345期のゴルム（S3）は `GolmH345`（`Common.PinG345` ／ `Pin345` ／ `CompareBuildsH345` ／ `PlaytestH345`・`rp345` の「規定」）。古い口の終端 `PinG344` は規定のゴルムも `GolmH345` も `GolmH344` へ替える・`IsGolmNow` は `GolmH345` も受ける。第344期までのゴルムは `GolmH344`（`Common.PinG344` ／ `Pin344` ／ `CompareBuildsH344` ／ `PlaytestH344`・`golm343` ／ `sw344` の「規定」。古い口の終端 `PinK342` の最後に `PinG344`・`IsGolmNow`）。第342期までのカタは `KataH342`（`Common.PinK342` ／ `Pin342` ／ `CompareBuildsH342` ／ `PlaytestH342`・`kata342` の「規定」。古い口の終端 `PinM339` の最後に `PinK342`・カタをもっと古い規定へ替える口は `IsKataNow` で受ける）。第339期までのミサは `TomeH339`（`Common.PinM339` ／ `Pin339` ／ `CompareBuildsH339` ／ `PlaytestH339`・`grow339` の「規定」。古い口の終端 `PinH337` の最後に `PinM339`・`PinM333` と `IsMisaNow` は `TomeH339` も受ける）。第337期までのヒサは `HisaH337`（`Common.PinH337` ／ `Pin337` ／ `CompareBuildsH337` ／ `PlaytestH337`・`mark337` の「規定」。古い口の終端 `PinD335` の最後に `PinH337`・ヒサをもっと古い規定へ替える口（`Pin299`〜`Pin304` ／ `PinS317` ／ `PinSS318` ／ `PinSH321` ／ `guard294` ほか）は `IsHisaNow` で受ける）。第335期までのドハは `DohaH335`（`Common.PinD335` ／ `Pin335` ／ `CompareBuildsH335` ／ `PlaytestH335`・`doha335` の「規定」。古い口の終端 `PinZ334` の最後に `PinD335`・`PinDS316` ／ `markheal295` は `IsDohaNow` で受ける）。第334期までのザンは `ZanH334`（`Common.PinZ334` ／ `Pin334` ／ `CompareBuildsH334` ／ `PlaytestH334`・`zan334` の「規定」。古い口の終端 `PinM333` の最後に `PinZ334` を通す・ザンをもっと古い規定へ替える口（`Pin299` ／ `Pin300` ／ `Pin301` ほか）は `IsZanNow` で `ZanH334` も受ける）。第333期までのミサは `TomeH333`（`Common.PinM333` ／ `Pin333` ／ `CompareBuildsH333` ／ `PlaytestH333`。第325〜333期の口 `PinS332` ／ `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のミサを `TomeH333` へ・ミサを `TomeMb` へ替える口（`Pin299` ほか）は `IsMisaNow` で `TomeH333` も受ける）。第332期までのソムは `SomH332`（`Common.PinS332` ／ `Pin332` ／ `CompareBuildsH332` ／ `PlaytestH332`・`veil332` の「規定」。第325〜332期の口 `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のソムを `SomH332` へ・`PinS319` ／ `PinSS318` ／ `PinS317` ／ `IsSomNow` は `SomH332` も受ける）。第331期までのトウ ／ カタは `TouH331` ／ `KataH331`（`Common.PinTK331` ／ `Pin331`・`settle330` ／ `stun331` の「規定」・第325〜331期の規定のカタを使う器具は `KataH331`）。第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328`）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326`・`Pin325` も）。`PinTKK324` は規定のトウ ／ `TouH326`〜`TouH331` を `TouH324` へ、規定のカタ ／ `KataH331` を `KataH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替える。第325期までのシガは `ShigaH325`。それより前の固定は `design/HISTORY_PHASES.md`。

**第362期は軽い期で、段0 でササ ＝ 第361期の SS-n を規定にし、本体で自傷軸の立て直し①（カドの二段構え）の版を2つ並べた**（指示書は design/PHASE362_SELFHARM_KADO_SPEC.md・報告は design/PHASE362_SELFHARM_KADO.md）。旧は `SasaH361`（`Common.PinSa361` ／ `Pin361`・古い口の終端 `PinSa360` の後ろ）。`compare` は段0 で 0 セル・版（KD-t ／ KD-r）は規定を動かしていない。全64行 100 / 92.7 / 90.6 / 87.6 / 86.4・主判定19行 100 / 89.1 / 90.7 / 84.1 / 85.0（歯止めの余裕 +51.8pt）・情報セルは変わらない。試遊の台は `Presets.Versions` の末尾に「版・KD-t 自傷」「版・KD-r 自傷」「版・KD-r 自傷 リリ」（第361期の「版・」の2台は外した・「試遊・破片」は規定の駒のまま残した）。

**第361期は軽い期で、段0 でササ ＝ 第360期の SS-w を規定にし、本体で行き場の無い切り落としの版を2つ並べ、破片軸の立て直し（第358〜361期）を締めた**（指示書は design/PHASE361_SHARD_CLOSE_SPEC.md・報告は design/PHASE361_SHARD_CLOSE.md・まとめは design/SHARD_AXIS_SUMMARY.md）。旧は `SasaH360`（`Common.PinSa360` ／ `Pin360`・古い口の終端 `PinHB359` の後ろ）。`compare` は段0 ／ 版（SS-s ／ SS-n）とも 0 セルで、全64行 100 / 92.7 / 90.6 / 87.6 / 86.4・主判定19行 100 / 89.1 / 90.7 / 84.1 / 85.0（歯止めの余裕 +51.8pt）・情報セル 66 / 21 のまま。試遊の台は `Presets.Versions` の末尾に「試遊・破片」「版・SS-s 破片」「版・SS-n 破片」（第360期の「版・」の3台は外した）。

**第360期は軽い期で、段0 でヒビ ＝ 第359期の HB-f を規定にし（ツギの駆け込み ／ 出撃前の板もヒビへ行かない）、本体でササの版を2つ並べた**（指示書は design/PHASE360_SHARD_SASA_SPEC.md・報告は design/PHASE360_SHARD_SASA.md）。旧は `HibiH359`（`Common.PinHB359` ／ `Pin359`・古い口の終端 `PinR358` の後ろ）。`compare` は段0 ／ 版（SS-k ／ SS-w）とも 0 セルで、全64行 100 / 92.7 / 90.6 / 87.6 / 86.4・主判定19行 100 / 89.1 / 90.7 / 84.1 / 85.0（歯止めの余裕 +51.8pt）・情報セル 66 / 21 のまま。試遊の台は `Presets.Versions` の末尾に「版・SS-k 破片」「版・SS-w 破片」「版・SS-w 破片 呪い」（第359期の「版・」の3台は外した）。

**第359期は軽い期で、段0 でガレ ＝ 第358期の GR-r（礫を拾って投げる）を規定にし、本体でヒビの作り直しの版を2つ（＋ 参照の HB-r）並べた**（指示書は design/PHASE359_SHARD_HIBI_SPEC.md・報告は design/PHASE359_SHARD_HIBI.md）。旧は `GareH358`（`Common.PinR358` ／ `Pin358`・古い口の終端 `PinN355` の後ろ）。`compare` は第358期の GR-r の列と同じ 1 行 2 セル（礫 (ガレ×ヒビ×ウロ) 第4 ／ 5波 76.0 ／ 79.5 → 100 ／ 100）で、全64行 100 / 92.7 / 90.6 / 87.6 / 86.4・主判定19行 100 / 89.1 / 90.7 / 84.1 / 85.0（歯止めの余裕 +51.8pt）・情報セル 68 / 21 → 66 / 21（(G9) の注意）。版（HB-s ／ HB-f）の `compare` は 0 セル。試遊の台は `Presets.Versions` の末尾に「版・HB-s 破片」「版・HB-f 破片」「版・HB-f 破片 呪い」（第358期の「版・」の4台は外した）。

**第358期は軽い期・版だけで、破片軸の立て直し①（返しの破片 ／ 礫を拾って投げる）の3版を並べた**（指示書は design/PHASE358_SHARD_AXIS_SPEC.md・報告は design/PHASE358_SHARD_AXIS.md）。規定は動かしていない（`compare` の規定の列は `docs/balance.md` と 0 セル差・全64行 100 / 92.7 / 90.6 / 87.2 / 86.0・主判定19行の第五波 85.0・情報セル 68 / 21 のまま）。版の `compare` で動いたのは `礫 (ガレ×ヒビ×ウロ)` の1行だけ（HB-r 第2〜5波 100 / 100 / 76.0 / 79.5 → 94.0 / 91.0 / 100 / 9.0・GR-r → 100 / 100 / 100 / 100・HB-r＋GR-r → 100 / 100 / 100 / 98.0）で、主判定19行の第五波はどの版も 85.0。ボスはどの並び ／ 版も 0%。試遊の台は `Presets.Versions` の末尾に「版・HB-r 破片」「版・GR-r 破片」「版・HB-r＋GR-r 破片」「版・HB-r＋GR-r 破片 ツギ」。

**第357期は小さな期・試遊の台だけで、ポンの判断で「試遊・呪い」をネル中央の並びに入れ替えた**（指示書は design/PHASE357_CURSE_BOARD_SWAP_SPEC.md・報告は design/PHASE357_CURSE_BOARD_SWAP.md）。新しい「試遊・呪い」は第356期の C（ヒーラーなし）＝ 前1 ワタ ／ 前3 ムド ／ 中央 ネル ／ 後1 クビ ／ 後3 ウツ（`Presets.CurseCenterNel`）で、ボス 100・9.0T ／ 近衛 100・5.0T ／ 大隊 100・4.7T ／ 強 第4波 79・10.1T——第356期 §5 の C の列と 7 波とも同じ（`db356 s357`）。旧の並び（中央 クビ ／ 後1 ネル）は `Common.CurseBoardH356`（`Presets.CursePlay(Wata, Kubi)`）・`Presets.Versions` を走査する器具は `Common.VersionsH356`。固定した器具は `db351`（`Top1`・`db353` もこれを引く）／ `db354` ／ `db355`（`Play` と check の素の台）／ `db356`（`Play`・いまの台は `PlayNow`）／ `inv348 roster`——HEAD（6ce184f3）と出力が 28 本とも同じ。「試遊・呪い 壁」は比べる台として残した。規則は変えていない（`compare` 0 セル・全64行 100 / 92.7 / 90.6 / 87.2 / 86.0・主判定19行の第五波 85.0 のまま）。

**第356期は軽い期で、段0 でネル ＝ 第355期の N-100（呪われた傷は癒えない）を規定にし、本体で壁を入れた呪いの台を席の総当たりで探した**（指示書は design/PHASE356_CURSE_WALL_SPEC.md・報告は design/PHASE356_CURSE_WALL.md）。旧は `NelH355`（`Common.PinN355` ／ `Pin355`・古い口の終端 `PinM354` の後ろ）。`compare` は第355期の N-100 の列と同じ 5 行 8 セル（反撃 (ヒサ×カド) ／ 突き出し (セロ×ヨミ) ／ 逆しま ／ 逆しま改 ／ 反撃改 (ドハ×カド)）・全64行 100 / 92.7 / 90.6 / 87.2 / 86.0・主判定19行の第五波 85.0。総当たり（ネル ／ ワタ ／ ウツ ＋ ムド ／ クビ ／ ゴルム ／ ガルド ／ バン ／ ツギ から2枚 × 120 並び ＝ 1,800）でボスに勝てる並びは 667——効くのはツギ（板が勇者の全体攻撃を受け止め、ワタがツギの呪いもウツへ回してウツの1発が 70 前後まで伸びる）。1位「ウツ・ワタ・ネル・ムド・ツギ」はボス 100%・8.0T ／ 近衛 100・6.3T ／ 大隊 100・7.1T ／ 強 第4波 94%（「試遊・呪い 壁」に入れた）。ツギなしでも、試遊・呪いのネルとクビを入れ替えた「ワタ・ムド・ネル・クビ・ウツ」がボス 100%・9.0T ／ 近衛 5.0T ／ 大隊 4.7T（ネルが中央だと呪詛の漏れが味方4枚に届き、ワタ → ウツへ回る呪いが増える）。デバフの行はボスの勝率で軸の1位（同率）に・倒しT は 6位（燃焼 ／ 標のポンの台 4.0T）。器具 `db356`。

**第355期は軽い期で、段0 でムド ＝ 第354期の M1＋M2・ワタ ＝ 配りを規定にし、本体で「呪われた傷は癒えない」の版を3つ並べた**（指示書は design/PHASE355_CURSE_SCAR_SPEC.md・報告は design/PHASE355_CURSE_SCAR.md）。旧は `MudoH354` ／ `WataH354`（`Common.PinM354` ／ `Pin354`・古い口の終端 `PinU353` の後ろ）。`compare` は `docs/balance.md` と 0 セル差（全64行 100 / 92.6 / 90.6 / 87.2 / 86.1・主判定19行の第五波 85.1）。「試遊・呪い」は近衛 100・6.8T ／ 大隊 100・5.4T ／ 強 第4波 90%。`docs/elite.md` の `速攻 (ボルグ×ムド)` が精鋭の勝ち 9.9 → 73.4%。本体: N-100（ネルの札・呪われている敵が受けた傷と同じだけ最大HPを削る・誰の傷でも）／ N-50（半分）／ U（ウツの札・ウツの直の一撃だけ）。勇者は T1 からムドの祟りで呪われている。試遊・呪いは N-100 で勇者が一度も癒えず最大HPが 893 まで下がるが、味方は T10 に全滅して 0%（机上では T13 に倒せる）。生き残る台では勇者を倒した——逆しま (ネル×ウツ) N-100 12%・15.8T ／ N-50 2%、速攻 (ボルグ×ムド) N-100 4%・10.3T（削りの半分は燃焼の刻み）。U は 0%。回復しない敵には効かないので精鋭 ／ 本編はほとんど動かない（弱体×破片の本編2 だけ N-100 で 95 → 81%）。`compare` は N-100 で 5 行 8 セル・主判定の第五波 85.0。試遊の台「版・N-100 ／ N-50 ／ U 呪い」。器具 `db355`。

**第354期は軽い期で、段0 でウツ ＝ 第353期の UT-o（上限超え）を規定にし、本体でムドの版を4つ並べた**（指示書は design/PHASE354_UTSU_MUDO_SPEC.md・報告は design/PHASE354_UTSU_MUDO.md）。旧のウツは `UtsuH353`（`Common.PinU353` ／ `Pin353`・古い口の終端 `PinW351` の後ろ）。`compare` は `docs/balance.md` と 0 セル差（第353期の UT-o の列と同じ・全64行 100 / 92.6 / 90.6 / 87.2 / 86.1・主判定19行の第五波 85.1）。「試遊・呪い」は近衛 100・7.1T ／ 大隊 100・5.9T ／ 本編2 3.2T ／ 強 第4波 84%。本体の版（M1 呪いが怒りに ／ M2 呪われるほど重い ／ M1＋M2 ／ M1＋M2＋配り）はどれもボス 0%・`compare` 0 セル。最も届くのは M1＋M2＋配り（試遊・呪い × ボス 210 → 234 ／T・最も減った HP 2,707 → 2,650・近衛 7.1 → 6.8T ／ 大隊 5.9 → 5.4T）。M1 ／ M2 だけだと試遊・呪いの与ダメが下がる（179 ／ 174）——段0 の後は呪い 1 点がウツで1ターン +15・ムドで +2 になり、M のムドの呪いをワタが拾わなくなるぶんウツへ回る呪いが 10 → 7 に減るため。ワタ ／ ウツのいない速攻 (ボルグ×ムド) では M1＋M2 でムドのボスへの与ダメ 11 → 51 ／T・近衛 0 → 15%。試遊の台「版・M1 ／ M2 ／ M1＋M2 ／ M1＋M2＋配り 呪い」。器具 `db354`。

**第353期は軽い期・版だけで、デバフ軸の立て直し②（呪いを火力に）の3版を並べた**（指示書は design/PHASE353_DEBUFF_BOSS_SPEC.md・報告は design/PHASE353_DEBUFF_BOSS.md）。規定は動かしていない（`compare` の規定の列は `docs/balance.md` と 0 行差・3版とも 0 セル・主判定19行の第五波 85.1 のまま）。UT-o（ウツ: 下げ幅 12 を超えた分は 1 につき攻撃力 +3）／ UK-c（ウケの転生: 殴った敵がこの戦で受けた弱体の累計のうち、まだ奪っていない分の半分を奪う）／ 両方。Phase 0: 「試遊・呪い」× ボスの与ダメは 142 ／T・勇者は毎ターン満タンまで癒え、T10 までに倒すには 1,380 ／T（×9.7）。どの版もボス 0%——最も減った HP の平均は UT-o 2,815 → 2,707・UT-o ＋ UK-c（ウケ入りの台 ワタ・ムド・ウケ・ネル・ウツ）2,740。UT-o は精鋭を速くした（近衛 97・9.1T → 100・7.1T ／ 大隊 7.1 → 5.9T）。UK-c が奪う量はボスで 1戦 17.9・−1 は 0 回（ネルが開戦時に敵全員を呪う）。ウケ入りの台の精鋭は規定のウケでも UK-c でも 0%（クビを外すと崩れる）。試遊の台「版・UT-o 呪い」「版・UK-c 呪い」「版・UT-o＋UK-c 呪い」。器具 `db353`。

**第352期は軽い期・規定化だけで、ワタ ＝ 第351期の WT-u を規定にした**（指示書は design/PHASE352_WATA_WTU_SETTLE_SPEC.md・報告は design/PHASE352_WATA_WTU_SETTLE.md）。拾う範囲は味方全員（ワタ自身 ／ ウツを除く）、拾った弱体はまずウツへ手数が5発に届く下げ幅まで回し、余りを最も強い敵へ。旧は `WataH351`（`Common.PinW351` ／ `Pin351`・古い口の終端 `PinB349` の後ろ）。`compare` は `docs/balance.md` と 0 セル差（第351期の WT-u の列と 320 ／ 320 セル一致・全64行 100 / 92.6 / 90.6 / 87.2 / 86.1・主判定19行の第五波 85.1）。「試遊・呪い」は近衛 97・9.1T ／ 大隊 100・7.1T ／ 本編2 100・3.4T ／ 強 第4波 80%（第351期の WT-u と同じ）。交差帯の `弱体×被弾 (ドハ×ワタ×ヒビ)` が第2 ／ 第5波 98.0 ／ 95.5 → 100。`elite.md` は動かない。「版・」の4台を外した。

**第351期は軽い期・版だけで、デバフ軸の立て直し①（押し付け ／ 交換 ／ 奪う）の4版を並べた**（指示書は design/PHASE351_DEBUFF_PUSH_SPEC.md・報告は design/PHASE351_DEBUFF_PUSH.md）。規定は動かしていない（`compare` の規定の列は `docs/balance.md` と 0 行差・4版とも 0 セル・主判定19行の第五波 85.1 のまま）。Phase 0: ネル ／ ワタ ／ ウツの席 180 並びはボスがすべて 0%、精鋭の1位は ワタ・ムド・クビ・ネル・ウツ（近衛 ／ 大隊 100%・「試遊・呪い」）——第348期の「デバフは精鋭 0%」は席のせい。ワタが中央 ／ ワタとウツが隣だと弱い（規定のワタはウツの呪いまで拾う）。ボスは伸び +11/T に下げる量（約 6/T）が追いつかず、敵1体なので呪いの分け合い（①）も起きない。大隊では ① が主役（ウツの1発が 5〜6 体に分かれて 3.3〜3.4 体を倒す）。WT-a（味方全員から拾う・ウツは除く）は拾う量 1.2〜1.7 倍・精鋭 ±1〜7pt。WT-x（交換）は敵に強化があるのがボスだけで 1戦 0.7〜8.2 しか取れない。WT-u（ウツへ回す）はウツが開戦時から5発で決着が最も早い（本編2 7.6 → 3.4T）が軛の波で落ちる（84 → 26%）。UK-r（ウケの転生・奪う）はウケ入りの台の本編を 17.1 → 5.1T にしたが、主因は規定のウケがウツの呪いを背負わなくなったこと。どの版もボスは 0%。試遊の台「試遊・呪い」「版・WT-a ／ WT-x ／ WT-u ／ UK-r 呪い」。器具 `db351`。

**第350期は軽い期・規定化だけで、燃焼の BN-a（被弾の燃焼では火の癒し ／ 火の変換が回復しない）を規定にした**（指示書は design/PHASE350_BURN_BNA_SETTLE_SPEC.md・報告は design/PHASE350_BURN_BNA_SETTLE.md）。門は札 `BurnHitNoMend` を規定のボルグ ／ ホタ ／ ヒヨに持たせた（旧は `BorgH349` ／ `HotaH349` ／ `HiyoH349`・`Common.PinB349`）。`compare` は 1 行 1 セル（`死軸×ヒヨ (ゾト×火選り)` 第5波 90.0 → 83.5・第349期の BN-a の列とはこの1セルだけ違う）。全64行 100 / 92.6 / 90.6 / 87.2 / 86.1・主判定19行 100 / 88.9 / 90.7 / 84.0 / 85.1（変わらず）・情報セル 70 / 22（変わらず）。「試遊・燃焼 ポンの台」は第349期の BN-a と同じ（ボス 4.0T ／ 精鋭 3.0T ／ 強 24 ／ 72 ／ 100 ／ 89%）。「版・BN」の5台は外した。docs/ を再生成した（第347〜349期の分もまとめて入った）。

**第349期は軽い期・版だけで、燃焼を抑える5つの版を並べた**（指示書は design/PHASE349_BURN_TRIM_SPEC.md・報告は design/PHASE349_BURN_TRIM.md）。規定は動かしていない（`compare` の規定の列は `docs/balance.md` と 0 行差・全64行 100 / 92.6 / 90.6 / 87.2 / 86.2・主判定19行の第五波 85.1 は第346期のまま）。段0 で「試遊・燃焼 ポンの台」（ムド・ボルグ・ホタ・ガルド・ヒヨ）を `Presets.Versions` に足した（ボス × seed 7 は 4ターン・生存5体）。Phase 0: 180 並びのうち 76 がボス 4T 以下・ボルグ中央なら全部 4.0T——第348期の「燃焼は遅い」は席のせい。BN-f（半減なし＋変換半分）は強い条件で 100 → 0%・BN-a（被弾の燃焼では癒えない）は 24〜100%・BN-g ／ BN-d は勝率を動かさない。どの版もボス 4.0T ／ 精鋭 3.0T は動かない。`compare` は BN-f ／ g ／ f＋d で1セル（死軸×ヒヨ 第5波 −1.0）・BN-d は規則として全行に掛けても 0 セル。

**第348期は数えるだけの期で、駒と軸の棚卸しをした**（指示書は design/PHASE348_AXIS_INVENTORY_SPEC.md・報告は design/PHASE348_AXIS_INVENTORY.md）。規則・数値・文面・`Presets`・`compare` の行は変えていない（`compare` は `docs/balance.md` と 0 行差・全64行 100 / 92.6 / 90.6 / 87.2 / 86.2・主判定19行の第五波 85.1 は第346期のまま・`docs/` は再生成していない）。足したのは器具 `inv348` と計数だけの帳簿 `UnitTally.Inv348Out` ／ `Inv348In`（`SetCounter` の増えた分を書き手と受け手に付ける・`HarmCensus` のときだけ）。§3: 10 軸 × 代表台2 × 13 の物差し（ボス ／ 近衛 ／ 大隊 ／ 本編 第2・4・5波 ／ 九体 ／ 的・一 ／ 的・九 ／ 強 第2〜5波）——燃焼の2台だけが全物差しで 100%、ただしボスの倒しT 11.8 ／ 14.5T（標 守り型 4.0T）・的・一 3位・ボスで味方が3体倒れる。§4: ボルグの命は火の鎧 ＋ 火の癒し（受けた量を全部戻す・強 第5波で外すと 95 ／ 41% 倒れる）、ホタの与ダメの 98% は火勢3〜4 の ×7（大技4枚は1度も出ない）。§5: チェック波の移動の台は第232期の駒よりボス 9 → 98%——移動が落ちたのではなく燃焼が 0 → 100% に上がった。§2: 立ち絵の無い 16 枚の帰属・役割の重なり（セッキ ≒ ゴルム・ウケ ≒ ワタ・トモ ≒ カリ）・資源の地図（敵は味方に状態異常 ／ 弱体をほぼ書かない）。sweep fast 合格・audit ずれ 0。

**第347期は軽い期・版だけで、クグの「流す」（浴びた状態異常を糸で組み付いた敵へ）を3版並べた**（指示書は design/PHASE347_KUGU_FLOW_SPEC.md・報告は design/PHASE347_KUGU_FLOW.md）。FL-a（写す・毒と燃焼）／ FL-b（移す・毒と燃焼）／ FL-c（移す・害のあるもの13種）・規定は動かしていない。`compare` は3版とも動いたセル 0（全64行 100 / 92.6 / 90.6 / 87.2 / 86.2・主判定19行の第五波 85.1 は第346期のまま）。Phase 0: 敵はクグに状態異常をほとんど書かず、浴びるのはボルグの火（縛め非収入型 1.72 回 ／戦）・クビの萎縮（光の盾 重 0.71 回）などの味方の漏れ。漏れた一撃は組み付いた敵にもすでに付けているので、燃焼 ／ 萎縮の流れは敵に何も増やさない。代表台 4（ポンの台 ／ 縛め非収入型 ／ 光の盾 重 ／ 器具・毒）× 5 波で勝率は1セルも動かず、移す版でクグが長く生きる（縛め非収入型 近衛 3.0 → 5.0T）だけ。試遊の台「版・FL-a ／ FL-b ／ FL-c 縛め非収入型」。器具 `flow347`。

**第346期は軽い期・規定化だけで、ゴルム ＝ 第345期の RP-b（ロケットパンチ ＋ 捕獲）を規定にした**（ポンの判断・指示書は design/PHASE346_GOLM_RP_SETTLE_SPEC.md・報告は design/PHASE346_GOLM_RP_SETTLE.md）。規定のゴルム ＝ 第345期の規定（`GolmH345`・明示の定義に）＋ `GolmRocketPunch` ＋ `GolmRocketGrab`。`compare` の規定の列は 18 行 49 セル（上がった 40 セル・落ち 9 セル）——第345期の RP-b の列と 320 ／ 320 セル一致。`spread` §4: 全64行 100 / 92.1 / 89.5 / 85.2 / 84.4 → 100 / 92.6 / 90.6 / 87.2 / 86.2・主判定19行 100 / 87.7 / 89.6 / 83.2 / 82.5 → 100 / 88.9 / 90.7 / 84.0 / 85.1・余裕 +49.3 → +51.9pt・情報セル 75 ／ 25 → 70 ／ 22（(G9) の注意: 100% に張り付いたセルが増えた）。

### 第345期まで `CLAUDE.md` の「現状値」にあった索引の段落（第346期に逐語で移した）

**最後に動かした期: 第345期**（**軽い期**。**段0: ゴルム ＝ 第344期の S3（SW-a＋b ＋ 吐き捨てる・弱った敵だけ ／ 腹を使う）を規定にした**（ポンの判断・旧の規定は `GolmH344`）——`compare` は第344期の SW-a＋b の列と 320 ／ 320 セル一致（16 行 30 セル上がる）。本体: 呑めない手番の版 RP-a ロケットパンチ（誰にでも届く手・攻 ＋ 腹の 1 割）／ RP-b ロケットパンチ ＋ 捕獲（殴れば呑める敵を先に殴り、同じ手番で掴んで呑む）／ GA-a 踏み潰し（隣に半分）（`GolmRPa` ／ `GolmRPb` ／ `GolmGAa`・規定は動かしていない）。主判定19行の第五波は 82.5 → RP-a 82.4 ／ RP-b 85.1 ／ GA-a 84.1・突き出しの第2波 +16〜+19・ボスの倒しT は動かない・壊れの兆し無し（RP-a は (G2) の「制約」2行）。試遊の台「版・RP-a ／ RP-b ／ GA-a 守り型」「版・RP-b 毒」。器具 `rp345`・報告は `design/PHASE345_GOLM_ROCKET_PUNCH.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第344期までの2段落は第345期に移した）。

**最後に `compare` が動いた期: 第345期**（段0 の規定化で 17 行 35 セル（第2〜5波で上がった 16 行 30 セル・落ち 5 セル）——第344期の SW-a＋b の列と同じ）。**過去の器具の固定**: 第344期までのゴルムは `GolmH344`（`Common.PinG344` ／ `Pin344` ／ `CompareBuildsH344` ／ `PlaytestH344`・`golm343` ／ `sw344` の「規定」。古い口の終端 `PinK342` の最後に `PinG344`・`IsGolmNow`）。第342期までのカタは `KataH342`（`Common.PinK342` ／ `Pin342` ／ `CompareBuildsH342` ／ `PlaytestH342`・`kata342` の「規定」。古い口の終端 `PinM339` の最後に `PinK342`・カタをもっと古い規定へ替える口は `IsKataNow` で受ける）。第339期までのミサは `TomeH339`（`Common.PinM339` ／ `Pin339` ／ `CompareBuildsH339` ／ `PlaytestH339`・`grow339` の「規定」。古い口の終端 `PinH337` の最後に `PinM339`・`PinM333` と `IsMisaNow` は `TomeH339` も受ける）。第337期までのヒサは `HisaH337`（`Common.PinH337` ／ `Pin337` ／ `CompareBuildsH337` ／ `PlaytestH337`・`mark337` の「規定」。古い口の終端 `PinD335` の最後に `PinH337`・ヒサをもっと古い規定へ替える口（`Pin299`〜`Pin304` ／ `PinS317` ／ `PinSS318` ／ `PinSH321` ／ `guard294` ほか）は `IsHisaNow` で受ける）。第335期までのドハは `DohaH335`（`Common.PinD335` ／ `Pin335` ／ `CompareBuildsH335` ／ `PlaytestH335`・`doha335` の「規定」。古い口の終端 `PinZ334` の最後に `PinD335`・`PinDS316` ／ `markheal295` は `IsDohaNow` で受ける）。第334期までのザンは `ZanH334`（`Common.PinZ334` ／ `Pin334` ／ `CompareBuildsH334` ／ `PlaytestH334`・`zan334` の「規定」。古い口の終端 `PinM333` の最後に `PinZ334` を通す・ザンをもっと古い規定へ替える口（`Pin299` ／ `Pin300` ／ `Pin301` ほか）は `IsZanNow` で `ZanH334` も受ける）。第333期までのミサは `TomeH333`（`Common.PinM333` ／ `Pin333` ／ `CompareBuildsH333` ／ `PlaytestH333`。第325〜333期の口 `PinS332` ／ `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のミサを `TomeH333` へ・ミサを `TomeMb` へ替える口（`Pin299` ほか）は `IsMisaNow` で `TomeH333` も受ける）。第332期までのソムは `SomH332`（`Common.PinS332` ／ `Pin332` ／ `CompareBuildsH332` ／ `PlaytestH332`・`veil332` の「規定」。第325〜332期の口 `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のソムを `SomH332` へ・`PinS319` ／ `PinSS318` ／ `PinS317` ／ `IsSomNow` は `SomH332` も受ける）。第331期までのトウ ／ カタは `TouH331` ／ `KataH331`（`Common.PinTK331` ／ `Pin331`・`settle330` ／ `stun331` の「規定」・第325〜331期の規定のカタを使う器具は `KataH331`）。第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328`）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326`・`Pin325` も）。`PinTKK324` は規定のトウ ／ `TouH326`〜`TouH331` を `TouH324` へ、規定のカタ ／ `KataH331` を `KataH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替える。第325期までのシガは `ShigaH325`。それより前の固定は `design/HISTORY_PHASES.md`。

**第345期は軽い期で、段0 でゴルム ＝ 第344期の S3（SW-a＋b ＋ 吐き捨てる）を規定にした**（ポンの判断・指示書は design/PHASE345_GOLM_ROCKET_PUNCH_SPEC.md・報告は design/PHASE345_GOLM_ROCKET_PUNCH.md）。規定のゴルム ＝ 第1〜344期の規定（`GolmH344`・明示の定義に）＋ `GolmSwallowSpit` ＋ `GolmSwallowSpend` ＋ `GolmSwallowWeak`・手番 `[Skill]`。`compare` の規定の列は 17 行 35 セル（上がった 16 行 30 セル・落ち 5 セル）——第344期の SW-a＋b の列と 320 ／ 320 セル一致。`spread` §4: 全64行 100 / 91.8 / 89.4 / 83.3 / 83.5 → 100 / 92.1 / 89.5 / 85.2 / 84.4・主判定19行 100 / 87.2 / 89.1 / 82.4 / 81.3 → 100 / 87.7 / 89.6 / 83.2 / 82.5・余裕 +48.1 → +49.3pt・情報セル 75 ／ 25（動かない）。本体の版の `compare`（基準は段0 入りの規定）: RP-a 14 行 28 セル上がり 14 セル落ち（第五波 82.4）／ RP-b 18 行 40 セル・9 セル（85.1）／ GA-a 19 行 42 セル・3 セル（84.1）。

### 第344期まで `CLAUDE.md` の「現状値」にあった索引の段落（第345期に逐語で移した）

**最後に動かした期: 第344期**（**軽い期・版だけ**。ゴルムの「精気を呑む」（GT-a2 吐き捨てる）の呑む条件: SW-a 腹を使う（呑んだ HP だけ腹が減る）／ SW-b 弱った敵だけ（最大 HP の3割以下）／ SW-a＋b（`GolmSWa` ／ `GolmSWb` ／ `GolmSWab`・規定は動かしていない・`compare` の規定の列 0 セル）。主判定19行の第五波は GT-a2 91.9 ／ SW-a 89.1 ／ SW-b 82.5 ／ SW-a＋b 82.5（規定 81.3）——**弱りの条件が効きの大部分**で、SW-b ／ SW-a＋b の「呑む」は止め（呑んだ敵の HP は最大の 10〜23%）になる。壊れの兆し無し。試遊の台「版・SW-a ／ SW-b ／ SW-a＋b 守り型」「版・SW-a＋b 毒」。器具 `sw344`・報告は `design/PHASE344_GOLM_SWALLOW_LIMIT.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第343期までの段落は第344期に移した）。

**最後に `compare` が動いた期: 第343期**（段0 の規定化で1行2セル: `感電 (シガ×カタ×ソム)` 第2波 90.5 → 91.5 ／ 第3波 91.0 → 92.0——第342期の K3 の列と同じ）。**過去の器具の固定**: 第342期までのカタは `KataH342`（`Common.PinK342` ／ `Pin342` ／ `CompareBuildsH342` ／ `PlaytestH342`・`kata342` の「規定」。古い口の終端 `PinM339` の最後に `PinK342`・カタをもっと古い規定へ替える口は `IsKataNow` で受ける）。第339期までのミサは `TomeH339`（`Common.PinM339` ／ `Pin339` ／ `CompareBuildsH339` ／ `PlaytestH339`・`grow339` の「規定」。古い口の終端 `PinH337` の最後に `PinM339`・`PinM333` と `IsMisaNow` は `TomeH339` も受ける）。第337期までのヒサは `HisaH337`（`Common.PinH337` ／ `Pin337` ／ `CompareBuildsH337` ／ `PlaytestH337`・`mark337` の「規定」。古い口の終端 `PinD335` の最後に `PinH337`・ヒサをもっと古い規定へ替える口（`Pin299`〜`Pin304` ／ `PinS317` ／ `PinSS318` ／ `PinSH321` ／ `guard294` ほか）は `IsHisaNow` で受ける）。第335期までのドハは `DohaH335`（`Common.PinD335` ／ `Pin335` ／ `CompareBuildsH335` ／ `PlaytestH335`・`doha335` の「規定」。古い口の終端 `PinZ334` の最後に `PinD335`・`PinDS316` ／ `markheal295` は `IsDohaNow` で受ける）。第334期までのザンは `ZanH334`（`Common.PinZ334` ／ `Pin334` ／ `CompareBuildsH334` ／ `PlaytestH334`・`zan334` の「規定」。古い口の終端 `PinM333` の最後に `PinZ334` を通す・ザンをもっと古い規定へ替える口（`Pin299` ／ `Pin300` ／ `Pin301` ほか）は `IsZanNow` で `ZanH334` も受ける）。第333期までのミサは `TomeH333`（`Common.PinM333` ／ `Pin333` ／ `CompareBuildsH333` ／ `PlaytestH333`。第325〜333期の口 `PinS332` ／ `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のミサを `TomeH333` へ・ミサを `TomeMb` へ替える口（`Pin299` ほか）は `IsMisaNow` で `TomeH333` も受ける）。第332期までのソムは `SomH332`（`Common.PinS332` ／ `Pin332` ／ `CompareBuildsH332` ／ `PlaytestH332`・`veil332` の「規定」。第325〜332期の口 `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のソムを `SomH332` へ・`PinS319` ／ `PinSS318` ／ `PinS317` ／ `IsSomNow` は `SomH332` も受ける）。第331期までのトウ ／ カタは `TouH331` ／ `KataH331`（`Common.PinTK331` ／ `Pin331`・`settle330` ／ `stun331` の「規定」・第325〜331期の規定のカタを使う器具は `KataH331`）。第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328`）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326`・`Pin325` も）。`PinTKK324` は規定のトウ ／ `TouH326`〜`TouH331` を `TouH324` へ、規定のカタ ／ `KataH331` を `KataH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替える。第325期までのシガは `ShigaH325`。それより前の固定は `design/HISTORY_PHASES.md`。

**第344期は軽い期で、規定は動かしていない**（指示書は design/PHASE344_GOLM_SWALLOW_LIMIT_SPEC.md・報告は design/PHASE344_GOLM_SWALLOW_LIMIT.md）。ゴルムの呑む条件の版（SW-a ／ SW-b ／ SW-a＋b）を足した。`compare` は規定の列 0 セル・版は SW-a 19 行 ／ SW-b 17 行 ／ SW-a＋b 16 行が上がる（主判定19行の第五波 89.1 ／ 82.5 ／ 82.5）。`spread` §4 は第343期のまま。

### 第343期まで `CLAUDE.md` の「現状値」にあった索引の段落（第344期に逐語で移した）

**最後に動かした期: 第343期**（**軽い期**。**段0: カタ ＝ K3（KT-b ＋ 避雷針・跳ねる）を規定にした**（ポンの判断・旧の規定は `KataH342`）——`compare` 1行2セル（第342期の K3 の列と同じ）。本体: ゴルムの手番「精気を呑む」の版（GT-a2 吐き捨てる ／ GT-a1 消化 ／ GT-a3 膨れる・`GolmGTa2` ／ `GolmGTa1` ／ `GolmGTa3`・規定は動かしていない）。HP が腹（巨躯で飲み込んだ量）以下の敵を呑む（攻撃ではない・引き継ぎ ／ 飛び火なし）。**腹が減らないので本編の弱っていない敵まで呑め**、`compare` で 3 版とも 20 行 49〜51 セルが上がる（主判定の第五波 81.3 → 92）・精鋭 ／ ボスは動かない。試遊の台「版・GT吐き捨て ／ GT消化 ／ GT膨れ 守り型」「版・GT吐き捨て 感電」。器具 `golm343`・報告は `design/PHASE343_KATA_SETTLE_GOLM_SWALLOW.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第342期までの2段落は第343期に移した）。

**第343期は軽い期で、段0 でカタ ＝ 第342期の K3（KT-b ＋ 避雷針・跳ねる）を規定にした**（ポンの判断・指示書は design/PHASE343_KATA_SETTLE_GOLM_SWALLOW_SPEC.md・報告は design/PHASE343_KATA_SETTLE_GOLM_SWALLOW.md）。規定のカタ ＝ 第332〜342期の規定（`KataH342`・明示の定義に）＋ `ThundercloudAllyPops` ＋ `KataRod` ＋ `KataRodChain`。`compare` の規定の列は1行2セル（`感電` 第2波 ／ 第3波 +1.0）——第342期の K3 の列と一致。`spread` §4 は小数1桁で動かない（全64行 100 / 91.8 / 89.4 / 83.3 / 83.5・主判定19行 100 / 87.2 / 89.1 / 82.4 / 81.3・余裕 +48.1pt・情報セル 75 ／ 25）。本体のゴルム GT の版の `compare` は 3 版とも 20 行 49〜51 セル（主判定の第五波 81.3 → 91.9〜92.0）。

### 第342期まで `CLAUDE.md` の「現状値」にあった索引の段落（第343期に逐語で移した）

**最後に動かした期: 第342期**（**軽い期・版だけ**。カタの見せ場: KT-b（味方の感電の弾けも雷雲 +1）／ KT-b ＋ 避雷針（カタの感電が弾けたら隣の味方へ放電せず敵へ逆雷・カタは痺れない／萎縮しない・1発 ／ 跳ねる）（`KataKTb` ／ `KataKTr1` ／ `KataKTrJ`・規定は動かしていない・`compare` の規定の列 0 セル）。Phase 0: カタは精鋭で痺れて手番の 6〜17% を失う（きっかけはほぼ殴られて弾けた）・雷雲は雷1回あたり 14〜23。KT-b は雷雲 +0.3〜1.0 でほぼ動かない。避雷針で痺れ 0・逆雷 1戦 0.5〜0.8 回・カタの割合 12〜16 → 17〜22%・光の盾 × ボス 83 → 100%。壊れの兆し無し。試遊の台「版・KT-b ／ 避雷針1発 ／ 避雷針跳ね ポンの台」。器具 `kata342`・報告は `design/PHASE342_KATA_ROD.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第341期までの段落は第342期に移した）。

**最後に `compare` が動いた期: 第340期**（規定化で1行1セル: `標経済 (ヒサ×ザン×ミサ)` 第2波 81.5 → 91.5——第339期の FG-b の列と同じ）。**過去の器具の固定**: 第339期までのミサは `TomeH339`（`Common.PinM339` ／ `Pin339` ／ `CompareBuildsH339` ／ `PlaytestH339`・`grow339` の「規定」。古い口の終端 `PinH337` の最後に `PinM339`・`PinM333` と `IsMisaNow` は `TomeH339` も受ける）。第337期までのヒサは `HisaH337`（`Common.PinH337` ／ `Pin337` ／ `CompareBuildsH337` ／ `PlaytestH337`・`mark337` の「規定」。古い口の終端 `PinD335` の最後に `PinH337`・ヒサをもっと古い規定へ替える口（`Pin299`〜`Pin304` ／ `PinS317` ／ `PinSS318` ／ `PinSH321` ／ `guard294` ほか）は `IsHisaNow` で受ける）。第335期までのドハは `DohaH335`（`Common.PinD335` ／ `Pin335` ／ `CompareBuildsH335` ／ `PlaytestH335`・`doha335` の「規定」。古い口の終端 `PinZ334` の最後に `PinD335`・`PinDS316` ／ `markheal295` は `IsDohaNow` で受ける）。第334期までのザンは `ZanH334`（`Common.PinZ334` ／ `Pin334` ／ `CompareBuildsH334` ／ `PlaytestH334`・`zan334` の「規定」。古い口の終端 `PinM333` の最後に `PinZ334` を通す・ザンをもっと古い規定へ替える口（`Pin299` ／ `Pin300` ／ `Pin301` ほか）は `IsZanNow` で `ZanH334` も受ける）。第333期までのミサは `TomeH333`（`Common.PinM333` ／ `Pin333` ／ `CompareBuildsH333` ／ `PlaytestH333`。第325〜333期の口 `PinS332` ／ `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のミサを `TomeH333` へ・ミサを `TomeMb` へ替える口（`Pin299` ほか）は `IsMisaNow` で `TomeH333` も受ける）。第332期までのソムは `SomH332`（`Common.PinS332` ／ `Pin332` ／ `CompareBuildsH332` ／ `PlaytestH332`・`veil332` の「規定」。第325〜332期の口 `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のソムを `SomH332` へ・`PinS319` ／ `PinSS318` ／ `PinS317` ／ `IsSomNow` は `SomH332` も受ける）。第331期までのトウ ／ カタは `TouH331` ／ `KataH331`（`Common.PinTK331` ／ `Pin331`・`settle330` ／ `stun331` の「規定」・第325〜331期の規定のカタを使う器具は `KataH331`）。第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328`）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326`・`Pin325` も）。`PinTKK324` は規定のトウ ／ `TouH326`〜`TouH331` を `TouH324` へ、規定のカタ ／ `KataH331` を `KataH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替える。第325期までのシガは `ShigaH325`。それより前の固定は `design/HISTORY_PHASES.md`。

**第342期は軽い期で、規定は動かしていない**（指示書は design/PHASE342_KATA_ROD_SPEC.md・報告は design/PHASE342_KATA_ROD.md）。カタの KT-b ／ 避雷針（1発 ／ 跳ねる）の版を足した。`compare` は規定の列 0 セル・3版とも1行2セル（`感電 (シガ×カタ×ソム)` 第2波 ／ 第3波 +1.0）。`spread` §4 は第340期のまま。

### 第341期まで `CLAUDE.md` の「現状値」にあった索引の段落（第342期に逐語で移した）

**最後に動かした期: 第341期**（**軽い期・数え方だけ**。戦績の「仕掛け」の列: 粉塵爆発 ／ 焼は粉の持ち主（トウ）、糸玉の放電は糸玉の持ち主（クグ）の手柄として数える（`UnitTally.CreditToEnemy` ／ `CreditToAlly`・engine の `NoteCredit341`・計数のみ）。戦績パネルに「仕掛け(敵)」「仕掛け(味)」。規則は動かしていない（`compare` 0 セル・`docs/` 差 0・台本の照合 135 本で差 0）。ポンの台 × ボス × seed 7 で勇者の被(味) 2,736 のうち 2,374 が仕掛け（トウ 976 ／ クグ 1,414）・精鋭ではトウの与(敵)＋仕掛け(敵) が全体の 45〜59%。器具 `credit341`・報告は `design/PHASE341_CREDIT_COLUMNS.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第340期までの段落は第341期に移した）。

**第341期は軽い期で、規則を1つも変えていない**（数え方だけ・指示書は design/PHASE341_CREDIT_COLUMNS_SPEC.md・報告は design/PHASE341_CREDIT_COLUMNS.md）。戦績の「仕掛け」の列（`UnitTally.CreditToEnemy` ／ `CreditToAlly`）を足した。`compare` 0 セル・`docs/` 差 0・`spread` §4 は第340期のまま。

### 第340期まで `CLAUDE.md` の「現状値」にあった索引の段落（第341期に逐語で移した）

**最後に動かした期: 第340期**（**軽い期・規定化だけ**。**ミサ ＝ FG-b（敵に標持ちが1体もいなければ、羽の一振りの頭に羽が3枚増える・乱射しても減らない・`FeatherLoss` を外して `FeatherGrowUnmarked`）を規定にした**（ポンの判断 F2・旧の規定は `TomeH339`）。代表台は第339期の FG-b の列と全部一致（第2波だけ動く: ボス台 70 → 97%・三人組 86 → 100%・標経済 72 → 96%・書き手なし 98 → 88%・第5波 98 → 84%）。試遊の台は「試遊・感電 ポンの台」＋「試遊・ミサ 書き手なし」。器具 `settle340`・報告は `design/PHASE340_MISA_GROW_SETTLE.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第339期までの2段落は第340期に移した）。

**第340期は軽い期で、規定化だけ: ミサ ＝ 第339期の FG-b（標が無いと羽が増えていく）を規定にした**（ポンの判断 F2・指示書は design/PHASE340_MISA_GROW_SETTLE_SPEC.md・報告は design/PHASE340_MISA_GROW_SETTLE.md）。規定のミサ ＝ 第334〜339期の規定（`TomeH339`・明示の定義に）− `FeatherLoss` ＋ `FeatherGrowUnmarked`。`compare` の規定の列は1行1セル（`標経済` 第2波 81.5 → 91.5）——第339期の FG-b の列と一致。`spread` §4: 全64行 100 / 91.8 / 89.4 / 83.3 / 83.5・主判定19行 100 / 87.2 / 89.1 / 82.4 / 81.3・歯止めの余裕 +48.1pt・情報セル 75 ／ 25。

### 第339期まで `CLAUDE.md` の「現状値」にあった索引の段落（第340期に逐語で移した）

**最後に動かした期: 第339期**（**軽い期・版だけ**。ミサの羽が毎ターン増える: FG-a（手番の頭に +3・標の有無を問わない）／ FG-b（敵に標持ちがいないときだけ +3）——両版とも乱射しても減らない（`TomeFGa` ／ `TomeFGb`・規定は動かしていない・`compare` の規定の列 0 セル）。Phase 0: 書き手のいない台（ゴルム・ドルガ・ドハ・ミサ・バン）ではいまの乱射は毎ターン1発だけで弱い・守り型で標の無い一振りは第2波（粛）の 83% だけ。版: 書き手なしでは FG-a ＝ FG-b で T3 に乱射 10〜13 発（4〜8 発が味方へ）・第5波 98 → 84%。書き手のいる台では第2波が +14〜+27（FG-a は精鋭 ／ ボス台のボスも縮む・FG-b は第2波だけ）。壊れの兆し無し。試遊の台「版・FG-a 守り型 ／ FG-b 守り型 ／ FG-a 書き手なし」。器具 `grow339`・報告は `design/PHASE339_MISA_FEATHER_GROW.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第338期までの段落は第339期に移した）。

**最後に `compare` が動いた期: 第338期**（規定化で2行2セル: `標経済 (ヒサ×ザン×ミサ)` 第2波 61.0 → 81.5・`仇討ち×砕け (ヒビ×ザン)` 第5波 99.5 → 100.0——第337期の MI-b の列と同じ）。**過去の器具の固定**: 第337期までのヒサは `HisaH337`（`Common.PinH337` ／ `Pin337` ／ `CompareBuildsH337` ／ `PlaytestH337`・`mark337` の「規定」。古い口の終端 `PinD335` の最後に `PinH337`・ヒサをもっと古い規定へ替える口（`Pin299`〜`Pin304` ／ `PinS317` ／ `PinSS318` ／ `PinSH321` ／ `guard294` ほか）は `IsHisaNow` で受ける）。第335期までのドハは `DohaH335`（`Common.PinD335` ／ `Pin335` ／ `CompareBuildsH335` ／ `PlaytestH335`・`doha335` の「規定」。古い口の終端 `PinZ334` の最後に `PinD335`・`PinDS316` ／ `markheal295` は `IsDohaNow` で受ける）。第334期までのザンは `ZanH334`（`Common.PinZ334` ／ `Pin334` ／ `CompareBuildsH334` ／ `PlaytestH334`・`zan334` の「規定」。古い口の終端 `PinM333` の最後に `PinZ334` を通す・ザンをもっと古い規定へ替える口（`Pin299` ／ `Pin300` ／ `Pin301` ほか）は `IsZanNow` で `ZanH334` も受ける）。第333期までのミサは `TomeH333`（`Common.PinM333` ／ `Pin333` ／ `CompareBuildsH333` ／ `PlaytestH333`。第325〜333期の口 `PinS332` ／ `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のミサを `TomeH333` へ・ミサを `TomeMb` へ替える口（`Pin299` ほか）は `IsMisaNow` で `TomeH333` も受ける）。第332期までのソムは `SomH332`（`Common.PinS332` ／ `Pin332` ／ `CompareBuildsH332` ／ `PlaytestH332`・`veil332` の「規定」。第325〜332期の口 `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のソムを `SomH332` へ・`PinS319` ／ `PinSS318` ／ `PinS317` ／ `IsSomNow` は `SomH332` も受ける）。第331期までのトウ ／ カタは `TouH331` ／ `KataH331`（`Common.PinTK331` ／ `Pin331`・`settle330` ／ `stun331` の「規定」・第325〜331期の規定のカタを使う器具は `KataH331`）。第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328`）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326`・`Pin325` も）。`PinTKK324` は規定のトウ ／ `TouH326`〜`TouH331` を `TouH324` へ、規定のカタ ／ `KataH331` を `KataH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替える。第325期までのシガは `ShigaH325`。それより前の固定は `design/HISTORY_PHASES.md`。

**第339期は軽い期で、規定は動かしていない**（指示書は design/PHASE339_MISA_FEATHER_GROW_SPEC.md・報告は design/PHASE339_MISA_FEATHER_GROW.md）。ミサの羽が毎ターン増える版（`TomeFGa` ／ `TomeFGb`・`FeatherLoss` を外して札1枚）を足した。`compare` は規定の列 0 セル・FG-a 2行2セル（`標経済` 第2波 +10.0・`見境` 第5波 +1.0）・FG-b 1行1セル。`spread` §4 は第338期のまま（全64行 100 / 91.6 / 89.4 / 83.3 / 83.5・主判定19行 第五波 81.3・情報セル 75 ／ 25）。

### 第338期まで `CLAUDE.md` の「現状値」にあった索引の段落（第339期に逐語で移した）

**最後に動かした期: 第338期**（**軽い期・規定化だけ**。**ヒサ ＝ MI-b（標の付いた敵が倒れると、層の半分（切り上げ）が隣の生きている敵それぞれへ散る・`MarkInheritSpread`）を規定にした**（ポンの判断 I1・旧の規定は `HisaH337`）。代表台は第337期の MI-b の列と全部一致（`標経済` 近衛 4.6 → 3.0T・第2波 57 → 72%・ボスはどの台も動かない）・守り型の標を追えない羽は精鋭 ／ 第5波で 0 に。試遊の台は「試遊・感電 ポンの台」だけに戻した。器具 `settle338`・報告は `design/PHASE338_MARK_INHERIT_SETTLE.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第337期までの2段落は第338期に移した）。

**第338期は軽い期で、規定化だけ: ヒサ ＝ 第337期の MI-b（標の引き継ぎ・周りへ散る）を規定にした**（ポンの判断 I1・指示書は design/PHASE338_MARK_INHERIT_SETTLE_SPEC.md・報告は design/PHASE338_MARK_INHERIT_SETTLE.md）。規定のヒサ ＝ 第322〜337期の規定（`HisaH337`・明示の定義に）＋ `MarkInheritSpread`。`compare` の規定の列は2行2セル（`標経済` 第2波 61.0 → 81.5・`仇討ち×砕け` 第5波 99.5 → 100.0）——第337期の MI-b の列と一致。`spread` §4: 全64行 100 / 91.6 / 89.4 / 83.3 / 83.5・主判定19行 100 / 87.2 / 89.1 / 82.4 / 81.3・歯止めの余裕 +48.1pt・情報セル 75 ／ 25。

### 第337期まで `CLAUDE.md` の「現状値」にあった索引の段落（第338期に逐語で移した）

**最後に動かした期: 第337期**（**軽い期・版だけ**。標の引き継ぎ: 標の付いた敵が倒れると、層が周りの敵へ散る MI-b ／ ＋ 散った分だけミサの羽が増える MI-b＋羽 ／ 隣の1体へ全部 MI-a（ヒサ ／ ミサの版 `HisaMIb` ／ `HisaMIa` ／ `MisaMIf`・規定は動かしていない・`compare` の規定の列 0 セル）。Phase 0: 守り型で標の付いた敵が倒れると層はそのまま消えていた（精鋭で 1戦 5〜9 回・層 3.5〜5.2）。MI-b で精鋭の標を追えない羽が 0 に、大隊で 1戦 104 層が散って連鎖 6〜7 段・＋羽で羽が 54 → 105 発。壊れの兆し無し・ボスは動かない。版の `compare` は各 2行2セル（`標経済` 第2波 +17〜+20.5）。試遊の台「版・MI-b ／ MI-b＋羽 ／ MI-a 守り型」。器具 `mark337`・報告は `design/PHASE337_MARK_INHERIT.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第336期までの段落は第337期に移した）。

**最後に `compare` が動いた期: 第336期**（規定化で2行5セル: `反撃改 (ドハ×カド)` 第2波 −1.0 ／ 第5波 −4.0・`反撃改2 (ガン×カド)` 第2波 +17.0 ／ 第4波 +3.5 ／ 第5波 −6.0——第335期の DM-a の列とセルは同じで、値は再入の止めの分だけ違う）。**過去の器具の固定**: 第335期までのドハは `DohaH335`（`Common.PinD335` ／ `Pin335` ／ `CompareBuildsH335` ／ `PlaytestH335`・`doha335` の「規定」。古い口の終端 `PinZ334` の最後に `PinD335`・`PinDS316` ／ `markheal295` は `IsDohaNow` で受ける）。第334期までのザンは `ZanH334`（`Common.PinZ334` ／ `Pin334` ／ `CompareBuildsH334` ／ `PlaytestH334`・`zan334` の「規定」。古い口の終端 `PinM333` の最後に `PinZ334` を通す・ザンをもっと古い規定へ替える口（`Pin299` ／ `Pin300` ／ `Pin301` ほか）は `IsZanNow` で `ZanH334` も受ける）。第333期までのミサは `TomeH333`（`Common.PinM333` ／ `Pin333` ／ `CompareBuildsH333` ／ `PlaytestH333`。第325〜333期の口 `PinS332` ／ `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のミサを `TomeH333` へ・ミサを `TomeMb` へ替える口（`Pin299` ほか）は `IsMisaNow` で `TomeH333` も受ける）。第332期までのソムは `SomH332`（`Common.PinS332` ／ `Pin332` ／ `CompareBuildsH332` ／ `PlaytestH332`・`veil332` の「規定」。第325〜332期の口 `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のソムを `SomH332` へ・`PinS319` ／ `PinSS318` ／ `PinS317` ／ `IsSomNow` は `SomH332` も受ける）。第331期までのトウ ／ カタは `TouH331` ／ `KataH331`（`Common.PinTK331` ／ `Pin331`・`settle330` ／ `stun331` の「規定」・第325〜331期の規定のカタを使う器具は `KataH331`）。第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328`）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326`・`Pin325` も）。`PinTKK324` は規定のトウ ／ `TouH326`〜`TouH331` を `TouH324` へ、規定のカタ ／ `KataH331` を `KataH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替える。第325期までのシガは `ShigaH325`。それより前の固定は `design/HISTORY_PHASES.md`。

**第337期は軽い期で、規定は動かしていない**（指示書は design/PHASE337_MARK_INHERIT_SPEC.md・報告は design/PHASE337_MARK_INHERIT.md）。標の引き継ぎの版（ヒサ `HisaMIb` ／ `HisaMIa`・ミサ `MisaMIf`）だけを足した。`compare` の規定の列は 0 セル（`docs/balance.md` は第336期のまま）——全64行 100 / 91.3 / 89.4 / 83.3 / 83.5・主判定19行の第五波 81.3・歯止めの余裕 +48.1pt・情報セル 76 ／ 26 のまま。版の `compare` は3版とも2行2セル（`標経済` 第2波 +20.5 ／ +20.5 ／ +17.0・`仇討ち×砕け` 第5波 +0.5）。

### 第336期まで `CLAUDE.md` の「現状値」にあった索引の段落（第337期に逐語で移した）

**最後に動かした期: 第336期**（**軽い期・規定化だけ**。**ドハ ＝ DM-a（自分が直に受ける一撃は、自分を除く生きている味方に等分・欠片は中継）を規定にした**（ポンの判断 D1・旧の規定は `DohaH335`）。あわせて**等分の再入の止め**を足した——欠片がカドに当たり、棘の巻き込みがドハに戻ってまた等分…の連鎖が `ablate` でスタック溢れになったので、欠片の連鎖の中でドハに戻ってきた一撃は等分せずに受ける。守り型は第335期の DM-a の列と同じ（壁のゴルムが先に9割飲む・第2波 4.5 → 4.4T）。壁のない `反撃改` の2行で欠片が散り、精鋭で 2〜3 体が倒れる。試遊の台は「試遊・感電 ポンの台」だけに戻した。器具 `settle336`・報告は `design/PHASE336_DOHA_SPLIT_SETTLE.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第335期までの2段落は第336期に移した）。

**第336期は軽い期で、規定化だけ: ドハ ＝ 第335期の DM-a（等分）を規定にし、等分の再入の止めを足した**（ポンの判断 D1・指示書は design/PHASE336_DOHA_SPLIT_SETTLE_SPEC.md・報告は design/PHASE336_DOHA_SPLIT_SETTLE.md）。規定のドハ ＝ 第317〜335期の規定（`DohaH335`・明示の定義に）＋ `DohaSplit`。`compare` の規定の列は2行5セル（`反撃改` 第2波 100.0 → 99.0 ／ 第5波 100.0 → 96.0・`反撃改2` 第2波 9.5 → 26.5 ／ 第4波 96.5 → 100.0 ／ 第5波 95.0 → 89.0）——第335期の DM-a の列（止めの前）とセルは同じで値が違う。`spread` §4: 全64行 100 / 91.3 / 89.4 / 83.3 / 83.5・主判定19行 100 / 87.2 / 89.1 / 82.4 / 81.3・歯止めの余裕 +48.1pt・情報セル 76 ／ 26。

### 第335期まで `CLAUDE.md` の「現状値」にあった索引の段落（第336期に逐語で移した）

**最後に動かした期: 第335期**（**軽い期**。**段0: ザン ＝ ZC-a（ドハ ／ ゴルムの肩代わりの中継では仇討ちしない・`VendettaDirectOnly`）を規定にした**（ポンの判断 Z1・旧の規定は `ZanH334`）——`compare` 1行1セル（第334期の ZC-a の列と同じ）・守り型のボスの倒しT 3 → 4T。本体: ドハのマイナス DM-a（直の一撃を味方に等分）／ DM-c（倒れると肩代わりの累計の5割が溢れる）／ DM-c ＋ ゴルムが飲む ／ GL（ゴルムの力は殴る味方へ）の版（`DohaDMa` ／ `DohaDMc` ／ `GolmDrink` ／ `GolmGL`・規定は動かしていない）。Phase 0: 守り型のドハは通常の波でほぼ倒れず（強くした条件で 8〜9 割）・ドハへの一撃はほぼ全部ゴルムが飲む・ゴルムの力の 8〜9 割はドハ（殴らない）へ。DM-a ／ DM-c ／ 飲む は守り型の通常の波で差 0（強くした条件ではゴルムが先に倒れて飲めない）。GL はボス 4 → 3T・強くした近衛 ／ 大隊 +24 ／ +10 だが第2波 −18・`compare` で `逆しま改` −59・(G2) 壊れ 1行。試遊の台「版・DM-a ／ DM-c ／ DM-c＋ゴルム ／ GL 守り型」。器具 `doha335`・報告は `design/PHASE335_DOHA_MINUS_GOLM.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第334期までの2段落は第335期に移した）。

**最後に `compare` が動いた期: 第335期**（段0 の規定化で1行1セル: `仇討ち×砕け (ヒビ×ザン)` 第5波 100.0 → 99.5・第334期の ZC-a の列と同じ）。**過去の器具の固定**: 第334期までのザンは `ZanH334`（`Common.PinZ334` ／ `Pin334` ／ `CompareBuildsH334` ／ `PlaytestH334`・`zan334` の「規定」。古い口の終端 `PinM333` の最後に `PinZ334` を通す・ザンをもっと古い規定へ替える口（`Pin299` ／ `Pin300` ／ `Pin301` ほか）は `IsZanNow` で `ZanH334` も受ける）。第333期までのミサは `TomeH333`（`Common.PinM333` ／ `Pin333` ／ `CompareBuildsH333` ／ `PlaytestH333`。第325〜333期の口 `PinS332` ／ `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のミサを `TomeH333` へ・ミサを `TomeMb` へ替える口（`Pin299` ほか）は `IsMisaNow` で `TomeH333` も受ける）。第332期までのソムは `SomH332`（`Common.PinS332` ／ `Pin332` ／ `CompareBuildsH332` ／ `PlaytestH332`・`veil332` の「規定」。第325〜332期の口 `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のソムを `SomH332` へ・`PinS319` ／ `PinSS318` ／ `PinS317` ／ `IsSomNow` は `SomH332` も受ける）。第331期までのトウ ／ カタは `TouH331` ／ `KataH331`（`Common.PinTK331` ／ `Pin331`・`settle330` ／ `stun331` の「規定」・第325〜331期の規定のカタを使う器具は `KataH331`）。第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328`）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326`・`Pin325` も）。`PinTKK324` は規定のトウ ／ `TouH326`〜`TouH331` を `TouH324` へ、規定のカタ ／ `KataH331` を `KataH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替える。第325期までのシガは `ShigaH325`。それより前の固定は `design/HISTORY_PHASES.md`。

**第335期は軽い期で、段0 でザン ＝ 第334期の ZC-a（ドハ ／ ゴルムの肩代わりの中継では仇討ちしない）を規定にした**（ポンの判断 Z1・指示書は design/PHASE335_DOHA_MINUS_GOLM_SPEC.md・報告は design/PHASE335_DOHA_MINUS_GOLM.md）。規定のザン ＝ 第301〜334期の規定（`ZanH334`・明示の定義に）＋ `VendettaDirectOnly`（札と文面は第334期の `ZanZCa` と同じ）。`compare` の規定の列は1行1セル（`仇討ち×砕け (ヒビ×ザン)` 第5波 100.0 → 99.5・第334期の ZC-a の列と一致）——全64行・主判定19行の平均は小数1桁で動かない（全64行の第2〜5波平均 86.8・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt）。本体のドハ ／ ゴルムの版の `compare` は DM-a 2行5セル ／ DM-c ／ DM-c＋ゴルム 2行4セル ／ GL 15行42セル（`逆しま改` −59.1・`追撃×据え` +41.1・(G2) 壊れ1行）。

### 第334期まで `CLAUDE.md` の「現状値」にあった索引の段落（第335期に逐語で移した）

**最後に動かした期: 第334期**（**軽い期**。**段0: ミサの「抉る」（爪痕・`RuptureScar`）を規定から外し、レリック「抉りの鏃」にした**（旧の規定は `TomeH333`・札は爪痕そのもので働くのは炸裂の保持者だけ・`RelicCatalog.Added334`）——`compare` 0 セル・ボスの倒しT は守り型 3.0T のまま・ボス台 ／ 循環 ／ 三人組 3 → 4T。本体: ザンの割り込みの回数の版 ZC-a 中継では出ない ／ ZC-b 1ターン3回まで ／ ZC-c 返り血で倒れる ／ ZC-d 濡れ衣は1ターン1回（`ZanZCa`〜`ZanZCd`・規定は動かしていない）。Phase 0: 守り型のザンの与ダメの 7〜9 割が割り込みで、その 7〜8 割がドハの分かちの中継・濡れ衣は開戦の1回だけ。ZC-a ／ ZC-b でザンの割合 46〜62% → 10〜23%（ミサが主砲）・倒しT +1T・強くした守り型は −24〜−62pt、ZC-c ／ ZC-d は守り型で差 0。試遊の台「版・ZC-a〜d 守り型」。器具 `zan334`・報告は `design/PHASE334_MARK_ZAN.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第333期までの2段落は第334期に移した）。

**最後に `compare` が動いた期: 第333期**（段0 の規定化で1行1セル: `感電 (シガ×カタ×ソム)` 第5波 98.5 → 99.0・第332期の LV-c の列と同じ。第334期の段0 は 0 セル）。**過去の器具の固定**: 第333期までのミサは `TomeH333`（`Common.PinM333` ／ `Pin333` ／ `CompareBuildsH333` ／ `PlaytestH333`。第325〜333期の口 `PinS332` ／ `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のミサを `TomeH333` へ・ミサを `TomeMb` へ替える口（`Pin299` ほか）は `IsMisaNow` で `TomeH333` も受ける）。第332期までのソムは `SomH332`（`Common.PinS332` ／ `Pin332` ／ `CompareBuildsH332` ／ `PlaytestH332`・`veil332` の「規定」。第325〜332期の口 `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のソムを `SomH332` へ・`PinS319` ／ `PinSS318` ／ `PinS317` ／ `IsSomNow` は `SomH332` も受ける）。第331期までのトウ ／ カタは `TouH331` ／ `KataH331`（`Common.PinTK331` ／ `Pin331`・`settle330` ／ `stun331` の「規定」・第325〜331期の規定のカタを使う器具は `KataH331`）。第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328`）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326`・`Pin325` も）。`PinTKK324` は規定のトウ ／ `TouH326`〜`TouH331` を `TouH324` へ、規定のカタ ／ `KataH331` を `KataH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替える。第325期までのシガは `ShigaH325`。それより前の固定は `design/HISTORY_PHASES.md`。

**第334期は軽い期で、段0 でミサの「抉る」（爪痕・`RuptureScar`）を規定から外し、レリック「抉りの鏃」（`RelicCatalog.Added334`・札は爪痕そのもの）にした**（ポンの見立て・指示書は design/PHASE334_MARK_ZAN_SPEC.md・報告は design/PHASE334_MARK_ZAN.md）。規定のミサ ＝ 第299〜333期の規定（`TomeH333`・明示の定義に）から `RuptureScar` を外した札・文面から「抉った傷は塞がらない」を外した。`compare` の規定の列は 0 セル（`docs/balance.md` 差分 0）——全64行 100 / 91.1 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 74 ／ 26 のまま。本体のザンの版（ZC-a ／ ZC-b ／ ZC-c ／ ZC-d）の `compare` は各 1行1セル（ZC-a `仇討ち×砕け` 第5波 −0.5・ZC-b ／ ZC-d `標経済` 第2波 −0.5・ZC-c `標経済` 第2波 −4.0）。

### 第333期まで `CLAUDE.md` の「現状値」にあった索引の段落（第334期に逐語で移した）

**最後に動かした期: 第333期**（**軽い期・規定化だけ**。**ソム ＝ 光の衣に上限（LV-c・最大HPの4割まで・第308期の札 `SparkVeilCap`）を規定にした**（ポンの判断 V1・旧の規定は `SomH332`・LV-d は版のまま残置）。衣の溢れは 1戦 900〜2,200 → 100 前後。ボスはポンの台 100%・5.0T のまま、衣に頼っていた台が落ちる（`感電` 100 → 3%・`粉 隣あり` 92 → 34%・`光の盾 重 鞭` 100 → 81%・`光の盾` 100 → 83%）・瓦礫（ソム ＋ ツギ）は板の割合 2 → 65%（ボス）。`compare` 1行1セル（`感電` 第5波 98.5 → 99.0）。試遊の台は「試遊・感電 ポンの台」だけに戻した。器具 `settle333`・報告は `design/PHASE333_SOM_VEIL_CAP_SETTLE.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第332期までの2段落は第333期に移した）。

**最後に `compare` が動いた期: 第333期**（段0 の規定化で1行1セル: `感電 (シガ×カタ×ソム)` 第5波 98.5 → 99.0・第332期の LV-c の列と同じ）。**過去の器具の固定**: 第332期までのソムは `SomH332`（`Common.PinS332` ／ `Pin332` ／ `CompareBuildsH332` ／ `PlaytestH332`・`veil332` の「規定」。第325〜332期の口 `PinTK331` ／ `PinT328` ／ `PinTK327` ／ `PinT326` と古い口の終端 `PinTKK324` も規定のソムを `SomH332` へ・`PinS319` ／ `PinSS318` ／ `PinS317` ／ `IsSomNow` は `SomH332` も受ける）。第331期までのトウ ／ カタは `TouH331` ／ `KataH331`（`Common.PinTK331` ／ `Pin331`・`settle330` ／ `stun331` の「規定」・第325〜331期の規定のカタを使う器具は `KataH331`）。第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328`）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326`・`Pin325` も）。`PinTKK324` は規定のトウ ／ `TouH326`〜`TouH331` を `TouH324` へ、規定のカタ ／ `KataH331` を `KataH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替える。第325期までのシガは `ShigaH325`。それより前の固定は `design/HISTORY_PHASES.md`。

**第333期は軽い期で、規定化だけ: ソム ＝ 第332期の LV-c（光の衣に上限・最大HPの4割まで）を規定にした**（ポンの判断 V1・指示書は design/PHASE333_SOM_VEIL_CAP_SETTLE_SPEC.md・報告は design/PHASE333_SOM_VEIL_CAP_SETTLE.md）。規定のソム ＝ 第320〜332期の規定（`SomH332`・明示の定義に）＋ `SparkVeilCap`（札と文面は第332期の `SomLVc332` と同じ）。`compare` の規定の列は1行1セル（`感電 (シガ×カタ×ソム)` 第5波 98.5 → 99.0・第332期の LV-c の列と一致）——`spread` §4 で確かめて変わらない——全64行 100 / 91.1 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 74 ／ 26（1セルの +0.5 は平均を小数1桁で動かさない・`感電` の第5波は 98.5 も 99.0 も情報セル）。

### 第332期まで `CLAUDE.md` の「現状値」にあった索引の段落（第333期に逐語で移した）

**最後に動かした期: 第332期**（**軽い期**（段0 は規則の規定化だが第331期に `compare` 0 セルを確かめ済み・ポンの判断で軽い期のまま）。**段0: トウ ／ カタ ＝ 痺れは1ターン1回（ST-c）を規定にした**（旧の規定は `TouH331` ／ `KataH331`）——ポンの台で敵の手番を痺れで失う割合 近衛 51 → 33% ／ 大隊 49 → 38%・`compare` 0 セル。本体: ソムの光の衣を積もらせない LV-c（上限 4 割・`SomLVc332`）／ LV-d（次の雨で消える・`SomLVd332`）は版だけ——どちらも衣の残りは 1戦 900〜2,200 → 100 前後になるが、衣に頼る台が LV-c はボスで（`感電` −97・`粉 隣あり` −58）、LV-d は精鋭でも（`光の盾` × 大隊 −53）大きく落ちる。試遊の台「版・LV-c ／ LV-d ポンの台」。器具 `veil332`・報告は `design/PHASE332_STUN_ONCE_SOM_VEIL.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第331期までの2段落は第332期に移した）。

**最後に `compare` が動いた期: 第326期**（段0 で1行1セル: `感電 (シガ×カタ×ソム)` 第3波 90.5 → 91.0。第327期の DR-a ／ 第328期の DX ＋ 電池 ／ 第330期の PB-a ＋ b ／ 第332期の ST-c の規定化はどれも 0 セル）。**過去の器具の固定**: 第331期までのトウ ／ カタは `TouH331` ／ `KataH331`（`Common.PinTK331` ／ `Pin331` ／ `CompareBuildsH331` ／ `PlaytestH331`・`settle330` ／ `stun331` の「規定」。第325〜331期の規定のカタを使う器具（`tou325` ／ `dense326` ／ `dust327` ／ `settle328` ／ `fuse329`）は `KataH331` に固定し、`PinT326` ／ `PinTK327` ／ `PinT328` も規定のカタを `KataH331` へ）。第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328` ／ `CompareBuildsH328` ／ `PlaytestH328`・`fuse329` の「規定」・`settle328` の「新」）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327`・`dust327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326`・`dense326`・`Pin325` も・`tou325`）。`PinTKK324` は規定のトウ ／ `TouH326`〜`TouH331` を `TouH324` へ、規定のカタ ／ `KataH331` を `KataH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替えるので、古い口の終端はそのまま。第325期までのシガは `ShigaH325`（`Common.PinS325` ／ `Pin325`）。それより前の固定は `design/HISTORY_PHASES.md`。

**第332期は軽い期で、段0 でトウ ／ カタ ＝ 第331期の ST-c（痺れは1ターン1回）を規定にした**（ポンの判断 R3・指示書は design/PHASE332_STUN_ONCE_SOM_VEIL_SPEC.md・報告は design/PHASE332_STUN_ONCE_SOM_VEIL.md）。規定のトウ ／ カタ ＝ 第330〜331期の規定（`TouH331` ／ `KataH331`・明示の定義に）＋ `ShockStunOnce`（札と文面は第331期の `TouSTc` ／ `KataSTc` と同じ）。`compare` の規定の列は 0 セル（`docs/balance.md` 差分 0・第331期の ST-c の列と一致）——全64行 100 / 91.1 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 74 ／ 26 のまま。本体のソムの光の衣の版（LV-c ／ LV-d）の `compare` は LV-c 1行1セル（`感電` 第5波 +0.5）・LV-d 0 セル。

### 第331期まで `CLAUDE.md` の「現状値」にあった索引の段落（第332期に逐語で移した）

**最後に動かした期: 第331期**（**軽い期・版だけ**。感電の痺れで敵が止まりすぎる: ST-a ハメ防止（第217期の `LiveWireGuard`）／ ST-b 痺れ慣れ（ハメ防止の間は萎縮）／ ST-c 痺れの判定は1ターン1回（トウ ／ カタの版 `TouSTa`〜`KataSTc`）。規定は動かしていない（`compare` 規定の列 0 セル・版は ST-a ／ ST-b で1行3セル）。Phase 0: ポンの台 × 近衛 ／ 大隊で敵の手番の 51% ／ 49% を感電の痺れで失い、ソムの破片は得た量の 2〜3% しか使われない。ST-c で 33% ／ 38%・ST-a ／ ST-b は 44〜46%・勝率はどの版も ±1pt・破片の使った割合はほぼ変わらない。試遊の台「版・ST-a ／ ST-b ／ ST-c ポンの台」を `Presets.Versions` に足した。器具 `stun331`・報告は `design/PHASE331_SHOCK_STUN_GUARD.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第330期までの2段落は第331期に移した）。

**最後に `compare` が動いた期: 第326期**（段0 で1行1セル: `感電 (シガ×カタ×ソム)` 第3波 90.5 → 91.0。第327期の DR-a ／ 第328期の DX ＋ 電池 ／ 第330期の PB-a ＋ b の規定化はどれも 0 セル・第331期は規定を動かしていない）。**過去の器具の固定**: 第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328` ／ `CompareBuildsH328` ／ `PlaytestH328`・`fuse329` の「規定」・`settle328` の「新」）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327` ／ `CompareBuildsH327` ／ `PlaytestH327`・`dust327`・`PinTK327` は `TouH328` も `TouH327` へ）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326` ／ `CompareBuildsH326` ／ `PlaytestH326`・`dense326`。`Pin325` も・`tou325`。`PinT326` は `TouH327` ／ `TouH328` も `TouH326` へ、規定のクグを `KuguH327` へ）。`PinTKK324` は規定のトウ ／ `TouH326` ／ `TouH327` ／ `TouH328` を `TouH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替えるので、古い口の終端はそのまま。第325期までのシガは `ShigaH325`（`Common.PinS325` ／ `Pin325` ／ `CompareBuildsH325` ／ `PlaytestH325`）。それより前の固定は `design/HISTORY_PHASES.md`。

**第331期は軽い期で、規定は動かしていない**（指示書は design/PHASE331_SHOCK_STUN_GUARD_SPEC.md・報告は design/PHASE331_SHOCK_STUN_GUARD.md）。トウ ／ カタの版 ST-a ／ ST-b ／ ST-c だけを足した。`compare` の規定の列は 0 セル（`docs/balance.md` 差分 0）——全64行 100 / 91.1 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 74 ／ 26 のまま。版の `compare` は ST-a ／ ST-b が1行3セル（`感電 (シガ×カタ×ソム)` 第2波 +0.5 ／ 第3波 +0.5 ／ 第5波 +1.5）・ST-c は 0 セル。

### 第330期まで `CLAUDE.md` の「現状値」にあった索引の段落（第331期に逐語で移した）

**最後に動かした期: 第330期**（**重い期・規定化だけ**。**トウ ＝ 粉の導火線（PB-a ＋ b）を規定にした**（ポンの判断 Q2・旧の規定は `TouH328`・PB-c は版のまま残置）。粉の印のある敵は濃さ 0 でも爆ぜ（量 8 ×（1 ＋ n））、爆発を浴びた敵に印が降る。ポンの台 × 大隊の爆発 1戦 1.2 → 63.1 回（1つの連鎖で爆ぜた駒 平均 5.17 ／ 最大 9）・ボス 5.0T のまま・精鋭 ／ 本編 ±0.5pt・近衛の格子（固定枠 トウ ＋ カタ・30,030 台）で 1T 決着の台 0・強すぎの兆しなし。試遊の台は「試遊・感電 ポンの台」だけに戻した（第329期の「版・PB」の4台を外した）。器具 `settle330`・報告は `design/PHASE330_POWDER_FUSE_SETTLE.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第329期までの2段落は第330期に移した）。

**最後に `compare` が動いた期: 第326期**（段0 で1行1セル: `感電 (シガ×カタ×ソム)` 第3波 90.5 → 91.0。第327期の DR-a ／ 第328期の DX ＋ 電池 ／ 第330期の PB-a ＋ b の規定化はどれも 0 セル）。**過去の器具の固定**: 第329期までのトウは `TouH328`（`Common.PinT328` ／ `Pin328` ／ `CompareBuildsH328` ／ `PlaytestH328`・`fuse329` の「規定」・`settle328` の「新」）。第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327` ／ `CompareBuildsH327` ／ `PlaytestH327`・`dust327`・`PinTK327` は `TouH328` も `TouH327` へ）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326` ／ `CompareBuildsH326` ／ `PlaytestH326`・`dense326`。`Pin325` も・`tou325`。`PinT326` は `TouH327` ／ `TouH328` も `TouH326` へ、規定のクグを `KuguH327` へ）。`PinTKK324` は規定のトウ ／ `TouH326` ／ `TouH327` ／ `TouH328` を `TouH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替えるので、古い口の終端はそのまま。第325期までのシガは `ShigaH325`（`Common.PinS325` ／ `Pin325` ／ `CompareBuildsH325` ／ `PlaytestH325`）。それより前の固定は `design/HISTORY_PHASES.md`。

**第330期は重い期で、規定化だけ: トウ ＝ 第329期の PB-a ＋ b（粉の導火線）を規定にした**（ポンの判断 Q2・指示書は design/PHASE330_POWDER_FUSE_SETTLE_SPEC.md・報告は design/PHASE330_POWDER_FUSE_SETTLE.md）。規定のトウ ＝ 第328〜329期の規定（`TouH328`・明示の定義に）＋ `PowderBurstMarked` ＋ `PowderBurstFall`（札は第329期の `TouPBab` と同じ）。`compare` の規定の列は 0 セル（`docs/balance.md` 差分 0・第329期の PB-a＋b の列と一致）——全64行 100 / 91.1 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 74 ／ 26 のまま。

### 第329期まで `CLAUDE.md` の「現状値」にあった索引の段落（第330期に逐語で移した）

**最後に動かした期: 第329期**（**軽い期・版だけ**。精鋭でも爆竹に: **粉の付いた駒は爆ぜる**（PB-a ／ PB-a＋b ／ PB-c ／ PB-全部・トウの版 `TouPBa` ／ `TouPBab` ／ `TouPBc` ／ `TouPBabc`）。規定は動かしていない（`compare` は規定の列も版も 0 セル）。ポンの台 × 大隊の爆発 1.3 → 38.8 ／ 63.0 ／ 0.3 ／ 62.5 回・ボスは全版 5.0T・強すぎの兆しなし。試遊の台「版・PB-… ポンの台」4台を `Presets.Versions` に足した（「試遊・感電 ポンの台」は残す）。器具 `fuse329`・報告は `design/PHASE329_POWDER_FUSE.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第328期までの2段落は第329期に移した）。

**最後に `compare` が動いた期: 第326期**（段0 で1行1セル: `感電 (シガ×カタ×ソム)` 第3波 90.5 → 91.0。第327期の DR-a ／ 第328期の DX ＋ 電池の規定化はどちらも 0 セル・第329期は規定を動かしていない）。**過去の器具の固定**: 第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327` ／ `CompareBuildsH327` ／ `PlaytestH327`・`dust327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326` ／ `CompareBuildsH326` ／ `PlaytestH326`・`dense326`。`Pin325` も・`tou325`。`PinT326` は `TouH327` も `TouH326` へ、規定のクグを `KuguH327` へ）。`PinTKK324` は規定のトウ ／ `TouH326` ／ `TouH327` を `TouH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替えるので、古い口の終端はそのまま。第325期までのシガは `ShigaH325`（`Common.PinS325` ／ `Pin325` ／ `CompareBuildsH325` ／ `PlaytestH325`）。それより前の固定は `design/HISTORY_PHASES.md`。

**第329期は軽い期で、規定は動かしていない**（指示書は design/PHASE329_POWDER_FUSE_SPEC.md・報告は design/PHASE329_POWDER_FUSE.md）。トウの版 PB-a ／ PB-a＋b ／ PB-c ／ PB-全部だけを足した。`compare` の規定の列は 0 セル（`docs/balance.md` 差分 0）——全64行 100 / 91.1 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 74 ／ 26 のまま。版の `compare` も4つとも 0 セル。

### 第328期まで `CLAUDE.md` の「現状値」にあった索引の段落（第329期に逐語で移した）

**最後に動かした期: 第328期**（**重い期・規定化だけ**。**トウ ＝ 粉塵爆発（DX）・クグ ＝ 電池を規定にした**（ポンの判断 X2・旧の規定は `TouH327` ／ `KuguH327`・隣帯電 `SomBc` は版のまま残置）。ポンの台 × ボス 8.3T → 5.0T・精鋭 ／ 本編 ±0.5pt・強すぎの兆しなし。試遊の台「試遊・感電 ポンの台」は `Presets.Versions` に置いた（第327期の「版・」の4台は外した）。器具 `settle328`・報告は `design/PHASE328_DUST_BATTERY_SETTLE.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第327期までの2段落は第328期に移した）。

**最後に `compare` が動いた期: 第326期**（段0 で1行1セル: `感電 (シガ×カタ×ソム)` 第3波 90.5 → 91.0。第327期の DR-a ／ 第328期の DX ＋ 電池の規定化はどちらも 0 セル）。**過去の器具の固定**: 第327期までのトウ ／ クグは `TouH327` ／ `KuguH327`（`Common.PinTK327` ／ `Pin327` ／ `CompareBuildsH327` ／ `PlaytestH327`・`dust327`）。第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326` ／ `CompareBuildsH326` ／ `PlaytestH326`・`dense326`。`Pin325` も・`tou325`。`PinT326` は `TouH327` も `TouH326` へ、規定のクグを `KuguH327` へ）。`PinTKK324` は規定のトウ ／ `TouH326` ／ `TouH327` を `TouH324` へ、規定のクグ ／ `KuguH327` を `KuguH324` へ替えるので、古い口の終端はそのまま。第325期までのシガは `ShigaH325`（`Common.PinS325` ／ `Pin325` ／ `CompareBuildsH325` ／ `PlaytestH325`）。それより前の固定は `design/HISTORY_PHASES.md`。

**第328期は重い期で、規定化だけ: トウ ＝ 第327期の DX（粉塵爆発）・クグ ＝ 電池を規定にした**（ポンの判断 X2・指示書は design/PHASE328_DUST_BATTERY_SETTLE_SPEC.md・報告は design/PHASE328_DUST_BATTERY_SETTLE.md）。規定のトウ ＝ 第327期の規定（`TouH327`）＋ `DustBurst`、規定のクグ ＝ 第325〜327期の規定（`KuguH327`）＋ `SilkBattery`。`compare` の規定の列は 0 セル（`docs/balance.md` 差分 0・第327期の X2 の列と一致）——全64行 100 / 91.1 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 74 ／ 26 のまま。

### 第327期まで `CLAUDE.md` の「現状値」にあった索引の段落（第328期に逐語で移した）

**最後に動かした期: 第327期**（**軽い期**。段0: **トウ ＝ 第326期の DR-a を規定に**（受け手の濃さで放電が重くなる・旧の規定は `TouH326`）・作法の切り替え（期の種類は `design/MEASURE_LIGHT.md`・過去の器具の照合の保存と使い回し `tools/digest_cache.ps1`・版の台 `Presets.Versions`）。本体の粉塵爆発（DX ／ DX ＋ 電池 ／ DX ＋ 隣帯電 ／ DX ＋ 全部・`TouDX` ／ `KuguBat` ／ `SomBc`）は版だけ（ポンの台 × ボス 8.3T → 6.9T ／ 5.0T ／ 6.8T ／ 5.0T）。器具 `dust327`・報告は `design/PHASE327_DUST_BURST.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第326期までの2段落は第327期に移した）。

**最後に `compare` が動いた期: 第326期**（段0 で1行1セル: `感電 (シガ×カタ×ソム)` 第3波 90.5 → 91.0。第327期の段0（DR-a の規定化）は 0 セル）。**過去の器具の固定**: 第326期までのトウは `TouH326`（`Common.PinT326` ／ `Pin326` ／ `CompareBuildsH326` ／ `PlaytestH326`・`dense326`。`Pin325` もトウを `TouH326` へ・`tou325`。`PinTKK324` は規定のトウも `TouH326` も `TouH324` へ替えるので、古い口の終端はそのまま）。第325期までのシガは `ShigaH325`（`Common.PinS325` ／ `Pin325` ／ `CompareBuildsH325` ／ `PlaytestH325`。`Pin324` ／ `CompareBuildsH324` ／ `PlaytestH324` もシガを `ShigaH325` へ）。第324期までのトウ ／ カタ ／ クグは `TouH324` ／ `KataH324` ／ `KuguH324`（`Common.PinTKK324` ／ `Pin324`・古い口の最後も `PinTKK324`）。それより前の固定は `design/HISTORY_PHASES.md`。

**第327期は軽い期で、段0 でトウ ＝ 第326期の DR-a を規定にした**（指示書は design/PHASE327_DUST_BURST_SPEC.md・報告は design/PHASE327_DUST_BURST.md）。規定のトウ ＝ 第325〜326期の規定（`TouH326`・明示の定義に）＋ `DenseConduct`（札と文面は第326期の `TouDRa` と同じ）。`compare` の規定の列は 0 セル（`docs/balance.md` 差分 0・第326期の DR-a の列と一致）——全64行 100 / 91.1 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 74 ／ 26 のまま。本体の粉塵爆発の版の `compare` は DX ／ DX ＋ 電池 0 セル、DX ＋ 隣帯電 ／ DX ＋ 全部 1行3セル（`感電 (シガ×カタ×ソム)` 第2波 +9.5 ／ 第3波 +9.0 ／ 第5波 +1.5・全波 100 に張り付く）。

### 第326期まで `CLAUDE.md` の「現状値」にあった索引の段落（第327期に逐語で移した）

**最後に動かした期: 第326期**（**段0: シガの怖気の判定のずれを直した**（規定のシガ ＝ `ShigaH325` ＋ 札 `ScourgeFearDoubled`: 鞭の主目標に当たる前の2倍が入ったら怖気づかない・ずれの正体は感電も2倍（`ScourgeShock`）で、怖気の判定が感電を数えていなかったこと）。本体の「濃い駒は放電をよく通す」（DR-a ／ DR-b ／ DR-b ＋ SA+・トウの版 `TouDRa` ／ `TouDRb`）は版だけ（規定は動かしていない・ポンの台 × ボス 11.4T → 8.3T ／ 7.2T）。器具 `dense326`・報告は `design/PHASE326_DENSE_CONDUCT.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第325期までの2段落は第326期に移した）。

**最後に `compare` が動いた期: 第326期**（段0 で1行1セル: `感電 (シガ×カタ×ソム)` 第3波 90.5 → 91.0）。**過去の器具の固定**: 第325期までのシガは `ShigaH325`（`Common.PinS325` ／ `Pin325` ／ `CompareBuildsH325` ／ `PlaytestH325`・`tou325`。`Pin324` ／ `CompareBuildsH324` ／ `PlaytestH324` もシガを `ShigaH325` へ・`tou323` ／ `tou324` ／ `shiga322`）。古い固定の口（`PinS317` ／ `PinSS318` ／ `PinSH321` ／ `PinDS316`）は `UnitCatalog.Shiga` を先にもっと古い規定へ替えるので終端に足していない。第324期までのトウ ／ カタ ／ クグは `TouH324` ／ `KataH324` ／ `KuguH324`（`Common.PinTKK324` ／ `Pin324`・古い口の最後も `PinTKK324`）。それより前の固定は `design/HISTORY_PHASES.md`。

**第326期は段0 でシガの怖気の判定のずれを直した**（指示書は design/PHASE326_DENSE_CONDUCT_SPEC.md・報告は design/PHASE326_DENSE_CONDUCT.md）。規定のシガ ＝ 第322〜325期の規定（`ShigaH325`・明示の定義に）＋ `ScourgeFearDoubled`（鞭の主目標に当たる前の2倍が入ったら怖気づかない）。`compare` の規定の列は1行1セル（`感電 (シガ×カタ×ソム)` 第3波 90.5 → 91.0）——全64行 100 / 91.1 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 74 ／ 26 のまま。本体の DR-a ／ DR-b（トウの版）の `compare` は 0 セル、DR-b ＋ SA+ は1行2セル（`感電` 第3波 +2.0 ／ 第5波 +0.5・上がる向き）。

### 第325期まで `CLAUDE.md` の「現状値」にあった索引の段落（第326期に逐語で移した）

**最後に動かした期: 第325期**（**トウ ／ カタ ／ クグ ＝ E3 を規定化**（トウ ＝ 第324期の `TouTDbBTPe` の札・文面は叩き台の末尾に痺れ ／ 萎縮の句を戻した・カタ ／ クグ ＝ `KataTDR` ／ `KuguTDR` の札）。旧は `TouH324` ／ `KataH324` ／ `KuguH324`。ソムの喚ぶ駒の画面の名前を「背いた召喚獣」に（`Id` ・札 ・出来事の名前は据え置き）。試遊の台を2つ足した（`試遊・感電 粉 隣あり` ／ `隣なし`・全17台）。器具 `tou325`・報告は `design/PHASE325_TOU_SETTLE.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した・第324期までの2段落は第325期に移した）。

**最後に `compare` が動いた期: 第325期**（規定化で2行3セル・第324期の重ねた版の列と一致: `責め苦 (トウ×シガ)` 第2波 98.0 → 100.0・第5波 99.0 → 100.0／`毒+耐久 (ベニ×トウ)` 第5波 99.5 → 100.0）。**過去の器具の固定**: 第324期までのトウ ／ カタ ／ クグは `TouH324` ／ `KataH324` ／ `KuguH324`（`Common.PinTKK324` ／ `Pin324` ／ `CompareBuildsH324` ／ `PlaytestH324`・`tou323` ／ `tou324` ／ `shiga322`）。**古い固定の口（`PinS317` ／ `PinSS318` ／ `PinSH321`）の最後も `PinTKK324` を通し、`PinKataTou311` ／ `Pin294` は H324 からも旧へ替える**——古い口の後で `UnitCatalog.Kata` ／ `Kugu` を `FvSwap` する器具は H324 の名前で引く。第321期までのシガ ／ ヒサは `ShigaH321` ／ `HisaH321`（`Common.Pin321` ／ `PinSH321`）。それより前の固定は `design/HISTORY_PHASES.md`。

**第325期はトウ ／ カタ ／ クグ ＝ E3（第324期の重ねた版 TD-b焼 × TP-e・カタ ／ クグは濃さを返す）を規定にした**（ポンの判断・指示書は design/PHASE325_TOU_SETTLE_SPEC.md・報告は design/PHASE325_TOU_SETTLE.md）。旧の規定は `UnitCatalog.TouH324` ／ `KataH324` ／ `KuguH324`（第324期の規定を明示の定義に）で、第323〜324期の版もその上に作り直した。`compare` の規定の列は2行3セル（第324期の重ねた版の列と一致: `責め苦 (トウ×シガ)` 第2波 98.0 → 100.0・第5波 99.0 → 100.0／`毒+耐久 (ベニ×トウ)` 第5波 99.5 → 100.0・カタ ／ クグだけの行は動かない）——全64行 100 / 91.1 / 89.4 / 83.3 / 83.6（第2波 91.0 → 91.1）・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・**情報セル 77 ／ 27 → 74 ／ 26**（3セルが 100 に張り付いた・(G9) の注意）。ソムの喚ぶ駒の画面の名前を「背いた獣」→「背いた召喚獣」に（`Id` ・札 ・出来事の名前は据え置き・文面の「獣」も「召喚獣」に）。試遊の台を2つ足した（`試遊・感電 粉 隣あり` ／ `隣なし`・全17台）。過去の器具の固定は `Common.PinTKK324` ／ `Pin324` ／ `CompareBuildsH324` ／ `PlaytestH324`、古い口（`PinS317` ／ `PinSS318` ／ `PinSH321`）の最後も `PinTKK324` を通す。

**第324期は版だけの期で、規定は動かしていない**（指示書は design/PHASE324_TOU_POWDER2_SPEC.md・報告は design/PHASE324_TOU_POWDER2.md）。`compare` の規定の列は第323期と同じ（`docs/balance.md` 差分 0）——全64行 100 / 91.0 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 77 ／ 27 のまま。トウの版 TP-e ／ TP-e′ ／ TD-b焼 × TP-e ／ TD-b焼 × TP-e′ の `compare` はどれも2行3セル（`責め苦 (トウ×シガ)` 第2波 +1.5〜+2.0・第5波 +1.0・`毒+耐久 (ベニ×トウ)` 第5波 +0.5・落ちるセル 0）。

**第323期は版だけの期で、規定は動かしていない**（指示書は design/PHASE323_TOU_POWDER_SPEC.md・報告は design/PHASE323_TOU_POWDER.md）。`compare` の規定の列は第322期と同じ（`docs/balance.md` 差分 0）——全64行 100 / 91.0 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 77 ／ 27 のまま。段1 のトウの粉の濃さの版（TD-a ／ TD-b ／ TD-a焼 ／ TD-b焼 ／ 対照 TD-0）の `compare` はどれも 0 セル、段2 の伝染の版（TP-a ／ TP-b ／ 参考 TP-a′ ／ 重ねた TD-b×TP-a）はどれも2行3セル（`責め苦 (トウ×シガ)` の第5波が落ちる・TP-b は第2波 −17.0 も・(G2) は編成上の制約）。

**第322期は段0 でシガ ＝ SA・ヒサ ＝ HQ-a9 を規定にした**（指示書は design/PHASE322_SHIGA_DISCHARGE_SPEC.md・報告は design/PHASE322_SHIGA_DISCHARGE.md）。`compare` の規定の列は 0 セル（`docs/balance.md` 差分 0・第321期の SA ／ HQ-a9 の列と一致）——全64行 100 / 91.0 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 77 ／ 27 のまま。旧の規定は `ShigaH321` ／ `HisaH321`（`Common.Pin321` ／ `PinSH321`）。本体のシガの鞭は感電を消さずに放電させる版（SA-SD ／ SA+-SD・`WhipDischarge`）の `compare` は SA-SD 1行2セル・SA+-SD 2行5セル（どれも上がる向き）。

**第321期は版だけの期で、規定は動かしていない**（指示書は design/PHASE321_SHIGA_CHARGE_HISA_BURST_SPEC.md・報告は design/PHASE321_SHIGA_CHARGE_HISA_BURST.md）。`compare` の規定の列は第320期と同じ（`docs/balance.md` 差分 0）——全64行 100 / 91.0 / 89.4 / 83.3 / 83.6・主判定19行の第五波 81.6・歯止めの余裕 +48.4pt・情報セル 77 ／ 27 のまま。段1 のシガの版（SA ／ SA+ ／ SA+k）の `compare` は SA 0 セル・SA+ ／ SA+k 2行4セル（上がる向き）、段2 のヒサの版（HQ-a ／ HQ-b ／ 上限の版6つ）はどれも 0 セル。

### 第324期まで `CLAUDE.md` の「現状値」にあった索引の段落（第325期に逐語で移した）

**最後に動かした期: 第324期**（**版だけの期・規定は動かしていない**（`compare` の規定の列は第323期と同じ）。トウの伝染の印を敵にだけ付ける版 TP-e ／ TP-e′ と、粉の濃さ・焼との重ね TD-b焼 × TP-e（′）を測った——TP-e は代表台で落ちるセル 0・近衛の格子 1.64 倍、重ねた版は近衛は TP-e、ボスは TD-b焼 の数字をそのまま持つ。器具 `tou324`・報告は `design/PHASE324_TOU_POWDER2.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第320期までこの節にあった段落を第321期に逐語で移した）。

**最後に `compare` が動いた期: 第320期**（規定化で1行2セル・第319期の WS-b の列と一致: `感電 (シガ×カタ×ソム)` 第2波 73.5 → 90.5・第5波 96.5 → 98.5）。**過去の器具の固定**: 第321期までのシガ ／ ヒサは `ShigaH321` ／ `HisaH321`（`Common.Pin321` ／ `PinSH321`・`shiga321` ／ `hisa321` ／ `som320`。`PinS319` ／ `PinSS318` ／ `PinS317` もヒサを `HisaH321` へ）。第319期までのソムは `SomH319`（`Common.Pin319`・`som319`）。第318期までのソム ／ シガは `SomH318` ／ `ShigaH318`（`Common.Pin318`・`som318`）。第317期までのソムは `SomH317`（`Common.PinS317` を `PinDS316` に入れたので、`Pin316` ／ `Pin299`〜`Pin304` ／ `PinKataTou311` も同じ旧に替える・`som317` は `Pin317`）。第316期までのドハ ／ シガは `DohaH316` ／ `ShigaSWa`（`Common.Pin316`）。それより前の固定は `design/HISTORY_PHASES.md`。

### 第320期まで `CLAUDE.md` の「現状値」にあった索引の段落（第321期に逐語で移した）

**最後に動かした期: 第320期**（**ソム ＝ WS-b（受け止められなかった獣は投げた直後に暴発・第319期の `SomWSb` と同じ札）を規定化**（旧は `SomH319`・`Common.Pin319` ／ `PinS319` ／ `CompareBuildsH319`・`PinSS318` ／ `PinS317` ／ `IsSomNow` も `SomH319` を旧へ）。試遊の台を3つ足した（`試遊・感電 打ち返し` ／ `追い打ち` ／ `瓦礫`・`Presets.Playtest` の末尾）と、ポン向けの手引き `design/PLAYTEST_GUIDE_SHOCK.md`。測定の期ではない。報告は `design/PHASE320_SOM_SETTLE.md`）。**期ごとの報告ファイルの索引と、第319期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第319期までこの節にあった2つの段落を第320期に逐語で移した）。

**第320期はソム ＝ WS-b（受け止められなかった獣は投げた直後に暴発・第319期の `SomWSb` と同じ札）を規定にした**（ポンの判断 W2・指示書は design/PHASE320_SOM_SETTLE_SPEC.md・報告は design/PHASE320_SOM_SETTLE.md）。旧の規定は `UnitCatalog.SomH319`（第319期の規定 CR-b を明示の定義に）で、第319期の版もその上に作り直した。過去の器具は `Common.Pin319` ／ `PinS319` ／ `CompareBuildsH319`（`som319`）に固定し、`PinSS318` ／ `PinS317` ／ `IsSomNow` も `SomH319` を旧へ替える。`compare` は `感電 (シガ×カタ×ソム)` の1行2セルだけ動き、第319期の WS-b の列と一致（第2波 73.5 → 90.5・第5波 96.5 → 98.5）。全64行 100 / 91.0 / 89.4 / 83.3 / 83.6・主判定19行 100 / 86.3 / 89.1 / 82.2 / 81.6（動かない）・歯止めの余裕 +48.4pt・情報セル 77 ／ 27 のまま。試遊の台を3つ足し（`試遊・感電 打ち返し` ／ `追い打ち` ／ `瓦礫`・`Presets.Playtest` の末尾・`compare` には入れない）、ポン向けの手引き `design/PLAYTEST_GUIDE_SHOCK.md` を作った。版も測定も無い期。

### 第319期まで `CLAUDE.md` の「現状値」にあった索引と固定の一覧（第320期に逐語で移した）

**最後に動かした期: 第319期**（**段0 でソム ＝ CR-b（立った獣の裏切りの雷が帯電した味方で共鳴して跳ね返り・獣のまわりの敵にも走る）・シガ ＝ SG（獣の雷を浴びると打ち返す）を規定化**（旧は `SomH318` ／ `ShigaH318`・`Common.Pin318` ／ `PinSS318` ／ `CompareBuildsH318` ／ `PlaytestH318`・`PinS317` は `SomH318` もソムの旧へ・シガを `ShigaH318` へ）。本体はソムの版 WS-a ／ WS-a3（序盤 T2 ／ T3 まで獣は立たない・`SomWSa` ／ `SomWSa3`）と WS-b（受け止められなかった獣は投げた直後に暴発・`SomWSb`）を測っただけ（R413 ／ R414）。報告は `design/PHASE319_SOM_THROW.md`）。**期ごとの報告ファイルの索引と、第318期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第318期までこの節にあった2つの段落を第319期に逐語で移した）。

**最後に `compare` が動いた期: 第319期**（段0 の規定化で1行3セル・第318期の CR-b+SG の列と一致: `感電 (シガ×カタ×ソム)` 第2波 100 → 73.5・第3波 96.0 → 90.5・第5波 100 → 96.5）。**過去の器具の固定**: 第318期までのソム ／ シガは `SomH318` ／ `ShigaH318`（`Common.Pin318`・`som318`）。第317期までのソムは `SomH317`（`Common.PinS317` を `PinDS316` に入れたので、`Pin316` ／ `Pin299`〜`Pin304` ／ `PinKataTou311` も同じ旧に替える・`som317` は `Pin317`）。第316期までのドハ ／ シガは `DohaH316` ／ `ShigaSWa`（`Common.Pin316`）。それより前の固定は `design/HISTORY_PHASES.md`。

**第319期は段0 でソム ＝ CR-b（立った獣の裏切りの雷が帯電した味方で共鳴して跳ね返り・獣のまわりの敵にも走る・第318期の `SomCRb` と同じ札）・シガ ＝ SG（獣の雷を浴びると打ち返す・`ShigaSG` と同じ札）を規定にした**（ポンの判断 R4・指示書は design/PHASE319_SOM_THROW_SPEC.md・報告は design/PHASE319_SOM_THROW.md）。旧の規定は `UnitCatalog.SomH318` ／ `ShigaH318`（第318期の規定を明示の定義に）で、第318期の版もその上に作り直した。過去の器具は `Common.Pin318` ／ `PinSS318` ／ `CompareBuildsH318` ／ `PlaytestH318`（`som318`）に固定し、`PinS317` は `SomH318` もソムの旧へ・規定のシガを `ShigaH318` へ替える（`som317`）。`compare` は `感電 (シガ×カタ×ソム)` の1行3セルだけ動き、第318期の CR-b+SG の列と一致（第2波 100 → 73.5・第3波 96.0 → 90.5・第5波 100 → 96.5）。全64行 100 / 90.8 / 89.4 / 83.3 / 83.6（第318期は 91.2 / 89.5 / 83.3 / 83.6）、主判定19行（100 / 86.3 / 89.1 / 82.2 / 81.6）・歯止め（余裕 +48.4pt）は動かない。情報セルは 75 → 77 ／ 27。本体はソムの版 WS-a ／ WS-a3（序盤 T2 ／ T3 まで獣は立たない・`SomWSa` ／ `SomWSa3`）と WS-b（受け止められなかった獣は投げた直後に暴発・`SomWSb`）を測っただけで、規定は CR-b のまま。WS-b は代表台で落ちるセルが最少（2）・格子はボス 1.01 ／ 近衛 0.97 ／ 大隊 1.05 倍。大隊の規定は 13,856（ツギの 0.69 倍）。

### 第318期まで `CLAUDE.md` の「現状値」にあった索引と固定の一覧（第319期に逐語で移した）

**最後に動かした期: 第318期**（**段0 でソム ＝ BD-E2（獣の弾けを敵の死に数える・第317期の版）を規定化**（旧は `SomH317`・`Common.PinS317`（`PinDS316` の末尾に入れた）／ `Pin317` ／ `CompareBuildsH317` ／ `PlaytestH317`・`Pin308`〜`Pin311` は `IsSomNow`）。本体はソムの版 CR-a（裏切りの雷の共鳴返し・`SomCRa`・経路 `OutOfTurnRoute.Resonance`）／ CR-b（＋ 獣のまわりの敵に走る・`SomCRb`）とシガの版 SG（打ち返し・`ShigaSG`・経路 `Backswing`）を測っただけ（R410〜R412）。報告は `design/PHASE318_SOM_RESONANCE.md`）。**期ごとの報告ファイルの索引と、第317期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第317期までこの節にあった2つの段落を第318期に逐語で移した）。

**最後に `compare` が動いた期: 第318期**（段0 の規定化で1行2セル・第317期の BD-E2 の列と一致: `感電 (シガ×カタ×ソム)` 第2波 97.5 → 100・第3波 95.5 → 96.0）。**過去の器具の固定**: 第317期までのソムは `SomH317`（`Common.PinS317` を `PinDS316` に入れたので、`Pin316` ／ `Pin299`〜`Pin304` ／ `PinKataTou311` も同じ旧に替える・`som317` は `Pin317`）。第316期までのドハ ／ シガは `DohaH316` ／ `ShigaSWa`（`Common.Pin316`）。第311期までのソム ／ カタ ／ トウは `SomH311` ／ `KataH311` ／ `TouH311`（`Pin311` ／ `PinKT311` ／ `CompareBuildsH311` ／ `PlaytestH311`）。それより前の固定は `design/HISTORY_PHASES.md`。

**第318期は段0 でソム ＝ BD-E2（獣の弾けを敵の死に数える・第317期の `SomBD` と同じ札）を規定にした**（ポンの判断・指示書は design/PHASE318_SOM_RESONANCE_SPEC.md・報告は design/PHASE318_SOM_RESONANCE.md）。旧の規定は `UnitCatalog.SomH317`（第312〜317期の規定を明示の定義に）で、第314〜317期の版もその上に作り直した。過去の器具は `Common.PinS317` を `PinDS316` の末尾に入れて固定（`Pin316` ／ `Pin299`〜`Pin304` ／ `PinKataTou311` も通る・`Pin308`〜`Pin311` は `IsSomNow`・`som317` は `Pin317` ／ `CompareBuildsH317` ／ `PlaytestH317`）。`compare` は `感電 (シガ×カタ×ソム)` の1行2セル（第2波 97.5 → 100・第3波 95.5 → 96.0・第317期の BD-E2 の列と一致）。全64行は 100 / 91.2 / 89.5 / 83.3 / 83.6 のまま・主判定19行 100 / 86.3 / 89.1 / 82.2 / 81.6 のまま・歯止めの余裕 +48.4pt のまま・情報セル 全64行 76 → 75（`感電` 行の第2波が 100 に張り付いた）／ 主判定 27 のまま。本体はソムの版 CR-a ／ CR-b（裏切りの雷の共鳴返し）とシガの版 SG（打ち返し）を測っただけ。経路の名前は 25 → 27 本。

### 第317期まで `CLAUDE.md` の「現状値」にあった索引と固定の一覧（第318期に逐語で移した）

**最後に動かした期: 第317期**（**段0 でドハ ＝ DP-s（殴る仲間の背を押す・第316期の版）・シガ ＝ SF-AC（痺れない ＋ 萎縮も縛られた的）を規定化**（旧は `DohaH316` ／ `ShigaSWa`・`Common.PinDS316` ／ `Pin316` ／ `CompareBuildsH316` ／ `PlaytestH316`）。本体はソムの版 BT-a（立った獣の裏切りの一撃・`SomBTa`）／ BT-b ／ BT-c（カタの避雷針 `KataLR` ／ `KataLRall`・経路 `OutOfTurnRoute.LightningRod`）／ BD（獣の弾けを敵の死に数える・`SomBD`）を測っただけで、規定のソムは第312期の重ねのまま（R406〜R409）。報告は `design/PHASE317_SOM_BETRAY.md`）。**期ごとの報告ファイルの索引と、第316期までの過去の器具の固定の一覧は `design/HISTORY_PHASES.md` の冒頭**（第316期までこの節にあった2つの段落を第317期に逐語で移した）。

**最後に `compare` が動いた期: 第317期**（段0 の規定化で2行4セル・第316期の SF-AC の列と一致: `責め苦 (トウ×シガ)` 第2波 97.0 → 98.0・第5波 92.5 → 99.0 ／ `感電 (シガ×カタ×ソム)` 第2波 97.0 → 97.5・第3波 96.0 → 95.5。DP-s は 0 セル）。**過去の器具の固定**: 第316期までのドハ ／ シガは `DohaH316` ／ `ShigaSWa`（`Common.Pin316`・`PinKataTou311` と `Pin299`〜`Pin304` も同じ旧に替える）。第311期までのソム ／ カタ ／ トウは `SomH311` ／ `KataH311` ／ `TouH311`（`Pin311` ／ `PinKT311` ／ `CompareBuildsH311` ／ `PlaytestH311`）。それより前の固定（`SomH307`〜`SomH310`・`HisaH30x`・`StagesH305`・`HealPool295` ／ `306` ほか）は `design/HISTORY_PHASES.md`。

**第317期は段0 でドハ ＝ DP-s（第316期の版・殴る仲間の背を押す）・シガ ＝ SF-AC（痺れない ＋ 萎縮も縛られた的）を規定にした**（ポンの判断・指示書は design/PHASE317_SOM_BETRAY_SPEC.md・報告は design/PHASE317_SOM_BETRAY.md）。旧の規定は `UnitCatalog.DohaH316` ／ `ShigaSWa`（第316期まで `Shiga` の別名だったのを明示の定義に）で、過去の器具は `Common.PinDS316` ／ `Pin316` ／ `CompareBuildsH316` ／ `PlaytestH316` に固定した（`PinKataTou311` と `Pin299`〜`Pin304` も同じ旧へ）。`compare` は2行4セル（`責め苦 (トウ×シガ)` 第2波 97.0 → 98.0・第5波 92.5 → 99.0 ／ `感電 (シガ×カタ×ソム)` 第2波 97.0 → 97.5・第3波 96.0 → 95.5——第316期の SF-AC の列と一致）、DP-s は 0 セル。全64行 100 / 91.2 / 89.5 / 83.3 / 83.6（第2波 +0.1・第5波 +0.1）・主判定19行の第五波 81.6 のまま・情報セル 76 ／ 27 のまま。本体はソムの版 BT-a（裏切りの一撃 `SomBTa`）／ BT-b ／ BT-c（カタの避雷針 `KataLR` ／ `KataLRall`）／ BD（獣の死 `SomBD`）を測っただけで、規定のソムは第312期の重ねのまま。BT-c はカタのいる台で規定にほぼ戻るが粛の波とカタのいない台で落ち、BD は下がるセルが 0（R406〜R409）。

### 第316期まで `CLAUDE.md` の「現状値」にあった索引と固定の一覧（第317期に逐語で移した）

**最後に動かした期: 第316期**（**規定は動かさず、ドハ DP-s（DP-b ＋ 殴る仲間だけ・`DohaDPs`）とシガが手番を失わない版 SF-A 〜 SF-D（`ShigaSFa`〜`ShigaSFd`）を測った**——DP-s は門 G-c（近衛の格子 5,619 ＜ DQ-b 5,666）で止まり規定にしていない。シガが失う手番の 7 割は怖気（ポンのログの形の 95%）・`compare` が動いたのは SF-A の2行だけ（R404 ／ R405）。萎縮を「動けない敵」に足す口は `TormentTrait.IsBound` の1本（`DauntBoundLive`）。報告は `design/PHASE316_SHIGA_FEAR.md`）。第315期のドハ DQ-a ／ DQ-b（R403・主目標の口 `_aimPre`）は `design/PHASE315_DOHA_PUSH2.md`。第314期のソム SB-a ／ SB-b（R401 ／ R402）は `design/PHASE314_SOM_STANCE.md`。第313期のドハ DP-a ／ DP-b ／ DP-c（R400・計数器 `PushCensus`）は `design/PHASE313_DOHA_PUSH.md`。第312期（**ソムを重ね（E2 ＋ 群れ ＋ 緊急 K-a）に、カタ ／ トウを萎縮の規則つきに規定化**（旧は `SomH311` ／ `KataH311` ／ `TouH311`・`Common.Pin311` ／ `PinKT311`）。K-a のベニ対策（集める先がベニの結界の内側なら全員に降らせる・`BattleContext.HealInverts`）と試遊の2台（光の盾 鞭 ／ 光の盾 重 鞭）を足した。報告は `design/PHASE312_SOM_REGULATE2.md`）。第311期の E2 の規定化と緊急 ／ 群れ ／ 萎縮 ／ 重ねの測定は `design/PHASE311_SOM_SUMMONER.md`。第310期の E1 ／ E2 ／ SG-f の測定は `design/PHASE310_SOM_BURST.md`。第309期のソム LV-a の規定化・試遊の台 光の盾 ／ 光の盾 重・ソム対ツギの物差しは `design/PHASE309_SOM_REGULATE.md`。第308期のソム SH-a の規定化と光の衣の版 LV-a ／ LV-c ／ FO の測定は `design/PHASE308_SOM_VEIL.md`。第307期の SH-a ／ SH-b の測定は `design/PHASE307_SOM_SPARK.md`。第306期の本編 第2波の規定化（HCD15・`KnightGR` ／ `HusherHD15`）は `design/PHASE306_HUSH_REGULATE.md`。第305期の中間の版 HCD15 ／ HCD20 の測定は `design/PHASE305_HUSH_CRACK.md`。第304期のヒサの庇い HC-s の規定化と粛の作り直しの版（HB ／ HD10 ／ HD20 ／ HC ／ HCD）は `design/PHASE304_HUSH_REWORK.md`。第303期の叫びも粛で止める ／ 身振りと庇いの版は `design/PHASE303_HUSH_HUNT.md`。第302期の指差しを粛で止める ／ 号令の玉 ／ 庇いの規定化は `design/PHASE302_HISA_REGULATE.md`。第301期のソラ ／ ザン ／ ヒサの小修正と号令 ／ 庇いの版は `design/PHASE301_HISA_COMMAND.md`。第300期のザン ZM-a ／ 矢面は羽も半分は `design/PHASE300_ROUND_GUARD.md`。第299期のミサ MF-b ／ ザン ZN-b の規定化・ヒサが自分も癒す・仇巡りの版 ZM-a ／ ZM-1 の測定は `design/PHASE299_ZAN_ROUND.md`。第298期のドハ DH-a（なまりなし）の規定化・戦績の帰属のずれ 8 群・ミサ MF ／ ザン ZN の版は `design/PHASE298_MARK_FEATHER.md`。第297期のドハの版 DH-a ／ DH-b ／ DH-t と叫びの回復(与) の帰属は `design/PHASE297_DOHA_SHARE.md`。第296期のヒサ HK-b の規定化と試遊・標の3行は `design/PHASE296_HISA_RALLY_PLAYTEST.md`。第295期のソラ SR-b の規定化とヒサの HK-a ／ HK-b の測定は `design/PHASE295_MARK_HEAL.md`。第294期のクグ KW-a ／ シガ SW-a の規定化と守りの版（ヒサ HS ／ ソラ SR ／ ソム SM）は `design/PHASE294_GUARD.md`。第293期のカタ KR-∞ の規定化と網 ／ 連鎖の鞭の版は `design/PHASE293_SHOCK_WEB.md`。第292期のクグの糸玉（盤面の駒の列の外の置物 `BattleContext.SilkBalls`）は `design/PHASE292_KUGU_SILKBALL.md`。第291期のクグ KG-b の規定化と試遊の準備は `design/PHASE291_PLAYTEST_PREP.md`（台本は `design/PHASE291_CODEX_MEMO.md`）。第290期のシガ SI-b ／ カタ KR-b の規定化とクグの糸の測定は `design/PHASE290_SHOCK_SQUAD.md`、第289期のシガの割り込み・カタの雷雲・ベニ×トウの切り分けは `design/PHASE289_SHOCK_ATTACKERS.md`、第288期のシガの蓄電の版の測定は `design/PHASE288_SHIGA_CHARGE.md`、第287期のトウの規定化（T3）と感電軸の台探索は `design/PHASE287_SHOCK_AXIS_GRID.md`、第286期のミサ M-b の規定化とトウ T3 の測定は `design/PHASE286_TOU_SPREAD.md`、第285期の改名・羽・`CLAUDE.md` の圧縮は `design/PHASE285_MISA_FEATHERS.md`、第284期の精鋭波は `design/PHASE284_ELITE_WAVE.md`、第283期のボスの標台（標軸の格子）は `design/PHASE283_BOSS_MARK_SQUAD.md`、第279期のトウの転生と凍結庫は `design/PHASE279_TOU_REBIRTH.md`、第280期の sweep 現役網は `design/PHASE280_SWEEP_REBUILD.md`。転生段の棚卸しは `design/PHASE275_ROSTER_INVENTORY.md`、レリック段のまとめは `design/RELIC_SUMMARY.md`。

**最後に `compare` が動いた期: 第312期**（重ねの規定化で `感電 (シガ×カタ×ソム)` の行だけ・第311期の重ねの列と一致: 第2波 95.5 → 97.0・第5波 99.5 → 100・落ち 0。ベニ対策は 0 セル）。**第311期の規定（E2・萎縮なし）は `SomH311` ／ `KataH311` ／ `TouH311`**（`Common.Pin311`・`som311`。カタ ／ トウだけの固定は `PinKT311` ／ `CompareBuildsH311` ／ `PlaytestH311`）。第311期の `compare` は段0 のソム E2 で `感電` 行だけ（第2波 68.5 → 95.5・第3波 83.5 → 96.0・第5波 94.5 → 99.5）。**第309〜310期の規定のソム（LV-a）は `SomH310`**（`Common.Pin310`・`som309` ／ `som310`）。第309期の `compare` は段0 の LV-a で `感電` 行だけ（第5波 91.5 → 94.5）。**第308期の規定のソム（SH-a）は `SomH308`**（`Common.Pin309`・`som308` の規定の列）。第308期の `compare` は段0 の SH-a で `感電` 行だけ（第2波 67.0 → 68.5・第5波 87.5 → 91.5）。**第307期までの規定のソムは `SomH307`**（`Common.Pin308`）、ヒーラーの一覧は規定のソムを数えない `Boss283Diag.HealPool306`（第296〜307期の器具）／ `HealPool295`（第283〜295期の器具）に固定してある。第306期の `compare` は第2波の列だけ（64 行すべてが第305期の HCD15 と一致: `標経済` 0.5 → 61.0・`継ぎ当て×被弾強化` 53.5 → 99.5 など・(G2) の対象なし）。**旧の第2波は `EnemyCatalog.Wave2H305`**（`Stages` の外）で、第305期までの第2波を測った器具（`doha297` の波・`hush303` ／ `hush304` ／ `hush305`）は `Common.StagesH305` で固定する。第304期の `compare` は段0 の HC-s で3セル（`反撃改3` 第3波 99.0 → 74.5 など）。第303期の規定のヒサは `HisaH303`（`Common.Pin304`・第303期の版 Q1 ／ Q3 ／ QA ／ HC-d ／ HC-s ／ 空の庇いもここから作る）。粛の版は第2波の敵の札（`EnemyCatalog.HusherHB` ／ `HusherHD10` ／ `HusherHD15` ／ `HusherHD20` ／ `KnightGR`）で、第306期に `HusherHD15` ／ `KnightGR` を規定の第2波に入れた。第302期の規定のヒサは `HisaH302`（`Common.Pin303`・第302期の版 HV-s ／ HB もここから作る）。第301期の規定のヒサは `HisaH301`（`Common.Pin302`・第301期の版 HL ／ HC もここから作る）。第300期の規定のソラは `SoraSRs`・ザンは `ZanZMa`・ヒサは `HisaHKf`（`Common.Pin301`・`Pin299` ／ `Pin300` もソラを `SoraSRs` に）。第299期の規定のザンは `ZanZNb`・ヒサは `HisaHKs`（`Common.Pin300` がこの2枚を固定する）。過去の器具のミサは `TomeMb`（第298期までは `Tome` の別名・いまは明示の定義）、ザンは `ZanZN0`、第296〜298期の規定のヒサは `HisaHKb`（`Common.Pin299` がこの3枚をまとめて固定する）。過去の器具のドハは `DohaD0`。過去の器具のヒサは `HisaHK0`、ヒーラーの一覧は `Boss283Diag.HealPool295`（規定のヒサを数えない）に固定してある。ソラは `SoraSR0`、シガは `ShigaG3K` ／ `ShigaSGa` ／ `ShigaSIb`、カタは `KataS3` ／ `KataKRb`、トウは `TouT0`、クグは `KuguKG0` ／ `KuguKGb`（第294期の固定は `Kugu292Diag.Pin294`・第296期にヒサも足した）。

**第316期は規定を動かしていない——段0 のドハ DP-s（DP-b ＋ 殴る仲間だけ・`UnitCatalog.DohaDPs`）は門 G-c（近衛の格子・ドハが要る台 5,619 ＜ 第315期 DQ-b 5,666）に届かず切り替えなかった。シガの版 SF-A（痺れない）／ SF-B（感電を残す）／ SF-C（萎縮も縛られた的）／ SF-D（感電した敵は怖くない）（`ShigaSFa`〜`ShigaSFd`）を測っただけ**（指示書は design/PHASE316_SHIGA_FEAR_SPEC.md・報告は design/PHASE316_SHIGA_FEAR.md）。`compare` は規定の列が第315期と 0 セル差で、全64行・主判定19行・歯止め・情報セルは第315期のまま（100 / 91.1 / 89.5 / 83.3 / 83.5 ／ 100 / 86.3 / 89.1 / 82.2 / 81.6・情報セル 76 ／ 27）。版の列は SF-A が `責め苦 (トウ×シガ)`（第2波 +1.0・第5波 +6.5）と `感電` 行（第2波 +0.5・第3波 −0.5）、SF-B が `感電` 行の第3波 −0.5 だけ、SF-C ／ SF-D と DP-s は 0 セル（(G2) の対象なし）。

**第315期は規定を動かしていない——ドハの「背を押す」改 DQ-a（`UnitCatalog.DohaDQa`）／ DQ-b（`DohaDQb`）を測っただけ**（指示書は design/PHASE315_DOHA_PUSH2_SPEC.md・報告は design/PHASE315_DOHA_PUSH2.md）。`compare` は規定の列が第314期と 0 セル差で、全64行・主判定19行・歯止め・情報セルは第314期のまま（100 / 91.1 / 89.5 / 83.3 / 83.5 ／ 100 / 86.3 / 89.1 / 82.2 / 81.6・情報セル 76 ／ 27）。版の列は DQ-a ／ DQ-b とも 0 セル（ドハのいる反撃改 ／ 反撃改2 も動かない・(G2) の対象なし）。

**第314期は規定を動かしていない——背いた獣が「牙を剥いて立つ」版 SB-a（`UnitCatalog.SomSBa`）／ SB-b（立つのは1ターンだけ・`SomSBb`）を測っただけ**（指示書は design/PHASE314_SOM_STANCE_SPEC.md・報告は design/PHASE314_SOM_STANCE.md）。`compare` は規定の列が第313期と 0 セル差で、全64行・主判定19行・歯止め・情報セルは第313期のまま（100 / 91.1 / 89.5 / 83.3 / 83.5 ／ 100 / 86.3 / 89.1 / 82.2 / 81.6・情報セル 76 ／ 27）。版の列はソムのいる `感電` 行だけが動く（第2波 SB-a −15.5 ／ SB-b −12.5・第3波 −2.0 ／ −3.0・第5波 −2.5 ／ −1.5・(G2) は編成上の制約・ソムのいない行は 0 セル）。

**第313期は規定を動かしていない——ドハの手番の版 DP-a（背を押す・`UnitCatalog.DohaDPa`）／ DP-b（＋ 上乗せを渡す・`DohaDPb`）／ DP-c（罪の在り処・対照・`DohaDPc`）を測っただけ**（指示書は design/PHASE313_DOHA_PUSH_SPEC.md・報告は design/PHASE313_DOHA_PUSH.md）。`compare` は規定の列が第312期と 0 セル差で、全64行・主判定19行・歯止め・情報セルは第312期のまま（100 / 91.1 / 89.5 / 83.3 / 83.5 ／ 100 / 86.3 / 89.1 / 82.2 / 81.6・情報セル 76 ／ 27）。版の列はドハのいる2行だけが動く（反撃改2 第2波 DP-a ／ DP-b −8.5・DP-c −8.0・反撃改 第2波 DP-c −0.5・(G2) の対象なし・ドハのいない行は 0 セル）。

**第312期はソムを重ね（E2 ＋ 群れ ＋ 緊急の喚び出し K-a）に、カタ ／ トウを萎縮の規則つきに規定化し、K-a のベニ対策と試遊の2台を足した**（指示書は design/PHASE312_SOM_REGULATE2_SPEC.md・報告は design/PHASE312_SOM_REGULATE2.md）。`compare` は `感電 (シガ×カタ×ソム)` の行だけ動き、第311期の `som311 compare` の重ねの列と一致（100 ／ 97.0 ／ 96.0 ／ 100 ／ 100・第2波 +1.5・第5波 +0.5・落ち 0）。ベニ対策は 0 セル（ベニとソムが同居する行が無い）。全64行は 100 / 91.1 / 89.5 / 83.3 / 83.5（第311期と同じ・小数1桁）、主判定19行は 100 / 86.3 / 89.1 / 82.2 / 81.6（動かない）、歯止めの余裕 +48.4pt。**情報セルは全64行 77 → 76**（`感電` 行の第5波が 100 に張り付いた）・主判定 27。

**第311期はソムを E2（喚んだ獣はいつもその場で弾ける）に規定化した**（指示書は design/PHASE311_SOM_SUMMONER_SPEC.md・報告は design/PHASE311_SOM_SUMMONER.md）。`compare` は `感電 (シガ×カタ×ソム)` の行だけ動き、第310期の E2 の列と一致（100 ／ 95.5 ／ 96.0 ／ 100 ／ 99.5・第2波 +27.0・第3波 +12.5・第5波 +5.0・落ち 0）。全64行 100 / 91.1 / 89.5 / 83.3 / 83.5、主判定19行（100 / 86.3 / 89.1 / 82.2 / 81.6）・歯止め（余裕 +48.4pt）・情報セル（77 ／ 27）は動かない。段1 の版（緊急 K-a ／ K-b・群れ・萎縮・重ね）は規定を動かしていない。

**第310期は規定を動かしていない——背いた獣の版 E1 ／ E2（`UnitCatalog.SomE1` ／ `SomE2`）とシガの的の対照 SG-f（`ShigaSGf`）を測っただけ**（指示書は design/PHASE310_SOM_BURST_SPEC.md・報告は design/PHASE310_SOM_BURST.md）。`compare` は規定の列が第309期と 0 セル差で、全64行・主判定19行・歯止め・情報セルは第309期のまま（100 / 90.7 / 89.3 / 83.3 / 83.4 ／ 100 / 86.3 / 89.1 / 82.2 / 81.6・情報セル 77 ／ 27）。版の列は `感電 (シガ×カタ×ソム)` だけが動く（第2 ／ 3 ／ 5波 E1 +3.5 ／ +1.5 ／ +0.5・E2 +27.0 ／ +12.5 ／ +5.0・SG-f −0.5 ／ 0 ／ −1.0）。

**第309期はソムを LV-a（光の衣）に規定化した**（指示書は design/PHASE309_SOM_REGULATE_SPEC.md・報告は design/PHASE309_SOM_REGULATE.md）。`compare` は `感電 (シガ×カタ×ソム)` の行だけ動き、第308期の LV-a の列と一致（第5波 91.5 → 94.5・落ち 0）。全64行 100 / 90.7 / 89.3 / 83.3 / 83.4（丸めで動かない）、主判定19行・歯止め・情報セル（77 ／ 27）は第306期のまま。試遊の行（`Presets.Playtest`）に2行を足した（`compare` には入れない）。

**第308期はソムを SH-a（降る光）に規定化した**（指示書は design/PHASE308_SOM_VEIL_SPEC.md・報告は design/PHASE308_SOM_VEIL.md）。`compare` は `感電 (シガ×カタ×ソム)` の行だけ動き、第307期の SH-a の列と一致（第2波 67.0 → 68.5・第5波 87.5 → 91.5・落ち 0）。全64行 100 / 90.7 / 89.3 / 83.3 / 83.4（第5波 83.3 → 83.4）、主判定19行・歯止め・情報セル（77 ／ 27）は第306期のまま。段1 の版（光の衣 LV-a ／ LV-c・寄せる光 FO）は規定を動かしていない。

**第307期は規定を動かしていない——ソムの光の版 SH-a ／ SH-b（`UnitCatalog.SomSHa` ／ `SomSHb`）を測っただけ**（指示書は design/PHASE307_SOM_SPARK_SPEC.md・報告は design/PHASE307_SOM_SPARK.md）。`compare` は規定の列が第306期と 0 セル差で、全64行・主判定19行・歯止め・情報セルは第306期のまま（100 / 90.7 / 89.3 / 83.3 / 83.3 ／ 100 / 86.3 / 89.1 / 82.2 / 81.6・情報セル 77 ／ 27）。版の列は `感電 (シガ×カタ×ソム)` だけが動く（第2〜5波 平均 84.5 → SH-a 85.9 ／ SH-b 85.6）。

**第306期は本編 第2波を HCD15 に規定化した（巡礼騎士 ×2 ＝ `KnightGR`・粛の伝令 ＝ `HusherHD15`）**（指示書は design/PHASE306_HUSH_REGULATE_SPEC.md・報告は design/PHASE306_HUSH_REGULATE.md）。`compare` は第2波の列だけが動き、64 行すべてが第305期の HCD15 の列と一致（`標経済` 0.5 → 61.0・`継ぎ当て×被弾強化` 53.5 → 99.5・`仇討ち×砕け` 90.0 → 100・`反撃改2` 0 → 9.5・`裂き×責め苦` 50.5 → 44.0 ほか）。(G2) の対象なし。全64行 100 / 90.7 / 89.3 / 83.3 / 83.3・主判定19行 100 / 86.3 / 89.1 / 82.2 / 81.6・歯止め 33.2% に対し余裕 +48.4pt・情報セル 77 ／ 27。旧の第2波は `EnemyCatalog.Wave2H305`（`Common.StagesH305`）。

**第305期は規定を動かしていない——粛の中間の版 HCD15 ／ HCD20（第2波の敵の札）を測っただけ**（指示書は design/PHASE305_HUSH_CRACK_SPEC.md・報告は design/PHASE305_HUSH_CRACK.md）。`compare` は全 320 セル 0 件で、全64行・主判定19行・歯止め・情報セルは第304期のまま。

**第304期はヒサの庇いを HC-s（受けるとヒサ自身が倒れる一撃では庇わない・`CoverSkipLethal`）に規定化した**（指示書は design/PHASE304_HUSH_REWORK_SPEC.md・報告は design/PHASE304_HUSH_REWORK.md）。`compare` で動いたのは第303期 §7-2 の HC-s と同じ3セル（`反撃改3 (カド×ハギ)` 第3波 99.0 → 74.5 ／ 第4波 96.5 → 97.5・`反撃改2 (ガン×カド)` 第5波 97.0 → 95.0）で、(G2) は5体とも |変化| < 0.1pt の編成上の制約。全64行 100 / 89.0 / 89.3 / 83.3 / 83.3・主判定19行 100 / 85.7 / 89.1 / 82.2 / 81.6・歯止め 33.2% に対し余裕 +48.4pt・情報セル 75 ／ 27（動かない）。旧の規定は `HisaH303`（`Common.Pin304`）。粛の作り直しの版（HB ／ HD10 ／ HD20 ／ HC ／ HCD）は第2波の敵だけを差し替える版で、規定は動かしていない。

**第303期はヒサの叫び（あいつを狙え！）も粛 ／ 痺れで止めた（HV-s・`RallyQuiet` を規定化）**（指示書は design/PHASE303_HUSH_HUNT_SPEC.md・報告は design/PHASE303_HUSH_HUNT.md）。`compare` は全 320 セル 0 件（交差帯 0 セル）で、全64行・主判定19行・歯止め・情報セルは第302期のまま（100 / 89.0 / 89.7 / 83.2 / 83.4 ／ 100 / 85.7 / 89.1 / 82.2 / 81.7・+48.5pt・75 ／ 27）。過去の器具のヒサ（第302期の規定）は `HisaH302`（`Common.Pin303`）。粛を狩る版（Q1 ／ Q3 ／ QA）と庇いの版（HC-d ／ HC-s）は測っただけ（採否はポン）。

**第302期はヒサの「あいつがやった！」を粛 ／ 痺れで止め（`FrameAccuseQuiet`）、号令 HL-t3 に溜まりの上限 60 を付けて（`CommandBall`）、庇い HC（`HisaCover`）とともに規定化した**（指示書は design/PHASE302_HISA_REGULATE_SPEC.md・報告は design/PHASE302_HISA_REGULATE.md）。`compare` は段0-1 で `標経済 (ヒサ×ザン×ミサ)` 第2波 40.5 → 0.5（粛による編成上の制約）、段0-2 で 0 セル、段0-3 で `反撃 (ヒサ×カド)` 第5波 99.5 → 100 ／ `反撃改2 (ガン×カド)` 第4波 99.5 → 96.5・第5波 93.5 → 97.0 ／ `反撃改3 (カド×ハギ)` 第1波 98.5 → 99.5・第3波 74.5 → 99.0・第4波 98.5 → 96.5・第5波 80.0 → 82.0 ／ `仇討ち (ヒサ×ザン)` 第5波 99.5 → 100 ／ `標経済` 第5波 99.5 → 100（交差帯 0 セル）。全64行 100 / 89.0 / 89.7 / 83.2 / 83.4・主判定19行 100 / 85.7 / 89.1 / 82.2 / 81.7（`反撃改2` は主判定行）・歯止めとの差 +48.5pt・情報セル 75 ／ 27（3行の第5波が 100 に張り付いて 78 から）。過去の器具のヒサは `HisaH301`（`Common.Pin302`）。叫びも粛で黙る HV-s・号令に鼓舞を足す HB-t ／ HB-p は測っただけ（採否はポン）。

**第301期はソラ（矢面の標は剥がさない・`DivertKeepBeckon`）／ ザン（仇討ちは標を付けてから斬る・`VendettaMarkFirst`）／ ヒサ（「あいつがやった！」をヒサの札に・`FrameAccuse`）を規定化した**（指示書は design/PHASE301_HISA_COMMAND_SPEC.md・報告は design/PHASE301_HISA_COMMAND.md）。`compare` は段0-1 で 0 セル、段0-2 で `仇討ち×砕け (ヒビ×ザン)` 第5波 97.0 → 100 ／ `標経済 (ヒサ×ザン×ミサ)` 第5波 97.0 → 97.5、段0-3 で `標経済` 第2波 0.5 → 40.5 ／ 第5波 97.5 → 99.5（交差帯 0 セル・−10pt 以上の落ちは 0）。全64行 100 / 89.6 / 89.3 / 83.3 / 83.3・主判定19行 100 / 85.7 / 89.1 / 82.4 / 81.5・歯止めとの差 +48.3pt・情報セル 78 ／ 27（仇討ち×砕け 第5波が 100 に張り付いた）。過去の器具のソラ ／ ザン ／ ヒサは `SoraSRs` ／ `ZanZMa` ／ `HisaHKf`（`Common.Pin301`）。ヒサの号令 HL-i ／ HL-t3 ／ HL-t8 と庇い HC は測っただけ（採否はポン）。

**第300期はザンを ZM-a（仇巡り）に規定化し（段0-1）、ヒサの矢面の半減をミサの羽にも掛けた（段0-2）**（指示書は design/PHASE300_ROUND_GUARD_SPEC.md・報告は design/PHASE300_ROUND_GUARD.md）。`compare` は段0-1 で 0 セル、段0-2 で `標経済 (ヒサ×ザン×ミサ)` 第5波 95.5 → 97.0 だけ（交差帯 0 セル）。全64行 100 / 89.0 / 89.3 / 83.3 / 83.2・主判定19行 100 / 85.7 / 89.1 / 82.4 / 81.4（第299期と同じ）・歯止めとの差 +48.2pt・情報セル 79 ／ 28（動かない）。過去の器具のザンは `ZanZNb`・ヒサ（第299期の規定）は `HisaHKs`（`Common.Pin300`）。

**第299期はミサ MF-b ／ ザン ZN-b を規定化し（段0-1）、ヒサの叫びの回復先にヒサ自身を含めた（段0-2）**（指示書は design/PHASE299_ZAN_ROUND_SPEC.md・報告は design/PHASE299_ZAN_ROUND.md）。`compare` で動いたのは段0-1 の `見境 (ミサ×ソラ)` 第5波 97.0 → 98.5 ／ `標経済 (ヒサ×ザン×ミサ)` 第5波 98.0 → 96.0 と、段0-2 の `標経済` 第5波 96.0 → 95.5 だけ（交差帯 0 セル）。全64行 100 / 89.0 / 89.3 / 83.3 / 83.1・主判定19行 100 / 85.7 / 89.1 / 82.4 / 81.4（第298期と同じ）・歯止めとの差 +48.2pt・情報セル 79 ／ 28（動かない）。過去の器具のミサは `TomeMb`・ザンは `ZanZN0`・ヒサ（第296〜298期の規定）は `HisaHKb`。ザンの手番「仇巡り」ZM-a ／ ZM-1 は測っただけ（採否はポン）。

**第298期はドハを DH-a（なまりなし）に規定化した（指示書 §2・段0-1）**（指示書は design/PHASE298_MARK_FEATHER_SPEC.md・報告は design/PHASE298_MARK_FEATHER.md）。`compare` で動いたのは `反撃改 (ドハ×カド)` 第4・5波 99.0 → 100 ／ `反撃改2 (ガン×カド)` 第5波 87.5 → 93.5 だけ（交差帯は `弱体×破片` 第5波 97.0 → 91.0 ／ `弱体×被弾` 第5波 100 → 99.0）。全64行 100 / 89.0 / 89.3 / 83.3 / 83.2・主判定19行 100 / 85.7 / 89.1 / 82.4 / 81.4（`反撃改2` は主判定行）・歯止めとの差 +48.2pt・情報セル 79 ／ 28（`反撃改` の2セルが 100 に張り付いて 81 から）。過去の器具のドハは `DohaD0`。戦績の帰属のずれ 8 群は集計だけ直した。ミサ MF-a ／ MF-b・ザン ZN-a ／ ZN-b は測っただけ（採否はポン）。

**第297期は盤面の規定を動かしていない——分かちのドハの版 DH-a ／ DH-b ／ DH-t を測り、段0 で叫びの回復(与) の帰属だけを直した**（指示書は design/PHASE297_DOHA_SHARE_SPEC.md・報告は design/PHASE297_DOHA_SHARE.md）。`compare` は全 320 セル 0 件で、全64行・主判定19行・歯止め・情報セルは第296期のまま（100 / 89.0 / 89.3 / 83.3 / 83.1 ／ 100 / 85.7 / 89.1 / 82.4 / 81.1・+47.9pt・81 ／ 28）。

**第296期はヒサを HK-b（あいつを狙え！）に規定化した（指示書 §1・段0）**（指示書は design/PHASE296_HISA_RALLY_PLAYTEST_SPEC.md・報告は design/PHASE296_HISA_RALLY_PLAYTEST.md）。`compare` で動いたのは `仇討ち×砕け` 第5波 86.0 → 97.0 ／ `標経済` 第5波 95.0 → 98.0 だけで、第295期 §4-1 の HK-b の列と一致。全64行 100 / 89.0 / 89.3 / 83.3 / 83.1・主判定19行 100 / 85.7 / 89.1 / 82.4 / 81.1（`仇討ち×砕け` は主判定行）・歯止めとの差 +47.9pt・情報セル 81 ／ 28（動いていない）。過去の器具のヒサは `HisaHK0`、ヒーラーの一覧は `Boss283Diag.HealPool295`。試遊の行に 循環 ／ 三人組 ／ 守り型 を足した（`Presets.Playtest` は 8 行）。

**第295期はソラを SR-b（見切り）に規定化した（指示書 §2・段0）**（指示書は design/PHASE295_MARK_HEAL_SPEC.md・報告は design/PHASE295_MARK_HEAL.md）。`compare` は全 320 セル 0 件で、全64行・主判定19行・歯止め・情報セルは第294期のまま（100 / 89.0 / 89.3 / 83.3 / 82.8 ／ 100 / 85.7 / 89.1 / 82.4 / 80.5・+47.3pt・81 ／ 28）。過去の器具のソラは `SoraSR0`。ヒサの「あいつを狙え！」（HK-a ／ HK-b）は測っただけで規定は動かしていない（採否はポン）。

**第294期はクグを KW-a（帯電の網）・シガを SW-a（連鎖の鞭）に規定化した（指示書 §2・段0）**（指示書は design/PHASE294_GUARD_SPEC.md・報告は design/PHASE294_GUARD.md）。`compare` で動いたのは 溜め改 第2波 28.0 → 89.0・第3波 99.0 → 100・第5波 60.0 → 73.0 ／ 縛め収入型 第5波 98.5 → 100 ／ 責め苦 第5波 89.0 → 92.5 ／ 感電 第2波 67.5 → 68.0・第3波 82.5 → 83.5 だけで、第293期の版の列と一致。全64行 100 / 89.0 / 89.3 / 83.3 / 82.8・主判定19行 100 / 85.7 / 89.1 / 82.4 / 80.5（`溜め改` は主判定行——第293期の報告の「主判定19行にクグ ／ シガの行は無い」は誤り）・歯止めとの差 +47.3pt・情報セル 81 ／ 28（溜め改・縛め収入型が 100 に張り付いて 83 ／ 30 から）。過去の器具のクグ ／ シガは `KuguKGb` ／ `ShigaSIb`（`Kugu292Diag.Pin294`）。守りの版（ヒサ HS-a ／ HS-c ／ HS-d ／ 参考 HS-a′・ソラ SR-a ／ SR-b・ソム SM-a ／ SM-b）は測っただけで規定は動かしていない（採否はポン）。

**第293期はカタを KR-∞（雷雲の上限なし）に規定化した（指示書 §2・段0）**（指示書は design/PHASE293_SHOCK_WEB_SPEC.md・報告は design/PHASE293_SHOCK_WEB.md）。`compare` は全 320 セル 0 件（カタ在席の `感電 (シガ×カタ×ソム)` は本編の波で雷雲が 8 を超えない）。全64行 100 / 88.0 / 89.2 / 83.3 / 82.6・主判定19行 100 / 82.5 / 89.1 / 82.4 / 79.7・歯止めとの差 +46.5pt・情報セル 83 ／ 30 のまま。過去の器具のカタは `KataKRb` に固定。クグの網（KW-a ／ KW-b）とシガの連鎖の鞭（SW-a ／ SW-b）は版として残置（採否はポン）。

**第292期は盤面を1ビットも動かしていない——クグの糸玉（KB-a ／ KB-b）とカタの雷雲の上限なし（KR-∞）を版として測った（規定は KG-b ／ KR-b のまま・採否はポン）**（指示書は design/PHASE292_KUGU_SILKBALL_SPEC.md・報告は design/PHASE292_KUGU_SILKBALL.md）。`compare` は全 320 セル 0 件（全64行 100 / 88.0 / 89.2 / 83.3 / 82.6・主判定19行 100 / 82.5 / 89.1 / 82.4 / 79.7・歯止めとの差 +46.5pt・情報セル 83 ／ 30 のまま）。糸玉は盤面の駒の列の外の置物（`_silkBalls`）で、糸玉の無い戦は比較1つで従来どおり。ボスの格子で糸玉 × 上限なしの組だけが勇者を倒した（トウ・ゴルム・クグ・カタ・ツギ 0.5 → 93.5・R387）。

**第291期はクグを KG-b（糸 ＋ 導線）に規定化し（G9b）、試遊の準備をした**（指示書は design/PHASE291_PLAYTEST_PREP_SPEC.md・報告は design/PHASE291_PLAYTEST_PREP.md）。`compare` は全 320 セル 0 件（全64行 100 / 88.0 / 89.2 / 83.3 / 82.6・主判定19行 100 / 82.5 / 89.1 / 82.4 / 79.7・歯止めとの差 +46.5pt・情報セル 83 ／ 30 のまま）。過去の器具のクグは `KuguKG0` に固定。デモの波にボス規定形・精鋭（近衛 ／ 大隊）、プリセットに試遊の5行、表示専用の出来事4種を足した（盤面は不変・verbose の有無で 1,580 戦一致）。

**第290期はシガを SI-b（振りまくる）・カタを KR-b（雷雲が育ち続ける）に規定化した（A8b ／ K8b）**（指示書は design/PHASE290_SHOCK_SQUAD_SPEC.md・報告は design/PHASE290_SHOCK_SQUAD.md）。`compare` で動いたのはシガ ／ カタ在席の2行だけ——責め苦 第5波 87.0 → 89.0（第289期の SI-b の列と一致）、感電 第2波 62.0 → 67.5・第3波 80.5 → 82.5・第5波 86.5 → 87.5（同居は新しい値）。ほかの 62 行 310 セルは 0 件。全64行 100 / 88.0 / 89.2 / 83.3 / 82.6・主判定19行 100 / 82.5 / 89.1 / 82.4 / 79.7（不変）・情報セル 83 ／ 30（不変）。SI-c ／ KG-a ／ KG-b は版として残置（採否はポン）。

**第289期はシガを SG-a（蓄電）に規定化した（A7a）**（指示書は design/PHASE289_SHOCK_ATTACKERS_SPEC.md・報告は design/PHASE289_SHOCK_ATTACKERS.md）。`compare` で動いたのはシガ在席の2行だけ——責め苦 第2波 96.0 → 97.5・第5波 85.0 → 87.0、感電 第2波 59.5 → 62.0・第3波 79.5 → 80.5（第288期の SG-a の列と一致）。ほかの 62 行 310 セルは 0 件。全64行 100 / 88.0 / 89.2 / 83.3 / 82.5、主判定19行 100 / 82.5 / 89.1 / 82.4 / 79.7（不変・歯止めに +46.5）、情報セル 83 ／ 30。シガの割り込み SI-a ／ SI-b とカタの雷雲 KR-a ／ KR-b は測っただけ。

**第288期は盤面を1ビットも動かしていない——シガの蓄電の版 SG-a ／ SG-b ／ SG-c（＋参考 SG-c′）を測った（規定のシガは G3K のまま・採否はポン）**（指示書は design/PHASE288_SHIGA_CHARGE_SPEC.md・報告は design/PHASE288_SHIGA_CHARGE.md）。`compare` 64 行 320 セルは 0 件、全64行 100 / 87.9 / 89.2 / 83.3 / 82.5、主判定19行 100 / 82.5 / 89.1 / 82.4 / 79.7（歯止めに +46.5）、情報セル 83 ／ 30 は第287期のまま。版を差し替えた `shiga288 compare` ではシガのいない 305 セルが 0 件、シガ在席の2行が +0.9pt（全64行の第2波 87.9 → 88.0）。

**第287期はトウを T3（対称の粉・漏れあり）に規定化した（A6）**（指示書は design/PHASE287_SHOCK_AXIS_GRID_SPEC.md・報告は design/PHASE287_SHOCK_AXIS_GRID.md）。`compare` で動いたのはトウ在席の2行だけ——責め苦 第2波 100 → 96.0・第5波 91.0 → 85.0、毒+耐久 第5波 100 → 99.5（第286期の T3 の列と一致）。ほかの 62 行 310 セルは 0 件。全64行 100 / 87.9 / 89.2 / 83.3 / 82.5、主判定19行 100 / 82.5 / 89.1 / 82.4 / 79.7（不変・歯止めに +46.5）。感電軸の台探索（`shock287`）は器具だけで盤面を動かしていない。

**第286期はミサを M-b（羽の連射・乱射した羽は失う）に規定化した（A5b）**（指示書は design/PHASE286_TOU_SPREAD_SPEC.md・報告は design/PHASE286_TOU_SPREAD.md）。`compare` で動いたのはミサ在席の3行だけ——見境 第5波 93.0 → 97.0、標経済 第2波 1.0 → 0.5・第5波 93.5 → 95.0（第285期の M-b の列と一致）。ほかの 61 行 305 セルは 0 件。全64行 100 / 88.0 / 89.2 / 83.3 / 82.6（第5波 82.5 → 82.6）、主判定19行 100 / 82.5 / 89.1 / 82.4 / 79.7（不変・歯止めに +46.5）、情報セル 全64行 81 ／ 主判定 29。トウの対称の粉 T3 ／ T3n は測っただけで、規定のトウは T0 のまま。

**第285期は盤面を1ビットも動かしていない——止めのトメ → 見境なしのミサ（改名）と、羽の連射の版 M-a ／ M-b の測定（規定は T1n のまま）**（指示書は design/PHASE285_MISA_FEATHERS_SPEC.md・報告は design/PHASE285_MISA_FEATHERS.md）。`compare` 64 行 320 セルは行名（見境 ／ 見境改 ／ 標経済 (ヒサ×ザン×ミサ)）を除いて 0 件、全64行・主判定19行・情報セルは第283期のまま。版を差し替えた `misa285 compare` では M-a ／ M-b ともミサのいない 305 セルが 0 件、全64行の第5波が 82.4 ／ 82.6、主判定19行と情報セル 81 は不変。`CLAUDE.md` を 42,146 B に圧縮した（規約の全文は design/CONVENTIONS_G.md）。

**第284期は盤面を1ビットも動かしていない——精鋭波（素の構成 × HP 1000% ／ 攻 300%）を評価軸として正式化した（A4）**（指示書は design/PHASE284_ELITE_WAVE_SPEC.md）。`compare` 64 行 320 セルは 0 件、全64行・主判定19行・情報セルは第283期のまま。`docs/elite.md`（精鋭・五 ／ 九 × 64 行 × seed 0..199）を標準の生成物に足した。本編第5波との r 0.418 ／ 0.364、0% を離れた行が 13 軸、打ち切りはほぼ 0（負けは序盤の全滅）——経緯は design/PHASE284_ELITE_WAVE.md

**残り枠は 0。ロスターは第103期に 52 枚で確定した**（上限は 52 ＝ トランプ1組）。
**第108期に初めて入れ替えが起きた**——`UnitCatalog.All` から **ハリ（縫い）を外し、トモ（尾灯）を入れた**。
**枚数は 52 のまま**（ソラ・カリ・トメ・ヒヨ・ソム・**トモ**を含む）。
**第139期が2度目の入れ替え**——**エグ（抉り）を外し、ガレ（礫）を入れた。枚数は 52 のまま。**
**第179期が3度目の入れ替え**——**キリ（裂き）を外し、スス（拾い屋）を入れた。枚数は 52 のまま。**
**第188期が4度目の入れ替え**——**ナタ（断ち）を外し、カタ（触媒・起爆）を入れた。枚数は 52 のまま。**
傷軸を畳む方針（エグ → キリ → ナタ）の最後の1枚で、**ナタは `Presets` に残る**（`刻み×断ち` の1行）ので盤面は動かない。
**第204期のノノ → リリは入れ替えではなく転生**（`All` の同じ位置・枚数は 52 のまま）——ただし**転生で初めて `Id` と `UnitCatalog` のフィールド名まで変えた**
（`"nono"` → `"lili"`・`Presets` の行名 `耐久 (ガルド×ノノ)` → `耐久 (ガルド×リリ)` ほか1行）。旧ノノは `UnitCatalog.Nono` に対照として残り、
**`All` にも `Retired` にも居ない**（逆位・まどろみと同じ扱い）ので、**`"nono"` を `ById` / `Everyone` で引く診断は落ちる**——`BattleSim` の 38 ファイルは `"lili"` に置き換えた。
**第207期のナラ → ツギも同じ形の転生**（`"nara"` → `"tsugi"`・`UnitCatalog.Tsugi`・`Presets` の行名 `置き去り×…` の3行 → `継ぎ当て×…`）。旧ナラは `UnitCatalog.Nara` に対照として残り、`BattleSim` の 19 ファイルを置き換えた。
根拠はポンの駒別評価（✕「もういらない」）。**`Presets` は1行も触っていない**ので
キリは `compare` 2 行に残り、**盤面は1ビットも動かない**（`compare` 305 セル 0 件）。
根拠は第119期のプラス値（線 +1.5 に届かない3体の1つ・**+0.66**）と、その代金の救済が
第103期に 52枚中 49 位（−8.23）で否定されていること。**ただし第119期の3分そのものはエグを「転生」に置いている**
（最良の相乗 +5.59 が線 +5.0 の内側）——**器具の総合判定とは逆を向いていることを消さない。**
**覆すときの根拠はプラス値ではなく相乗の側にある。**
**以後、新しい駒を足すなら既存の1枚を落とすことになる**——落とす候補の判定器具は
第82期の健康診断（`checkup`）で、**第119期に 52 枚で回し直した**（`checkup runp` / `run51`）。
**残す 34 / 転生 15 / 差し替え 2 / 別扱い 1** で、**差し替え候補（ハネ・ノノ）は 2 体とも拒否権1 に当たる**
——**切れる駒は 52 枚でも 0 体。** 第82期の「どちらの台を正とするか」は**ドラフト台を正**と決めたが、
**それでは詰まりは解けない**（拒否権1 は「もう一方の台で残す側なら切らない」なので、正をどちらに決めても両方の台を見ている）。
**測って棄却し、定義だけを対照として残置してある素材は4枚**——オゴ（第46期）・ゴウ（第49期）・
**ヌキ（第62〜64期に3度落ち、第64期で残置が確定した。再測定は提案しない）**・
**オノ（第79期。空白の地図から規則で選んで両方の台で測り、帰属 +1.2〜+1.5pt で線 +1.5 に届かず採らなかった）**
（`All` には載っていない）。
**火勢（`TraitId.Wildfire`・第133期）は駒ではなく札の残置**で、保持者は `UnitCatalog.All` に 0 枚。
**これに第108期の ハリ と第139期の エグ が加わって `All` の外は 6 枚**
（＋召喚専用の 背いた獣・胞子 ＝ `census` の実測で 8 行）
——**ハリだけは「棄却」ではなく「4期かけて救えずロスターから外した」**枚で、
`SutureTrait` / `SutureRule` / `SutureFireRule` は既定のまま残置してあるので診断は全部そのまま回る。
**交差帯（`Presets.Cross`）にだけ生き残っていたが、第111期に終端をノミへ差し替えて閉じた**
——行名は `傷×被弾 (カド×ノミ×ノノ)`。**ハリは `compare` 61 行にも交差帯 12 行にも1行も無い。**
**エグはこれと違って `Presets` に残っている**——`compare` 5 行（うち2行は埋め草）と交差帯 1 行。
**`All` は「編成に選べる 52 枚」の定義であって `Presets` が参照できる集合ではない**（第108期）ので、
**差し替えだけでは盤面は1ビットも動かない**（第139期に 305 セル全文一致で検算）。
**ただし `All` を回す診断は落ちる**——`grade2 stock` が `The given key 'egu' was not present` で死んだ。
**駒を `All` から外す作業には、`All` を辞書のキーに使っている診断の一覧を添えること。**
**第48期の「残り 5 / 分母 47」は古い**——第50期にソラ、第52期にカリ、第53期にトメ、第103期にソムが入った。
**背かれのソムは通貨を1つも書かない**（撃破は 11 本のキーに無い）ので、**通貨の空白は1つも埋めていない。**
**尾灯のトモは強化の書き手**（`WhetRoute.Taillight`）。空白（IdleTurn）は埋めていない。

**第116期に搭載した**——`UnitCatalog.Ban` の `Traits` に `TraitId.Overload` を足し、
`ReaderRule.Default` を 0 → **5**（`ReaderRule.Adopted`）にした。**engine に足したのは
巻き込みの計数1行（`UnitTally.ReaderSplash`）だけ**で、判定は特性の中にある。
**第115期は盤面を1ビットも動かしていない**（採る判定だけを出して残置した）。

**第138期は盤面を1ビットも動かしていない**——礫のガレ（`UnitCatalog.Gare`・`TraitId.Shrapnel`・
`ShrapnelRule.Default = (3, 100)`）を**採用したが `UnitCatalog.All` には入れていない**
（上限 52 は第103期に確定しており、**差し替え先を決めるのは次期**）。
**`Presets` にも1行も足していない**ので、`compare` 305 セルは `docs/balance.md` と 0 件差分、
**`compare` 61行 ＋ 交差帯 12行 の 365 セルは `ShrapnelRule` を `M = 2` と `M = 8` に振っても 0 件差分**。
`docs/` で動いたのは **`rules.md`（ノブ1本 ＝ `ShrapnelRule`）**と
**`units.md`（`Shrapnel` の1行）**だけで、`audit` は「ずれているファイル 0 件」。
**破片の在庫の走査は `ShrapnelRule.ArmorCensus` に畳んである**——別の型（`ArmorRule`）にすると
`Run` の引数が2本増えて **`compare` がスタックを踏み抜く**（上の一般則）。
**次期の点灯確認に使う回帰値: `ShrapnelFoeTargets` ＝ 4台とも 0 件**
（敵に破片を書く経路が盤面に1本も無いため。§7-1 の対称ルールを入れるとここが点く）。

**第137期は盤面を１ビットも動かしていない**（`ShatterRule` の既定は `Passive` / `SelfCostPerTurn = 0` で残置）ので、
下の数字は第136期のまま。`docs/` で動いたのは **`rules.md`（ノブ２本）**と
**`harm.md`（ヒビの行を足した）**だけで、`compare` 305 セルは 0 件差分。

**第141期も盤面を1ビットも動かしていない**（器具の期）。`BattleCore` で触ったのは `UnitCatalog.cs` だけ
——**`Retired`（`All` から外した駒 ＝ ハリ・エグ）と `Everyone`（`All ∪ Retired`）を足し、`ById` の引き先を `Everyone` にした**。
`All` の並びは1つも動かず、`docs/` 14 ファイルは**すべてバイト単位で一致**する。
第140期に黙って落ちていた診断 **19 本を、辞書のキーと `Id` の引きを `Everyone` にするだけで全部 exit 0 に戻した**
（飛ばし 0・差し替え 0。ただし `thorn` / `suture2` / `gauge` / `gather` / `soak` の 5 本はロスター配列が
列挙と添字を兼ねるのでロスターごと `Everyone` にした——54 枚。`draft` は母集団に居ない対象の行を「—」で出す）。
**全診断の exit 検査 `sweep`（`BattleSim/Sweep.cs`）を器具にした**——規約 (G17)。経緯は design/PHASE141_RETIRED.md。

**第140期は盤面を1ビットも動かしていない**（器具の期）。`BattleCore` は1行も触っておらず、
`docs/` 14 ファイルは**すべてバイト単位で一致**する（全文一致を求めない行は **0 行**
——`crossing.md` の「所要 N 秒」は第124期 段0 で既に外れている）。
触ったのは `BattleSim/Program.cs`（7モードの並列化）と `BattleSim/BattleSim.csproj`（ServerGC）だけで、
**`docs/` 全再生成が 1,010 → 263 秒**、**毎回回す3コマンド（`compare` ＋ `dump` ＋ `audit`）が
約 17 → 約 8 秒**になった。経緯は design/PHASE140_SPEED.md。

**第140〜142期は盤面を1ビットも動かしていない**（器具と速さの期）ので、下の数字は第139期のまま。
**第142期に `BattleSim/Program.cs` を 70,065 → 1,836 行へ割った**——モードは全部
`BattleSim/Modes/<名前>.cs` の `static class <名前>Diag` にあり、`Program.cs` に残るのは振り分けの1行だけ。
**`docs/` 14 ファイルのうち動いたのは `rules.md` の `測った診断` 列だけ**で、
`compare` 305 セルは 0 件差分。Release のビルドは **234 秒 → 7.5 秒**、Roslyn のピークは **22.0 → 1.10 GB**。

**第146期は盤面を1ビットも動かしていない**（`ConfusionRule` の既定は `Active = false` で残置）ので、下の数字は第144期のまま。
`docs/` で動いたのは **`rules.md`（ノブ1本 ＝ `ConfusionRule`）**と
**`watch.md`（盲点表——`BattleEventKind` に `Stun`・`StatusKeys` に `Confused`）**だけで、
`compare` 305 セルは 0 件差分。**`watch.md` は第145期の再生成漏れも直した**（`Stagger` の行が落ちていた）。
段0 で**痺れを台本に載せた**（`BattleEventKind.Stun`・表示専用）——**付与側は `NoteStatusGain` の1箇所**に置いた
（`StatusKeys.Stun` を書く箇所は `Traits.cs` に7つ＋業の引き取りがあるが、全部 `SetCounter` を通る。
書き手も `Mark.Owner` から取れる）。

**第150期も盤面を1ビットも動かしていない**（標の軸を診る測定の期。足したのは**計数専用の `MarkLedger`** だけで、**`Run` の引数は1本も増やしていない**）ので、下の数字は第148期のまま。`docs/` で動いたのは **`rules.md` の `測った診断` 列だけ**（`mark` が `DivertRule` / `GoadRule` / `FinisherRule` / `HasteRule` の利用者として付いた 8 行。**既定値の列は1つも動いていない** ＝ 規約 (G8) の必須3）で、**他の 13 ファイルはバイト単位で一致**、`compare` 305 セルは 0 件差分。
**第149期は盤面を1ビットも動かしていない**（`HasteRule` の既定は `HastePick.None` で残置）ので、下の数字は第148期のまま。
`docs/` で動いたのは **`rules.md`（ノブ1本 ＝ `HasteRule`）**だけで、`compare` 305 セルは 0 件差分。
**engine で触ったのは `order` が `.ToList()` で確定した後の1ブロックだけ**
——`speedGroups` にも `Shuffle` にも触らないので**乱数列が規則の有無に依らない**（これが 305 セル 0 件の根拠）。

**第283期は `compare` を動かした——ポンの判断（第282期の案 A2）で規定のトメを T1n（消費の廃止）にした**（指示書は design/PHASE283_BOSS_MARK_SQUAD_SPEC.md）。動いたのはトメ在席の2行だけ: 止め 第5波 93.5 → 93.0、標経済 第4波 99.0 → 100・第5波 92.5 → 93.5（ほかの 62 行 310 セルは 0 件）。全64行 100 / 88.0 / 89.2 / 83.3 / 82.5（小数1桁では動かない）、主判定19行は動かない（100 / 82.5 / 89.1 / 82.4 / 79.7・余裕 +46.5pt）、情報セル 81 ／ 29（標経済 第4波が 100 に張り付いて 1 減った）。T1 は `TomeT1` が明示的に持つ（対照）。ボスの標台の格子（ヒーラー ≦ 1）で 2,636 台が爪痕由来で割り、ヒーラー 0 枚でも 277 台——経緯は design/PHASE283_BOSS_MARK_SQUAD.md

**第282期は `compare` を動かした——ポンの判断（第281期の案 A）で規定のトメを T1（炸裂・爪痕・乱射）にした**（指示書は design/PHASE282_TOME_NO_CONSUME_SPEC.md）。動いたのはトメ在席の2行だけ: 止め 第5波 96.0 → 93.5、標経済 19.0 / 100 / 97.0 → 1.0 / 99.0 / 92.5（ほかの 62 行 310 セルは 0 件）。全64行 100 / 88.0 / 89.2 / 83.3 / 82.5、主判定19行は動かない（100 / 82.5 / 89.1 / 82.4 / 79.7・余裕 +46.5pt）、情報セル 82 ／ 29。旧トメは `TomeT0`、旧トメを測る器具 3 本（finisher ／ mark184 ／ escale）を固定（出力一致）。消費廃止の版 T1n は本編で T1 と ±1pt（採否はポン）、ボスの新台（ドハ壁）で爪痕 626 → 1,400——経緯は design/PHASE282_TOME_NO_CONSUME.md

**第281期は `compare` に 64 行目 `標経済 (ヒサ×ザン×トメ)` を足した（既存 63 行の 315 セルは 0 件）——トメの転生（転生段の4駒目）の版を測っただけで、規定のトメは T0 のまま**（指示書は design/PHASE281_TOME_REBIRTH_SPEC.md）。全64行 100 / 88.3 / 89.2 / 83.3 / 82.6、主判定19行は 100 / 82.5 / 89.1 / 82.4 / 79.7 のまま（余裕 +46.5pt）、情報セル 全64行 81 ／ 主判定 29（64 行目は 2）。版 T1（炸裂 ＝ 攻 × 層 × 2・爪痕・乱射）は在席3行で 止め −0.6 ／ 止め改 0.0 ／ 標経済 −5.9pt（第2波 19.0 → 1.0・粛でザンが止まると乱射ばかり）、T2（溜め2 → 炸裂）は −8.6 ／ 0.0 ／ −14.1pt。ボスは全版 0%——律速は「爪痕の速さ × 寿命」の積（倍率 16 × 寿命 1 ／ 8 × 2 ／ 4 × 5 ／ 2 × 10 が境目）——経緯は design/PHASE281_TOME_REBIRTH.md

**第280期は盤面を1ビットも動かしていない——sweep 現役網の白紙選定（加点方式）＋ 夜間 full の運用化（整備の期）**（指示書は design/PHASE280_SWEEP_REBUILD_SPEC.md）。sweep が回すのは現役網 57 本（`SweepDiag.Active`・11.2 分）だけになり、第279期の full のほかの 704 本は凍結庫（G6・封印は第279期の full の指紋）。夜間は `sweep nightly` ／ `tools/sweep_nightly.ps1`（朝のサマリ `.sweep/nightly/<日付>.md`）。現役網の指紋は 57 本とも第279期と一致——経緯は design/PHASE280_SWEEP_REBUILD.md

**第279期は盤面を1ビットも動かしていない——凍結庫の実施 ＋ トウの転生（版を測っただけ・規定は T0 のまま）**（指示書は design/PHASE279_TOU_REBIRTH_SPEC.md）。sweep の一覧から 77 本を外した（凍結 70・audit が正の docs 生成器 2・煙試験に置き換えた relic 5）。凍結後の full は 761 本・178.2 分・異常終了 0・上限 0（上限 150 秒）。封印を取るために完走させた G4 の 6 本が異常終了した（90 秒で切っていたので見えなかった・R373）。トウは帯電の粉の T1（漏れあり）／ T2（漏れなし）を測り、T1 はシガ・感電の台で −19〜−30pt（漏れが味方の中で連鎖する）、T2 は T0 並み。`compare` ／ 主判定 ／ 情報セルは 0 件——経緯は design/PHASE279_TOU_REBIRTH.md と design/SWEEP_FREEZER.md

**第278期は盤面を1ビットも動かしていない——sweep の応答改善（整備の期）**（指示書は design/PHASE278_SWEEP_SPEEDUP_SPEC.md）。変えたのは `BattleSim/Sweep.cs` だけ（指紋照合・`fast` ／ `full`・並列は早見用）。`compare` ／ docs/ は 0 件。転生の期の full は 286 分のままで、短縮の残りは凍結（候補 78 本・ポン）——経緯は design/PHASE278_SWEEP_SPEEDUP.md

**第277期は `compare` を動かした——ノミの転生（転生段の2駒目）。ポンの判断で規定のノミを N1 にし、63 行目 `燃焼×刻み (ボルグ×ホタ×ノミ)` を足した（ノミを含まない 56 行の 280 セルは 0 件）**（指示書は design/PHASE277_NOMI_REBIRTH_SPEC.md）。
豆鉄砲（攻撃力を 1 点 × 攻撃力の回数の連撃に変える・札 `Pellet`）を `UnitCatalog.NomiN1`（刻みは一振りに1回）／ `NomiN2`（1発ごとに刻む）に置き、旧の受け皿 `NomiN0` も先に置いた。
N1 はノミ在席 6 行で +5.0 ／ +2.4 ／ +4.9 ／ +2.6 ／ +0.3 ／ −0.3pt（第2〜5波平均）、燃焼の検証行で被弾の燃焼の起爆 6.9 倍・W3 0 → 60%。N2 は在席全行が第2〜5波 100%（採らず残置）。
全63行 100 / 89.3 / 89.0 / 83.0 / 82.4、主判定19行 100 / 82.5 / 88.8 / 82.4 / 79.5 → 100 / 82.5 / 89.1 / 82.4 / 79.7（歯止めの余裕 +46.5pt）、情報セル 79 ／ 29 のまま。63 行目は全波 100%（燃焼軸は全席で飽和）——経緯は design/PHASE277_NOMI_REBIRTH.md

**第276期は `compare` に1行足した（61 → 62 行・既存 61 行の 305 セルは 0 件）——ソムの転生（転生段の1駒目）**（指示書は design/PHASE276_SOM_REBIRTH_SPEC.md）。
規定のソムを S1x（喚ばれた餌が雷を纏って立ち、纏った餌にはカタの雷が落ちない・`BetrayedShockNoThunder`）にし、旧ソムは `UnitCatalog.SomS0` に固定した（旧ソムを使う過去の器具も固定・出力が前後で一致）。
62 行目は `感電 (シガ×カタ×ソム)`（ポンの雷の席の中央 ベニ → ソム）で **100 / 59.5 / 79.5 / 100 / 86.5**。全62行は 100 / 89.2 / 88.4 / 82.5 / 81.8（既存 61 行は 100 / 89.7 / 88.5 / 82.3 / 81.7 のまま）、情報セル 76 → 79。主判定19行・歯止めは動かない。
指示書どおりの S1 はカタの雷に餌を吸われて裏目（行 A −4.5pt）、S2 の伸びは餌ではなく敵の前列への感電の書き込み（S2′ 対照）。帯電の足の再測は 0 件（動かす供給が無い）。R368 を登録——経緯は design/PHASE276_SOM_REBIRTH.md

**第275期は盤面を1ビットも動かしていない——本線を転生段へ切り替え、ロスターの棚卸しと需要の対応表を作った**（指示書は design/PHASE275_ROSTER_INVENTORY_SPEC.md）。転生は需要駆動（確定した穴に籍だけの駒を転生させる・1期に1駒）。第177期の駒別評価の原表はリポジトリに無いので、母集団は第178期以降に手が入っていない 19 枚（＋半着手 3）で作り、旧評価の欄はポンが埋める。在席 0 はソムだけ。需要は 7 つで、`Armor` の読み手 0（TURN_SLOT_PLAN）は今のコードと食い違う。R367 を登録——経緯は design/PHASE275_ROSTER_INVENTORY.md

**第274期は盤面を1ビットも動かしていない——測定なし・記録のみで、レリック段（第270〜274期）を締めた**（指示書は design/PHASE274_RELIC_CLOSE_SPEC.md）。第273期の判定の反映（ポンの決定）: 帯電の足は残置・「供給待ち」（`compare` にカタの行が無い・感電軸の行が立ったら再測）、毒を招くは残置・読み手をヴィオに訂正（第273期のゴミの × は書き換えない）、ゴルムの溢れ 10 件は橋に数えず「発見」として別分類（除いた後の橋は回復 2・毒 3 の 5 件で線は通過）、ゴルム × 溢れの刃 × 弾性を外れ値監視に追加。`RELIC_MEASURES.md` に区分と分類を足した。まとめは design/RELIC_SUMMARY.md、引き継ぎは design/HANDOFF_AFTER_RELIC.md——経緯は design/PHASE274_RELIC_CLOSE.md

**第273期は盤面を1ビットも動かしていない——レリックを機構として採用し、札を5枚足した**（指示書は design/PHASE273_RELIC_ADOPT_EXPAND_SPEC.md）。採用はポンの決定（個性の保存を札種で分け、変換は符号反転の成立で測る＝結果を見た後の物差しの変更として記録・第272期の判定は書き換えない）。物差しの確定版は design/RELIC_MEASURES.md。新札は帯電の足・押し毒・溢れの刃・勢い余り・毒を招く（`RelicCatalog.Added273`・engine は `Heal` と `Poison` に1行ずつ・保持者がいなければ比較1つで抜ける）。`relic expand`（61 行 × 12 枚 × 枠5 × 本編4波・seed 600..799 ／ 800..999）: 新札で固有の勝者 3 ／ 5 枚・橋 15 件・個性 98 ／ 98・身を固めるの符号反転は成立、毒を招く × ベニのゴミだけ ×。回帰は既存4本・第271期 `relic grid`・第272期 `relic rejudge` が出力一致。経緯は design/PHASE273_RELIC_EXPAND.md

**第272期は盤面を1ビットも動かしていない——レリックを再判定し、事前の線では個性の保存の1つだけが下限に届かなかった**（指示書は design/PHASE272_RELIC_REJUDGE_SPEC.md）。分母を本編第2〜5波の素が負けるセル（帯A seed 200..399 で 86 セル・34 行）に置き直し、火付けの矢の弾数制（`RelicFireArrow3` ／ `RelicFireArrow5`・`RelicCatalog.Versions`）を足した。`relic rejudge`: G1 で固有の勝者 25 行（火付けの矢以外 20 行）・混成の成立 73 件・ウツ × 萎える心は再現・個性の保存 109 ／ 112（×3 件はすべて身を固める）。弾数制では火付けの矢の最大の上げが +100 → +94pt にしか下がらない。回帰は既存4本と第271期の `relic grid` が出力一致。経緯は design/PHASE272_RELIC_REJUDGE.md

**第271期は盤面を1ビットも動かしていない——レリックの本判定で、機構として採用しなかった**（指示書は design/PHASE271_RELIC_JUDGE_SPEC.md）。`relic grid`（`compare` 61 行 × 札7枚 × 枠5・部隊に1枚 × ボス規定形 ＋ 本編第2〜5波・seed 0..199）で四つの物差しを測り、固有の勝者（ボス）0 行・混成率 0 波・ゴミの成立 1 ／ 2 組（ウツ × 萎える心）・個性の保存は該当なし——下限を全部は超えなかった。素の版の本編 244 セルは `docs/balance.md` と全一致。参考に本編の波へ同じ手続きを当てると固有の勝者は 6 行（火付けの矢 10 ／ 11・個性は 11 ／ 11 保存）。経緯は design/PHASE271_RELIC_JUDGE.md

**第270期は盤面を1ビットも動かしていない——レリックの器と最初の札7枚を足した**（指示書は design/PHASE270_RELIC_FOUNDATION_SPEC.md）。器は `Formation.SetRelic`（枠ごとに1枚）で、`Materialize` が札を `UnitState.Traits` の末尾に足す（`UnitDef` は書き換えない）。札は `RelicCatalog`（BattleCore/Relics.cs）の7枚——繋ぎ4（軋む足・火付けの矢・毒の足跡・弾性＝既存の `Spring`）・ゴミ2（萎える心・痺れる足）・変換1（身を固める）。レリック無しの `compare` 305 セル・`bosswave run` ／ `compare`・`checkwave run` は変更前の HEAD と出力一致、`relic check` 10 項目すべて ○。気配の確認（`relic sweep`）では火付けの矢 × 毒の台（ガルド）が勝率 45 → 100%（燃焼の脆さと被弾の燃焼が毒の隊の手数に乗る）。経緯は design/PHASE270_RELIC_FOUNDATION.md

**第269期は盤面を1ビットも動かしていない——ボスの規定形を確定し、第265〜269期を閉じた**（指示書は design/PHASE269_BOSS_ADOPT_SPEC.md）。規定形は `EnemyCatalog.BossRegular`（1体・中央・全体・HP 3,000・攻 12・速 14・天井 +11・動じない・自前の回復 40%・蝕み N=37）で、`Stages` には載せていない。`bosswave run` を規定形に差し替え（第265期の `run` ／ `check` は `run265` ／ `check265`）、`bosswave compare` で `compare` の全 61 行を当てた——100% 5 行・0% 52 行・平均 11.2%。ノブを1つ緩めた参考（HP 1,500 ／ 天井 +4 ／ 回復なし）でも 0% は 47 ／ 52 ／ 44 行。`compare` 305 セル 0 件・`bosswave check` 53 項目すべて ○。まとめは design/BOSS_SUMMARY.md、引き継ぎは design/HANDOFF_AFTER_BOSS.md——経緯は design/PHASE269_BOSS_ADOPT.md

**第268期は盤面を1ビットも動かしていない——勇者の規定形を D-40 で確定し、毒の解答「蝕み」を2版（N=18 ／ 37）測った。指示書の4条件すべて ○**（指示書は design/PHASE268_BOSS_VENOM_TAX_SPEC.md）。札 2 枚（`VenomTaxHalf` ／ `VenomTaxSeal`）を足し、`BossMendTrait` が回復の量を決めた直後に「毒の層 × N」を引く（下限 0・層は消費しない）。N は Phase 0 の層の実測（毒の2台は T3 で 33〜40 層・上限も減衰も無い）から「T3 で回復ゼロ」＝ 37・「T3 で半減」＝ 18 に決めた。毒 0 → 7.0 ／ 45.0%・毒+ベニ+ラウ 0 → 64.0 ／ 87.0%・雷 T5.7 → T5.2・混ぜ T6.2 → T4.5 ／ T4.3（ベニの開戦の澱みで混ぜも毒を書く）・燃焼2・移動は不変。`compare` 305 セル 0 件・`checkwave` ／ `bosswave` の再現は全行一致・`check268` 8 / 8——経緯は design/PHASE268_BOSS_VENOM_TAX.md

**第267期は盤面を1ビットも動かしていない——動じないに戻し、回復を癒し手に預けて勇者が癒し手への単体を庇う形を2版（75 ／ 100）測り、採らなかった**（指示書は design/PHASE267_BOSS_GUARDED_HEALER_SPEC.md）。札 2 枚（`HeroShield75` ／ `HeroShield100`）と engine の1段（`SelectTargetChain`・殉教の直後・列を問わず癒し手だけを守る・育たない）を足した。庇いが働く席は前1 だけ（`guard0`）。毒は刻みで癒し手を割り（T3〜5・刻み 80〜100%）、毒 0 → 100%・毒+ベニ+ラウ 0 → 31〜50.5%。ほかの台は範囲で癒し手を T1〜2 に割り、回復の無い勇者を D-40 より 1.6〜2.3T 早く倒す（条件3 ×）。癒し手を ×2〜×8 にすると毒+ベニ+ラウが先に 0% へ落ちる。`compare` 305 セル 0 件・`checkwave` ／ `bosswave` の再現は全行一致・`check267` 9 / 9——経緯は design/PHASE267_BOSS_GUARDED_HEALER.md

**第266期は盤面を1ビットも動かしていない——勇者1体に戻し、動じないを「不屈」に替えて3版（N = 0 ／ 11 ／ 22）を測り、棄却した**（指示書は design/PHASE266_BOSS_INDOMITABLE_SPEC.md）。札 4 枚（`BossMend40`・`Indomitable0/11/22`）と `Trait.TaxesControl` ／ `OnControlGained`（`SetCounter` で手番を奪う状態が上がったときに知らせる）を足した。移動・混ぜは勇者を毎ターン転ばせ続け（転倒 8.1 ／ 6.3 回・振れた手番 11.1 ／ 14.4%）、積んだ攻撃力（N=22 で +177 ／ +139）が一度も払われず、3版で全指標が同一。勾配は雷だけ。完全無効（D-40）のほうが移動に厳しい（全員生存 80.5%）。`compare` 305 セル 0 件・`checkwave` ／ `bosswave` の再現は全行一致・`check266` 15 / 15——経緯は design/PHASE266_BOSS_INDOMITABLE.md

**第265期は盤面を1ビットも動かしていない——本編ボス波「勇者パーティー」を2版（H-制御税 ／ H-回復税）測り、2版とも棄却した**（指示書は design/PHASE265_BOSS_WAVE_SPEC.md）。札 3 枚（`HeroCrest` 勇者の印・`HeroWard` 支え・`HeroMend` 癒し手）と `Trait.BlocksControlNow`（第261期の動じないの入口に「いま塞いでいるか」の1段）を足し、敵 3 体と2版を `EnemyCatalog.BossStages` に置いた（`Stages` には載せていない——`Stage` は5枠の `Formation` で ○後2 を表せない）。7台すべてが取り巻きを T1〜3 に「後1 → ○後2 → 勇者」の順で割り、割る順序が軸で分かれなかった（指示書 §4 の第1条件 ×）。取り巻きを ×8 にしても同じ。取り巻きが落ちると勇者は回復も動じないも失うので、2版とも B3-桁 よりずっと易しい（毒 0 → 100%・移動 82 → 100%）。`compare` 305 セル 0 件・`checkwave` の再現 7 本は全行一致・`bosswave check` 16 / 16——経緯は design/PHASE265_BOSS_WAVE.md

**第264期は盤面を1ビットも動かしていない——チェック波を連続量の物差しとして採用し、第260〜264期を閉じた**（指示書は design/PHASE264_CHECK_WAVE_ADOPT_SPEC.md）。新しい機構は無し。`checkwave run` を規定の組（ボス B3-桁 ／ 手数 W3-割合）×7台に、`ranks` を7台にした（第263期の6台の版は `run263` ／ `ranks263` で全行一致）。7台目は `checkwave poison` で選んだ「毒+ベニ+ラウ」——指示書の基準だけでは「毒→被弾強化 (グザ×ムド)」（ボルグ・セロ入り）が選ばれるので、ほかの軸の核を含まない行に絞った。新しい毒台は 400/300 の土台に 59.5% 勝つが（決着 T16.4 の長期戦）、連続量では手数・ボスとも最下位帯（回復を上回った窓 0%・出力 161・ボスは倒せない。ボスが入れた 1,140 の 74% を癒すが崩れる）。`compare` 305 セル 0 件・`checkwave check` 26 / 26。まとめは design/CHECK_WAVE_SUMMARY.md、引き継ぎは design/HANDOFF_AFTER_CHECK_WAVE.md——経緯は design/PHASE264_CHECK_WAVE_ADOPT.md

**第263期は盤面を1ビットも動かしていない——チェック波の物差しを勝率から連続量に替えた**（指示書は design/PHASE263_CHECK_WAVE4_SPEC.md）。札 2 枚（`BossRise11` 天井 +11・`CheckMendPct40` 回復を最大HPの 40%・保持者 0 枚）と器具 `checkwave ranks`（第260〜263期の全版の連続量の順位と逆転）・桁合わせ版 B3-桁 ／ W3-割合 を足した。`compare` 305 セル 0 件・`run260` ／ `run261` ／ `run262` が各期の `run` と全行一致・`checkwave check` 24 / 24。**主（連続量の順位の逆転 ≧ 1）は ○**——ボスの倒しT × 手数の物差しの 75 の組み合わせすべてで軸をまたぐ逆転が出て、燃焼（ボスで最速・手数の回復超過で T3-244 が最下位）と雷（ボスで中位・手数の出力が最大）は3期の版のどれでも反対に並ぶ。**従（勝率が 5〜95% に入る台 ≧ 3）は ×**——逆算した桁合わせ版で帯に入ったのは移動だけ（B3-桁 82.0%・W3-割合 14.5%）。混ぜと雷は入る量が増えたぶん回復も増え（R362）、燃焼は天井が効く前に倒す。指示書の「両方満たせば採用」には届かず、連続量の物差しを正式に採るかはポンの判断。予測 ○3 / △4 / ×1——経緯は design/PHASE263_CHECK_WAVE4.md

**第262期は盤面を1ビットも動かしていない——チェック波をもう一度作り直して、また棄却した（3期目）**（指示書は design/PHASE262_CHECK_WAVE3_SPEC.md）。engine・札は触らず、器具 `checkwave` に版を足しただけ: 手数チェックは第四波を 400/300 にして重装兵の体の癒し手（580/36/3・回復 50）を乗せた W2-50後 ／ W2-50奥（対照 W2-対照）、ボスは第261期の動じないボスを全体攻撃にした B2-全4 ／ B2-半4。`compare` 305 セル 0 件・`checkwave run260` ／ `run261` が各期の `run` と全行一致・`checkwave check` 22 / 22。第261期の「名目」が全体攻撃の命中の重みを数えていなかったので直した（単体の値は変わらない）。**中身のある結果は3つ**——**(1) 符号が逆になった台 0**: 毒は 400/300 の土台で 0%、ほかの5台は全版で 100%。**(2) 全体化で入る量は 2〜10 倍になったが、ほぼそのまま隊の回復で戻る**（差し引き 1戦で最大 52・燃焼と混ぜは回復のほうが多い・R361 の再発）。400/300 の癒し手も T2.7〜T4.8 に倒れる（6台の出力は 400/300 で窓あたり 640〜1,440 に上がる）。**(3) 倒しT の順は3期続けて 燃焼 ＜ 雷 ＜ 混ぜ ≈ 移動**で、移動は全体化で 10.5 → 8.0 に縮んだ（敵の手番に反応する手数）。器は3期で直り、残ったのは桁。予測 ○2 / △2 / ×4——経緯は design/PHASE262_CHECK_WAVE3.md

**第261期は盤面を1ビットも動かしていない——第260期のチェック波を作り直して、また棄却した**（指示書は design/PHASE261_CHECK_WAVE2_SPEC.md）。engine に足したのは「手番を奪う状態を受け付けない」入口だけ（`Trait.BlocksControl` → `UnitState.ControlProof` → `UnitState.SetCounter` が痺れ・転倒・組み付き・竦み・混乱を付けない・保持者がいなければ bool 1つで抜ける）で、札 `BossSteadfast`（動じない）の保持者はチェック波のボスだけ。癒し手の体を城塞の重装兵（145/12/3）にした W-30後 ／ W-50後 ／ W-50奥 と、動じないボス B-全4 ／ B-半4 ／ B-参500 を6台に当てた。`compare` 305 セル 0 件・`checkwave run260` が第260期の `run` と全行一致・`checkwave check` 20 / 20。**中身のある結果は3つ**——**(1) 符号が逆になった台 0**（勝率は第260期と同じ形）。**(2) 手番は直ったが量が足りない**: ボスが振った手番は 移動 0 → 91.7%・混ぜ 0 → 100%・雷 40.6 → 100% になったが、一撃は萎縮・澱み・毒の鈍り・庇い・破片で名目の 5〜50% しか入らない（1戦で雷 4.8・移動 116）。重装兵の体の癒し手も1窓で 146〜350 を受けて T1.3〜T4.0 に倒れる（R361 の再発）。**(3) 倒しT の順は2期続けて予測どおり**（燃焼 T3.0 ／ 3.5 ＜ 雷 T6.0 ＜ 混ぜ T8.8 ＜ 移動 T10.5）で、移動はボスが振れるほど早く倒す（T13.5 → T10.5）。予測 ○3 / △1 / ×4——経緯は design/PHASE261_CHECK_WAVE2.md

**第260期は盤面を1ビットも動かしていない——検証波を2本（手数チェック＝第四波の後3 を癒し手〈従軍司祭 40/9/8 ＋ 札1枚・ターン頭に自陣全員 +30 ／ +50〉に差し替えた T-30後 ／ T-50後、○後2 に置いた T-50奥 ／ 1ターン火力チェック＝的・一の形のボス〈HP 3,000・攻12・毎ターン全快 or 50%・攻撃力 +4 ／ +8/ターン〉の B-全4 ／ B-全8 ／ B-半4）作り、6台（燃焼 T3-244 ／ T3-255・移動・雷・毒・混ぜ-255）に当てて棄却した**（指示書は design/PHASE260_CHECK_WAVE_SPEC.md・器具は `checkwave`）。新しい札 6 枚（`CheckMend30/50` ／ `BossMendFull/Half` ／ `BossRise4/8`）は検証波の敵だけが持つ（保持者 0 枚）。`compare` 305 セル 0 件・第四波の `EnemyWave` 写しが元の第四波と台本 20,086 行で一致・`checkwave check` 15 / 15。**中身のある結果は3つ**——**(1) 符号が逆になった台 0**: 手数チェックは6台とも 100%（癒し手が T1〜T4 に全 3,600 戦で倒れる・○後2 も全体攻撃と連鎖で届く）、ボスは毒だけ 0%（自陣の毒で T6 に倒れ始める）でほか 100%。**(2) ボスは振れていない**——ハネの突き返しで毎ターン転び（移動・混ぜで振った手番 0%）、雷は感電で痺れる（40.6%）ので天井が一度も効かない（R361）。**(3) 撃破ターンは軸の順に割れた**（燃焼 T3〜3.5 ＜ 雷 T6 ＜ 混ぜ T9.2 ＜ 移動 T13.5）。段1 の棚卸しでは手数が最も多いのは雷（本編 31 発 ／ 窓）で、移動は1発が重い形（1発 31）。ボスの HP は初版 500 では全台が T2〜T6 に1窓で超えるので 3,000 に置いた。予測 ○3 / △2 / ×3——経緯は design/PHASE260_CHECK_WAVE.md

**第258期は規定を変えた（盤面は動かない）——第257期の W4（爆炎・敵上げ満）を規定のボルグに入れた**（ポンの判断・指示書は design/PHASE258_FOE_SURGE_ADOPT_SPEC.md・**測定は回していない**）。ボルグ ＋ `BlazeFoeSurgeMax`（爆炎で当たった敵だけ火勢を 4 に・味方は上げない）・`units.md` のボルグの文面に「爆炎で焼いた敵の火を、一気に青白まで燃え上がらせる」を足した。旧は `UnitCatalog.BorgW0`（`All` に入れない）で、**第254〜257期の器具（`blazesurge` / `burnhit` / `burnadopt` / `foesurge` と `giftorder check`）は旧に固定した**。`compare` は 305 セル 0 件（`docs/` のほかの生成物はボルグのいる行の残存・決着T・活動量などが小数で動いた——爆炎・独りで敵上げが働くため）。燃焼の器具の自己検査 21 本・台本（digest 21 本・`shockdigest` 17 モード）が規定化の前後で全文一致（`foesurge check` の「保持者 0 枚」の1項目だけ期待を「敵上げ満 1 枚」に直した・28 / 28）。`CODEX_BRIEF_FIRE.md` §15 を「規定」に・§8 のチェックリストを今の規定に、`FIRE_AXIS_SUMMARY.md` に第257〜258期——経緯は design/PHASE258_FOE_SURGE_ADOPT.md

**第257期は盤面を1ビットも動かしていない——爆炎で当たった敵だけの火勢を上げる版（W2 敵上げ2 ＝ +2 ／ W4 敵上げ満 ＝ 4 に）を札2枚（`BlazeFoeSurge2` / `BlazeFoeSurgeMax`・保持者 0 枚）で足し、第254期の上げ（ref・敵と味方）と並べた（線は置かない・規定は第256期のまま）**（指示書は design/PHASE257_FOE_SURGE_SPEC.md）。W0 の台本 834,087 行・ref・`blazesurge digest V0/V2/V4`・`compare` が実装の前後で全行一致・`foesurge check` 27 / 27。**燃焼の規則は今の規定（被弾の燃焼 H-分担）で測った**（`Pre256` に固定しない初めての燃焼の器具）。**いちばん中身のある結果は3つ**——**(1) 勝率と全員生存は 5 台 × 全波 × 全倍率で1セルも動かない**（決着T だけ本編 400/300 で 0.00〜0.16・第五波で最大 0.53 短い）。**(2) 「火薬庫」の絵は本編の長い波で出る**——爆炎の次の周回に火勢4 の敵が 2〜3 倍（T3-244 で 0.95 → 2.71）・延焼 +0.4〜+1.3/戦・爆炎の後の被弾の燃焼 +13〜+29%（雷＋ボルグは W0 で1度も無かった延焼が 1.27/戦）。ただし伸びた燃焼は直の一撃と置き換わり、手数の駒（ノミ・ヨミ・ハネ）もホタも合計は伸びない（伸びたのは雷のカタだけ・R292 の再発）。九体の波は爆炎の生き残りがその周回で倒れ、的・一は5台すべて W0 ＝ W2 ＝ W4（的は爆炎の前に既に火勢4 か、爆炎そのもので 4 に育つ・R277 の再発）。**(3) 敵上げ2 と敵上げ満はほぼ同じ**——爆炎の一撃そのものが、燃えていた敵を手番の枠の出口で +1 育てる（W0 で 1 爆炎あたり 1.9〜5.0 体）ので、敵上げ2 でも燃えていた敵は全部 4 に揃う。差は爆炎で初めて点いた敵（3 対 4）だけ（R360）。推しは見た目が揃う敵上げ満。予測 ○3 / △1 / ×2——経緯は design/PHASE257_FOE_SURGE.md

**第256期は規定を変えた——被弾の燃焼 H-分担（燃えている駒は殴られるたびに燃焼 6 × 火勢・ターン頭の刻みは 6 × 1）を `EmberRule.Default` の規則にし（札の持ち主は要らない・ポンの判断・線は置かない）、セロの状態の矢を外した**（指示書は design/PHASE256_BURN_HIT_ADOPT_SPEC.md）。`compare` で動いたのは**ゾトの死軸の 8 行・24 セルだけ**（第255期の H-分担 の表と同じ・`死の連鎖+後備え` 第四波 80.5 → 18.5 ほか・死軸の落ち込みは受け入れ・別途テコ入れ）、**セロの矢は 0 セル**（12 行のうち4行で撃たれていたが天井）。第233〜255期の燃焼の器具は `EmberRule.Pre256` に固定し、台本 29 本・自己検査 19 本が規定化の前と全行一致。`burnadopt check` 12 / 12（規定 ＝ 第255期の H-分担 で 500 / 500 戦一致）。**T3-238 でドハが落ちやすい理由**（32.9 → 37.8%）は、指示書の疑い（肩代わりが変換の前の燃焼を取る）が帳簿で 0.00/戦と外れ、**ドハの被ダメの 75% が肩代わりの中継で、中継は被弾の燃焼の対象外**——燃えているドハはターン頭の回復（6 × 火勢 → 6）だけを失い、回復 71.8 → 54.0/戦（R359）。直す案（中継でも燃え上がる ／ 味方だけターン頭を戻す ／ そのまま）は報告に書いてポンの判断に残した——経緯は design/PHASE256_BURN_HIT_ADOPT.md

**第255期は盤面を1ビットも動かしていない——燃えている駒が殴られるたびに燃え上がる「被弾の燃焼」を札4枚（保持者 0 枚）で足し、版 H0 ／ H-足す ／ H-分担 ／ H-分担1 ／ H-敵だけ を並べた（線は置かない・規定は第254期のまま）**（指示書は design/PHASE255_BURN_ON_HIT_SPEC.md）。燃焼の台本 29 本が engine を触る前と全行一致・`compare` 0 セル（規定）・`burnhit check` 32 / 32・`docs/` は `units.md` の札の表 5 行。**いちばん中身のある結果は3つ**——**(1) 敵に入る燃焼は H0 の刻みの 2.1〜2.7 倍・その 7〜9 割が被弾の燃焼になったが、勝ち負けはほとんど動かない**（H-敵だけ は勝率・全員生存が H0 と ±1pt で決着T だけ −0.2〜−0.5・R358）。**(2) 勝ち負けを動かしたのは味方の側**——燃えている味方が殴られて受ける燃焼はヒヨの火の変換・ボルグとホタの火の癒しでほぼ全部回復に化け（69〜118/戦）、段1 の1位のドルガ・ノミ（H0 では 466 位）は九/新兵 400/300 の全員生存 3.0% → 97.0%（敵だけなら 34.0%）。**(3) 代金はゾトの死軸に出る**——`compare` で動いた 8 行は全部死軸で全部下がり（`死の連鎖+後備え` 第四波 80.5 → 18.5）、敵だけなら逆に上がる（R324 の再発）。手数の駒は混ぜ（ボルグ・ヒヨ ＋ 3枠）の段1 で上位10 の枠 4/30 → 13/30（1位はヨミ・ハネ・ベニ）、T3 では刻みのノミが 9 組を取った（段1 は天井・R276 の再発）。H-足す ≒ H-分担、H-分担1 は H-分担 と ±0.1pt。推しは H-分担。予測 ○4 / △4——経緯は design/PHASE255_BURN_ON_HIT.md

**第254期は盤面を1ビットも動かしていない——爆炎で当たった敵と味方（ボルグ以外）の火勢を一気に上げる版（V2 上げ2 ＝ +2 ／ V4 上げ満 ＝ 4 に）を札2枚（保持者 0 枚）で足し、並べた（線は置かない・規定は第253期のまま）**（指示書は design/PHASE254_BLAZE_SURGE_SPEC.md）。V0 の台本は実装の前の `giftorder digest N2` と 438,164 行で全行一致・燃焼の台本 28 本も一致・`compare` 0 セル・`blazesurge check` 29 / 29・DemoApp の門4本 ok=True・`docs/` は `units.md` の札の表 2 行だけ。**いちばん中身のある結果は3つ**——**(1) ホタの見せ場は回数ではなく1発の重さに出た**（同じギフトでボルグの次にホタの手番が来る爆炎では、ホタは全台・全波で既に火勢4（100%）——ヒヨの相手選びが準備の整ったホタを選んでいる。だから上げは全部あぶれた火（上げ2 で攻撃力 +8・上げ満で +4）になり、爆炎の直後の焼き尽くすは九体の波で 0.99 → 0.99/戦のまま、1回の与ダメが 869 → 1,257（V2）／ 1,156（V4）・爆炎の後の最初の1発 264 → 320 ／ 292）。**(2) ヒヨの見せ場は回らない**（ギフトは V0 から毎周回で間隔は縮まず、ヒヨは爆炎の瞬間に 100% 火勢1 なので上げではあぶれない。早く 4 に戻って溜めた渡す火は 1.5〜2 倍に増えたが、相手も爆炎で既に 4 なので使われない——渡す火で上げた相手 0.25 → 0.00/戦・R357）。**(3) 勝ち負けは V2 と V4 で全セル同じで、ほとんど動かない**（T3-238 の第五波 92.5 → 99.0 だけ）——延焼は九/新兵 400/300 で 2.0 → 3.9〜4.2/戦に増えるが、爆炎の後に残った敵は V0 でも同じ周回に倒れていたので倒れる数は増えない。代わりに**ヒヨのいる台では爆炎の後 3〜4 体の火勢4 が戦の終わりまで並ぶ**（本編 T3-244 の T4 の頭で 100% が 3 体以上・第242期の単調さが戻る・予測 P7 は ×）。雷＋ボルグ（独りの爆炎）は味方全員がベニの結界の内側で、災害の側は濃くならない（R354 の再発）。推しは上げ2。予測 ○4 / △3 / ×1——経緯は design/PHASE254_BLAZE_SURGE.md

**第253期は規定を変えた（`compare` は 0 セル）——第252期の推し（守るほど燃え上がる・開幕の火勢・溜め火・渡す火）に、2体に渡すギフトはボルグを先にする渡す順（札 `GiftOrder`）を足した版 N2 を、線（T3-244・T3-238 で本編の第2〜5波 × 400/300 の勝率が N0 から −1.0pt 以内 ／ 九体の波 × 200/200・400/300 の爆炎が N0 より多い）で規定にした**（指示書は design/PHASE253_GIFT_ORDER_SPEC.md）。N0 の台本は規定化の前と 430,117 行で全行一致・`giftorder check` 21 / 21・燃焼の器具の self-check 14 本が全部通る。**いちばん中身のある結果は2つ**——**(1) 九体の波でボルグの番が来た**（T3-244 の爆炎 0.00〜0.02 → **1.00/戦**・T3-238 0.43〜0.52 → 0.94〜0.99・どちらも周回2。本編 400/300 は 1.18 → 1.95 ／ 0.90 → 1.38・重い波 0 → 1.00）。**(2) それでも勝敗は1セルも動かない**（N2 と N1 は本編・九体の波・重い波の勝率・全員生存・決着T・落ちた駒が小数第1位まで同じ・違うのは第四波の決着T 2 セルだけ）——2体の手番は同じギフトの中で回り、九体はその2手番のうちにほぼ尽きるので、順番は**誰がとどめを刺すか**しか決めない（R356）。代わりにホタの焼き尽くすが消える（九/新兵 200/200 1.00 → 0.44・九/農兵 200/200 1.00 → **0.00**・本編 1.28 → 0.66/戦——R355 の裏返し）。味方の回復は爆炎経由で +20〜+40/戦（T3-244 九/新兵 400/300 125 → 163）。**線2 は N1 でも文言の上では通っていた**（T3-244 で 800 戦に 2 → 4 回・規約 (G11)）ので、参考に「N2 > N1」を併記した（○）。予測 ○4 / △1 / ×1——経緯は design/PHASE253_GIFT_ORDER.md

**第252期は盤面を1ビットも動かしていない——ボルグが育つ口（守るほど燃え上がる・開幕の火勢・放熱で育つ）と、ボルグ・ヒヨのあぶれた火（溜め火・鎧の火 ／ 渡す火・癒しの灯）を札7枚（保持者 0 枚）で足し、版 M0〜M2 を並べた（線は置かない・規定は第251期のまま）**（指示書は design/PHASE252_BORG_KINDLE_SPEC.md）。M0 の台本は実装の前のコミットと 430,117 行で全行一致・`compare` 0 セル・`firekindle check` 38 / 38・DemoApp の門4本 ok=True・`docs/` は `units.md` の札の表 7 行だけ。**いちばん中身のある結果は3つ**——**(1) 守るほど燃え上がる（B1）が本体**: 本編 400/300 の爆炎 0.13〜0.53 → 0.61〜0.97/戦・初めて T3.2 → T2.5（溜め火・渡す火を足した M1 で T2.0）、ヒヨのいない雷＋ボルグは 0.02 → 0.77（重い波 0 → 0.72）、第五波の勝率 T3-238 56.5 → 85.0（M2 で 93.5）。**(2) T3-244 の九体の波は 0.01 → 0.02 で動かない**——B1 でボルグは周回2 に 69% が火勢4 に届くのに、ヒヨのギフトの手番はホタが先で、焼き尽くすで戦が終わる（R355）。**(3) B1 の燃料は 4 に届いた後も同じ速さで入り続ける**——火勢4 で来た育ち 0 → 3.8〜4.2/戦、溜め火の溜めは本編で1回 2.6〜3.3（倍率 ×4.2〜×4.7）・鎧の火は 1戦 25〜28 の破片（予測は4本がこの見落としで外れた）。B1 だけでは火勢3 のボルグへのギフト（空振り）が 0.25 → 0.55 に増え、渡す火が 0.16〜0.39 に戻す（B2 も足すと 0）。開幕の火勢（B2）は単独では爆炎を増やさないが M1 に重ねると初めて T1.4。放熱で育つ（B3）は勝敗を全セルで動かさない。推しは B1 ＋ B2 ＋ 溜め火 ＋ 渡す火（測っていない組・M1+ から B3 を抜いた形）。予測 ○2 / △6 / ×1——経緯は design/PHASE252_BORG_KINDLE.md

**第251期は規定を変えた（盤面は動かない）——第250期 L3（ホタのあぶれた火・くべられる火・焼き尽くす・重 ／ ボルグの爆炎・独り）を規定にし、燃焼の軸（第233〜251期）を閉じた。測定は回していない**（指示書は design/PHASE251_FIRE_CLOSE_SPEC.md）。`compare` は 0 セル（ボルグ・ホタのいる行は全波 100% で、L3 の効きが勝率に出る余地が無い）。燃焼の器具の台本 10 本・`shockdigest` 17 モードは規定化の前後で全行一致。**第250期 前段から落ちていた自己検査4本**（`enemyfire` / `fireburst` / `firecycle` / `firetri` の「その期の版の `compare` が docs/balance.md と一致」——前段の 1 セルで崩れていた）を `firelevel` と同じ形（燃焼の3体のいない行だけ）に直した。`firefinish check` の「K4 の札 ＝ 規定の札」は規定化で古くなったので突き合わせ先を `BorgK4` / `HotaK4` にした。まとめ（`FIRE_AXIS_SUMMARY.md`）と Codex 向けの発注メモ（`CODEX_BRIEF_FIRE.md`・目安の1発を着手の2番目に）を更新——経緯は design/PHASE251_FIRE_CLOSE.md

**第250期は前段で規定を変えた（盤面はほぼ動かない）——第249期 K4（ボルグの爆炎・ホタの火の癒しと5連撃・ヒヨの贔屓・火勢）を規定にし（`compare` 1 セル）、古くなった自己検査2本（`borgguard` / `firelevel`）を直した。本線はホタの攻撃力の育ち（あぶれた火・くべられる火）・焼き尽くす・重（全体 ×7）・爆炎・独り（ヒヨがいなければボルグ自身の手番で）を札4枚で足し、版 L0〜L3 を並べた（線は置かない・規定は前段のまま）**（指示書は design/PHASE250_FIRE_FEED_ATK_SPEC.md）。L0 の台本は前段だけのコードと 463,636 行で全行一致・`fireatk check` 42 / 42・DemoApp の門4本 ok=True。**いちばん中身のある結果は3つ**——**(1) ホタの攻撃力は3体の手番で上がるようになった**（贔屓 ＝ ヒヨ・くべられる火 ＝ ボルグの火の粉 100%・あぶれた火 ＝ ヒヨ 54% ／ ホタ 31% ／ ボルグ 15%）が、**九体の波の画面の攻撃力は 90 → 85 に下がった**——上乗せで決着が 3.54 → 3.03 ターンに縮み、育った値がターン頭の画面に写る前に戦が終わる（R349 の再発）。実際の1発は 145 → 181（L1）→ 316（L2・ヨミの 2 倍）。**(2) 焼き尽くす・重で大技が一番重い一撃になった**（全体の1体あたり 87 → 191 ＞ 大火槍 148）が、九体の波で倒す数は同じ（雨の分が全体に移る）・重い波は決着 4 → 3・軛では 25 のまま。**(3) 爆炎・独りの災害の側はヒヨが倒れた燃焼の組でだけ出た**（ムド・ヒサが焼かれる）。雷＋ボルグはベニが中央で全員が結界の内側なので全員回復、しかも撃たれるのは長い戦だけ（第五波 0.07/戦・R354 の再発）。画面の攻撃力は「次の1発」ではない（焼き尽くすは 3.8 倍・段が低いまま写った手番は 8 倍）——Codex 向けに目安の1発を添える案を書いた。予測 ○2 / △4 / ×1——経緯は design/PHASE250_FIRE_FEED_ATK.md

**第249期は盤面を1ビットも動かしていない——燃焼の軸の仕上げ。ポンの所感3点（ホタの火力・ボルグの大技・ホタの回復）と残した論点（5連撃・刻み）を札5枚（保持者 0 枚）とホタの元の攻撃力で版 K0〜K4t に並べた（線は置かない・規定は第248期 U2 のまま）**（指示書は design/PHASE249_FIRE_FINISH_SPEC.md）。前段で第233〜248期の燃焼の器具を、札を全部足した仮の規定のビルドと突き合わせて**動いた5つを旧の駒に固定**した——`firetri` / `firewrap` の版のホタ（`FC.HotaHP`）、`fireburst` / `enemyfire` の digest と phase0。**この2本の digest は第245〜248期の規定化で既に流れていて、固定で第244期（518,518 行）・第245期（541,219 行）のコミットの台本と全行一致に戻った**。K0 の台本は HEAD と 540,620 行で全行一致・`compare` 0 セル・`firefinish check` 42 / 42。**いちばん中身のある結果は3つ**——**(1) ホタの火の癒し（K1）は効く**（T3-238 の本編 400/300 の勝率 80.0 → 86.5・ホタが落ちた % 32.4 → 18.1）。**(2) 九体の波の「画面の攻撃力 100」は贔屓・火勢（90）でも元10（98）でも届かない**——戦が 3.5 ターンで終わり焼き尽くすで倍率が落ちる。長い戦では贔屓・火勢が倍近く伸びる（的・一の1発 857 対 453）。**(3) 爆炎の味方への燃焼ダメージは全セルで 100% 回復**——ヒヨのギフトの手番でしか撃てないので、撃つ瞬間にヒヨが必ず生きている（R354）。九体の波では撃たれる前に戦が終わる。5連撃は的・一 ×1.92 ／ 的・九 ×0.87、刻み・一撃は軛で刻みが 3 分の 2・勝敗は不動。予測 ○3 / △2 / ×2——経緯は design/PHASE249_FIRE_FINISH.md

**第248期は規定を変えた（盤面は動かない）——第247期 T1 の指名を「放熱の印のボルグが火勢4 のときだけ」に直した版 U2 を、線（T3-244 と T3-238 の本編の第2〜5波 × 400/300 の勝率の平均で U0 を 1.0pt 以上下回らない）で規定にした（U2 − U0 ＝ +1.00pt）。燃焼の軸を一区切りにし、`units.md` の3体の文面と燃焼の規則の節を書き直し、`design/CODEX_BRIEF_FIRE.md`（演出の一覧）と `design/FIRE_AXIS_SUMMARY.md`（第233〜248期のまとめ）を作った**（指示書は design/PHASE248_FIRE_WRAP_SPEC.md）。`compare` は 0 行 0 セル・U0 は前の規定と台本が全行一致・`firewrap check` 55 / 55・`firetri check` 60 / 60。**いちばん中身のある結果は、直した指名は回数を足さず名前を付けただけだったこと**——空振り（火勢4 未満の指名）は全セル 0、第247期の指名が削った焼き尽くすは戻り（T3-244 × 第四波 400/300 で 2.62 → 3.00/戦）、三角の循環は緩い三角と全セル同じ数（的・一 8 ターンで 2 → 3 周）。ただし T3-244 の盤面は指名の無い U0 とほぼ同じ——旧育ちのヒヨは火勢の高い順に渡すので、火勢4 のボルグは指名が無くても既に相手に入っていた（R353）。勝率の +2.0pt（T3-238 の第五波）は火の粉の分——経緯は design/PHASE248_FIRE_WRAP.md

**第247期は前段で規定を変えた（盤面は動かない）——第246期 Q2-HP のホタの段（段3 は大火槍・自分の手番の火勢4 は臨界）を規定にした（旧は `UnitCatalog.HotaQ0`・第245・246期の器具は旧に固定・`compare` 0 行 0 セル・段3 の手番に見出し「大火槍」）。本線は放熱（指名: ホタの焼き尽くすでボルグに印・ヒヨの次のギフトは印のボルグが最優先）・火の粉（焼き尽くす・放つ）・(b)（火勢3 でも準備の2体に渡す）を札4枚で足し、版 T0〜T2b・T1-放粉 を並べた（線は置かない・規定は前段のまま）**（指示書は design/PHASE247_FIRE_TRIANGLE_SPEC.md）。T0 の台本は前段だけのコードと 535,503 行が全行一致・`firetri check` 60 / 60・DemoApp の門4本 ok=True。**いちばん中身のある結果は3つ**——**(1) 三角の循環は回った（T1 で第四波・重い波 1.00/戦・的・一で 8 ターンに 2 周）が、指名の無い T0 でも同じ数が回っていた**（旧育ちのヒヨは毎周回2体に渡し、片方は既にボルグ）。第246期の「回らない」は Q1 の育ちの置き換えが原因だった。**(2) 指名は放つを1回も増やさない**——ボルグへのギフトは第四波で 2 → 3/戦に増えたが、指名の半分は火勢3 のボルグの通常の手番に消え（放った後 4 に戻るのに2周回かかる）、ホタの焼き尽くすが 3.00 → 2.62 に減った（R352）。**(3) (b) と放つの火の粉は旧育ちでは数字を1つも動かさない**（T1b ＝ T1-放粉 ＝ T1・全セル・R277）。T1 は T0 と ±1.5pt（T3-238 だけ +2pt）、新育ち T2 は第246期 Q1 と同じく下げる（T3-244 の本編 400/300 の全員生存 36.8 → 28.0）。予測 ○5 / △2 / ×1——経緯は design/PHASE247_FIRE_TRIANGLE.md

**第246期は前段で規定を変えた（盤面は動かない）——第245期 E2（敵の火勢・刻みの回数・脆さ 25/40/55/70%・延焼・味方の刻みも回数）をボルグの規定にした（旧は `UnitCatalog.BorgE0`・第245期の器具は旧に固定・`compare` 0 行 0 セル・`units.md` に節「燃焼の規則」）。本線は三角の循環（`BorgRadiate` 放熱・`HiyoSpark` 火の粉・`StokePick` 相手選び）とホタの臨界（`PyreCritical`）・大火槍（`PyreLance`）を札5枚で足し、版 Q0〜Q2-HP・Q1-選 を並べた（線は置かない・規定は前段のまま）**（指示書は design/PHASE246_FIRE_CYCLE_SPEC.md ＋ design/PHASE246_ADDENDUM.md）。Q0 の台本は前段の規定化だけのコードと 550,240 行が全行一致・`firecycle check` 42 / 42・DemoApp の門4本 ok=True。器具に**重い波**（城塞の重装兵 ×3）と**的の波**（HP 9999・攻1・8 ターンで読む・`EnemyCatalog` には入れない）を足した。**いちばん中身のある結果は3つ**——**(1) 三角の循環は全台・全版で 0〜0.01 回/戦**。焼き尽くす → 放熱までは届くが、ボルグは自分の燃え広がりで 4 ターン目までに火勢4 に届き、放つのに要るギフトが来ない——育ちを煽りと火の粉だけにしたヒヨは火勢3 で1体にしか渡さず、相手選びは毎回ホタ（R351）。**放つは 1.00 → 0.00 回/戦**。**(2) Q1 は成績を下げる**（T3-244 の本編 400/300 の全員生存 36.6 → 27.0・九/新兵 400/300 96.5 → 90.5・軛の第四波の決着 5.03 → 7.00）——ギフトが毎ターン2体 → 2ターンおき1体。Q1-選 は Q0 と全セル同じ（煽りは既に 100% 型が変わる相手・R277）。**(3) 燃焼は一点を焼く軸**——的・一ではヨミ・セロを 2 ターン目から上回り（8 ターンで 1.5〜2.2 倍）、的・九では移動が 3.7〜5.5 倍・重い波も移動が最も早く割る（3.40 対 4.00〜5.07 ターン）。H5 と HP は重い波で差 0.5%・軛で H5 +1.5pt・粛で HP +5.5pt（段3 の1発は 119 対 28）。予測 ○4 / △3 / ×3——経緯は design/PHASE246_FIRE_CYCLE.md

**第245期は前段で規定を変えた（盤面は動かない）——第244期の大技（放つ・焼き尽くす・残り火・呼び火・燃え広がりの上限）と、煽りの比べ方 P′（倍率の前 × 次の手番の段の倍率）と、追記 B（ギフトの手番の燃え広がりではヒヨが育たない）を規定にした（P′ − P- ＝ +0.13pt で線 1.0pt 未満）。本線は敵の火勢（燃えている味方が燃えている敵を叩くと敵の火勢 +1・火勢で刻みの回数と脆さ 25/40/55/70% が上がる・火勢4 で倒れると隣へ延焼）と追記 A（放つで敵の火を育てる）を札6枚で足し、版 E0〜E2・E1+放 を並べた（線は置かない・規定は前段のまま）**（指示書は design/PHASE245_ENEMY_FIRE_SPEC.md ＋ design/PHASE245_ADDENDUM.md）。`compare` は前段も全版も 0 セル・E0 の台本が実装の前後で全行一致・`enemyfire check` 47 / 47・DemoApp の門4本 ok=True。**いちばん中身のある結果は4つ**——**(1) 敵の火勢は長い戦でだけ効く**（T3-244 の本編 400/300 の勝率 94.2 → 99.0%・第五波 85.0 → 96.0・軛の第四波の決着 6.08 → 5.03。九/新兵 200/200 は3周回で終わり火勢4 に1体も届かない・R349 の再発）。**(2) 効いたのは脆さで、刻みの回数ではない**（足した分の名目 252 対 66・軛の第四波では足した分が与ダメの 54%・R325 の再発）。**(3) 「倍率 × 倍率」でホタの1戦の与ダメはかえって減る**（1,133 → 1,031・ヨミ 1,096）——周回2 の総量は伸びるが敵が早く尽きる（R292 の再発）。伸びたのは1発の最大と終盤の与ダメ/周回（85 → 150・移動の台 163 の 92%）。**(4) 追記 A は効かない**——E1+放 は E1 と全セル同じ。放つの時点で当たる敵は既に火勢4 か、その一撃で倒れる（R350）。追記 B はギフトの次の周回のヒヨの火勢4 を 79〜100% → 0% にするが、ヒヨより先に動く駒の通常の手番で戻るのでギフトの間は空かない。E2（味方の刻みも回数）はヒヨの火の変換で追加の刻みがほぼ全部回復になり、T3-238 で +2.0pt。予測 ○2 / △4 / ×2——経緯は design/PHASE245_ENEMY_FIRE.md

**第244期は前段で盤面を動かした——第242期 R3（火勢・ボルグの火の粉・広と火を保つ・ホタの段・ヒヨの煽りとターンギフト G3）を規定にした（ポンの判断）。本編は大技（放つ・焼き尽くす・残り火・呼び火）と燃え広がりの上限・攻撃力の比べ方を札7枚で足し、版 S0〜S2R-g4 を並べた（線は置かない・規定は R3 のまま）**（指示書は design/PHASE243_FIRE_BURST_SPEC.md・第243期はハネ・バサで使ったので第244期として回した）。前段で `compare` が動いたのは 2 行・3 セル（`速攻` 第二波 ／ `死軸×ヒヨ` 第三〜五波）。本編は S0 の台本 518,518 行が実装の前後で全行一致・`compare` は S1・S2R・S2D で 0 セル（S2R-g4 で1セル）・`fireburst check` 41 / 41・DemoApp の門4本 ok=True。**いちばん中身のある結果は3つ**——**(1) 大技の効きは席で決まる**: T3-238 では本編 400/300 の勝率 71.4 → 70.0% と動かず、S2R の段1 の1位（ゴルム・ヒサ・ボルグ中央・**初めてシオ・ササを含まない1位**）の席では 93.6 → 97.4%（第五波 86.5 → 97.0）・ホタの1戦の与ダメはヨミの 64 → 94%。**(2) 九/新兵では「育つ → 放つ → また育つ」は1周しか回らない**（同じ駒が2回撃った戦 0〜1%・戦が 3〜4 周回で終わる）が、本編の長い波では回る（第四波（軛）で放つ 2.00 ／ 焼き尽くす 2.44 回/戦・R349）。上限で同時に火勢4 の味方は周回3 の頭で 3.02 → 1.80 体、ただしヒヨは張り付いたまま。**(3) ③（倍率の前で比べる）はホタから煽りを奪う**——倍率の前はボルグ 18 ／ ホタ 6 なので煽りの相手はホタ 100% → ボルグ 98.6%（R348）。1発の最大を上げたのはボルグの放つ（×3）で、焼き尽くすは1ターンの総量（300 → 681）。火の雨は R が D より良い（D は HP の多い敵を削って前半ほとんど倒さない）。脆さの分は3体の与ダメの 15〜20%。予測 ○3 / △4 / ×1——経緯は design/PHASE244_FIRE_BURST.md

**第242期は盤面を動かしたが規定は変えていない——火勢（0〜4・保つ火／燃え広がり／萎む）・ボルグの火の粉・広と火を保つ・ホタの段・ヒヨの煽りとターンギフト（G3 ／ G4）を札7枚で入れ、版 R0〜R3g4 を並べた（線は置かない・採否はポンが遊んで決める）**（指示書は design/PHASE242_FIRE_LEVEL_SPEC.md）。R0 は台本 593,431 行が第241期と全行一致、`compare` は3枚のいない行 0 セル（R3 でも動いたのは4セル・下がったセル 0）、`firelevel check` 35 / 35、DemoApp の門4本 ok=True。**いちばん中身のある結果は3つ**——**(1) 循環が回るのは R3 だけ**（T3-238 の固定席で本編 × 400/300 の勝率の平均 44.2 → 71.4%・軛の第四波の全員生存 3.0 → 98.0%・九/新兵の決着T 5.05 → 4.21）。**R2（ホタの段だけ）は下がる**（九/新兵 × 400/300 の全員生存 87.5 → 76.5——段1 の単体が今の貫きより弱く、煽りが無いと手番の 58% が段1・R346）。**(2) ギフトは早すぎるほど早い**——T3-238 で2ターン目までのギフトが 100%、半分は周回1。撃つ時点でヒヨはほぼいつも 4 なので **G3 と G4 はほとんど同じ**、ヒヨの絵は「強化」が「ターンギフト」に入れ替わっただけ（最多の絵 86.1 → 81.3%）。**(3) 範囲攻撃の駒は1手番で段を使い切る**——ボルグは周回2 の薙ぎ1振りで 1 → 4、周回3 の頭で同時に 3 体が火勢4（R347）。周回2 の頭の燃えている敵は 0.86 → 3.55 体、ボルグは全周回で燃えている。ホタの1戦の与ダメは 260 → 388（ヨミ 693 の 38 → 56%）だが1発の最大は 165 → 135。予測 ○4 / △1 / ×4——経緯は design/PHASE242_FIRE_LEVEL.md

**第241期も盤面を1ビットも動かしていない——第240期の影の火勢に「燃え広がり（F1〜F4）」「ヒヨ自身の火勢（HS1〜HS3）」「ターンギフト（G3 即撃ち ／ G4 待ち）」「大技の出どころ（E1 ／ E2）」を足し、96 組で数えた（器具 `firescale gift*`・機構は足さず線も置かない）**（指示書は design/PHASE241_FIRE_GIFT_SPEC.md）。台本の指紋 593,431 行・`compare` 305 セル全文一致・`giftcheck` 15 / 15・DemoApp の門4本 ok=True。**いちばん中身のある結果は3つ**——**(1) 2 ターン目までのギフト（T2）はヒヨ自身の育ちの口だけで決まる**（T3 × 九/新兵 × 200/200 で HS1 0.0 ／ HS2 73.0 ／ HS3 97.5%。F1〜F3 の段は全組同じ値・R345）。F4（火勢2以上は +2）はヒヨを 2 → 4 と 3 を飛び越えさせるので、G3 と G4 が同じになる（R344）。**(2) 指示書の「2ターン目から敵も燃えて一気に燃え広がる」は T3 では起きていない**（周回2 の頭で燃えている敵は 8 体中 0.83・T3-1 で 2.49）——燃え広がりの燃料は燃えている1体に当てる手数で、いちばん育つのは相方（ソラ）。**(3) T3 ではギフトが大技に結びつかない**（渡した相手の 8 割が普通の手番）——相手は攻撃力順でホタとソラが半々、ボルグは 6.6%、しかもボルグの火は周回3 の頭で 4 戦に3戦消えている（開幕のくすぶりが切れ、殴られないので点け直されない）。T3-1 では大技がギフトの手番に集まる（E1 のギフトの放つ 1.3〜1.8/戦）。G3 と G4 は1戦に渡す総数がほぼ同じ（差 −0.13）で、短い戦では撃つ方が、長い戦では待つ方が多い。推しは F1・HS3・G3・E1・Y4、次の期は F1＋HS3＋G3 を一度に（大技は後）——経緯は design/PHASE241_FIRE_GIFT.md

**第240期は盤面を1ビットも動かしていない——第239期の影の火勢を「保つ火（既存の着火・0 なら 1 にするだけ）」と「育てる火（ヒヨの煽り・ボルグの余熱＝盾の配りと火の鎧の半減で切った量）」に分けて、萎み方 W0〜W2 × 煽りの選び方 Y1〜Y4 × 余熱の閾値 20/30/50 × B± の 72 組で数え直した（器具 `firescale feed*`・機構は足さず線も置かない）**（指示書は design/PHASE240_FIRE_FEED_SPEC.md）。台本の指紋 593,431 行・`compare` 305 セル全文一致・`feedcheck` 14 / 14・`docs/` 再生成で差分なし・DemoApp の門4本 ok=True。**いちばん中身のある結果は3つ**——**(1) 時計は崩れた**（T3 × 九/新兵 × 200/200 の燃えている味方で周回2 以降の「影 ＝ min(周回, 4)」84.7% → 6.9〜18.7%・相関 0.84 → −0.15〜0.13）が、萎む規則はほとんど効いていない（九体の戦は 5 周回で終わり、萎む瞬間がほぼ来ない）。**(2) 時計はヒヨの手番の周期へ移った**——Y3（ホタ優先）ではホタが周回 3.00 でちょうど 4 に届き、段は 1 → 2 → 3 → 4 と1度も続かない（R343）。割れるのは相手を盤面で選ぶ Y1・Y4 だけ。**(3) ボルグの余熱は盾の配りだけで回り、放つは最良の席で 0.23 回/戦**（殴られる台・本編で 1〜2.3）。ギフトはボルグに届かない——ボルグ（速8）はヒヨ（速6）より先に放つ（R317 の再発）。ヒヨの最多の絵は 86.1% → Y1 67.7 ／ Y2 49.4 ／ Y3 79.9 ／ Y4 53.7%。段2 の組を選ぶ線（届4 を駒の割合で数えた）は上限がちょうど 50% で1組も選ばず、戦の割合に直した（報告に記録）。推しは W1・Y1・30・B+、次の期はヒヨの煽りから——経緯は design/PHASE240_FIRE_FEED.md

**第239期は前段で盤面を動かした——第238期 A+D2+V1（ボルグ ＝ 第235期「全部」＋盾の配り・全員、ヒヨ ＋火の変換・全量）を規定にした（ポンの判断）。本編は火勢の影の計算と手番の絵の単調さの棚卸しだけで、機構は足さず線も置かない**（指示書は design/PHASE239_FIRE_SCALE_SPEC.md）。
`compare` で動いたのはボルグ・ヒヨのいる 13 行のうち 11 行・28 セル（`火選り代金型` 第二波 16.0 → 100.0 ほか・下がったセル 0）、**いない 48 行は 0 セル**。全61行の第2〜5波 85.9 / 88.4 / 81.3 / 80.0 → 89.7 / 88.7 / 83.2 / 83.3、**情報セル 102 → 78**・第五波 95% 超 30 → 37（**この期に失ったもの**）。
影の火勢（K1 着火ごと +1 ／ K2 ターンに1段 ／ K3 2ターンで萎む・上限 4）は台本の着火（`StatusGain` burn ＝ `Ignite` の全件）と手番の枠から数えた。`firescale check` 18 / 18・`docs/` 再生成・`audit` ずれ 0・DemoApp の門 4 本 ok=True。**`roster audit` が1度止まった**（保持者が付いた 7 枚が `checkup` の札の分類表に無かった・第179期と同じ形）ので分類を足した。
**いちばん中身のある結果は3つ**——**(1) 中央のボルグの隣4体の影はターン t の終わりにちょうど t**（T3 × 九/新兵: 1.00 → 2.00 → 3.00 → 3.95 → 4.00・影と燃焼のずれ 0.0%）で、**K1 / K2 / K3 のどれでも1ビットも同じ**——ボルグが毎ターン隣全員に点け直すので萎む瞬間が来ない（R342）。
規則で割れるのは1ターンに何度も点く駒（殴られるたび火の鎧で自分に点くボルグ自身・K1 は T1〜T2 で 4、K2 はターンに1段）と、シオが組み替えて隣り合いが崩れる台（T3-1・燃えているのに影 0 が 9〜15%）だけ。
**(2) 3体の手番の骨格（種類／攻撃型）はどの台でも 100% 1種類**（ボルグ 攻撃／薙ぎ・ホタ 攻撃／貫き・ヒヨ 術）。絵の違いは周りで起きた出来事（撃破・回復・火の変換）だけで、**ボルグは測った駒の中で最も絵が変わる**（続けて同じ絵 13〜19%）。単調なのはヒヨ（強化だけの絵が 86〜100%・続けて同じ 80〜100%）。
**(3) ボルグの「放つ」（影 4 で放って 1 に戻る）は T3（最良の席）では1戦 0.00 回**——ボルグは中央で守られて殴られず、自分の影が育たない（T3 のボルグの影 3 以上 3.5%）。T3-1・本編では K1 で 1.3〜1.4 回/戦（K2 では 0.2〜0.5）。
ホタの段（手番の頭の影）は T3 で 1〜4 に均等に分かれる（ターンの時計なので毎戦同じ順）。敵の影 4 は主判定で 0.0〜0.1%、本編で 8〜12%（本編では火の鎧の返しが敵への着火の 6〜7 割）。予測 ○2 / △3 ——経緯は design/PHASE239_FIRE_SCALE.md

**第238期も盤面を1ビットも動かしていない——燃えている味方を守る版（ボルグの盾の配り D1 隣 ／ D2 全員・ヒヨの火の変換 V1 全量 ／ V2 半分）を札5枚（保持者 0 枚）で足した。線は置かず、規定のボルグ・ヒヨは変えていない**（指示書は design/PHASE236_FIRE_WARD_SPEC.md・第236・237期はハネで使用済みなので第238期として回した）。`compare` 305 セル全文一致・G0 と A（第235期「全部」）の台本 875,550 行が実装の前後で全行一致・`fireward check` 45 / 45・`docs/` の差分は `units.md` の札の表 5 行だけ。**`Run` の引数は増やしていない。**
D は `ApplyDamageBody` の火の鎧の半減の直後（敵の攻撃だけ・受け手が燃えている・保持者自身は除く）、V は燃焼の刻み・起爆・`FireSplashHit` の3口で **熾火 → 火の癒し → ベニの反転 → 火の変換** の順（燃える巻き込みは受け手が燃えているときだけ・回復は火の回復）。段1 の並びは 200/200 → **400/300** → 落 → 決着T にした（第235期の 40/40 の同値が全版で 1 組に減った）。
**いちばん中身のある結果は、D と V が単独ではほぼ効かず、組むと跳ねること**——シオ・ササ抜き（T3′）× 400/300 の最良は A 0.0 ／ D だけ 23.0 ／ V だけ 2.5 ／ **D+V 84.0〜85.5**（A+D2+V1・ドハ＋ソラ）。**そのときボルグは前列ではなく中央**：V が中央のボルグの巻き込み（隣4体）を回復に変えてその席の代金を消し、隣4体が燃えて（燃える味方 1.5 → 3.0 体/T）D が4体全員に掛かる（R341）。
最良の席では D1 と D2 は同じ（燃える味方の全員がボルグの隣）、ボルグが角の席では D2 が +10〜+31pt。V1 と V2 は主判定では同じで 400/300 の同じ席で 85.5 対 39.0（V の回復の 6〜7 割は燃える巻き込みから）。T3 の本編 200/200 の最良 42.6 → 80.8、**本編 400/300 は閉じていない**（最良 29.2）。V はアカの台を下げる（燃料が消える・R301 の再発）・V があるとベニは上位から消える。
着手時点で DemoApp の門 171・172 が落ちていた（第237期の `Landing` が `Map11Relations` の表に無い）ので1行足して戻した。予測 ○3 / △2 / ×1（Claude Code の逆向きの読み2本は ×）——経緯は design/PHASE238_FIRE_WARD.md

**第235期も盤面を1ビットも動かしていない——ボルグを前に出す理由を揃える版（B ＝ 第234期 G3 に S 燃える巻き込み ／ O くすぶり ／ H1 火の癒し ／ H2 焼き返し を1本ずつ積む・抜く）を札5枚（保持者 0 枚）で足した。線は置かず、規定のボルグは G0 のまま**。`compare` 305 セル全文一致・G0 と B（第234期 G3）の台本 832,574 行が実装の前後で全行一致・`borgfront check` 23 / 23・`docs/` の差分は `units.md` の札の表 5 行だけ。**`Run` の引数は増やしていない**（`Heal` に既定 false の引数 `fireHeal` を1本足した）。
**いちばん中身のある結果は3つ**——**(1) シオ・ササ抜き（T3′）の最良は B 69.0 → 全部 89.5%、1位の席のボルグは B 以降すべての版で前列**。抜く列の要は **S（−13.5）＞ O（−9.5）＞ H1（−2.0）**、H2 は +2.0。
**(2) S が効いたのは、ホタが火の粉を受けるためにもともとボルグの隣（巻き込みの受け手の席）に座っていたから**（総当たりの上位10 の 8〜9・S の前から）——S は席を動かさず、その席の代金を消した（R340）。受け手がホタの台で巻き込みの死 −90%、ゴルム・シオの台では −7〜−29%。S で相方にベニが上がる（結界の内側では巻き込みが回復）。
**(3) 外付けの盾あり（T3）の1位はササ前1 ／ ホタ前3 ／ ボルグ中央で、前列には来ない**（40/40 が並び、前列のゴルム＋シオと決着T で割れた・R276 の再発）。雷の組は**前1 のシガをボルグに替えるのが最良**（400/300 98.5・本編 80〜84 で今の雷 91.5 ／ 64.0 を上回る）が、**G0 のボルグでも上回る**（92.5 ／ 66.8）——効いているのは札ではなく駒。
O は 1ターン目に燃えていて（100%）ヒヨの +4 が 1 ターン目から乗るが、1T の被ダメは 0.68〜0.90 倍にしかならない（火の鎧は最初の攻撃の後に自分に点く）。火の回復を渇きに封じる（H1b）と第三波 200/200 の勝率 −5〜−31pt。**T3′ は 400/300 で全版 0%**（残る穴）。予測 ○2 / △4——経緯は design/PHASE235_BORG_FRONT.md ／ 指示書は design/PHASE235_BORG_FRONT_SPEC.md

**第234期も盤面を1ビットも動かしていない——ボルグを盾に転生する版（G1 火の鎧 ／ G2 ＋焼け残り ／ G3 G1 ＋HP100 ／ G4 全部）を札2枚（`FireArmor` / `Smolder`・保持者 0 枚）で足した。線は置かず、規定のボルグは G0 のまま**。`compare` 305 セル全文一致・G0 は第233期のコミットと台本 16,709 行が全行一致・`borgguard check` 17 / 17・`docs/` の差分は `units.md` の札の表 2 行と `watch.md` の 2 行だけ。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は3つ**——**(1) 総当たり（1,081 組 × 席 120 × 5 版）の1位の席でボルグが前列に来た版は 0**（後3 か中央）。1位のシオ＋ササではボルグが 1 戦 0.01 回しか殴られず、火の鎧は1度も働かない（主判定の最良 97.5% のまま・R333 の再発）。
**(2) ボルグが殴られる台では繋ぎが立つ**——燃えている割合 5〜8 割・敵に火を返す 2〜8 回/戦・燃える敵/T 0.6 → 1.6〜2.7・ヒヨの −2 がボルグから外れて +4 が乗る。本編の波ではボルグが後3 でも範囲攻撃で燃え、同じ席で全員生存 13.5 → 24.2・勝率 45.1 → 64.1。
ただし**ボルグを前に出すと死の 8 割がボルグの巻き込み**（火の鎧は巻き込みを減らさない）。**(3) シオ・ササ抜き（T3′）の最良は G1・G2 で 49.0% のまま動かず、動かしたのは HP**（G3 69.0 / G4 70.5）。
焼け残りは HP1 で止めると同時に火が消えて半減も消えるので、救った直後 0.1〜0.6 T でほぼ倒れる（R339）。シオへの偏り（上位10 の 9 組）は G1 で 4 に減ったが、ササが 2 → 7 に増えた。予測 ○2 / △1 / ×4——経緯は design/PHASE234_BORG_GUARD.md ／ 指示書は design/PHASE234_BORG_GUARD_SPEC.md

**第233期は盤面を1ビットも動かしていない——燃焼の軸（ボルグ・ホタ・ヒヨ）の棚卸し。機構は足さず、線も置かない**（足したのは計数専用の帳簿 `BurnLinkLedger`＝繋ぎの発火見込み ① 延焼 ② 火を運ぶ貫き ③ 火の受け渡し だけ・乱数を引かない）。`compare` 305 セル全文一致・`docs/` 再生成で差分なし・`burnaudit check` 9 / 9。
相方2枠の総当たり（1,081 組 × 席 120）の最良は**シオ＋ササ**で、九 / 新兵 × 200/200 の全員生存 **97.5%**（移動 99.0・雷 99.5）——上位 10 組の 9 組がシオ。ただし本編の波は 13.5%。**ボルグの巻き込みがササの身構えと弾きを起こし、動かされた駒をシオが癒して強化し、それが燃えたホタで ×4 になる**（R301 の再発）——燃焼の3体の中に戻る矢印は無く、移動の軸の2枚で外付けしていた。ボルグの火は**味方に 9.6 回・敵に 4.2 回/戦**で、燃えている敵は 1 ターンに 0.6〜0.8 体。B4（ベニ＋1枚）は B3 の部分集合で、最良 21.0%（シオとササの2枠が取れない）。表F では ② 火を運ぶ貫きが燃えていない敵を 1 戦 6.5 体抜く（序盤に 97%）・① 延焼は序盤だけ・③ は機会が最多。予測 ○2 / △3 / ×1。次の期の候補（A 耐久・ヒヨ「火の衣」／ B 供給・ホタ ／ C 変換・ボルグ）はポンが決める——経緯は design/PHASE233_BURN_AUDIT.md ／ 指示書は design/PHASE233_BURN_AUDIT_SPEC.md

**第232期の追記で S2 を規定にした（ポンの判断・規定のハネ ＋ `SpringGuard` ＋ `SpringStay`）——`compare` 305 セルは不動**（ハネの行は天井）。動いたのは `突き返し (ハネ×ウツ)` の勝ち方の表だけ。旧は `UnitCatalog.HaneS0` で、第231・232期の器具は旧に固定した（`tune` / `spring2` の台・`shockdigest` 全モードの `Common.OldSpring2`）。`sero phase0` の5枚目の候補の表（ロスター総当たり）は固定していない

**第232期は前段の後、ハネの弾き返しを「隣の味方が殴られたら弾くだけ・入れ替わらない」版（S2・札 `SpringStay`）で測り直した（線は置かない・規定のハネは S0 のまま）。** 盤面は動かない（`compare` 305 セル全文一致・`shockdigest s232` ほか4モードが S2 を書く前と一致・`spring2 check` 8 / 8）。
400/300 × 九/新兵（1000 戦）の全員生存は **S0 95.9 → S1 94.6 → S2 96.9%**——S1 の下げは消え、弾き返しと混乱は S1 と同じだけ残る。
**S1 で増えていた倒れはハネではなくシオ**（4.0 → 5.4%）で、Phase 0 の読み（前へ出たハネが倒れる）は外れた。「取り合い」は同じ被弾で両方動く形ではなく、**ハネが傷ついた味方を後ろへ運ぶので退避が下げない**形（0.46/戦）。
隣の被弾で弾けないのは ○席の敵と経路の最後尾の敵だけ。予測 ○2 / △1 / ×1——経緯は design/PHASE232_SPRING2.md ／ 指示書は design/PHASE232_SPRING2_SPEC.md

**第232期の前段で緊急退避5割（シオ ＋ `RetreatHalf`）とセロの移動の追撃（セロ ＋ `EvadeMoveShot`）を規定にした（ポンの判断）——`compare` 305 セルは1セルも動かない**（セロ・シオの行は天井か 0.5pt 未満）。動いたのは勝ち方の表だけ。旧は `UnitCatalog.ShioA0` / `SeroC0` で、**第228〜231期の器具は `Common.OldTune` で旧に固定した**（`spring` / `gale` / `cycle` / `tune` の台・`seroshio` / `drift` の `compare` の行・`shockdigest` 全モード）——固定の後、それらの phase0・check・run と `shockdigest` 15 モードは第231期と所要秒数の1行以外一致する（`drift run` の同値の並びは前から走るたびに入れ替わる）

**第231期は盤面を1ビットも動かしていない——緊急退避の線（A1 5割 ／ A2 4割 or 一撃3割）・ハネの弾き返しを隣の味方まで（B）・セロの移動の追撃（C）を札で足し、挑発の表示を全版に入れただけ**（**線は置かない**・規定のシオ・ハネ・セロは前段のまま）。
`compare` 305 セル全文一致・`shockdigest` 15 モード（新しい `a231` ＝ この期の V0 を含む）が HEAD の worktree と全行一致・`tune check` 31 / 31。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は3つ**——**(1) 400/300 × 九/新兵 で倒れる一撃の 9 割は直前 4〜5割からで、線を 5割にするだけで全員生存 36.5 → 95.0%**（倒れ 1.22 → 0.09/戦・1000 戦で 41.5 → 95.8）。
ただし**本編の波（400/300）は1つも動かない**——倒れる一撃の 70〜95% が満タン近くからの一撃死で、退避は一撃の後にしか動けない（R332 の再発）。
**(2) A2 の「一撃3割」は 400/300 では絞りにならない**——敵の一撃の 82〜100% が最大HPの3割以上なので、退避の 8 割がその条件で起き、回数は A1 の 1.3 倍・全員生存は A1 と同じ（R338）。
**(3) B（隣の弾き返し）は +7〜9pt、C（移動の追撃）は全員生存 ±1pt・セロの与ダメ +14〜19%（第四波 +28〜31%）**で、組み合わせは A 単独を 1000 戦で 1pt 下回る（B の入れ替えが退避と同じ被弾を取り合う）。
挑発が効いていたターンは 9〜28%・表示の切り替わりは1戦 4〜10 回。予測 ○1 / △3 / ×1——経緯は design/PHASE231_TUNE.md ／ 指示書は design/PHASE231_TUNE_SPEC.md

**第230期は前段で盤面を動かした——バサの嵐・追い風と転倒の穴を規定にした（ポンの判断・`compare` 305 セルは不動・動いたのは勝ち方の表と交差帯3セル）。本編の追い風を攻撃力順（W1）・ヨミの撃破の衝撃（W2）・シオの溢れを攻撃力に（W3）・全部（W4）は札で足しただけ**（**線は置かない**・規定のバサ・ハネ・ヨミ・シオは前段のまま）。
本編は W0 の台本（`shockdigest w230`・376,461 件）が実装の前後で全行一致・`compare` 305 セル全文一致・`cycle check` 27 / 27。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は3つ**——**(1) 追い風で攻撃力の高い駒を選ぶだけで、第229期 G4 の欠点（後1 のシオが前へ出て倒れる）は根から消えた**（シオの踏み込み 0.97 → 0.00 回/戦・228 の席の本編の平均 95.4 → 97.6%・第五波 94.0 → 99.0）。
ただし選ばれたのは Phase 0 が見込んだハネ（攻 11）ではなくセロ・ヨミ——**移動軸では動かされるたび攻撃力が上がるので、攻撃力順は「もう動いた駒」を選ぶ**（R337）。
**(2) ヨミの撃破の衝撃は序盤は敵を、終盤は味方を動かす**（T1 吹き飛ばし 1.27 ／ 入れ替え 0.62・T2 0.29 ／ 1.24）が、**「後ろに敵」の半分は経路の最後尾で押す席が無い**（吹き飛ばし 1.56 ／ 転倒だけ 1.70）。
**(3) 溢れの半分を攻撃力にするとヨミ 97%・ハネ 86%・セロ 76% の戦で +15 の上限に当たる**（シオの回復の 8 割が溢れる）が、与ダメの総量は +3% しか伸びず決着の短縮に置き換わる（R292 の再発）。
W4 は 228 の席で主判定 97.0 → 99.5%・本編の平均 95.4 → 98.1%。**200/200 の9体の総当たりは 120 通り中 42 通りが 200/200 で同値**（R276 の再発・天井）。予測 ○1 / △4 / ×0
——経緯は design/PHASE230_CYCLE.md ／ 指示書は design/PHASE230_CYCLE_SPEC.md
**追記: ポンの判断で W4 を規定にし、ヨミの吹き飛ばしでも追い風が起きるようにした（W5・`ImpactTailwind`）——ここで盤面が動いた。** `compare` で動いたのはヨミの2行の4セル（`隊列崩し` 第二波 100.0 → 99.5 ／ `突き出し` 68.0 / 97.0 / 87.0 → 68.5 / 98.0 / 86.5）。
W5 は W4 と M-ハネの全員生存が全セル一致——吹き飛ばしからの追い風は9体の波で1戦 0.27〜0.46 回、5体の波では 0.00〜0.01 回（中央 → ○中 は同じ中列）。旧の器具は旧の4枚に固定して前の出力と全行一致

**第229期は盤面を1ビットも動かしていない——前段でハネを第228期 H3 で規定にし（`compare` 305 セルは不動・ハネの行は既に天井）、本編の嵐（G1）・追い風（G2）・転倒の穴（G3）・全部（G4）は札と規則で足しただけ**（**線は置かない**・規定のバサ・ハネは前段のまま・規則は既定 false）。
本編は G0 の台本（`shockdigest g229`）が実装の前後で全行一致・`compare` 305 セル全文一致・`gale check` 42 / 42。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は2つ**——**(1) 本編で効いたのは追い風で、効き方は「移動が増える」ではなく「移動が前倒しになって決着が縮む」**（228 の席の本編の平均 90.4 → 94.9%・第三波（渇き）77.5 → 93.0%・決着T −0.8。
味方の移動の総数は 17.7 → 19.4 件しか増えず、1ターンあたりが 4.45 → 5.84 件・シオの段3 が T2.2 → T1.5・R292 の再発）。**(2) 転倒の穴はほとんど何も動かさない**（±0.5pt・`compare` 0 セル）——
転倒の 7 割は前列の外で付く（吹っ飛ばし・弾き返しは後ろへ動かしてから転ばせる）ので、倒れた列を越えた攻撃は1戦 0.1〜0.3 回（R336）。嵐は小さく割れる（第三波 +7.5・第二波 −3.0）。
G4 は本編で最も高い（95.4%）が主判定は 99.0 → 97.0（後1 のシオが追い風でいちばん前へ出て倒れる）。予測 ○4 / △1 / ×1（P2 はどれも「追い風は移動を足す」前提で外れた）
——経緯は design/PHASE229_GALE.md ／ 指示書は design/PHASE229_GALE_SPEC.md

**第228期は前段で盤面をセロの 8 行だけ動かした——セロを第227期 L2（必死の逃げ足＋回避盾）で規定にした（ポンの判断）。本編のハネの吹っ飛ばし（H1）・弾き返し（H2）・両方（H3）・段2 で両方の経路（H3w）は札で足しただけ**（**線は置かない**・規定のハネは前段のまま）。
本編は H0 の台本（`shockdigest h228`）が実装の前後で全行一致・`compare` 305 セル全文一致・`spring check` 33 / 33。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は2つ**——**(1) 本編で効いたのは「押す」より「中央を叩く」**（R335）: 吹っ飛ばしの貫きは前列から走って必ず中央を通るので、第二波の粛の伝令が倒れるのが T2.78 → T2.11 に早まり、
第二波の全員生存 76.5〜80.0 → **92.5%**（弾き返しは粛で止まるので第二波の伸びは全部貫き）。**(2) 主判定（9体の新兵・200/200）は天井の手前**——H3 の総当たりの1位（前1 バサ ／ 前3 セロ ／ 中央 ヨミ ／ 後1 シオ ／ 後3 ハネ）で 96.5 → **99.0%**。
吹っ飛ばしは1回で 1.6〜1.7 体を前へ詰めてその 8 割が混乱・バサの段2 が T2.0 → T1.0、弾き返しは1戦 0.8〜1.0 回でハネの被ダメ 55 → 40。H3w は 2本目の経路が先に空いていて H3 と ±1.5pt。
本編の第2〜5波の平均は 86.1 → 90.4〜91.9%（第三波 77〜82% が残る）。予測 ○1 / △2 / ×2
——経緯は design/PHASE228_SPRING.md ／ 指示書は design/PHASE228_SPRING_SPEC.md

**第227期は前段で盤面を2行だけ動かした——バサ・ハネの対＋突風（第226期 K4 から回避盾を除いた札）を規定にした（ポンの判断）。本編の必死の逃げ足（L1）と回避盾（L2 / L3）は札で足しただけ**（**線は置かない**・規定のセロは前段のまま）。
本編は L0 の台本（`shockdigest l227`）が実装の前後で全行一致・`compare` 305 セル全文一致・`lastdodge check` 26 / 26。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は2つ**——**(1) 倒れる一撃だけを1回消すと、セロの死がほぼ全部消える**（九/新兵 × 200/200 の総当たりの1位でセロの倒れ 21.5 → 1.5%・全員生存 77.0 → **97.5%**・第225期の席でも 74.0 → 95.0%）。
発動は1戦 0.23 回で上限（段2・段3）はほとんど使わない——かわした瞬間の入れ替えでセロが前列から外れ、次の一撃を受けない（また倒れたのは発動した戦の 7〜14%・R334）。
**(2) 逃げ足があると、挑発が無くてもセロ前1 が総当たりの1位になる**（L0 ではセロ前列は5位・差 −7.0pt）。回避盾を重ねた L2 は同じ席で 96.0%（L1 と ±1.5pt）で、R333 の「セロを前に出す代金」を消したのは挑発ではなく逃げ足だった。
本編の第2〜5波の平均は L0 78.5 → L1 84.4 → L2 86.1%（第二波の粛・第三波の渇きの分は残る）。予測 ○2 / △2 / ×1
——経緯は design/PHASE227_LASTDODGE.md ／ 指示書は design/PHASE227_LASTDODGE_SPEC.md

**第226期は前段で盤面を1セルだけ動かした——シオを J4 で規定にし、セロの名前を「逃亡兵セロ」に戻した（ポンの判断）。本編の回避盾（K1）・敵の乱れ（K2）・突風（K4）・シオの遅い段は札で足しただけ**（**線は置かない**・採否はポンが遊んで決める）。
前段で `compare` が動いたのは `移動改 (バサ×ヨミ×シオ)` 第二波 98.5 → 99.5 だけ（全61行の平均は小数第1位で動かない・主判定19行に移動改は無い）。旧シオは `UnitCatalog.ShioV3`、旧セロの表示名は「旧・逃亡兵セロ」。
本編は K0 の台本（`shockdigest k226`）が実装の前後で全行一致・`compare` 305 セル全文一致・`decoy check` 37 / 37。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は3つ**——**(1) 攻 200% の 9 体を相手に効いたのはバサとハネの対（K2）**（総当たりの席で全員生存 60.0 → 77.5%・勝率 84.5 → 99.0%・K4 で 80.5%）。
混乱は 1戦 1.5 → 5.7（6 割はハネの突き返しで押し出された敵）・同士討ちで敵に入った量 20 → 84・敵の乱れの段3 に T2.1 で届く。
**(2) K2 以後に倒れるのはほぼセロだけ**で、その 100% が緊急退避の窓を跨いで倒れる（HP 42 の 4 割 16.8 より敵の一撃 22 が大きい・R332）。
**(3) 回避盾はセロが前列にいないと働かず、総当たりはセロを後列に置く**（的の列にいたターン 6%・R333）。セロ前の席では K1 が 49.0 → 63.5% と効くが、その席の最良（K3 75.5%）は総当たりの 1 位に届かない。
シオの段を遅くすると −16〜−28pt（段2 T1.2 → T2.5・9体の戦は 4.4T で終わる）。予測 ○2 / △2 / ×1
——経緯は design/PHASE226_DECOY.md ／ 指示書は design/PHASE226_DECOY_SPEC.md

**第225期は前段で盤面を動かした——セロを規定にし（逃げ上手のセロ＝E1＋E2＋F1＋F2・ポンの判断）、`compare` のセロの行の席を5行差し替えた。本編のシオの版（J1〜J4）は札で足しただけで、規定のシオは V3 のまま**（**線は置かない**・採否はポンが遊んで決める）。
前段の席は第148期の作法（帯A で線 → 帯B で +5.0pt の追試 → 行の狙いを人が見る）で、`速攻` 88.2 → 96.6 ／ `惨禍×被弾強化` 90.8 → 99.5（線の3位・カドを中央に残す）／ `毒→被弾強化` 44.4 → 70.4 ／ `突き出し` 69.8 → 78.6 ／ `縛め非収入型` 52.2 → 88.6、`火選り代金型` は据え置き（第148期と同じ理由）。
シオの版は `compare` 305 セル全文一致・J0 の台本の指紋（`shockdigest r225`・59,814 件）が実装の前後で全行一致・`retreat check` 46 / 46。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は3つ**——**(1) ガルド抜きの移動軸（前1 ハネ ／ 前3 バサ ／ 中央 ヨミ ／ 後1 シオ ／ 後3 セロ）× 9体の新兵 × 敵 200/115 の全員生存が J4 で 98.5%**（J1 33.0% → 緊急退避の J3 91.5%・勝率 100%）——参考のガルド入り（J4 96.0%）を上回る。
効いたのはほぼ全部が緊急退避で、段（J2）は +6.5pt。**(2) 緊急退避と移り木は足し算より大きく噛み合う**（緊急退避だけ +31.0・移り木だけ +25.5・両方 +84.0pt）——敵の単体は前列から狙うので下げた駒は狙われず、下げた入れ替えで移り木が入る（R331）。
**(3) 本編の波のほうが難しくなった**——第二波の粛が緊急退避を止め、第三波の渇きが移り木を止める（M-ハネ J4 の第三波 70.5%）。カドの台は惨禍が下げても減らず J4 78.0%。
**前段で `--map11-phase172` の関係の門が落ちた**（規定のセロの `EvadeSwap` が隣接を読む）ので `Map11Relations.Unresolved` に1行足した。予測 ○5 / △2 / ×3（外れた数値は3本とも緊急退避の効きを小さく見積もった側）
——経緯は design/PHASE225_RETREAT.md ／ 指示書は design/PHASE225_RETREAT_SPEC.md

**第224期は盤面を1ビットも動かしていない**（セロの版 F1〜F3・シオの版 H1/H2 を札で足した期。**線は置かず、規定のセロは E0・シオは V3 のまま**・5枚とも保持者 0 枚）。
`compare` 305 セル全文一致・F0（＝第223期 E2）・H0 の台本の指紋（`shockdigest f224`・388,170 件）が実装の前後で全行一致・`seroshio check` 37 / 37。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は3つ**——**(1) セロの火力は「段を早める」（F1・2/4/7）だけでほぼ決まる**（ポンの台で段2 の戦 21% → 57%・1ターン早く・与ダメ +27〜+32%）。
動かされるたび +2（F2）が +9〜+17% を足し、**段3 の 7 本（F3）は F2 とほぼ1ビットも違わない**（段3 に届く戦 2〜13%・乱れ撃ちは1手番に 3〜4 本で敵が尽きる・R277 の再発）。
F3 のセロの与ダメは F0 の 1.4〜1.5 倍だが**全台で2位のまま**（ヨミはまだ 1.7〜1.9 倍・ヨミの与ダメを 12〜17% 取り合う）。動くのは勝率ではなく全員生存（ポンの台 × 九/新兵 × 150/115 で E0 39.5 → F3 69.5%）。
**(2) シオの回復は3枚で最少、引き上げても最少**（H0 24〜38 ／ H2 34〜49 ／ リリ 58〜88 ／ ツギの破片 197〜285）。移り木の半分以上は満タンの駒に当たって溢れ、手当ては組み替えの 4 割強（シオ自身）とガルド（支援拒否）で外れ、**H1/H2 は勝率・全員生存を ±1pt しか動かさない**。
**(3) それでもシオの台はリリの台より全員生存が 11〜39pt 高い**——傷を集めるガルドはリリの回復を受け取らず（リリの台でガルドが 36〜54% 倒れる）、**シオは回復ではなく「傷ついたガルドを下げる」ことで守っている**（R330）。全員生存の最良はツギの台（板は支援拒否を通る・93〜100%）。
予測 ○4 / △1 / ×5（方向の見込みは全部当たり、数値の4本が外れた）——経緯は design/PHASE224_SERO_SHIO.md ／ 指示書は design/PHASE224_SERO_SHIO_SPEC.md

**第223期は前段で盤面を動かした——第222期の V3（シオに手番 `Regroup`・ヨミの薙ぎ `CreakSweep`）を規定にした（ポンの判断）。本編の逃げ上手のセロ（E1/E2）は札で足しただけで、規定のセロは E0（`Sniper` / `Coward`）のまま**（**線は置かない**・採否はポンが遊んで決める）。
前段で `compare` が動いたのはシオ・ヨミの3行（隊列崩し 第二波 99.5 → 99.0 ／ 突き出し 第五波 96.0 → 98.0 ／ 移動改 94.5/99.0/100/99.0 → 99.0/100/100/100）。
セロの版は `compare` 305 セル全文一致・E0 の台本の指紋（`shockdigest e223`・355,684 件）が実装の前後で全行一致・`sero check` 34 / 0。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は3つ**——**(1) 移動の台では E1 のセロは「落ちない2番手」**（ポンの台 × 9体の新兵でセロの倒れ 39.5 → 11.0%・全員生存 52.5 → 75.5%・与ダメ 91 → 138／戦）。
ただし与ダメは全台で2位のまま（1位のヨミの 3〜4 分の1）。回避の機会は前列のガルドが単体を庇うので 1戦 2.3〜2.8 回・段3 は 1% 以下。
**(2) 代金の入れ替えは移動の台では資産**——入れ替えを外した版（E1−）よりセロもシオも倒れにくい（シオの移り木が動かされた2体を癒す・R301 の再発）。
**(3) `compare` のセロの12行で下がった（平均 −1.5 〜 −13.8pt）のは代金ではなく外した臆病・後衛特化**（E1− も同じだけ下がる・`後衛特化+後備え` 86.4 → 39.5・R329）。
状態の矢（E2）は味方がセロに毒か火を書く行でだけ効く（`毒→被弾強化` +8.3 / +22.5pt）——指示書の S3（ベニ・ミオ・カタ）は第2〜3ターンで決着して矢が撃たれない（R207 の再発）。
予測 ○1 / △3 / ×2——経緯は design/PHASE223_SERO_EVADE.md ／ 指示書は design/PHASE223_SERO_EVADE_SPEC.md

**第222期は盤面を1ビットも動かしていない**（シオに手番・ヨミに薙ぎの版 V1〜V3b を札で足した期。**線は置かず、規定のシオ・ヨミは今のまま**・3枚とも保持者 0 枚）。
`compare` 305 セル全文一致・V0 の台本の指紋（`shockdigest d222`）が実装の前後で全行一致・`drift check` 32 / 0。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は3つ**——**(1) シオの手番（最も傷ついた味方を後ろの隣と入れ替える）は供給より先に守りとして効いた**（ポンの台 × 9体の新兵 × 敵 150/115 で勝率 55.5 → 76.0%・
**ガルドの倒れ 80% / 4.3T → 28% / 5.8T**）。下げた駒の最多はガルドで、庇いが傷を全部集めるので「最も傷ついた味方」が庇い手の写しになる（R328・下げている間の味方の被ダメ 52.5/T 対 0.0/T）。
本編の波ではシオが自分を下げる回が4割。**(2) ヨミが動かされる回数は 1.4〜1.6 倍・攻撃力 30 到達は 0.4〜0.7 ターン早い**。**(3) 薙ぎは9体の波で効き本編では小さい**（V2−V0 本編 +3.1〜+5.5 ／ 九/新兵 +12.0〜+29.0）、
両方（V3）は足し算より大きい（席を選んだ台で +42.0）。**閾値 20 と 30 は移動改では全列同値**——後1 のヨミは突き出し1回で 6 ＋ 22 ＋ 5 ＝ 33 と両方を越える（R277 の再発・第66期のスイッチと同じ形）。
**数値の予測を書く前に表を回してしまった**（方向の P1〜P5 だけ判定 ○4 / △1）——経緯は design/PHASE222_DRIFT.md ／ 指示書は design/PHASE222_DRIFT_SPEC.md

**第221期は盤面を1ビットも動かしていない**（敵専用の9枠の入口と9体の検証波を足した期。**線は置かない**・本編の5波は触らない）。
`EnemyWave`（席 0〜8 を直接指定・コンストラクタは private）と **`BattleEngine.MaterializeEnemy`（陣営を引数に取らない＝必ず敵陣営・陣形は X 字）**、
`EnemyCatalog.TestStages`（検証・九 / 新兵 ／ 検証・九 / 農兵 ／ 検証・五 / 新兵〈対照〉——**新しい数値の駒は0体**）。**プレイヤー側の `Formation` と盤面の表は1文字も触っていない。**
計数を1本（`BattleResult.PierceDeadEnds`）足しただけで、`compare` 305 セルと `docs/` 15 ファイルは全文一致、**本編5波を `EnemyWave` に写して新しい入口を通すと既存の入口と 61,000 戦で一致**。
**いちばん中身のある結果は3つ**——**(1) 9体の新兵が動かすのは勝率ではなく無傷**（61 行で勝率 99.5 → 86.0・全員生存 68.8 → 29.8、情報セル 1 → 18。雷の台は 9体でも全勝で全員生存だけ落ちる）。
**(2) 落ちるのは攻撃の型ではなく育つ軸**（9体でだけ負ける 7 行のうち 5 行が傷・弱体・被弾で育つ行・カドの 10 行は 1 セルも落ちない・予測の「範囲が得をする」は逆）。
**(3) 「倒れた瞬間の隣の平均」は陣が全滅する戦では盤の辺の数 ÷ 体数に固定される**（5体 1.20 ／ 9体 1.78・台にも倍率にも依らない＝第220期の 1.2 は盤の数・R327）。
雷の台は9体を1本の感電の連鎖でほぼ全部弾く（連鎖の平均 3.5 → 7.3 体）。9枠で振る舞いが変わる札（直していない）: 突き返しは ○前2 を選ばない・喧噪は敵の席 5〜8 を入れ替えない・背かれの餌は ○前2 が埋まると湧かない。
予測 ○4 / △3 / ×4。DemoApp で選べるようにする部分は Codex に依頼（design/CODEX_BRIEF_NINE_WAVE.md）——経緯は design/PHASE221_NINE_WAVE.md ／ 指示書は design/PHASE221_NINE_WAVE_SPEC.md

**第220期は前段で盤面を動かした——燃焼の脆さ F1（敵だけ 25%）を規定にし、ミオのフレーバーを「濁った水ほど、雷をよく通す。」に（ポンの判断）。澱みの爆発（B1・B2・B2x）は札で足しただけで規定は B0（爆ぜない）のまま**（**線は置かない**・採否はポンが遊んで決める）。
前段で `compare` が動いたのは燃焼の付く 19 行（第219期の F1 と同じ向き）。爆発の B0 は前段と `compare` 305 セル全文一致・台本 1,000 戦全行一致、印の駒が倒れない戦は B1〜B2x で台本ごと一致、`burst check` 59 / 59。
**いちばん中身のある結果は3つ**——**(1) 倒れた敵のほぼ全員が爆ぜる**（雷の台で1戦 4.4〜5.0 回）が、**1本の連鎖で2体以上が爆ぜるのは 1〜4 割**——倒れる瞬間の隣は平均 1.2 体・35% は 0 体。
**(2) 連鎖の中では育たず、戦の中で育つ**（段 2 の1発は段 1 より小さいのが 18 行中 12 行、戦の 3 本目の連鎖の1発は1本目の 3〜19 倍・R326）——印は爆発の後に生き残りへ移るから。
**(3) 勝率はほぼ B0 → B1 で決まり、B2 は決着と後半の派手さ**（1発 2〜3 倍・決着 −0〜0.4 T 追加）。`compare` はミオの行が天井で1セルしか動かない。ラウは感電を弾かず（0.01 回/戦）燃料を積む（1発 1.3〜1.7 倍）。B2x は雷の台では味方で1度も爆ぜない。
予測 ○3 / △3 / ×1——経緯は design/PHASE220_MIRE_BURST.md ／ 指示書は design/PHASE220_MIRE_BURST_SPEC.md
**追記: ポンの判断で B2（`MireBurstStack`）をミオの規定にした**（`units.md` のミオに「印を持つ敵が倒れると、澱みが爆ぜて隣の敵を傷つける」）。`compare` で動いたのは2セル（`毒+耐久` 第五波 99.5 → 100.0 ／ `刻み×澱み` 第三波 19.5 → 21.0・第220期の表の B2 の列と一致）。**器具の B0 は爆発の札を抜いた駒に固定した**（`BurstDiag.MioBase`）ので、`burst run` は追記の前と所要秒数の1行以外全文一致する。`shockdigest m219 cat` は規定のミオを引くので、追記の後は第218期の M5（`m5`）と一致しない（爆発の分だけ違うのが正しい）

**第219期は2段で盤面を動かした——前段でミオを M5 に規定化（ポンの判断）し、燃焼の脆さは F0 のまま残置した**（F1〜F4 は `EmberRule.Scorched`・**線は置かない**・採否はポンが遊んで決める）。
前段は第218期の M5 と台本が 1,000 戦で全行一致（`shockdigest m219`）、`compare` で動いたのはミオの3行（`毒+耐久` 第五波 76.5 → 94.5 ／ `追撃×毒` 77.0 → 100.0 ／ `刻み×澱み` +1〜+4）。
脆さの F0 は前段と `compare` 305 セル全文一致・燃焼が1度も付かない 7,960 戦は F1〜F4 で台本ごと一致・`scorch check` 57 / 57。**`Run` の引数は増やしていない**（熾火の窓口 `EmberRule` に同居）。
**いちばん中身のある結果は3つ**——**(1) 敵だけの脆さは燃焼の書き手自身を強くする**（`compare` の火の付く 22 行で F1 +9.3 ／ F2 +13.2pt・上位はゾトの死軸とボルグの行 +17〜+33pt。
ベニ・ミオの行は既に天井。雷の台 H1・H2 では脆さの 8 割が雷・放電・毒の刻みに乗って1戦 213〜224 点——ただし倍率 150 でも勝率は天井で、効きは決着 4.0 → 3.3 ターン）。
**(2) 両方に掛けると純損**（F3 −4.0 ／ F4 −4.9pt）——**燃焼の書き手3枚（ボルグ・ゾト・ベニ）は3枚とも味方にも火を書く**（R324）。ベニの結界の内側は回復が増えるが、火を分けられた味方は敵の一撃でも脆い（H2 X字の全員生存 F4 で 45.0 → 24.4%）。
**(3) 第四波（軛）が最も動く**（F2 +20.8pt）——死軸の行は脆さの分の 49〜69% を軛に切られながら、軛の重装兵を倒せるようになった（`死の連鎖` 33.0 → 93.0%・R325）。
切り上げで小さい刻みが伸びる（燃焼 6 は F1 で 8＝実効 33%）。情報セルは F1 −5 ／ F2 −10。予測 ○4 / △2 / ×3——経緯は design/PHASE219_SCORCH.md ／ 指示書は design/PHASE219_SCORCH_SPEC.md

**第218期も盤面を1ビットも動かしていない**（澱みのミオの版 M1〜M5 を札で足した期。**線は置かず、規定は M0 のまま**・6枚とも保持者 0 枚）。
`compare` 305 セル全文一致・M0 の台本の指紋（`shockdigest m218`・800 戦）と `w217` は実装の前後で全行一致・`mire check` ok=True。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は3つ**——**(1) ミオが自分で感電を弾く（叩きつけ・M1）のは、殴る駒が1枚もいない台だけ**（1戦 0.9〜1.0 回・その痺れの 81〜100% が敵の手番の前）。
ポンの席ではグザ（速5）がカタの感電の 80% を先に弾いていて、ミオ（速8）の番に残っていない（Phase 0 Q0-1）。**(2) 印を放電で運ぶ（M4）が桁で効く**——グザ・トウの殴りが起こした連鎖に乗って
1戦 9〜14 個の印を配り、グザの台では2ターン目の刻みが 3.6〜4.2 倍・決着が約1ターン縮む・味方の被ダメ −7〜−33%（R322）。**(3) 通電（M2）はほとんど何も弾かない**——
中心が弾ければ放電の連鎖が隣の感電を先に全部弾くので、勝率は全台で M1 と小数第1位まで同じ（R323）。デバフ（M3）は小さい（味方の被ダメ −0.2〜−5%・第二波の1ターン目も −2.2〜−2.6%）、
両方に効く版（M3x）はカタの雷を 1戦 19〜37 削って2台で −3.9 / −6.1pt、倒れたら移る（M5）はカタのいない毒の行でだけ効く（+9.8 / +16.3pt）。
**倍率 150 でも M4 の席は8つとも 200 / 200 で同値 8〜64 通り**（R276 の再発）、**パターン2の台は seed でほとんど結果が変わらない**ので、M4 のために選んだ席の版の差は割り引いて読む。
予測は ○3 / △3——経緯は design/PHASE218_MIO_CONDUCT.md ／ 指示書は design/PHASE218_MIO_CONDUCT_SPEC.md

**第217期も盤面を1ビットも動かしていない**（責め苦のシガを「電気鞭のシガ」に作り直す版 G1〜G3H ＋ 参考 G3K を札で足した期。**線は置かず、規定は `[Torment, Shame]` のまま**・5枚とも保持者 0 枚）。
`compare` 305 セル全文一致・G0 の台本の指紋（`shockdigest w217`・800 戦）は実装の前後で全行一致。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は3つ**——**(1) 追い打ちを「2倍の1発」にまとめると、判定の時点が当てた後から当てる前に移る**（R320）。雷の台では今のシガの追い打ちの 93〜100% が
「シガ自身の一撃で弾けて痺れた相手」に出ていて、G1 の2倍は追い打ちより 16〜46% 少ない（与ダメ −1〜−20%・勝率はシガで決まっていないので動かない）。
**(2) 鞭（常時薙ぎ）で与ダメは +50〜+65%、カタのいない `責め苦` で +8.1pt**（倍率 150）。ただし**1振りで弾かせる感電は増えない**——主目標を弾けば放電で連鎖が敵陣を一周する。
**電気鞭はシガがカタの隣にいるときだけ出て**、カタの代金を弾薬に変える（シガがもらう感電 1.0 → 3.0/戦・味方に残る感電 −0.07〜−0.45）。怖気づきは G0 から 0 に近く、消すものが無かった。
**(3) 「同じ敵が続けて手番を失う」は G0 の時点で X字の 89〜94% の戦に既にある**（カタの S2 だけで回る・R321）。G3H（敵味方を問わない盤面のハメ防止）はそれを全部止めて勝率を最大 −11.8pt 下げる。
**指示書の席の選び方（倍率 115 で勝ち数最大）は天井で同値 11〜76 通りになり、列挙順が席を決めた**（R276 の再発）——参考に倍率 150 で選び直した席も並べた。
予測は ○3 / △1 / ×2 ＋ 参考 ○1——経緯は design/PHASE217_SHIGA_WHIP.md ／ 指示書は design/PHASE217_SHIGA_WHIP_SPEC.md
**追記: ポンの判断でシガの規定を G3K（`[Scourge, Shame, Lash, LiveWire, ScourgeShock]`・攻撃型は `Def.Pattern` の薙ぎ）にし、名前を「電気鞭のシガ」・文面を報告 §8 の候補にした——ここで盤面が動いた。**
`compare` で動いたのはシガの2行だけ（`責め苦 (トウ×シガ)` 第五波 86.5 → 91.0 ／ `裂き×責め苦` 第二波 37.5 → 50.5・第三波 10.0 → 18.0）。
**旧の札 `Torment` は定義だけ残す（保持者 0 枚）・`LiveWireGuard` も保持者 0 枚。** 器具の G0 は `WhipDiag.G0Def`（`[Torment, Shame]`・単体）に固定したので、`whip run` と `shockdigest w217` は追記の前と全文一致する。
規定のシガと版 G3K（単体 ＋ `Lash`）は 1,200 戦で勝敗・決着ターン・与ダメが一致（`whip check` (1'')）

**第216期も盤面を1ビットも動かしていない**（ベニの開戦の撒き O1〜O4・感電で痺れる S1〜S3 を札で足し、雷の編成の2枠を比べた期。**線は置かない・規定は第215期のまま**・7枚とも保持者 0 枚）。
`compare` 305 セル全文一致・O0・S0 の台本の指紋（`shockdigest t216`）は Phase 0 と全行一致。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は3つ**——**(1) グザのいる台では開戦の撒きは1ターン目の雷を動かさない**（グザの瘴気は `OnTurnStart` で1ターン目の頭に既に全員へ毒を書いている）。
効くのは**グザのいない台C**（1ターン目の雷 1発 → 5体）と、**毒 3 の O3・火の O4**（台A 倍率 150 で 77.9 → 99.6 ／ 100.0）。O3 は味方への毒が反転で溢れて紅蓮が1ターン目に溜まり、
同速のベニがカタより先に動いた回だけ敵に火が付く（同速の混ぜ方で割れる）。**(2) 痺れは S2（全員）が S1（起点だけ）より良い**——味方の連鎖は小さく多い（1回 1.0 体）、敵の連鎖は大きい（3.4 体）ので、
起点だけだと味方ばかり止まる。殴る駒のいる台1・台3 は S2 で倍率 150 でも全勝に近い（台1 X 全員生存 18.6 → 100.0）。**(3) 弾く役が自陣で痺れると連鎖ごと消える**（R319）——台C の P2 はカタが中央で味方全員に感電が付き、
唯一の弾く役トウが止まって**敵の連鎖 1.27 → 0.08**、S2 で勝率 67.0 → 28.0。表G（15 通りの2枠）では候補（O2・S2）で**グザ無しのトウ・クグ／クビ・トウが倍率 150 で 72〜93%**、スィド・ネルは下がる。
予測は ○3 / △3 / ×0——経緯は design/PHASE216_OPENING_STUN.md ／ 指示書は design/PHASE216_OPENING_STUN_SPEC.md
**追記: ポンの判断で O4（ベニ・`GurenOpeningBurn`）と S2（カタ・`ShockStunAll`）を規定にした——ここで初めて盤面が動いた。** `compare` で動いたのは `毒+耐久 (ベニ×トウ)` の1行だけ
（96.5 / 77.5 / 100.0 / 25.0 → 100.0 / 100.0 / 100.0 / 76.5・カタは `compare` に在席 0 枠・ベニのもう1行 `毒+ベニ+ラウ` は動かない）。
診断（`shock run216` / `run216 g`）は O0・S0 を**規定から版の札を抜いた駒**に直したので、表は採用前と全文一致する。**Codex の確認の場面3つ（`BeniMioCheck` / `DischargeCheck` / `SpecialsCheck`）は新しい規定で陽性対照が落ちる**（旧のカタログでは通る・Codex のファイルなので触っていない）

**第214期も盤面を1ビットも動かしていない**（新しい状態異常「感電」と雷のカタ・ススを血詠みのアカへ。**線は置かない**）。
`compare` 305 セルは第213期の `docs/balance.md` と**全文一致**（カタは `Presets` に1行も居ない）。**旧カタ（K0）とアカの台本は第213期と指紋が一致**
（`shockdigest`・400 戦 ／ 300 戦・第213期の worktree で同じファイルを回して突き合わせた）。**`Run` の引数は増やしていない。**
カタは Id `kata` のまま**雷のカタ**に作り直し（攻 3 → 6・`[Thunder, ThunderLeak]`）、旧カタは `UnitCatalog.KataOld`（`All` に入れない・旧カタを使う診断はそちらへ）。
**スス → 血詠みのアカは名前・文面だけ**（Id `susu`・札・数値・台本の文字列＝行動の札「灰に手を伸ばした」・`AshActionLabels`・状態の表示「灰」はそのまま）。
**いちばん中身のある結果は3つ**——**(1) 雷は強い**（台3＝元の行 20.0% の1枠を替えると X 字で **99.5%**・同じ席の旧カタは 16.5%。
与ダメは雷 122 ＋ 敵の放電 118／戦）が、**代金は全員生存に出る**（台1 X の全員生存 マイナスなし 92.1 → 41.4）。
**(2) 弾く役は攻撃型ではなく行動順で決まる**（R317）——台3 の敵陣の連鎖の起点はムド（暴発）48%・グザ（速5）11%で、**ボルグ（速8・カタより先に動く）は上位5に入らない**。
感電は付いた手番のうちに弾かれるので、刻みでも弾ける版（K2）は敵の連鎖が ×1.03 にしかならない。
**(3) 敵のパターン3 のほうがよく連鎖する**——X 字は雷の跳ねが同点を席番号で割るので中央へ先に跳び、**跳ねた雷の 48〜82% が後1 か後3 を1体取り残す**（パターン3 は 0%・R276 の再発）。
予測は ○2 / △2 / ×2——経緯は design/PHASE214_KATA_SHOCK.md ／ 指示書は design/PHASE214_KATA_SHOCK_SPEC.md ／ 再生の材料は design/PHASE214_CODEX_MEMO.md

**第203期も盤面を1ビットも動かしていない**（敵にパターン3＝前衛1枚を持たせ、第三波・第五波の写しを元の波と並べた期。**線は置かない**）。
`compare` 305 セルは `docs/balance.md` と**0 件差分**（元の5波は触らない・背かれの餌の席は X 字では ○前2 のまま）。**`Run` の引数は増やしていない。**
写しは**駒も数値も波ルールも元のまま**で、席だけを測る前に固定した（元の前1 → C、前3・中央 → 中衛、後1・後3 → 後衛）。
**いちばん中身のある結果は、前衛1枚の敵が易しくなったこと**——`compare` 61 行の平均は **三 82.0 → 87.9・五 63.6 → 75.9**（五は 45 行が上がり 9 行が下がる・r 0.84〜0.85）、
新しく生まれたのは勝者だけ（写しでだけ 100% が 10 / 5 行・写しでだけ 0% は 0 行）。帳簿で読めるのは3つ——前列の全滅が 三 3.39 → 2.57・五 3.21 → 1.79 ターンに早まる／
崩れた後の薙ぎ1回が 1.25〜1.40 → 2.75〜2.83 体（一般規則の薙ぎは中衛から後衛まで届く）／**殉教の庇いは 1.204 → 0.000 回/戦**（唯一の前衛は必ず自分が主目標・R310）。
群で分けると生の pt は薙ぎ・全体が最大（+10.6 / +19.8）だが、余地で割ると貫きの群と同じで、**分かれ目は「範囲を1つでも持つか」**（単体だけの群の取り分 0.16〜0.17 は他の3分の1）。
**ハネの突き返しはパターン3の敵に1度も働かない**（`突き返し` 三 −10.5・五 −12.5）。予測は指示書側 ○1 / △1 / ×3・Claude Code 側 ○6 / △1 / ×1
——経緯は design/PHASE203_ENEMY_P3.md ／ 指示書は design/PHASE203_ENEMY_P3_SPEC.md

**第202期はスィドの在席行とパターン2の戦だけが動いた**（パターン2の貫きを「向かいの敵」に・スィドを S+反 に・再生の席札を編成画面の名前に。**線は置かない**）。
`compare` で動いたのは2セル（`毒+ベニ+ラウ` 第五波 98.5 → 100.0 ／ `毒爆弾` 第五波 99.5 → 100.0）で、**スィドを含まない 57 行は 285 セル 0 件差分**、スィドを S に戻すと第201期と 61 行一致。
全61行 **99.9 / 77.5 / 82.0 / 67.5 / 63.6**・**主判定19行は 100 / 72.1 / 82.2 / 74.6 / 64.2 で動かない**（余裕 +31.0pt）・情報セル 140 → 138・第五波 95% 超 16 → 16。**`Run` の引数は増やしていない。**
**いちばん中身のある結果は2つ**——**(1) 偏りは消えず、向きが変わって盤面から読めるようになった**（貫きの当たり 中衛・上 83.6% → 中衛・下 70.2%。敵の貫き持ちは第二波・第五波が後3・第三波が後1。
上下を入れ替えた差の平均 9.9 → 4.9pt・10pt 超 8 → 2・`礫・ゴルム` +57.4 → +7.9。ただし `礫・ガルド` +8.5 → +24.5 と新しく大きくなった差もある・R309）。
**(2) S+反 は前衛1枚のスィドに効き、X 字との差が逆転した**（表A の6行平均 P2 96.4 対 X 93.7・第201期は −2.8）。貫きだけの効き（スィド S のまま）は表A +0.3・表B ±1.2pt。
台本で貫きの経路を規則から引き直すと 27,647 回で外れ 0（反対側 589・交互 80）。第201期の列は表A・表B とも小数第1位まで再現した（`Diamond201`）
——経緯は design/PHASE202_PIERCE_SID.md ／ 指示書は design/PHASE202_PIERCE_SID_SPEC.md

**第201期も盤面を1ビットも動かしていない**（パターン2を編成画面で選べるようにし、席を選んで測り直した期。**線は置かない**）。
`compare` 305 セルは第200期の `docs/balance.md` と**0 件差分**。`BattleCore` で足したのは表示名の表（`FormationShape.FrameNames`）1本だけ。
**席の選び方は測る前に固定した**——120 通り × 第2〜5波 × seed 0..49 の勝ち数が最大の並びを選び、seed 100..299 で測る（`form2 run201`・52 秒）。
**いちばん中身のある結果は3つ**——**(1) 席を選ぶと X 字もパターン2も同じだけ上がる**（毒パ6行 P2 72.7 → 82.2・X 76.1 → 85.0・差 −3.4 → −2.8）。
**(2) 第200期のガルドの落ち込みは陣形ではなく席のせいだった**（P2・ガルド 72.9 → 93.7・X との差 −3.6・`燃焼` 10.2 → 98.1 はガルドを前衛から外しただけ）。
ほかのタンクも上がり（ゴルム 79.8・ササ 78.5・スィド 72.9）、「ガルド − 3枚平均」は +17.2 → +16.6 でほとんど動かない。
**前衛に選ばれるのは耐える駒とは限らない**——タンクが前衛に座ったのは 24 並び中 10 並びで、先に倒れる駒（セロ・ウロ・トウ）を前衛に置く並びがその行の最良になる（R308）。
**(3) パターン2は上下が対称でない**（鏡像の勝率が `礫・ゴルム` 61.0 対 2.0。貫きの同数は必ず 1-2 レーン・R276 の再発）。
スィドの版は前衛スィドの7行平均で S 79.5 ／ **S+反 89.9** ／ S+HP 88.6、2ターン目までの倒れは **S+HP 49.1%** が最小（第196期と同じ向き）。
**作戦マップの部隊の陣形は次期**——経緯は design/PHASE201_FORMATION2B.md ／ 指示書は design/PHASE201_FORMATION2B_SPEC.md

**第200期も盤面を1ビットも動かしていない**（味方の陣形「パターン2（ひし形・前衛1枚）」を足した期。**線は置かない**——採否はポンが遊んで決める）。
`compare` 305 セルは第199期の `docs/balance.md` と**0 件差分**——X 字の隊は1ビットも動かない（`FormationShape.X` が `FormationRules` の表をそのまま引く）。
**`Run` の引数は増やしていない**（陣形は `Formation.Shape` → `UnitState.Shape` で運ぶ）。
**いちばん中身のある結果は2つ**——**(1) 前衛1枚の毒パは「前衛が倒れるか」の二値で行が割れる**（D スィド・C ベニ。7 行中 `毒` +17.1・`毒+耐久` +15.4 の2行は
第2〜5波をほぼ全勝、残りの4行はスィドが2ターンまでに落ちて特定の波が 0 に落ちる・平均は X・スィドより −3.2pt）。
**(2) 「ガルド − 他のタンク」の差は +27.5 → +17.2 に縮んだが、ガルドが 94.2 → 73.0 に落ちたからで、他のタンクも下がった**（R307）——P2 で上がったタンクは**ササだけ**
（63.0 → 68.6・`礫` では P2・ササ 90.9 が P2・ガルド 62.1 を抜く）。**薙ぎ1回に当たる味方は 1.91 → 3.35 人**、P2・ガルドの落ち幅は第5波（範囲 3 本）が最大 −32.8pt。
**P2 の値は席を選んでいない**（残りの駒は X 字の席の順で詰めた）。DemoApp は再生だけ（`--demo-shape=p2`）で、編成画面は次期
——経緯は design/PHASE200_FORMATION2.md ／ 指示書は design/PHASE200_FORMATION2_SPEC.md

**第188期も盤面を1ビットも動かしていない**（ナタの枠に新駒・触媒のカタ。**測る期ではない**——線は置かず、採否はポンが遊んで決める）。
`compare` 305 セルは `docs/balance.md` と**全文一致**（カタは `Presets` に1行も居ない）。
**手番で攻撃せず、敵全体の毒と燃焼をその場でもう1回働かせる**（層も残りターンも減らさない・毒と燃焼を両方帯びた敵には ×2）、
**代金は味方の毒と燃焼も1回働くこと**（倍は掛けない）。札は `Catalyst` / `Backfire` の2枚（外せば `yP`）。
**判定は `BattleContext.Detonate` の1箇所**で、**`TickStatuses` は1文字も触っていない**（1体ぶんの刻みの本体を写しただけ。
出どころは null ＝ 撃破者なし・順は 敵全体 → 味方全体・乱数を引かない）。**`Run` の引数は1本も増やしていない。**
**いちばん中身のある結果は2つ**——**(1) 両方持ちを作るのは「毒×燃焼の軸」ではなく「敵全体に書く書き手の組」**（R299。
グザ＋ボルグの台は両方持ち 2.44/戦・倍の割合 25% で、**カタ版は5波すべて 0.0%**（代金を外すと 4.9%）——ボルグは隣の味方も燃やす。
グザ＋ゾトの台が 4.61/戦・48%）。**(2) 代金は同席で決まる**——`compare` の毒・燃焼の 27 行で1枚をカタに替えると、
機構だけの値（同じ席の素体比）は平均 **+3.1pt**（正 14 ／ 負 11）、代金は平均 **−5.5pt**、
**ベニ（味方の毒 ×2）を含む `毒+耐久` で代金 −22.8pt・味方への被害 77.4/戦が最大**。いちばん伸びたのは `追撃×毒` の **+56.4pt**。
**診断台3つは素体が床に張り付いた**（R146 の再発）ので勝率の Δ は「床から持ち上げたか」しか読めない
——経緯は design/PHASE188_KATA.md ／ 指示書は design/PHASE188_KATA_SPEC.md

**第179期も盤面を1ビットも動かしていない**（A群の転生1枚目・拾い屋のスス。**測る期ではない**
——指示書 §0 が「線は置かない」と決めてある。回帰確認と変化表だけで、採否はポンが遊んで決める）。
`compare` 305 セルは `docs/balance.md` と**バイト単位で一致**し、**`AshRule` を3版に振っても 305 セル 0 件**
（**スス は `Presets` に1行も居ない**）。**`docs/` で動いたのは 6 ファイルだけ**——
`units.md`（キリの行が消えてススの行が入る ＋ `Rend` / `ThinBlade` の保持者が `-` になる）／
`watch.md`（`StatusKeys` が 13 → 14・灰の行）／`quality.md`（`OnDeath` を上書きする札が 7 → 8）／
`crossing.md`（Q2 の分母が 17 → 16 行。**キリを外したので `裂き` 行の軸が1本減った**）／
`stock.md`（52 枚の表のキリ → スス）／`roster_audit.md`（同上。**スス の列は既存の器具では埋まらないので `—`**）。
**`balance.md` / `chain.md` / `ablation.md` / `pulse.md` / `engage.md` / `layout.md` / `reseat.md` / `harm.md` は 0 行差分。**
**ロスターは キリ → スス（52 枚のまま・3度目の入れ替え）**で、キリは `Retired` へ移したが
**`Presets` には残る**（`compare` 2 行 ＝ `裂き (キリ×エグ)` / `裂き×責め苦`）。
**規則は `StatusKeys.Ash` と `AshRule` の2つだけ**——溜めるのは `ApplyDamage` が HP を引いた直後の
`NoteAsh` 1箇所（**実額**。惨禍・据え・散開・萎縮・肩代わり・破片・受け流し・上限を全部通った後）で、
**撒く側・降らす側は `AshTrait` の中**にある。**`Run` の引数を1本だけ増やした**
——第138期は `ShrapnelRule` に畳んだが、**他人の型にフィールドを足すと `docs/rules.md` の
その行の既定値が動き、規約 (G8) の必須3 が偽になる**（あのときの真因＝スタックは第139期に解けている）。
**いちばん中身のある結果は3つ**——
**(1) 燃焼軸の変換器としては素直に効く**（`死軸×ヒヨ` **+22.1pt** ／ `毒+耐久` +6.8 ／
`火選り` +4.9 ／ `燃焼` +1.5。**カド軸の2行だけが +1.4 / −0.5 で動かない**
——あの2行は第二波が 0.0% に張り付いていて〔第27期の粛 × カド〕、灰の出る前に会戦が終わる）。
**(2) マイナスがほとんど代金になっていない**（R286）——`FalloutOnDeath` を外した対照との差は
**6 行中 5 行で ±0.0pt**（残る1行も −0.9pt）。**速6 で毎手番に吐き切る**ので、
抱えたまま倒れる灰は 0.2〜8.8 / 戦 ＝ **撒いた量の 1〜35% しか無い**。
**追補で手番を「溜める → 投げる」の2拍にしてこれを直した**（`AshRule.ThrowEvery`・**既定 2**。
**1 にすると追補前と1ビットも違わない**——実測で帳簿の 12 列が全行一致する）。
**溜める番は通常攻撃も振らない**（灰 0 でも同じ）。**周期は `UnitDef.Actions` の要素数では表さない**
——あちらは静的なので**規則では振れない**（第60期）。だから `AshTrait` が
`UnitState.Counters` で数え、札は**どちらの拍でも嘘にならない中立の1行**にしてある。
**代金は実際に出た**——`FalloutOnDeath` を外した対照との差が
**燃焼 −8.4 ／ 反撃改 −5.1 ／ 死軸×ヒヨ −3.1 ／ 毒+耐久 −1.6pt**（既定1 では 7 行中 6 行が 0.0）。
**抱えたまま倒れた灰は 2004 → 5289（2.6 倍）**、`反撃改` では**降った試行が 50.2% → 71.4%**。
**ただし代金は投げる回数の半減とセットで来る**——`燃焼` は第五波が **94.0 → 52.0%**
（Δ +1.5 → **−10.5pt**）まで落ち、**プラスも半分になっている**（与えた総害 183.4 → 154.9）。
**R286 は「在庫が乗っている時間を延ばせば代金は出る」の側で裏付いた。**
**代金の実験台として足した `惨禍×死の連鎖` は空振りした**——味方由来ダメージが 61 行で最大（291.1/戦）
なのに**降った試行 0.1% / 代金 0.0pt** で、**その行ではススが倒れない**（R286 の分母は
「自傷の量」ではなく「保持者が抱えたまま落ちるか」である）。
**(3) 全体攻撃としては体数にほぼ比例する**——`死軸×ヒヨ` の 総害 ÷ 撒いた灰 は
**3体 3.00 → 4体 3.99 → 5体 4.97**。**ただし弱い行では 2.4〜3.5 で頭打ちになる**（過剰殺傷）。
**代わりに払ったのは情報セル**——変化表の 6 行のうち **4 行が第2〜5波すべて 100.0%** に張り付く。
**踏んだ穴は1つ**——`checkup` の札の分類表（`hcLabel`）に `Ash` を足し忘れて
`checkup ideal` が「分類の無い札がある」で止まり、**それを呼ぶ `roster audit` が道連れ**になった
（第132期 段0-a とまったく同じ形。**`sweep` ではなく `docs/` の再生成が捕まえた**）
——経緯は design/PHASE179_SUSU.md ／ 指示書は design/PHASE179_SUSU_SPEC.md

**第177期も盤面を1ビットも動かしていない**（敵の拠点を遊ぶ側へ載せ、15 枚から自分で組めるようにする期。
**測る期ではない**——指示書 §0 が「器具で線を引いてから画面に出す」形をやめ、
**構想どおりの値をそのまま入れて遊んで直す**と決めた。線・予測・掃引は1つも無い）。
**`BattleCore` の差分は 0 行**——`compare` 305 セルは `docs/balance.md` と 0 件差分、
**`--map11-verify`（800 seed）と `--map11-time` は第176期時点の出力と行単位で完全一致**、
**`--map11-phase176` の Q0-1（`PortalOn = false` 対 第175期）は 18 量すべて差 0**。
**`docs/` で増えたのは `roster_audit.md` の1ファイルだけ**で、
**既存の 13 ファイルは再生成して全部 0 行差分**（`rules.md` は `CLAUDE.md` の後に生成した）。
触ったのは `DemoApp` の 5 ファイルと新規の `Map11Smoke.cs`、`BattleSim/Modes/Roster.cs` だけ。
**第176期との最大の違いは「遊べるようになったこと」**——あの期は `PortalRule.Off` のままだった。
**いちばん中身のある結果は3つ**——
**(1) 「奥の拠点を獲る」は「全部倒す」の別名になっている**（R280）。
**敵は必ず味方の拠点へ向かって歩き、味方は追い越せない**ので、
**ポータルに辿り着けた時点で手前の4部隊は全部倒れている**——
**S = 8 ではその時点でまだ1部隊も湧いていない**（自動の通し確認は
**6 作戦ターン・湧き 0・迎撃 0** で踏破した）。**勝ち条件の2つが同じ1つに潰れている。**
**(2) ワープと第2拠点は、いまの数値では使う場面が構造的に稀**
——自己検査 (c)（制圧 → ワープ → 第2拠点で組み直し → 勝利）を成立させるのに、
**「湧きが 1 部隊出て、そいつがポータルのマスから離れるまで道の奥で待つ」方針を書かねばならなかった**。
**(3) その待つ方針でも 3 回に 2 回は負ける**（seed 64 本で 制圧 39 / ワープ 39 /
第2拠点の組み直し 35 / **勝ち 22**）——待つあいだに湧きが拠点へ着き、
**残した隊が削られる**（R279 がそのまま効いている。**線には使わない**）。
**指示書が書いていなかったところを1つ決めた**——**制圧した瞬間にリキャストを 0 へ戻す**
（敵の湧きの残り最大 8 ターンを引き継ぐと、頼んでいない代金になる）。
**踏んだ穴は3つ**——通しの札を `Main.cs` の早送りの一覧へ入れ忘れて
**1戦目から先へ進まなくなった**（R195 の再発。**エラーも警告も出ない**）／
**作り直される画面のインスタンスの欄に通しの印を置いて1戦ごとに消えた**（R282）／
**`CanWarp`（できるか）を「ワープした」の記録に使った**（R281）。
**`docs/roster_audit.md` を足した**（§4・`roster audit`・130 秒）——
**新しい測定は0件**で、`checkup ideal` と `stage catalog` を**そのまま呼んで**表に集めるだけ。
**素体より弱い駒は 7 / 52 枚。判断は書いていない**（候補の選定は次の期）。
**ポンが3巡遊んだ**（seed 745648 / 402295 / 997553）——
**3 巡すべて湧き 0 部隊・制圧は 作戦ターン 4 / 4〜5 / 5** で、
**(1) が人の手でも再現した**。**S = 8 は「長い」のではなく「効いていない」**
——**いまのポータルは「奥にある関門」ではなく「道を抜いた証明書」**である。
**(2) は半分外れていた**——**3 巡目は「最も有効的なワープの使い方ができた」**との評で、
**制圧した控え隊が第2拠点から拠点へ戻り、2人目の迎撃役になって最後の敵を抜いた**。
**器具は「攻めの足」としてしか試しておらず、人は「守りの増援」に使った。**
**(3)（3 回に 2 回負ける）は再現しない**——あれは「わざと湧きを待つ」方針の数字である。
**次の期の転生候補の1枚目は突き返しのハネ**（観察ログ 問い5）——
「余り物的に入れた。ウツへのデバフを期待したがバサとの入れ替えでうまく噛み合わなかった」で、
**`docs/roster_audit.md` の4列が全部同じ向きを指す**
（理想台の帰属 +0.38 ／ `checkup` 単独 −3.59 で「転生」／列レンジ 29.0 ／
第172期 部C で同じ枠をクビに替えると 2 本抜き +34.5pt・R266）。
**ポンの体感と第172期の実測（R267「育てたのは供給ではなく生存時間」）が同じ形で一致した。**
**「自分で組む」は、いまの形では判断になっていない**
——1 巡目の編成はプリセットとの差が**ガルドとドルガの交換 1 組だけ**で、
**余った駒は 0 枚**（3 隊 × 5 席に 15 枚をちょうど配り切る）。**捨てる判断が発生しない。**
**そしてポンの2巡目で画面のバグが出た**（R283）——
**「▶ 進める」が止まる理由を見るより先に「終わったか」を見ていなかった**ので、
**制圧した瞬間に勝つ通し（＝いちばんふつうの勝ち方）では結果画面が出ず、
`Finished` でボタンも無効になって先へ進む手が1つも無くなっていた**。
**通し確認 6 本は1つも鳴らなかった**——**どれも `AutoStep` という別のループ**で、
`RunUntilEvent` も `StopReason` も1度も通らない。
**直し（1 行）と、ボタンの経路を通す門（`--map11-run-smoke`）を足した**
——**門が本物かは直しを外して確かめた**（`ok=False reason=finished-without-result`）
——経緯は design/PHASE177_PORTAL_DRAFT.md ／
ポンが遊んだ記録は design/PHASE177_WATCH_LOG.md

**第176期も盤面を1ビットも動かしていない**（敵の拠点＝ワープポータルを置く期。**段1 の本丸は ×**）。
**`BattleCore` / `docs/` の差分は 0 行**——`compare` を再生成すると `docs/balance.md` と**完全一致**（305 セル 0 件）、
**`--map11-verify`（800 seed）の5つの量は第169期と差 0.0pt**、
**`PortalOn = false` は第175期の 18 量（3 方針 × 踏破/陥落/戦闘/部分点/作戦T/迎撃）すべてと一致**する。
触ったのは `DemoApp` の 5 ファイルと新規の `Map11Portal.cs` だけで、**遊べるマップは `PortalRule.Off` のまま**
——**いま起動して遊べるものは第175期とまったく同じである。**
**段2（画面）は回していない**（指示書 §3 の「本丸が ○ のときだけ」）。
**規則は `Map11State` の中だけに足した**（`PortalRule` ／ 敵の拠点のマス `Map11.PortalCell` ／
湧き `SpawnIfDue`（**北と南を交互**・中身は既存の `EnemyCatalog.Vanguards` で**新しい敵は1体も作っていない**）／
列（**最初からいる4部隊の規則は第175期のまま**・湧きは前が詰まっていれば待つ）／
制圧 `TryCapture`（**1箇所だけ**）／第2拠点（休む・組み直す）／ワープ（`Map11Orders.Order.Warp`）／
勝敗（拠点ありは「**制圧 ＋ 盤上の敵 0**」））。
**戦闘回数の上限だけは拠点ありで 24 → 120 にした**——24 のままでは
「湧きに押し切られた」と「戦闘の上限に当たった」が区別できず、**膠着率（線1 が読む量）が器具の都合で作られてしまう**。
**いちばん中身のある結果は3つ**——
**(1) 待ちは死んだ**（上手い籠城の踏破率 **99.2% → 0.0%**・陥落 90.9〜100%）。
**ただし「殺した」のは勝ち条件を変えたからで、湧きの圧力はその上乗せ**である
——線1 で本当に測れたのは**膠着が残らないこと**だけ（S = 2 で 0.0%・S = 6 で 9.1%／帯B 11.2% ＝ **余裕は S = 4 まで**）。
**(2) 線2 が落ちた原因は湧きではない**（R279）——**湧きを 0 にしても制圧狙いは 39.0%**（帯B 36.6%）で、
**S = 4 / 6 / 湧き 0 が完全に同値**。3 隊とも出す参考方針は 65.1%（S = 4）／**78.2%（湧き 0）**で、
**線2 の 70% を越えるのはそこだけ**。**R271 の裏側**——第174/175期は「拠点を空にすると陥落する」を測り、
この期は「**拠点に残すと攻め切れない**」を測った。**両方が成り立つとき、その盤面は隊の枚数が足りていない。**
**(3) 制圧は速い**（R278）——**制圧T 中央値は 10 点すべて 3.0**（指示書の見積り 5〜7 の半分）。
**敵が毎作戦ターン1マスこちらへ歩いてくる**ので道を歩く必要がなく、**道の 3 マスは距離ではなく
「最初の接敵まで何ターンあるか」**でしかない。**だから S ≥ 4 では制圧前に1体も湧かない。**
**予測は ○0 / △1 / ×3 で、外れた3本は全部「敵の拠点は遠い」という同じ思い込みから書かれている。**
**副次**: 道の割り振りは **+7〜+9pt**（かき回し隊を南へ。帯B +13.8pt）／
**R276 は消えていない**——踏破が両方 0.0% なので割れるのは「どれだけ粘るか」だけになり、
**上手い割り方のほうが線1 には不利**（膠着 9.1% 対 0.2%）／**第2拠点の陥落は 0 件**
（敵は味方の拠点へ向かってしか動かず、制圧した時点で湧きも止まるので**原理的に発火しない**）。
**参考方針が S = 3 と 6（＝制圧T 3.0 の倍数）で凹む共振**は帯A/帯B で再現するが、
**読みを立てただけで確かめていない**（`--map11-portal-scan` がその表を出す。次の期の宿題）
——経緯は design/PHASE176_PORTAL.md

**第175期も盤面を1ビットも動かしていない**（行き先指定の操作と、待ちの抜け道を塞ぐ期）。
**`BattleCore` / `BattleSim` / `docs/` の差分は 0 行**——`compare` を再生成すると
`docs/balance.md` と**バイト単位で一致**（305 セル 0 件）、
**`--map11-verify`（800 seed）の5つの量は第169期と差 0.0pt**。触ったのは `DemoApp` の 4 ファイルと
新規の `Map11Orders.cs` だけ。**変えた規則は1つ**——**迎撃戦に勝った隊に道中の回復を乗せない**
（`TimeRule.InterceptRecover`・既定 `false`）。
**いちばん中身のある結果は3つ**——
**(1) 「何も押さないことが有効な手」の正体は規則ではなく既定だった**（R274）。
第174期の `StepTurn` は**末尾で命令を「待つ」へ戻していた**ので、置き忘れがそのまま籠城になる。
**命令を「行き先」に変えて残るようにしただけで既定は「前へ」になり、盤面は1ビットも動かない。**
**(2) 待ちは規則の1行で弱くなった——が、弱くなったのは「下手な待ち」だけだった**。
籠城の踏破率は **19.0% → 7.2%**（帯B 17.2 → 6.9%）で線1 は文言としては ○。
**外したぶんが出るのは籠城だけ**（貪欲 ±0.0 ／ 即出し ±0.0 ／ 全快 −0.1pt）
——**迎撃の回復は、迎撃で食っている方針にしか効かない。**
**ただしポンが遊んだ後の検算で、器具の籠城が「迎撃役の同点の割り方」に乗っていることが出た**（R276）
——**最初の到着では3隊とも未出撃・HP 100% で完全に同点**なので実際に効いているのは番号順だけで、
**逆順にするだけで踏破 7.2% → 99.2%・陥落 92.8% → 0.0%**（92pt）。
**カド隊の 800 / 0.0% も「いつも最初に北の粛を受ける」順番の性質**で、逆順なら **1043 / 89.1%**。
**上手い待ちに対して迎撃の回復は 0.8pt しか効かない**（100.0 → 99.2%）
——**待ちの抜け道は塞がっていない。次の1手は「相手が1部隊ずつ来る」を外すこと。**
**(3) 「出せば出すほど押せる」は成り立たない**（R271 の再発・線2 は ×）。
即出し（1ターン目から3隊とも出す）は **64.2%** で4方針の**下から2番目**（貪欲 94.0%）。
**落ちた 29.8pt は1ポイント残らず陥落率の増え**（6.0 → 35.8%）で、
**控えを北へ出しても南へ出しても踏破 64.2% / 陥落 35.8% と小数第1位まで同じ**
——**道の割り振りは1ポイントも効かず、効くのは「拠点に誰かいるか」の二値だけ。**
**予測は ○1 / ×3**（外れた3本のうち2本は「出せば出すほど押せる」という同じ思い込み。
残る1本は**予告「あと n」が K = 1 では定数になる**のを数え落としたもの・R275）。
**器具は4方針とも `Map11Orders` を通す**ようになり、`InterceptRecover` を第174期の姿へ戻すと
**貪欲・全快の8量が差 0.0 で一致する**（自己検査 (b)）
——経緯は design/PHASE175_ORDERS.md ／
ポンが遊んだ後に埋める問いは design/PHASE175_WATCH_LOG.md。

**第174期も盤面を1ビットも動かしていない**（マップに時間を入れる期）。
**`BattleCore` / `BattleSim` / `docs/` の差分は 0 行**——`compare` 305 セルは `docs/balance.md` と
**0 件差分**、**`--map11-verify`（800 seed）の5つの量は第169期と差 0.0pt**。触ったのは `DemoApp` の
5 ファイルと新規の `Map11Time.cs` だけ。
**本丸は ○ だが、通ったのは K = 1 の1点だけ**——**線1〜3 が同時に通るのは K = 1 で、
K = 2/3/4 は線1（全快方針の迎撃が起きた率 ≥ 50%）を通らない**（帯A/帯B とも）。
**いちばん中身のある結果は3つ**——
**(1) 前進の間隔は連続量に見えて閾値**（R273）。K を1つ緩めるだけで迎撃が **91.2% → 39.1%** へ
半分以下に落ちるのに、**踏破率は 4 点とも 86〜97% の中でほとんど動かない**
——**掃引は勝率ではなく発火率で読むこと。**
**(2) 敵が近づくこと自体は代金ではない**（R272）。貪欲方針は対照（時間なし 95.6%）に対して
**94.0〜95.6%**——敵が近づくぶん**こちらが歩く距離が減る**ので、戦う相手も回数も変わらず
決着だけ早くなる（作戦T 中央値 3.0）。**代金が出ているのは陥落率（6.0〜7.6%）と、休みに使った
作戦ターンだけ。****迎撃はむしろ得になる**ことがある（拠点で受ければ満タンの控えが出られる）。
**(3) 拠点を守れるのは「まだ出していない隊」**（R271）。予測 W3（迎撃に強いのはカド隊）は
**正反対に外れ**、K = 1 全快で **カド隊 39.9 / 40.3% ・かき回し隊 78.9 / 75.0% ・
控え隊 88.5 / 94.1%**（帯A / 帯B）——**全快方針では「拠点にいる＝傷を負っている」**ので、
守備の強さは隊の性能ではなく**その隊がまだ出ていないか**で決まる。
**予測は ○0 / △1 / ×3 で、外れた3本は全部「時間を入れれば苦しくなる」という同じ思い込みから書いた。**
**ポンが遊んだら3回とも踏破し、3回目は「拠点から一歩も出ず殲滅した」**（5 戦すべて迎撃）
——受けて**「籠城」方針**（1 マスも動かない）を器具に足すと**踏破 20.4% / 陥落 79.6%** で、
**5 回に1回は手を1つも打たずに通る。しかも K = 1/2/3/4 が完全に同じ値**
（戦闘数 5.68・部分点 3.297 まで一致）——**敵は先頭の1部隊しか前進しないので、
籠城では戦う相手も順序も K に依らない**（R272 の続き）。
**線の表は籠城を足す前と1文字も変わらない**（判定には使っていない）。
**次の期のいちばん小さい直しは「迎撃に道中の回復を乗せない」**（Q0-3 の既定を変えるだけ）。
部A（観察ログの小さい直し 4 件）も入れた——**関係を常時4行**（損 → 両方 → 得の順で、
切り落とされるのは必ず得の側）／**組み直しの関係の差分を1行**／**隊全体にかかる札**
（元データは `Unresolved` の「位置を問わない」から引く。手書きしない）／
**HP% の分母を「いまのロスター」に**
——経緯は design/PHASE174_TIME.md ／
ポンが遊んだ後に埋める問いは design/PHASE174_WATCH_LOG.md。

**第173期も盤面を1ビットも動かしていない**（組み直しの仕上げ。**測る期ではない**）。
**`BattleCore` で触ったのは説明文の文字列**（味方4枚 ＋ 敵18体）と、
それを渡す `EnemyCatalog.Make` / `MakeStill` の**引数1本**だけで、判定・数値・席・特性・編成には1つも触っていない。
`compare` 305 セルは `docs/balance.md` と **0 件差分**、`audit` ずれ 0 件、
**`--map11-verify`（800 seed）の5つの量は第169期と差 0.0pt**、
**`docs/` 14 ファイルのうち動いたのは `units.md` の 4 行だけ**（語を揃えた4枚。文言だけ）。
**いちばん中身のある結果は3つ**——
**(1) 「線が引けない」には2種類あった**（R268）。第171期の `Unresolved` 19 本のうち
**4 本は席から引けていた**（巻き込む・火が移る・毒が漏れる・前に押し出す。どれも `AreAdjacent` を読む）
——**引けないのは「誰が相手か」ではなく「いつ起きるか」だけ**で、点線で引いたら**関係の形が 9 → 13 種**。
ポンの「ボルグの自傷でリィカが落ちた。図にその関係が1本も無かった」は、
**仕組みが足りなかったのではなく仕分けが粗かった**のが原因である。
**(2) 「肩代わり」を 2 枚が名乗っていた**（R269）。線の1語と説明文の語を 52 枚の全保持者に当てると
**13 行中 4 行が落ち**、うち廃棄聖騎士ガルドは「庇う」ではなく「**肩代わり**」と書いてあった
——それは大喰らいゴルムの線の語で、**図では色も形も向きも違う2本が、説明文では同じ機構に見えていた**。
**(3) 敵の説明文は札ごとの1行では書けない**（R270）。このマップには**同じ名前で数値の違う駒が2組**いる
（巡礼騎士 攻15 / 攻24、狙撃手 溜めあり / なし）——**4 体とも札を1つも持たない**ので札ごとの表では同じ文になる。
**敵 18 体の `UnitDef` に文を入れて `Map11Info` の手書きを 0 行にした**
（`dump` は `UnitCatalog.All` しか出さないので生成物は1行も動かない）。
ほかに**線の 得／損／両方 の色**（陣営の色は線から外した）・**「拠点へ戻す」の導線**
（**第172期まで、担当の道を抜き切った隊は二度と拠点へ戻れなかった**——引き返す口が接敵の窓だけで、
その窓は `NextNode` が null になると開かない）・**失われた隊の図**（満タンの既定編成で出なくなった）・
**控えの駒に空焚きのホタ**（6 → 7 枚）
——経緯は design/PHASE173_REFORM_POLISH.md ／
ポンが遊んだ後に埋める問いは design/PHASE173_WATCH_LOG.md。

**第172期も盤面を1ビットも動かしていない**（拠点での組み直し・編成画面の線・片手間の測定。**測る期ではない**）。
**`BattleCore` は1行も触っていない**——`compare` 305 セルは `docs/balance.md` と **0 件差分**、
`audit` ずれ 0 件、**`docs/` 14 ファイルは1つも動いていない**
（`compare` / `dump` / `derive rules` を再生成して差分 0 行）、
`--map11-verify`（800 seed）の5つの量は第169期と**差 0.0pt**。
触ったのは `DemoApp` の 9 ファイルと `BattleSim/Modes/`（部C の新モード ＋ `BandOnce` / `BandBand` の
**読むだけの計数 1 本**）。
**いちばん中身のある結果は3つ**——
**(1) 「その駒を外したほうが強いのでは」は素体では答えられない**（R266）。
かき回し隊の **後3 の1枠だけ**を振ると、**素体に落としても踏破率は 95.6 → 95.5%（−0.1pt）しか動かない**のに、
**萎縮のクビへ置き換えると 97.9%（+2.3pt）／1 隊で道を抜ける率が 38.0 → 72.5%（+34.5pt）**動く。
**素体差し替え（第69期からの器具）は「その札の帰属」を測る道具で、「その枠の値段」は測っていない。**
**(2) ウツを育てているのはハネではなかった**（R267）。ハネの「隣の腕を鈍らせる」は本物の供給で、
素体に落とすとウツの `与えた総害` は 80.3 → 50.1（−30.2）。ところが**ウツに1点も供給しないクビ**に
替えると **263.6（3.3 倍）**になる——**育てたのは供給ではなく、敵の打点が下がって隊が長く立っていたこと。**
**(3) 触らなければ同値、は形で担保できる**——組み直しは「**触った隊だけ実体化する**」ので、
組み直さない通しは第169期と1ビットも違わない（`Send` の変更は `??=` の1点だけ）。
**踏破率はこの枠に鈍く（4 版が ±0.3pt の中）、動くのは 2 本抜き率**（35.5〜72.5%・37pt の幅）
——**1 隊で道を抜けるかどうかがこの枠で決まる。**
部A は**戦闘・回復・勝敗の規則を1行も触らず**に 3 操作（席／隊どうし／控えの駒 6 枚）を足し、
部B は**編集器を1文字も触らず**に編成画面へ同じ線を重ねた（**関係の門は 15 枚 → 52 枚**・拾えない札 0 本）。
**隊の名前を「ハネ隊」→「かき回し隊」に直した**（`Id` は `hane` のまま）。
経緯は design/PHASE172_REFORM.md ／
ポンが遊んだ後に埋める問いは design/PHASE172_WATCH_LOG.md。

**第171期も盤面を1ビットも動かしていない**（配置の図・封じのイベント・演出の穴の棚卸し。**測る期ではない**）。
`compare` 305 セルは `docs/balance.md` と **0 件差分**、`audit` ずれ 0 件、
`--map11-verify` の5つの量は第169期と**差 0.0pt**。
**`docs/` 14 ファイルのうち動いたのは `watch.md` の 2 行だけ**
（`BattleEventKind` が 20 → 21 種・初期化子 21 → 22 箇所と、1-b の表に `Sealed` の1行）。
**`BattleCore` で触ったのは 4 箇所**——`BattleEventKind.Sealed` ／ `SealedLabels` ／
`EmitSealed`（`_verbose` のときしか積まない）／**呼び口3行**
（`NoteHushBlocked` の `sole` の枝・`NoteDroughtBlocked` の末尾・`ApplyDamage` の `yokeBinding` の中）。
**3 つとも既にある計数の合流点**で、判定式も評価の順序も1文字も動かしていない。
**いちばん中身のある結果は3つ**——
**(1) 封じは「たまに起きる」ものではない**（カド隊 × 第二波の粛は **9.4 回/戦**、
カド隊 × 第四波の軛は **11.2 回/戦**）。**帳簿と台本は 240 戦で1件も違わない**
（粛 207/207・渇き 226/226・軛 484/484 ＝ 自己検査 (c)）
——第170期の戦闘後の1行は**1戦の総量**を出していたので、
**その 8 回が戦闘のどこで起きたかは画面に1件も無かった。**
**(2) 囃し立てのヒサは台本に1件も出ていない**（240 戦・0.00 回/戦）。
`StatusKeys.Marked` に engine の窓口が無いので、**開戦時に必ず働いているのに何も残らない**
——**「絵が無い」の前に「台本に無い」がある**（R265）。
**(3) ハネとバサは台本の上で見分けが付かない**——どちらも `Move` しか出さず、
再生側の `Move` は誰が動かしたかを描き分けない。**しかも `Move` の量はバサが 2.5 倍**
（12.93 対 5.22 回/戦）。第170期の問い4「**バサも敵を動かす**ので区別が付かない」は
**画面の印象ではなく台本の事実**だった。
**走査は3回とも最初の版が静かに間違った**（R262 部分一致 ／ R263 `case` の切り出し ／
R264 engine 側の窓口）。
**`--campaign-flow-smoke` だけは合否が取れなかった**——`CAMPAIGN_FLOW_SMOKE_COMPLETE` を吐かないが、
**`git worktree` で HEAD（第170期）を別に出して同じコマンドを回しても同じ**なので
**第171期の変更とは無関係**（`--quit-after` はミリ秒ではなくフレーム数で、
止まるのはスモーク自身が `Quit()` に到達したときだけ）。
**同じ工程を通る `--map11-flow-smoke` は通っている。** 次に器具を触る期の宿題。
経緯は design/PHASE171_READABILITY.md ／
ポンが遊んだ後に埋める問いは design/PHASE171_WATCH_LOG.md。

**第170期も盤面を1ビットも動かしていない**（第169期に遊んだ記録から「情報の層」を足す期。**測る期ではない**）。
**`BattleCore` / `BattleSim` / `docs/` / `DemoApp/assets/` の差分は 0 行**で、触ったのは `DemoApp` の5ファイルと
`Main.cs` の1行（`Map11Session.CompleteBattle` に `BattleResult` を渡す）だけ。
**`Map11State`（進行の規則）は1行も触っていない**——`--map11-verify` の5つの量が第169期と**差 0.0pt** で出る（R259）。
**いちばん中身のある結果は2つ**——
**(1) 敵18体には説明文の元データが1つも無い**（`UnitDef.PlusText` / `MinusText` / `Flavor` が全員空）。
味方15枚は `docs/units.md` の生成元がそのまま使えるので手書き 0 行なのに、**敵だけは札ごとの1行を手で書くしかない。**
**その手書きの網羅性を `--map11-phase0` が機械で確かめる形にしたら、初回で `Executioner` の抜けを1件捕まえた。**
**(2) 軛の帳簿は添字を読み違えると1度も出ない**——`CutOnPlayerHits` は
「切られた一撃が**当たった**側」なので**敵の大振りが切られた回数**＝<u>味方の得になるほう</u>で、
粛・渇きと揃えて「味方が失ったもの」を出すなら読むのは **`CutOnEnemyHits`**
（第132期「軛は実質プレイヤー専用の税」が数えたのもこちら）。
**読み替えなければこのマップでは 0 件**（第四波・先遣の攻撃力は 12 / 9 で 25 を超えない）、
読み替えると **3 隊 × 第四波でいずれも 8〜11 回**出る。
**副産物**: **`--map11-flow-smoke` は終了コードが 0 にならない**
（`System.GC.RunFinalizers` で `Fatal error. 0xC000001D`）。
**第169期のコミットを別の worktree に出して回したら同じ**なので、**第170期が入れたものではない**
——**合否は `MAP11_FLOW_SMOKE_COMPLETE` の有無で読む。終了コードでは読めない。**
経緯は design/PHASE170_MAP11_INFO.md ／ ポンが遊んだ後に埋める問いは design/PHASE170_WATCH_LOG.md。

**第169期も盤面を1ビットも動かしていない**（第168期で通った1点を `DemoApp` の遊べる形に写す期。**測る期ではない**）。
`BattleCore` で足したのは **`EnemyCatalog.Vanguards`（第二波・先遣／第四波・先遣）とそれを引く 2 本の 36 行だけ**で、
**既存の宣言は1つも触っていない**——**`Stages` / `Columns` には載せない**
（`Inverter` / `Levy` / `Slanderer` と同じ「定義だけ残す」扱い）。
**新しい駒は1体も作っていない**——既存の波から**後1 を空けるだけ**（第二波は施しの司祭長、第四波は詠唱兵）で、
数値も席も1つも変えていない（第168期 部A の形 `S4`）。
`compare` 305 セルは 0 件差分・**`docs/` 14 ファイルは1つも動いていない**
（`rules.md` / `units.md` / `watch.md` を再生成して 0 行差分・`audit` ずれ 0 件）。
**「斥候級」という札は付けていない**——第四波の先遣は斥候級の線（残り枚数 4.0〜4.7 枚）に届いていない（実測 3.89 枚）。
**この期でいちばん中身のある結果は自己検査 (c)**——`DemoApp` の進行ロジック（`Map11State`）を
頭なしで 800 seed 回すと、第168期 部B の **5 つの量すべてが差 0.0pt** で出る
（踏破 95.6% / 32.0%・2本抜き 40.4% / 38.0%・挽回 38.5%。部分点 3.989 / 3.483 も、
控えが出た試行 627 / 800・800 / 800 も丸めの桁まで一致）。
**線は ±3.0pt だったが、実測が 0.0pt でなければどこかで規則がずれていたことになる**
——(c) が回しているのは遊ぶ側と<u>同じクラス</u>で、器具と同じ規則・同じ順序・同じ seed の導き方だからである。
**指示書から2つ外した**——(1) 隊の中身は編成画面ではなく**マップ上のパネル**で見せる
（`Main.tscn` の編成画面は組み替える編集器で、読み取り専用にすると出撃・プリセット・ロスターを全部殺すことになる。
§7 が「この期では組み直しなし」と決めているので、**出す情報を同じにして置き場所だけ変えた**）、
(2) 既存の4部隊を置き換えるのではなく**別のシーンを足した**
（`CampaignMain` は自由移動・拠点制圧・敵 AI が絡み合っていて、作り替えると `--campaign-flow-smoke` が道連れになる）。
**副産物として、持ち越しの先に 30 ターンの膠着が残っていることが出た**
——傷ついたカド隊が第五波に当たると `turns=30` の引き分けが繰り返され、`BattleCap`(24) まで回る。
**移植で入った不具合ではない**（第168期の器具も同じ形で、だから (c) が 0.0pt で一致する）。
**規則は1つも足さず、結果の文面だけ直した**（「30 ターン決着せず。もう一度当てても同じになる」）
——第152期がガルドの膠着を1つ塞いだが、**持ち越しで削れた隊が相手に届かなくなる形は別口である。**
経緯は design/PHASE169_MAP11_DEMO.md ／ ポンが遊んだ後に埋める問いは design/PHASE169_WATCH_LOG.md。

**第168期も盤面を1ビットも動かしていない**（斥候級の敵を作り、道を「斥候 → 主力」で組む期。**本丸は ○**）。
**`BattleCore` は1行も触っていない**——足したのは `BattleSim/Modes/StageScout.cs`（新モード）と
`Stage.cs` の振り分け1行だけ。**新しい敵の定義は1体も作っていない**（斥候級は
`EnemyCatalog.Stages` の 5 席から駒を抜くだけで、数値も席も1つも変えていない）。
`compare` 305 セルは 0 件差分・`docs/` 14 ファイルは1つも触っていない（`rules.md` 再生成も差分 0 行）。
**線A（4 波のうち 2 波以上で斥候級の形が立つ）は ○**（3 波——第二波 `S4`/`S3n`・第三波 `S3n`・第四波 `S3r`）。
**部B の本丸も ○ だが、通ったのは 32 点（形の組 16 × 回復 2）のうち 1 点だけ**
——**`S4`（4 体）を北と南の両方に置き、道中の回復を 50% にした点**で、
**その `S4` は第四波では斥候級の線を通っていない**（3.89 枚で 4.0 に届かない）。
**斥候級の線を両方の道で通す組（`S3n`/`S3r`）は 3 つの線を1つも通さない。**
**この期でいちばん中身のある結果は 2 つ**——
**(1) 「波を軽くする線」と「判断を測る線」は体数という1本の軸の上で逆を向く**（R257）。
体数を 5 → 4 → 3 と落とすと**対比は +1.093 → +0.506 → +0.004 と潰れ、逆の挽回率は
4.5% → 38.5% → 100.0% と開く**——**線2 は重い敵を、線3 は軽い敵を要求する。**
**交わるのは体数 4 の1点だけで、その対比 +0.506 は線（0.5）のちょうど上。**
**(2) R251（粛 × カド）は体数に依る**（R258）——カド隊 × 第二波は
**M5 0.0% / S4 0.0% / S3r 38.0% / S3n 100.0%** で、**粛を抜くと完全に戻り、
粛を残したまま 2 体抜くだけでも 0.0 → 38.0% 動く**（敵が 3 体ならカド以外の 4 枚が伝令を割れる）。
**副産物として第167期の F1 を直した**——ハネ隊の埋め草を**5 枚測ってから採る**ようにしたら
**`checkup` 単独 1 位のガン（59.2%）ではなく 5 位のヨミ（88.0%）が選ばれ**、
同じ道・同じ回復で**ハネ隊×北 が 2.0% → 8.0%・踏破率 65.4% → 75.5%**（**R241 の再発**）。
**失敗の 90〜91% は北の 2 戦目（第三波・M5）に残る**（第167期の 74〜99% から動かない）
——**斥候戦で止まった試行は 4 通りすべて 0 件。**
**情報セルは斥候級で 43 → 1 まで落ちる**（第五波）＝**軽い敵は 61 行を区別しない。**
予測は **Web 側 ○0 / △1 / ×5**（**外れた 5 本のうち 3 本が「粛が残れば難しいままだ」という
同じ思い込みから書かれている**）／**Claude Code 側 ○2 / △2 / ×1**。
経緯は design/PHASE168_SCOUT.md。

**第167期も盤面を1ビットも動かしていない**（道中の回復で検証用マップを帯に入れる期。**本丸は ×**）。
**`BattleCore` は1行も触っていない**——足したのは `BattleSim/Modes/StageMap.cs` の `stage band`（新モード）と
`Stage.cs` の振り分け1行だけ。**新しい敵・新しい編成・新しい駒は1体も作っていない**（隊は `CompareBuilds()` の行そのまま）。
`compare` 305 セルは 0 件差分・`docs/` 14 ファイルは1つも触っていない（`rules.md` 再生成も差分 0 行）。
**踏破率は第166期の 0.0% から 69.0%（回復 75%）まで離れた**が、**線1（1 隊が道を歩く率 30〜70%）は 5 点すべて ×**（最良 27.9%）。
経緯は design/PHASE167_MAPBAND.md。

**第166期も盤面を1ビットも動かしていない**（検証用マップ 1-1 の器具の期。**段A で落ちて止まった**）。
**`BattleCore` で足したのは `EngagementEngine.CrossBoundary` 1 本だけ**
——private の `CarryOver` を**新しいリストへ写してから呼ぶ薄い包み**で、
`EngagementEngine.Run` は 1 文字も触っていない（だから `compare` 305 セルは **0 件差分**）。
`BattleSim` に足したのは `Modes/StageMap.cs`（`stage map`）と、
`Modes/Derive.cs` の索引の正規表現に `partial` を挟めるようにした 1 行。
**`docs/` で動いたのは `rules.md` の 2 行だけ**（`RecoverRule` / `BoundaryRule` の `測った診断` 列に
`stage` が戻った。**既定値の列は 1 つも動いていない**）。
**新しい敵・新しい編成・新しい駒は 1 体も作っていない**（道は `EnemyCatalog.Stages` の部分順列）。
経緯は design/PHASE166_MAP11.md。

**第165期も盤面を1ビットも動かしていない**（短い列を測る期）。
**`BattleCore` は1行も触っていない**——足したのは `BattleSim/Modes/Stage.cs` の `stage short`（新モード）と、
**`ParsePerm` を 2〜4 桁の部分順列まで受けるように広げたこと**、`EngageObjAvg` の **seed 数の引数1本**
（**既定 200 ＝ 第164期と1ビットも違わない**）、`CatalogRun` の `seeds=` の受け口、`Sweep.cs` の `KnownLong` の1行だけ。
**新しい敵・編成・駒は1体も作っていない。**
`compare` 305 セルは 0 件差分・`docs/` 14 ファイルは1つも触っていない（`rules.md` 再生成も差分 0 行）。
**本丸は ○**——**長さ3 なら並べ替えだけで順位はノイズの 5.25 / 5.00 倍動く**（線1 は長さ2 でも 4.50 / 5.00 で通る）。
**ただし「重い敵が先か後か」という向きは教えられる駒の半分にしか当たらない**
——**棘鎧のカドの 40 列の順位には中間が無く（1〜8 位か 43〜51 位のどちらかだけ）、
下の 9 列は例外なく「第二波が先頭、または第一波の直後」**（第27期の粛 × カドで会戦がそこで止まる。R251）。
**線3（バサ・ガレは長さ3 で 10 位以上 上）は × で、外れた理由は「長さ」ではなかった**
——バサの悪い列は**例外なく第一波が先頭**（P12 42位 / P13 45位 対 P21 9位 / P31 9位）で、
**効くのは「列が何戦あるか」ではなく「本当の戦が何戦あるか」**（R240 の続き）。
**部B（seed 200 → 800）でノイズ群は 5 → 2 枚**（トウ・ナラ・ササが「化ける」へ移り、シガ 6.0・キリ 6.0 が残る）
——**R250「読めないのであって動かないのではない」が実測で裏付いた。**
**`checkup` との左下の象限は 12 枚で顔ぶれも第164期と完全一致**（R249 は seed 4 倍でも覆らない）。
**Q0-6 の答え**: `DemoApp` の作戦マップの戦闘は **`BattleEngine.Run` の単発戦**で、
`CampaignSession.CompleteBattle` は**勝敗と位置しか持ち越していない**（HP も死亡も状態異常も `AtkBonus` も 0）
——**それでも送り先の選択は判断として立つ**（線1 が R0 と BCarry でほぼ同じ比）。
予測は **○3 / △2 / ×6** で、**外れ方に向きがある**——
**「短い列では効きが薄い／長さが効く」から書いた 4 本（W1・CC1・W4・CC4）が 4 本とも外れた。**
経緯は design/PHASE165_SHORTCOLUMN.md。

**第164期も盤面を1ビットも動かしていない**（カタログを作る期）。
**`BattleCore` は1行も触っていない**——足したのは `BattleSim/Modes/Stage.cs` の `stage catalog`（新モード）と、
`BattleSim/Sweep.cs` の `KnownLong` の1行だけ。**新しい走行も 0 点**（第163期 `stage cross` と同じ 35 点を回して、
**同じ帰属から別の集計を作るだけ**）。`compare` 305 セルは 0 件差分・`docs/` 14 ファイルは1つも触っていない
（`rules.md` 再生成も差分 0 行）。**採否は 1（型が2つ以上）が ×・2〜4 が ○。**
経緯は design/PHASE164_CATALOG.md。

**第163期も盤面を1ビットも動かしていない**（測る軸を替える期）。
**`BattleCore` は1行も触っていない**——足したのは `BattleSim/Modes/Stage.cs` の `stage cross`（新モード）と、
第162期の `EngageObjAvg` に **seed の起点の引数1本**（**既定 0 ＝ 第162期と何も変わらない**）だけ。
**新しい敵も新しい編成も 0 件**（列は `EnemyCatalog.Stages` の接頭と並べ替え）。
`compare` 305 セルは 0 件差分・`docs/` 14 ファイルはすべてバイト単位で一致（`rules.md` 再生成も差分 0 行）。
**本丸は ○**（線1 比 **9.00 / 10.00**・線2 反転 **15 / 14 枚**）だが、
**列長を揃えると R0 だけが通り BCarry は 7 枚で落ちる**。経緯は design/PHASE163_CROSSCOLUMN.md。

**第162期も盤面を1ビットも動かしていない**（目的変数を替えて再判定する期）。
**engine は1行も触っていない**——足したのは `BattleSim/Modes/Stage.cs` の `stage obj`（3モード）だけで、
`EngagementResult` が **`verbose: false` でも積んでいる** `PlayerExits` と `Battles[b].TallyByUnit` を
読み替えるだけ。**新しい台も新しい敵も 0 件。**
`compare` 305 セルは 0 件差分・`docs/` 14 ファイルは全部不変（`rules.md` 再生成も差分 0 行）。
**本丸は ×**（線3 を通った目的変数 × 版は 0 / 8）——ただし**突破度の天井は実在した**（会戦の帰属SD が
`与えた総害` で **×1.67〜×2.53**）。経緯は design/PHASE162_OBJECTIVE.md。

**第161期も盤面を1ビットも動かしていない**（線を引き直して再判定する期）。
**engine も診断のロジックも触っていない**——`BattleSim/Modes/Stage.cs` の `stage rho` に
**単発の帰属SD** と **比** の2列を足し、B-4 の判定を指示書の線に差し替えただけ。
**新しい走行も新しい台も無い**（第158期の9点 ＋ 第159期の10点を測り直した 19 点のみ）。
`compare` 305 セルは 0 件差分・`docs/` 14 ファイルは全部不変（`rules.md` 再生成も差分 0 行）。
**引き直した線では本丸が ○ になった**（`地点3 × BCarry` の1点 / 19）——経緯は design/PHASE161_RELINE.md。

**第159期も盤面を1ビットも動かしていない**（列の並べ方を測る期）。
**`BattleCore` は1行も触っていない**——足したのは `BattleSim/Modes/Stage.cs` の `perm` / `permsd` の2モードと、
列を `P12345` の形の名前で引く口（`ColOf` の分岐 ＋ `PermCol`）だけで、
**`EnemyCatalog.Stages` の5波を並べ替えるだけ。新しい敵も新しい編成も1体も作っていない。**
`compare` 305 セルは `docs/balance.md` と 0 件差分で、**`docs/` 14 ファイルは全部不変**
（`rules.md` も再生成して差分 0 行 ＝ 規約 (G8) の必須3）。経緯は design/PHASE159_ORDER.md。

**第158期も盤面を1ビットも動かしていない**（序列が動く軸を探す期）。
**`BattleCore` は1行も触っていない**——足したのは `BattleSim/Modes/Stage.cs` の
`rho` / `rhocarry` の2モードと、`Columns()` に**既存の**逆順列（`EnemyCatalog.Columns` の「逆順」）を
1本引く3行だけ。`compare` 305 セルは `docs/balance.md` と 0 件差分で、
**`docs/` 14 ファイルは全部不変**（`rules.md` も再生成して差分なし ＝ 規約 (G8) の必須3）。
経緯は design/PHASE158_RHO.md。

**第157期も盤面を1ビットも動かしていない**（ステージ単位で駒を測る器具の期）。
**`BattleCore` は1行も触っていない**——足したのは `BattleSim/Modes/Stage.cs`（新規）と
`BattleSim/Program.cs` の振り分け1ブロックだけ。`compare` 305 セルは `docs/balance.md` と 0 件差分で、
`docs/` で動いたのは **`rules.md` の `測った診断` 列だけ**（`RecoverRule` / `BoundaryRule` に `stage` が付いた。
**既定値の列は1つも動いていない** ＝ 規約 (G8) の必須3）。経緯は design/PHASE157_STAGE_ABLATE.md。

**第155期も盤面を1ビットも動かしていない**（贖いのアガ＝`Indulgence` / `Toll` / `Brand` の3枚は
測ったうえで `IndulgenceRule` を既定のまま残置。保持者は `UnitCatalog.All` にも `Presets` にも 0 枚）ので、
下の数字は第152期のまま。`docs/` 14 ファイルを再生成して動いたのは **4 ファイル・13 行**だけで、`compare` 305 セルは 0 件差分:
**`rules.md`（ノブ1本 ＝ `IndulgenceRule`・引数 53 → 54 本）／`units.md`（`Indulgence` / `Toll` / `Brand` の3行）／
`watch.md`（`StatusKeys` が 12 → 13 本）／`quality.md`（免除が読む `OnAnyDeath` / `OnAllyDeath` の札が 6 → 8）**。
**`quality.md` の1行は第153期の再生成漏れ**（`Forfeit` はあの期に 6 → 7 になっているはずだった）
——**`audit` は「ずれ 0 件」としか言わない**ので捕まらない（第134期 段0 の再発）。
**`StatusKeys` を1本足した**（`Debt` ＝ 負債。`All` にも足したので会戦の境界で消える）
——第147期の混乱・第153期の預かりと同じく **`UnitTally.CarryKeys` には足していない**。
**`Run` の引数は1本だけ増やした**（`IndulgenceRule? indulgence`）。
**追補（契約枠の検証）でも盤面は1ビットも動いていない**——足したのは計数2本
（`IndulgenceLedger.Blocked` / `BlockedIdle`）だけで、`docs/` 14 ファイルは**すべてバイト単位で一致**、
段B・段C-2 の出力も本編と完全一致する。

**第154期も盤面を1ビットも動かしていない**（預かりの代金の2枝＝`WardCost.Burden` / `WardCost.Laden` は
測ったうえで既定 `Forfeit` のまま残置。保持者のノチは `UnitCatalog.All` にも `Presets` にも 0 枚）ので、
下の数字は第152期のまま。`docs/` で動いたのは **`rules.md`（`WardRule` の既定に3本 ＋ `WardCost` の列挙）**と
**`units.md`（`Burden` / `Laden` の2行）**だけで、`compare` 305 セルは 0 件差分。
**`Run` の引数は1本も増やしていない**（第138期の則——`WardRule` にフィールドを足した）。

**第153期は盤面を1ビットも動かしていない**（預かり＝`WardRule` は既定のまま残置で、保持者は
`UnitCatalog.All` にも `Presets` にも 0 枚）ので、下の数字は第152期のまま。
`docs/` で動いたのは **`rules.md`（ノブ1本 ＝ `WardRule`）**と **`units.md`（`Ward` / `Forfeit` の2行）**、
**`watch.md`（`StatusKeys` が 11 → 12 本）**だけで、`compare` 305 セルは 0 件差分。
**`StatusKeys` を1本足した**（`Ward` ＝ 預かり。`All` にも足したので会戦の境界で消える）
——第147期の混乱と同じく **`UnitTally.CarryKeys` には足していない**（増やすと過去の期の帳簿の添字が動く）。

現状値は **61編成**（**第256期。被弾の燃焼 H-分担 を規定にし、セロの状態の矢を外した後**）で **100 / 89.7 / 88.5 / 82.3 / 81.7**——動いたのはゾトの死軸の 8 行・24 セル（下がったセルが多い）。
その1つ前が **61編成**（**第244期の前段。第242期 R3 を規定にした後**——**第245期の前段（大技と P′ の規定化）でも 305 セルは不動**）で **100 / 89.7 / 88.7 / 83.5 / 83.4**（**主判定19行は 100 / 82.5 / 89.5 / 83.8 / 79.8**）——動いたのは `速攻` 第二波と `死軸×ヒヨ` 第三〜五波の 3 セル（下がったセル 0）。情報セル 76（主判定 29）。
その1つ前が **61編成**（**第239期の前段。ボルグ A+D2・ヒヨ V1 を規定にした後**）で **100 / 89.7 / 88.7 / 83.2 / 83.3**（**主判定19行は 100 / 82.4 / 89.5 / 83.8 / 79.8**）——動いたのはボルグ・ヒヨのいる 11 行・28 セル（下がったセル 0）。情報セル 102 → 78・第五波 95% 超 30 → 37。
その1つ前が **61編成**（**第228期の前段。セロを第227期 L2 で規定にした後**——**第229期の前段（ハネの規定化）・本編、第230期の前段（嵐・追い風・転倒の穴の規定化）・本編とも 305 セルは不動**・**第230期の追記（W4 ＋ 吹き飛ばしの追い風を規定に）でヨミの2行の4セルが動いたが、全61行・主判定19行の平均は小数第1位で動かない**（情報セル 101 → 102））で **100 / 85.9 / 88.4 / 81.3 / 80.0**（**主判定19行は 100 / 81.6 / 89.4 / 83.8 / 79.3**）——動いたのはセロの 8 行（下がったのは `速攻` 第二波 87.5 → 82.0 の1セル）。情報セル 107 → 101。
その1つ前が **61編成**（**第227期の前段。バサ・ハネの対＋突風を規定にした後**）で **100 / 85.3 / 88.3 / 80.9 / 78.3**（**主判定19行は 100 / 81.4 / 89.5 / 83.7 / 76.9 で動かない**）——動いたのは `移動改` 第二波 99.5 → 100.0 と `突き返し (ハネ×ウツ)` の第2〜5波（→ 全部 100.0）の2行（どちらも主判定19行に無い）。
その1つ前が **61編成**（**第226期の前段。シオを J4 で規定にした後**）で **100 / 85.2 / 88.3 / 80.8 / 77.9**（**主判定19行は 100 / 81.4 / 89.5 / 83.7 / 76.9**）——第225期の前段と小数第1位まで同じ（動いたのは `移動改` の第二波 1 セル・98.5 → 99.5）。
その1つ前が **61編成**（**第225期の前段。セロを規定にし、`compare` のセロの行の席を5行差し替えた後**）で **100 / 85.2 / 88.3 / 80.8 / 77.9**（**主判定19行は 100 / 81.4 / 89.5 / 83.7 / 76.9**）
——歯止め 33.2% との余裕は +43.7pt。動いたのはセロの 12 行のうち 10 行（セロのいない 49 行は 0 件差分）。情報セル（第2〜5波の 0 < x < 100）104 → 112・第五波 95% 超 30 → 28。
その1つ前が **61編成**（**第223期の前段。シオに手番・ヨミの薙ぎ（第222期の V3）を規定にした後**）で **100 / 83.5 / 86.9 / 78.5 / 76.4**（**主判定19行は 100 / 76.6 / 87.0 / 81.6 / 78.1**）
——歯止め 33.2% との余裕は +44.9pt。動いたのはシオ・ヨミの3行（第2波 +0.1・主判定の第5波 +0.2）。
その1つ前が **61編成**（**第220期の追記。ミオの規定に澱みの爆発 B2 を足した後**）で **100 / 83.4 / 86.9 / 78.5 / 76.4**（**主判定19行は 100 / 76.6 / 87.0 / 81.6 / 77.9**）
——歯止め 33.2% との余裕は +44.7pt。動いたのはミオの2セルだけ。
その1つ前が **61編成**（**第220期の前段。燃焼の脆さ F1 を規定にした後**）で **100 / 83.4 / 86.8 / 78.5 / 76.4**（**主判定19行は 100 / 76.6 / 87.0 / 81.6 / 77.9**）
——歯止め 33.2% との余裕は +44.7pt。動いたのは燃焼の付く 19 行（下がったのは第二波の3セル −1.0〜−3.0）。澱みの爆発は B0 のまま。
その1つ前が **61編成**（**第219期の前段。ミオの規定を M5 にした後**）で **100 / 82.7 / 84.5 / 73.1 / 71.5**（**主判定19行は 100 / 76.6 / 86.8 / 81.1 / 76.3**）
——歯止め 33.2% との余裕は +43.1pt・情報セル 111 → 112。動いたのはミオの3行（燃焼の脆さは F0 のまま・盤面は動かない）。
その1つ前が **61編成**（**第217期の追記。シガの規定を G3K（電気鞭）にした後**）で **100 / 82.6 / 84.4 / 73.1 / 70.8**（**主判定19行は 100 / 76.6 / 86.8 / 81.1 / 75.3**）
——歯止めとの余裕 +42.1pt・情報セル 111 → 111。動いたのはシガの2行だけ。**`Run` の引数は増やしていない。**
その1つ前が **61編成**（**第216期の追記。ベニに開戦の撒き O4・カタに感電で痺れる S2 を規定にした後**）で **100 / 82.4 / 84.3 / 73.1 / 70.7**（**主判定19行は 100 / 75.9 / 86.4 / 81.1 / 75.3**）
——歯止めとの余裕 +42.1pt・情報セル 113 → 111（`毒+耐久` が 3 → 1）。動いたのは `毒+耐久 (ベニ×トウ)` の1行だけ（第五波 25.0 → 76.5）。**`Run` の引数は増やしていない。**
その1つ前が **61編成**（**第213期。ササの規定を Z2 に戻した後**）で**勝率は第212期と 305 セル 0 件差分**（第212期も Z2/Z3 で勝率 0 セル）——動くのは `継ぎ当て×分散回復` の全員生存だけ（第2〜5波の平均 89.6 → 97.4）。
上限だけを破片より前に掛ける版（W1 ＝ `BraceCapFirst` ／ W2 ＝ ＋ `BraceHeldDeliver`）を並べた——**W1・W2 とも分散回復の全員生存 98.5（Z2 97.4）・ポンの編成 第五波 95.0（Z2 95.0）で (a)(b) を通るが、
(c) 弾きが Z2 以下 を 2 / 8・1 / 8 の台 × 波で落とした**（ポンの編成の第二・三波。その波は 200 戦がほぼ同じ1本の筋をたどるので 1 回の差がそのまま出る）。§7 の規則どおり**規定は Z2 のまま**。
**上限が先だと板は 7 ずつしか減らず、分散回復の第二・四波では板が1度も割れない**——ササは HP に1点も被弾しなくなり、錯乱も配りも止まる（R155 の再発・蓋）。代わりに切り落とした分は宛先の無いまま消える（W1 のポンの編成 第二・四波で 46〜48/戦）。**`Run` の引数は増やしていない。**
——経緯は design/PHASE213_BRACE_CAP.md ／ 指示書は design/PHASE213_BRACE_CAP_SPEC.md
その1つ前が **61編成**（**第212期。ツギの腕を応急処置の回数に、出撃前の板を足し、ササの身構えを破片で受けても働くようにした後**）で
**99.98 / 82.4 / 83.9 / 73.1 / 69.8**（**主判定19行は 100 / 75.7 / 85.2 / 81.1 / 72.6 で動かない**）——情報セル 116 → 113・第五波 95% 超 25 → 26。**線は置かず、`Run` の引数も増やしていない。**
`compare` で動いたのはツギの2行だけ（`継ぎ当て×被弾強化` 第二波 15.5 → 53.5 ／ `継ぎ当て×死の連鎖` 第五波 84.5 → 99.0 ほか）。在席3行の全員生存 45.8 → 70.4。
**ポンの編成（パターン2・ガン入り）の第三波のササの倒れは 100% → 0%（腕を応急処置の回数にしただけで）・第五波の全員生存 33.5 → 93.5**。
効いたのは出撃前の板（在席行の全員生存 +21.5pt・1ターン目に前衛が倒れた戦 20.7 → 9.0%）と応急処置の上限（R315 の比 2.62 → 1.32）。
**ササの身構え（Z3）は勝率を1セルも動かさず、全員生存を下げた**（`分散回復` 97.4 → 89.6）——受け切った一撃でも錯乱して弾くので、弾かれた逃亡兵セロが倒れる（R316）。**Z3 は指示書の条件どおり規定にしたが、Z2 に戻すのはササの札1枚**
——経緯は design/PHASE212_TSUGI6.md ／ 指示書は design/PHASE212_TSUGI6_SPEC.md
その1つ前が **61編成**（**第211期。ツギの板を「実質の残り体力が最も低い味方」へ、応急処置を (HP＋破片) で、カドの棘を破片で受けても鳴るようにした後**）で
**100 / 81.7 / 83.8 / 73.1 / 69.5**（**主判定19行は 100 / 75.7 / 85.2 / 81.1 / 72.6**）で**小数第1位まで第210期と同じ**——情報セル 116・第五波 95% 超 25 のまま。**線は置かず、`Run` の引数も増やしていない。**
`compare` で動いたのはツギの2行の3セルだけ（`継ぎ当て×被弾強化` 第二波 16.0 → 15.5 ／ `継ぎ当て×死の連鎖` 第三波 91.5 → 92.0・第五波 84.0 → 84.5）。**カドの札を足してもツギのいない行は 0 セル**（Phase 0 の予告どおり——破片の書き手は `compare` でカドと1度も同席しない）。
**差し替え `反撃` の第四波は 75.5 → 99.5**（膠着 49 → 1・棘 4.82 → 6.89 回/戦）で第210期の後退が戻ったが、**`反撃改` の第四波は 7.0 のまま**（受け切りが 0.9 回/戦しかない・膠着 186）。
**貼る相手（Y1）と応急処置の条件（Y2）はほぼ効かない**——Y0 の板の 7〜8 割が既に同じ相手に行っており、応急処置は「1ターン1回」で止まった回数が貼った回数の 2.5 倍（ツギの在席行・差し替えでも同数・R315）。
ツギの在席 3 行の全員生存 43.7 → 45.8・差し替えの第五波の全員生存 70.6 → 74.4（リリ 57.6）。**ポンが遊んだ編成（パターン2・ガルド → ガン）では第三波でササが 200 戦とも倒れ、版で変わらない**——勇者候補がササの身構えより先に毎ターン 23 で殴り、応急処置は1ターン1回を使い切る。ツギに積もった破片はササの身構えが弾いた隣へ配った分
——経緯は design/PHASE211_TSUGI5.md ／ 指示書は design/PHASE211_TSUGI5_SPEC.md
その1つ前が **61編成**（**第210期。ツギの板を「敵に左右されない厚さ」にし、応急処置と腕を足した後**）で
**100 / 81.7 / 83.8 / 73.1 / 69.5**（**主判定19行は 100 / 75.7 / 85.2 / 81.1 / 72.6**）——歯止めとの余裕 +39.4pt・情報セル 119 → 116（主判定 36 → 35）・第五波 95% 超 24 → 25。**線は置かず、`Run` の引数も増やしていない。**
動いたのはツギの 3 行だけ（在席平均 78.1 → 90.3・全員生存 23.2 → 43.7・`死の連鎖` 第四波 0.5 → 100.0）。寄与のほとんどは応急処置（W2 − W1 ＝ 勝率 +8.2・全員生存 +17.8）で、腕はほぼ 0。
**リリの席にツギを置く差し替えの第五波は勝率 89.9 → 98.8（リリ 99.8）・全員生存 24.8 → 70.6（リリ 57.6）**、全員生存でリリを上回るセルは 13 → 19 / 32。
**ただし第四波の `反撃` 98.0 → 75.5・`反撃改` 25.5 → 7.0 は下がった**——厚い板がカドの棘の燃料（HP への被弾）を消す（R155 の再発）。
応急処置は1戦 1.1〜1.7 回・受けた駒は受けなかった駒より 22〜42pt 多く生き延びる・粛の第二波ではほぼ止まる
——経緯は design/PHASE210_TSUGI4.md ／ 指示書は design/PHASE210_TSUGI4_SPEC.md
その1つ前が **61編成**（**第209期。ツギの反射に「残った板の厚さ」の半分を乗せた後**）で
**100 / 81.8 / 83.5 / 71.5 / 68.9**（**主判定19行は 100 / 75.7 / 85.2 / 81.1 / 72.5**）——歯止めとの余裕 +39.3pt・情報セル 119 → 119・第五波 95% 超 24 → 24。**線は置かず、`Run` の引数も増やしていない。**
動いたのはツギの 3 行だけ（在席平均 74.7 → 78.1・`被弾強化` 第二波 3.0 → 22.5）。**反射1本は 6.7 → 13.0（R2）→ 18.9（R3・厚さそのまま）だが、1戦の合計は ×1.45 ／ ×1.79 にしかならない**（敵が早く倒れ、同じ攻撃の2本目以降が空振りする）。
**リリの席にツギを置く差し替えの第五波は勝率 88.2 → 89.9（リリ 99.8）・全員生存 7.5 → 24.8**——勝ちの中身は良くなり、負け戦は負けたまま。
**`反撃改` の膠着は 260 → 253 / 800 で動かない**——ネルが敵の腕を下げるので板も一撃も小さく、反射の燃料が無い（R314）。3 本以上返る攻撃は 12% → 7% に減り、代わりに主が 1〜2 本目で倒れる
——経緯は design/PHASE209_TSUGI3.md ／ 指示書は design/PHASE209_TSUGI3_SPEC.md
その1つ前が **61編成**（**第208期。ツギの板を「撃ち返す盾」にし、燃えやすさをダメージ倍へ、分かちを破片の後ろへ移した後**）で
**100 / 81.4 / 83.3 / 71.5 / 68.8**（**主判定19行は 100 / 75.7 / 85.2 / 81.1 / 72.4**）——歯止めとの余裕 +39.2pt・情報セル 120 → 119（主判定 38 → 36）・第五波 95% 超 24 → 24。**線は置かず、`Run` の引数も増やしていない。**
動いたのはツギの 3 行だけ（反射で +4.9pt・膠着 11 → 0）。**分かちの後置で動いたツギのいない行は 0**（殴られた味方が破片を持たなければ効かない）。
**リリの席にツギを置く差し替えでは、全員生存勝ちが第二・三・四波でリリを上回った**（第四波 67.8 対 61.9——ドハの倒れ 200 → 14 / 0 / 0）が、勝率で上回るのは 32 セル中 1、第五波は大きく負ける。
**反射1本は平均 6〜7**、1回の攻撃で 3 本以上返るのは 1 割前後。**ダメージ倍の燃えやすさは代金として働く**（ボルグの隣で全員生存 38.8 → 23.0・ベニの隣では資産）
——経緯は design/PHASE208_TSUGI2.md ／ 指示書は design/PHASE208_TSUGI2_SPEC.md
その1つ前が **61編成**（**第207期。置き去りのナラを「継ぎ当てのツギ」に転生させた後——治さず、塞ぐ**）で
**100 / 81.0 / 82.9 / 71.4 / 68.8**（**主判定19行は 100 / 75.5 / 85.2 / 81.1 / 72.5**）——歯止めとの余裕 +39.3pt・情報セル 120 → 120（主判定 39 → 38）・第五波 95% 超 23 → 24。**線は置かず、`Run` の引数も増やしていない。**
ツギを含まない 58 行は 290 セル 0 件差分、旧ナラ（T0）に戻すと 15 セル一致。在席3行は `分散回復` 68.2 → 98.4（全員生存勝ち 8.8 → 57.4）・`被弾強化` 61.5 → 66.6・**`死の連鎖` 49.5 → 46.1**（ナラの削りがゾトとリィカの燃料だった）。
**リリの席にツギを置く差し替え（8 行）では勝率でツギが上の行・波が 0**（殴らない駒で打点が1枚抜ける）、全員生存が上がるのは第三波（渇き）だけ（26.9 → 36.0）。
**板はガルドに届く**（`耐久` 第四波のガルドの倒れ 200 → 58 / 200）が、**分かち（ドハ）の取り分は守らない**（ドハは第四波で 200 / 200）、**`反撃改` は膠着 2 → 378 / 800**（板が吸い切るとカドの棘が鳴らない・R155 の再発）。
**燃えやすい板の倍は 826 回起きて勝敗の違う戦 0**（火の書き手が持続より早く点け直す・R312）
——経緯は design/PHASE207_TSUGI.md ／ 指示書は design/PHASE207_TSUGI_SPEC.md
その1つ前が **61編成**（**第206期。リリの段を三角数に、祝福の儀を「吸う量の5倍を残った敵で等分」にした後**）で
**100 / 81.0 / 82.8 / 70.7 / 67.6**（**主判定19行は 100 / 74.2 / 83.8 / 79.9 / 70.1**）で**小数第1位まで第205期と同じ**——歯止めとの余裕 +36.9pt・情報セル 120 のまま。`compare` で動いたのは2セル（`反撃` 第二波 98.5 → 98.0 ／ `惨禍×被弾強化` 第二波 69.0 → 67.5）。**線は置かず、`Run` の引数も増やしていない。**
**三角数で段3 以上は第四波 74〜100% → 0〜36%**、ただし与ダメも回復もほぼ動かない（段が上がる頃には聖痕の無い敵が残っていない）。
**5倍の等分で「儀式で決着」は第四波 +14〜+73pt**（`引き受け` 0 → 73%・`反撃` 25 → 56%・`反撃改` 32 → 46%）だが、決着ターンは 0〜0.3 しか縮まない
——経緯は design/PHASE206_LILI3.md ／ 指示書は design/PHASE206_LILI3_SPEC.md
その1つ前が **61編成**（**第205期。リリの吸う量を「味方が受けた痛み」から取り、溢れを捨て、施した累計で1手番に吸う敵を増やし、敵の強弱も移すようにした後**）で
**100 / 81.0 / 82.8 / 70.7 / 67.6**（**主判定19行は 100 / 74.2 / 83.8 / 79.9 / 70.1**）
——**歯止め 33.2% との余裕は +36.9pt**。情報セル **125 → 120**・第五波 95% 超 **19 → 23**。**線は置かず、`Run` の引数も増やしていない。**
**リリを含まない 53 行は 265 セル 0 件差分**、在席 8 行を第204期の札（V0）に戻すと 40 セル 0 件。在席 8 行の平均 **93.9 → 98.9**（梯子 V0 → V1 → V2 → V3 → V4 ＝ 93.9 → 97.7 → 98.0 → 99.0 → 98.9・**寄与はほぼ全部「吸う量の参照先」**）。
**ポンの行（`反撃改`）の第四波はリリの与ダメ:回復が 3.74 → 0.93**、カドの与ダメ 195.6 → 506.3、破片は 0。**ただし第五波では吸う量＝与ダメが 2〜4 倍になり、押される戦で火力役にも戻る**。
**段は速い**（第五波は 1〜2 ターン目で段1）。**強弱の移しは移すのがほぼ全部ネルの弱体**で、第四波の痛みが 3 倍になる（天井なので勝率には出ない）。
**溢れを破片にしたまま痛みから取る版（V1）だけ膠着が出る**——破片で受けた分は痛みに入らないので、自分の施しが自分の吸う量を削る（R311）
——経緯は design/PHASE205_LILI2.md ／ 指示書は design/PHASE205_LILI2_SPEC.md
その1つ前が **61編成**（**第204期。継ぎ当てのノノを施しのリリに転生させた後——敵から吸って味方に与え、敵の状態も移してしまう**）で
**100 / 79.1 / 82.8 / 70.7 / 66.9**（**主判定19行は 100 / 74.2 / 83.8 / 79.9 / 68.7**）
——**歯止め 33.2% との余裕は +35.5pt**。情報セル **138 → 125**（主判定 47 → 43）・第五波 95% 超 **16 → 19**。**線は置かず、`Run` の引数も増やしていない。**
**リリを含まない 53 行は 265 セル 0 件差分**、在席 8 行を旧ノノに戻すと第203期と 40 セル 0 件。在席 8 行の平均 **77.2 → 93.9**（下がったのは `反撃` の −0.6 だけ）
——**効いたのは「自分を削らなくなった・殴れるようになった」の合計で、状態を移す代金は書き手のいない4行で 0.0、呪いの行で −1.9 / −7.4**。
リリが倒れた戦は9行すべてで減った（耐久 50.1 → 7.4%）・`反撃改` の膠着 311 → 6 戦・1手番の回復は第三波を除いて 11.1 → 12.8（吸えた量 16〜19 の一部は溢れて破片へ）
——経緯は design/PHASE204_LILI.md ／ 指示書は design/PHASE204_LILI_SPEC.md
その1つ前が **61編成**（**第199期。ガルドの剣の段を直した後——受け流した刃も傷に数え・在庫を残し・相打ちで勝つ**）で
**99.9 / 77.5 / 82.0 / 67.5 / 63.6**（**主判定19行は 100 / 72.1 / 82.2 / 74.6 / 64.2**）
——**歯止め 33.2% との余裕は +31.0pt**。情報セル **141 → 140**・第五波 95% 超 **14 → 16**。**線は置かず、`Run` の引数も増やしていない。**
**ガルドを含まない 26 行は 130 セル 0 件差分**、「198」の版は第198期の表と 305 セル 0 件。動いたのはガルドの在席 29 行・43 セルで**全部上**（下がったセル 0）。
**剣の段に入った戦の勝率は 25.8 → 60.2%**（第198期の盾剣 62.1% の 1.9pt 下）・相打ち勝ちは入った戦の 7.7%・**倒れるまでは 0.9 → 1.1 ターンしか延びない**
——**延命ではなく打点で勝っている**（上乗せ 1.25 → 14.41・剣の段の攻撃力 約 20 → 約 47・R306）。寄与は 傷 25.6pt ＞ 在庫 8.9pt ＞ 相打ち勝ち 7.7pt（入った戦の勝率）。
大きいのは第五波（`渡し` +74.5・`燃焼` +47.0・`鱗改` +46.0・`責め苦` +45.5）
——経緯は design/PHASE199_GALD_LAST2.md ／ 指示書は design/PHASE199_GALD_LAST2_SPEC.md
その1つ前が **61編成**（**第198期。ガルドに剣の段（剣＋傷）を足した後**）で
**99.9 / 77.2 / 81.4 / 67.2 / 54.7**（**主判定19行は 100 / 72.1 / 82.0 / 74.6 / 55.8**）
——**歯止め 33.2% との余裕は +22.6pt**。情報セル **141 → 141**・第五波 95% 超 **11 → 14**。**線は置かず、`Run` の引数も増やしていない。**
**ガルドを含まない 26 行は 130 セル 0 件差分**、剣の段の札を外した「無」は第197期の表と 305 セル 0 件。動いたのはガルドの在席 35 行のうち 25 行・38 セル（上 26 ／ 下 12）。
**剣の段に入る戦（＝ガルドが最後の1体になる戦）は在席行の 13.0%**（第五波 44.1%）で、**その戦の 30 ターン打ち切りは 38.4% → 0.0%**、
**ただし剣を抜いてから平均 0.9 ターンで倒れる**（受け流しを捨てた代金）ので、その戦の勝率は 18.3 → 25.8% にしかならない（盾剣の版は 62.1%）。
斬り返しと相打ちが剣の段のダメージの 66%。剣＋傷で足した攻撃力は平均 1.25（庇って身に受けた傷の累計が平均 16.1——**受け流しが庇いの大半を消している**）。
−10pt 以上の低下は2セル（`縛め非収入型` 第三波 −14.5・`追撃×毒` 第五波 −10.5。記録のみ）
——経緯は design/PHASE198_GALD_LAST.md ／ 指示書は design/PHASE198_GALD_LAST_SPEC.md
その1つ前が **61編成**（**第197期。ベニに紅蓮を足した後**）で
**99.9 / 76.9 / 81.7 / 67.2 / 52.4**（**主判定19行は 100 / 72.0 / 82.2 / 74.6 / 54.9**）
——**歯止め 33.2% との余裕は +21.7pt**。情報セル **141 → 141**・第五波 95% 超 **11 → 11**。**線は置かず、`Run` の引数も増やしていない。**
**`compare` で動いたのは1セルだけ**（`毒+耐久` 第二波 93.5 → 96.5）。ベニを含まない 59 行は 295 セル 0 件差分、紅蓮の札を外すと第196期の表と 305 セル 0 件。
紅蓮は在席行の 4〜7 割の戦で放たれるのに勝率が動かない——**放つのは第二波と第四波（既に 93〜100% 勝つ波）で、第三波（渇き）は構造的に 0、第五波はベニが 3〜4 ターン目で倒れて 0〜30%**（R304）。
**勝ち方は動いた**（`毒+ベニ+ラウ` 圧勝率 52.0 → 77.6%・`毒+耐久` 6.6 → 26.8%・第四波の決着T 10.54 → 8.99 ／ 7.97 → 6.00）。
第四波では初回がちょうど第2ターン——**燃料の大半はベニ自身が第1ターンに満タンの隣へ分けた火**（6 ＋ 6 がそのまま溢れる）。
毒と直撃の版はほぼ同じ（在席 +0.8 ／ +1.0・主表S 77.4 ／ 76.9）、低閾（6）は放つ回数が 1 割前後しか増えない、ミオの +4 による増分は 0.0〜0.2 層／戦。
差し替え表 25 行の 毒 − 無 は平均 +0.1pt（放った戦 6.9%）。第196期の主表（S・7行）は 無 75.7 → 毒 77.4（`追撃×毒` の元' は除外）
——経緯は design/PHASE197_BENI_GUREN.md ／ 指示書は design/PHASE197_BENI_GUREN_SPEC.md
その1つ前が **61編成**（**第196期。スィドの吐く相手を散らした後**）で
**99.9 / 76.8 / 81.7 / 67.2 / 52.4**（**主判定19行は 100 / 71.8 / 82.2 / 74.6 / 54.9 で第194期から動かない**）
——**歯止め 33.2% との余裕は +21.7pt**。情報セル **142 → 141**・第五波 95% 超 **10 → 11**（`毒+ベニ+ラウ` 第五波 88.5 → 97.0）。**線は置かず、`Run` の引数も増やしていない。**
変えたのは1点だけ——**吐く相手を「印のまだ無い敵のうち攻撃力最大」に**（`SpewTrait.SpewSpreads`）。スィドを含まない 57 行は 285 セル 0 件差分、散らさない版（`SpewFixed`）に戻すと第195期の表と 305 セル 0 件。
在席4行は 0.0〜+2.1pt。**序盤の手当ての2版（S+反＝殴られたときの毒 +8 ／ S+HP＝HP 100）は診断でだけ並べた**（規定の版は S・採否はポンが決める）。
**主表（毒の7行・ガルドの席にスィド・ベニを中央へ）の平均は 195 66.5 ／ S 75.7 ／ S+反 88.2 ／ S+HP 84.0**。スィドの倒れは 83 ／ 78 ／ 66 ／ 66%、2ターン目までの倒れは 35 ／ 32 ／ 28 ／ **15%**
——**S+反がいちばん勝ち、S+HPがいちばん序盤に落ちない**。ガルドの穴（元 − 版）は `毒` と `毒爆弾` に3版とも残る。
**Phase 0 の答え**: 印の 82% は殴られで付き、吐きの 68% は既に印のある敵に当たっていた。序盤に倒れるスィドは**4体以上に1〜2発ずつ当てられて**倒れている（1体の強敵ではない）。
**ベニを中央に「替える」と、中央の毒の書き手が抜けた4行のうち3行でスィドがかえって倒れやすくなる**（戦が長引く・予測 P3 は ×・R016 の再発）。`追撃×毒` はガルドありでベニ中央にすると毒の書き手が 0 になり 0.0%
——経緯は design/PHASE196_SID2.md ／ 指示書は design/PHASE196_SID2_SPEC.md
その1つ前が **61編成**（**第195期。毒吐きのスィドを転生させた後——手番で吐く＋痺れ毒**）で
**99.9 / 76.8 / 81.7 / 67.2 / 52.3**（**主判定19行では 100 / 71.8 / 82.2 / 74.6 / 54.9**＝第194期と同じ）
——**歯止め 33.2% との余裕は +21.7pt**。情報セル **146 → 142**・第五波 95% 超 **8 → 10**（`毒爆弾`・`澱み喰い` の第五波が 98.5 / 99.5%）。**線は置かず、`Run` の引数も増やしていない。**
スィドは攻撃を捨て（`Actions = [Skill]`）、手番で**現在攻撃力が最も高い敵**に毒 +6 と痺れ毒の印（`Spew`）、殴ってきた敵にも毒 +4 と印（`Venom`・隣の味方への漏れは今のまま）。
**印のある敵は与ダメージが毒の層 × 3%（上限 60%）下がる**（`Numb`）。**スィドを含まない 57 行は 285 セル 0 件差分**、旧スィドに戻すと 305 セル 0 件。
動いたのは在席の4行だけで全部上がった（`毒+ベニ+ラウ` 67.1 → 97.1 ／ `毒爆弾` 84.1 → 99.6 ／ `澱み喰い` 92.9 → 99.9 ／ `毒` 99.8 → 100.0）。
**主表（毒の書き手とガルドがいる 7 行でガルドの席に新スィド）は、新 > 旧・新 > 素体が 7 / 7（スィドの値 平均 +39.1pt）だが、ガルドの穴が埋まったのは `追撃×毒` の1行だけ**
（残り 6 行は +13.1〜+26.3pt 届かず、穴は第五波に残る）。**ガルドの席のスィドは 72〜100% の戦で倒れ、倒れた戦の 24〜55% は2ターン目まで**。
**印の 8 割・減らした量の 7 割は「殴ってきた敵」から来る**（吐きは同じ敵に当たり続けるので新しい印は1戦 0.8 体）。上限 60% には 2.2〜2.7 ターン目に届き、ミオの有無の差は 0.18 ターン。
**主表のベニのいる2行は、どちらもベニがガルドの席の隣にいない**ので「ベニ＋スィドで穴が埋まるか」には答えていない（予測 P3 は逆向きに外れた・R287 の再発）。
事後にベニを中央へ動かすとスィドの倒れる割合は 97 → 54%・99.9 → 69% に下がるが、**ガルドありの元も同じだけ上がり、穴は残る**（R303）
——経緯は design/PHASE195_SID.md ／ 指示書は design/PHASE195_SID_SPEC.md
その1つ前が **61編成**（**第194期。澱みのミオを転生させた後——濃縮の印＝刻みの追加回数**）で
**99.9 / 76.5 / 81.4 / 66.8 / 49.8**（**主判定19行では 100 / 71.8 / 82.2 / 74.6 / 54.9**）
——**歯止め 33.2% との余裕は +21.7pt**。情報セル **151 → 146**・第五波 95% 超 **7 → 8**（`毒 (グザ×ミオ×ラウ)` が 100%）。**線は置かず、`Run` の引数も増やしていない。**
ミオは手番で旧の +4 層に続けて、**次の刻み（毒の層 ＋ 燃焼中なら 6）が最も大きい敵とその隣に濃縮の印を +1**（`Concentrate`）、代金は**ミオの隣の味方にも印 +1**（`ConcentrateLeak`）。
**印が n の駒は毒と燃焼の刻みを同じ量で 1+n 回受ける**（層・残りターンの減算は1回分・軛は1回ずつ・起爆も 1+n 回・戦闘中は消えない・上限なし）。
**指示書は測定の途中で3度変わった**——初版（敵の毒の層を2倍）は測ってから捨て、0/1 の印（刻みを2回）は測る前に捨てた（予測はその都度コミット）。
**ミオを含まない 56 行は 280 セル 0 件差分**、旧ミオに戻すと採用前の表と 305 セル 0 件。在席は `毒` 59.2 → **99.8** ／ `毒+耐久` 47.4 → 72.0 ／ `澱み喰い` 88.0 → 92.9 ／ `追撃×毒` 50.6 → 94.9 ／ `刻み×澱み` 26.9 → 27.0 ／
交差帯 `毒×傷` 5.5 → 62.0。差し替え表（毒の書き手を含む 4 行でいちばん帰属の低い1枚をミオに）は **Δ素体 +24.0〜+97.1（4 / 4 が正）**。
**第四波の上げ幅がいちばん大きい**（+32.0。初版は −2.4——層を大きくすると軛に切られ、回数を増やすと切られない・R284 の再発）。
**代金はベニが隣の `毒+耐久` で最大（−12.3）**——ミオは中央（隣4枚）で、ベニの結界が覆うのはそのうちグザだけ。印の最大は1戦平均 1〜3.7（全戦の最大 6）で、
**1回の刻みの量は旧と変わらない**（毒の刻みが 25 に届くターンは ±0.3 T）——速くなったのは「倒れるまで」の方。**敵の燃焼の刻みはこの期の表では 0**（敵に火を付ける駒がいない）
——経緯は design/PHASE194_MIO.md ／ 指示書は design/PHASE194_MIO_SPEC.md
その1つ前が **61編成**（**第193期。溢れた回復をベニが啜るようにした後・ベニの転生の一区切り**）で
**99.9 / 75.3 / 79.5 / 65.1 / 47.1**（**主判定19行では 100 / 70.1 / 79.8 / 74.5 / 53.9**）
——**歯止め 33.2% との余裕は +20.7pt**。情報セル **151 → 151**・第五波 95% 超 **7 → 7**。**線は置かず、`Run` の引数も増やしていない。**
変えたのは1点だけ——**隣で満タンに溢れた反転の回復をベニに流す**（`InverseTrait.OverflowToHolder`）。**ベニを含まない 59 行は 0 件差分**、
`false` で組むと `compare` も `beni run` も第192期と1文字も違わない。在席は **`毒+耐久` 31.0 → 47.4**（第4波 39.5 → 99.0%）、`毒+ベニ+ラウ` は1セルも動かない。
**流し込める溢れは多くの行で1戦 0〜15**（第192期の「溢れた回復」の多くはベニ自身と渇きの分で、流さない）。**書き手がベニに届かない 6 行ではベニは 99.9% 倒れたまま**
（流れ込み 1.9〜8.7 対 被ダメ 70〜90）。流し込みは序盤ではなく**ベニが傷ついてから**入る（`毒+耐久` は 1〜3 ターン目が 2%）。差し替え表の第192期比は平均 +0.4pt
——経緯は design/PHASE193_BENI_SIP.md（第190〜193期のまとめ表つき）／ 指示書は design/PHASE193_BENI_SIP_SPEC.md
その1つ前が **61編成**（**第192期。ベニ自身を結界の内側に入れた後**）で
**99.9 / 75.2 / 79.5 / 64.2 / 47.1**（**主判定19行では 100 / 69.7 / 79.8 / 71.4 / 53.9**）
——**歯止め 33.2% との余裕は +20.7pt**。情報セル **151 → 151**・第五波 95% 超 **7 → 7**。**線は置かず、`Run` の引数も増やしていない。**
変えたのは1点だけ——**反転と反転の裏がベニ自身にも効く**（`InverseTrait.IncludesSelf`）。**ベニを含まない 59 行は 295 セル 0 件差分**、
`IncludesSelf = false` で組むと `compare` も `beni run` も第191期と1文字も違わない。在席2行は **`毒+耐久` 18.4 → 31.0・`毒+ベニ+ラウ` 29.1 → 67.1**
（第4波 0.0 → 100.0%。**旧ベニの 22.6 を初めて大きく上回った**）。ベニが倒れた戦の割合は 27 行の平均で 88.8 → 80.7%、
**刻みの大きい 13 行では平均 −14.6pt**（`毒+ベニ+ラウ` 84.1 → 37.2%）——ベニ自身が癒えた量は十数点なのに、**HP64 に対して被ダメ 55〜91 の境目のすぐ上にいた**ので大きく動いた。
**差し替え表 25 行の第191期比は平均 +0.4pt**（上がる 13 ／ 下がる 6）で、**ゴルムとヴェルが両方隣の 3 行は −13.9〜−14.9**（代金 −6 → −21.6。ベニ自身の裏は 5.7〜5.9 だけ）。
**書き手がベニに届かない 6 行はベニが 100% 倒れたまま**。溢れた回復も増えた（名目の約半分を捨てる）
——経緯は design/PHASE192_BENI_SELF.md ／ 指示書は design/PHASE192_BENI_SELF_SPEC.md
その1つ前が **61編成**（**第191期。ベニの手番を「火 → 毒 → 毒」の周期にした後**）で
**99.9 / 74.7 / 78.8 / 62.1 / 47.0**（**主判定19行では 100 / 69.0 / 79.2 / 70.0 / 53.9**）
——**歯止め 33.2% との余裕は +20.7pt**。情報セル **150 → 151**・第五波 95% 超 **7 → 7**。**線は置かず、`Run` の引数も増やしていない。**
**ベニを含まない 59 行は 295 セル 0 件差分**（ヴェルの修正込み）、第190期版に戻すと 305 セル 0 件。在席2行は
**`毒+耐久` 12.6 → 18.4・`毒+ベニ+ラウ` 21.1 → 29.1**（上がったのは第2波だけ。旧の 51.1 / 22.6 にはまだ届かない）。
味方が癒えた総量は 17.0 → 26.4 ／ 32.8 → 47.0（旧 148.7 / 146.3）。**燃焼の回復は 1〜3 ターン目で名目の 49% しか癒えない**（満タンで捨てる）。
差し替え表 25 行の第190期比は平均 **+0.5pt** で、**上がるのは中央のベニの隣が全部燃える行**（`火選り代金型` +21.0）、
**下がるのはベニが 2〜3 ターン目で倒れる行**——倒れた後に隣が本物の火で焼かれる（離れた後の燃焼 10.7〜14.9/戦）。
ベニは手番を1回も失っていない（止まった手番 0.00）。ヴェルの修正は第190期版の値を ±0.2pt 動かした
——経緯は design/PHASE191_BENI_CYCLE.md ／ 指示書は design/PHASE191_BENI_CYCLE_SPEC.md
その1つ前が **61編成**（**第190期。毒喰らいのベニを反転の結界に転生させた後**）で
**99.9 / 73.8 / 78.8 / 62.1 / 47.0**（**主判定19行では 100 / 67.9 / 79.1 / 70.0 / 53.9**）
——**歯止め 33.2% との余裕は +20.7pt**（第189期 +21.6pt）。情報セル **152 → 150**・第五波 95% 超 **7 → 7**。
**線は置かず、版（旧／新／マイナスなし／手番なし／素体）の対照・差し替え表・帳簿・診断台だけ**（採否はポンが遊んで決める）。**`Run` の引数は増やしていない。**
新ベニは攻撃を捨て（`Actions = [Skill]`）、**隣の味方の毒・燃焼の削りを回復に変え**（`Inverse`）、**手番で隣の味方全員に毒 +1 層**（`Taint`）、
代金は**隣の味方への回復がダメージになる**（`InverseLeak`）。旧 `Devour` は定義だけ残す。
**ベニを含まない `compare` 59 行は 295 セル 0 件差分**、旧に戻すと 305 セル 0 件。**動いたのは在席の2行だけ**——
**`毒+耐久` 51.1 → 12.6**（第2波 92.5 → 19.5。主判定行で拒否権3に当たる・記録のみ）、`毒+ベニ+ラウ` 22.6 → 21.1（第3波＝渇き 0.0 → 57.5）。
**旧ベニは1戦に味方全体を 146〜149 癒していて、新は隣の2枚に 17〜33**。差し替え表（毒・燃焼の 25 行で1枚をベニに）の Δ素体は平均 −3.5pt（正 7 ／ 負 16）、
**正の底は `速攻` +25.5**（後1 でほぼ倒れず、ボルグの火の粉を薬に変える）、**負の底はゴルムかリィカが隣の行**（`惨禍×死の連鎖` −25.4）
——**自分を回復する駒（吸い・墓守・暴発）が隣では裏で自傷になる**（ゴルム隣の 6 行で代金 −10.7pt・R302）。診断台3つは素体が床（R146 の再発）
——経緯は design/PHASE190_BENI.md ／ 指示書は design/PHASE190_BENI_SPEC.md
その1つ前が **61編成**（**第189期。デバッファー3枚＝ネル・クビ・ハネを転生させた後**）で
**99.9 / 75.6 / 77.7 / 63.4 / 47.7**（**主判定19行では 100 / 71.8 / 78.4 / 74.2 / 54.8**）
——**歯止め 33.2% との余裕は +21.6pt**（第187期 +16.2pt）。情報セル **149 → 152**・第五波 95% 超 **7 → 7**。
**線は置かず、1枚ずつの対照・マイナスだけ外した対照・帳簿・診断台だけ**（採否はポンが遊んで決める）。**`Run` の引数は1本も増やしていない。**
**3枚とも攻撃を捨てた**（`Actions = [Skill]`）——ネル＝手番で呪いを広げ（まだ呪われていない敵のうち攻撃力最大の1体に呪い・呪い持ち全員 −4）、
代金は隣の味方 −2（`HexLeak`）／クビ＝手番で攻撃力最大の敵とその隣を萎縮（次の1回の攻撃が半分・`StatusKeys.Daunted`）、
被ダメ −30% は残し、旧の「味方全体 −9」を「隣の味方も萎縮」（`DauntLeak`）に差し替え／ハネ＝手番で前列の攻撃力最大の敵を同じ側の後列へ突き返して転ばせ、
代金は自分が隣の味方（スロット最小）と入れ替わる（`Overrun`）。旧の札 `Cower` / `Shove` は定義だけ残す。
**3枚を含まない `compare` 53 行は 265 セル 0 件差分**、3枚を旧に戻すと採用前の `docs/balance.md` と 305 セル 0 件。
**動いたのは 8 行**——ネルの行は **速攻 +48.9 ／ 突き出し +29.9 ／ 反撃 +23.9**（**粛の波の `反撃 (ヒサ×カド)` 第二波が 0.0 → 89.0**）、
**`反撃改 (ドハ×カド)` は −13.4**（漏れがドハに入る）。**漏れの代金は隣で桁が変わる**（隣がセロ＝攻 ×2 の `突き出し` で −37.3・R300）。
**クビの2行は落ちた**——**`逆しま+後備え` 100 → 0.0%（4波すべて）**・`逆しま改` 第五波 100 → 85。2行ともウツが隣で、
**旧の −9 はウツの燃料だった**（R301）。ただし事後の表F では**毒の行に入れたクビは素体比 +43.7pt**（9 行・正 8 ／ 負 0）。
**ハネは移動軸の台（バサ・ヨミ・シオ）で代金が +24.7pt**（入れ替えなしの版は素体より弱い）、`compare` の2行は +2.5 / +3.5。
**交差帯 `弱体×移動 (ハネ×バサ×ウツ)` は Q3 で落ちた**（ハネが弱体を書かなくなったので「弱体」の側が空・差し替えは次の期）。
**`--map11-verify` は踏破 逆 35.5 → 98.6%**（かき回し隊にハネ・マップは敵の倍率なし）
——経緯は design/PHASE189_DEBUFF.md ／ 指示書は design/PHASE189_DEBUFF_SPEC.md
その1つ前が **61編成**（**第187期。敵の数値に倍率 115 / 115 を掛けた後**）で
**100 / 74.9 / 78.8 / 63.8 / 47.7**（**主判定19行では 100 / 69.3 / 76.5 / 67.2 / 49.4**）
——**歯止め 33.2% との余裕は +16.2pt**（第186期 +40.5pt）。情報セル **112 → 149**・第五波 95% 超 **22 → 7**・0% のセル 12 → 25。
**敵の特性・波ルールの数値・配置は1つも触っていない**（`EnemyScaleRule`・`BossRule.Scale` に相乗り・`Run` の引数は増やしていない）。
**7 版（S0〜S4 の対角線 ＋ HP だけ・攻撃だけ）を測る前に固定し、「足切り 40% の内側で情報セル最大」で S1 を採った**
（S2 は主判定の第五波 20.2% で足切り）。**参考の 5% 刻みでも頂上は 115**（105 → 118 ／ 110 → 138 ／ 115 → 149 ／ 120 → 141）。
**×1.15 で第五波の平均が 71.7 → 47.7（−24.0pt）落ちる**——予測は ○2 / △3 / ×3 で、外れた3本は「S1 は小さな変化」という同じ思い込み（R298）。
**勝率を下げるのは HP、情報セルを増やすのは攻撃**（H3 49.9% / 145 セル 対 A3 53.3% / 162 セル）。
**S1 の落ち方は軸で偏る**——傷（ノミ入口）と毒の行が −29〜−56pt、A群（ヒサ・ザン・ソラ・ガン）の在席行は −5〜−8pt で**まだ天井の近く**。
**ハイパーキャリーの台は S1 でも全波 100%**（解けるのは S2 の第五波から）。
**作戦マップには掛けない**（ポンの判断・`Map11.EnemyScale = None`）——掛けると `--map11-verify` の踏破 正 99.5 → 86.1 ／ 逆 35.5 → **8.1**% まで落ちたため。
外した後の `--map11-verify` は採用前と完全一致
——経緯は design/PHASE187_ENEMY_SCALE.md ／ 指示書は design/PHASE187_ENEMY_SCALE_SPEC.md
その1つ前が **61編成**（**第186期 追補。ソラに突き（`Thrust`・攻撃型を貫きに）を足し、逸らし先の差し替えを入れ、`逸らし (ソラ×カド)` の席を替えた後**）で
**100 / 83.3 / 92.1 / 85.5 / 71.7**（**主判定19行では 100 / 81.8 / 92.1 / 86.5 / 73.7**）
——**歯止め 33.2% との余裕は +40.5pt。** 情報セル **116 → 112**・第五波 95% 超 **19 → 22**（第185期比）。
**線は置かず、4版（旧／逸らしだけ／新／素の倍率）の対照と帳簿・診断台だけ。** **ソラを含まない 67 行は 0 件差分。**
**突きの威力は平均 11〜27・最大 100**（`止め` 行。第四波は軛で1発 25 に切られる）で、**1回に乗る回数の最大はどの台でも 4**
——ソラは毎ターン突くので、回数は「ソラの手番の間に受けた単体の一撃」しか溜まらない（R297）。
**逸らし先は 指差した敵 65〜72% ／ ほかの標持ち 0〜7% ／ 補助 24〜30%**（ほかの標持ちは、ソラが前のターンに付けて残った標）。
**席替えは帯B（seed 200..599）で +15.3pt**（82.4 → 97.7%）で採った——**ヒサはカドではなくソラを指す**ようになり、
この行の狙「ヒサの隣接最大HPは必ずカド」（第49期の残件Aの再現条件）は捨てた（`Presets.cs` のコメントに書いた）。
`逸らし (ソラ×カド)` は 69.2 → **97.5**（第185期比）・ソラの死亡率 93.6 → 14.2%。
**強化が倍率に乗る寄与（新 − 素の倍率）は `compare` の 6 行すべてで 0.0pt**——強化が届くゴルム／トモの行は既に 100% の天井にいる
（威力の分布は素の倍率より平均 +3〜+8・最大 ×2 大きい）。ハイパーキャリーの台（ソラ×ガン×ガルド＋ヒサ）は全波 100% の天井で、
突きの平均 37.1・最大 88・ソラの与害 73.8 → 184.6（逸らしだけ比）
——経緯は design/PHASE186_SORA.md の「追補」
その1つ前が **61編成**（**第186期。逸らしのソラに「半分を逸らす」（`Deflect`）を足した後**）で
**100 / 81.1 / 92.1 / 85.5 / 71.1**（**主判定19行では 100 / 81.8 / 92.1 / 86.5 / 73.6**）
——**歯止め 33.2% との余裕は +40.4pt。** 情報セル **116 → 114**・第五波 95% 超 **19 → 20**。
**線は置かず、旧ソラとの対照と帳簿・診断台だけ**（採否はポンが遊んで決める）。**`Run` の引数は1本も増やしていない**
（ノブは `DeflectTrait.DeflectPercent = 50` の `const`）。**ソラを含まない 67 行（compare 55 ＋ 交差帯 12）は 0 件差分**、
旧ソラに戻すと採用前の `docs/balance.md` と 305 セル 0 件。**ソラ在席 6 行はすべて上がる**（+0.5〜+12.5・下がったセル 0）
——最大は `止め (トメ×ソラ)` 第5波 49.5 → 94.0。**ソラの死亡率は 6 行すべてで下がる**が、4 行は 80% 前後で残る
——**残った死因は味方**（ボルグの巻き込みと火の粉が 1 戦 28〜39、ゴルムの吸いが 20〜26。4 行ともソラはボルグの隣）。
**逸らした一撃の 26〜34% は宛先が殴った本人**（R296）。ヒサの半減との重なりは `compare` で 0.06 / 0.30 回/戦しか起きず
（1 行はヒサがソラの隣にいない・もう 1 行はヒサが同値のカドを指す）、**診断台（ソラ中央・ヒサ後1）ではソラの死亡率 39.8% → 4.6%**。
`reseat` は `逸らし (ソラ×カド)` に **85.0%**（現行 70.5%・ソラ前1 × ヒサ後1 で隣になる席）を出している——**席は動かしていない**（次の期の材料）
——経緯は design/PHASE186_SORA.md ／ 指示書は design/PHASE186_SORA_SPEC.md
その1つ前が **61編成**（**第185期。A群の転生 3〜5枚目——クグ（組み付き）・シガ（見せしめ）・バン（踏みしめ＋範囲の盾＋据えた足）**）で
**100 / 81.2 / 91.0 / 85.0 / 69.4**（**主判定19行では 100 / 82.1 / 88.9 / 85.1 / 72.0**）
——**歯止め 33.2% との余裕は +38.8pt。** 情報セル **119 → 117**・第五波 95% 超 **18 → 17**。
**線は置かず、1枚ずつの対照と帳簿・診断台だけ**（採否はポンが遊んで決める）。**`Run` の引数は1本も増やしていない。**
**3枚を含まない 65 行（compare 54 ＋ 交差帯 11）は 325 セル 0 件差分**、3枚を第184期へ戻すと採用前の `docs/balance.md` と 305 セル 0 件。
動いたのは 8 行中 7 行（上がった 3・下がった 4）で、**最大は `追撃×据え` の −21.8pt**——バンが中央（隣4）で範囲を1戦に 151 点受け、
99.8% の戦で倒れる（R295）。**クグとシガが同席する行は `compare` に 0 行**なので、狙いの「4対2」は診断台でしか測れない
（台1 クグ×シガで2体以上の敵が手番を失ったターン 0.0 → 14.8%・勝率 74.4 → 81.1、1枚ずつなら −0.9 / +2.4）。
**シガ×ガンの叩き起こしループは回るが旧シガでも同じ**（見せしめ 0 回）で、のろまのドルガがいると叩き起こしはドルガに取られる（R220 の再発）。
**素体より弱い駒は 6 → 7 / 52 枚（7枚目はバン）**——経緯は design/PHASE185_REBIRTH_A2.md ／ 指示書は design/PHASE185_REBIRTH_A2_SPEC.md
**追補（ポンの指示）: 範囲の盾で隣から受け止めた分は半分にしてからバンが受ける**（`FootingTrait.ShieldPercent = 50`・層の軽減はその後。
バン自身に当たった分は今までどおり。`100` にすると本編と1ビットも違わない）。**現状値は追補の後の値**——
**100 / 81.1 / 91.4 / 85.0 / 69.7**（主判定19行 100 / 81.7 / 90.1 / 85.2 / 72.8・余裕 +39.6pt）・情報セル 119 → 116・第五波 95% 超 18 → 19。
バン在席行は 溜め改 81.2 → 84.4 ／ 縛め収入型 96.6 → 99.8 ／ 追撃×据え 36.1 → 36.8 ／ 反撃改2 73.6 → 74.6 ／ 強化×手番 99.6 → 98.8。
中央に置いたバンの倒れる率は 99.8〜100% → 31.0〜96.4% に割れた。素体より弱い駒は 7 → 6 に戻った（バン +0.34）。
**追補4（ポンの指示）: バンは殴られても層が1つ積もる**（`FootingTrait.StackOnHit = true`・手番の踏みしめも残す・最大3のまま）。
攻撃によるダメージが HP に届いたときだけ・**その攻撃が終わってから・1回の攻撃につき1層**（`PerformAttack` の枠が閉じるときに積む）。
`false` で追補2 と1ビットも違わない。**現状値は追補4 の後**——**100 / 81.0 / 91.5 / 85.0 / 69.7**（主判定19行 第五波 73.1・余裕 +39.9pt）。
3層に届くのは第3ターン → 1.6〜2.0 ターン目に早まったが、バン在席行は ±1.1pt・倒れる率は −0〜−6pt しか動かない。
**追補5（ポンの指示）: 層の上限を 3 → 5**（`FootingTrait.MaxLayers`・1層 −10% のまま最大 −50%。積み方と半分は変えていない）。
上限 3 で追補4 と1ビットも違わない。**現状値は追補5 の後**——**100 / 81.1 / 92.0 / 85.0 / 69.7**（主判定19行 第五波 73.1・余裕 +39.9pt）。
動いたのは中央の追撃×据えだけ（37.9 → 46.8・第3波 50.0 → 84.0・中央の倒れる率 95.9 → 83.5%）で、ほかのバン在席行は ±0.4pt。
その1つ前が **61編成**（**第184期。標の軸を入れた後——敵の標 +50%（`MarkRule`）・ヒサの転生（矢面＋逃げ回る）・ザンの転生（仇指し＋返り血）**）で
**100 / 81.4 / 92.0 / 85.1 / 69.9**（**主判定19行では 100 / 83.9 / 92.1 / 85.2 / 73.1**）
——**歯止め 33.2% との余裕は +39.9pt。** 情報セル **130 → 119**・第五波 95% 超 **12 → 18**（**この期に失ったもの**）。
**線は置かず、対照（§1 だけ／§1＋ヒサ／§1＋ザン／全部）と帳簿だけ**（採否はポンが遊んで決める）。
**動いたのは標に関わる駒（ヒサ・ザン・ソラ・トメ・カリ）を含む `compare` 15 行のうち 14 行**で、
**含まない 58 行（compare 46 ＋ 交差帯 12）は 290 セル 0 件差分**。3つを第183期へ戻すと採用前の `docs/balance.md` と 305 セル 0 件。
**13 行が上がり、下がったのは `反撃改3 (カド×ハギ)` の1行だけ**（−9.5pt・第5波 −30.5。(G2) では「制約」）。
**§1 がいちばん効いたのはトメの行**（`止め` +39.0・`止め改` +28.9）——**予測（トメは標を即座に消費するので小さい）は逆向きに外れた**（R294）。
**ザンは3行とも上がり**（`仇討ち×砕け` 45.6 → 99.5）、与害は同じ編成の他の平均の 1.14〜3.78 倍（旧 0.63〜2.18）。
**ソラは毎ターン味方の標を剥がすので、ヒサの守りの標も剥がす**——同席する2行でヒサの相手への被弾の約 38% が半減なしで入る（**直すかは判断待ち**）。
**`Run` の引数を1本足した**（`MarkRule`）。**検証用マップ 1-1 のカド隊（`反撃 (ヒサ×カド)`）にヒサがいる**ので `--map11-verify` は動いた
（2本抜き カド隊×南 40.4 → 90.6%）——経緯は design/PHASE184_MARK.md ／ 指示書は design/PHASE184_MARK_SPEC.md
その1つ前が **61編成**（**第183期 追補。ヴェルの縫う相手を「割合」で選び、封じられた手番は殴るようにした後**）で
**100 / 79.7 / 90.2 / 83.1 / 61.8**（**主判定19行では 100 / 80.1 / 90.4 / 82.1 / 62.6**）
——**歯止め 33.2% との余裕は +29.4pt。** 情報セル 127 → 130。
**追補で直したのはヴェルの2点だけ**（数値は据え置き）: ヴェル 14 行の平均は 第182期 77.1 → 初版 73.5 → **追補 74.8**
（下がる行は 12 / 14 のまま）。**ゴルムへの針は 13.67 → 9.49 回/戦でまだ1位**、減った分は爆ぜるゾトへ流れた
（R293 の続き）。リィカ 0.12・ムド 0.01 回/戦で、配置の問いはまだ立たない。ラウの行は1セルも動いていない。
以下は初版（第183期）の記述——初版の値は **100 / 79.7 / 88.4 / 83.2 / 62.3**（主判定 100 / 80.0 / 89.3 / 82.1 / 62.3）。
**線は置かず、1枚ずつの対照と帳簿だけ**（採否はポンが遊んで決める）。**`Run` の引数は1本も増やしていない**
——ヴェルは `Stitch`（`StitchHeal = 12` / `StitchScar = 3`）と `Actions = [Skill]`、
ラウは `Touch` ＋ `TouchLeak`（`LeakPerTouch = 1`。マイナスを別の札に切り出したので `yP` が組める）。
**蘇生と疫みは1文字も触っていない。** engine に足したのは計数と `PoisonRoute` の2本
（**`SoakRouteCount` 7 → 9・燃焼の添字 6 → 8 にずらした**）だけ。
**動いたのは 17 行（ヴェル 14 ／ ラウ 3。同席 0 行）＋ 交差帯 1 行で、2枚を含まない 55 行は 275 セル 0 件差分。**
**情報セルは 127 → 133・第五波 95% 超は 13 → 12。**
**ラウは素直に効く**（+3.5〜+13.6pt、交差帯 `毒×傷` +33.8pt・敵の毒の刻み +9〜+40%）。
**漏れの代金は同席で決まる**——ヴィオ同席 0.0（漏れの 93% を吸う）／素の隣 −2.6 ／ **ベニ同席 −13.4**
（ベニのマイナス＝味方の毒 ×2 と重なる。**指示書の「ベニなら資産」は外れ**）。
**ヴェルは 14 行中 12 行で下がった**（平均 −3.6・最大 `裂き` −12.5pt）——**針の 45% が大喰らいゴルム
（最大HP 150）に吸われ、殴る手番が事実上消えた**（R293。リィカは 0.15・ムドは 0.01 回/戦しか縫われない）。
**渇きに封じられた縫いは縫い跡も残さず、その手番は空く**（指示書に無かったので決めた。0.25〜0.89 回/戦。**追補で「殴る」に替えた**）
——経緯は design/PHASE183_REBIRTH_B3.md ／ 指示書は design/PHASE183_REBIRTH_B3_SPEC.md
その1つ前が **61編成**（**第182期。ムドの呪いをオンにし、暴発の上乗せを 5 → 10 にした後 ＝ H3**）で
**100 / 79.7 / 90.5 / 81.9 / 62.9**（**主判定19行では 100 / 80.4 / 90.4 / 82.4 / 63.1**）
——**歯止め 33.2% との余裕は +29.9pt。**
**変えたのは2つ**——`CurseRule.Default` を `(true, 50)` に（`HexTrait` と `ApplyDamage` の共有の段は第96期のまま）、
`EruptRule.Default` に **`Heavy: true`**（暴発の上乗せ 5 → `EruptTrait.HeavySwingBonus` 10・1発 13）。
**初版は呪いだけ（H1）を既定にしてコミットし、測った表を見たポンの判断で両方（H3）にした。**
第181期の既定は `CurseRule.Off` ＋ `EruptRule.Phase181` で引ける（回帰の検算）。
**動いたのは 8 行（全部ムド在席）・第181期比で下がったセルは 0**、ムドを含まない 64 行（`compare` ＋ 交差帯）は 320 セル 0 件差分。
**情報セルは 129 → 127（主判定 42 → 41）・第五波 95% 超は 12 → 13**（`置き去り×被弾強化` 97.0%）——**この期に失ったもの。**
いちばん動いたのは `速攻` 第4波 42.5 → 100.0 ／ 第5波 0.5 → 52.5、`毒→被弾強化` 第5波 3.0 → 51.5、`燃焼` 第5波 17.0 → 72.5。
**いちばん中身のある結果は3つ**——
**(1) 呪いの値段は同席する単体の打ち手で決まる**——`compare` のムド 8 行では呪い持ちが同時に 1〜2 体しか立たず
共有は 1戦 1.4〜5.1 点・勝率 **+1.0pt**（上乗せ 10 は +8.2pt）。ウツを隣に置いた診断台では 1戦 116 点・**+7.1pt**
（上乗せ 10 は **+0.1pt**）。**第96期の「効いた相手が意図とずれた」は `compare` に単体の打ち手が居なかったことの表れ。**
**(2) 呪いは粛の波で効く**——診断台の第二波は H1 で 70.0 → 98.0、上乗せ 10 では 70.0 のまま
（暴発は `CanActOutOfTurn` を通るが、共有はウツの手番の中の一撃が起こす。**読み**）。
**(3) 決着を縮める機構では受益者の与害は伸びない**（R292）——ウツの与害の 32% が共有に置き換わったのに総量は +0.7%。
**味方への共有は `置き去り×被弾強化` の1行だけ**（ムドを殴る味方が3枚いる行・42 点/戦・残存 −0.29 体）
——経緯は design/PHASE182_MUDO_HEX.md ／ 指示書は design/PHASE182_MUDO_HEX_SPEC.md
その1つ前が **61編成**（**第181期。ムドの暴発に床を置き、泥散りを暴発時へ移した後**）で
**100 / 79.7 / 90.2 / 80.9 / 59.1**（**主判定19行では 100 / 80.4 / 90.4 / 79.4 / 57.5**）
——**歯止め 33.2% との余裕は +24.3pt。**
**触ったのはムドだけ**（ヴィオ・ガンは第180期のまま1ビットも動かしていない）。
**動いたのは 8 行で全部ムド在席・全部上振れ**、**ムドを含まない 53 行は 265 セル 0 件差分**。
**変更は2つ**——**(i) 暴発の1発に床**（`max(素攻, 現在攻撃力) + SwingBonus`。
下げは素攻より下へ効かず、上げ＝号令の鬨・溜めはそのまま乗る）／
**(ii) 泥散りを「被弾ごと −1」から「暴発したとき −3」へ**（最初の1発より前に散らす。
**暴発が不発なら泥も散らない**）。
**版の切り替えに `EruptRule(bool Floor, SmearWhen Smear)` を1本足した**
——**強度の数値は1つも動かしていない**（`Threshold` / `SwingBonus` / `HealPerSwing` はそのまま。
新しい定数は `SmearTrait.PerErupt = 3` の1本だけ）。
**`EruptRule.Phase180` に戻すと第180期と1ビットも違わない。**
**いちばん中身のある結果は3つ**——
**(1) 床は 1 行しか動かさないが、その 1 行では決定的**（`速攻 (ボルグ×ムド)` **+15.3pt**）。
第180期の1発は `3 − 5 + 5 = 3` ＝ **素攻と同じ値**で、ネルの呪詛漏れが暴発を丸ごと潰していた
——床を置くと**1発の平均がちょうど 8.00**・ムドの与えた総害が **26.0 → 67.3（2.6 倍）**。
**床が効いた発が 0 でないのは `速攻` と診断台だけ**で、残る 7 行は 0.00 回/戦
——**ムドの `AtkBonus` を負にする経路を持つ行が `compare` 61 行に 1 行しか無い**
（R287「泥散りの読み手が隣に立つ行が 0 行」と**同じ盤面の疎さ**である）。
**(2) 発火口を暴発へ束ねたら、泥も粛に課税されるようになった**（R291）。
**第二波の泥は 18.27 → 0.12（150 分の1）**で、診断台（ムド×ウツ）の第2波は 100.0 → 70.0
——**泥を全部外した版（92.4）と 1 ポイントも違わない**。
第180期の泥は `OnDamaged` で撒いていたので**粛に1度も触れなかった**が、
暴発（`CanActOutOfTurn` を通る）へ束ねた瞬間に丸ごと課税対象になった。
**「泥を半分にした」のではなく「粛の波では泥が消えた」。**
**(3) 泥はまだ純損だが、第180期より安い**——新しいプラスの上で測った代金（R2 − R3・R289）は
**8 行中 7 行で負**（−18.5 〜 +0.3・平均 −8.1）で、第180期の泥散りの寄与（−6.8 〜 −47.8）から半減した。
**泥の総量も 12.32 → 7.41（比 0.60）。**
**予測は ○2 / △1 / ×1**で、外れた1本は「診断台は第180期より小さくなる」
——**小さくなるどころか R0 を 7.8pt 下回った**（(2) が理由）。
**情報セルは 128 → 129（主判定19行 41 → 42）・第五波 95% 超は 12 で不変**、
**`docs/` は 14 ファイルが動いた**（`units.md` はムドのマイナス1行 ／ `rules.md` は `EruptRule` の1行）
——経緯は design/PHASE181_MUDO_FIX.md ／ 指示書は design/PHASE181_MUDO_FIX_SPEC.md
その1つ前が **61編成**（**第180期。ムド・ヴィオ・ガンを転生させた後**）で
**100 / 78.7 / 88.7 / 80.1 / 58.2**（**主判定19行では 100 / 80.4 / 87.1 / 77.2 / 57.1**）
——**歯止め 33.2% との余裕は +23.9pt。**
**動いたのは 19 行**（ムド 8 ／ ヴィオ 2 ／ ガン 9 のうち 5）で、
**3枚のどれも含まない 42 行は 210 セル 0 件差分**（交差帯も 12 行中 2 行だけ）。
**3枚は `Presets.Compare` で1行も同席しない**ので、切り分けは行の上で完全に分かれる。
**`Run` の引数は1本も増えていない**——ノブは各 `Trait` の `public const` で、
**マイナスを別の `TraitId` に切り出した**（`Erupt` / `Smear` ／ `Blightfed` / `Spit` ／ `Rally` / `Reveille`）ので、
**版の切り替えは駒の `Traits` の配列を差し替えるだけでできる**（第74期の作法。`checkup` の `yP` も組める）。
**いちばん中身のある結果は4つ**——
**(0) 暴発は粛（第二波）で完全に止まる**（R290）。憤怒は受動の強化なので粛に1度も触れなかったが、
**同じ `OnDamaged` から出発しても払い出しが手番の外に出た瞬間に `CanActOutOfTurn` を通る**
——波別の暴発は**第2波で 8 行中 4 行が厳密に 0.00**（残り4行の 0.34〜0.72 も伝令を割った後）に対し
第3〜5波は 0.99〜4.39 回/戦で、`速攻` 第2波 23.5 → **0.0**・`毒→被弾強化` 80.0 → **0.0** はこれで説明が付く。
**通貨の変換先を「手番の外」へ移す設計は、盤面ルールの一覧を先に当て直すこと。**
**(1) 泥散り（ムドの新しいマイナス）は代金ではなく純損だった**（R287）。
**ムドとウツが隣接する行は `compare` にも交差帯にも 1 行も無い**ので、
泥散りの寄与は**在席 8 行すべてで負**（−6.8 〜 **−47.8**。最大は隣接次数4 の中央に座る `毒→被弾強化`）。
**同じ泥散りを、ウツの隣に置いた診断のローカル台では +7.5pt へ反転する**
——ウツが受けた弱体 5.0 → 15.9（3.2 倍）・ウツの与害 116.7 → **308.9**（2.65 倍）。
**機構は狙いどおりに働いていて、届く席が盤面に無いだけである。**
**(2) 「動かなかった味方を買う」機構の受け手は、設計時の想定ではなく後から入った札が決める**（R288）。
叩き起こしが起こしたのは のろまのドルガだけでなく**廃棄聖騎士ガルド**で、
**ガルドが手番を落とすのは第136期の受け流しの構え**（`ParryRule.Relay`）——
号令が設計された第11期には存在しなかった受け手である。
**休むのが不動のカドだけの行（`反撃改2`）では発火が厳密に 0.00 回/戦。**
**(3) プラスとマイナスを同時に差し替えた転生では、片方だけを戻した対照が加法にならない**（R289）
——`速攻` は 暴発の寄与 −7.9 ＋ 泥散りの寄与 −11.3 ＝ −19.2 なのに実際は **−49.0**。
「泥散りのみ」の版では**憤怒が残っていて損を埋めている**からで、
**代金は「新しいプラスの上で」測らないと安く出る。**
**暴発そのものは 8 行中 4 行で正**（−13.3 〜 +11.4）で、符号は行で割れる。
**ヴィオの吐き戻しは素直に効く**（+2.3 / +0.1。腹の 34〜40% を吐き、読み手はラウ・ミオ）。
**拒否権3 は 2 行**（`速攻` 第4波 −100.0 ／ `燃焼` 第5波 −83.0。どちらも主判定19行）で、
**(G2) の分解では「ムドが壊れ、他の駒は制約」**（ムドの在席 8 行の平均変化 −15.3pt に対し、
ムドを含まない行は全員 ±0.0）。**線は1本も置いていない**ので、これは拒否ではなく記録である。
**情報セルは 130 → 128（主判定19行 42 → 41）・第五波 95% 超は 12 で不変。**
**`docs/` は 14 ファイルが動いた**（`compare` 15 行 ／ `units.md` は3枚の説明文と札の一覧）。
**`--map11-verify` の `ok=False` は第178期から続く既存の状態**で、
HEAD を `git worktree` に出して回すと**5つの量が1桁目まで完全に一致する**
（マップの3隊は ムド・ヴィオ・ガン を1枚も含まない）
——経緯は design/PHASE180_REBIRTH_B2.md ／ 指示書は design/PHASE180_REBIRTH_B2_SPEC.md
その1つ前が **61編成**（**第178期。ホタを火に焼かれなくし、ウツを「攻撃力 ＋ 手数」の両取りにした後**）で
**100 / 80.7 / 90.1 / 82.4 / 60.0**（**主判定19行では 100 / 81.6 / 90.4 / 82.4 / 62.0**）
——**歯止め 33.2% との余裕は +28.8pt。**
**動いたのは 7 行だけ**（ホタ 2 行 ／ ウツ 5 行）で、**ホタもウツも含まない行は 305 セル中 1 つも動かない。**
**`EmberRule.Fireproof`（既定 true）を偽にすると、ウツ非在席の 280 セルが第177期と 0 件差分に戻る。**
**ウツは2段階で決まった**——指示書どおり「攻撃力 → 手数」へ**移した初版**を測ってから、
**ポンの判断で「弱体化されるほど攻撃力が上がり（下げ幅の1倍）、かつ手数が増える」両取りにした**
（`PerverseTrait.AttackPerDull = 1`。**両方 3 にすると旧版の二乗になる**）。
**いちばん動いたのは第四波（軛の波）で、`逆しま改` +90.0 / `逆しま+後備え` +92.5pt**
——**旧ウツの攻 144 は上限 25 に切られて 119 を捨てていた**。
**両取りの1発（攻 54）もやはり切られるが、切られたうえで 5 回通る**（25 × 5 ＝ 125・R284）。
**拒否権3 は 0 件**——**初版では `逆しま (ネル×ウツ)` 第5波が −15.0pt で1件当たっていたが、
両取りでその同じセルが +34.0pt へ反転した**（交差帯の `弱体×被弾` 第2波も −74.5 → +14.0pt・R285）。
**下端だけは両取りでも戻らない**——下げ幅 2 は1発ぶんに届かず攻 15 → 11 なので、
`突き返し (ハネ×ウツ)` は **−0.5pt** のまま（**切り捨ては量では埋まらない**）。
**情報セルは 134 → 130（主判定19行 43 → 42）・第五波 95% 超は 11 → 12。**
その1つ前が **61編成**（**第152期。ガルドが在庫の残る手番は殴るようにした後**）で
**100 / 80.7 / 90.2 / 79.4 / 59.2**（**主判定19行では 100 / 81.4 / 90.4 / 82.4 / 59.8**）
——**歯止め 33.2% との余裕は +26.6pt。**
**`ParryRule.AdoptedSwing` ＝ `ParrySwing.WhenStocked`**（在庫 > 0 の手番は構えを解いて殴る）。
**engine に規則も窓口も1本も足していない**（`ParryTrait.CanAct` の中身を書き換えただけ）。
**動いたのはガルドを含む 35 行の 70 セルだけで、ガルド非在席 26 行 × 5 波 ＝ 130 セルは ±0.0**。
**拒否権は 0 セル**（−10.0pt 以上の低下が1つも無い）。
**上限ターン（30T）到達が出るセルは 49 → 30**（分母は `compare` 61 行 × 第2〜5波 ＝ 244 セル）で、
**決着T は 7.86 → 7.30。**
**本丸の `反撃 (ヒサ×カド)` 第三波は 上限到達 100.0% → 0.0% ／ 勝率 0.0% → 100.0% ／
決着 30.00 → 7.37T** ——第136期から 16 期あいだ続いた 30 ターンの膠着が消えた。
**情報セルは 141 → 134（主判定19行は 44 → 43）・第五波 95% 超は 10 → 11**
——**この期に失ったもの**だが、**失った 11 セルは1つ残らず「天井」**（96.0〜99.5% → 100.0%）で、
**床で失ったセルは 0 件**、得た 4 セルは全部床から離れたものである。
**第二波のカド軸4行の 0.0% は直していない**（Q0-3 で**第27期の粛 × カド**と確定した。設計として許容する）。
その1つ前が **61編成**（**第151期。バサの一撃を突風にした後**）で
**100 / 79.3 / 87.5 / 76.6 / 52.7**（**主判定19行では 100 / 79.6 / 90.0 / 82.3 / 53.4**）
——**歯止め 33.2% との余裕は +20.2pt。**
**動いたのは 3 行 / 8 セルだけで、3つともバサを含む**（`隊列崩し` / `移動改` / `突き返し`）
——**バサを含まない 58 行 / 290 セルは 0 件差分**、交差帯で動いたのもバサを含む 3 行だけ。
**拒否権は 0 セル**（−10.0pt 以上の低下が1つも無い）で、**主判定19行の第五波は 53.4 → 53.4 で不動。**
**情報セルは全61行 141 で不変・主判定19行は 45 → 44**（`隊列崩し` の第4波が 99.5 → 100.0 で天井へ）。
第五波 95% 超の行は 10 で不変。
**いちばん動いたのは `突き返し (ハネ×ウツ)` で4波とも +10pt**（71.0 → 81.0 ／ 70.5 → 80.0 ／
50.5 → 60.0 ／ 33.5 → 44.5）——**4波すべてが情報セルの行なので、余地が広いぶん素直に取り分が出た。**
その1つ前が **61編成**（**第148期。席を 6 行差し替えた後**）で
**100 / 79.0 / 87.3 / 76.4 / 52.5**（**主判定19行では 100 / 79.3 / 90.0 / 82.3 / 53.4**）
——**歯止め 33.2% との余裕は +20.2pt。**
**第148期は機構を1つも採用していない**（バサの手番版＝`ShuffleStagger.ConfuseOnAction` は
**測って採用せず、既定オフのノブとして残置**）ので、動いたのは**段0 の席だけ**。
**差し替えたのは 6 行**（`毒` / `毒+耐久` / `毒→被弾強化` / `燃焼` / `追撃×据え` / `火選り代金型`）で、
**残り 55 行 × 5波と交差帯 12 行は ±0.0**。
**情報セルは 138 → 141（主判定19行では 44 → 45）**——**第147期に失った2つを取り戻して1つ増えた。**
第五波 95% 超の行は 10 で不変。
**`docs/reseat.md` の全61行を機械で読み直し、線（狙 ○ ／ 情報セルが現行以上 ／ 帯A +5.0pt 以上）を
通った 12 行を `confirm` に載せたら帯B でも 12 行すべてが +5.0pt を超えた**が、
**そのうち 6 行は編成の狙いと食い違うので採らなかった**（次の項）。
その1つ前が **61編成**（**第147期。バサの転倒を混乱に置き換えた後**）で
**100 / 77.7 / 85.4 / 74.4 / 50.4**（**主判定19行では 100 / 79.5 / 87.0 / 81.7 / 49.2**）
——**歯止め 33.2% との余裕は +16.0pt。**
**動いたのは 3 行だけ**（`隊列崩し` / `移動改` / `突き返し`。**3つともバサを含む**）で、
**バサを含まない 58 行 ＋ 交差帯 9 行 は 0 件差分**、**拒否権は 0 セル**（下がるセルが1つも無い）。
**情報セルは 140 → 138（主判定19行では 45 → 44）**——**この期に失ったもの。**
第五波 95% 超の行は 10 で不変。
その1つ前が **61編成**（**第144期。段0 の席差し替え ＋ バサの転生の後**）で
**100 / 77.3 / 85.1 / 74.1 / 49.9**（**主判定19行では 100 / 79.1 / 87.0 / 81.6 / 49.1**）
——**歯止め 33.2% との余裕は +15.9pt。**
**動いたのは 4 行だけ**——段0 の `置き去り×分散回復`（席のみ）と、
バサを含む3行（`隊列崩し` / `移動改` / `突き返し`）。
**バサを含まない 67 行 / 335 セル（`compare` 58 行 ＋ 交差帯 9 行）は 0 件差分**で、
**拒否権は 0 行**（下がるセルが1つも無い）。
**情報セルの合計は 140 のまま**（`隊列崩し` が 4 → 3・`突き返し` が 3 → 4 で相殺）だが、
**主判定19行では 46 → 45**（`隊列崩し` は `Baseline.PrimaryRows` のメンバー）。
その1つ前が **61編成**（**第143期。ササを転生させた後**）で
**100 / 76.5 / 84.3 / 71.9 / 49.6**（**主判定19行では 100 / 78.4 / 87.0 / 76.5 / 48.7**）
——**歯止め 33.2% との余裕は +15.5pt。**
**動いたのは `置き去り×分散回復` の1行だけ**（100 / 98.0 / 100.0 / 7.5 / 1.0 →
100 / 76.0 / 88.0 / 0.0 / 6.0）で、**ササを含まない 60 行 × 5 波と交差帯 12 行は ±0.0。**
**情報セルの合計も 139 / 45 で第139期から完全に不変。**
**ただしこの1行は主判定19行のメンバーなので、第2波 −22.0pt が拒否権3 に触れる**
——**(G2) の分解はササについては成立しない**（`compare` にササを含む行が 1 行しか無い）。
**`docs/reseat.md` は狙 ○・情報セル 4 で現行より +22.1pt の席を出している**が、
指示書 §1-3 が `Presets` を「触らないもの」に挙げていたのでこの期では動かしていない。**次期の宿題。**
その1つ前が **61編成**（**第139期。`溜め (ガン×ドルガ×カド)` → `礫 (ガレ×ヒビ×ウロ)` の差し替えの後**）で
**100 / 76.8 / 84.5 / 72.0 / 49.5**（**主判定19行では 100 / 79.5 / 87.6 / 76.9 / 48.5**）
——**歯止め 33.2% との余裕は +15.3pt。**
**動いたのは差し替えた1行だけで、他の 60 行は 300 セル 1 つも動かない**（交差帯 12 行も差分 0）。
**主判定19行は1ビットも動いていない**——`礫` も `溜め` も `Baseline.PrimaryRows` に入っていないので、
**全61行の第五波だけが 50.6 → 49.5 に下がった**（新しい行の第五波 28.5% を 61 で割ったぶん）。
**情報セルの合計も 139 / 45 で完全に不変**——落とした `溜め` も新しい `礫` も情報セル 1 だからである。
**`礫 (ガレ×ヒビ×ウロ)` は 100 / 100 / 100 / 100 / 28.5**（第2〜5波 **82.1%** ＝
第138期の台A・M=3 の 82.1% と小数第1位まで一致）——**第2〜4波が天井なので情報セルは 1。
帯（40〜95%）に入っているのは平均だけで、波ごとには入っていない。組み直すなら次期。**
**ロスターは `UnitCatalog.All` から エグ を外して ガレ を入れた（52 枚のまま）。**
**`Presets` は差し替えた1行以外1つも触っていない**ので、エグは `compare` 5 行・交差帯 1 行に残る。
**この期の器具の直しは3件**——(a) `Prog.Body` ＋ `Entry.Main`（下）、
(b) `grade2 stock` が `All` に居ない駒で落ちるのを直した、
(c) `wound2 run` の地の文が巻き込み則を前提にしたまま嘘になっていたのを実装から引くようにした。
**`docs/watch.md` は `watch phase0` の節が丸ごと欠けていた**（+146 行 / −0 行で復旧）。
詳細は design/PHASE139_SWAP.md。
その1つ前が **61編成**（**第136期の追加。`ParryRule.AdoptedUses` を 4 → 2 に戻した後**）で
**100 / 76.8 / 84.5 / 72.0 / 50.6**（**主判定19行では 100 / 79.5 / 87.6 / 76.9 / 48.5**）
——**歯止め 33.2% との余裕は +15.3pt。**
N=4 は効き過ぎ（ガルド死亡率 9.2%・被弾の 91% を無効化）だったのでポンの判断で 2 へ。中継は true のまま。
**情報セル 139 / 45（N=4 の 122 / 39 から戻った）・第五波 95% 超 9 行（N=4 は 16）**。
ガルドは 生存 **7.96T**・死亡率 **42.0%**・被弾の **68.7%** を受け流す。群A +9.4pt（N=4 は +20.9）。
**`反撃 (ヒサ×カド)` 第3波の膠着（100 → 0）は N=2 でも消えない**——膠着の条件は
「味方に殴り手が残っていない ∧ 敵の 1 ターンの攻撃回数 ≤ N」で、敵が 1 体なら N=1 でも成立する。
被弾強化の駒が失った燃料は小さい（ムド 68.0 → 64.5・ウツ 45.0 → 44.0・カド 62.7 → 60.0 被ダメ/戦。全5波）。
詳細は design/PHASE136_WALL.md §10。
その1つ前が **61編成**（**第136期 段3。N=4**）で
**100 / 79.8 / 88.4 / 80.7 / 56.8**（**主判定19行では 100 / 82.6 / 90.1 / 82.0 / 50.7**）
——**歯止め 33.2% との余裕は +17.5pt。**
**第136期は盤面を3段で動かした**——段1 `GuardianTrait.RedirectPercent` 50 → **100**、
段2 受け流し（`ParryRule.Default` = **Uses 4 / Any**・構え＝`CanAct(Attack)` 偽で毎ターン頭に在庫を戻す・
庇いの見返りを攻撃力から在庫 +1 へ振り替え）、段3 中継（**Relay true**）。
**動いたのはガルドを含む 35 行 / 109 セル（上 96 / 下 13）で、含まない 26 行は 3 段とも 0 セル。**
**情報セルは 165 → 122（主判定 56 → 39）・第五波 95% 超は 7 → 16**——この期に失った量。
拒否権（3）に触れた主判定行は `逆しま (ネル×ウツ)` 第5波 −31.0 の 1 行、61 行で −10pt 以上は 8 行
（最大は `反撃 (ヒサ×カド)` 第3波 **100 → 0**＝膠着）。
ガルドは 生存 3.48 → **10.97T**・死亡率 84.3% → **9.2%**・被弾の **91%** を受け流す。ゴルムは 4.94 → 5.73T。
段3 で動いたのは群B・群C の 7 行 / 14 セルで全部上（群A 28 行は 0 セル）。詳細は design/PHASE136_WALL.md。
その1つ前が **61編成**（**第135期も盤面を1ビットも動かしていない**ので数字は第130期のまま）で
**100 / 71.1 / 76.4 / 67.2 / 43.8**（**主判定19行では 100 / 73.7 / 72.7 / 71.3 / 42.3**）
——**歯止め 33.2% との余裕は +9.1pt。**
**第135期にやったのは2つ**——**段1** 害の帳簿（`docs/harm.md`・**庇う・肩代わりする8枚が何で削られ何で死ぬか**）と、
**段2** 受け流し（`ParryRule`・**ロスター初の「無効化」。測って採用しなかった。既定 `Uses = 0` で残置**）。
`compare` 305 セルは `docs/balance.md` と **0 件差分**で、`docs/` で動いたのは
`rules.md`（ノブ2本）と `units.md`（`Parry` の1行）だけ。
**段1 の答え**——**ガルドは範囲で死んでいない**。受けた総量の **63.0%** が単体で、
**致命打も 57.1% が単体**（差 −5.9pt）。**庇いの機会の半分は範囲で消えている**
（判定 2.92 対 範囲で機会なし 2.79 回/戦）。
**一文「その傷のぶん強くなる」は死文ではなかった**——実装は `RedirectGainTrait` の
`AtkBonus += dmg / 2` で **+7.98 攻撃力/戦**。死文なのは引き取り（`GatherRule`・**0.00 回/戦**）で、
**しかも 0 なのは規則のせいではない**（巻き込み則も同時に降りたので、味方に傷が載る経路が消えている）。
**段2 の答え**——8 版すべてで生存Tは上がるが**最大 +0.67T で線 +1.0T に届かない**
（同じ版が**勝率 67.6% → 82.2%** を出しているので、**弱いのではなく線に届かない**）。
**紙で引くと +1.0T に要るのは N ≈ 2.2 で、N の決め方が許す上限 2 のすぐ外**にあった。
詳細は design/PHASE135_PARRY.md。
その1つ前が **61編成**（**第134期も盤面を1ビットも動かしていない**ので数字は第130期のまま）で
**100 / 71.1 / 76.4 / 67.2 / 43.8**（**主判定19行では 100 / 73.7 / 72.7 / 71.3 / 42.3**）
——**歯止め 33.2% との余裕は +9.1pt。**
**第134期は測定だけの期で、機構も採否も 0 件**（`compare` 305 セルは `docs/balance.md` と 0 件差分）。
やったのは3つ——**段0** `docs/units.md` の再生成（**第133期が `Wildfire` を足して `dump` を回していなかった**。
`docs/` で動いたのはこの1行だけ）／**段1** 燃焼の重ね掛け（`BurnLedger`）／
**段2** 盤面ルールの対称性（`BoardRuleLedger` ＋ `OutOfTurnRoute`）。
**engine に足したのは計数だけ**（`Note*` 7本と帳簿2つ・どの規則も読まない）で、
`Traits.cs` で触ったのは **`ctx.CanActOutOfTurn(self)` に経路名を渡す 5 箇所だけ**。
**段1 の答え**——重ね掛けは**1区間あたり平均 0.57 回**（敵 0.52 / 味方 0.62・最大 5）で、
**予測 2.0 も棄却線 1.5 も下回る。層にしても積むものが無い。**
区間の **94.9% が「0回か1回」**、**77.5% が「燃えたまま死」で閉じる**（燃え尽きは 9.4%）。
**段2 の答え**——**軛・渇き・粛は3つとも実質プレイヤー専用の税**だが**非対称の理由が3つとも違う**
（数値・配置・在庫）。**軛の数字は第132期の報告値と小数第1位まで一致した**（7.68 回 / 174.33 点）。
**逆位は `Stages` に保持者 0 体**なので測る対象から外した。
詳細は design/PHASE134_STACKS.md。
その1つ前が **61編成**（**第133期も盤面を1ビットも動かしていない**ので数字は第130期のまま）で
**100 / 71.1 / 76.4 / 67.2 / 43.8**（**主判定19行では 100 / 73.7 / 72.7 / 71.3 / 42.3**）
——**歯止め 33.2% との余裕は +9.1pt。**
**第133期にやったのは1つだけ**——**火勢**（`TraitId.Wildfire`・**燃えている敵の数だけ一撃が重くなる**）を
足して**段1 で測り、段2 に進む条件で落とした**。**既定は `WildfireRule.Off`・保持者は
`UnitCatalog.All` に 0 枚**（診断のローカルだけが持つ）なので、
`compare` 305 セルは `docs/balance.md` と **0 件差分**、`docs/` で動いたのは `rules.md` の**ノブ1本**だけ。
**形は実装が決めた**——`Trait.ModifyAttack` は対象を受け取らないので「標的が燃えていれば重い」は書けず、
書けるのは「**盤面の**燃えている敵の数を読む」形だけ（窓口は `UnitState.Board`＝第46期の驕りが足した参照）。
**engine に規則も窓口も1本も足していない**（足したのは計数1行＝`NoteWildfireSwing`）。
**機構は完全に動いた**——`台2` の勝率 **+18.5 / +19.9 / +26.8pt**、与ダメ +15.1〜+41.6、
撃破 +0.32〜+0.77、**分散は 5.04〜11.80 で 0 ではない**（P6 ＝ 盤面を読む意味がある）。
**落ちたのは条件2「同時に燃えている敵が 1.0 以上」1本だけ**（実測 0.43〜0.80）
——**予測 P1（1.5〜2.5 体）から引いた線で、対照 V0 を1回回せば実装前に出せた量**だった（規約 (G11)）。
詳細は design/PHASE133_EMBERREAD.md。
その1つ前が **61編成**（**第132期も盤面を1ビットも動かしていない**ので数字は第130期のまま）で
**100 / 71.1 / 76.4 / 67.2 / 43.8**（**主判定19行では 100 / 73.7 / 72.7 / 71.3 / 42.3**）
——**歯止め 33.2% との余裕は +9.1pt。**
**第132期にやったのは3つ**——`checkup` を戻し（段0-a・`GradeStep` の分類を1行）、
`derive rules` の「〜」を落とし（段0-b・**`docs/rules.md` が 91 行動く。既定値は1つも動かない**）、
**上限（軛）の地図を測った**（段1・`yoke map`。**engine に足したのは計数専用の `YokeLedger` だけ**）。
`YokeRule` の既定（`Cap = 25, Active = True`）は動かしていない——**`Cap` は第25期の導入以来
履歴上1度も動いていない**（`git log -S` で 1 本）。
`compare` 305 セルは `docs/balance.md` と **0 件差分**、`docs/` で動いたのは `rules.md` だけ。
詳細は design/PHASE132_CAP.md。
その1つ前が **61編成**（第131期。**盤面を1ビットも動かしていない**ので数字は第130期のまま）で
**100 / 71.1 / 76.4 / 67.2 / 43.8**（**主判定19行では 100 / 73.7 / 72.7 / 71.3 / 42.3**）
——**歯止め 33.2% との余裕は +9.1pt。**
**第131期にやったのは2つだけ**——第128〜130期の則の取り込み（段0）と、
**`UnitDef.Advances`（踏み込みの札）を足したこと**（段1）。
**札は表示専用で、読んで分岐する規則は 0 件**（走査で定義34・出力1・doc参照1 のみ。
`BattleEngine.cs` / `Traits.cs` / `DemoApp` に 0 件）。
`compare` 305 セルは `docs/balance.md` と **0 件差分**で、`docs/` 13 ファイルのうち動いたのは
**`units.md` の1列（踏込）とステージ行、`rules.md` の2行だけ**
——**`rules.md` の2行は札とは無関係**で、(i) `design/PHASE131_ADVANCE_SPEC.md` が `EmberRule` の
名前を挙げたので「第130期」→「第130期〜」に変わったのと、(ii) 第130期が `docs/rules.md` を
`CLAUDE.md` より先に生成したので `CLAUDE.md / LESSONS` 列の ○ が1期ぶん古かった、の2つ。
**どちらも「第124期 段0 が外し切れなかった自己参照」と同じ族**（上の一般則2本）。
詳細は design/PHASE131_ADVANCE.md。
その1つ前が **61編成**（第130期。**段0 で第129期 段3 を巻き戻し、段1 は採用 0 件**）で
**100 / 71.1 / 76.4 / 67.2 / 43.8**（**主判定19行では 100 / 73.7 / 72.7 / 71.3 / 42.3**）
——**歯止め 33.2% との余裕は +9.1pt**（＝**第128期の値に戻った**）。
**段0 は追い打ちのハギの `MaxHp` を 82 → 62 に戻しただけ**で、
`docs/` 13 ファイルが**第129期 段3 の直前と 1 バイトも違わない**（`layout` / `reseat` を含む）。
**HP を +20 しても働かなかった**——与ダメは 0.8 → 6.9（×8.6）まで伸びたが、
**その 6.9 は 200 試行の平均**で実態は「2回に1回、1発だけ」（目視で振 0 回の戦が出る）。
**平均が上がっただけで分散が広がっていた。**
**段1（熾のホタに火の配布を足す）は測って採用しなかった**——`EmberRule` の既定は `Off` で残置で、
**盤面は1ビットも動いていない**（`docs/` で動いたのは `rules.md` のノブ1本だけ）。
**機構は完全に動いた**（ボルグの燃焼率 0.0% → 11.2%・ヒヨの強化がボルグへ 0 → 10,124・
代金も効いている）が、**拒否権3 が主判定行で立った**
——`燃焼 (ボルグ×ホタ)` 第3波 **−56.0** / 第4波 **−79.0**、`火選り (ヒヨ×ホタ)` −43.5 / −77.0。
**ホタを含まない 59 行は 295 セル中 1 セルも動かない。**
詳細は design/PHASE130_RELAY.md。
その1つ前が **61編成**（第129期。**追い打ちのハギの `MaxHp` を 62 → 82 にした後**）で
**100 / 71.4 / 76.7 / 68.3 / 44.4**（**主判定19行では 100 / 73.7 / 72.7 / 74.8 / 43.3**）
——**歯止め 33.2% との余裕は +10.1pt。**
**触ったのは `MaxHp` 1つだけ**（攻撃力・速さ・特性・攻撃型・席・`Presets` も、敵の数値も1文字も触っていない）。
**段3 では engine に規則も窓口も計数も 1 本も足していない**
（段1・段2 で足したのは計数2本と器具の札1枚で、**どれも盤面を1ビットも動かさない**
——`BattleResult.PlayerStarterFallen` ／ `UnitTally.SniperSwings` ／ `TraitId.Undying`（保持者 0 枚））。
**選んだ理由は「弱いから」ではなく、ロスターで唯一
「発火の密度」（発火 ÷ 生存T）が<u>上がる</u>駒だったこと**——`MaxHp` の掃引
（62 → 92）で 0.463 → 0.508 の **×1.10**。
**この ×1.10 は掃引の値で、延命台（代金ゼロの `TraitId.Undying`）の値ではない**
（第131期に判明）——**同じ器具で測るとハギも ×0.72 で下がる**
（ソラ ×0.95・セロ ×0.74・**ハギ ×0.72**・ガルド ×0.65・トメ ×0.55）。
**符号が割れるのは延命の量**で、少し延ばすと上がり、延ばし過ぎると下がる。
**動いたのは 5 行 / 10 セルで全部ハギを含む行**（`止め改` 第4波 **+35.0** / 第5波 **+25.0**、
`追撃×据え` 第4波 +30.5、`追撃×毒` 第3波 +17.0、`追撃×死` 第5波 +12.0 ほか。
下がったのは 2 セル・最大 −6.0pt）で、**ハギを含まない 56 行は 305 セル中 1 セルも動かない。**
拒否権は 0 行・**情報セルは 全61行 165 / 主判定19行 56 で完全に不変**・
交差帯 `crossing.md` の Q1 も 9/12 のまま。
**「置物」だった駒が働くようになった**——`止め改` 第4波の同じ席で与ダメ **0.8 → 6.9（×8.6）**、
同席のトメも 3.20 → 3.69T 生きる。`chain.md` の全滅勝ちは `止め改` 22% → 18%・
`追撃×死` 15% → 8%（ただし `追撃×据え` は 24% → 34% と悪化）。詳細は design/PHASE129_SURVIVE.md。
その1つ前が **61編成**（第128期。**段をバンからドルガへ載せ替えた後**）で
**100 / 71.1 / 76.4 / 67.2 / 43.8**（**主判定19行では 100 / 73.7 / 72.7 / 71.3 / 42.3**）
——**歯止め 33.2% との余裕は +9.1pt。**
**動かしたのは札の載せ先だけ**——`UnitCatalog.Ban` を第116期の姿（`Overload`）に戻し、
`UnitCatalog.Dolga` に `GradeStep` を足した（`Sluggish` は残す）。
**能力値・席・5枚組は1つも動かしていない。** engine に足したのは**計数1本**
（`UnitTally.ReaderAlls` と、門の条件を格上げの札まで広げた1行。誰も読んで分岐しない）。
**上の段の閾値だけ動かした**——`GradeTrait.StepFactor` **4 → 2**（＝20 → 10）。
**20 のままでは全体率が 2.8%（供給のある16行でも 4.4%）の死に札**で、
指示書の「発火率が 10% を切ったら下げてよい」に当たった唯一の変更（10 では 13.6% / 21.2%）。
**動いたのは 10 行 / 21 セルで全部プラス**（下がったセルは 0）——`責め苦` 第4波 **+64.5**、
`仇討ち` 第4波 **+75.5**、`縛め収入型` 第5波 +17.5、`溜め改` 第2波 +13.5 ほか。
**ドルガを含まない 37 行は1セルも動かない。** 拒否権は 0 行・第五波 95% 超も 7 → 7。
**情報セルは 164 → 165**（**上がった行の多くが天井ではなく床から離れた**ので増えた）が、
**主判定は 57 → 56**、**交差帯は `強化×手番` が第4波 0.5 → 97.0 で 3/5 → 2/5 に落ち、
`crossing.md` の Q1 が 10/12 → 9/12 で ×**——**これがこの期に失ったもの。**
**最大同時撃破は動く**（`縛め収入型` 2.01 → **2.36** / 完全勝利率 1.9% → **7.0%**、
`責め苦` 1.81 → **2.21** / 0.3% → **9.6%**）。詳細は design/PHASE128_GRADE2.md。
その1つ前が **61編成**（第127期。**据えのバンの積み過ぎを段違い版に差し替えた後**）で
**100 / 70.6 / 75.9 / 64.6 / 42.9**（**主判定19行では 100 / 72.9 / 72.4 / 70.9 / 41.4**）
——**歯止め 33.2% との余裕は +8.2pt。**
**動かしたのは `UnitCatalog.Ban.Traits` の1語だけ**（`Overload` → `GradeStep`）で、
読む値（`AtkBonus`）も低い側の閾値（`ReaderRule` = 5）も第116期から1ビットも変えていない
——**足したのは上の段**（閾値の `GradeTrait.StepFactor` = 4 倍 ＝ 20 で**全体攻撃**）だけ。
**engine には規則も窓口も1行も足していない。**
**動いたのは 4 セルで最大 ±0.5pt**（`溜め改` 第2波 +0.5 / 第5波 +0.5 ／ `縛め収入型` 第3波 −0.5 / 第4波 +0.5）。
**バンを含む他の2行は1セルも動かない**——第116期が実測した格子は **5 と 20 の2点にしか標本が無い**ので、
**上の段が立つのは縛めが乗った行だけ**である。
**情報セルの合計は 164 → 164・主判定 57 / 3.00 も不変。** 拒否権は 0 行（最大の低下は −0.5pt）。
**勝率はほぼ動かないのに「一度に落とす数」は動く**——`縛め収入型` の最大同時撃破 1.98 → **2.01**、
全滅勝ち 8.6% → **6.6%**、決着 5.9 → 5.8T（`docs/chain.md` / `docs/quality.md`）。
**この期の採否は数値では決まらない**（目的が爽快感なので主判定はポンの目視）。詳細は design/PHASE127_GRADE.md。
その1つ前が **61編成**（第122期。**巻き込み則と、対の読み手2枚を降ろした後**）で
**100 / 70.6 / 75.9 / 64.6 / 42.9**（**主判定19行では 100 / 72.8 / 72.5 / 70.8 / 41.4**）
——**歯止め 33.2% との余裕は +8.2pt。**
**既定を3本動かした**——`SpillWoundRule.Enabled` `true` → **`false`**（第88期の採用）／
`MendRule.Side` `Wound` → **`Plain`**（第92期）／`GatherRule.Enabled` `true` → **`false`**（第90期 (P1)）。
**3つとも残置**（ノブを戻せば全部そのまま動く）。**新機構ゼロ・`BattleCore` で触ったのは 6 行だけ。**
**動いたのは 9 行 / 18 セル**——最大は `追撃×毒 (ハギ×グザ)` の第2波 **+58.5pt**（29.0 → 87.5 ＝
**規約 (G1) が第90期の事故として名指ししている落差がそっくり戻る**）で、
下がったのは 6 行・最大 **−4.0pt（1波）**、拒否権（−10.0pt）は 0 行。
**読み手2枚を降ろしたぶん（A3 − A1）は 73 行すべて厳密に 0.00pt**
——**供給を止めた時点で、この2枚には読む在庫が1つも来ていない。**
**席は測り直したが動かさなかった**（(iii) に該当した `追撃×毒` の 1 行だけ。
情報セル 2 以上が 16 通り・狙 ○ が 6 通りで、どれも情報セルを 2 より増やせなかった）。
**61 行の情報セルの合計は 164 → 164 で不変。** 詳細は design/PHASE122_ADOPT_SPILL.md。
その1つ前が **61編成**（第116期。**積み過ぎを据えのバンに載せた後**）で
**100 / 69.6 / 75.8 / 64.3 / 43.0**（**主判定19行では 100 / 72.9 / 72.4 / 70.8 / 41.5**）
——**歯止め 33.2% との余裕は +8.3pt。**
**動いたのは 2 行 / 6 セルだけ**——`縛め収入型 (クグ×バン×ガン)` が第2〜5波で
**+7.5 / +7.0 / +43.0 / +4.5**（平均 +15.5pt）、`溜め改 (クグ×バン×ガン)` が第五波 +0.5。
**バンを含まない 68 行 / 340 セル（`compare` 57 行 ＋ 交差帯 11 行）は 1 セルも動かない。**
**主判定19行が第107期以来 6 期ぶりに動いた**——`Presets` のバンの 4 行が**全部
`Baseline.PrimaryRows` に入っていた**（Phase 0 で先に数えた 4/19 ＝ 21.1%・規約 (G4)）。
**席は測り直したが動かさなかった**（`縛め収入型` が (iii) に該当。線 11 通り・狙 ○ が 7 通りで、
どれも情報セルを 4 より増やせなかった）。**61 行の情報セルの合計は 164 → 164 で不変**
（分布も 0/4/22/24/11 のまま）。詳細は design/PHASE116_LOAD.md。
その1つ前が **61編成**（第114期。**灯の濾しを W2 に採り、`灯×薙ぎ` の席を差し替えた後**）で
**100 / 69.5 / 75.7 / 63.6 / 42.9**（**主判定19行では 100 / 72.5 / 72.1 / 68.6 / 41.3**）
——**歯止め 33.2% との余裕は +8.1pt。**
**`TaillightRule.Filter` の既定を `SupportOnly`（W0）→ `ActingNow`（W2）にした**
——第113期に実装して残置した動的な濾し（そのターン `CanAct` が偽の駒を灯の対象から飛ばす）で、
**engine には規則も窓口も1つも足していない。W0 / W1 はノブで残置。**
**動いたのは `灯×薙ぎ (トモ×ドルガ)` の 3 セルだけ**（第3波 −5.0 / 第4波 +22.5 / 第5波 +0.5。
`compare` 305 セルのうち 302 セルが 0 件）で、**5枚組は1枚も動かしていない**（詳細は design/PHASE114_ADOPT.md）。
**W2 はこの行の情報セルを 4 → 3 に減らす**ので、**採用と同じ期に席を測り直して 4 に戻した**
（後1 トモ / 後3 ボルグ → **後1 ボルグ / 後3 トモ**。代金は勝率 −3.6pt ＝ W2 の効き +8.1pt の 44%）
——**情報を減らす変更は席の再判定と対にする**（第107期）。
**61 行の情報セルの合計は 164 → 164 で不変**（分布も 0/4/22/24/11 のまま）。
**主判定19行の値は第107期から1ビットも動いていない**（`灯×薙ぎ` は `Baseline.PrimaryRows` に無い。
**5期続けて主判定は不動**）——**指示書の予測「余裕が +8.1pt から増える」は外れ**で、
**歯止めの分母は主判定19行なので、この行が何 pt 上がっても原理的に動かない。**
その1つ前が **61編成**（第113期。**席を 2 行差し替えた後**）で
**100 / 69.5 / 75.8 / 63.2 / 42.9**（**主判定19行では 100 / 72.5 / 72.1 / 68.6 / 41.3**）
——**歯止め 33.2% との余裕は +8.1pt。**
**動いたのは `惨禍×被弾強化` と `澱み喰い (グザ×ヴィオ)` の席だけで、機構・数値・5枚組は1つも変えていない**
（(G14) の波及＝**情報セルが 1 以下の行の席を測り直す**期。詳細は design/PHASE113_LIT.md）。
**61 行の情報セルの合計は 161 → 164**（平均 2.64 → 2.69。情報セル 1 の行は 6 → 4）。
**主判定19行の値は第107期から1ビットも動いていない**——差し替えた 2 行はどちらも
`Baseline.PrimaryRows` に入っていない（**4期続けて主判定は不動**）。
**情報セル 1 のまま残った 4 行のうち 3 行は席では直せない**
——`反撃 (ヒサ×カド)` / `反撃改 (ドハ×カド)` は 120 通りの候補すべてで第1〜4波が一定、
`逆しま改 (クビ×ウツ)` は第1〜3波が一定で第5波が全席 100.0%。**直すなら5枚組の側。**
その1つ前が **61編成**（第111期。`死軸×ホタ` → `灯×薙ぎ (トモ×ドルガ)` の差し替えの後）で
**100 / 69.6 / 75.9 / 63.3 / 42.9**（**主判定19行では 100 / 72.5 / 72.1 / 68.6 / 41.3**）
——**歯止め 33.2% との余裕は +8.1pt。**
**主判定19行の値は第107期から1ビットも動いていない**——`Baseline.PrimaryRows` に
`死軸×ホタ` は入っていないので、**この期の差し替えも主判定の分母に1行も触れない**
（第107期・第108期と同じ形。**3期続けて主判定は不動**）。
全61行が第4波 −0.4 / 第5波 −0.6 動いたのは、差し替えた1行の低下を 61 で割ったぶん。
**61 行の情報セルの合計は 158 → 161**（平均 2.59 → 2.64）で、
**第2〜4波がすべて 100% の行が 2 → 1 に減った**——落とした行がその片方だった。
その1つ前が **61編成**（第108期。ハリ → トモの入れ替えと `刻み×澱み` への差し替えの後）で
**100 / 69.6 / 75.9 / 63.7 / 43.5**（**主判定19行では 100 / 72.5 / 72.1 / 68.6 / 41.3**）。
**`Baseline.PrimaryRows` に `刻み×縫い` は入っていない**ので、あの差し替えも主判定に触れていない
（**指示書の予測「歯止めが動く」は外れ**）。
その1つ前が **61編成**（第107期。席を3行差し替えた後）で
**100 / 69.6 / 75.9 / 64.6 / 44.5**（**主判定19行では 100 / 72.5 / 72.1 / 68.6 / 41.3**）。
**動いたのは席だけで、盤面のノブは1つも触っていない**（第107期は (S2)(S3) を両方とも採らなかった）。
その1つ前が **61編成**（第106期。ノノの代金半額とササの弾きを採用した後）で
**100 / 69.1 / 75.6 / 64.7 / 42.9**（**主判定19行では 100 / 70.9 / 71.6 / 69.3 / 41.1**）。
**第104期の再行動と合わせて、第四波が +2.8・第五波が +3.4 上がった**（第95期の値との差）。
その1つ前が **61編成**（第95期。呪い則を採用した後）で
**100 / 69.9 / 74.8 / 61.9 / 39.5**（**主判定19行では 100 / 73.6 / 71.1 / 65.5 / 38.0**）
——**歯止め 33.2% との余裕は +4.8pt。**
**第95期に動いたのは第四波（61.8 → 61.9）と第五波（39.6 → 39.5）だけ。**
呪い則が動かした4行のうち主判定19行に入るのは `反撃改2 (ガン×カド)` の第五波 1 行だけで、
**その −1.0pt を 19 で割ると 0.05pt なので主判定の平均は 38.0% のまま。**
その1つ前が **61編成**（第92期。繕いの傷読みを採用した後）で
**100 / 69.9 / 74.8 / 61.8 / 39.6**（主判定19行では同上）。
**第85・88・90・91期はここを測り直していなかった**ので、下の第74期の値からの差には
巻き込み則・縫いの両側読み・滲み則の採用ぶんが全部入っている（第92期に測り直した）。
その1つ前の記録が **61編成**（第74期。断ちの待ち方を V1 にした後）で
100 / 67.9 / 74.3 / 58.8 / **37.9**（**主判定19行では 100 / 70.4 / 71.1 / 64.7 / 38.2**）
——**動いたのは `刻み×断ち (ノミ×ナタ)` の 3 セルだけ**で、
**主判定の第五波は 38.2% のまま 1 ビットも動かない**（19行にナタを含む行が 0 行）。
**歯止め 33.2% との余裕は +5.0pt で変わらず。**
その1つ前が **61編成**（第60期。火選りを手番へ降ろした後）で
100 / 67.9 / 74.2 / 58.0 / **37.6**——**波間相関の6ペアは第59期の61行と 0.02 以内**で、
固有の勝者・敗者の分類も1件も動いていない（動いたのは火選り4行のセルだけ）。
**第60期からは第五波の判定を全行平均でやらない**（→ 下の「歯止め」）。
その1つ前が **61編成**（第59期。破裂の着火を採用し試験行2本を足した後）で
100 / 67.9 / 74.4 / 58.8 / **37.4**——**59行では 100 / 66.8 / 73.6 / 57.5 / 35.9**
（採用前の同じ59行は 100 / 66.9 / 73.6 / 57.0 / 35.9）で、波間相関の6ペアは
59行と61行で**すべて 0.04 以内**。**新2行は第五波の平均を +1.5pt 押し上げた**
——**第41期以降で行を足して第五波が上がったのは初めて。**
**ただし第59期は盤面ルールの採用期なので、既存7行のセルが動いている**
（固有の勝者は第2波 15 → 13、固有の敗者は第4波で1件入れ替え。情報セルの合計は 158 → 158 で不変）。
その1つ前が **59編成**（第58期。焚き付け3行を足した後）で 100 / 66.9 / 73.6 / 57.0 / **35.9**
——**56行では 100 / 68.4 / 73.6 / 57.0 / 37.0**（＝第53期の値と完全一致）で、波間相関の6ペアは
56行と59行で**すべて 0.04 以内**。固有の勝者・敗者も**既存行の分類は1件も動かない**
（第二波の固有の敗者に `火選り無風型 (ヒヨ×カド)`＝当時の `焚き付け無風型` が加わって 7 → 8 だけ）。
その1つ前が **56編成**（第53期。止め2行を足した後）で 100 / 68.4 / 73.6 / 57.0 / **37.0**
——**54行では 100 / 67.5 / 74.4 / 57.5 / 38.3** で、波間相関の6ペアは 54行と56行で**すべて 0.02 以内**。
固有の勝者・敗者も**既存行の分類は1件も動かない**（第五波の固有の敗者に `止め (トメ×ソラ)` が加わって 8 → 9 だけ）。
その1つ前が **54編成**（第52期。駆り立て2行を足した後）で 100 / 67.5 / 74.4 / 57.5 / **38.3**
——**52行では 100 / 67.5 / 74.3 / 58.0 / 38.4** で、波間相関の6ペアは 52行と54行で**すべて 0.04 以内**。
その1つ前が **50編成**（第47期。鱗2行を足した後）で 100 / 68.2 / 73.7 / 56.7 / **38.6**
——**48行では 100 / 66.9 / 72.8 / 55.7 / 37.8** で、波間相関の6ペアは 48行と50行で**すべて 0.03 以内**。
その1つ前が README「弱体化に戦闘中の供給を作った —— 突き返しのハネ」の `spread` の表
（第41期・**45編成**。同じ波を 44 行と 45 行の両方で測り直してある）。
その1つ前が「肩代わりに出口を付けた —— 腹・還し（採用）と、まどろみ（棄却）」（第36期・42編成）、
その前が「波に『ターン外の行動禁止』を置いたら、読み手2体が割れた」（第27期・粛の後・38編成）、
軛の節はその1つ前、渇きの節はさらに前、「波の分離度を測る物差しを作った」の表は**いちばん前の値**。
**編成の行数が世代で違う**（38 → 42 → 45 → 48 → 50 → 52 → 54 → 56 → 59 → **61**）ので、波を作り直すときは
**同じ行数で前後を測り直して**採否を決める。**計測器と測定対象を同時に動かさない。**
第41期は行を1本足しただけで**第五波の平均が 40.5 → 39.6 と歯止め 40.0 を割った**が、
**同じ第五波を 44 行で測れば 40.5 のまま**——下がったのは新行が第五波 0.0% だからで、
波は1つも動いていない。**行を足したときの平均の低下を波の難度と読み違えないこと。**

**難度の歯止めを先に決めること。** 「中間帯が増える」だけを見ると第四波の Cap は 20 が
最良に見えるが、それは 12 編成を 0% に締め出した結果の中間帯で、第五波より難しい波になる。
第25期の後の並びは 100 / 85.8 / 72.5 / 61.8 / 59.8 と**単調に落ちていた**が、
**第27期の粛でこれが崩れた**——現状（第60期・61編成）は 100 / 67.9 / 74.2 / 58.0 / 37.6 で、
**2番目の波が3番目より難しい**。

**第五波の歯止めは第60期に分母を主判定の固定行集合へ移して確定した**（第59期 9-4 の移行案への回答）。
**旧「全行平均 ≧ 40.0%」は行が増えるたびに勝手に動く量だった**——波そのものは第40期の
40.5（44編成）から1つも動いていないのに、全行平均は
第41期 39.6/45行 → 第47期 37.8/48行 → 38.6/50行 → 第53期 37.0/56行 → 第58期 35.9/59行
→ 第59期 37.4/61行 → 第60期 37.6/61行 と組成だけで上下していた。

    第五波: 主判定 38.2% / 全61行 37.6%     ← 記録の形（規約。両方を必ず併記する）
    歯止め: 主判定 33.2%                     ← 確定時（第60期）の主判定の値 − 5.0pt

**主判定は `Baseline.PrimaryRows`（BattleSim/Program.cs）に 19 行がコードとして固定してある。**
第31期の16行 + `突き出し` から、第60期に `裂き (キリ×エグ)` → `裂き×責め苦` へ差し替え、
`止め改 (トメ×薙ぎ)`（標の**敵側**の読み手）と `引き受け (ウケ×ドハ)`（`ctx.Dull` を通る行）を足した。
**`死軸×ホタ (ゾト×熾)` は保留**（第59期に作られたばかりで席も「測れる席」を消極的に選んだ状態）。
表は `spread` の §4 が毎回出す（行名が引けなければ警告が出る）。

**40.0 を据え置かなかった。** あれは 42行時代の全行平均から来た数字で、第59期の提案20行が
ちょうど 40.0 で**線上に乗った**のは偶然。**歯止めは「明らかに成立しなくなる線」であって
調整目標ではないので、線上に置くのが一番まずい。**
旧集合の値の併記（切り替わった場所が後から読めるように）: **主判定17行 41.9 / 全61行 37.4**（第59期）。
**主判定17行・19行の値は第60期の移設で1ビットも動いていない**（19行のどれもヒヨを含まないため）
——固定行集合が分母として意図どおり働いていることの実証。

**情報セルの定義が2つある。** `spread` §1 の中間帯は **`5 < x < 95` を全5波**、
§4（主判定）の情報セルは **`0 < x < 100` を第2〜5波**（第59期 9-1 に揃えた）。**別の量なので混ぜない。**
粛には軛の Cap に当たる連続量のノブが無いので**係数では緩められない**。
波を触るときは、単調性をどこまで保つかを先に決めること。
