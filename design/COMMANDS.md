# コマンド一覧（`CLAUDE.md` の「コマンド」から移した本文・第259期）

description: 第259期に `CLAUDE.md` の「コマンド」節を**逐語で**移したもの。`BattleSim` の全診断モードと `DemoApp` の頭なしの門の一覧。**`sweep` はこの表を読んで走らせる本を組む**（`BattleSim/Sweep.cs` の `Extract`・行頭 `    dotnet run --project BattleSim -c Release ` の行だけを見る）ので、**行の書式を変えない**。**本文は1文字も書き換えていない。**

`CLAUDE.md` には毎回使う十数本だけが残っている。**新しいモードはこのファイルの該当する位置に足す**（`sweep list` に載る）。

---

## コマンド

テストプロジェクトは無い。検証はすべて BattleSim の実行結果で行う。

    dotnet build                                            # 全体ビルド（WPF を含むので Windows のみ）
    dotnet run --project PrototypeApp                       # 編成UI（Windows / WPF）
    dotnet run --project BattleSim -c Release <n>           # ステージ n (0-4) を総当たり
    dotnet run --project BattleSim -c Release <n> <unitId>  # 指定ユニットを含む編成に絞る（例: rica）
    dotnet run --project BattleSim -c Release 0 compare > docs/balance.md  # 代表編成 × 全ステージの勝率比較
    dotnet run --project BattleSim -c Release 0 compare quality > docs/quality.md  # 勝ち方の質（残存/圧勝率/**完全勝利**/全滅勝ち・第2〜5波）
    dotnet run --project BattleSim -c Release 0 dump > docs/units.md      # ユニット・特性・ステージ一覧
    dotnet run --project BattleSim -c Release 0 tags > docs/tags.md       # **第450期**: 駒のタグ（軸・役割・表示だけ）の確定版。表は `UnitTags`（`BattleCore/UnitCatalog.cs`）。戦闘0回
    dotnet run --project BattleSim -c Release 0 fire452                   # **第452期 段0**: 「試遊・火の部隊 × ホタ」（`Presets.MapBoards`）× 火の魔術師の部隊 ／ 盾の列（対照）を seed 0..199（勝率・ホタの燃焼）。報告のみ・約 5 秒
    dotnet run --project BattleSim -c Release 0 relics > docs/relics.md   # **第453期**: レリックの 12 枚と両端（引き金 → 効果・`RelicBridges`）。戦闘0回
    dotnet run --project BattleSim -c Release 0 layout      # 代表編成の全配置総当たり（並列・決定的。**第140期に波別最良の測り直しも並列にした**）
    dotnet run --project BattleSim -c Release 0 reseat [絞り込み] [skip] [take]  # 配置候補を seed 200 で測り直す
    dotnet run --project BattleSim -c Release 0 confirm     # 差し替え候補を別 seed で追試する
    dotnet run --project BattleSim -c Release 0 chain > docs/chain.md    # 勝率だけでは見えない「連鎖の深さ」（最大同時撃破数・決着ターン数）
    dotnet run --project BattleSim -c Release 0 ablate [絞り込み] > docs/ablation.md  # 編成から1体ずつ抜いた勝率変化（入れ得の検出）
    dotnet run --project BattleSim -c Release 0 pulse [絞り込み] > docs/pulse.md      # 駒ごとの活動量（振/干渉）と与被ダメージの内訳
    dotnet run --project BattleSim -c Release 0 engage [絞り込み] > docs/engage.md    # 会戦（地点主表: 突破率・期待突破数×投入部隊数1-3・非線形・入場戦力・第1削り）
    dotnet run --project BattleSim -c Release 0 seats [絞り込み]    # 会戦の隊列持ち越し診断（診断用。docs/ に置かない）
    dotnet run --project BattleSim -c Release 0 seats2 list         # 隣接／列を読む駒の一覧と行数（戦闘0回。第45期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 seats2 degree       # 次数分布と、現行48行 × その鏡像の差（角の対称性）
    dotnet run --project BattleSim -c Release 0 seats2 [skip] [take]  # 駒ごとに「編成が変わると席が変わるか」を測る（全48行で約7分）
    dotnet run --project BattleSim -c Release <n> demo      # 固定編成1戦の詳細ログを表示
    dotnet run --project BattleSim -c Release <n> demo "編成名" [seed]  # compare の編成で1戦の詳細ログ
    dotnet run --project BattleSim -c Release <n> replay "編成名" <seed>  # 1戦を再生用JSON（台本）で吐く

第4〜18期に足した診断モード。**どれも docs/ には置かない**（標準出力で読むだけ）。
所要は全編成でおおむね 10〜30秒、`bridge` だけ 30秒前後。

    dotnet run --project BattleSim -c Release 0 handoff [絞り込み]  # 会戦の部隊引き継ぎ（第4期 Phase K）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 cost [絞り込み]     # 波の「代金」= 100% − 勝った試行の残HP%（第5期 Phase M）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 gradient [絞り込み] # 勾配のある部隊列の候補を測る（第5期 Phase N）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 aim [絞り込み]      # 安い波の再設計・素体候補（第6期 Phase P）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 flip [絞り込み]     # 代金の「向き」を作れるか（第7期 Phase R）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 bridge [絞り込み]   # 向きは序列を動かすか（第7期 Phase S〜第10期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 bill [絞り込み]     # 代金を 敵由来/自傷/回復/残差 に割る（第9期 Phase X）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 charge [絞り込み]   # 大技の発火率とチャージ化の前後（第10期 Phase AC）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 timing [絞り込み]   # 味方の行動パターンの変種（第11期 Phase BC）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 power [絞り込み]    # 「地力」の分解（第12期 CA/CB・第13期 DA・第14期 EA/EB）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 bench [絞り込み]    # 台をまたぐ入れ替わりは構造的か（第13期 Phase DB）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 wave [絞り込み]     # 編成 × 波の交互作用（単発戦。第15期 FA/FB）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 dissect [絞り込み]  # 交互作用の個別事例の解剖 + 敵側の特徴量（第16期 GA/GB）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 output [絞り込み]   # 参照台と出力特徴量 (A)(B)(C)（第17期 HA/HB）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 convert [絞り込み]  # 個体HP だけを振った台の系列と変換率（第18期 IA）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 ptrace [絞り込み]   # 毒の立ち上がり診断
    dotnet run --project BattleSim -c Release 0 life [絞り込み] [駒Id]  # 駒の寿命と稼働率（第19期。既定は kado）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 route             # 自傷の燃料は変換器まで届くか（第19期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 swap              # 同じ席で駒を入れ替えて比べる（第21期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 spread [除外語]   # 波の分離度（飽和・波間相関・固有の勝者敗者）（第22期。除外語で行を外して同じ行数で前後比較・第49期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 gullet [gain|log] # 巨躯の吐き戻し（4版の対照 / 返す効率の振り / 1戦の監査）（第23期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 gullet belly      # 腹の規模の実測（閾値と還し率の導出。盤面は動かさない）（第36期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 gullet belly4     # まどろみ／還しの4版対照（V0/V2/V3/V4）（第36期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 yield [絞り込み]  # 攻撃力1点は誰の手なら出力になるか（注入テスト）（第24期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 yoke [sweep|log]  # 第四波の軛（5版の対照 / 上限の振り / 1戦の監査）（第25期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 yoke map          # **上限の地図**（第132期 段1・測定だけ）。型 × 陣営 × 出どころの帳簿・上限 on/off・回避経路・段との 2×2  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 hush [log]        # 第二波の粛（3版の対照 / 1戦の監査）（第27期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 guard [percent]   # 殉教者の体（HP 4点）／介入の密度（p 3点）の掃引（第34・35期）
    dotnet run --project BattleSim -c Release 0 sever [絞り込み]  # 断ちの発火・手番の放棄・傷の取り合い（第37期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 sever sale        # 捨てた手番は号令・据えに売れないか（陽性対照つき）（第37期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 sever reach       # 傷はどこまで積み得るか（閾値を決める前のゲート）（第38期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 suture [絞り込み] # 縫いの繕い・塞ぎ・渇きの封じ／渇きの帰属（同数値対照）（第39期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 expose [絞り込み] # 曝きの発火・読み手の起動・上限の掃引（同数値対照つき）（第40期）  → LESSONS_001_040.md
    dotnet run --project BattleSim -c Release 0 shove [絞り込み]  # 突き返しの発火・供給元・ウツの攻撃力の成長・Penalty 掃引（陽性対照つき）（第41期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 dull [絞り込み]   # 弱体の経路別・横取り・鎧と死蔵・排他・ArmorPerDull 掃引（陽性対照つき）（第42期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 relay [絞り込み]  # 転嫁の横取り・流し先・崖の検算・自弁率・効き・TransferPercent 掃引（陽性対照つき）（第43期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 relay kubi        # 変種Cだけを回す（萎縮との同居。主表と検算は重いので分けてある）
    dotnet run --project BattleSim -c Release 0 slander [絞り込み] # 誹りの発火・対象・横取り／素通り・攻ゼロ・早逝・Penalty 掃引・別 seed の追試（第44期・**採用しなかった**）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 overbear [絞り込み] # 驕りの削り・成立率／成立時刻・2倍・横取り／素通り・逆行・攻ゼロ・Drain 掃引・席の分散（第46期・**採用しなかった**）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 scale [絞り込み]  # 鱗の獲得（死/破片）・纏い率・初纏い・貫き／後列到達・二重支出・枯渇／死蔵・素体対照（第47期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 scale phase0     # 実装前の地図（キーの読み手 / 敵の範囲攻撃 / 味方の死亡数。盤面は動かさない）
    dotnet run --project BattleSim -c Release 0 scale sweep      # CostPerAttack 0/1/2 の掃引だけを回す
    dotnet run --project BattleSim -c Release 0 scale seats      # 席の分散（seats2 の写し）だけを回す
    dotnet run --project BattleSim -c Release 0 census           # 棚卸し: 員数・compare の出現数・特性の保持者一覧（戦闘0回。第48期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 scapegoat [絞り込み] # 業の引き取り・種類数・到達／成立率・転写と転写の効き・自傷／味方（第49期・**採用しなかった**）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 scapegoat phase0  # 実装前の地図（味方に載る種類の分母 / 寿命 / 候補台）。戦闘は回すが盤面は動かさない
    dotnet run --project BattleSim -c Release 0 scapegoat sweep   # Threshold 2/3/4 の掃引だけ
    dotnet run --project BattleSim -c Release 0 scapegoat stun    # 痺のある台（引き取りと発揮が資源を奪い合う）だけ
    dotnet run --project BattleSim -c Release 0 scapegoat confirm # 配置の追試（seed 200..599）だけ
    dotnet run --project BattleSim -c Release 0 scapegoat alt     # 機構の帰属を別 seed 帯（200..599）で追試
    dotnet run --project BattleSim -c Release 0 divert [絞り込み] # 逸らしの発火・外し・焦点と焦点の効き・撃破順・代金の分離（第50期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 divert phase0     # 実装前の地図（**engine の窓口一覧** / MarkPullPercent の実装 / 標の現在値）
    dotnet run --project BattleSim -c Release 0 divert probe      # 採用2行を選ぶための候補探索（ソラ版 − 素体版の波ごとの帰属）
    dotnet run --project BattleSim -c Release 0 divert sweep      # TargetCount 1/2/3 の掃引だけ
    dotnet run --project BattleSim -c Release 0 divert seats      # 席の分散だけ
    dotnet run --project BattleSim -c Release 0 divert confirm    # 配置の追試（seed 200..599）。**発火が 0 の席を採らないための列つき**
    dotnet run --project BattleSim -c Release 0 divert alt        # 機構の帰属を別 seed 帯で追試
    dotnet run --project BattleSim -c Release 0 goad [絞り込み]   # 駆り立ての発火・空振り・渡した量・効き・被弾増・早逝・ソラ／ウツ干渉（第52期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 goad sweep       # Boost 0/2/4/6 の掃引だけ
    dotnet run --project BattleSim -c Release 0 goad cross       # ソラ・ウツとの同居版だけ
    dotnet run --project BattleSim -c Release 0 goad seats       # 席の分散だけ（seats2 の写し）
    dotnet run --project BattleSim -c Release 0 goad confirm     # 配置の追試（seed 200..599）。**発火／空振りの列つき**
    dotnet run --project BattleSim -c Release 0 goad alt         # 機構の帰属を別 seed 帯で追試
    dotnet run --project BattleSim -c Release 0 finisher [絞り込み] # 止めの発火・空振り・**列越え**・消費・**止めた砲火**・遊休・撃破（第53期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 finisher sweep   # Multiplier 1/2/3/4 の掃引だけ（第四波は軛の Cap で頭打ち）
    dotnet run --project BattleSim -c Release 0 finisher cross   # ザン・カリとの同居だけ（発火が動かないことの確認）
    dotnet run --project BattleSim -c Release 0 finisher seats   # 席の分散だけ（seats2 の写し）
    dotnet run --project BattleSim -c Release 0 finisher confirm # 配置の追試（seed 200..599）。**発火／列越え／止めた砲火の列つき**
    dotnet run --project BattleSim -c Release 0 finisher alt     # 機構の帰属を別 seed 帯で追試
    dotnet run --project BattleSim -c Release 0 wave2 [波番号 1-5]  # 波の解剖: 敵を1体ずつ空席にし、盤面ルールを切って関門を数える（第51期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 pace              # 勝率以外の物差し（決着T/残存数/被ダメ/与ダメ）の分離度を波ごとに比べる（第54期・調査）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 audit             # docs/ の生成物が現行の編成数と整合しているか（戦闘0回・1秒。第55期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 roster audit > docs/roster_audit.md  # ロスターの棚卸し（第177期）。**新しい測定は0件**——`checkup ideal` と `stage catalog` を**そのまま呼んで**1枚の表に集める（130 秒）
    dotnet run --project BattleSim -c Release 0 whet [絞り込み]   # 強化の分布: 経路別・受け手・収支（Whet-Dull）・死蔵・逆しま（第56期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 burn [絞り込み]   # 燃焼の解剖: 供給・捨て率・稼働率・帰属・通貨どうしの接続（第57期・調査）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 burn phase0      # 窓口の一覧と接続の地図（戦闘0回）
    dotnet run --project BattleSim -c Release 0 burn alt         # 帰属の符号を別 seed 帯（200..599）で追試
    dotnet run --project BattleSim -c Release 0 favor [絞り込み]  # 火選り: 発火・空振り・燃体/非燃体・熾火への配分・死蔵・火の粉の符号の反転（第58期。**旧 kindle**）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 favor phase0     # 実装前の地図（**熾火の乗算監査**・在庫・試験行の選定）
    dotnet run --project BattleSim -c Release 0 favor sweep      # Gain / Loss の掃引（V0〜V4・素体の対照つき）
    dotnet run --project BattleSim -c Release 0 favor seats      # 席の分散（seats2 の写し）＋ **reseat 120通りの帯の形**
    dotnet run --project BattleSim -c Release 0 favor confirm    # 配置の追試（seed 200..599）。**発火／空振り／燃体／非燃体の列つき**
    dotnet run --project BattleSim -c Release 0 favor alt        # 機構の帰属と火の粉の符号を別 seed 帯で追試
    dotnet run --project BattleSim -c Release 0 turn [phase0|sweep|alt]  # 火選りを手番へ降ろす（第60期）。V0 移設前 / V1 移設（＝現行）/ V2・V3 素体  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 turn ratio             # 火選りの係数: 乗算の比を両 seed 帯で取る（第61期。**(6,2) は採らなかった**）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 miasma [モード]  # 瘴気を手番へ降ろす（第61期・**採用しなかった**）。V0 現行 / V1 移設 / V2 周期 / V3 素体  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 miasma phase0    # 実装前の地図（**`OnTurnStart` の発火順**・手番を止めうる経路・出力・分母）
    dotnet run --project BattleSim -c Release 0 miasma seat      # 席の入れ替えの追試（順序の判断が消えたかの直接の証拠）
    dotnet run --project BattleSim -c Release 0 miasma mio       # 損の出どころ（ミオを素体に落とす対照。**4行中3行が床に落ちて無効**）
    dotnet run --project BattleSim -c Release 0 miasma alt       # 帰属の符号を別 seed 帯（200..599）で追試
    dotnet run --project BattleSim -c Release 0 blaze [モード] [a|b] # 火種: 破裂の着火（V0/A/B/C）・計数・層・試験行（第59期）  → LESSONS_041_060.md
    dotnet run --project BattleSim -c Release 0 blaze phase0     # 実装前の地図（破裂時点の盤面・墓守の層・情報セル）
    dotnet run --project BattleSim -c Release 0 blaze main       # 既存7行の主表・計数・Q2 だけ
    dotnet run --project BattleSim -c Release 0 blaze rows       # 試験行（死軸×ホタ / 死軸×ヒヨ）だけ
    dotnet run --project BattleSim -c Release 0 blaze scan       # **120通り × 情報セル**（席は「勝つ席」ではなく「測れる席」で選ぶ）
    dotnet run --project BattleSim -c Release 0 blaze seats / confirm / alt / check
    dotnet run --project BattleSim -c Release 0 funnel [モード] # 横流し（第62〜64期・**3回測って採用しなかった。残置で確定**）。席ごとの帰属と幅  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 funnel phase0    # 地図（試験行 / **器具の両側 40〜95%** / **真の捨て場** / 強化の在庫 / ウツ同席 / 主判定）
    dotnet run --project BattleSim -c Release 0 funnel pick      # **試験行の選定規則のスキャン**（61行 × ablate + 5席の素体。結果を見る前に規則を固定するための道具）
    dotnet run --project BattleSim -c Release 0 funnel reseat    # 配置の粗探索＋追試（**第64期はこれを使わないと決めた**。理由は design/PHASE64_FUNNEL3.md §4-1）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 funnel alt       # 同じ表を再現帯（0..199）で（第64期の主帯は 1000..1399）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 spend           # 強化の使い道: 7経路を1本ずつ落として帰属・到着・使用率・受け手（第65期・調査）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 spend map       # 判断の地図（**戦闘0回**。出力経路4本 / 行き先の決まり方 / 陰性対照の分母）
    dotnet run --project BattleSim -c Release 0 spend alt       # 同じ表を再現帯（seed 200..599）で
    dotnet run --project BattleSim -c Release 0 creak          # 軋みが響く: WhetReceived >= 閾値 で単体→薙ぎ（第66・67期・**2回とも採用しなかった**）
    dotnet run --project BattleSim -c Release 0 creak phase0   # 実装前の地図（ヨミの WhetReceived の分布＝格子9点の到達%と到達T / Q6 の実効レンジ / Q3' の素体対照）
    dotnet run --project BattleSim -c Release 0 creak alt      # 同じ表を再現帯（seed 200..599）で
    dotnet run --project BattleSim -c Release 0 creak3         # 自己供給 対 外部供給: `CreakSource` を Whet/Bonus/Both で振る（第77期・**3回目も採用しなかった。この駒は閉じた**）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 creak3 phase0  # 紙の計算と分布（在席率・相方の在席・格子12点の到達%。**盤面は動かない**）
    dotnet run --project BattleSim -c Release 0 creak3 alt     # 同じ表を B 帯（ドラフト seed 200..207 / 理想 200..399）で
    dotnet run --project BattleSim -c Release 0 creak3 check   # 陰性対照（305 セル 0 件・ヨミを含まない 290 セル × 9 版 0 件）
    dotnet run --project BattleSim -c Release 0 creak3 ideal66 # 第66期の帯（seed 200..599）での再現確認だけ（判定基準は変えない）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 carry          # 棚卸し: 駒 × キー の「外から届いた量」の在庫と格子の形（第68期・調査）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 carry keys     # 表C（供給経路 × 開戦時一括／毎ターン／事象ごと の分類と、受け手の形）
    dotnet run --project BattleSim -c Release 0 carry solo     # 表D（単独成立度＝相方あり行／なし行の寄与）
    dotnet run --project BattleSim -c Release 0 carry leak     # 表E（`AcceptsSupport` の漏れ。**ガルドから Stoic だけを外した対照**）
    dotnet run --project BattleSim -c Release 0 carry check    # 陰性対照（`verbose` の有無で 305 セル 0 件）
    dotnet run --project BattleSim -c Release 0 draft          # ドラフト台: 無作為5体 × 配置2版（表A〜F）（第69期・調査）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 draft phase0   # N と M を決めるパイロット（式は測る前に固定）
    dotnet run --project BattleSim -c Release 0 draft alt      # 同じ標本を B 帯（seed 200..207）で
    dotnet run --project BattleSim -c Release 0 draft check    # 陰性対照（抽選の再現性・含まれない駒の素体化で 50,000 セル 0 件）
    dotnet run --project BattleSim -c Release 0 draft2         # ドラフト台の 2×2: 編成の作り方 × 敵の強さ（第70期・調査）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 draft2 phase0  # 紙の計算（**戦闘0回**。超幾何 / 抽選10万回 / 倍率の導出 / N の決め方）
    dotnet run --project BattleSim -c Release 0 draft2 alt     # 同じ標本を B 帯（seed 200..207）で
    dotnet run --project BattleSim -c Release 0 draft2 check   # 陰性対照（弱い波が HP 以外を1つも動かしていないこと）
    dotnet run --project BattleSim -c Release 0 draft3         # ドラフトの選択規則3つ（無作為/素朴/シナジー志向）× 2波（第71期・調査）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 draft3 phase0  # 紙の計算（**戦闘0回**。3規則の編成の中身 / 超幾何との照合 / 理想61行の分母）
    dotnet run --project BattleSim -c Release 0 draft3 alt     # 同じ標本を B 帯（seed 200..207）で
    dotnet run --project BattleSim -c Release 0 draft3 check   # 陰性対照（規則 P が第70期の C/D と一致・S が規則どおり）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 slope          # 傾きで選ぶ規則 S' ＋ キーの傾きの地図（第72期・調査）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 slope phase0   # 紙の計算（**戦闘0回**。傾きの出どころ / S' の選好 / 超幾何との照合）
    dotnet run --project BattleSim -c Release 0 slope alt      # 同じ標本を B 帯（seed 200..207）で
    dotnet run --project BattleSim -c Release 0 slope check    # 陰性対照（P が第70期と一致・S' が規則どおり・傾きの定数が第71期の写し）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 wound          # 傷の解剖: 在庫の収支・対照3種・代金・犯人（理想台。第73期・調査）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 wound phase0   # 窓口一覧と紙の計算（**戦闘0回**。5枚のマイナスの分離可能性 / 超幾何）
    dotnet run --project BattleSim -c Release 0 wound alt      # 同じ表を B 帯（seed 200..399）で
    dotnet run --project BattleSim -c Release 0 wound draft [alt]  # ドラフト台（Pw と S'w・**弱い波**）の傾きの分解
    dotnet run --project BattleSim -c Release 0 wound check    # 陰性対照（素体・裂き二重が供給だけを動かすことの1戦監査）
    dotnet run --project BattleSim -c Release 0 wcost          # 傷の代金の分離: 5つのマイナスを1つずつ外す ＋ 断ちの待ち方（理想台。第74期）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 wcost phase0   # 分割の一覧と紙の計算（**戦闘0回**。V1 が動かす分母を先に数える）
    dotnet run --project BattleSim -c Release 0 wcost check    # 受け入れ基準（`compare` 305 セルの突き合わせ・代金なし版の1戦監査）
    dotnet run --project BattleSim -c Release 0 wcost alt      # 同じ表を B 帯（seed 200..399）で
    dotnet run --project BattleSim -c Release 0 wcost draft [alt]  # ドラフト台 Pw（**主判定はこちら**。理想台はナタの行が1つしか無い）
    dotnet run --project BattleSim -c Release 0 blade          # 薄刃の払い方: 代金を条件付きにする4版（理想台。第75期・**採用しなかった**）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 blade phase0   # 窓口の一覧と紙の計算（**戦闘0回**。call-site 全数 / 敵の速さ / 解除率の見積り）
    dotnet run --project BattleSim -c Release 0 blade check    # 陰性対照（305 セル 0 件・キリを含まない行 0 件・1戦の監査）
    dotnet run --project BattleSim -c Release 0 blade alt      # 同じ表を B 帯（seed 200..399）で
    dotnet run --project BattleSim -c Release 0 blade draft [alt]  # ドラフト台 Pw（**主判定はこちら**）
    dotnet run --project BattleSim -c Release 0 body           # 体の解剖: 回帰3段・群の説明力・数値を揃えた組・残差（第76期・調査）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 body phase0    # ロスターの分布と紙の計算（**戦闘0回**。回帰の設計を測る前に固定する）
    dotnet run --project BattleSim -c Release 0 body alt       # 同じ表を B 帯（seed 200..207）で
    dotnet run --project BattleSim -c Release 0 body wound [alt]  # 表E（−7.2 の分解。傷の5枚を1枚ずつ素体に）
    dotnet run --project BattleSim -c Release 0 traits         # 特性の数の分解: 特性数/発火口/入口/キー の識別力（第78期・調査）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 traits phase0   # 表A と相関行列（**戦闘0回**。器具の定義を測る前に固定する）
    dotnet run --project BattleSim -c Release 0 traits alt      # 同じ表を B 帯（ドラフト seed 200..207 / 理想 200..399）で
    dotnet run --project BattleSim -c Release 0 lastslot        # 最後の1枠: 首刈りのオノを両方の台で測る（第79期・**採用しなかった**）。A 帯  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 lastslot phase0 # 空白の地図・候補の選定規則・数値・試験行の選定（在席時勝率と理想台の帰属のぶんだけ戦闘を回す）
    dotnet run --project BattleSim -c Release 0 lastslot seats  # 単騎・軸あり の配置（reseat 120通り → confirm seed 200..599・撃破/戦の列つき）
    dotnet run --project BattleSim -c Release 0 lastslot check  # 受け入れ基準: `compare` 305 セルの突き合わせ（`All` は 51 のまま）
    dotnet run --project BattleSim -c Release 0 lastslot alt    # 同じ表を B 帯（ドラフト seed 200..207 / 理想 200..399）で
    dotnet run --project BattleSim -c Release 0 pairs           # 組み合わせの表: 51 体・1,275 組の 単独/組/相乗（在席差・A/B 両帯・約 4 分）（第80期・調査）  → LESSONS_061_080.md
    dotnet run --project BattleSim -c Release 0 pairs phase0    # 紙の計算（**戦闘0回**。抽選だけ回して組ごとの在席標本数・SE の目安・測れる組の割合）
    dotnet run --project BattleSim -c Release 0 pairs check     # 受け入れ基準: `compare` 305 セルの突き合わせ
    dotnet run --project BattleSim -c Release 0 pairs2          # 組の 2×2: 同じ台で A/B の中身だけを4通りに振る（全 1,275 組 × 128 台）（第81期・調査）  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 pairs2 phase0   # 紙の計算（**戦闘0回**。予算・群の大きさ・台の抽選・**2系列が編成を共有しないこと**）
    dotnet run --project BattleSim -c Release 0 pairs2 run <skip> <take>  # 組の区間だけを測って TSV で吐く（**分割実行。1回で全部回すとメモリ不足で落ちる**）
    dotnet run --project BattleSim -c Release 0 pairs2 tables <path>      # `run` の TSV を連結して渡す（表A〜F・Q1〜Q5・20 秒）
    dotnet run --project BattleSim -c Release 0 pairs2 check    # 受け入れ基準: `compare` 305 セルの突き合わせ
    dotnet run --project BattleSim -c Release 0 checkup phase0   # ロスター健康診断（第82期・調査）。紙の計算（**戦闘0回**。線・拒否権の紙で出る2本）  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 checkup run <skip> <take>  # 2×2 を測って TSV（**分割実行**。先頭 9+NT 列は `pairs2 run` と同一）
    dotnet run --project BattleSim -c Release 0 checkup tables <a> [<b>] [<c>]  # 残す/転生/差し替え に3分（表A〜F・Q1〜Q6。<b> は `pairs2 run` / <c> は `run51` の TSV）
    dotnet run --project BattleSim -c Release 0 checkup ideal    # 理想台の帰属だけ（`CompareBuilds()` 61 行 × 在席枠 305 か所・素体差し替え）
    dotnet run --project BattleSim -c Release 0 checkup check    # 受け入れ基準: `compare` 305 セル ＋ 第119期の自己検査 (a)〜(d)
                                                                 # **第132期 段0-a に直した**（`GradeStep` の分類を1行足した。第128期から3期ぶん止まっていた）
    dotnet run --project BattleSim -c Release 0 checkup runp <skip> <take>   # **第119期**: 8 版（2×2 ＋ yP/yM）。**本物と同じ版は測らない**（分割実行・69 分）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 checkup run51 <skip> <take>  # **第119期**: 第82期のロスター（51 枚＝ソムを抜きトモの席にハリ）で 4 版。Q1 の再現用
    dotnet run --project BattleSim -c Release 0 breadth phase0 [<TSV>]  # 物差しの引き直し（第83期・調査）。紙の計算（**戦闘0回**。共有しない組の数・床の分布・埋め草の予算）  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 breadth run <skip> <take>  # **埋め草を無作為3枚にした版**の 2×2（§2-5・分割実行。列は `checkup run` と同形式）
    dotnet run --project BattleSim -c Release 0 breadth tables <a> [<b>] [<c>]  # 表A〜G・Q1〜Q7（<a> は `checkup run` / <b> は `pairs2 run` / <c> は `breadth run` の TSV）
    dotnet run --project BattleSim -c Release 0 breadth check    # 受け入れ基準: `compare` 305 セルの突き合わせ
    dotnet run --project BattleSim -c Release 0 thorn phase0     # 棘に傷を載せる（第84期・**測って採用しなかった**）。窓口の全数・反撃の発火・粛・交わり  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 thorn run <v> [skip] [take]  # 2×2（v = 0 現行 / 1 敵に傷 / 2 味方にも）。50 組 × 128 台・約 40 秒/版。TSV を標準出力へ
    dotnet run --project BattleSim -c Release 0 thorn tables <v0> <v1> [<v2>]  # 表A〜E・Q1〜Q4（`run` の TSV を渡す）
    dotnet run --project BattleSim -c Release 0 thorn check      # `compare` 61 行の V0/V1/V2 突き合わせ・拒否権1・2・`docs/balance.md` との 305 セル
    dotnet run --project BattleSim -c Release 0 suture2 phase0   # 糸を味方にも通す（第85期・**測って採用しなかった**）。**紙のスループット**（停止条件）・窓口の全数・交わり  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 suture2 run <w> [skip] [take]  # 2×2（w = 0 現行 / 1 両側・カドだけ / 2 両側・巻き込み則）。50 組 × 128 台・約 50 秒/版
    dotnet run --project BattleSim -c Release 0 suture2 tables <w0> <w1> <w2>  # 表A〜F・Q1a/Q1b/Q2/Q3/Q5・自己検査（`run` の TSV を渡す）
    dotnet run --project BattleSim -c Release 0 suture2 nata     # Q4 の専用台（カド × ハリ × ナタ ＋ 埋め草2枚・16 台。`CompareBuilds()` は触らない）
    dotnet run --project BattleSim -c Release 0 suture2 check    # `compare` 61 行の W0/W1/W2・拒否権1・2・(e)・`docs/balance.md` との 305 セル
    dotnet run --project BattleSim -c Release 0 mender phase0    # 繕いに傷を読ませる（第86期・**紙で停止した。2×2 は1戦も回していない**）。紙のスループット・窓口の全数・交わり  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 mender run <x> [skip] [take]  # 2×2（x = 0 現行 / 1 巻き込み則・全 / 2 吸い・余波だけ）。**未実行**
    dotnet run --project BattleSim -c Release 0 mender tables <x0> <x1> <x2>  # 表A〜F・Q1〜Q5・副判定 (A)。**未実行**
    dotnet run --project BattleSim -c Release 0 mender check     # `compare` 61 行の X0/X1/X2/**X1P**・拒否権1〜3・(e)・`docs/balance.md` との 305 セル
    dotnet run --project BattleSim -c Release 0 blaze2 phase0    # 傷口に毒を流す（第87期・**測って採用しなかった**）。紙のスループット・持続係数・交わり  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 blaze2 run <y> [skip] [take]  # 2×2（y = 0 現行 / 1 着火）。50 組 × 128 台・約 45 秒/版
    dotnet run --project BattleSim -c Release 0 blaze2 ideal      # 理想台4台（副判定 (C) の分子）。**`CompareBuilds()` は触らない**
    dotnet run --project BattleSim -c Release 0 blaze2 tables <y0> <y1>  # 表A〜G・Q1〜Q4・自己検査
    dotnet run --project BattleSim -c Release 0 blaze2 check      # `compare` 61 行の Y0/Y1・拒否権1〜3・`docs/balance.md` との 305 セル
    dotnet run --project BattleSim -c Release 0 gauge phase0     # 物差しを直す（第88期）。ノブの既定・各期の A と B・2×2 の定数（**戦闘0回**）  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 gauge run <p> <v> [skip] [take]  # 2×2 を TSV へ（p = 84/85/87・v = 0/1・分割実行・約 40 秒/版）
    dotnet run --project BattleSim -c Release 0 gauge null <87v0.tsv>  # 陰性対照（ノイズ床）。**§5 より先に回す。追加費用ゼロ**
    dotnet run --project BattleSim -c Release 0 gauge redo <p> <v0> <v1> <null>  # 1機構ぶんの再検定
    dotnet run --project BattleSim -c Release 0 gauge tables <6つの TSV>  # 表A〜F（台の内訳 / ノイズ床 / 3機構 / 判定の異同）
    dotnet run --project BattleSim -c Release 0 gauge ideal       # 理想台にも情報帯を当てる（副判定 (C)）
    dotnet run --project BattleSim -c Release 0 gauge veto <p> <v>  # 拒否権（`compare` 61 行）
    dotnet run --project BattleSim -c Release 0 gauge check       # `docs/balance.md` との 305 セル
    dotnet run --project BattleSim -c Release 0 gather redo87    # 傷も肩代わりする（第89期・**紙で止めた**）。(P1) 第87期を別標本で再判定  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 gather run87 <v> [skip] [take]  # (P1) の 2×2 を TSV へ（分割実行）
    dotnet run --project BattleSim -c Release 0 gather seats     # (P2) 席。**`confirm` ではなく `docs/reseat.md` から生きた判定を取る**
    dotnet run --project BattleSim -c Release 0 gather phase0    # 窓口の確認と**紙のスループット**（停止条件）
    dotnet run --project BattleSim -c Release 0 gather ideal     # 源・中継・終端を手でそろえた台（**紙で止まった原因の切り分け**）
    dotnet run --project BattleSim -c Release 0 gather check     # 自己検査（Z0/Z1 の `compare` 61 行・`docs/balance.md` との 305 セル）
    dotnet run --project BattleSim -c Release 0 soak redo89      # 傷口から滲む（第90期・**採用**）。(P1) 第89期を門を外して再判定  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 soak phase0      # 表B（毒を書く箇所の全数）・**門（鎖が繋がっているか）**・表C（紙）
    dotnet run --project BattleSim -c Release 0 soak ideal       # 理想61行で W0 対 W1（Q2/Q3/Q4・副判定・拒否権・全セル差分）
    dotnet run --project BattleSim -c Release 0 soak run <w> <a> [skip] [take]  # 2×2 の TSV（a = kiri / nomi / gald・分割実行）
    dotnet run --project BattleSim -c Release 0 soak tables <TSV...>  # 表D（主判定）
    dotnet run --project BattleSim -c Release 0 soak check       # 自己検査 (a)〜(j)
    dotnet run --project BattleSim -c Release 0 soak phase0b     # 第91期: 表A（**軸交差の行数**・各駒の「他の行」）・門・紙  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 soak split       # `compare` を V0 / Vc / Vp の3版で（表B・C・**壊れか制約かの分解**）
    dotnet run --project BattleSim -c Release 0 soak run2 <a> [skip] [take]  # 2×2 の TSV（**V0 と Vp を両方**吐く・分割実行）
    dotnet run --project BattleSim -c Release 0 soak foe         # **敵側をローカル台で測る**（第90期の「発火 0.0%」は台の欠陥だった）  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 soak tables2 <TSV...>  # 表D（**(G3) によりフィルタ無しが主判定**）
    dotnet run --project BattleSim -c Release 0 soak check2      # 第91期の自己検査  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 cross phase0     # 交差帯（第92期）。交差の空白表・55組×61行・選定規則の適用（**戦闘0回**）  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 cross quality > docs/crossing.md  # 交差帯 12 行の勝率表と品質（Q1〜Q3・席）
    dotnet run --project BattleSim -c Release 0 cross redo <84|86>  # 第84期（`ThornRule`）／第86期（`MendRule`）の再判定  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 cross check       # 自己検査（`compare` 305 セル・規則の既定・`PickOne`）
    dotnet run --project BattleSim -c Release 0 deep phase0       # 深手（第93期・**測って採用しなかった**）。表A（門・傷を書く箇所の全数・紙）  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 deep run <a> [skip] [take]  # 2×2 の TSV（a = nomi / kiri。**W0 と W1 を両方**吐く・分割実行）
    dotnet run --project BattleSim -c Release 0 deep tables <TSV...>  # 表C（主判定。フィルタ有無の両方）
    dotnet run --project BattleSim -c Release 0 deep cross        # 表B・D・E（理想61行・(G2) の壊れ／制約・交差帯12行）
    dotnet run --project BattleSim -c Release 0 deep foe          # 表A'（**敵側をローカル台で測る**。消費型の読み手を入れた対照つき）
    dotnet run --project BattleSim -c Release 0 deep check        # 表F（自己検査 (a)〜(j)）
    dotnet run --project BattleSim -c Release 0 derive rules > docs/rules.md  # ノブ一覧を生成する（第94期・**戦闘0回**）  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 derive scan       # 手で写した表を、走らせて観測した事実と突き合わせる（4秒）
    dotnet run --project BattleSim -c Release 0 derive check      # 自己検査（`compare` 305 セル・交差帯12行・印の全列挙）
    dotnet run --project BattleSim -c Release 0 curse grid       # 交差の空白表を**観測から機械で引き直す**（第95期）  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 curse phase0     # 呪いの数え物（`StatusKeys` / なまりの書き手・読み手 / 減算の全数 / `Stoic` / `Kinds`）
    dotnet run --project BattleSim -c Release 0 curse pick       # 選定規則を先に固定して3形に当てる
    dotnet run --project BattleSim -c Release 0 curse run <v> [skip] [take]  # 2×2 を TSV へ（v = 0 対照 / 1 呪い則・分割実行）
    dotnet run --project BattleSim -c Release 0 curse tables <v0> <v1>  # 表E（主判定・ノイズ床）
    dotnet run --project BattleSim -c Release 0 curse veto       # 拒否権（`compare` 61行・交差帯12行）
    dotnet run --project BattleSim -c Release 0 curse check      # 自己検査（**陽性対照の経路別の表つき**）
    dotnet run --project BattleSim -c Release 0 hex rename      # 呪い（第96期・**測って採用しなかった**）。(R1) `CurseRule` → `SoakRule` の畳み込みが ±0.0  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 hex phase0      # 表B・F（門・紙・事実・**盤面に書き込まない駒の一覧**）
    dotnet run --project BattleSim -c Release 0 hex run <v> [skip] [take]  # 2×2 を TSV へ（v = 0 対照 / 1 呪い・分割実行）
    dotnet run --project BattleSim -c Release 0 hex tables <v0> <v1>  # 表C（主判定・ノイズ床・情報帯の割合）
    dotnet run --project BattleSim -c Release 0 hex veto        # 表D（拒否権・(G2) の分解・交差帯12行）
    dotnet run --project BattleSim -c Release 0 hex fire        # 表E（呪いの分布・共有の内訳・味方側の損・ネルの自己課税）
    dotnet run --project BattleSim -c Release 0 hex check       # 表G（自己検査。**V2 ＝ 印だけ・共有 0 が V0 と一致すること**）
    dotnet run --project BattleSim -c Release 0 run tables      # 会戦の指標と「勝ち方の質」（73行・第100期・調査。19秒）  → LESSONS_081_100.md
    dotnet run --project BattleSim -c Release 0 run phase0      # 表A（`EnemyCatalog.Columns` の全数）。**戦闘0回**
    dotnet run --project BattleSim -c Release 0 run engage <col>  # 会戦だけ（col = 5 順路 / 3 地点）
    dotnet run --project BattleSim -c Release 0 run solo        # 勝ち方の質だけ（＋ `docs/chain.md` との再現検算）
    dotnet run --project BattleSim -c Release 0 recover tables  # 境界の回復を5版で掃引（73行 × 地点3波・第101期。8分）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 recover phase0  # ノブと境界の窓口の地図（**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 choice tables   # 境界の3つの罰から1つ免除する（4方策＋最良・第102期。8分）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 choice phase0   # `OnCarryOver` の全数・`StatusKeys` の全数・併用の扱い（**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 betray phase0   # 背かれ（第103期・**採用**）。事実・門・紙・予測（V1 毎ターン / V2 死体が席を塞ぐ）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 betray run <skip> <take>  # 2×2（A = ソム。**V0 と V1 を両方吐く**・分割実行・約 4.5 分）
    dotnet run --project BattleSim -c Release 0 betray tables <TSV...>    # 表B・C（主判定・間接の読み手・損の側）
    dotnet run --project BattleSim -c Release 0 betray engage   # 表D（会戦 地点3波 Q4・餌の代金 Q5）
    dotnet run --project BattleSim -c Release 0 betray check    # 表E・F（拒否権が原理的に立たないことの実測・自己検査 (a)〜(k)）
    dotnet run --project BattleSim -c Release 0 encore phase0   # 再行動（第104期・**採用**）。表A（事実・門・紙・予測）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 encore run <a> <skip> <take>  # 2×2（a = nomi / kiri。**V0 と V1 を両方吐く**・分割実行・約 5 分/A）
    dotnet run --project BattleSim -c Release 0 encore tables <TSV...>  # 表B〜E（主判定・Q4/Q5・傷軸8行・拒否権）
    dotnet run --project BattleSim -c Release 0 encore check    # 表F（自己検査 (a)〜(k)）
    dotnet run --project BattleSim -c Release 0 tempo phase0    # 手番の値段（第105期・調査）。境界の定義・帰属できない経路・§1-4 の数え直し（**戦闘0回**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 tempo run       # 表B（駒ごとの手番。73行 × 5波 × seed 0..199・約 13 秒）
    dotnet run --project BattleSim -c Release 0 tempo tables    # 表A〜D（Q1 の再現・駒ごと・分類・内訳）
    dotnet run --project BattleSim -c Release 0 tempo check     # 自己検査（(b) 版に依らない ／ (c) 手番数 ／ (d) 出力の3分割）
    dotnet run --project BattleSim -c Release 0 hold phase0     # 保留の4枚（第106期）。**AtkBonus を動かす経路の全数**（観測）・ムドの実測・弾く先の規則  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 hold run <p>    # 駒ごとの4通貨の表（p = 0..5）
    dotnet run --project BattleSim -c Release 0 hold hari       # (T3) ハリの現状だけ
    dotnet run --project BattleSim -c Release 0 hold tables     # 表A〜F（73行 × 5波 × 200 seed × 6版 ＝ 438,000 戦・約 64 秒）
    dotnet run --project BattleSim -c Release 0 hold check      # 自己検査 (a)〜(f)
    dotnet run --project BattleSim -c Release 0 hold2 phase0    # 保留を閉じる（第107期）。地図（傷の窓口の全数・憤怒の保持者・ハリの行）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 hold2 seats     # (S1) 61 行の席を追試し直す（**`confirm` の台帳は使わない**・約 3 分）
    dotnet run --project BattleSim -c Release 0 hold2 rage      # (S2) ムドの再判定（**seed 200..599**。第106期と帯を変えてある）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 hold2 suture    # (S3) 縫いの発火口（4通りの対照つき。**採用しなかった**）
    dotnet run --project BattleSim -c Release 0 hold2 check     # 自己検査（必須4項目）
    dotnet run --project BattleSim -c Release 0 taillight        # 尾灯（トモ）の受け入れ確認（第108期。**測定ではない**。自己検査 (a)〜(g) だけ）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 tomo [モード]   # 尾灯のトモの測定（第109期）。門・4台×対照・譲渡・灯・ミオの再測定  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 tomo phase0     # 地図と門（速5以下の全数 / 窓口 / `刻み×澱み` の席 / `crossing.md` のハリ）
    dotnet run --project BattleSim -c Release 0 tomo run        # 4台 × 対照（表A〜D）。**`Presets` は1行も触らない。台は診断のローカル**
    dotnet run --project BattleSim -c Release 0 tomo mio        # 表E（`刻み×澱み` の素体差し替えと、着火が実際に走っているかの波別）
    dotnet run --project BattleSim -c Release 0 tomo check      # 自己検査（必須4項目 ＋ 灯の台帳の収支）
    dotnet run --project BattleSim -c Release 0 tomo yield [モード] # 譲渡条件の3版（第110期）。V0 現行 / **V1 窓（採用）** / V2 即時（**採用しなかった**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 tomo yield phase0  # 旧台での V0 の再現・**土台 220 組の全数探索**・`CanReact` の全数・8項目
    dotnet run --project BattleSim -c Release 0 tomo yield run     # 新4台 × 3版 × 素体
    dotnet run --project BattleSim -c Release 0 tomo yield tables  # 表A〜E（**表A' は V2 の段。どこで鎖が切れるか**）
    dotnet run --project BattleSim -c Release 0 tomo yield check   # 自己検査（(g') 粛は伝令を割ると解ける、が入っている）
    dotnet run --project BattleSim -c Release 0 ledger [モード]  # 帳簿: `Presets` の行を差し替える（第111期）。**機構は1つも変えない**  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 ledger phase0    # 61 行の冗長表（r / max|Δ| / 情報セル）・唯一の観測点・不変量（**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 ledger unique    # **規則を1本ずつ切って動く行を数える**（「唯一の観測点」の実測。2分14秒）
    dotnet run --project BattleSim -c Release 0 ledger drop      # 落とす行が「なぜ測らなくなったか」を帯A/帯B で
    dotnet run --project BattleSim -c Release 0 ledger seat      # 新しい行の席（120通り・情報セルつき）
    dotnet run --project BattleSim -c Release 0 ledger cross     # 交差帯の終端の候補（他の 11 行が ±0.0 であることつき）
    dotnet run --project BattleSim -c Release 0 ledger check     # 判定と自己検査
    dotnet run --project BattleSim -c Release 0 lit [モード]    # 灯の対象選択（第113期）。**濾しは残置・採否は第114期**  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 lit phase0      # (G14) の波及調査（情報セル 1 以下の行 × `docs/reseat.md`）・濾しに掛かる駒の全数（**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 lit reseat [絞り込み]  # **第113期の本体**。情報セル 1 以下の行の席を帯A で測り直す（120通り・6行で約4分）
    dotnet run --project BattleSim -c Release 0 lit run         # 灯の濾し 3版（W0/W1/W2）× 61行 ＋ 副判定4台 ＋ 素体（16秒）
    dotnet run --project BattleSim -c Release 0 lit seat [w0|w1|w2]  # 採用版が決まってからトモの行の席を測り直す
                                                                   # **第114期の段つき**（採る席の優先順は情報セルが先・狙は線にも採る条件にも掛かる）
    dotnet run --project BattleSim -c Release 0 lit check       # 自己検査（必須4項目 ＋ (a)〜(f)）
    dotnet run --project BattleSim -c Release 0 reader [モード] # 強化の2枚目の読み手（第115期・**判定は採用／搭載は次期**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 reader phase0   # 表P（**(B) の索引照合**・窓口の再確認・載せる駒の機械的な絞り込み）。**戦闘0回**
    dotnet run --project BattleSim -c Release 0 reader supply   # 選定規則 (b)（強化の受け手の実測。61行 × 5波 × seed 0..49）
    dotnet run --project BattleSim -c Release 0 reader run      # 表A〜D（5台 × 2版 × 5波 × seed 0..199 ＝ 10,000 戦・2.3 秒）
    dotnet run --project BattleSim -c Release 0 reader check    # 自己検査（必須4項目 ＋ (a)〜(d)。(d) は (G15) の逐語照合）
    dotnet run --project BattleSim -c Release 0 reader load [モード] # 積み過ぎを据えのバンに載せる（第116期・**採用**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 reader load phase0   # 表P（バンを含む行の全数・ガルドの隣接・経路の内訳・`AtkBonus` の格子）
    dotnet run --project BattleSim -c Release 0 reader load run      # 表A〜E（61行 ＋ 交差帯12行 × 2版・門・拒否権・`Baseline`・情報セル）
    dotnet run --project BattleSim -c Release 0 reader load seat     # 表C（(T3) の条件に当たった行だけ。**候補ごとにガルドの隣接と到達率を併記**）
    dotnet run --project BattleSim -c Release 0 reader load check [採用前のbalance.md]  # 自己検査（必須4項目 ＋ (a)〜(e)）
    dotnet run --project BattleSim -c Release 0 boss [モード]   # 「被害で育つ駒」×「死なない駒」の 4×4（第117期・**土台は立たなかった**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 boss phase0     # 表P（8枚の機構・土台候補の全数列挙・決着Tの分布・既存行）
    dotnet run --project BattleSim -c Release 0 boss run        # 表A〜D（16組 × 対照 × 波・傾き・Q1〜Q5）
    dotnet run --project BattleSim -c Release 0 boss long       # 同じ表を**長期戦の台**（敵の最大HP ×4。他は1つも触らない）で
    dotnet run --project BattleSim -c Release 0 boss check      # 自己検査（必須4項目 ＋ (a)〜(e)）
    dotnet run --project BattleSim -c Release 0 tank [モード]   # 時間を買う機構（糧タンク）（第118期・**測って採用しなかった**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 tank phase0     # 表P（**経路表を1行ずつ実測**・§1-B の再測定・波ルール・紙）
    dotnet run --project BattleSim -c Release 0 tank run        # 表A〜E（8台 × 対照 × 波・門1〜3・傾き・Q1〜Q6）
    dotnet run --project BattleSim -c Release 0 tank check      # 自己検査（必須4項目 ＋ (a)〜(g)）
    dotnet run --project BattleSim -c Release 0 wound2 [モード] # 傷という通貨の棚卸し（第120期・**測定だけ**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 wound2 phase0   # 表P（書き手6・counter を書き換える7箇所・読む行32・記録。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 wound2 run      # 表A〜E（在庫・消滅の帳簿・実効単価・鎖と帰属・案Aの材料）
    dotnet run --project BattleSim -c Release 0 wound2 check    # 自己検査（必須4項目 ＋ (a) 帳簿が閉じる ／ (b) 無効版で 0 ／ (f) 走査で盤面が動かない）
    dotnet run --project BattleSim -c Release 0 wound2 spill [モード] # 巻き込み則の版を並べる（第121期・**測定だけ。既定は変えていない**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 wound2 spill phase0 # 表P（味方の刃の全数・味方の傷の読み手・代金の予告・第85/86/88期の線。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 wound2 spill run    # 3版（S0 全 / S1 `Dense` / **S2 停止＝第122期からの既定**）× 73行 ＋ Q1 の再現（66 秒）
    dotnet run --project BattleSim -c Release 0 wound2 spill check  # 自己検査（第121期 ＋ **第122期**。(a') は「**どの版が既定と一致するか**」に作り直した）
    dotnet run --project BattleSim -c Release 0 wound2 spill phase0 adopt # **第122期**: 表P（予告した行・`PrimaryRows` の別・旧文の出所。**戦闘0回**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 wound2 spill adopt        # **第122期**: A0 / A1 / A3 × 73行（**A3 − A1 が読み手2枚を降ろしたぶん**・61 秒）
    dotnet run --project BattleSim -c Release 0 wound2 spill seat         # **第122期**: 席の再判定（条件に当たった行だけ・(G16) の「狙で落ちた席」の列つき）
    dotnet run --project BattleSim -c Release 0 watch [モード]   # 見る地図（第123期・**採否の判定を持たない**。盤面は1ビットも動かない）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 watch phase0     # 盲点表（**戦闘0回**。窓口の無い通貨 / `ActorId` を持たない種類 / 既知の欠落）
    dotnet run --project BattleSim -c Release 0 watch            # 主表（候補行 28 行 × 波 × 代表 seed）→ `docs/watch.md`
    dotnet run --project BattleSim -c Release 0 watch cast [行名の部分一致]  # 台本の出演内訳（1文と出演を横に並べる）
                                                            # **第124期に「書き手（`ActorId`）が載った件数」の表を足した**（種類 × あり/null）
    dotnet run --project BattleSim -c Release 0 offturn [モード]  # 手番の外（第125期・**採否の判定を持たない**。盤面は1ビットも動かない）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 offturn phase0    # Q0-1〜Q0-9（**戦闘0回**。介入の鎖の全段 / `Reaction`・`Relayed` の全経路 / ターン頭の一括 / 再生の間）
    dotnet run --project BattleSim -c Release 0 offturn check     # A3（段の数 ＝ `InterceptLabels.All`）・A4（`Intercept` を読む規則 0 件）と実戦の発火
    dotnet run --project BattleSim -c Release 0 offturn tempo <旧Main.cs>  # A6（再生の総尺の前後。**無条件の間だけで重み付けする**）
    dotnet run --project BattleSim -c Release 0 time [モード]     # 軸が回る前に落ちる問題（第126期・**3案とも採用しなかった**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 time phase0       # Q0-1〜Q0-8（誰が何ターン目に落ちるか / 紙のT / `Stoic` と自前の回復 / 圧勝率の定義）
    dotnet run --project BattleSim -c Release 0 time run          # 3案 × 第117期の台（表A / **表A' 門** / 表B / 表C）
    dotnet run --project BattleSim -c Release 0 grade [モード]    # 段（攻撃型の格上げ）（第127期・**段2 で据えのバンに載せた**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 grade phase0      # Q0-1〜Q0-9（**格上げの一覧の正本**・状態キーの書き手と読み手・`AtkBonus` の供給）
    dotnet run --project BattleSim -c Release 0 grade run         # V0 対照 / V1 薙ぎ / V2 貫き / V3 全体 / V4 段 × 台3つ（**台3 は供給なしの陰性対照**）
    dotnet run --project BattleSim -c Release 0 grade2 [モード]   # 段の載せ替え（第128期・**ドルガに載せた**）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 grade2 phase0     # Q0-1〜Q0-9（`GradeStep` の形・`Whet` の宛先・休む駒・ドルガの行と席）。**戦闘0回**
    dotnet run --project BattleSim -c Release 0 grade2 stock > docs/stock.md  # 強化の棚卸し（52枚 × `外`／`到達`／休み／読み手）
    dotnet run --project BattleSim -c Release 0 grade2 run        # 発火率（全体で振った割合）・到達率・`AtkBonus` の格子（**分母を先に割る**）
    dotnet run --project BattleSim -c Release 0 grade2 check [採用前のbalance.md]  # 自己検査（必須4項目）
    dotnet run --project BattleSim -c Release 0 survive [モード]  # 指標の直しと「起動まで守れるか」（第129期）  → LESSONS_101_.md
    dotnet run --project BattleSim -c Release 0 survive phase0    # Q0-1〜Q0-9（現行「完全勝利」の実証・標の書き手・生存Tの取り直し）
    dotnet run --project BattleSim -c Release 0 survive run       # 段2 の延命台（`TraitId.Undying`・**発火の密度**）
    dotnet run --project BattleSim -c Release 0 survive hp <駒Id> # 段3 の逆算（`MaxHp` だけを振って 61 行 × 5 波・拒否権・情報セル）
    dotnet run --project BattleSim -c Release 0 survive check [採用前のbalance.md]  # 自己検査（必須4項目 ＋ 免除の集合 ＋ 決定性）
    dotnet run --project BattleSim -c Release 0 ember [モード]    # 火を配る（第130期・**測って採用しなかった。既定 `Off` で残置**）
    dotnet run --project BattleSim -c Release 0 ember phase0      # Q0-1〜Q0-9（燃焼の書き手2枚・読み手2枚・`Ignite` の再付与・隣接・行）。**戦闘0回**
    dotnet run --project BattleSim -c Release 0 ember run         # V0 配らない 対 V1 配る（`EmberRule.On`）× 61行 × 5波
    dotnet run --project BattleSim -c Release 0 ember check [採用前のbalance.md]  # 自己検査（必須4項目 ＋ A2/A3/A4 ＋ `Off` の 0 件一致）
    dotnet run --project BattleSim -c Release 0 wildfire [モード]  # 火勢（第133期・**段1 で落ちた。既定 `Off` で残置**）。撒いた火を読む（ボルグ）
    dotnet run --project BattleSim -c Release 0 wildfire phase0    # Q0-1〜Q0-10（`ModifyAttack` の署名・`Board`・着火の全件・行）。**戦闘0回**
    dotnet run --project BattleSim -c Release 0 wildfire run       # 段1（V0 対照 / V1 加算 / V2 乗算 / V3 二値 × 2台 × 第2〜5波）
    dotnet run --project BattleSim -c Release 0 wildfire compare   # 段2 の器具（`compare` 61行 ＋ 交差帯12行）。**第133期は使っていない**
    dotnet run --project BattleSim -c Release 0 wildfire check [採用前のbalance.md]  # 自己検査（必須4項目 ＋ A4/A6/A10 ＋ `Off` の 0 件一致）
    dotnet run --project BattleSim -c Release 0 stacks [モード]   # 重ね掛けと盤面ルールの対称性（第134期・**測定だけ**。盤面は1ビットも動かない）
    dotnet run --project BattleSim -c Release 0 stacks phase0     # Q0-1〜Q0-8（`relit` の用途・`Burn` の意味・書き手・保持者と波・窓口）。**戦闘0回**
    dotnet run --project BattleSim -c Release 0 stacks burn       # 段1（**区間ごとの点け直し回数**・陣営別・駒別・行別）
    dotnet run --project BattleSim -c Release 0 stacks rules      # 段2（**軛・渇き・粛の3ルール一覧**・陣営別・経路別・保持者が落ちるターン）
    dotnet run --project BattleSim -c Release 0 stacks check [採用前のbalance.md]  # 自己検査（A1/A2/A4/A10 ＋ 必須4 ＋ 帳簿が閉じるか）
    dotnet run --project BattleSim -c Release 0 parry [モード]    # ガルドは何で死んでいるか（と、受け流し）（第135期）
    dotnet run --project BattleSim -c Release 0 parry phase0      # Q0-1〜Q0-10（段の並び・軽減の全件・`Stoic` の素体対照）
    dotnet run --project BattleSim -c Release 0 parry harm > docs/harm.md  # 段1 の害の帳簿（経路別の総量と**致命打**）
    dotnet run --project BattleSim -c Release 0 parry scan        # 段2 の台の下見（**版を1つも振らない**。40〜95% の帯）
    dotnet run --project BattleSim -c Release 0 parry run         # 段2（受け流し V0/V1/V2 × N ＝ 中央値から引く）
    dotnet run --project BattleSim -c Release 0 parry check [採用前のbalance.md]  # 自己検査（必須4項目 ＋ (a)〜(d)）
    dotnet run --project BattleSim -c Release 0 wall [モード]     # ガルドを壁にする（第136期・**段1〜3 を採用**）。本体は `Wall.cs`
    dotnet run --project BattleSim -c Release 0 wall phase0       # Q0-1〜Q0-10（構えの3形・`SurrendersTurn`・`Stoic` の経路・群A/B/C・段の並び）。**戦闘0回**
    dotnet run --project BattleSim -c Release 0 wall n            # §5-2 の N の導出（`ParryRule(0)` ＝ 段1 の帳簿から）
    dotnet run --project BattleSim -c Release 0 wall run [段1のbalance.md] [n=4,5,6] [relay]  # 版 × 群A/B/B'/C・ガルドの帳簿・採否の線（13 版で 3 分）
    dotnet run --project BattleSim -c Release 0 wall check [段1のbalance.md]  # 自己検査（必須1・(c) `Uses=0` が段1 と同値・A10・敵側 0 件・段の位置）
    dotnet run --project BattleSim -c Release 0 shard [モード]    # 砕けの鍵を自前にする（第137期・**測って採用しなかった**）。本体は `Shard.cs`
    dotnet run --project BattleSim -c Release 0 shard phase0    # Q0-1（現行の帳簿）・Q0-3（ヒビを含む行を**走らせて引く**）・掰引の中心
    dotnet run --project BattleSim -c Release 0 shard scan      # 段1 の台の下見（**V0 の第2〜5波平均が 40〜95% か**。版を振らない）
    dotnet run --project BattleSim -c Release 0 shard run [costのカンマ区切り]  # V0 受動 / V1 自前 / V2 両方 × 台4つ × 既存５行
    dotnet run --project BattleSim -c Release 0 shard check docs/balance.md  # 自己検査（必須1 ＋ (a)〜(d)／第138期の (G-a)〜(G-e)）
    dotnet run --project BattleSim -c Release 0 shard gscan     # **第138期 段4**: 礫の台の下見（V0 ＝ ガレを素体に落とした版が 40〜95% か）＋ 掃引の中心
    dotnet run --project BattleSim -c Release 0 shard gscan probe [駒Idのカンマ区切り]  # 埋め草の組の走査（**4台とも帯に入る組を探す**）
    dotnet run --project BattleSim -c Release 0 shard gare [Multiplierのカンマ区切り]   # **第138期 段5**: 掃引（V0 素体 × M）・ウロの纏い率・軛の通し率
    dotnet run --project BattleSim -c Release 0 brace [モード]    # ササの転生（第143期・**段C を採用**）。本体は `Modes/Brace.cs`
    dotnet run --project BattleSim -c Release 0 brace phase0     # Q0-1〜Q0-7（**敵の一撃の分布から N を引く**・ササの帳簿・台の下見）
    dotnet run --project BattleSim -c Release 0 brace scan [probe]  # 台の下見だけ／`probe` は埋め草の総当たり（帯 40〜95% ＋ 情報セル 3 以上）
    dotnet run --project BattleSim -c Release 0 brace run [Nのカンマ区切り]  # 段A〜D（既定 7,12,20）＋ 波別の供給
    dotnet run --project BattleSim -c Release 0 brace log "台名 N seed"      # 1戦の監査
    dotnet run --project BattleSim -c Release 0 brace check       # 自己検査（必須1・必須4 ＋ (a)(a')(b)(c)(d)）
    dotnet run --project BattleSim -c Release 0 tumult [モード]   # バサの転生（第144期・**段B を採用**）。本体は `Modes/Tumult.cs`
    dotnet run --project BattleSim -c Release 0 tumult phase0    # Q0-1〜Q0-7（**敵の召喚枠**・敵の `IdleTurn` の読み手・**波ごとの席順と特性**）
    dotnet run --project BattleSim -c Release 0 tumult scan       # 台の下見だけ（V0 の第2〜5波平均が 40〜95% ＋ 情報セル）
    dotnet run --project BattleSim -c Release 0 tumult scan probe  # 埋め草の総当たり（帯 40〜95% ＋ 情報セル 3 以上。台名を続けると1台だけ）
    dotnet run --project BattleSim -c Release 0 tumult run       # 段A（敵も乱す）／段B（前に出た敵が転ぶ）／段C（2体とも）× 台4つ ＋ `compare` のバサ行
    dotnet run --project BattleSim -c Release 0 tumult check [採用前のbalance.md]  # 自己検査（必須1・必須4 ＋ (a)〜(f)）
    dotnet run --project BattleSim -c Release 0 confuse [モード]  # 混乱（第146期・**測って採用しなかった**）。本体は `Modes/Confuse.cs`
    dotnet run --project BattleSim -c Release 0 confuse phase0   # Q0-1〜Q0-7 を**実装から引き直す**（戦闘0回）
    dotnet run --project BattleSim -c Release 0 confuse scan      # 台の下見だけ（V0 の第2〜5波平均が 40〜95% ＋ 情報セル）
    dotnet run --project BattleSim -c Release 0 confuse scan probe  # 埋め草の強さを 12 点掃引（4台とも帯に入る組を探す）
    dotnet run --project BattleSim -c Release 0 confuse run       # 段B（V0 対 V1 × 台4つ）＋ 混乱の帳簿
    dotnet run --project BattleSim -c Release 0 confuse dir       # **段B' 供給の向きを分ける**（敵だけ／両陣営／味方だけ／なし）
    dotnet run --project BattleSim -c Release 0 confuse half      # 段C（弱めた版 50% を1点だけ・採用はしない）
    dotnet run --project BattleSim -c Release 0 confuse compare   # 拒否権（`compare` 61 行・主判定19行の第五波）
    dotnet run --project BattleSim -c Release 0 confuse check [採用前のbalance.md]  # 自己検査（必須1・必須4 ＋ (a)〜(e)）
    dotnet run --project BattleSim -c Release 0 derange [モード]  # バサの転倒 → 混乱（第147期・**段C を採用**）。本体は `Modes/Derange.cs`
    dotnet run --project BattleSim -c Release 0 derange phase0   # 前提を実装から引き直す（戦闘0回）
    dotnet run --project BattleSim -c Release 0 derange scan     # 台の下見（V0 ＝ **転倒版**。40〜95% の帯）
    dotnet run --project BattleSim -c Release 0 derange run      # 段A（絞りなし）＋ 混乱の帳簿 ＋ **下流**（同士討ち・処刑・殉教）
    dotnet run --project BattleSim -c Release 0 derange knob     # 段B（確率 100/50/25）と 段B'（回数制 0/3/1）を**同じ帯で**
    dotnet run --project BattleSim -c Release 0 derange compare [a|c]  # 拒否権（`compare` 61行 ＋ 交差帯12行）
    dotnet run --project BattleSim -c Release 0 derange check [balance.md]  # 自己検査（必須1・必須4 ＋ (a)〜(f)）
    dotnet run --project BattleSim -c Release 0 tumult2 [モード]  # バサの手番を混乱に使う（第148期・**測って採用しなかった**）。本体は `Modes/Tumult2.cs`
    dotnet run --project BattleSim -c Release 0 tumult2 phase0   # 前提を実装から引き直す（戦闘0回）
    dotnet run --project BattleSim -c Release 0 tumult2 seats    # **席の棚卸し**（`docs/reseat.md` を全61行ぶん読む・戦闘0回）
    dotnet run --project BattleSim -c Release 0 tumult2 scan     # 台の下見（V0 ＝ 現行の既定だけ）
    dotnet run --project BattleSim -c Release 0 tumult2 run      # 段B（V0 ターン頭 / V1 手番 / **V2 供給だけ** / **V3 周期**）＋ 号令の死蔵
    dotnet run --project BattleSim -c Release 0 tumult2 compare  # 拒否権（`compare` 61行 ＋ 交差帯12行）
    dotnet run --project BattleSim -c Release 0 tumult2 check    # 自己検査（必須1・必須4 ＋ (a)〜(f)）
    dotnet run --project BattleSim -c Release 0 haste [モード]    # 行動順という通貨の値段（第149期・**測って採用しなかった**）。本体は `Modes/Haste.cs`
    dotnet run --project BattleSim -c Release 0 haste phase0     # 前提を実装から引き直す（戦闘0回）
    dotnet run --project BattleSim -c Release 0 haste run        # 段B/C（V0 既定 / S 遅い / A 強い × `compare` 61行 × 5波 × seed 0..199・21 秒）
    dotnet run --project BattleSim -c Release 0 haste check [balance.md]  # 自己検査（必須1・必須4 ＋ (a)〜(e)）
    dotnet run --project BattleSim -c Release 0 gust [モード]     # バサの一撃を突風にする（第151期・**段A+段B を採用**）。本体は `Modes/Gust.cs`
    dotnet run --project BattleSim -c Release 0 gust phase0     # 前提を実装から引き直す（**薙ぎの出力の勘定**・供給の見積り）
    dotnet run --project BattleSim -c Release 0 gust scan       # 台の下見（V0 の第2〜5波平均が 40〜95% か）
    dotnet run --project BattleSim -c Release 0 gust run [攻撃力のカンマ区切り]  # 段A: 薙ぎ化だけ（既定 2,3,4,5）
    dotnet run --project BattleSim -c Release 0 gust gale "4 10,20,30"  # 段B/C: 転倒の確率と巻き込み（引数は「攻撃力 確率のカンマ区切り」。既定 4 と 10,20,30）
    dotnet run --project BattleSim -c Release 0 gust compare "4 20"  # 拒否権（`compare` 61行 ＋ 交差帯12行。引数は「攻撃力 確率 [primary]」）
    dotnet run --project BattleSim -c Release 0 gust check [balance.md]  # 自己検査（必須1・必須4 ＋ (a)〜(f)）
    dotnet run --project BattleSim -c Release 0 mark [モード]     # 標（`Marked`）の軸を診る（第150期・**測定だけ**。盤面は1ビットも動かない）。本体は `Modes/Mark.cs`
    dotnet run --project BattleSim -c Release 0 mark phase0     # Q0-1〜Q0-7 を**実装から引き直す**（戦闘0回）
    dotnet run --project BattleSim -c Release 0 mark run        # 段B（標の一生の帳簿 × V0 / `Slowest` / `Strongest` × 5行）
    dotnet run --project BattleSim -c Release 0 mark rows       # **全 61 行で分母を数え直す**（取り分 ＝ Δ ÷ (100 − V0)・規約 (G4)）
    dotnet run --project BattleSim -c Release 0 mark check [balance.md]  # 自己検査（必須1・必須4 ＋ (a)〜(e)。**帳簿が閉じるか**）
    dotnet run --project BattleSim -c Release 0 stall [モード]    # 膠着（30 ターン上限）を塞ぐ（第152期・**段C を採用**）。本体は `Modes/Stall.cs`
    dotnet run --project BattleSim -c Release 0 stall phase0    # **膠着の分母を数える**（上限到達が出るセル / 行。V0 だけ）
    dotnet run --project BattleSim -c Release 0 stall run       # 段C（Off / WhenFull / WhenStocked × compare 61行）＋ ガルドの帳簿 ＋ 情報セルの内訳
    dotnet run --project BattleSim -c Release 0 stall check [balance.md]  # 自己検査（必須1・必須4 ＋ (a)〜(f)）
    dotnet run --project BattleSim -c Release 0 ward [モード]     # 預かり（第153期・**測って採用しなかった**）。本体は `Modes/Ward.cs`
    dotnet run --project BattleSim -c Release 0 ward phase0     # 前提を実装から引き直す（中央値・被弾の読み手・死の経路・状態キーの費用）
    dotnet run --project BattleSim -c Release 0 ward scan       # 台の下見（素体版の第2〜5波が 40〜95% か）
    dotnet run --project BattleSim -c Release 0 ward scan probe  # 埋め草の掃引（**台ごとに**帯へ入れる）
    dotnet run --project BattleSim -c Release 0 ward run        # 段B（V0 素体 / Burst / **Burst 預かりのみ** / Drip / **Drip 預かりのみ** × 台5つ）
    dotnet run --project BattleSim -c Release 0 ward sweep [percent]  # 段C（`Threshold` と `Drip` ／ `percent` で `Percent`）
    dotnet run --project BattleSim -c Release 0 ward check [balance.md]  # 自己検査（(a)〜(g)。**収支が閉じるか**）
    dotnet run --project BattleSim -c Release 0 wardcost [モード] # 預かりの代金を付け替える（第154期・**採否はポンの判断待ち**）。本体は `Modes/Wardcost.cs`
    dotnet run --project BattleSim -c Release 0 wardcost phase0 # 変換器を実装から数え直す（`Burden` の変換器 ／ `Laden` が無料になる駒 ／ 段の並び）
    dotnet run --project BattleSim -c Release 0 wardcost scan [probe]  # 台の下見（素体版が 40〜95% か）／`probe` は埋め草の掃引
    dotnet run --project BattleSim -c Release 0 wardcost run    # 段B（V0 素体 / **Vp 預かりのみ** / V1 没収 / V2 荷 / V3 重り × 台5つ）
    dotnet run --project BattleSim -c Release 0 wardcost sweep  # 段B'（`BurdenPercent` 25/50/75 と `LadenPer` 5/10/20）
    dotnet run --project BattleSim -c Release 0 wardcost band   # 段C（`Percent` と `Threshold` を同率で下げる。**返却率は保たれない**）
    dotnet run --project BattleSim -c Release 0 wardcost check [balance.md]  # 自己検査（(a)〜(h)。**(d) は第153期の値の再現**）
    dotnet run --project BattleSim -c Release 0 toll [モード]     # 贖いのアガ（第155期・**測って採用しなかった**）。本体は `Modes/Toll.cs`
    dotnet run --project BattleSim -c Release 0 toll phase0     # 前提を実装から引き直す（中央値 ／ 肩代わり ／ 標的選択 ／ 帳簿 ／ 過去の同型）
    dotnet run --project BattleSim -c Release 0 toll scan [probe|probevp]  # 台の下見（`probe` は V0 で帯へ／**`probevp` は Vp で帯へ**）
    dotnet run --project BattleSim -c Release 0 toll run        # 段B（V0 素体 / Vp 前借りのみ / V1 Single / V2 All × 台5つ）
    dotnet run --project BattleSim -c Release 0 toll cost       # 段B' 決着T のはしご（**代金の分母を `Vp` で帯に入れる**）
    dotnet run --project BattleSim -c Release 0 toll contract   # 追補: 契約枠の検証（**`Vp` が `Contracts = 1` で壊れていないか**）
    dotnet run --project BattleSim -c Release 0 toll sweep [contract|advance]  # 段C（`Threshold` / `Contracts` / `Advance`）
    dotnet run --project BattleSim -c Release 0 toll check [balance.md]  # 自己検査（(a)〜(j)。**収支が閉じるか**）
    dotnet run --project BattleSim -c Release 0 stage [モード]    # ステージ単位で駒を測る（第157期・**器具の期**）。本体は `Modes/Stage.cs`
    dotnet run --project BattleSim -c Release 0 stage phase0    # 前提を実装から引き直す（列 ／ 版 ／ 線 ／ 素体 ／ **予測を先に書く**）。戦闘0回
    dotnet run --project BattleSim -c Release 0 stage scan ["列名"]  # 段1 台の帯（列3本 × 版13版 × 61行。31 秒）
    dotnet run --project BattleSim -c Release 0 stage run ["列 版"]  # 段2 `ablate` の会戦版（**会戦帰属 − 単発帰属**。既定は `順路5 RFull`）
    dotnet run --project BattleSim -c Release 0 stage life ["列 版" 駒Id...]  # 段3 寿命の帳簿（既定は nono・vel・rica・gald。**`verbose: true`**）
    dotnet run --project BattleSim -c Release 0 stage perm [版のカンマ区切り]  # **第159期** 段A 5波の全120順列 × 版（既定 R0,BCarry・145 秒）
    dotnet run --project BattleSim -c Release 0 stage permsd [版のカンマ区切り]  # **第159期** 段A' **帰属SD そのもの**で 240 点（822 秒・ρ は測らない）
    dotnet run --project BattleSim -c Release 0 stage obj phase0  # **第162期** 段0 Q0-2/3/5（`EngagementResult` から取れる量・戦闘0回）
    dotnet run --project BattleSim -c Release 0 stage obj floor   # **第162期** 段0 Q0-4 床と天井（61 行ぶんだけ・**`ablate` を回す前**・2.3 秒）
    dotnet run --project BattleSim -c Release 0 stage obj ["列 版,..."]  # **第162期** 段A/B/C 目的変数4つ（突破度／生存枚数／残HP割合／**与えた総害**）を**1回の走行から同時に**取る
                                                                 # 既定は `順路5 R0,順路5 BCarry,地点3 R0,地点3 BCarry`（30.6 秒）。
                                                                 # **線3 は `順路5` と `地点3` の<u>両方</u>で線1・線2 を要求する**（列長の交絡を切る）
    dotnet run --project BattleSim -c Release 0 stage cross phase0  # **第163期** 前提（列 / 版 / 順位付けの規則 / 走行の見積り。**戦镘0回**）
    dotnet run --project BattleSim -c Release 0 stage cross ["列のカンマ区切り"]  # **第163期** 本体 —— **相手（列）が変わると駒の序列は入れ替わるか**
                                                                 # 既定は 12 列 × 版2（R0 / BCarry）× 目的変数 `与えた総害`（125 秒）。
                                                                 # **ρ は使わない。単発側は1回も回さない**——比べるのは列どうしで、
                                                                 # **対照は seed 帯 12 本**（`順路5 × BCarry` を固定して seed 0..2399 を 200 ずつ）。
                                                                 # **帯の本数は列の本数に揃える**（順位レンジは群の数が多いほど大きく出る・R245）
    dotnet run --project BattleSim -c Release 0 stage catalog phase0  # **第164期** 前提（持っている量 / 線 / `checkup` の読み口。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 stage catalog ["列のカンマ区切り"]  # **第164期** 52枚の送り先カタログと列の型
                                                                 # **走行は `stage cross` と同じ 35 点**（12 列 × 版2 ＋ 帯 12 本・153 秒）で、
                                                                 # **同じ帰属から別の集計を作るだけ**——列どうしの相関行列 ／ 型（単連結 r >= 0.70）／
                                                                 # 52 枚の3群（化ける / どこでも同じ / ノイズ）／ `checkup`（第152期）との4象限。
                                                                 # **型は1個に潰れた**（R248）ので、送り先は**連続量**
                                                                 # （重い波が列の何番目に来るかの平均）で書く
    dotnet run --project BattleSim -c Release 0 stage short phase0  # **第165期** 前提（w の単調性 / `P12`≡`地点2` / 走行の見積り / 作戦マップの持ち越し。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 stage short          # **第165期** 短い列の対 —— **中身が同じで並びだけ逆**の 40 列
                                                                 # 長さ2 が 20・長さ3 が 20（5波から 2/3 を選ぶ 10 組 × 2 順）× 版2 ＋
                                                                 # 対照は**長さごとに** seed 帯 12 本の**隣り合う 6 対**（R245。12 群のレンジと比べない）。
                                                                 # **向きは波の番号順ではなく w の順**（w が単調でない＝第三波 < 第二波・Q0-1）。
                                                                 # 114 点・377 秒。**本丸は長さ3 で ○**（線1 5.25 / 5.00・線2 2/3 体）
    dotnet run --project BattleSim -c Release 0 stage catalog seeds=800  # **第165期 部B** seed だけ 4 倍にして読み直す
                                                                 # （**既定 200 は第164期と1ビットも違わない**。seed を増やした版は R0 だけを回す）
    dotnet run --project BattleSim -c Release 0 stage rho ["列 版,列 版,..."]  # **第158期** 段B 目的変数を ρ に（**点の指定は完全一致**。列は `P12345` の順列名も可）
                                                                 # **第161期に線を引き直した**——線1 は `ρ(絞) ≤ 0.75`・
                                                                 # 線2 は **会戦の帰属SD ÷ 単発の帰属SD ≥ 0.80**（旧 `帰属SD ÷ 列長 ≥ 0.162` は参考へ降ろした）
    dotnet run --project BattleSim -c Release 0 stage rhocarry ["列 版,版"]  # **第158期** 段C 入場時の実効攻撃力の上乗せ（`CurrentAttack − Def.Attack`）
    dotnet run --project BattleSim -c Release 0 stage map phase0  # **第166期** 検証用マップ 1-1（`Modes/StageMap.cs`）。前提を実装から引き直す（戦闘0回）
    dotnet run --project BattleSim -c Release 0 stage map rank    # Q0-1 / Q0-2（2 本の道での 5 枚の順位を引き直す）
    dotnet run --project BattleSim -c Release 0 stage map pick    # Q0-2 が落ちたときの列の選び直し（第一波を含まない長さ2 の 12 本）
    dotnet run --project BattleSim -c Release 0 stage map seats   # 席だけ（**道に依らない規則**＝4 部隊への単発勝率の合計）
    dotnet run --project BattleSim -c Release 0 stage map [b]     # 段A 本体（正 対 逆 × seed 帯2本。`b` で埋め草を第2候補に）
    dotnet run --project BattleSim -c Release 0 stage map sweep   # 追補: 拠点の手当て（`BaseRecover`）の掃引。**6 版すべて同値**
    dotnet run --project BattleSim -c Release 0 stage map diag    # 追補: 床の原因の切り分け（隊×敵の単発勝率／**負け方の内訳**／道1本の踏破）
    dotnet run --project BattleSim -c Release 0 stage band phase0  # **第167期** 道中の回復（`Modes/StageMap.cs`）。前提を実装から引き直す（戦闘は下見のぶんだけ）
    dotnet run --project BattleSim -c Release 0 stage band         # 本体 —— 5 回復量（0/25/50/75/100）× 2 割り当て × seed 帯2本。
                                                                 # **隊は `compare` の行そのまま**（第166期 F1 の直し）＋ **控えの第3隊**（F2 の直し）。
                                                                 # 敵も駒も1体も作らない。24 点・約 4 秒
    dotnet run --project BattleSim -c Release 0 stage band b       # 第3隊を第2候補にして確かめる（依存変数）
    dotnet run --project BattleSim -c Release 0 stage scout phase0  # **第168期** 斥候級（`Modes/StageScout.cs`）。前提を実装から引き直す（戦闘は見積りのぶんだけ）
    dotnet run --project BattleSim -c Release 0 stage scout a       # 部A 体数の曲線 —— 既存の第二〜五波から駒を抜くだけの 4 形
                                                                 # （M5 全席 ／ S4 後1 抜き ／ S3r 前1前3中央 ／ S3n 前1前3後3）× 4 波 ＋ 第一波 ＝ 17 編成 ×
                                                                 # `compare` 61 行 × seed 200。**新しい敵の定義は1体も作らない**（12 秒）
    dotnet run --project BattleSim -c Release 0 stage scout b ["北/南,..."]  # 部B マップを「斥候 → 主力」で（既定は S3n/S3r,S3n,S3r,S4）。
                                                                 # 形は `北/南`（スラッシュ無しは両方の道に同じ形）。**16 通りの全格子でも 29 秒**
    dotnet run --project BattleSim -c Release 0 stage scout check   # 自己検査（(b)(b')(d)(f)）
    dotnet run --project BattleSim -c Release 0 stage hane ["駒Idのカンマ区切り"]  # **第172期 部C**（`Modes/StageHane.cs`）
                                                                 # **かき回し隊の 後3 の1枠だけ**を振る
                                                                 # （対照 ＝ 突き返しのハネ ／ 素体 ／ 控えの駒 6 枚）。
                                                                 # 台は第168期 部B の通った1点そのまま
                                                                 # （`S4/S4` × 回復 50% × 正 × seed 800）で、
                                                                 # **敵も道も隊も1つも作らない**。**線は置かない**
                                                                 # （採否ではなくハネの転生の材料）。
                                                                 # 自己検査 (f) ＝ 対照が第169期の 95.6% / 38.0% と一致すること
    dotnet run --project BattleSim -c Release 0 stage check [balance.md]  # 自己検査（(a)〜(g)）
    dotnet run --project BattleSim -c Release 0 rebirth [モード]  # B群の転生（第178期・熾のホタ／逆しまのウツ）。本体は `Modes/Rebirth.cs`
    dotnet run --project BattleSim -c Release 0 mudo [モード]     # 泥人形ムドの手直し（第181期・床＋泥散りの発火口）。本体は `Modes/Mudo.cs`
    dotnet run --project BattleSim -c Release 0 mudo phase0      # Q0-1〜Q0-5 を実装から引き直す（**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 mudo run         # R0〜R3 の4版（**線は置かない**）＋ 診断台 ＋ 勝ち方
    dotnet run --project BattleSim -c Release 0 mudo ledger      # 帳簿（1発の値・床が効いた発・泥・**波ごとの泥と暴発**）
    dotnet run --project BattleSim -c Release 0 mudo check       # 自己検査（(a)〜(g)。**ムド非在席 53 行 0 件差分**）
    dotnet run --project BattleSim -c Release 0 mudohex [モード]  # ムドの呪いを既定でオン（第182期）。本体は `Modes/MudoHex.cs`
    dotnet run --project BattleSim -c Release 0 mudohex phase0   # Q0-1〜Q0-5（Q0-3 だけ `CurseRule(true, 0)` で戦闘を回す）
    dotnet run --project BattleSim -c Release 0 mudohex run      # H0〜H3（呪い × 上乗せ 5/10。**線は置かない**）＋ 診断台 ＋ 勝ち方 ＋ (G2)
    dotnet run --project BattleSim -c Release 0 mudohex ledger   # 帳簿（呪われた敵・共有の出どころ・味方への共有・格差）
    dotnet run --project BattleSim -c Release 0 mudohex check [balance.md]  # 自己検査（(a)〜(f)。**ムド非在席 64 行 0 件差分**・H0 が採用前の balance と一致）
    dotnet run --project BattleSim -c Release 0 rebirth3 [モード] # B群の転生 最後の2枚（第183期・ヴェル／ラウ）。本体は `Modes/Rebirth3.cs`
    dotnet run --project BattleSim -c Release 0 rebirth3 phase0  # Q0-1〜Q0-7 を実装から引き直す（在席・同席・隣・`Actions` の読み手・最大HPの経路）
    dotnet run --project BattleSim -c Release 0 rebirth3 run     # 1枚ずつの対照・**漏れなし（`yP`）**・(G2)・勝ち方・全体の指標（45 秒）
    dotnet run --project BattleSim -c Release 0 rebirth3 ledger  # 縫い（相手の内訳・縫い跡・封じ・蘇生の前後）と うつし・漏れ（受け手・ヴィオが吸った分）
    dotnet run --project BattleSim -c Release 0 rebirth3 check [採用前のbalance.md]  # 自己検査（(a)〜(g)。**55 行 0 件差分**・旧に戻すと採用前と 0 セル）
    dotnet run --project BattleSim -c Release 0 mark184 [モード]  # 標の軸（第184期・ヒサ／ザン／敵の標 +50%）。本体は `Modes/Mark184.cs`
    dotnet run --project BattleSim -c Release 0 mark184 phase0   # Q0-1〜Q0-8（書き手の陣営・`ApplyDamage` の段の並びを本文の位置から・移動の読み手をリフレクションで）
    dotnet run --project BattleSim -c Release 0 mark184 run      # 対照8版（旧／§1 だけ／§1＋ヒサ／§1＋ザン／新／新・§1 なし／逃げない／返り血なし）・(G2)・勝ち方・指標（13 秒）
    dotnet run --project BattleSim -c Release 0 mark184 ledger   # 帳簿（§1 の出どころ・ヒサの付け替えと逃げ・ザンの与害 ÷ 他のアタッカー）
    dotnet run --project BattleSim -c Release 0 mark184 bench    # 診断台（ヒサ×ムド×ザン×トメ・2席）と1戦のログ
    dotnet run --project BattleSim -c Release 0 mark184 strip    # ソラがヒサの守りの標を剥がす率（ポンの追加の問い）
    dotnet run --project BattleSim -c Release 0 mark184 check [採用前のbalance.md]  # 自己検査（(a)〜(e)。**58 行 0 件差分**・旧に戻すと採用前と 0 セル）
    dotnet run --project BattleSim -c Release 0 rebirtha2 [モード] # A群の転生 3〜5枚目（第185期・クグ／シガ／バン）。本体は `Modes/RebirthA2.cs`
    dotnet run --project BattleSim -c Release 0 rebirtha2 phase0  # Q0-1〜Q0-9（在席と同席・専用キーの読み手・標的選択と ApplyDamage の段の並び・SwapSlots の呼び出し口）
    dotnet run --project BattleSim -c Release 0 rebirtha2 run     # 1枚ずつの対照・3枚・`yP`（据えた足なし）・(G2)・勝ち方・**動けない敵の数の分布**
    dotnet run --project BattleSim -c Release 0 rebirtha2 ledger  # 帳簿（組み付き・見せしめ・踏みしめ＋範囲の盾＋空振り）
    dotnet run --project BattleSim -c Release 0 rebirtha2 bench   # 診断台（クグ×シガ／シガ×ガン×2／バン×バサ）と1戦のログ
    dotnet run --project BattleSim -c Release 0 rebirtha2 check [採用前のbalance.md]  # 自己検査（(a)〜(f)。**65 行 0 件差分**・組み付きの帳簿が両側で一致）
    dotnet run --project BattleSim -c Release 0 sora186 [モード]  # 逸らしのソラ（第186期・半分を逸らす）。本体は `Modes/Sora186.cs` / `Sora186.Run.cs`
    dotnet run --project BattleSim -c Release 0 sora186 phase0   # Q0-1 在席・敵の単体攻撃の数（**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 sora186 run      # 旧ソラ 対 新ソラ × 73 行・ソラの生存T と死亡率・(G2)・勝ち方・全体の指標
    dotnet run --project BattleSim -c Release 0 sora186 ledger   # 帳簿（逸らした回数と量・**殴った本人へ**・§1・倒した数・**ソラが何で削られ何で倒れたか**・波別）
    dotnet run --project BattleSim -c Release 0 sora186 bench    # 診断台（ヒサ×ソラ×ザン・ソラ中央／ヒサなしの対照）と1戦のログ
    dotnet run --project BattleSim -c Release 0 sora186 check [採用前のbalance.md]  # 自己検査（(a)〜(d)。**55 行 0 件差分**・§1 を敵が入れていない）
    dotnet run --project BattleSim -c Release 0 sora186 thrust   # **追補**: 逸らし先の内訳（指差した敵／ほかの標持ち／補助）と突きの威力の分布（新 と 素の倍率）。本体は `Sora186.Add.cs`
    dotnet run --project BattleSim -c Release 0 sora186 carry    # **追補**: ハイパーキャリーの診断台（ソラ×ガン×ガルド＋ヒサ／ヒサ → ノミ）
    dotnet run --project BattleSim -c Release 0 sora186 seat     # **追補**: `逸らし (ソラ×カド)` の席替えを帯B（seed 200..599・閾値 +5.0pt）で追試
    dotnet run --project BattleSim -c Release 0 escale [モード]  # 敵の難易度のつまみ（第187期・**S1 = 115/115 を採用**）。本体は `Modes/EnemyScale.cs` / `EnemyScale.Run.cs`
    dotnet run --project BattleSim -c Release 0 escale phase0    # `docs/balance.md` を行名で読む数え物（セルの分布・転生した駒の在席・敵の駒と倍率後の攻撃力。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 escale run [採用前のbalance.md]  # 7 版（S0〜S4・H3・A3）× `compare` 61 行 ＋ 診断台4つ（33 秒）。**S0 は採用前の表を渡して回帰を取る**
    dotnet run --project BattleSim -c Release 0 escale fine      # 参考の 5% 刻み 100〜130（**採否には使わない**）
    dotnet run --project BattleSim -c Release 0 kata [モード]     # 触媒のカタ（第188期・起爆）。本体は `Modes/Kata.cs`
    dotnet run --project BattleSim -c Release 0 kata phase0      # Q0-1（ナタの行・軸の駒の在席・毒と燃焼の書き手の同席。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 kata run         # 診断台3つ × 素体／カタ／逆流なし ＋ 起爆の帳簿 ＋ 味方の死・層の最大・残存・全滅勝ち（5 秒）
    dotnet run --project BattleSim -c Release 0 kata rows        # 表E（事後）: compare の毒・燃焼の 27 行で書き手以外の1枚をカタに替える
    dotnet run --project BattleSim -c Release 0 kata check [採用前のbalance.md]  # 自己検査（(a)〜(f)。**305 セル 0 件**・逆流なしは味方に 0・乱数なし）
                                                                 # **第214期から旧カタは `UnitCatalog.KataOld`**（`kata` / `beni` / `mio` / `debuff` の診断はそちらを引く）
    dotnet run --project BattleSim -c Release 0 shock [モード]    # 感電と雷のカタ（第214期）。本体は `Modes/Shock.cs` / `Shock.Run.cs` / `Shock.Check.cs`
    dotnet run --project BattleSim -c Release 0 shock phase0     # Q0-2〜Q0-7（敵の隣接・数える状態異常 16 本・撃破の読み手・台の枠の選定）
    dotnet run --project BattleSim -c Release 0 shock run        # 表A〜E ＋ 表E'（4台 × X字／P2 × K1/K2/K1−/K0・席は K1 で 120 通り総当たり・27 秒）
    dotnet run --project BattleSim -c Release 0 shock check      # 自己検査（verbose の有無・同じ駒の二重放電・雷で起爆しない・破片で起爆しない・K1 の刻みで起爆しない ほか）
    dotnet run --project BattleSim -c Release 0 shockdigest k0|aka  # 台本の指紋（旧カタの台／ススの台）。**第213期の worktree にも同じファイルを置いて回して突き合わせる**
    dotnet run --project BattleSim -c Release 0 shock run215     # 第215期: 雷の跳ね先 T0 / T1 / T1′（表A・B・C・E'・E''。台と席は第214期のまま・20 秒）
    dotnet run --project BattleSim -c Release 0 shock check215   # 第215期の自己検査（`ThunderTrait.Pick` を盤の外で組んだ駒で直に呼ぶ ほか）
    dotnet run --project BattleSim -c Release 0 shock phase216   # 第216期 Q0-1〜Q0-5（毒の寿命・開戦の順・痺れの付き方・台の現状。本体は `Modes/Shock.P216.cs`）
    dotnet run --project BattleSim -c Release 0 shock run216     # 第216期 表A〜F（台A・B・C × O0〜O4 ／ S0〜S3 × 倍率 115・150・15 秒。本体は `Modes/Shock.R216.cs`）
    dotnet run --project BattleSim -c Release 0 shock run216 g   # 第216期 表G（ベニ・ミオ・カタ ＋ 2枠の 15 通り × 陣形2 × 現行／候補 × 倍率2・35 秒）
    dotnet run --project BattleSim -c Release 0 shock check216   # 第216期の自己検査（verbose・撒きは1戦に1回・倒れた駒に痺れなし・S1 は1体・台本の並び）
    dotnet run --project BattleSim -c Release 0 shockdigest t216 # 第216期の台の台本の指紋（O0・S0 が第215期と一致すること）
    dotnet run --project BattleSim -c Release 0 whip [モード]     # 電気鞭のシガ（第217期・版 G0〜G3H ＋ 参考 G3K）。本体は `Modes/Whip.cs` / `Whip.Run.cs` / `Whip.Check.cs`
    dotnet run --project BattleSim -c Release 0 whip phase0      # Q0-1〜Q0-6（見せしめの優先の段・追い打ちと2倍の違い・電気鞭の判定の時点・G0 の席で追い打ちの内訳）
    dotnet run --project BattleSim -c Release 0 whip run         # 表A〜E（W1〜W3 × 席115（指示書）／席150（参考）× 版 × 倍率 115・150 ＋ W4 ＝ compare のシガの2行・18 秒）
    dotnet run --project BattleSim -c Release 0 whip check       # 自己検査（verbose・悲鳴は1手番に1回・巻き込みで怖気づかない・電気鞭の後に感電 0・放電しない・G3H・台本）
    dotnet run --project BattleSim -c Release 0 whip log "W1 X字 G3 2 0 150"  # 1戦のログ（台 陣形 版 波（0始まり） seed 倍率）
    dotnet run --project BattleSim -c Release 0 shockdigest w217 # 第217期の台の台本の指紋（G0＝今のシガが実装の前後で一致すること）
    dotnet run --project BattleSim -c Release 0 mire [モード]     # 澱みのミオの版（第218期・M1〜M5）。本体は `Modes/Mire.cs` / `Mire.Run.cs` / `Mire.Check.cs`
    dotnet run --project BattleSim -c Release 0 mire phase0      # Q0-1〜Q0-6（感電がミオの番まで残るか・ミオより遅い敵・与ダメの窓口・失速の実測・M0 の仮の席）
    dotnet run --project BattleSim -c Release 0 mire run         # 表A〜F（M台1〜M台4 × X字／P2 ＋ ポンの席 ＋ M台5 × 版7 × 倍率 115・150・16 秒）。席は M4 × 倍率 150 で総当たり
    dotnet run --project BattleSim -c Release 0 mire check       # 自己検査（verbose・叩きつけは1手番に1回・通電の条件と宛先・味方の与ダメ・上限・運び・移り・台本 ＝ 帳簿）
    dotnet run --project BattleSim -c Release 0 mire log "M台2 X字|M2|1|3|150"  # 1戦のログ（台名の部分一致|版|波（0始まり）|seed|倍率）
    dotnet run --project BattleSim -c Release 0 shockdigest m218 # 第218期の台の台本の指紋（M0＝第194期のミオが実装の前後で一致すること・第219期から `MireDiag.VerOf("M0")` を引く）
    dotnet run --project BattleSim -c Release 0 shockdigest m219 cat|m5  # 第219期: 規定のミオ（cat）と第218期の診断の版 M5（m5・第218期の worktree で回す）の台本が一致すること（第220期の追記で規定に爆発が入ったので、今は一致しない）
    dotnet run --project BattleSim -c Release 0 scorch [モード]  # 燃焼の脆さ（第219期・F0〜F4）。本体は `Modes/Scorch.cs` / `Scorch.Run.cs` / `Scorch.Check.cs`
    dotnet run --project BattleSim -c Release 0 scorch phase0    # Q0-1〜Q0-6（被ダメの口・反転の口・燃焼の在り方・燃焼を読む札・台と天井）
    dotnet run --project BattleSim -c Release 0 scorch run [a|b|p5|yoke]  # 表A（compare × F0〜F4）・表B〜E（台）・P5（第二波の1ターン目）・yoke（第四波の読み）・26 秒
    dotnet run --project BattleSim -c Release 0 scorch check     # 自己検査（盤面を直に組んで1発ずつ・燃焼の付かない戦・verbose・台本の欄）
    dotnet run --project BattleSim -c Release 0 burst [モード]   # 澱みが爆ぜる（第220期・B0〜B2x）。本体は `Modes/Burst.cs` / `Burst.Run.cs` / `Burst.Check.cs`
    dotnet run --project BattleSim -c Release 0 burst phase0     # Q0-1〜Q0-6（倒れた瞬間の毒・印・隣・ラウ・仮の席と天井）
    dotnet run --project BattleSim -c Release 0 burst run        # `compare` 61 行 × 版 ＋ 表A〜F（台 R1〜R5 × X字 / P2 × 倍率 115・150・200・24 秒）
    dotnet run --project BattleSim -c Release 0 burst check      # 自己検査（盤面を直に組んで・印の駒が倒れない戦・verbose・台本の爆発）
    dotnet run --project BattleSim -c Release 0 nine [モード]     # 9体の検証波（第221期・敵専用の9枠）。本体は `Modes/Nine.cs` / `Nine.Run.cs` / `Nine.Check.cs`
    dotnet run --project BattleSim -c Release 0 nine phase0      # 検証の波・9マスの表・行の群（**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 nine run [a|b]   # 表A・C・D（61 行 × 検証の3波 ＋ 第一波）・表B（雷の台 × 倍率 115・150）・12 秒
    dotnet run --project BattleSim -c Release 0 nine check       # 自己検査（新しい入口が5体の波で既存と一致・プレイヤーから届かない・9席・前列の規則・貫きが 7／8 に当たらない・完走）
    dotnet run --project BattleSim -c Release 0 drift [モード]    # 移動軸の加速（第222期・シオに手番／ヨミに薙ぎ・版 V0〜V3b）。本体は `Modes/Drift.cs` / `Drift.P0.cs` / `Drift.Run.cs` / `Drift.Check.cs`
    dotnet run --project BattleSim -c Release 0 drift phase0     # Q0-1 移動の供給（V0）／ Q0-2 後ろ側の隣の表 ／ Q0-3 移動を読む札 ／ Q0-5 台
    dotnet run --project BattleSim -c Release 0 drift run        # 表A〜E（台 D1〜D4 × 本編の第2〜5波 ＋ 九/新兵・九/農兵 × 版 × 敵 115/115・150/115・約 6 秒）。D4 は V3 × 九の波 × 150/115 × seed 1000..1049 の 120 通りで選ぶ
    dotnet run --project BattleSim -c Release 0 drift check      # 自己検査（盤面を直に組んで1手番・閾値の前後・30,000 戦で verbose 非依存と台本の並び）
    dotnet run --project BattleSim -c Release 0 sero [モード]     # 逃げ上手のセロ（第223期・版 E0〜E2 ＋ 参考 E1−）。本体は `Modes/Sero.cs` / `Sero.P0.cs` / `Sero.Run.cs` / `Sero.Check.cs`
    dotnet run --project BattleSim -c Release 0 sero phase0      # Q0-1〜Q0-6（E0 だけで回る・移動の供給と回避の機会・隣の数・S2 の5枚目の規則）
    dotnet run --project BattleSim -c Release 0 sero run         # 表A〜F（S1 ポン／選・S2・S3・S3 中央（参考）・S4 compare の12行 × 5波 × 115/115・150/115 × 版4・12 秒）
    dotnet run --project BattleSim -c Release 0 sero check       # 自己検査（盤面を直に組んで・15,000 戦で verbose 非依存と台本の並び・34 項目）
    dotnet run --project BattleSim -c Release 0 shockdigest e223 # 第223期の台（E0＝今のセロの台本が実装の前後で一致すること）
    dotnet run --project BattleSim -c Release 0 seroshio [モード] # セロの火力を移動に寄せる／シオの回復量（第224期・版 F0〜F3 ／ H0〜H2）。本体は `Modes/SeroShio.cs` / `SeroShio.P0.cs` / `SeroShio.Run.cs` / `SeroShio.Check.cs`
    dotnet run --project BattleSim -c Release 0 seroshio phase0  # Q0-1 シオの回復（移り木を動かした駒で割る・溢れ）／ Q0-2 リリ・ツギの compare の行 ／ Q0-3 セロが動かされた回数とターン（5 秒）
    dotnet run --project BattleSim -c Release 0 seroshio run     # 表A〜E（S1 ポン・S2 ネル・S4 compare の12行・K-シオ／リリ／ツギ × 5波 × 115/115・150/115・14 秒）
    dotnet run --project BattleSim -c Release 0 seroshio check   # 自己検査（段・動かされるたびの +2・7 本・移り木の 20%・手当て・verbose・台本・37 項目）
    dotnet run --project BattleSim -c Release 0 retreat seats     # 第225期 前段: compare のセロの行の席（帯A で線 → 帯B で追試・84 秒）。本体は `Modes/Retreat*.cs`
    dotnet run --project BattleSim -c Release 0 retreat phase0    # Q0-1 移動の累計 ／ Q0-2 4割を切る被弾と後ろ側 ／ Q0-4 カドの身代わりと巻き込み（J0・6 秒）
    dotnet run --project BattleSim -c Release 0 retreat run       # 表A〜F（M-ハネ・M-カド・参考ガルド × J0〜J4 × 6 波 × 200/115・150/115・115/115）＋ 移り木を外した J1′・J3′（6 秒）
    dotnet run --project BattleSim -c Release 0 retreat check     # 自己検査（盤面を直に組んで・verbose 非依存 6,000 戦・台本の `Retreat` / `ShioStage`・46 項目）
    dotnet run --project BattleSim -c Release 0 decoy phase0      # 第226期 Q0-1〜Q0-8（K0 だけで回る・介入の順・セロの列・敵の移動の累計と出どころ・止まり続け）。本体は `Modes/Decoy*.cs`
    dotnet run --project BattleSim -c Release 0 decoy run         # 表A〜F（M-ハネ 4 台 × K0〜K4・K3s・K4s × 6 波 × 200/200・200/115・115/115 ＋ 参考の雷・9 秒）。席は版 × 九/新兵 × 200/200 × seed 1000..1099 の総当たり
    dotnet run --project BattleSim -c Release 0 decoy check       # 自己検査（盤面を直に組んで・verbose 非依存 4,320 戦・台本の Decoy / Disarray / DisarrayStage / Squall・37 項目）
    dotnet run --project BattleSim -c Release 0 shockdigest k226 # 第226期の台（K0＝前段の規定の台本が実装の前後で一致すること）
    dotnet run --project BattleSim -c Release 0 lastdodge phase0  # 第227期 Q0-1 一撃死の実数 ／ Q0-2 倒れ方の残り（L0 だけ・3 秒）。本体は `Modes/LastDodge*.cs`
    dotnet run --project BattleSim -c Release 0 lastdodge run     # 表A〜D（M-ハネ 総当たりの1位／セロ前列の1位（版ごと）／225の席 × L0〜L3 × 6 波 × 200/200・200/115・115/115 ＋ 参考の雷・17 秒）
    dotnet run --project BattleSim -c Release 0 lastdodge check   # 自己検査（盤面を直に組んで・逃げ足が発動しない戦は L0 と一致・verbose 非依存・台本の LastDodge・26 項目）
    dotnet run --project BattleSim -c Release 0 shockdigest l227 # 第227期の台（L0＝前段の規定の台本が実装の前後で一致すること）
    dotnet run --project BattleSim -c Release 0 spring phase0     # 第228期 Q0-1 経路の並べ替え ／ Q0-4 ハネの被弾 ／ Q0-5 止まり続け（H0 だけ・1 秒）。本体は `Modes/Spring*.cs`
    dotnet run --project BattleSim -c Release 0 spring run        # 表A〜F（M-ハネ H3 の総当たりの1位／227 L2 の席 ＋ compare のハネの行 × H0〜H3w × 6 波 × 200/200・200/115・115/115 ＋ 参考の雷・6 秒）
    dotnet run --project BattleSim -c Release 0 spring check      # 自己検査（盤面を直に組んで並べ替え・混乱・弾き返しの回数と粛・verbose 非依存・台本の Blast / Spring・33 項目）
    dotnet run --project BattleSim -c Release 0 shockdigest h228 # 第228期の台（H0＝前段の規定の台本が実装の前後で一致すること）
    dotnet run --project BattleSim -c Release 0 gale phase0       # 第229期 Q0-1 転倒の出どころ ／ Q0-2 前列の規則 ／ Q0-3 介入の一覧 ／ Q0-4 追い風の実数 ／ Q0-5 緊急退避との重なり（G0 だけ・6 秒）。本体は `Modes/Gale*.cs`
    dotnet run --project BattleSim -c Release 0 gale run          # 表A〜E（M-ハネ G4 の総当たりの1位／228 H3 の席 × G0〜G4 × 6 波 × 200/200・200/115・115/115 ＋ 参考の雷 ＋ compare 61 行 × G0〜G4・16 秒）
    dotnet run --project BattleSim -c Release 0 gale check        # 自己検査（盤面を直に組んで嵐の段・追い風の条件と4割・転倒の穴の pool と介入・痺れ・verbose 非依存・台本の Tailwind / StaggerBreach・42 項目）
    dotnet run --project BattleSim -c Release 0 shockdigest g229 # 第229期の台（G0＝前段の規定の台本が実装の前後で一致すること）
    dotnet run --project BattleSim -c Release 0 cycle phase0      # 第230期 Q0-1 追い風の踏み込み先と攻撃力順の見込み ／ Q0-2 ヨミの撃破と後ろの敵 ／ Q0-4 移り木・手当ての溢れ（W0 だけ・1 秒）。本体は `Modes/Cycle*.cs`
    dotnet run --project BattleSim -c Release 0 cycle run         # 表A〜F（M-ハネ W4 の総当たりの1位／228 H3 の席 × W0〜W4 × 6 波 × 200/200・200/115・115/115 ＋ 参考の雷 ＋ compare 61 行 × W0〜W4・17 秒）
    dotnet run --project BattleSim -c Release 0 cycle check       # 自己検査（盤面を直に組んで追い風の攻撃力順・撃破の衝撃の3通りと1ターン2回・溢れの半分と +15・verbose 非依存・札が働かない戦は1つ前の版と台本一致・27 項目）
    dotnet run --project BattleSim -c Release 0 tune phase0       # 第231期 Q0-1 倒れた一撃の直前の HP ／ Q0-2 ハネの位置と隣の被弾 ／ Q0-3 段2 後のセロの移動 ／ Q0-4 挑発の表示（V0 だけ・1 秒）。本体は `Modes/Tune*.cs`
    dotnet run --project BattleSim -c Release 0 tune run          # 表A〜D（228 の席／VX2 × 九/新兵 × 400/300 で選び直した席 × V0〜VX2 × 6 波 × 400/300・200/200・115/115 ＋ 組み合わせの分解 1000 戦 ＋ 参考の雷・約 10 秒）
    dotnet run --project BattleSim -c Release 0 tune check        # 自己検査（盤面を直に組んで退避の線・隣の弾き返し・移動の追撃・挑発の表示・verbose 非依存・台本の SpringGuard / MoveShot・31 項目）
    dotnet run --project BattleSim -c Release 0 spring2 phase0    # 第232期 Q0-1 取り合い ／ Q0-2 隣の弾き返しの弾けなかった内訳（S0・S1・1 秒）。本体は `Modes/Spring2*.cs`
    dotnet run --project BattleSim -c Release 0 spring2 run       # 表A〜C（M-ハネ 228 × S0〜S2 × 6 波 × 200/200・400/300・115/115 ＋ 1000 戦 ＋ compare のハネの行 ＋ 参考の雷・4 秒）
    dotnet run --project BattleSim -c Release 0 spring2 check     # 自己検査（S2 でハネが動かない・上限の共有・verbose 非依存・台本・8 項目）
    dotnet run --project BattleSim -c Release 0 spring2 run243    # 第243期 S2・①〜⑤ の単独・①②③④・①②③④⑤（M-ハネ 228 × 本編の第2〜5波 ＋ 九/新兵 × 200/200・400/300・4 秒）
    dotnet run --project BattleSim -c Release 0 spring2 adopt243  # 第243期の追記 採用前の規定（HaneR2）対 ＋③⑤（同じ台・4 秒）
    dotnet run --project BattleSim -c Release 0 spring2 check243  # 第243期 自己検査（札の無い版は旧と一致・verbose 非依存・札の発火・9 項目）
    dotnet run --project BattleSim -c Release 0 burnaudit phase0  # 第233期 Q0-1 仕様 ／ Q0-3 台の駒・相方の役割（観測と `Traits.cs` の走査で機械的に分ける）・所要の見積もり・参考の台。本体は `Modes/BurnAudit*.cs`
    dotnet run --project BattleSim -c Release 0 burnaudit pick [TSV] # 段1（B3 1,081 組 ＋ B4 46 組 × 席 120 × seed 1000..1039・4.2 分）を TSV に書く（既定は一時フォルダ）
    dotnet run --project BattleSim -c Release 0 burnaudit run [TSV]  # 段2 ＋ 表A〜F（TSV が無ければ段1 を回し直す・段2 は 6 秒）
    dotnet run --project BattleSim -c Release 0 burnaudit check     # 自己検査（①②③ の帳簿を盤面を直に組んで・verbose 非依存・死因の合計 ＝ 倒れた駒・9 項目）
    dotnet run --project BattleSim -c Release 0 burnaudit log <前1,前3,中央,後1,後3> [seed] [波]  # 1戦のログ（駒 Id・200/200）
    dotnet run --project BattleSim -c Release 0 borgguard phase0  # 第234期 Q0-1/Q0-2 被ダメの段の並び（本文の位置から機械で）／ Q0-3 G0 のボルグ ／ Q0-4 台 ／ Q0-5 過去の実験の grep。本体は `Modes/BorgGuard*.cs`
    dotnet run --project BattleSim -c Release 0 borgguard pick [dir] # 段1（G0〜G4 × 1,081 組 × 席 120 × seed 1000..1039・約 22 分）を版ごとの TSV に書く（既定は一時フォルダ・既にあれば飛ばす）
    dotnet run --project BattleSim -c Release 0 borgguard run [dir]  # 表A〜G（T3・T3′＝シオ・ササ抜き・T3-1 × 版 × 6 波 × 倍率3 × seed 0..199。TSV が無ければ段1 を回す）
    dotnet run --project BattleSim -c Release 0 borgguard check      # 自己検査（着火の条件・半減・刻み・焼け残り・verbose 非依存・台本 ＝ 帳簿・乱数なし・17 項目）
    dotnet run --project BattleSim -c Release 0 borgguard log <版> <前1,前3,中央,後1,後3> [seed] [波] [倍率 0/1/2]  # 1戦のログ
    dotnet run --project BattleSim -c Release 0 borgfront digest [path]  # 第235期 受け入れ 1 の台本の指紋（G0 ／ B・832,574 行・engine を触る前後で cmp）。本体は `Modes/BorgFront*.cs`
    dotnet run --project BattleSim -c Release 0 borgfront phase0     # Q0-1 燃焼ダメージの経路 ／ Q0-2 熾火の免除とベニの反転（実測つき）／ Q0-3 火の回復の経路 ／ Q0-5 台と所要
    dotnet run --project BattleSim -c Release 0 borgfront pick [dir] # 段1（9 版 × T3 1,081 組 ＋ 雷＋ボルグ 44 枚 × 席 120 × seed 40・約 56 分）を版ごとの TSV に（既にあれば飛ばす）
    dotnet run --project BattleSim -c Release 0 borgfront run [dir]  # 段2 ＋ 表A〜R・表H（H1a ／ H1b × 第三波）（146 台 × 6 波 × 倍率3 × seed 0..199・43 秒。TSV が無ければ段1 を回す）
    dotnet run --project BattleSim -c Release 0 borgfront check      # 自己検査（S・O・H1・H1a/b・H2 を盤面を直に組んで・verbose 非依存・死因の分割・台本 ＝ 帳簿・乱数なし・23 項目）
    dotnet run --project BattleSim -c Release 0 borgfront log <版> <前1,前3,中央,後1,後3> [seed] [波] [倍率 0/1/2]  # 1戦のログ（版は G0 / B / BS / BSO / BSOH1 / ALL / ALL-S / ALL-O / ALL-H1 / H1b）
    dotnet run --project BattleSim -c Release 0 fireward digest [path]  # 第238期 受け入れ 1 の台本の指紋（G0 ／ A・875,550 行・engine を触る前後で cmp）。本体は `Modes/FireWard*.cs`
    dotnet run --project BattleSim -c Release 0 fireward phase0     # Q0-1 半減の置き場所 ／ Q0-2 V の3口の順 ／ Q0-3 過去の実験 ／ Q0-4 仮の席で燃える味方と燃焼ダメージ
    dotnet run --project BattleSim -c Release 0 fireward pick [dir] # 段1（10 版 × T3 1,081 組 × 席 120 × seed 40・並びは 200/200 → 400/300 → 落 → 決着T・107 分）を版ごとの TSV に
    dotnet run --project BattleSim -c Release 0 fireward run [dir]  # 段2 ＋ 表A〜H（118 台 × 6 波 × 倍率3 × seed 0..199・同じ席で版を並べる表つき・40 秒。TSV が無ければ段1 を回す）
    dotnet run --project BattleSim -c Release 0 fireward check      # 自己検査（D・V を盤面を直に組んで・verbose 非依存・死因の役ごとの合計・台本 ＝ 帳簿・乱数なし・45 項目）
    dotnet run --project BattleSim -c Release 0 fireward log <版> <前1,前3,中央,後1,後3> [seed] [波] [倍率 0/1/2]  # 1戦のログ（版は G0 / A / AD1 / AD2 / AV1 / AV2 / AD1V1 / AD1V2 / AD2V1 / AD2V2）
    dotnet run --project BattleSim -c Release 0 firescale moved <旧 balance.md>  # 第239期 前段: 規定化（ボルグ A+D2・ヒヨ V1）で動いた行の一覧（受け入れ 1）。本体は `Modes/FireScale*.cs`
    dotnet run --project BattleSim -c Release 0 firescale phase0     # Q0-1 燃焼の書き手・読み手（`Traits.cs` / `BattleEngine.cs` の走査）／ Q0-2 着火 ＝ `StatusGain` burn ／ Q0-3 手番の枠 ／ Q0-4 T3-1 の席 ／ Q0-5 材料（4 秒）
    dotnet run --project BattleSim -c Release 0 firescale run        # 表0・表A〜C（影の火勢 K1/K2/K3・手番の絵・放つ／段／大焚きの発火見込み × 台5 × 波6 × 倍率3 × seed 0..199・verbose・5 秒）
    dotnet run --project BattleSim -c Release 0 firescale check      # 自己検査（影の規則を盤の外で・verbose 非依存・枠 ＝ TurnsTaken・着火 ＝ 帳簿・規定 ＝ 第238期の版・18 項目）
    dotnet run --project BattleSim -c Release 0 firescale digest [path]  # 台本の指紋（手番の枠を止める前後で突き合わせる）
    dotnet run --project BattleSim -c Release 0 firescale log <台> [seed] [波] [倍率 0/1/2]  # 1戦のログ（台は T3 / T3-1 / 雷＋ボルグ / 参考 移動 / 参考 雷）
    dotnet run --project BattleSim -c Release 0 firescale feed0      # 第240期 Phase 0（ヒヨの手番の頭で燃えている味方・切った量/戦・閾値ごとの育つ回数の上限・自火）
    dotnet run --project BattleSim -c Release 0 firescale feed       # 段1（72 組 × T3・T3-1 × 九/新兵 × 倍率3）→ 段2（選んだ組 × 全台・全波・倍率）の表A〜G・F'（5 秒）
    dotnet run --project BattleSim -c Release 0 firescale feedcheck  # 自己検査（保つ・育てる・萎む・余熱を盤の外で・影を数えても台本が同じ・切った量 ＝ 帳簿・14 項目）
    dotnet run --project BattleSim -c Release 0 firescale gift0      # 第241期 Phase 0（開幕の着火の出どころ・周回ごとの燃えている敵と燃えている敵に当たった数・ヒヨの手番と行動順・決着T・1 秒）
    dotnet run --project BattleSim -c Release 0 firescale gift       # 段1（96 組 × T3・T3-1 × 九/新兵 × 倍率3）→ 段2（選んだ組 ＋ 参考 F0 × 全台・全波・倍率）の表A〜I・D'（5 秒）
    dotnet run --project BattleSim -c Release 0 firescale giftcheck  # 自己検査（F1・F2・F3・F4 を盤の外で・影を数えても台本が同じ・F1 ＝ 台本から直に読んだ値・ギフトの条件と相手の順・E1・15 項目）
    dotnet run --project BattleSim -c Release 0 firelevel phase0      # 第242期 Q0-7（R0 の固定席の数え物・4 秒）。本体は `Modes/FireLevel*.cs`
    dotnet run --project BattleSim -c Release 0 firelevel pick [dir] [版]  # 段1（版 R0〜R3g4 × T3 1,081 組 × 席 120 × seed 1000..1039・版ごとに 7〜10 分）を版ごとの TSV に（既にあれば飛ばす）
    dotnet run --project BattleSim -c Release 0 firelevel run [dir]   # 段2 ＋ 表A〜H ＋ `compare` 61 行の版ごとの動き（台4 × 版5 × 波6 × 倍率3 × seed 0..199・verbose・約 1 分。TSV が無ければ段1 を回す）
    dotnet run --project BattleSim -c Release 0 firelevel check       # 自己検査（保つ・燃え広がり・段・萎む・ギフトを盤の外で・5,760 戦の台本と帳簿・R0 の compare ＝ balance.md・35 項目）
    dotnet run --project BattleSim -c Release 0 firelevel log <版> <前1,前3,中央,後1,後3> [seed] [波] [倍率 0/1/2]  # 1戦のログ
    dotnet run --project BattleSim -c Release 0 fireburst phase0      # 第244期 Q0-6（S0 ＝ 規定の駒で §6 の台を数える・2 秒）。本体は `Modes/FireBurst*.cs`
    dotnet run --project BattleSim -c Release 0 fireburst pick [dir] [版]  # 段1（版 S0〜S2R-g4 × T3 1,081 組 × 席 120 × seed 40・版ごとに約 10 分）を版ごとの TSV に（既にあれば飛ばす）
    dotnet run --project BattleSim -c Release 0 fireburst run [dir]   # 段2 ＋ 表A〜J ＋ `compare` 61 行の版ごとの動き（台5 × 版5 × 波6 × 倍率3 × seed 0..199・verbose・23 秒。TSV が無ければ段1 を回す）
    dotnet run --project BattleSim -c Release 0 fireburst check       # 自己検査（上限・比べ方・大技の条件・残り火・呼び火・火の雨 D・乱数を数える `Random` を差し込んで・5,760 戦の台本と帳簿・41 項目）
    dotnet run --project BattleSim -c Release 0 fireburst digest [path]  # S0 の台本の指紋（実装の前のコミットに置いても回る・518,518 行）
    dotnet run --project BattleSim -c Release 0 fireburst log <版> <前1,前3,中央,後1,後3> [seed] [波] [倍率 0/1/2]  # 1戦のログ
    dotnet run --project BattleSim -c Release 0 enemyfire pre          # 第245期 前段（P- ／ P′ ／ 参考 S2R × T3-238 ／ T3-244・6 秒）。本体は `Modes/EnemyFire*.cs`
    dotnet run --project BattleSim -c Release 0 enemyfire phase0       # Q0-6（E0 ＝ 規定の駒の台本から敵の火勢の影を組み直す・1 秒）
    dotnet run --project BattleSim -c Release 0 enemyfire pick [dir] [版]  # 段1（版 E0〜E2 × T3 1,081 組 × 席 120 × seed 40・版ごとに約 7 分）を版ごとの TSV に（既にあれば飛ばす）
    dotnet run --project BattleSim -c Release 0 enemyfire run [dir]    # 段2 ＋ 表A〜F ＋ `compare` 61 行の版ごとの動き（24 秒。TSV が無ければ段1 を回す）
    dotnet run --project BattleSim -c Release 0 enemyfire check        # 自己検査（育つ・萎む・刻みの回数・脆さ・延焼・味方の刻み・乱数・5,760 戦の台本と帳簿・E0 の compare ＝ balance.md・41 項目）
    dotnet run --project BattleSim -c Release 0 enemyfire digest [path]  # E0 の台本の指紋（実装の前のコミットに置いても回る・541,979 行）
    dotnet run --project BattleSim -c Release 0 enemyfire log <版> <前1,前3,中央,後1,後3> [seed] [波] [倍率 0/1/2]  # 1戦のログ
    dotnet run --project BattleSim -c Release 0 firecycle phase0       # 第246期 Q0-4（重い波の決着T）・Q0-5（Q0 で台を数える）・的の波（4 秒）。本体は `Modes/FireCycle*.cs`
    dotnet run --project BattleSim -c Release 0 firecycle pick [dir] [版]  # 段1（版 Q0〜Q2-HP・Q1-選 × T3 1,081 組 × 席 120 × seed 40・版ごとに 8〜14 分）を版ごとの TSV に
    dotnet run --project BattleSim -c Release 0 firecycle run [dir]    # 段2 ＋ 表A〜I ＋ 的の表 F-1〜F-5 ＋ `compare` 61 行の版ごとの動き（35 秒）
    dotnet run --project BattleSim -c Release 0 firecycle check        # 自己検査（相手選び・火の粉・放熱・臨界・大火槍・乱数・13,800 戦の台本と帳簿・的の打ち切り・Q0 の compare ＝ balance.md・42 項目）
    dotnet run --project BattleSim -c Release 0 firecycle digest [path]  # Q0 の台本の指紋（このファイルだけで閉じる・前段の規定化だけのコードにも置ける・550,240 行）
    dotnet run --project BattleSim -c Release 0 firecycle log <版> <前1,前3,中央,後1,後3> [seed] [波 0〜8] [倍率 0/1/2]  # 1戦のログ（波 6 重い ／ 7 的・一 ／ 8 的・九）
    dotnet run --project BattleSim -c Release 0 firetri phase0         # 第247期 Q0-4（段2 火槍・段3 大火槍の台本）・Q0-5（T0 で台を数える・緩い三角・ボルグの火勢・(b) の機会・2 秒）。本体は `Modes/FireTri*.cs`
    dotnet run --project BattleSim -c Release 0 firetri pick [dir] [版]  # 段1（版 T0〜T1-放粉 × T3 1,081 組 × 席 120 × seed 40・版ごとに約 7.5 分）を版ごとの TSV に（既にあれば飛ばす）
    dotnet run --project BattleSim -c Release 0 firetri run [dir]      # 段2 ＋ 表A〜I ＋ `compare` 61 行の版ごとの動き（TSV が無ければ段1 を回す）
    dotnet run --project BattleSim -c Release 0 firetri check          # 自己検査（印・指名・火の粉・(b)・乱数・16,560 戦の台本と帳簿・T0 の compare ＝ balance.md・60 項目）
    dotnet run --project BattleSim -c Release 0 firetri digest [path]  # T0 の台本の指紋（このファイルだけで閉じる・前段の規定化だけのコードにも置ける・535,503 行）
    dotnet run --project BattleSim -c Release 0 firetri log <版> <前1,前3,中央,後1,後3> [seed] [波 0〜8] [倍率 0/1/2]  # 1戦のログ
    dotnet run --project BattleSim -c Release 0 firewrap run           # 第248期 線（§3）＋ 表A〜C（版 U0 ／ U1 ／ U2 × T3-244・T3-238・雷＋ボルグ ＋ 参考2 × 波9 × 倍率3 × seed 0..199・verbose・9 秒）。本体は `Modes/FireWrap*.cs`
    dotnet run --project BattleSim -c Release 0 firewrap check         # 自己検査（指名は火勢4 のときだけ・未満なら印は残る・指名で消える・規定の札・U2 の戦闘で火勢4 未満の指名 0・verbose 非依存・55 項目）
    dotnet run --project BattleSim -c Release 0 firewrap log <版> <前1,前3,中央,後1,後3> [seed] [波 0〜8] [倍率 0/1/2]  # 1戦のログ
    dotnet run --project BattleSim -c Release 0 firefinish phase0         # 第249期 Q0-6（K0 ＝ 規定で台を数える・11 秒）。本体は `Modes/FireFinish*.cs`
    dotnet run --project BattleSim -c Release 0 firefinish pick [dir] [版]  # T3 の段1（K0 と K4 だけ・1,081 組 × 席 120 × seed 40・版ごとに約 8 分）
    dotnet run --project BattleSim -c Release 0 firefinish run [dir]      # 段2 ＋ 表A〜H（台 5 × 版 K0〜K4t × 波 9 × 倍率 3 × seed 0..199・verbose・24 秒）
    dotnet run --project BattleSim -c Release 0 firefinish check          # 自己検査（火の癒し・贔屓・火勢・爆炎・連撃・刻み一撃を盤面を直に組んで・15,120 戦の台本と帳簿・42 項目）
    dotnet run --project BattleSim -c Release 0 firefinish digest [path]  # K0 の台本の指紋（このファイルだけで閉じる・540,620 行）
    dotnet run --project BattleSim -c Release 0 firefinish log <版> <前1,前3,中央,後1,後3> [seed] [波 0〜8] [倍率 0/1/2]  # 1戦のログ
    dotnet run --project BattleSim -c Release 0 fireatk phase0         # 第250期 Q0-1〜Q0-4（L0 で台を数える・札が無くても数える機会・7 秒）。本体は `Modes/FireAtk*.cs`
    dotnet run --project BattleSim -c Release 0 fireatk pick [dir] [版]  # T3 の段1（L0 と L3 だけ・1,081 組 × 席 120 × seed 40・版ごとに約 7 分）
    dotnet run --project BattleSim -c Release 0 fireatk run [dir]      # 段2 ＋ 表A〜G（台 5 × 版 L0〜L3 × 波 9 × 倍率 3 × seed 0..199・verbose・18 秒）
    dotnet run --project BattleSim -c Release 0 fireatk check          # 自己検査（あぶれた火・くべられる火・焼き尽くす ×7・爆炎・独りを盤面を直に組んで・12,960 戦の台本と帳簿・ヒヨが落ちなかった戦は L3 ＝ L2・42 項目）
    dotnet run --project BattleSim -c Release 0 fireatk digest [path]  # L0 の台本の指紋（このファイルだけで閉じる・463,636 行）
    dotnet run --project BattleSim -c Release 0 fireatk log <版> <前1,前3,中央,後1,後3> [seed] [波 0〜8] [倍率 0/1/2]  # 1戦のログ
    dotnet run --project BattleSim -c Release 0 firekindle phase0       # 第252期 Q0-1〜Q0-5（M0 ＝ 規定で台を数える・ボルグが切った被ダメ・火勢4 で来た育ち・5 秒）。本体は `Modes/FireKindle*.cs`
    dotnet run --project BattleSim -c Release 0 firekindle pick [dir] [版]  # T3 の段1（M0 と M1 だけ・1,081 組 × 席 120 × seed 40・版ごとに約 7 分）
    dotnet run --project BattleSim -c Release 0 firekindle run [dir]    # 段2 ＋ 表A〜H（台 5 × 版 M0〜M2 × 波 9 × 倍率 3 × seed 0..199・verbose・20 秒）
    dotnet run --project BattleSim -c Release 0 firekindle check        # 自己検査（札7枚を盤面を直に組んで・11,340 戦の台本と帳簿・B1 の残り・溜め火の倍率・38 項目）
    dotnet run --project BattleSim -c Release 0 firekindle digest [path]  # M0 の台本の指紋（このファイルだけで閉じる・実装の前のコミットにも置ける・430,117 行）
    dotnet run --project BattleSim -c Release 0 firekindle log <版> <前1,前3,中央,後1,後3> [seed] [波 0〜8] [倍率 0/1/2]  # 1戦のログ
    dotnet run --project BattleSim -c Release 0 giftorder phase0       # 第253期 Q0（N0 ／ N1 ／ ref で2体のギフトの並び・爆炎の後の焼き尽くす・線の数字・12 秒）。本体は `Modes/GiftOrder*.cs`（表は `firekindle` の器具を呼ぶ）
    dotnet run --project BattleSim -c Release 0 giftorder run          # 線（§4）＋ 表A〜G（台 3 ＋ 参考 2 × 版 N0〜N2・ref × 波 9 × 倍率 3 × seed 0..199・verbose・16 秒）
    dotnet run --project BattleSim -c Release 0 giftorder check        # 自己検査（盤面を直に組んで QueueGift の並び・1体と2体・渡す火の上げ・乱数 ／ 2,520 戦で N1 と台本一致・ボルグ先・死因の合計・21 項目）
    dotnet run --project BattleSim -c Release 0 giftorder digest <版> [path]  # 版の台本の指紋（`firekindle digest` と同じ形式・N0 は第251期の規定と 430,117 行で一致）
    dotnet run --project BattleSim -c Release 0 giftorder log <版> <前1,前3,中央,後1,後3> [seed] [波 0〜8] [倍率 0/1/2]  # 1戦のログ
    dotnet run --project BattleSim -c Release 0 blazesurge phase0       # 第254期 Q0-1〜Q0-3（V0 で爆炎の瞬間の火勢・ギフトの中の順・台を数える・4 秒）。本体は `Modes/BlazeSurge*.cs`（表A と第252期の表は `firekindle` の器具を呼ぶ）
    dotnet run --project BattleSim -c Release 0 blazesurge run          # 表A〜H（台 3 ＋ 参考 2 × 版 V0 ／ V2 ／ V4 × 波 9 × 倍率 3 × seed 0..199・verbose・1戦を1回だけ回して5つの集計に流す・8 秒）
    dotnet run --project BattleSim -c Release 0 blazesurge check        # 自己検査（盤面を直に組んで上げ2 ／ 上げ満・あぶれた火・対象外・乱数 ／ 3,780 戦で対象・量・独り・verbose・死因の合計・29 項目）
    dotnet run --project BattleSim -c Release 0 blazesurge digest <版> [path]  # 版の台本の指紋（`giftorder digest` と同じ形式・V0 は第253期の規定と 438,164 行で一致）
    dotnet run --project BattleSim -c Release 0 blazesurge log <版> <前1,前3,中央,後1,後3> [seed] [波 0〜8] [倍率 0/1/2]  # 1戦のログ
    dotnet run --project BattleSim -c Release 0 burnhit phase0|pick|run|check   # 第255期 被弾の燃焼の版（H0 ／ 足す ／ 分担 ／ 分担1 ／ 敵だけ）。**第256期から `EmberRule.Pre256` に固定**（版は札で足す）。本体は `Modes/BurnHit*.cs`
    dotnet run --project BattleSim -c Release 0 burnadopt check     # 第256期 自己検査（規定 ＝ 第255期の H-分担・セロの状態の矢が外れている・12 項目）。本体は `Modes/BurnAdopt*.cs`
    dotnet run --project BattleSim -c Release 0 burnadopt compare   # `compare` 61 行の動いたセルを原因（燃焼の規則 ／ セロ）で分ける（13 秒）
    dotnet run --project BattleSim -c Release 0 burnadopt doha      # T3-238 でドハが落ちやすい理由（H0 ／ H-分担 ／ H-敵だけ・害の帳簿・中継の機会）
    dotnet run --project BattleSim -c Release 0 burnadopt log <版> [seed] [波 0〜3] [倍率 0/1/2]   # T3-238 の1戦（版は H0 ／ H-分担 ／ H-敵だけ）
    dotnet run --project BattleSim -c Release 0 foesurge phase0      # 第257期 Q0-2・Q0-3（W0 ＝ 規定で台を数える・爆炎の後に残る敵・8 秒）。本体は `Modes/FoeSurge*.cs`（第252・254期の表を呼ぶ・燃焼の規則は規定＝`Pre256` に固定しない）
    dotnet run --project BattleSim -c Release 0 foesurge run         # 表A〜G・D′（台 5 ＋ 参考 2 × 版 W0 ／ W2 ／ W4 ／ ref × 波 9 × 倍率 3 × seed 0..199・verbose・18 秒）
    dotnet run --project BattleSim -c Release 0 foesurge check       # 自己検査（渡す量の振り分け・敵上げの量と見出しを盤面を直に組んで・6,300 戦で敵だけ・味方は前 ＝ 後・独りでも・爆炎の出ない戦は W0 と一致・死因の合計・27 項目）
    dotnet run --project BattleSim -c Release 0 foesurge digest <版> [path]  # 版の台本の指紋（W0 は実装の前と 834,087 行で一致）
    dotnet run --project BattleSim -c Release 0 foesurge log <版> <台> [seed] [波 0〜8] [倍率 0/1/2]   # 1戦のログ（台は T3-244 ／ T3-238 ／ T3-255 ／ 混ぜ-255 ／ 雷＋ボルグ）
    dotnet run --project BattleSim -c Release 0 checkwave phase0     # 第260期 Phase 0（刻みと回復の順・第四波の写しの一致・軛と回復・ボスの攻撃力・机上計算）＋ 段1 の棚卸し（6台 × 8波 × seed 0..199・窓の与ダメと命中・5 秒）。本体は `Modes/CheckWave*.cs`
    dotnet run --project BattleSim -c Release 0 checkwave run        # 第264期 規定の組（ボス B3-桁 ／ 手数 W3-割合）× 7台・連続量が主で勝率は副（まとめは design/CHECK_WAVE_SUMMARY.md・5 秒）
    dotnet run --project BattleSim -c Release 0 checkwave poison     # 第264期 7台目（毒台）の選定（compare の毒の行 × 素の 400/300 第四波・ほかの軸の核を含まない行に絞る）
    dotnet run --project BattleSim -c Release 0 checkwave run263     # 第263期 桁合わせ版（B3-桁 ／ W3-割合 ＋ 対照・6台・第263期の run と全行一致）
    dotnet run --project BattleSim -c Release 0 checkwave ranks263   # 第263期の ranks（6台・第263期の出力と全行一致）
    dotnet run --project BattleSim -c Release 0 checkwave ranks      # 第264期 第260〜263期の全版の連続量（倒しT・回復を上回った窓・窓あたり出力・癒し手を割ったT・純実入り）の順位と、ボス × 手数の順位の逆転（7台・5 秒）
    dotnet run --project BattleSim -c Release 0 checkwave run262     # 第262期 段2・段3（400/300 の手数チェック W2-* ＋ 全体攻撃の動じないボス B2-*・棄却・対照・第262期の run と全行一致）
    dotnet run --project BattleSim -c Release 0 checkwave run261     # 第261期 段2・段3（重装兵の体の癒し手 W-* ＋ 単体の動じないボス B-*・棄却・対照・第261期の run と全行一致）
    dotnet run --project BattleSim -c Release 0 checkwave run260     # 第260期の段2・段3（司祭の体の癒し手 T-* ＋ 動じない無しのボス・HP 500 の参考）と採否の表 D-1〜D-4（棄却・対照・3 秒）
    dotnet run --project BattleSim -c Release 0 bosswave run265      # 第265期 本編ボス波「勇者パーティー」2版（H-制御税 ／ H-回復税）＋ 対照（B3-桁 ／ B3-速14）× 7台・倒しT・割った順・取り巻きを割ったT・勇者の手番・純実入り・採否（棄却・対照・1 秒）。本体は `Modes/BossWave.cs`
    dotnet run --project BattleSim -c Release 0 bosswave body        # 第265期 参考: 取り巻きの HP だけを ×1 ／ ×2 ／ ×4 ／ ×8 にしたときの割った順（採否には使わない・2 秒）
    dotnet run --project BattleSim -c Release 0 bosswave check265    # 第265期 自己検査（16 項目: 取り巻き ＝ 重装兵 ＋ 札1枚・2版は席だけ・勇者の印の条件・癒し手は勇者だけ・保持者 0・乱数なし・決定性）
    dotnet run --project BattleSim -c Release 0 bosswave indom0      # 第266期 Phase 0: 不屈 N=0（素通し）で各台が手番を奪う回数・振れた手番（完全無効 D-40 と並べる）・N=11 ／ 22 の積みの見積もり（1 秒）。本体は `Modes/BossWave.Indom.cs`
    dotnet run --project BattleSim -c Release 0 bosswave indom       # 第266期 勇者1体・不屈 N = 0 ／ 11 ／ 22 ＋ 対照（D-40 ／ B3-速14）× 7台・倒しT・勝率・手番を奪った回数・不屈と天井の積み・採否（棄却・対照・1 秒）
    dotnet run --project BattleSim -c Release 0 bosswave check266    # 第266期 自己検査（15 項目: 5 種が通る・上がったときだけ数える・手番を奪わない状態は数えない・天井と別の箱・F-0 は札なしと台本一致）
    dotnet run --project BattleSim -c Release 0 bosswave guard0      # 第267期 Phase 0: 癒し手の席（前1 ／ 後1 ／ ○後2）× 庇い 75 ／ 100 × 7台・庇った ／ 漏れた単体・割ったT と手段（5 秒）。本体は `Modes/BossWave.Guard.cs`
    dotnet run --project BattleSim -c Release 0 bosswave guard       # 第267期 勇者が癒し手を庇う（前1・75 ／ 100）＋ D-40 × 7台・勝率・倒しT・割ったT と手段（単体 ／ 範囲 ／ 刻み ／ その他）・採否（採らない・対照・1 秒）
    dotnet run --project BattleSim -c Release 0 bosswave guardbody   # 第267期 参考: 癒し手の HP だけを ×1 ／ ×2 ／ ×4 ／ ×8 にした G-庇75（採否には使わない・3 秒）
    dotnet run --project BattleSim -c Release 0 bosswave check267    # 第267期 自己検査（9 項目: 庇い 100 ／ 75 の割合・癒し手がいなければ差し替えない・薙ぎは差し替えない・刻みは癒し手に入る・保持者 0・決定性）
    dotnet run --project BattleSim -c Release 0 bosswave venom0      # 第268期 Phase 0: D-40 で勇者に積まれる毒の層（回復が入るときの値・T1〜T15）× 7台・毒の書き手の棚卸し（1 秒）。本体は `Modes/BossWave.Venom.cs`
    dotnet run --project BattleSim -c Release 0 bosswave venom       # 第268期 蝕み N=18 ／ 37 ＋ V-0（D-40）× 7台・勝率・倒しT・蝕みで減った回復・層・採否（1 秒）
    dotnet run --project BattleSim -c Release 0 bosswave check268    # 第268期 自己検査（8 項目: 層 × N を引く・層は消費しない・下限 0・札なしは 1,200・V-0 ＝ D-40・保持者 0・決定性）
    dotnet run --project BattleSim -c Release 0 bosswave run         # 第269期 ボスの規定形（`EnemyCatalog.BossRegular`・蝕み N=37）＋ 版 V-18 ／ V-0 × 7台・正式な指標を見出しに（1 秒）。本体は `Modes/BossWave.Adopt.cs`・まとめは design/BOSS_SUMMARY.md
    dotnet run --project BattleSim -c Release 0 bosswave compare     # 第269期 ボス別表: `compare` の全行 × 規定形（勝率・倒しT・崩れ始め・層・蝕みで減った回復・毒の書き手の枚数・`compare` 本体には列を足さない・2 秒）
    dotnet run --project BattleSim -c Release 0 bosswave knobs       # 第269期 参考: 規定形からノブを1つ緩めた3版（HP 1,500 ／ 天井 +4 ／ 回復なし）× `compare` の全行（集計だけ・6 秒）
    dotnet run --project BattleSim -c Release 0 bosswave check       # 第269期 自己検査を全部（check265 ／ check266 ／ check267 ／ check268 ／ check269・53 項目）
    dotnet run --project BattleSim -c Release 0 bosswave check269    # 第269期 自己検査（5 項目: 規定形の定義・第268期の V-封 と台本一致・`Stages` に載っていない・保持者 0・書き手5体）
    dotnet run --project BattleSim -c Release 0 relic p0             # 第270期 レリックの一覧・素の保持者・ゴミの読み手の在籍・7台の付け先（戦闘0回）。本体は `Modes/Relic.cs`・札は `BattleCore/Relics.cs`
    dotnet run --project BattleSim -c Release 0 relic check          # 第270期 器の自己検査（10 項目: 付けない編成は素の札と同一・付けて外すと台本一致・レリック以外は例外・1枠1枚・重複は積まない・写し・保持者 0・読み手・身を固めるの1度きり・7枚とも発火）
    dotnet run --project BattleSim -c Release 0 relic sweep          # 第270期 気配の確認: ボスの規定形 × 7台 × 札7枚 × 付け先の規則2つ（攻 ／ 前）・倒しT と勝率の差・発火・付けた駒の与ダメ（5 秒）
    dotnet run --project BattleSim -c Release 0 relic keep           # 第270期 個性の保存: 移動の台のヨミに軋む足 ／ 身を固める（ヨミの軋みの回数と与ダメ・1 秒）
    dotnet run --project BattleSim -c Release 0 relic p0j            # 第271期 Phase 0: 総当たりの規模・61 行の軸タグ（混成 ＝ 2軸以上の核）・ウツ ／ ガンを含む行（戦闘0回）。本体は `Modes/Relic.Grid.cs`
    dotnet run --project BattleSim -c Release 0 relic grid [帯の頭]  # 第271期（第272期に帯の頭を引数にした・既定 0） 本判定: 61 行 × 札7枚 × 枠5（部隊に1枚）× ボス ＋ 本編第2〜5波・固有の勝者（帯B で追試）・個性の保存・混成率・ゴミの成立・既存波の桁・素の本編 244 セルの回帰（110 秒）
    dotnet run --project BattleSim -c Release 0 relic junk           # 第271期 ゴミの成立だけ（ウツ × 萎える心 ／ ガン × 痺れる足・対照は読み手のいない行・総当たりを回すので 110 秒）
    dotnet run --project BattleSim -c Release 0 relic mainwin        # 第271期 参考（採否には使わない）: 固有の勝者の手続きを本編第2〜5波に当てる ＋ 個性の保存（111 秒）
    dotnet run --project BattleSim -c Release 0 relic p0r            # 第272期 Phase 0: 帯A（seed 200..399）で素が負けるセル（本編第2〜5波 × 61 行）の数と行（7 秒）。本体は `Modes/Relic.Rejudge.cs`
    dotnet run --project BattleSim -c Release 0 relic rejudge        # 第272期 再判定: 版 G0 ／ G1（火付けの矢 N=3）／ G2（N=5）× 61 行 × 札7枚 × 枠5 × 本編第2〜5波・固有の勝者（帯B 400..599 で追試）・混成の成立・個性の保存・ゴミの再現・弾数制の効き・ボスの付録（310 秒）
    dotnet run --project BattleSim -c Release 0 relic check272       # 第272期 弾数制の自己検査（6 項目: 版の札は `All` の外・保持者 0・3発を超えない・3発以内の戦は G0 と台本一致・4発以上の戦がある・境界で弾数が戻る）
    dotnet run --project BattleSim -c Release 0 relic p0x            # 第273期 Phase 0: 新札5枚の読み手の在籍（`compare` 61 行・戦闘0回）。本体は `Modes/Relic.Expand.cs`・物差しは design/RELIC_MEASURES.md
    dotnet run --project BattleSim -c Release 0 relic check273       # 第273期 新札5枚の自己検査（14 項目: 一覧の並び・保持者 0・発火・発火しない戦は素と台本一致・毒を招くの2倍・カタの検証台で帯電の足が発火。帯電の足の `compare` 行での発火 0 は × のまま記録）
    dotnet run --project BattleSim -c Release 0 relic expand         # 第273期 本判定: 61 行 × 札12枚 × 枠5 × 本編第2〜5波・帯A 600..799 ／ 帯B 800..999・固有の勝者・橋の内訳・ゴミ（ベニ ／ ヴィオ ／ ウツ）・個性の保存（札種別）・符号反転（175 秒）
    dotnet run --project BattleSim -c Release 0 relic logrow <行名> <札> <枠0-4> <波1-4> [seed]   # 第273期 `compare` の行に札を付けた1戦のログ
    dotnet run --project BattleSim -c Release 0 relic shock276       # 第276期 帯電の足の再測: 62 行 × 帯電の足 × 枠5 × 本編第2〜5波・帯A 1000..1199 ／ 帯B 1200..1399・感電の行の全枠の発火（20 秒）
    dotnet run --project BattleSim -c Release 0 relic grid smoke     # 第279期 煙試験（sweep が回す形）: `relic grid` を seed 20（本体 200・帯B の追試も 20）で。数字は測定に使わない——完走して同じ指紋を返すかだけ
    dotnet run --project BattleSim -c Release 0 relic junk smoke     # 第279期 煙試験: `relic junk` を seed 20 で
    dotnet run --project BattleSim -c Release 0 relic mainwin smoke  # 第279期 煙試験: `relic mainwin` を seed 20 で
    dotnet run --project BattleSim -c Release 0 relic rejudge smoke  # 第279期 煙試験: `relic rejudge` を seed 20（帯A ／ 帯B とも）で
    dotnet run --project BattleSim -c Release 0 relic expand smoke   # 第279期 煙試験: `relic expand` を seed 20（帯A ／ 帯B とも）で
    dotnet run --project BattleSim -c Release 0 som276 run           # 第276期 ソムの転生: 検証行 A ／ B × 版 S0 ／ S1 ／ S1x ／ S1p ／ S2 ／ S2′ × 本編第2〜5波・ボス規定形・チェック波（B3-桁 ／ W3-割合）・機構の実測（5 秒）
    dotnet run --project BattleSim -c Release 0 som276 digest        # 第276期 旧ソム（`SomS0`）を含む戦の台本の指紋（背かれの切り出し・規定化の前後で一致が門）
    dotnet run --project BattleSim -c Release 0 som276 bands         # 第276期 感電の行の第2〜5波を 200 seed の帯ごとに（参考）
    dotnet run --project BattleSim -c Release 0 som276 log <A|B> <S0|S1|S1x|S1p|S2|S2′> <2..5|ボス|B3|W3> [seed]   # 第276期 1戦のログ
    dotnet run --project BattleSim -c Release 0 nomi277 run          # 第277期 ノミの転生: ノミ在席の `compare` 6 行・交差帯 2 行・燃焼の検証行 × 版 N0 ／ N1 ／ N2 × 本編第2〜5波・ボス規定形・チェック波（B3 ／ W3）・機構の実測（5 秒）
    dotnet run --project BattleSim -c Release 0 nomi277 bandb        # 第277期 帯B（seed 200..599）の追試: 9 台 × 版 × 本編第2〜5波の勝率
    dotnet run --project BattleSim -c Release 0 nomi277 seat         # 第277期 燃焼×ノミの行の席: ボルグ入りの `compare` 行の火の駒以外の全枠に N0 ／ N1 を差して本編第2〜5波（情報セル・被弾の燃焼・25 秒）
    dotnet run --project BattleSim -c Release 0 nomi277 check        # 第277期 自己検査（保持者 0・N0 の写しの台本一致・弾数・再行動の上限・刻みの回数・決定性・verbose・9 項目）
    dotnet run --project BattleSim -c Release 0 nomi277 log <行 0..8> <N0|N1|N2> <2..5|ボス|B3|W3> [seed]   # 第277期 1戦のログ
    dotnet run --project BattleSim -c Release 0 tou279 run        # 第279期 トウの転生: トウ在席の `compare` 2 行・感電の行の2形（E1 後3 ミオ → トウ ／ E2 中央 ソム → トウ）・移動の台2つ（M1 ／ M2）・感電の行そのまま × 版 T0 ／ T1 ／ T2 × 本編第2〜5波・ボス・B3 ／ W3 × seed 0..199。本体は `Modes/Tou279.cs`
    dotnet run --project BattleSim -c Release 0 tou279 bandb      # 第279期 帯B（seed 200..599）の追試: 7 台 × 版 × 本編第2〜5波の勝率
    dotnet run --project BattleSim -c Release 0 tou279 relic      # 第279期 帯電の足の再測: 移動の台（M0 ／ M1 ／ M2）・感電の行の2形・責め苦 × 版 × 札の枠5 × 本編第2〜5波・帯A 1400..1599 ／ 帯B 1600..1799（固有の勝者と発火）
    dotnet run --project BattleSim -c Release 0 tou279 check      # 第279期 自己検査（T0 の写しが規定と台本一致・粉の付与と漏れ・旧の痺れ粉・カタのいない台でも感電で痺れる・決定性・verbose）
    dotnet run --project BattleSim -c Release 0 tou279 log <台 0..6> <版 T0|T1|T2|T3|T3n> <波 2..5|ボス|B3|W3> [seed]   # 第279期 1戦のログ
    dotnet run --project BattleSim -c Release 0 tou279 p0         # 第286期 Phase 0: 敵の盤面（本編 ／ 近衛 ／ 大隊 ／ ボス）で主目標の席ごとの「隣の敵」の数・感電の書き込みの箇所（戦闘0回）
    dotnet run --project BattleSim -c Release 0 tou279 compare    # 第286期: `compare` 64 行 × 5 波 × トウの版 T0 ／ T1 ／ T2 ／ T3 ／ T3n（トウのいない 310 セルのずれ・主判定・歯止め）（25 秒）
    dotnet run --project BattleSim -c Release 0 tou279 elite      # 第286期: 精鋭（近衛 ／ 大隊）× トウ在席の2行 × 5版（勝率・粉 主／隣・連鎖・潰れた手番・放電）
    dotnet run --project BattleSim -c Release 0 shock287 p0       # 第287期 Phase 0: 格子の台数と所要の見積もり（無作為 600 台）・ボスへの感電のログ・クグの組み付きが精鋭に掛かるか（20 秒）。本体は `Modes/Shock287.cs`
    dotnet run --project BattleSim -c Release 0 shock287 shiga    # 第287期 段1: 責め苦 × 近衛 ／ 大隊 × トウ T3 ／ T3n のシガの振（電気鞭・怖気・縛られた的）と帯電率
    dotnet run --project BattleSim -c Release 0 shock287 grid <ボス|近衛|大隊>   # 第287期 段2: 感電軸の格子（トウ T3 ＋ シガ ＋ 探索枠3・候補 21 枚・ヒーラー ≦ 1 × 席 120 ＝ 120,120 台）→ 足切り seed 0..19 → seed 0..199 → ドルガ対照（各 3〜18 分）
    dotnet run --project BattleSim -c Release 0 shock287 check    # 第287期 自己検査（固定枠・組・席・軽い口と詳しい口・ドルガ対照・決定性）
    dotnet run --project BattleSim -c Release 0 shock287 log <波> <短い名前を ・ で5つ（前1・前3・中央・後1・後3）> [seed]   # 第287期 1戦のログ
    dotnet run --project BattleSim -c Release 0 shiga288 p0       # 第288期 Phase 0: 規定のシガの感電の出入り（書き手ごとの付与・弾け・電気鞭）・振り数・0 → 4 の手番（代表台 15 台・2 秒）。本体は `Modes/Shiga288.cs`
    dotnet run --project BattleSim -c Release 0 shiga288 compare  # 第288期: `compare` 64 行 × 5 波 × シガの版 規定 ／ SG-a ／ SG-b ／ SG-c ／ 参考 SG-c′（シガのいない 305 セルのずれ・主判定・情報セル・−10pt の行）
    dotnet run --project BattleSim -c Release 0 shiga288 boards   # 第288期: 代表台 15 台 × 版（勝率・振・怖気・蓄電・雷霆・与ダメの内訳・供給源・手数の判定材料・トウ ／ シガ ／ カタ → ドルガ）（10 秒）
    dotnet run --project BattleSim -c Release 0 shiga288 grid <ボス|近衛|大隊|boss|guard|bat> <規定|SG-a|SG-b|SG-c|SG-c′|def|a|b|c|cp>   # 第288期: 第287期の格子（トウ ＋ シガの版 ＋ 探索枠3）・届いた台のシガ → ドルガ（ボス 約 85 秒・精鋭 12〜15 分）
    dotnet run --project BattleSim -c Release 0 shiga288 check    # 第288期 自己検査（規定は不変・版の札・蓄電の帳簿と上限・電気鞭で減らない・雷霆は 4 のときだけ／起爆しない・孤立・軽い口と詳しい口・決定性・乱数の走査）
    dotnet run --project BattleSim -c Release 0 shiga288 log <波> <版> <短い名前を ・ で5つ> [seed]   # 第288期 1戦のログ（第289期から版「規定」は `G3K`＝`ShigaG3K`）
    dotnet run --project BattleSim -c Release 0 shock289 p0       # 第289期 Phase 0: 規定のシガ（SG-a）・規定のカタで、敵の感電の連鎖（起点・その時点の蓄電・生き残り）と雷までに弾けた敵の数・敵の殴り返しの札（代表台 17 台・1 秒）。本体は `Modes/Shock289.cs`
    dotnet run --project BattleSim -c Release 0 shock289 compare  # 第289期: `compare` 64 行 × シガ SG-a ／ SI-a ／ SI-b・カタ 旧 ／ KR-a ／ KR-b（その駒のいない行のずれ・主判定・情報セル・割り込みと粛）（25 秒）
    dotnet run --project BattleSim -c Release 0 shock289 boards   # 第289期: 代表台 17 台 × 版（振り 手番 ／ 割り込み・雷霆・与ダメの内訳・雷雲・1発・対照 トウ ／ シガ ／ カタ → ドルガ）（10 秒）
    dotnet run --project BattleSim -c Release 0 shock289 grid <boss|guard|bat> <shiga|kata> <sga|sia|sib|old|kra|krb>   # 第289期: 第287期の格子（固定枠 トウ ＋ シガ ／ トウ ＋ カタ・カタ固定の候補はカタ → 規定のシガ）（ボス 約 85 秒・精鋭 11〜29 分）
    dotnet run --project BattleSim -c Release 0 shock289 beni     # 第289期 段3: ベニの札を1枚ずつ外した版（＋ 組の版 −③ ／ −②③）× 台 × 波 ＋ ベニ → ドルガ（4 秒）
    dotnet run --project BattleSim -c Release 0 shock289 check    # 第289期 自己検査（規定 ＝ SG-a・版の札・連鎖1つに1回・蓄電の帳簿・怖気・雷雲・粛・軽い口と詳しい口・決定性・乱数の走査）
    dotnet run --project BattleSim -c Release 0 shock289 log <boss|guard|bat> <版> <短い名前を ・ で5つ> [seed]   # 第289期 1戦のログ
    dotnet run --project BattleSim -c Release 0 shock290 p0       # 第290期 Phase 0: 規定のクグの帯電と組み付きの重なり・弾けの経路・隣の放電・ボスの組み付き・第287期の格子のクグの台（部分集合を回し直す・約 5 分）。本体は `Modes/Shock290.cs`
    dotnet run --project BattleSim -c Release 0 shock290 boards   # 第290期: 代表台 21 台 × シガ SG-a ／ SI-b ／ SI-c・クグ 旧 ／ KG-a ／ KG-b（糸 ① ／ ②・糸の与ダメ・帯電させた敵の連鎖・対照）（7 秒）
    dotnet run --project BattleSim -c Release 0 shock290 duo      # 第290期 段2: シガ SG-a ／ SI-b ／ SI-c × カタ 旧 ／ KR-b の6通り × 同居の台（精鋭・ボス・本編第2〜5波）（5 秒）
    dotnet run --project BattleSim -c Release 0 shock290 grid3 <guard|bat> <sga|sib|sic> <old|krb>   # 第290期 段2 の小さな格子（固定枠 トウ ＋ シガ ＋ カタ・探索枠2・対照 3 枚 → ドルガ）
    dotnet run --project BattleSim -c Release 0 shock290 gridk <guard|bat> <kold|kga|kgb>           # 第290期 段3 の格子（固定枠 トウ ＋ クグ・探索枠3・候補はクグ → 規定のシガ・カタは規定）
    dotnet run --project BattleSim -c Release 0 shock290 grids <guard|bat> <sga|sib|sic>            # 第290期 シガの精鋭の格子（第289期の `shock289 grid … shiga` と同じ台）
    dotnet run --project BattleSim -c Release 0 shock290 compare  # 第290期: `compare` 64 行 × 規定 ／ SI-c ／ KG-a ／ KG-b（その駒のいない行のずれ・主判定・情報セル）（15 秒）
    dotnet run --project BattleSim -c Release 0 shock290 check    # 第290期 自己検査（規定 ＝ SI-b ／ KR-b・文面・版の札・SI-c の感電・糸の帳簿・控えの後始末・軽い口と詳しい口・決定性・乱数の走査・第289期の器具の固定）
    dotnet run --project BattleSim -c Release 0 shock290 log <boss|guard|bat> <短い名前を ・ で5つ> [seed] [版…]   # 第290期 1戦のログ
    dotnet run --project BattleSim -c Release 0 playtest291 rates    # 第291期 Phase 0: 試遊の5台（`Presets.Playtest`）× 試遊の波（ボス規定形 ／ 精鋭・近衛 ／ 大隊）× seed 0..49 の勝率（目安）（2 秒）。本体は `Modes/Playtest291.cs`
    dotnet run --project BattleSim -c Release 0 playtest291 events   # 第291期 段2: 試遊の5台 × 試遊の波 × seed 0..49 の表示専用の出来事の件数（札ごと・1戦あたり）（5 秒）
    dotnet run --project BattleSim -c Release 0 playtest291 memo <行名の一部> <boss|guard|bat> <seed> [上限]   # 第291期 段3: 台本の並びの例（新しい出来事と前後1件・`PHASE291_CODEX_MEMO.md` §4 の元）
    dotnet run --project BattleSim -c Release 0 playtest291 check    # 第291期 自己検査（規定のクグ ＝ KG-b・試遊の波と行・表示専用（verbose の有無で同じ）・保持者のいない戦で 0 件・値の向き・割り込みの見出しと Reaction・連射の発の並び・乱数の走査）（10 秒）
    dotnet run --project BattleSim -c Release 0 kugu292 p0        # 第292期 Phase 0: 敵陣の空き席と勇者の隣・糸玉を張る順と連鎖の見込み・規定のクグ（KG-b）× ボスの代表台（数秒）。本体は `Modes/Kugu292.cs`
    dotnet run --project BattleSim -c Release 0 kugu292 boards    # 第292期: 代表台 5 台 × ボス ／ 近衛 ／ 大隊 × クグ KG-b ／ KB-a ／ KB-b × カタ KR-b ／ KR-∞（糸玉・雷雲の推移・勇者の HP・対照）（seed 0..199・verbose・約 5 秒）
    dotnet run --project BattleSim -c Release 0 kugu292 grid <boss|guard|bat>   # 第292期 格子: 固定枠 トウ ＋ クグ ＋ カタ・探索枠2 × 席 120 × 4 版（KG-b ／ 糸玉（ボス KB-a ・精鋭 KB-b）× KR-b ／ KR-∞）
    dotnet run --project BattleSim -c Release 0 kugu292 check     # 第292期 自己検査（規定は動かない・版の札・糸玉は列の外で狙われず倒れず勝敗に数えない・戦を跨がない・KB-a × 精鋭 ＝ 規定・決定性・乱数の走査）
    dotnet run --project BattleSim -c Release 0 kugu292 log <boss|guard|bat> <短い名前を ・ で5つ> [seed] [kgb|kba|kbb|krb|krinf…]   # 第292期 1戦のログ
    dotnet run --project BattleSim -c Release 0 kugu292 deep <boss|guard|bat> <短い名前を ・ で5つ>   # 第292期 1台 × 4 版（KG-b ／ 糸玉 × KR-b ／ KR-∞）のターンごとの推移
    dotnet run --project BattleSim -c Release 0 shock293 p0        # 第293期 Phase 0: 精鋭でクグが組み付いていた手番・敵陣の隣の敵の数・シガの割り込みの合図の連鎖の大きさ（数秒）。本体は `Modes/Shock293.cs`
    dotnet run --project BattleSim -c Release 0 shock293 compare   # 第293期: `compare` 64 行 × 規定 ／ KW-a ／ KW-b ／ SW-a ／ SW-b（その駒の在席行だけ・在席しない行が動いていないこと）
    dotnet run --project BattleSim -c Release 0 shock293 boards    # 第293期: 代表台 9 台 × ボス ／ 近衛 ／ 大隊 × クグ 4 版 × シガ 3 版（網・糸玉・割り込みの倍率・雷雲・勇者の HP・対照）
    dotnet run --project BattleSim -c Release 0 shock293 gridboss  # 第293期 ボスの格子: 固定枠 クグ（KW-a）＋ カタ ＋ シガ（SI-b ／ SW-a ／ SW-b）・探索枠2（第287期の候補 ＋ トウ）× 席 120
    dotnet run --project BattleSim -c Release 0 shock293 grid <guard|bat> <kugu|shiga> <版>   # 第293期 精鋭の格子: 固定枠 トウ ＋ クグ ／ シガ・探索枠3・規定と版の2つを同じ台で
    dotnet run --project BattleSim -c Release 0 shock293 deep <boss|guard|bat> <短い名前を ・ で5つ> [版…]   # 第293期 1台 × 版（省略で全版）
    dotnet run --project BattleSim -c Release 0 shock293 check     # 第293期 自己検査（規定のカタ ＝ KR-∞・版の札と文面・網の張り方 ／ 帯電し直し ／ 倒れたら消える・ボスで KW-a ＝ KB-a・SW-a の倍率・SW-b の蓄電・決定性・乱数の走査）
    dotnet run --project BattleSim -c Release 0 guard294 p0        # 第294期 Phase 0: ボスで味方が倒れる内訳（手番・型・直前の HP・2体以上のターン）・ヒサの踏みとどまりの見込み・ソラの被弾の型と肩代わりの見込み・標の層・ソムの喚び出し・味方の帯電の書き手（数秒）。本体は `Modes/Guard294.cs`
    dotnet run --project BattleSim -c Release 0 guard294 compare   # 第294期: `compare` 64 行 × ヒサ（HS-a ／ HS-c ／ HS-d ／ 参考 HS-a′）・ソラ（SR-a ／ SR-b）・ソム（SM-a ／ SM-b）（その駒の在席行だけ・30T 上限の負けの数も）
    dotnet run --project BattleSim -c Release 0 guard294 boards [hisa|sora|som]   # 第294期: 代表台 15 台 × ボス ／ 近衛 ／ 大隊 × 版（寿命・踏みとどまり・橋・猶予・肩代わり・重圧・膜・対照 R383）
    dotnet run --project BattleSim -c Release 0 guard294 gridboss <hisa|sora|som> <版>   # 第294期 ボスの格子（規定 ／ 版を同じ台で・ソム ＝ 固定枠 クグ ＋ カタ ＋ ソム、ヒサ ／ ソラ ＝ ミサ ＋ ザン ＋ その駒・探索枠2）
    dotnet run --project BattleSim -c Release 0 guard294 grid <guard|bat> <hisa|sora|som> <版>   # 第294期 精鋭の格子（固定枠 トウ ＋ その駒・探索枠3・規定と版を同じ台で）
    dotnet run --project BattleSim -c Release 0 guard294 deep <boss|guard|bat> <短い名前を ・ で5つ> [版…]   # 第294期 1台 × 版（省略で全版）
    dotnet run --project BattleSim -c Release 0 guard294 memo <行名の一部> <boss|guard|bat> <seed> <web|whip> [件数]   # 第294期 Codex 向け: 試遊プリセットの網（`Web`）／ 連鎖の鞭（`WhipChain`）の並び（規定の駒）
    dotnet run --project BattleSim -c Release 0 guard294 check     # 第294期 自己検査（段0 の規定と文面・版の札と文面・踏みとどまり（HP 1・敵の攻撃だけ・剥がれる・記憶も消える）・橋（1ターン1度・粛）・猶予・肩代わり（ソラ以外・倒れた後は無し）・重圧（上限 45%・倒れたら消える）・膜（敵の攻撃だけ・SM-b で痺れない）・決定性・PickOne ／ Roll の数・規定の行で口が働かない）
    dotnet run --project BattleSim -c Release 0 markheal295 p0        # 第295期 Phase 0: 攻撃のひとまとまりの口・標の敵に当たったまとまり（駒ごと・手番 ／ 外）・回復先・ザンの倒れ方・手番の外の攻撃の多い駒（数秒）。本体は `Modes/MarkHeal295.cs`
    dotnet run --project BattleSim -c Release 0 markheal295 compare   # 第295期: `compare` 64 行 × ヒサ（規定 ／ HK-a ／ HK-b）（ヒサの在席行だけ・30T 上限の負けも）
    dotnet run --project BattleSim -c Release 0 markheal295 boards    # 第295期: 代表台 5 台（循環の台 ほか）× ボス ／ 近衛 ／ 大隊 × ヒサの版（寿命・見切り・回復先・仇討ち・対照 R383）
    dotnet run --project BattleSim -c Release 0 markheal295 gridboss  # 第295期 ボスの格子: 固定枠 ミサ ＋ ザン ＋ ソラ ＋ ヒサ・探索枠1 × 席 120 × 3 版（自由枠の型ごと・HK ＋ ヒーラーは参考の段）
    dotnet run --project BattleSim -c Release 0 markheal295 grid <guard|bat>   # 第295期 精鋭の格子: 固定枠 ミサ ＋ ヒサ ＋ ザン・探索枠2 × 3 版
    dotnet run --project BattleSim -c Release 0 markheal295 memo <boss|guard|bat> <seed> <insight|rally> [hk0|hka|hkb]   # 第295期 Codex 向け: 見切り（`Insight`）／ あいつを狙え（`MarkRally`）の並び（循環の台）
    dotnet run --project BattleSim -c Release 0 markheal295 check     # 第295期 自己検査（段0 の札と文面・HK の札と文面・羽が何枚でも1回・仇討ちは1回ごと・ヒサが倒れたら止まる・量 ＝ 層 × 6・HK-b の同じ駒は1回・標の敵が無ければ0・見切りの出来事・決定性・PickOne ／ Roll・規定の行で口が働かない）
    dotnet run --project BattleSim -c Release 0 rally296 rates        # 第296期 Phase 0: 試遊・標の5台（既存2 ＋ 循環 ／ 三人組 ／ 守り型）× 本編 第1〜5波 ／ 近衛 ／ 大隊 ／ ボス規定形 × seed 0..49 の勝率の目安（数秒）。本体は `Modes/Rally296.cs`
    dotnet run --project BattleSim -c Release 0 rally296 events       # 第296期: 同じ台 × 試遊の波の出来事の件数（見切り・叫び・回復・仇討ち・返り血・ミサの味方の刃）
    dotnet run --project BattleSim -c Release 0 rally296 memo <行名の一部> <boss|guard|bat> <seed> [T から] [T まで]   # 第296期 Codex 向け: 台本の並び（全件 ＋ ログ）
    dotnet run --project BattleSim -c Release 0 rally296 check        # 第296期 自己検査（規定のヒサ ＝ HK-b の札と文面・`HisaHK0`・ヒーラーの一覧・試遊の行 8 行と席・第295期の測定との一致・verbose の有無・出来事）
    dotnet run --project BattleSim -c Release 0 doha297 p0            # 第297期 Phase 0: ザンの仇討ちのきっかけ（中継 ／ ドハへ直接 ／ ほかの味方）・ドハの肩代わりの量（相手ごと）と倒れたT・規定のドハの攻撃力の使われ方・配り先が飛ぶ駒（数秒）。本体は `Modes/Doha297.cs`
    dotnet run --project BattleSim -c Release 0 doha297 rates [seeds]  # 第297期: 代表台10台（守り型 ／ `compare` と交差帯のドハの行 ／ 雷の型 ／ 燃焼＋ドハ）× 本編 第1〜5波 ／ 近衛 ／ 大隊 ／ ボス規定形 × ドハの版（規定 ／ DH-a ／ DH-b ／ DH-t ／ ドルガ）（seed 0..199 で 7 秒）
    dotnet run --project BattleSim -c Release 0 doha297 atk <台の一部>  # 第297期: 配られた駒の攻撃力の推移（ターンごと）と与ダメ（第5波 ／ 近衛 ／ 大隊 ／ ボス × seed 0..49・verbose）
    dotnet run --project BattleSim -c Release 0 doha297 memo <台の一部> <boss|guard|bat|1..5> <seed> <規定|a|b|t>   # 第297期 Codex 向け: 台本の並び（`ShareGive` ／ `Whet` ／ 仇討ち ／ 中継）
    dotnet run --project BattleSim -c Release 0 doha297 grid <guard|bat|boss> <a|b|t> [席=6] [seed=10] [アタッカー]   # 第297期 格子（R386）: 固定枠 ドハ ＋ アタッカー1枚（ミサ ／ ザン ／ カタ ／ シガ）× 探索枠3 × 席6・規定と版を同じ台で・ドルガの対照（1波 10 分前後）
    dotnet run --project BattleSim -c Release 0 doha297 check         # 第297期 自己検査（版の札と文面・肩代わりの量が規定と同じ・ドハ自身は強くならない・DH-a は相手だけ ／ DH-b は最上位（支援を拒む駒を飛ばす）・`Whet` を通る・DH-t は1ターン1回で端数を持ち越す・PickOne・段0 の回復(与)・verbose・出来事）
    dotnet run --project BattleSim -c Release 0 feather298 doha           # 第298期 段0-1: `compare` 64 行 ＋ 交差帯 12 行 × ドハ（旧 `DohaD0` ／ 規定 DH-a なまりなし）・(G2)・弱体の軸の行の供給源（`DullByRoute`）・doha297 の代表台（DH-a なまりあり ／ 規定）（16 秒）。本体は `Modes/Feather298.cs`
    dotnet run --project BattleSim -c Release 0 feather298 attr           # 第298期 段0-2: 戦績の帰属のずれ 8 群（直す前に別の駒 ／ 誰でもないに入っていた量 → 本当の出どころ・`UnitTally.AttrFixed` ほか）
    dotnet run --project BattleSim -c Release 0 feather298 p0             # 第298期 Phase 0: 標の書き込み（書き手ごと・新しい標 ／ 層 ／ 味方へ）・MF-a ／ MF-b の羽の見込みと実測・ZN-a の濡れ衣・同士討ちの出どころ（`FfOnMarked`）
    dotnet run --project BattleSim -c Release 0 feather298 seat           # 第298期: 濡れ衣編成（ザン・ミサ・ヒサ・ボルグ・カド）の席 120 通り × C0 ／ C4
    dotnet run --project BattleSim -c Release 0 feather298 rates <a|b> [seeds]   # 第298期: 代表台 7 台 × 本編 第1〜5波 ／ 近衛 ／ 大隊 ／ ボス × 組 C0〜C4（C3 ／ C4 のミサは引数）＋ 対照（ソラ ／ ミサ ／ ザン ／ ヒサ → ドルガ）（10 秒）
    dotnet run --project BattleSim -c Release 0 feather298 compare <a|b>  # 第298期: `compare` 64 行 × 組 C1〜C4・主判定19行の第五波・(G2)
    dotnet run --project BattleSim -c Release 0 feather298 grid <guard|bat|boss> <C1..C4> [seed=10] <a|b>   # 第298期 格子（R386）: 固定枠 ヒサ ＋ ザン ＋ ミサ・探索枠2 × 席 120・C0 と組で同じ台・ソラが自由枠に入る台とソラ → ドルガ
    dotnet run --project BattleSim -c Release 0 feather298 memo <台の一部> <boss|guard|bat|1..5> <seed> <C0..C4> <a|b>   # 第298期 Codex 向け: 台本の並び（`FeatherMark` ／ `Framed` ／ 羽 ／ 叫び）
    dotnet run --project BattleSim -c Release 0 feather298 check          # 第298期 自己検査（規定のドハの札と文面・なまりが規定で 0・帰属の群 1 ／ 6 を直に・MF の在庫 ／ 層 ／ 同士討ち ／ 再入・ZN-a のヒサ ／ 羽以外 ／ ZN-b・指差しの順・PickOne・verbose・出来事・版の文面）
    dotnet run --project BattleSim -c Release 0 zan299 p0                 # 第299期 Phase 0: ザンの手番（規定・段0 の後）の回数・手番の時点の標の敵の数 ／ 層の合計・仇巡りの見込み（ZM-a ／ ZM-1・8 に達する手番）・手番の与ダメ（3 秒）。本体は `Modes/Zan299.cs`
    dotnet run --project BattleSim -c Release 0 zan299 hisa [seeds]       # 第299期 段0-2: ヒサ（旧 `HisaHKb` ／ 規定 ＝ 叫びは自分も癒す）× 標の代表台4 × 第2〜5波 ／ 精鋭 ／ ボス・ヒサが倒れた T・ヒサへの回復・自分への叫び（2 秒）
    dotnet run --project BattleSim -c Release 0 zan299 rates [seeds]      # 第299期: 代表台 7 台 × 本編 第1〜5波 ／ 近衛 ／ 大隊 ／ ボス × ザンの版（規定 ／ ZM-a ／ ZM-1）・1手番の太刀と分布・巡った敵・列越え ／ 後列・手番の与ダメ（4 秒）
    dotnet run --project BattleSim -c Release 0 zan299 compare            # 第299期: `compare` 64 行 × ザンの版（ザン在席の4行）・主判定19行の第五波・(G2)
    dotnet run --project BattleSim -c Release 0 zan299 grid <guard|bat|boss> [seeds=10]   # 第299期 格子（R386）: 固定枠 ヒサ ＋ ザン ＋ ミサ・探索枠2 × 席 120・規定と ZM-a で同じ台・上位 12 台の対照（R383・固定枠の駒それぞれ → ドルガ）。**第299期は条件（代表台の精鋭かボスで +10pt）を満たさず回していない**
    dotnet run --project BattleSim -c Release 0 zan299 memo <台の一部> <boss|guard|bat|1..5> <seed> <規定|ZM-a|ZM-1>   # 第299期 Codex 向け: 台本の並び（`FeatherMark` ／ `Framed` ／ `VendettaRound` ／ 羽 ／ 叫び）
    dotnet run --project BattleSim -c Release 0 zan299 check              # 第299期 自己検査（規定のミサ ／ ザン ／ ヒサの札と文面・叫びがヒサ自身を癒す・仇巡りの太刀 ＝ 層 ／ 上限 8 ／ 2周目なし ／ 標を消費しない ／ 羽を呼ばない ／ 返り血なし ／ 叫び1回 ／ 的が倒れたら次・PickOne・verbose・出来事・版の文面）
    dotnet run --project BattleSim -c Release 0 round300 ref [seeds]      # 第300期 段0-2: 矢面の半減をミサの羽にも（段0-1 の後 ＝ ヒサ `HisaHKs` → 規定）× 標経済 ／ 試遊・標 循環 ／ 三人組 ／ 守り型 × 第2〜5波 ／ 精鋭 ／ ボス・誤射で受けた量（矢面 ／ ほか）・防いだ量。本体は `Modes/Round300.cs`
    dotnet run --project BattleSim -c Release 0 round300 play [seeds=50]  # 第300期 §4-1 試遊の目安: 試遊・標の5行 × 第1〜5波 ／ 近衛 ／ 大隊 ／ ボス・第296期の規定 → 第300期の規定を1段ずつ（勝率と倒しT）
    dotnet run --project BattleSim -c Release 0 round300 find [seeds=50]  # 第300期 §4-2 Codex 向け: 見せ場ごとの出来事の件数と最初に出る seed ／ T（`ShareGive` ／ `FeatherMark` ／ `Framed` ／ `VendettaRound` ／ 叫びの自分 ／ `BeckonFeather`）
    dotnet run --project BattleSim -c Release 0 round300 memo <台の一部> <1..5|guard|bat|boss> <seed> [最後のT]   # 第300期 Codex 向け: 台本の並び（規定の駒）
    dotnet run --project BattleSim -c Release 0 round300 check            # 第300期 自己検査（規定のザン ／ ヒサの札と文面・羽が矢面の味方に半分 ／ 矢面でない味方に満額 ／ ほかの同士討ちは満額 ／ 敵の矢面は今のまま・PickOne・verbose・出来事・計数の対）
    dotnet run --project BattleSim -c Release 0 hisa301 seat [seeds=50]   # 第301期 §2-4 ザンのいない台（ヒサ・ミサ・ボルグ・カド・ゴルム）の席 120 通り（得点 ＝ 第2〜5波 ＋ 精鋭 ＋ ボスの平均・同値はヒサ単独の指差しで割る）。本体は `Modes/Hisa301.cs`
    dotnet run --project BattleSim -c Release 0 hisa301 p0 [seeds]        # 第301期 Phase 0: 叫びの溢れと号令の層の見込み ／ 倒れる一撃とヒサの生存 ／ ソラが剥がした標の内訳 ／ 同士討ちが標の味方に当たった数 ／ 層の膨張
    dotnet run --project BattleSim -c Release 0 hisa301 stage [seeds]     # 第301期 段0 の参考の数字（第300期の規定 → ソラ → ザン → ヒサを1段ずつ）× 循環 ／ 三人組 ／ 守り型 ／ 標経済 ／ ザンなし × 第2〜5波 ／ 精鋭 ／ ボス
    dotnet run --project BattleSim -c Release 0 hisa301 ver [seeds]       # 第301期 段1: ヒサの版 K0〜K5（号令 HL-i ／ HL-t3 ／ HL-t8・庇い HC・K5 は得点で決まる）× 代表台 7 × 全波（勝率・決着T・号令・庇い）
    dotnet run --project BattleSim -c Release 0 hisa301 four [seeds=50]   # 第301期 §5-3 手番版の「4段」（号令 → 羽の割り込み → ミサの一斉射撃 → ザンの仇巡り）が揃ったターン（verbose の台本）
    dotnet run --project BattleSim -c Release 0 hisa301 cmp [seeds]       # 第301期 §5-2 `compare` 64 行 × 組（ヒサ在席の行）と (G2) の分解
    dotnet run --project BattleSim -c Release 0 hisa301 find [seeds=50]   # 第301期 Codex 向け: 見せ場ごとの出来事の件数と最初に出る seed ／ T（`Framed` ／ `Command` ／ `Cover`・4段の最初の seed）
    dotnet run --project BattleSim -c Release 0 hisa301 memo <台の一部> <1..5|guard|bat|boss> <seed> [K0..K5] [最後のT]   # 第301期 Codex 向け: 台本の並び（版を選べる）
    dotnet run --project BattleSim -c Release 0 hisa301 check             # 第301期 自己検査（段0 の3つ・号令の溢れ ／ 20 ごと ／ 上限 ／ 持ち越し ／ 羽1発・庇いの敵だけ ／ 1戦1度 ／ 羽なし ／ 粛・PickOne・verbose・出来事）
    dotnet run --project BattleSim -c Release 0 hisa302 p0 [seeds]        # 第302期 Phase 0: 粛が止める標軸の動作（第2波）／ 第2波の指差しと羽（S0 → S1）／ 号令の溜まり（上限 60 で捨てる量・満杯でない手番・HB の玉）／ 鼓舞が乗る攻撃（駒別）。本体は `Modes/Hisa302.cs`
    dotnet run --project BattleSim -c Release 0 hisa302 stage [seeds]     # 第302期 段0 の段ごと（S0 第301期の規定 → S1 粛で黙る → S2 玉 → S3 庇い）と HV-s × 代表台 6 × 全波 ＋ 上限なし（K2）と上限 60 ＋ 庇い
    dotnet run --project BattleSim -c Release 0 hisa302 wave2 [seeds]     # 第302期 §5-3 標軸の行（代表台 ＋ `compare` のヒサ在席の行）× 第2波（S0 → S1 → S3 → HV-s）と、粛が止めた動作
    dotnet run --project BattleSim -c Release 0 hisa302 ver [seeds]       # 第302期 段1: HB-t ／ HB-p（重い玉＋鼓舞）を規定 S3 と比べる × 代表台 × 全波（得点・決着T・玉の分布・鼓舞の内訳・攻撃力の最大）
    dotnet run --project BattleSim -c Release 0 hisa302 cmp [seeds]       # 第302期 `compare` のヒサ在席の 10 行 × 版（S0〜S3 ／ HV-s ／ HB-t ／ HB-p）と (G2)
    dotnet run --project BattleSim -c Release 0 hisa302 elite [seeds]     # 第302期 `docs/elite.md` のヒサ在席の行 × 近衛 ／ 大隊（S2 → S3・庇いの内訳）
    dotnet run --project BattleSim -c Release 0 hisa302 find [seeds=50]   # 第302期 Codex 向け: 玉（`CommandBall`）／ 黙る（`Framed`）／ 庇い ／ 鼓舞（`Rouse`）の件数と最初に出る seed ／ T
    dotnet run --project BattleSim -c Release 0 hisa302 memo <台の一部> <1..5|guard|bat|boss> <seed> [S0|S1|S2|S3|HVs|HBt|HBp] [最後のT]   # 第302期 Codex 向け: 台本の並び
    dotnet run --project BattleSim -c Release 0 hisa302 check             # 第302期 自己検査（定義・粛 ／ 痺れで黙る・叫びは出る・溜まり 60 ／ 捨てる ／ 端数・庇い・鼓舞の期限 ／ 重ね・PickOne・verbose・出来事 ／ 順・経路の名前）
    dotnet run --project BattleSim -c Release 0 hush303 p0 [seeds]        # 第303期 Phase 0: 粛の伝令（席・倒れたT・倒した駒・受けた攻撃の内訳）／ 粛が倒れた後に決着した割合 ／ 第2波の手番の順。本体は `Modes/Hush303.cs`
    dotnet run --project BattleSim -c Release 0 hush303 cover [seeds]     # 第303期 §4 庇いの落ちの分解（庇いなし ／ 規定 ／ 空の庇い × 4 帯）と HC-d ／ HC-s（`docs/elite.md` のヒサ在席の行 × 近衛 ／ 大隊・seed 0..799）
    dotnet run --project BattleSim -c Release 0 hush303 hunt [seeds]      # 第303期 段1-A: 規定 ／ Q1 ／ Q3 ／ QA × 代表台 × 全波 ＋ 第2波の粛の伝令・身振り・戻った割り込み（台本）
    dotnet run --project BattleSim -c Release 0 hush303 wave2 [seeds]     # 第303期 標軸の行 × 第2波（第302期の規定 → 規定 → Q1 → Q3 → QA）と、粛が止めた動作
    dotnet run --project BattleSim -c Release 0 hush303 ver [seeds]       # 第303期 段1-B: HC-d ／ HC-s × 代表台 × 全波
    dotnet run --project BattleSim -c Release 0 hush303 cmp [seeds]       # 第303期 `compare` のヒサ在席の 10 行 × 版と (G2)
    dotnet run --project BattleSim -c Release 0 hush303 find [seeds=50]   # 第303期 Codex 向け: 身振り → 仇巡り ／ 一斉射撃 → 粛が倒れる → 声が戻る が揃った最初の seed
    dotnet run --project BattleSim -c Release 0 hush303 memo <台の一部> <1..5|guard|bat|boss> <seed> [S|Q1|Q3|QA|HCd|HCs|HCp|NC|P302] [最後のT]   # 第303期 Codex 向け: 台本の並び
    dotnet run --project BattleSim -c Release 0 hush303 check             # 第303期 自己検査（定義・粛で叫ばない ／ 倒れた後は叫ぶ・身振りの条件 ／ 層 ／ 羽・QA の最優先・HC-d ／ HC-s ／ 空の庇い・PickOne・verbose）
    dotnet run --project BattleSim -c Release 0 hush304 p0 [seeds]        # 第304期 Phase 0: 粛が単独の原因で止めた数（ターンごと）と HD10 ／ HD20 で砕けるT の見込み ／ 粛の保持者が受けた傷 ／ 騎士の斬り返しの機会。本体は `Modes/Hush304.cs`
    dotnet run --project BattleSim -c Release 0 hush304 ver [seeds]       # 第304期 代表台 × 本編 第1〜5波 × 粛の版（S ／ HB ／ HD10 ／ HD20 ／ HC ／ HCD・第2波の敵だけを差し替える）
    dotnet run --project BattleSim -c Release 0 hush304 wave2 [seeds]     # 第304期 標軸の行 × 第2波 × 版と、版ごとの中身（破れていたターン ／ 砕けたT と止めた内訳 ／ 騎士の斬り返し）
    dotnet run --project BattleSim -c Release 0 hush304 cmp [seeds]       # 第304期 `compare` 64 行 × 第2波 × 版・分布・§7 の得点・(G2)
    dotnet run --project BattleSim -c Release 0 hush304 find [seeds=50]   # 第304期 Codex 向け: 「ひび → 砕けた → 割り込みが戻る」（HD10）／「破れた → 割り込み → 戻った」（HB）が揃った最初の seed
    dotnet run --project BattleSim -c Release 0 hush304 memo <台の一部> <seed> [S|HB|HD10|HD20|HC|HCD] [最後のT]   # 第304期 Codex 向け: 第2波の台本の並び
    dotnet run --project BattleSim -c Release 0 hush304 check             # 第304期 自己検査（段0 の定義と庇いの見送り・版の定義・HB の破れ ／ 戻り・HD の 9 ／ 10 回・HC の止まる ／ 出る・PickOne・verbose）
    dotnet run --project BattleSim -c Release 0 hush305 p0 [seeds]        # 第305期 Phase 0: HC の戦で「止めた数 ＋ 止められた騎士の斬り返し」の累計 → HCD（10）／ HCD15 ／ HCD20 の砕けるT の見込み。本体は `Modes/Hush305.cs`（版と集計は `Hush304Diag` を使う）
    dotnet run --project BattleSim -c Release 0 hush305 ver [seeds]       # 第305期 代表台 × 本編 第1〜5波 × 5列（S ／ HD20 ／ HCD ／ HCD15 ／ HCD20）
    dotnet run --project BattleSim -c Release 0 hush305 wave2 [seeds]     # 第305期 標軸の行 × 第2波 × 5列（帯 50〜80% に ◎）と、砕けた戦 ／ T ／ ひびの内訳（味方 ／ 騎士）／ 砕けた後に通った行動
    dotnet run --project BattleSim -c Release 0 hush305 cmp [seeds]       # 第305期 `compare` 64 行 × 第2波 × 5列・分布・帯に入った行・(G2)
    dotnet run --project BattleSim -c Release 0 hush305 check             # 第305期 自己検査（HD15 の定義・14 ／ 15 回・止められた斬り返しのひび・第304期の数字の一致・PickOne・verbose）
    dotnet run --project BattleSim -c Release 0 hush306 play [seeds=50]   # 第306期 試遊の標の行 ＋ 標経済 × 規定の第2波（旧 → 規定・砕けた ／ 倒れた T・騎士の斬り返し・第305期の HCD15 との一致）。本体は `Modes/Hush306.cs`
    dotnet run --project BattleSim -c Release 0 hush306 cmp [seeds=200]   # 第306期 `compare` 64 行の第2波（旧 → 規定）と第305期の HCD15 との一致・(G2)
    dotnet run --project BattleSim -c Release 0 hush306 find [seeds=50]   # 第306期 Codex 向け: ひび 15 → 砕けた → 割り込み ／ 騎士を殴るひび ／ 砕けた後の斬り返し が揃った最初の seed
    dotnet run --project BattleSim -c Release 0 hush306 memo <台の一部> <seed> [最後のT]   # 第306期 Codex 向け: 規定の第2波の台本の並び
    dotnet run --project BattleSim -c Release 0 hush306 check             # 第306期 自己検査（規定の第2波 ＝ HCD15・旧の波の固定・先遣・PickOne・verbose）
    dotnet run --project BattleSim -c Release 0 som307 p0          # 第307期 Phase 0: 光の量の決め方（ツギの1ターン平均 ÷ 弾け × 5）・光の燃料の内訳（敵の駒 ／ 喚ばれたもの ／ 糸玉）と T1〜T8 の推移・粛の第2波で止まる見込み・ベニの台（数秒）。本体は `Modes/Som307.cs` ／ `Som307.Run.cs`
    dotnet run --project BattleSim -c Release 0 som307 compare     # 第307期 `compare` 64 行 × ソムの版 SH-a ／ SH-b（ソムの在席行だけ差し替える・規定の列と `docs/balance.md` の照合つき）
    dotnet run --project BattleSim -c Release 0 som307 boards      # 第307期 代表台 5 台 × ボス ／ 近衛 ／ 大隊 ／ 本編の5波 × 規定 ／ SH-a ／ SH-b（光の内訳・溢れ・ボスのターンごとの光・粛のひび・量の感度・元の勝ち台・対照 ソム → ドルガ）（数秒）
    dotnet run --project BattleSim -c Release 0 som307 gridboss <sha|shb>          # 第307期 ボスの格子（固定枠 クグ ＋ カタ ＋ ソム・探索枠2・ヒーラーを除く・規定 ／ 版を同じ台で・約 1 分）
    dotnet run --project BattleSim -c Release 0 som307 grid <guard|bat> <sha|shb>  # 第307期 精鋭の格子（固定枠 トウ ＋ ソム・探索枠3・ヒーラーを除く）
    dotnet run --project BattleSim -c Release 0 som307 log <台の名前の一部> <boss|guard|bat|1..5> <seed> <sh0|sha|shb|sha05|sha2|shb05|shb2> [件数]   # 第307期 1戦の光（`Spark`）と弾け・癒しの並び
    dotnet run --project BattleSim -c Release 0 som307 check       # 第307期 自己検査（定義・敵の側だけ・喚ばれたもの ／ 糸玉・倒れた後・粛 ／ 痺れ・SH-b の手番・ベニの反転・ヒーラーの一覧・規定で無風・verbose・PickOne・経路）。第308期からソムは旧の規定（`SomH307`）に固定
    dotnet run --project BattleSim -c Release 0 som308 p0          # 第308期 Phase 0: 規定（SH-a）の溢れの内訳（満タンに降った ／ 届いて余った・ターン・席）・衣の見込み（ターンの頭）と 4 割で捨てる見込み・ツギの板（数秒）。本体は `Modes/Som308.cs`
    dotnet run --project BattleSim -c Release 0 som308 compare     # 第308期 `compare` 64 行 × LV-a ／ LV-c ／ FO（ソムの在席行だけ差し替える）
    dotnet run --project BattleSim -c Release 0 som308 boards      # 第308期 代表台 5 台 × 8 波 × 規定 ／ LV-a ／ LV-c ／ FO（衣になった ／ 受け止めた ／ 捨てた・戦の終わりの衣・寄せ・ボスのターンごとの効き・元の勝ち台・対照 ソム → ドルガ）
    dotnet run --project BattleSim -c Release 0 som308 gridboss [lva|lvc|fo]       # 第308期 ボスの格子（第307期 `GridCore` ・候補も同じ・規定 ＋ 版）
    dotnet run --project BattleSim -c Release 0 som308 grid <guard|bat> <lva|lvc|fo>  # 第308期 精鋭の格子（固定枠 トウ ＋ ソム・探索枠3・ヒーラーを除く）
    dotnet run --project BattleSim -c Release 0 som308 check       # 第308期 自己検査（段0 の定義・ヒーラーの一覧・溢れだけが衣・通らない光は衣にならない・4割の上限・寄せの選び直し・衣の受け止め・規定で衣 0・verbose・PickOne）。第309期から規定の列（SH-a）は旧の規定（`SomH308`・`Common.Pin309`）に固定
    dotnet run --project BattleSim -c Release 0 som309 p0          # 第309期 Phase 0: `感電` 行の帳簿（ソムの光 ＋ 衣 ／ ツギの板 ＋ 応急処置 ＋ 回復・板が吸った量）× 8 波（数秒）。本体は `Modes/Som309.cs`
    dotnet run --project BattleSim -c Release 0 som309 pick        # 第309期 試遊の台を選ぶ（ボス・固定枠 クグ ＋ カタ ＋ ソム ＋ 組 トウ・クビ ／ クビ・ガン の 120 席・勝率 → 倒しT → 残った味方 → 名前の順）
    dotnet run --project BattleSim -c Release 0 som309 playtest    # 第309期 試遊・感電 光の盾 ／ 光の盾 重 × 8 波（勝率・倒しT・寿命・衣・対照 ソム → ドルガ）
    dotnet run --project BattleSim -c Release 0 som309 swap        # 第309期 ソム ↔ ツギ（同じ台・同じ席・同じ陣形・同じレリック）× 8 波（勝率・倒しT・寿命・上限・書いた量）と §4-3 の目安
    dotnet run --project BattleSim -c Release 0 som309 grid <boss|guard|bat>   # 第309期 固定枠の3枚目（ソム ／ ツギ）だけを入れ替えた格子（ボス 約 3 分・精鋭 約 15 分）
    dotnet run --project BattleSim -c Release 0 som309 memo [台の一部] [boss|guard|bat|1..5] [seed] [最初のT] [最後のT]   # 第309期 試遊の台の台本の抜粋（`PHASE291_CODEX_MEMO.md` §14）
    dotnet run --project BattleSim -c Release 0 som309 check       # 第309期 自己検査（段0 の定義・ヒーラーの一覧・試遊の2台と選び方の1位・同じ席の入れ替え・衣の有無・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 som310 p0          # 第310期 Phase 0: 規定のまま、シガの主目標が獣だった割合・獣の1戦・喚んだときの隣の帯電（T1〜T5）・ボスの火力の帳簿（数秒）。本体は `Modes/Som310.cs`
    dotnet run --project BattleSim -c Release 0 som310 boards      # 第310期 代表台 6 × 10 波（ボス ／ 近衛 ／ 大隊 ／ 九体 新兵 ／ 農兵 ／ 本編の5波）× 版（規定 ／ E1 ／ E2 ／ SG-f）・対照 ソム → ドルガ・格子を回す版の門（約 10 秒）
    dotnet run --project BattleSim -c Release 0 som310 compare     # 第310期 `compare` 64 行 × 版・動いた行と (G2)（約 20 秒）
    dotnet run --project BattleSim -c Release 0 som310 swap        # 第310期 ソム ↔ ツギ（第309期と同じ入れ替え・8 波）× 版・目安（約 10 秒）
    dotnet run --project BattleSim -c Release 0 som310 grid <E1|E2> <boss|guard|bat>   # 第310期 ソムの格子（第309期と同じ作り・ソムの側だけ・ボス 約 1 分・精鋭 約 10 分）
    dotnet run --project BattleSim -c Release 0 som310 memo [版] [台の一部] [boss|guard|bat|nine|1..5] [seed] [最初のT] [最後のT]   # 第310期 台本の抜粋（`PHASE291_CODEX_MEMO.md` §14-6）
    dotnet run --project BattleSim -c Release 0 som310 check       # 第310期 自己検査（版の定義・E1 ／ E2 の弾け・倒れた扱いにしない・起点 ＝ ソム・光・席で弾ける・SG-f・規定の不動・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 som311 p0          # 第311期 Phase 0: 規定（E2）のまま、4 割を切る被弾・前のターンの弾け（群れの見込み）・ボスの痺れの判定・動じない敵の有無（数秒）。本体は `Modes/Som311.cs`
    dotnet run --project BattleSim -c Release 0 som311 boards [版,…]   # 第311期 代表台 8 × 10 波 × 版（規定 ／ K-a ／ K-b ／ 群れ ／ 萎縮 ／ 重ね）・対照・格子の門（約 20 秒）。**予測のファイル `.tmp/p311/predict.md` が無いと走らない**（R397）
    dotnet run --project BattleSim -c Release 0 som311 compare     # 第311期 `compare` 64 行 × 版・(G2)（約 20 秒・同上）
    dotnet run --project BattleSim -c Release 0 som311 swap        # 第311期 ソム ↔ ツギ（第309期の入れ替え）× 版（約 10 秒・同上）
    dotnet run --project BattleSim -c Release 0 som311 grid <版> <boss|guard|bat>   # 第311期 ソムの格子（第310期と同じ作り）＋ 90% 以上の台の倒しT の分布（ボス 約 3 分・精鋭 約 12 分・同上）
    dotnet run --project BattleSim -c Release 0 som311 kubi        # 第311期 段2: クビの3つの守り（被ダメ −30% ／ 萎縮 ／ 漏れ）を1つずつ外した台・クビ → ドルガ ／ シガ（数秒・同上）
    dotnet run --project BattleSim -c Release 0 som311 memo <版> <台の一部> <boss|guard|bat|nine|1..5> <seed> <最初のT> <最後のT>   # 第311期 台本の抜粋（`PHASE291_CODEX_MEMO.md` §14-7）
    dotnet run --project BattleSim -c Release 0 som311 check       # 第311期 自己検査（段0 の定義・版の定義・緊急の線と1ターン1回・粛 ／ 痺れ・K-a の行き先・群れの式と1つの連鎖・萎縮・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 som312 beni        # 第312期 K-a のベニ対策: 火の型 ソラ→ソム × 10 波（勝率・倒しT・緊急・集めなかった連鎖・ソムの回復が反転した傷）（数秒）。本体は `Modes/Som312.cs`。**予測のファイル `.tmp/p312/predict.md` が無いと走らない**（R397）
    dotnet run --project BattleSim -c Release 0 som312 playtest    # 第312期 試遊の感電の台（7 台）× ボス ／ 近衛 ／ 大隊 ／ 九体 ／ 本編の5波・勝率と倒しT（数秒・同上）
    dotnet run --project BattleSim -c Release 0 som312 find        # 第312期 ベニ対策で集めなかった連鎖のある seed（台本の例を探す）
    dotnet run --project BattleSim -c Release 0 som312 memo <台の一部|火の型> <boss|guard|bat|nine|nine2|1..5> <seed> <最初のT> <最後のT>   # 第312期 台本の抜粋（`PHASE291_CODEX_MEMO.md` §14-8 ／ §14-9）
    dotnet run --project BattleSim -c Release 0 som312 check       # 第312期 自己検査（規定のソム ／ カタ ／ トウ ＝ 第311期の重ね・ベニ対策を盤で直に・実戦・試遊の2台・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 doha313 p0          # 第313期 Phase 0: 規定のドハで計数器 `PushCensus` を立てて、守り型 ／ 雷の型 × 8 波（ゴルムとドハの重なり・ドハの攻撃力の T2 と最大・ドハの手番・窓の肩代わりの分布・味方由来の割合）（1 秒）。本体は `Modes/Doha313.cs`
    dotnet run --project BattleSim -c Release 0 doha313 boards [seeds]   # 第313期 §4-2: 代表台 10 台 × 8 波 × 版（規定 ／ DP-a ／ DP-b ／ DP-c ／ ドルガ）・背を押した相手 ／ 上乗せ ／ 標の一撃・格子の門（7 秒）。**予測のファイル `.tmp/p313/predict.md` が無ければ走らない**
    dotnet run --project BattleSim -c Release 0 doha313 compare     # 第313期 §4-3: `compare` 64 行 × 版・(G2)（17 秒・同上）
    dotnet run --project BattleSim -c Release 0 doha313 grid <guard|boss> <a|b|c> [席=6] [seed=10]   # 第313期 §4-4: 第297期の「ドハが要る台」の格子（基準は規定のドハ・アタッカー ミサ ／ ザン ／ カタ ／ シガ）。第313期は門に届かず回していない
    dotnet run --project BattleSim -c Release 0 doha313 memo <台の一部> <boss|guard|bat|1..5> <seed> <規定|a|b|c>   # 第313期 台本の並び（`PHASE291_CODEX_MEMO.md` §15）
    dotnet run --project BattleSim -c Release 0 doha313 check       # 第313期 自己検査（最も肩代わりした味方に1回・同額は攻撃力 → 席・ドハ自身は選ばない・DP-b の上乗せ・DP-c の標・ギフトの中で押さない・連鎖の帳尻・verbose・計数器・PickOne ／ Roll なし・版の定義）
    dotnet run --project BattleSim -c Release 0 doha315 strikers    # 第315期 Phase 0 §3-1: 手番で殴る駒 ／ 殴らない駒（ロスター 52 枚・実測と定義 `BattleContext.StrikesOnTurn` の突き合わせ）（3 秒）。本体は `Modes/Doha315.cs`
    dotnet run --project BattleSim -c Release 0 doha315 p0          # 第315期 Phase 0: 規定のドハで計数器 `PushCensus` を立てて、窓の最多（狙われ ／ 第313期の肩代わり）と主目標の内訳・敵を強くした条件の段（3 秒）
    dotnet run --project BattleSim -c Release 0 doha315 boards [seeds]   # 第315期 §4-2: 代表台 5 × 8 波（守り型2台は【強】500/300 × 4 波も）× 版（規定 ／ DP-a ／ DP-b ／ DQ-a ／ DQ-b ／ ドルガ）（7 秒）。**予測のファイル `.tmp/p315/predict.md` が無ければ走らない**
    dotnet run --project BattleSim -c Release 0 doha315 compare     # 第315期 §4-3: `compare` 64 行 × DQ-a ／ DQ-b・(G2)（13 秒・同上）
    dotnet run --project BattleSim -c Release 0 doha315 grid <guard|boss> <a|b|pa|pb> [strong] [席=6] [seed=10]   # 第315期 §4-4: 第297期の「ドハが要る台」の格子（基準は規定のドハ・pa ／ pb は第313期の DP-a ／ DP-b・1本 8〜14 分）
    dotnet run --project BattleSim -c Release 0 doha315 memo <台の一部> <boss|guard|bat|1..5> <seed> <規定|pa|pb|qa|qb> [strong]   # 第315期 台本の並び（`PHASE291_CODEX_MEMO.md` §15-4）
    dotnet run --project BattleSim -c Release 0 doha315 diff <台の一部> <boss|guard|bat|1..5> <版A> <版B> [strong]   # 第315期 2つの版で勝敗が割れた seed と、その seed の押した相手 ／ 送り出された手番の与ダメ ／ 上乗せ
    dotnet run --project BattleSim -c Release 0 doha315 check       # 第315期 自己検査（主目標の量で最多・中継 ／ 味方由来は数えない・庇いの前の主目標・殴らない駒 ／ 支援拒否を飛ばす・相手なしで殴る・DQ-b の上乗せ・ギフトの中で押さない・帳尻・verbose・計数器・PickOne ／ Roll なし・版の定義）
    dotnet run --project BattleSim -c Release 0 som317 p0          # 第317期 Phase 0: 規定のソム（E2）× 代表台 7 × 10 波・敵の手でこちらに付く感電・裏切りの一撃の相手の見込み（SB-a ＋ 計数器 `ThrowCensus`）・味方の感電の行き先・死の読み手（6 秒）。本体は `Modes/Som317.cs`
    dotnet run --project BattleSim -c Release 0 som317 boards [版,…]  # 第317期 §5-2: 代表台 7 × 10 波 × 版（規定 ／ SB-a ／ BT-a ／ BT-b ／ BT-c ／ BD-E2・名前で BD-BTa ／ BD-BTb ／ BD-BTc ／ 上限の版 BD-E2c ／ BD-BTbc ／ BD-BTcc）・獣 ／ 裏切りの一撃 ／ 避雷針 ／ 獣の死（ハギ）の内訳（20 秒）。**予測のファイル `.tmp/p317/predict.md` が無ければ走らない**（R397）
    dotnet run --project BattleSim -c Release 0 som317 compare [版,…] # 第317期 §5-3: `compare` 64 行 × 版・(G2)（50 秒・同上）
    dotnet run --project BattleSim -c Release 0 som317 grid <版|base> <boss|guard|bat>   # 第317期 §5-4: ソムの格子（第311期と同じ作り・固定枠 ボス クグ ＋ カタ ＋ ソム ／ 精鋭 トウ ＋ ソム・駒は規定・版のカタは固定枠のカタに当てる）（ボス 5〜6 分・精鋭 10〜20 分・同上）
    dotnet run --project BattleSim -c Release 0 som317 memo <版> <台の一部> <boss|guard|bat|nine|nine2|1..5> <seed> <T0> <T1>   # 第317期 台本の並び（裏切りの一撃 ／ 避雷針 ／ 弾けて消えた）
    dotnet run --project BattleSim -c Release 0 som317 find        # 第317期 裏切りの一撃 ／ 避雷針 ／ 糸のある seed
    dotnet run --project BattleSim -c Release 0 som317 check       # 第317期 自己検査（段0 の規定化・BT-a の投げ方 ／ 糸・避雷針の範囲 ／ 痺れ ／ 粛 ／ 倒れた・BT-c・BD の読み手と外した札・緊急・計数器・verbose・PickOne ／ Roll なし・経路）
    dotnet run --project BattleSim -c Release 0 som318 p0          # 第318期 Phase 0: BT-a（新しい規定 ＝ BD の上）× 代表台 7 × 10 波・投げた雷の相手（帯電していた ／ いない × 駒）・シガ（帯電していない）・クグ（糸 ／ 帯電）・粛・投げた獣の隣の敵（7 秒）。本体は `Modes/Som318.cs`
    dotnet run --project BattleSim -c Release 0 som318 boards [版,…]  # 第318期 §5-2: 代表台 7 × 10 波 × 版（規定 ／ BT-a ／ CR-a ／ CR-b ／ CR-a+SG ／ CR-b+SG）・裏切りの雷 ／ 共鳴返し ／ 走る ／ 打ち返し ／ 獣 ／ 獣の死の内訳（20 秒）。**予測のファイル `.tmp/p318/predict.md` が無ければ走らない**（R397）
    dotnet run --project BattleSim -c Release 0 som318 compare [版,…] # 第318期 §5-3: `compare` 64 行 × 版・(G2)（30 秒・同上）
    dotnet run --project BattleSim -c Release 0 som318 grid <版|base> <boss|guard|bat>   # 第318期 §5-4: ソムの格子（第311期と同じ作り・固定枠 ボス クグ ＋ カタ ＋ ソム ／ 精鋭 トウ ＋ ソム・駒は規定・版のシガは候補のシガに当てる）（ボス 5〜10 分・精鋭 15〜30 分・同上）
    dotnet run --project BattleSim -c Release 0 som318 noise <版> <台の一部|shield> <波> <from> <n>   # 第318期 別の seed の帯で規定と版を並べる
    dotnet run --project BattleSim -c Release 0 som318 memo <版> <台の一部|shield|hagi|win> <boss|guard|bat|nine|nine2|1..5> <seed> <T0> <T1>   # 第318期 台本の並び（共鳴 ／ 走る ／ 共鳴返し ／ 共鳴が止まった ／ 打ち返し）
    dotnet run --project BattleSim -c Release 0 som318 find        # 第318期 共鳴返し ／ 打ち返しのある seed
    dotnet run --project BattleSim -c Release 0 som318 check       # 第318期 自己検査（段0 の規定化と固定・CR-a の跳ね返り ／ 粛 ／ 痺れ ／ 組み付き・CR-b の走る・SG の打ち返し ／ 粛 ／ 痺れ・判定の順・緊急・verbose・PickOne ／ Roll なし・経路）
    dotnet run --project BattleSim -c Release 0 som319 p0          # 第319期 Phase 0: 新しい規定（ソム CR-b ＋ シガ SG）× 代表台 7 × 10 波・立った獣の行方（跳ね返り ／ 打ち返し ／ 誰も受け止めず ／ 粛 ／ 投げる前に弾けた・その後）・第2波の時間の形（決着T・ターンごとの投げ ／ 帯電 ／ 立った ／ 残った）・立った獣の後の連鎖・ソムが倒れる経緯（5 秒）。本体は `Modes/Som319.cs`
    dotnet run --project BattleSim -c Release 0 som319 boards [版,…]  # 第319期 §5-2: 代表台 7 × 10 波 × 版（規定 ／ 旧 BD-E2 ／ WS-a ／ WS-a3 ／ WS-b・`old` ／ `base` も可）・獣の行方 ／ 暴発 ／ 味方の感電・§5-4 の門（15〜50 秒）。**予測のファイル `.tmp/p319/predict.md` が無ければ走らない**（R397）
    dotnet run --project BattleSim -c Release 0 som319 compare [版,…] # 第319期 §5-3: `compare` 64 行 × 版・基準は規定・(G2)（20 秒・同上）
    dotnet run --project BattleSim -c Release 0 som319 grid <版|base|old> <boss|guard|bat>   # 第319期 §5-4: ソムの格子（第311期と同じ作り・駒は規定）（同上）
    dotnet run --project BattleSim -c Release 0 som319 noise <版> <台の一部|shield|hagi|shock|win|fire> <波> <from> <n>   # 第319期 別の seed の帯で 旧 ／ 規定 ／ 版を並べる
    dotnet run --project BattleSim -c Release 0 som319 memo <版> <台の一部|shield|hagi|shock|win|fire> <boss|guard|bat|nine|nine2|1..5> <seed> <T0> <T1>   # 第319期 台本の並び（投げて暴発 ／ 序盤の弾け）
    dotnet run --project BattleSim -c Release 0 som319 check       # 第319期 自己検査（段0 の規定化と固定・規定の立つ ／ 共鳴 ／ 打ち返し・WS-a の境・WS-b の暴発の並び ／ 二重に弾けない ／ 粛 ／ 糸 ／ 実戦で手番を越えない ／ 群れは1体ずつ・verbose・版の定義・PickOne ／ Roll なし）
    dotnet run --project BattleSim -c Release 0 som320 cand        # 第320期 §3: 瓦礫の台の候補 4 × 10 波（獣の弾けから拾ったツギの瓦礫 ／ 勝率）・試遊に載せる台を決めた表（数秒）
    dotnet run --project BattleSim -c Release 0 som320 boards      # 第320期 §3: 足した試遊の台 3（打ち返し ／ 追い打ち ／ 瓦礫）× 10 波・勝率と狙いの出来事 /戦（seed 0..199・数秒）
    dotnet run --project BattleSim -c Release 0 som320 guide       # 第320期 §4: 既存の試遊の感電の台 × 10 波（`design/PLAYTEST_GUIDE_SHOCK.md` の数字の出どころ）
    dotnet run --project BattleSim -c Release 0 som320 memo <台の一部> <boss|guard|bat|nine|nine2|1..5> <seed>   # 第320期 試遊の台の1戦から狙いの出来事（投げる ／ 暴発 ／ 打ち返し ／ 追い打ち ／ 瓦礫 ／ 味方の Highlight）だけを抜いた台本
    dotnet run --project BattleSim -c Release 0 som320 check       # 第320期 自己検査（規定のソム ＝ WS-b と固定 `Pin319`・粛で止まった共鳴返しも暴発・試遊の3台・部分一致・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 shiga321 p0          # 第321期 段1 Phase 0: 規定のシガ × 代表台 5 × 10 波・蓄電の付き方（書き手別）／ 上限で捨てた ／ 使った ／ T5〜T20 の蓄電・鞭の内訳（手番 ／ 割り込み ／ 打ち返しの振りと与ダメ）・割り込みの蓄電不足（数秒）。本体は `Modes/Shiga321.cs`
    dotnet run --project BattleSim -c Release 0 shiga321 boards [版,…]   # 第321期 段1 §1-5: 代表台 5 × 10 波 × 版（規定 ／ SA ／ SA+ ／ SA+k・ASCII は base ／ sa ／ sap ／ sapk）・倒しT・シガの与ダメとカタ ／ ソムとの比・蓄電の推移・1振り ／ 1ターンの最大・味方 ÷ 回復・対照（シガ → ドルガ）・格子を回す版（10 秒）。**予測のファイル `.tmp/p321/predict.md` が無ければ走らない**（R397）
    dotnet run --project BattleSim -c Release 0 shiga321 compare [版,…]  # 第321期 段1 §1-7: `compare` 64 行 × 版（基準は規定のシガ・(G2) つき・25 秒）
    dotnet run --project BattleSim -c Release 0 shiga321 grid <boss|guard> <版>   # 第321期 段1 §1-7: シガのいる台の格子（第316期と同じ作り・固定枠 シガ ＋ カタ ＋ ソム・探索枠2・席 120・駒はいまの規定・倒しT つき）
    dotnet run --project BattleSim -c Release 0 shiga321 memo <台の一部> <波> <seed> <版>   # 第321期 段1 §3: シガの連撃の台本（`ShockGauge 連撃` ／ `Attack` ／ `Damage` ／ 電気鞭）
    dotnet run --project BattleSim -c Release 0 shiga321 check       # 第321期 段1 自己検査（定義・攻撃力と回数・上限なし ／ 使わない ／ 使う・手番 ／ 割り込み ／ 打ち返しの回数・電気鞭は1回目だけ・怖気は1回・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 hisa321 p0           # 第321期 段2 Phase 0: 規定のヒサ × 試遊・標 5 台 × 8 波・溢れ ／ 玉 ／ 捨てた溢れ ／ 手番の号令の層 ／ 羽・叫びが羽の中で起きる割合・吐き出しの口（数秒）。本体は `Modes/Hisa321.cs`
    dotnet run --project BattleSim -c Release 0 hisa321 boards [版,…]    # 第321期 段2 §2-5: 試遊・標 5 台 × 8 波 × 版（規定 ／ HQ-a ／ HQ-b ／ 上限の版 HQ-a3 ／ a6 ／ a9 ／ b3 ／ b6 ／ b9・ASCII は base ／ qa ／ qb ／ qa3 …）・号令の回数 ／ 層 ／ 羽・1巡の最大・張り付き・対照（ヒサ → ドルガ）（10〜30 秒）。**予測のファイルが無ければ走らない**
    dotnet run --project BattleSim -c Release 0 hisa321 compare [版,…]   # 第321期 段2 §2-7: `compare` 64 行 × 版（基準は規定のヒサ・(G2) つき・35 秒）
    dotnet run --project BattleSim -c Release 0 hisa321 memo <台の一部> <波> <seed> <版>   # 第321期 段2 §3: 吐き出しの台本（叫び → 玉 → まとまりが閉じる → 層 → 号令「あふれ」→ 羽）
    dotnet run --project BattleSim -c Release 0 hisa321 check        # 第321期 段2 自己検査（定義・閉じた直後に吐く ／ 内側では吐かない・羽を呼ぶ・捨てない・手番の号令なし・HQ-b・上限の版・痺れ ／ 粛で持ち越す・verbose）
    dotnet run --project BattleSim -c Release 0 shiga322 p0          # 第322期 Phase 0: 規定のシガ（SA）× 代表台 5 × 10 波・鞭が感電した敵に入った回数（手番 ／ 割り込み ／ 打ち返し）・起点で弾けて消えた感電・ほかの駒の一撃が先に届いた割合・敵の痺れ ／ 失った手番 ／ 動けず倒れた・勇者の萎縮（数秒）。本体は `Modes/Shiga322.cs`
    dotnet run --project BattleSim -c Release 0 shiga322 boards [版,…]   # 第322期 §5-2: 代表台 5 × 10 波 × 版（規定 ／ SA-SD ／ SA+ ／ SA+-SD・ASCII は base ／ sd ／ sap ／ sapsd）・倒しT・シガの与ダメと比・起爆の効き（弾け ／ 連鎖 ／ 雷雲 ／ 光）・ボス（勇者の萎縮 ／ 勇者 → 味方 ／ 味方 ÷ 回復）・縛りすぎの兆し・格子を回す版（10 秒）。**予測のファイル `.tmp/p322/predict.md` が無ければ走らない**（R397）
    dotnet run --project BattleSim -c Release 0 shiga322 compare [版,…]  # 第322期 §5-3: `compare` 64 行 × 版（基準は規定のシガ ＝ SA・(G2) つき・20 秒）
    dotnet run --project BattleSim -c Release 0 shiga322 grid <boss|guard> <版>   # 第322期 §5-4: シガのいる台の格子（第321期と同じ作り・固定枠 シガ ＋ カタ ＋ ソム・駒はいまの規定）
    dotnet run --project BattleSim -c Release 0 shiga322 memo <台の一部> <波> <seed> <版>   # 第322期 §6: 鞭 → 弾ける（`ShockSpent 残る`）→ 次のターン頭の `StatusSnapshot 雷`
    dotnet run --project BattleSim -c Release 0 shiga322 check       # 第322期 自己検査（段0 の規定化・旧の定義と固定・SD: 残る ／ 連鎖のほかは消える ／ ほかの一撃では消える ／ 1振り1回 ／ 割り込みの入れ子なし・SA+-SD の各振り・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 tou323 p0            # 第323期 §1-4 ／ §2-3 Phase 0（規定のトウ）: 頭に帯電した駒に粉が落ちた回数・見張りの敵が次に弾けるまで ／ 隣の数・漏れがカタ ／ クグに落ちた回数・味方の弾け・粉の付いた駒の乾いた隣・TP-a の伝染した敵の次の弾け・トウの手番の値打ち（5 秒）
    dotnet run --project BattleSim -c Release 0 tou323 boards [版,…]  # 第323期 §3-2: 代表台 5 × 10 波 × 版（規定 ／ TD-a ／ TD-b ／ TD-a焼 ／ TD-b焼 ／ TD-0 ／ TP-a ／ TP-b・ASCII は base ／ tda ／ tdb ／ tdab ／ tdbb ／ td0 ／ tpa ／ tpb・重ねた版 tdtp）と対照（トウ → グザ ／ ドルガ）・濃さ ／ 返す働き ／ 伝染 ／ マイナス・強すぎの兆し・格子を回す版（11 秒）。**予測のファイル `.tmp/p323/predict.md` が無ければ走らない**（R397）
    dotnet run --project BattleSim -c Release 0 tou323 compare [版,…] # 第323期 §3-3: `compare` 64 行 × 版（基準は規定・(G2) つき・30 秒）
    dotnet run --project BattleSim -c Release 0 tou323 grid <boss|guard> <版>   # 第323期 §3-5: トウのいる台の格子（固定枠 トウ ＋ カタ・ボスはさらにソム・探索枠は残り・近衛は席 30 通り・「トウが要る」＝ 50% 以上かつトウ → グザで半分以下）
    dotnet run --project BattleSim -c Release 0 tou323 memo <台の一部> <波> <seed> <版>   # 第323期 §4: 濃さ ／ 移した ／ 流した ／ 濃さ・弾けた ／ 焼いた ／ 粉の印 ／ 伝染 の台本の並び
    dotnet run --project BattleSim -c Release 0 tou323 check         # 第323期 自己検査（版の定義・頭に帯電した駒だけ +1・放電 8 ×（1 ＋ n）・TD-a は 0 ／ TD-b は残る・焼は本人に 8 × n・カタ ／ クグが返す（TD-0 は返さない）・伝染と同じ連鎖では弾けない・TP-b の印・敵味方・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 tou324 p0            # 第324期 §3 Phase 0（第323期の版だけ）: TP-a の本編の落ちのうち味方の側の伝染の分・TP-a′ が責め苦 × 第5波で落ちた理由・TD-b焼 の味方の濃さと焼（1 秒）
    dotnet run --project BattleSim -c Release 0 tou324 boards [版,…]  # 第324期 §4-2: 代表台 5 × 10 波 × 版（規定 ／ TP-a ／ TD-b焼 ／ TP-e ／ TP-e′ ／ TD-b焼×TP-e ／ TD-b焼×TP-e′・ASCII は base ／ tpa ／ tdbb ／ tpe ／ tped ／ x ／ xd）・表は `tou323 boards` と同じ（10 秒）。**予測のファイル `.tmp/p324/predict.md` が無ければ走らない**（R397）
    dotnet run --project BattleSim -c Release 0 tou324 confirm       # 第324期 §4-2: 本編の第2 ／ 5波で規定より落ちたセルを seed 200..999 で測り直す（5 秒）
    dotnet run --project BattleSim -c Release 0 tou324 compare [版,…] # 第324期 §4-3: `compare` 64 行 × 版（30 秒）
    dotnet run --project BattleSim -c Release 0 tou324 grid <boss|guard> <版>   # 第324期 §4-4: 第323期と同じ作りの格子
    dotnet run --project BattleSim -c Release 0 tou324 memo <台の一部> <波> <seed> <版>   # 第324期 §5: 伝染 ／ 濃さ ／ 返す ／ 焼の並び
    dotnet run --project BattleSim -c Release 0 tou324 check         # 第324期 自己検査（版の定義・TP-e の印は敵にだけ ／ 漏れ先は帯電する ／ 味方が弾けても伝染しない・TP-e′ は弾けたばかりに移らない・重ねた版の4つが同じ盤で働く・戦の中で味方への伝染 ／ 印が 0・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 tou325 cand          # 第325期 §4: 試遊の2台の候補（トウ・カタ・クグ ＋ 2枚 × 席の2組（隣あり ／ 隣なし）× 近衛 ／ 大隊 ／ ボス・seed 0..39・同じ席の第324期の規定の差も）（約 1〜2 分）
    dotnet run --project BattleSim -c Release 0 tou325 boards        # 第325期 §4: 足した2台（試遊・感電 粉 隣あり ／ 隣なし）× 10 波・勝率と第324期の規定の勝率・伝染 ／ 返す ／ 味方の濃さ ／ 焼（seed 0..199・4 秒）
    dotnet run --project BattleSim -c Release 0 tou325 guide         # 第325期 §5: 試遊の感電の台 × 10 波（規定 ／ 第324期の規定の勝率の差・決着T）——手引きの数字（7 秒）
    dotnet run --project BattleSim -c Release 0 tou325 check         # 第325期 自己検査（規定 ＝ E3 の札と文面・旧の定義の固定と古い口・召喚獣の名前・足した2台・verbose）
    dotnet run --project BattleSim -c Release 0 dense326 p0s         # 第326期 §2-1 段0 の Phase 0: ポンの台 × ボス × seed 10 の怖気の抜き書き・シガのいる代表台 × 10 波で怖気の判定の4つ（当たる前 ／ 後の「動けない」）・段0 前 → 後（6 秒）
    dotnet run --project BattleSim -c Release 0 dense326 p0          # 第326期 §3-2 本体の Phase 0: 勇者が浴びた放電の出し手と濃さ・糸玉・精鋭と味方の受け手の濃さ（5 秒）
    dotnet run --project BattleSim -c Release 0 dense326 boards [版,…]   # 第326期 §5-1: 代表台 9 × 10 波 × 版（規定 ／ DR-a ／ DR-b ／ DR-b＋SA+）・ボスの1ターンの与ダメ ／ 回復・出どころ（14 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 dense326 compare [版,…]  # 第326期 §5-2: `compare` 64 行 × 版（18 秒）
    dotnet run --project BattleSim -c Release 0 dense326 grid <boss|guard> <版>   # 第326期 §5-3: 格子（固定枠 トウ ＋ カタ・ボスはさらにソム・いまの規定）（11〜23 分）
    dotnet run --project BattleSim -c Release 0 dense326 memo [波] [seed] [版]    # 第326期 §6: ポンの台の放電の並び（`ReceiverDensity`）
    dotnet run --project BattleSim -c Release 0 dense326 log [波] [seed] [版]     # 第326期: ポンの台の1戦のログ
    dotnet run --project BattleSim -c Release 0 dense326 check       # 第326期 自己検査（段0 の札・固定の口・感電 ／ 萎縮 ／ 動ける主目標の怖気・DR の量（敵 ／ 味方 ／ 糸）と表示の欄・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 dust327 p0           # 第327期 §3 Phase 0: ポンの台 × ボスの勇者の隣の糸玉（ターンごと）・粉は糸玉に落ちるか（DX の確かめ）（1 秒）
    dotnet run --project BattleSim -c Release 0 dust327 boards [版,…]   # 第327期 §5: 代表台 5 × 5 波（ボス ／ 近衛 ／ 大隊 ／ 本編 第2 ／ 5波）× 版（規定 ／ DX ／ DX＋電池 ／ DX＋隣帯電 ／ DX＋全部）・seed 0..99（軽い期）・勇者が浴びたダメージの内訳・糸玉の濃さ・強すぎの兆し（3 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 dust327 compare [版,…]  # 第327期 §5: `compare` 64 行 × 版（基準は規定 ＝ DR-a・21 秒）
    dotnet run --project BattleSim -c Release 0 dust327 log [波] [seed] [版]     # 第327期: ポンの台の1戦のログ（版 base ／ dx ／ dxb ／ dxn ／ dxall）
    dotnet run --project BattleSim -c Release 0 dust327 check        # 第327期 自己検査（定義と固定の口・爆発の量と行き先（敵 ／ 味方 ／ 糸玉）・爆発で弾けない ／ 爆発は爆発を呼ばない・糸玉に粉・電池・隣帯電・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 settle328 p0          # 第328期 §3 Phase 0: 糸の台がボスに勝てない理由（旧 ／ 新・決着T の分布・勇者の残り HP・倒れた駒の順）（1 秒）
    dotnet run --project BattleSim -c Release 0 settle328 boards      # 第328期 §5: 代表台 7 × 10 波 × 旧（第327期の規定）／ 新・seed 0..199・ボスの内訳・強すぎの兆し（15 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 settle328 grid        # 第328期 §5: 格子1本（ボス・固定枠 トウ ＋ クグ・探索枠3・席 30）・4T 未満の台
    dotnet run --project BattleSim -c Release 0 settle328 log [台] [波] [seed] [old|new]   # 第328期: 1戦のログ（台 pon ／ whip ／ shield ／ near ／ ito ／ torment ／ shock）
    dotnet run --project BattleSim -c Release 0 settle328 check       # 第328期 自己検査（定義と固定の口・規定のトウで爆発 ／ 糸玉に粉・規定のクグで電池・旧では起きない・試遊の台・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 fuse329 p0            # 第329期 §3 Phase 0: 規定 × ポンの台（近衛 ／ 大隊 ／ ボス）・トウの1手番に粉が落ちた敵（主目標 ／ 舞う先・新しく ／ すでに帯電）・主目標の隣の敵の数・弾けた敵の濃さ・爆発の回数・粉の印は残るか（1 秒）
    dotnet run --project BattleSim -c Release 0 fuse329 boards [版,…]   # 第329期 §5: 代表台 5 × 5 波（ボス ／ 近衛 ／ 大隊 ／ 本編 第2 ／ 5波）× 版（規定 ／ PB-a ／ PB-a＋b ／ PB-c ／ PB-全部）・seed 0..99（軽い期）・爆竹の量（爆発 ／ 1つの連鎖で爆ぜた駒 ／ 印のある敵）・強すぎの兆し（5 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 fuse329 compare [版,…]  # 第329期 §5: `compare` 64 行 × 版（基準は規定・21 秒）
    dotnet run --project BattleSim -c Release 0 fuse329 log [波] [seed] [版]     # 第329期: ポンの台の1戦のログ（版 base ／ a ／ ab ／ c ／ abc）
    dotnet run --project BattleSim -c Release 0 fuse329 check         # 第329期 自己検査（定義・PB-a の量と条件（敵 ／ 味方 ／ 糸玉）・PB-b の印（帯電しない・同じ放電で二度爆ぜない・次の放電で爆ぜる）・PB-c の2歩目・印は弾けても残る・試遊の台・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 settle330 boards      # 第330期 §4: 代表台 5 × 10 波 × 旧（`TouH328`）／ 新（PB-a ＋ b）・seed 0..199・爆竹の量・ボス・勝率 ／ 決着T・強すぎの兆し（5 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 settle330 grid        # 第330期 §4: 格子1本（近衛・固定枠 トウ ＋ カタ・探索枠3・席 30）・1T 決着 5% 以上の台・決着T の上位10台
    dotnet run --project BattleSim -c Release 0 settle330 log [台] [波] [seed] [old|new]   # 第330期: 1戦のログ（台 pon ／ whip ／ shield ／ near ／ torment）
    dotnet run --project BattleSim -c Release 0 settle330 check       # 第330期 自己検査（定義と固定の口・規定のトウで PB-a ／ PB-b・旧（`TouH328`）では起きない・試遊の台・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 stun331 p0            # 第331期 §3 Phase 0: 規定 × ポンの台（近衛 ／ 大隊 ／ 第2 ／ 5波 ／ ボス）・敵の手番を感電の痺れで失った割合・続けて失った最長・1体が1ターンに弾けた回数・ソムの破片（得た ／ 使った ／ 溢れた）・味方が受けた攻撃（1 秒）
    dotnet run --project BattleSim -c Release 0 stun331 boards [版,…]   # 第331期 §5: 代表台 5 × 5 波 × 版（規定 ／ ST-a ／ ST-b ／ ST-c）・seed 0..99・痺れの割合・破片・勝率 ／ 決着T・シガの2倍の理由（4 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 stun331 compare [版,…]  # 第331期 §5: `compare` 64 行 × 版（基準は規定・16 秒）
    dotnet run --project BattleSim -c Release 0 stun331 log [波] [seed] [版]     # 第331期: ポンの台の1戦のログ（版 base ／ a ／ b ／ c）
    dotnet run --project BattleSim -c Release 0 stun331 check         # 第331期 自己検査（定義・ST-a ／ ST-b（萎縮・縛られた的）／ ST-c（判定は1ターン1回・乱数も引かない）・ボスは今のまま・試遊の台・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 veil332 p0            # 第332期 §4 Phase 0: ソムの衣に頼ってボスに勝つ台（衣を外したソムと比べる）・ソム ＋ ツギの台（瓦礫）の衣 ／ 板の割合（2 秒）
    dotnet run --project BattleSim -c Release 0 veil332 boards [版,…]   # 第332期 §6: 代表台 7 × 5 波 × 版（規定 ＝ LV-a ／ LV-c ／ LV-d）・seed 0..99・衣（得た ／ 受け止めた ／ 捨てた ／ 消えた ／ 残り）・衣 ／ 板の割合・勝率 ／ 倒れた味方・段0 の痺れの割合（5 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 veil332 compare [版,…]  # 第332期 §6: `compare` 64 行 × 版（基準は段0 入りの規定・13 秒）
    dotnet run --project BattleSim -c Release 0 veil332 log [台] [波] [seed] [版]   # 第332期: 1戦のログ（台は pon か代表台の名前・版 base ／ c ／ d）
    dotnet run --project BattleSim -c Release 0 veil332 check         # 第332期 自己検査（定義と固定の口・段0 の ST-c（規定で働き旧で働かない）・LV-a ／ LV-c（4割まで・板と合算）／ LV-d（次の雨の頭で衣だけ消える・帳簿・瓦礫拾いは拾わない）・試遊の台・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 settle333 boards      # 第333期 §4: 代表台 7 × 5 波 × 旧（`SomH332`）／ 新（LV-c）・seed 0..99・ボスの勝率 ／ 倒しT と最初に倒れた味方・動いたセル・ソムの破片・瓦礫の衣 ／ 板（3 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 settle333 log [台] [波] [seed] [old|new]   # 第333期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 settle333 check       # 第333期 自己検査（定義と固定の口・規定のソムで衣は4割まで ／ 旧は上限なし・試遊の台・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 zan334 p0             # 第334期 §3 Phase 0: 守り型 × 5 波（＋ 強くした近衛 ／ 大隊）のザンの割り込みの内訳（直 ／ ドハ経由 ／ ゴルム経由 ／ 濡れ衣）・駒ごとの与ダメ・ゴルム ／ ドハ ／ ミサ・段0 の前後（5 秒）
    dotnet run --project BattleSim -c Release 0 zan334 boards [版,…]    # 第334期 §6: 代表台 5 × 5 波（守り型は ＋ 強くした近衛 ／ 大隊）× 版（規定 ／ ZC-a ／ b ／ c ／ d）・seed 0..99（6 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 zan334 compare [版,…]   # 第334期 §6: `compare` 64 行 × 版（基準は段0 入りの規定・32 秒）
    dotnet run --project BattleSim -c Release 0 zan334 log [台] [波] [seed] [版]   # 第334期: 1戦のログ（台は guard か代表台の名前・波 boss ／ guard ／ bat ／ 2 ／ 5 ／ sguard ／ sbat・版 base ／ a ／ b ／ c ／ d）
    dotnet run --project BattleSim -c Release 0 zan334 check          # 第334期 自己検査（段0 の定義 ／ 鏃 ／ 固定の口・鏃は旧と台本が全行同じ・ZC-a ／ b ／ c ／ d の規則を盤を直に組んで・試遊の台・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 doha335 p0            # 第335期 §3 Phase 0: 守り型 × 5 波（＋ 強くした近衛 ／ 大隊）のドハが倒れる割合 ／ 倒れた時点の肩代わりの累計・ドハへの直の一撃（ゴルムが引き受けた分）・ゴルムの力の行き先（1 秒）
    dotnet run --project BattleSim -c Release 0 doha335 boards [版,…]   # 第335期 §6: 代表台 6 × 5 波（守り型は ＋ 強くした近衛 ／ 大隊）× 版（規定 ／ DM-a ／ DM-c ／ DM-c＋ゴルム ／ GL）・seed 0..99（5 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 doha335 compare [版,…]  # 第335期 §6: `compare` 64 行 × 版（基準は段0 入りの規定・39 秒）
    dotnet run --project BattleSim -c Release 0 doha335 log [台] [波] [seed] [版]   # 第335期: 1戦のログ（台は guard か代表台の名前・波 boss ／ guard ／ bat ／ 2 ／ 5 ／ sguard ／ sbat・版 base ／ a ／ c ／ cg ／ gl）
    dotnet run --project BattleSim -c Release 0 doha335 check         # 第335期 自己検査（段0 の定義 ／ 固定の口 ／ 中継で仇討ちしない・DM-a ／ DM-c ／ 飲み干す ／ GL の規則を盤を直に組んで・試遊の台・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 settle336 boards      # 第336期 §4: 代表台 4（守り型 ／ 雷の型 ／ 反撃改 ／ 反撃改2）× 5 波 × 旧（`DohaH335`）／ 新（DM-a）・seed 0..99・勝率 ／ 決着T ／ 倒れた味方・等分の回数 ／ 量 ／ 欠片で倒れた駒（1 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 settle336 log [台] [波] [seed] [old|new]   # 第336期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 settle336 check       # 第336期 自己検査（定義と固定の口・試遊の台・規定で等分が起き旧で起きない・再入の止め・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 mark337 p0            # 第337期 §3 Phase 0: 守り型 × 近衛 ／ 大隊 ／ 第2波 ／ 第5波 の標の付いた敵が倒れた回数 ／ 層 ／ 隣・標を追えずに飛んだ羽（1 秒）
    dotnet run --project BattleSim -c Release 0 mark337 boards [版,…]   # 第337期 §5: 代表台 5 × 5 波（守り型は ＋ 強くした近衛 ／ 大隊）× 版（規定 ／ MI-b ／ MI-b＋羽 ／ MI-a）・seed 0..99・仇の連鎖の量・羽・勝率 ／ 決着T・壊れの兆し（3 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 mark337 compare [版,…]  # 第337期 §5: `compare` 64 行 × 版（16 秒）
    dotnet run --project BattleSim -c Release 0 mark337 log [台] [波] [seed] [版]   # 第337期: 1戦のログ（版 base ／ b ／ bf ／ a）
    dotnet run --project BattleSim -c Release 0 mark337 check         # 第337期 自己検査（版の定義と試遊の台・MI-b ／ ＋羽 ／ MI-a の規則を盤を直に組んで・割り込みにならない・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 settle338 boards      # 第338期 §4: 代表台 5（守り型 ／ ボス台 ／ 循環 ／ 三人組 ／ 標経済）× 5 波 × 旧（`HisaH337`）／ 新（MI-b）・seed 0..99・勝率 ／ 決着T ／ 倒れた味方・守り型の引き継ぎ ／ 連鎖 ／ 標を追えない羽（1 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 settle338 log [台] [波] [seed] [old|new]   # 第338期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 settle338 check       # 第338期 自己検査（定義と固定の口・試遊の台・規定で引き継ぎが起き旧で起きない・verbose・第337期の MI-b と一致・PickOne）
    dotnet run --project BattleSim -c Release 0 grow339 p0            # 第339期 §3 Phase 0: 書き手なしの台（ゴルム・ドルガ・ドハ・ミサ・バン）× 5 波の乱射 ／ 味方に当たった ／ 味方が受けたダメージ・守り型の標の無い一振りの割合（1 秒）
    dotnet run --project BattleSim -c Release 0 grow339 boards [版,…]   # 第339期 §5: 代表台 5（守り型 ／ ボス台 ／ 三人組 ／ 標経済 ／ 書き手なし）× 5 波 × 版（規定 ／ FG-a ／ FG-b）・seed 0..99・怖さの育ち方（T1 ／ T3 ／ T5 ／ T7）・羽 ／ ミサの割合・勝率 ／ 決着T・壊れの兆し（1 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 grow339 compare [版,…]  # 第339期 §5: `compare` 64 行 × 版（16 秒）
    dotnet run --project BattleSim -c Release 0 grow339 log [台] [波] [seed] [版]   # 第339期: 1戦のログ（台 guard ／ nowriter か台の名前・版 base ／ a ／ b）
    dotnet run --project BattleSim -c Release 0 grow339 check         # 第339期 自己検査（版の定義と試遊の台・FG-a ／ FG-b を盤を直に組んで・規定の対照・境界で戻る・台本・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 settle340 boards      # 第340期 §4: 代表台 5（守り型 ／ ボス台 ／ 三人組 ／ 標経済 ／ 書き手なし）× 5 波 × 旧（`TomeH339`）／ 新（FG-b）・seed 0..99・勝率 ／ 決着T ／ 倒れた味方・書き手なしのターンごとの乱射 ／ 味方に当たった（1 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 settle340 log [台] [波] [seed] [old|new]   # 第340期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 settle340 check       # 第340期 自己検査（定義と固定の口・試遊の台・規定で羽が増え旧で増えない・verbose・第339期の FG-b と一致・PickOne）
    dotnet run --project BattleSim -c Release 0 credit341 seed7 [seed]  # 第341期 §3: 「試遊・感電 ポンの台」× ボス × seed 7（ポンが見た戦）の駒ごとの与 ／ 被 ／ 仕掛け(敵) ／ 仕掛け(味) ／ 仕掛けで受けた（1 秒）
    dotnet run --project BattleSim -c Release 0 credit341 avg         # 第341期 §3: 同じ台 × 近衛 ／ 大隊（seed 0..99）の駒ごとの与(敵) と仕掛け(敵)・割合（1 秒）
    dotnet run --project BattleSim -c Release 0 credit341 check       # 第341期 自己検査（爆発 ／ 焼を盤を直に組んで・戦の中で既存の計数と合う・トウ ／ クグのいない台で 0・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 kata342 p0            # 第342期 §3 Phase 0: ポンの台 ／ 光の盾 鞭 × 近衛 ／ 大隊 ／ ボスのカタの痺れ（割合・きっかけ）／ 雷雲 ／ 味方の弾け（0 秒）
    dotnet run --project BattleSim -c Release 0 kata342 boards [版,…]   # 第342期 §5: 代表台 4（ポンの台 ／ 光の盾 鞭 ／ 光の盾 ／ 感電）× 5 波 × 版（規定 ／ KT-b ／ ＋避雷針1発 ／ ＋避雷針跳ね）・seed 0..99・カタの働き ／ 駒ごとの割合 ／ 勝率 ／ 壊れの兆し（3 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 kata342 compare [版,…]  # 第342期 §5: `compare` 64 行 × 版（16 秒）
    dotnet run --project BattleSim -c Release 0 kata342 log [台] [波] [seed] [版]   # 第342期: 1戦のログ（台 pon ／ whip ／ shield か台の名前・版 base ／ b ／ r1 ／ rj）
    dotnet run --project BattleSim -c Release 0 kata342 check         # 第342期 自己検査（版の定義と試遊の台・KT-b ／ 避雷針 ／ 跳ねるを盤を直に組んで・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 golm343 s0            # 第343期 §2 段0: カタの代表台 4 × 5 波 × 旧（`KataH342`）／ 新（K3）・seed 0..99（1 秒）
    dotnet run --project BattleSim -c Release 0 golm343 p0            # 第343期 §4 Phase 0: ゴルムのいる台（compare ／ 試遊 29 行 ＋ 器具の中の2台）の手番の数 ／ 腹 ／ 呑める敵（2 秒）
    dotnet run --project BattleSim -c Release 0 golm343 boards [版,…]   # 第343期 §6: 代表台 5（守り型 ／ 突き出し ／ 逆しま+後備え ／ 感電にゴルム ／ 毒にゴルム）× 5 波 × 版（規定 ／ GT-a2 ／ a1 ／ a3）・seed 0..99（3 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 golm343 compare [版,…]  # 第343期 §6: `compare` 64 行 × 版（16 秒）
    dotnet run --project BattleSim -c Release 0 golm343 log [台] [波] [seed] [版]   # 第343期: 1戦のログ（台 guard ／ havoc ／ utsu ／ shock ／ poison・版 base ／ a2 ／ a1 ／ a3）
    dotnet run --project BattleSim -c Release 0 golm343 check         # 第343期 自己検査（段0 の定義 ／ 固定の口 ／ 戦の中・GT の版の定義と試遊の台・呑む ／ 吐く ／ 癒す ／ 膨れるを盤を直に組んで・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 sw344 boards [版,…]     # 第344期 §4: 代表台 5（golm343 と同じ）× 5 波 × 版（規定 ／ GT-a2 ／ SW-a ／ SW-b ／ SW-a＋b）・seed 0..99・ゴルムの手番の中身 ／ 勝率 ／ 還し ／ 壊れの兆し（3 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 sw344 compare [版,…]    # 第344期 §4: `compare` 64 行 × 版（上がった行 ／ セル・第五波 95% 超の行の数）（20 秒）
    dotnet run --project BattleSim -c Release 0 sw344 log [台] [波] [seed] [版]   # 第344期: 1戦のログ（版 base ／ gt ／ a ／ b ／ ab）
    dotnet run --project BattleSim -c Release 0 sw344 check           # 第344期 自己検査（版の定義と試遊の台・SW-a ／ SW-b ／ SW-a＋b を盤を直に組んで・吐き捨ては GT-a2 と同じ・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 rp345 s0                # 第345期 §2 段0: `compare` 64 行 × 旧（`GolmH344`）／ 新（規定 ＝ S3）／ 第344期の SW-a＋b（一致のセル数・旧 → 新の差）（13 秒）
    dotnet run --project BattleSim -c Release 0 rp345 boards [版,…]     # 第345期 §5: 代表台 5（golm343 と同じ）× 5 波 × 版（規定 ／ RP-a ／ RP-b ／ GA-a）・seed 0..99・ゴルムの手番の中身 ／ 勝率 ／ 還し ／ 壊れの兆し（3 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 rp345 compare [版,…]    # 第345期 §5: `compare` 64 行 × 版（上がった行 ／ セル・主判定19行の第五波・第五波 95% 超の行の数）（22 秒）
    dotnet run --project BattleSim -c Release 0 rp345 log [台] [波] [seed] [版]   # 第345期: 1戦のログ（版 base ／ a ／ b ／ ga）
    dotnet run --project BattleSim -c Release 0 rp345 check           # 第345期 自己検査（段0 の定義 ／ 固定の口 ／ 戦の中・版の定義と試遊の台・RP-a ／ RP-b ／ GA-a を盤を直に組んで・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 rp345 s346            # 第346期 §3: 規定（RP-b）の `compare` 64 行と第345期の RP-b（`GolmH345` の上でゴルムだけ `GolmRPb`）の一致・旧 → 規定の差・試遊・標 守り型 × ボス ／ 大隊 ／ 第2波（20 秒）
    dotnet run --project BattleSim -c Release 0 flow347 p0              # 第347期 §2 Phase 0: クグのいる台 13 ＋ 器具で組んだ台 2 × 5 波・seed 0..99・規定のクグが浴びた状態異常（種類 × 書き手 × 組み付き）（2 秒）
    dotnet run --project BattleSim -c Release 0 flow347 boards [版,…]   # 第347期 §5: 代表台 4 × 5 波 × 版（規定 ／ FL-a ／ FL-b ／ FL-c）・seed 0..99・流れた量 ／ クグの働き ／ 勝率 ／ 壊れの兆し（3 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 flow347 compare [版,…]  # 第347期 §5: `compare` 64 行 × 版（16 秒）
    dotnet run --project BattleSim -c Release 0 flow347 log [台] [波] [seed] [版]   # 第347期: 1戦のログ（台 pon ／ quick ／ heavy ／ poison ／ burn・版 base ／ a ／ b ／ c）
    dotnet run --project BattleSim -c Release 0 flow347 check           # 第347期 自己検査（定義・分類表・盤を直に組んで共通 ／ 版ごと・戦の中で流れなかった戦は規定と同じ・verbose・台本・試遊の台・PickOne）
    dotnet run --project BattleSim -c Release 0 inv348 axes            # 第348期 §3 軸の横並び: 代表台 20（10 軸 × 2）× 物差し 13 波（ボス ／ 近衛 ／ 大隊 ／ 本編 第2・4・5波 ／ 九体 ／ 的・一 ／ 的・九 ／ 強 第2〜5波）・seed 0..99・攻め ／ 守り（7 秒）
    dotnet run --project BattleSim -c Release 0 inv348 burn            # 第348期 §4 燃焼の内訳: ボルグの札を1枚ずつ外す ／ ボルグが受けた量の内訳 ／ ホタの手番の種類ごとの与ダメ ／ ホタの札を1枚ずつ外す（6 秒）
    dotnet run --project BattleSim -c Release 0 inv348 move            # 第348期 §5 移動の内訳: 移動の駒の働き（台本）／ 第232期の駒・被弾の燃焼なしと今（移動 ／ 燃焼の台）（5 秒）
    dotnet run --project BattleSim -c Release 0 inv348 roster          # 第348期 §2 立ち絵の無い 16 枚の表 ／ 読み書きする資源 ／ 資源の地図（状態キーの帳簿 `Inv348Out` ／ `Inv348In`・CounterProbe）（22 秒）
    dotnet run --project BattleSim -c Release 0 inv348 log <台> <波> [seed]   # 第348期: 1戦のログ（台は名前の頭か軸名・波 boss ／ guard ／ bat ／ 2 ／ 4 ／ 5 ／ nine ／ t1 ／ t9）
    dotnet run --project BattleSim -c Release 0 inv348 iso <台> <波> [seed]   # 第348期: 計数の規則を片方ずつ渡して1戦（自己検査の切り分け）
    dotnet run --project BattleSim -c Release 0 inv348 check           # 第348期 自己検査（計数の有無で勝敗 ／ 台本が変わらない・帳簿の帳尻・的の波・台と第232期の駒・PickOne）
    dotnet run --project BattleSim -c Release 0 burn349 s0              # 第349期 §2 段0: 試遊・燃焼 ポンの台 × ボス × seed 7（4ターン・生存5体）
    dotnet run --project BattleSim -c Release 0 burn349 seats [版]      # 第349期 §3-1 Phase 0: ボルグ ／ ホタ ／ ヒヨの席 60 × 埋め方 3 × ボス ／ 近衛 ／ 大隊・seed 0..19（3 秒）
    dotnet run --project BattleSim -c Release 0 burn349 p0              # 第349期 §3-2 Phase 0: ポンの台の与ダメと守りの出どころ（台本を読む・1 秒）
    dotnet run --project BattleSim -c Release 0 burn349 boards [版,…]   # 第349期 §6: 代表台 6 × 11 波 × 版（base ／ f ／ g ／ a ／ d ／ fd）・seed 0..99（7 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 burn349 seatsall        # 第349期 §6: 席の総当たり（ボス）× 版（4 秒）
    dotnet run --project BattleSim -c Release 0 burn349 axes            # 第349期 §6-3: 軸の横並び（第348期 §3）の燃焼の行 × 版（10 秒）
    dotnet run --project BattleSim -c Release 0 burn349 compare [版,…]  # 第349期 §6-4: `compare` 64 行 × 版 ＋ BN-d を規則として全行（33 秒）
    dotnet run --project BattleSim -c Release 0 burn349 kindle          # 第349期: 守るほど燃え上がる（KindleGuard）の効き（規定 ／ −KindleGuard ／ BN-f ／ BN-g）
    dotnet run --project BattleSim -c Release 0 burn349 log <版> <波> [seed]   # 第349期: ポンの台の1戦のログ（波 boss ／ guard ／ bat ／ 2 ／ 4 ／ 5 ／ nine ／ s2〜s5）
    dotnet run --project BattleSim -c Release 0 burn349 s350            # 第350期 §3: 規定（BN-a）と第349期の BN-a の `compare` の一致 ／ ポンの台 ／ ボルグのいない燃焼の台（11 秒）
    dotnet run --project BattleSim -c Release 0 burn349 check           # 第349期 自己検査（段0・版の定義・BN-f ／ g ／ a ／ d の規則・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 db351 seats [版]        # 第351期 §2-1 Phase 0: ネル ／ ワタ ／ ウツの席 60 × 埋め方 3（ムド＋ガルド ／ クビ＋ゴルム ／ ムド＋クビ）× ボス ／ 近衛 ／ 大隊・seed 0..19（3 秒）
    dotnet run --project BattleSim -c Release 0 db351 p0                # 第351期 §2-2 Phase 0: 呪いの流れ（呪いの台 1 ／ 2 × ボス ／ 大隊 ／ 本編 第2 ／ 第5波・弱体の量 ／ ウツと分け合い ／ 敵の攻撃力の推移 ／ 倒れた駒）＋ 敵の強化の量（全波）（1 秒）
    dotnet run --project BattleSim -c Release 0 db351 flow [版,…]       # 第351期 §5-1: 呪いの流れ × 版（base ／ a ／ x ／ u ／ r）・呪いの台 1 ／ 2 ／ ウケ入り × ボス ／ 大隊（2 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 db351 boards [版,…]     # 第351期 §5-2: 代表台 6 × 10 波 × 版・seed 0..99・壊れの兆し（5 秒）
    dotnet run --project BattleSim -c Release 0 db351 axes              # 第351期 §5-3: 軸の横並び（第348期 §3）のデバフの行 × 版と、物差しごとの順位（12 秒）
    dotnet run --project BattleSim -c Release 0 db351 compare [版,…]    # 第351期 §5-4: `compare` 64 行 × 版（22 秒）
    dotnet run --project BattleSim -c Release 0 db351 log <版> <台> <波> [seed]   # 第351期: 1戦のログ（台 1 ／ 2 ／ uk ／ 逆しま ／ 渡し ／ 弱体・波 boss ／ guard ／ bat ／ 2 ／ 4 ／ 5 ／ s2〜s5）
    dotnet run --project BattleSim -c Release 0 db351 s352              # 第352期 §3: 規定（WT-u）の「試遊・呪い」× ボス ／ 近衛 ／ 大隊 ／ 本編2 ／ 強 第4波 と第351期の WT-u ／ 旧の列の突き合わせ（1 秒）
    dotnet run --project BattleSim -c Release 0 db351 check             # 第351期 自己検査（版の定義・WT-a ／ WT-x ／ WT-u ／ UK-r を盤面を直に組んで・台の上・台本の印・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 db353 reach             # 第353期 §2-1 Phase 0: 机上の到達計算（試遊・呪い × ボス・規定・seed 0..19・T1〜T12 の与ダメ ／ 回復 ／ ウツの攻撃力と手数・要る与ダメと UT-o ／ UK-c の線形の見込み）（1 秒）
    dotnet run --project BattleSim -c Release 0 db353 ukseats [版]      # 第353期 §2-2 Phase 0: ウケ入りの台（ムド ／ クビ → ウケ × ウケの席 10 並び × ボス ／ 近衛 ／ 大隊・seed 0..19）。版を付けると予測のファイルが要る（1 秒）
    dotnet run --project BattleSim -c Release 0 db353 boards [版,…]     # 第353期 §5: 代表台 3 × 10 波 × 版（base ／ o ／ c ／ oc・参考 r）・ボスへの届き方 ／ 呪いの流れ ／ 勝率と決着T ／ 壊れの兆し（3 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 db353 compare [版,…]    # 第353期 §5-4: `compare` 64 行 × 版（20 秒）
    dotnet run --project BattleSim -c Release 0 db353 log <版> <台> <波> [seed]   # 第353期: 1戦のログと台本の最後の2ターン（台 play ／ uk ／ 逆しま・波は db351 と同じ）
    dotnet run --project BattleSim -c Release 0 db353 check             # 第353期 自己検査（版の定義・UT-o の +1 ／ +3・UK-c の累計 ／ 二度奪わない ／ ボスの伸び ／ −1・台の上・台本・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 db354 p0                # 第354期 §3 Phase 0: ムドの働き（被弾 ／ 暴発 ／ 1発 ／ 受けた弱体の書き手 ／ 倒れた T）・ワタがムドから拾った量・ボスの1ターンの与ダメ（ウツ ／ ムド ／ ほか）と回復（試遊・呪い・規定・ボス ／ 近衛 ／ 大隊 × seed 0..99）（1 秒）
    dotnet run --project BattleSim -c Release 0 db354 boards [版,…]     # 第354期 §6: 代表台 3（試遊・呪い ／ 速攻 (ボルグ×ムド) ／ 逆しま）× 10 波 × 版（base ／ m1 ／ m2 ／ m12 ／ m12f）・ボスへの届き方 ／ ムドの働き ／ 勝率と決着T ／ 壊れの兆し（4 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 db354 compare [版,…]    # 第354期 §6-4: `compare` 64 行 × 版 ＋ 段0 の前（`Pin353`）とのセルの差（26 秒）
    dotnet run --project BattleSim -c Release 0 db354 log <版> <台> <波> [seed]   # 第354期: 1戦のログ（台 play ／ fast ／ 逆しま・波は db351 と同じ）
    dotnet run --project BattleSim -c Release 0 db354 check             # 第354期 自己検査（段0 の規定 ／ 旧・M1 の端数 ／ 閾 ／ その場の暴発 ／ ワタが拾わない・M2 の1発・配りの順・台の上・台本・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 db355 p0                # 第355期 §3 Phase 0: 「呪われている」の判定（勇者が呪われた T と書き手）・机上の到達（削る割合 × 倒せる T と全滅 T）・ボスの1ターンの推移（試遊・呪い・規定・seed 0..19）（1 秒）
    dotnet run --project BattleSim -c Release 0 db355 boards [版,…]     # 第355期 §6: 代表台 3（試遊・呪い ／ 逆しま ／ 速攻 (ボルグ×ムド)）× 10 波 × 版（base ／ n100 ／ n50 ／ u）・ボスの最大HPの推移 ／ 削った最大HP（誰の一撃で）／ 勝率と決着T ／ 壊れの兆し（3 秒）。予測のファイルが無ければ走らない
    dotnet run --project BattleSim -c Release 0 db355 axes              # 第355期 §6-3: 軸の横並び（第348期 §3）のデバフの行 × 版と、物差しごとの順位（9 秒）
    dotnet run --project BattleSim -c Release 0 db355 compare [版,…]    # 第355期 §6-4: `compare` 64 行 × 版 ＋ 段0 の前（`Pin354`）とのセルの差（25 秒）
    dotnet run --project BattleSim -c Release 0 db355 log <版> <台> <波> [seed]   # 第355期: 1戦のログ（台 play ／ 逆しま ／ fast ／ `compare` ／ 交差帯の行の名前の頭）
    dotnet run --project BattleSim -c Release 0 db355 check             # 第355期 自己検査（段0 の規定 ／ 旧・N-100 ／ N-50 の削り（呪われていない敵 ／ 味方 ／ 下限 ／ 刻み）・ボスの回復・U・台の上・台本・verbose・PickOne）
    dotnet run --project BattleSim -c Release 0 db356 seats             # 第356期 §3: ネル ／ ワタ ／ ウツ ＋ 6枚（ムド ／ クビ ／ ゴルム ／ ガルド ／ バン ／ ツギ）から2枚 × 席の全並び ＝ 1,800 並び × ボス（seed 0..4）／ 近衛 ／ 大隊（seed 0..19）・組ごと ／ 上位10 ／ ムド残し ／ 精鋭と両立 ／ 駒と席ごと ／ 死因（11 秒）
    dotnet run --project BattleSim -c Release 0 db356 boards            # 第356期 §5: 代表台 3 ＋ 試遊・呪い × 11 波（九体を含む）・seed 0..99・勇者の最大HPの推移（T1〜T14）（1 秒）
    dotnet run --project BattleSim -c Release 0 db356 axes              # 第356期 §5: 軸の横並び（第348期 §3）のデバフの行に代表台を足す（＋ 試遊・燃焼 ポンの台）（9 秒）
    dotnet run --project BattleSim -c Release 0 db356 log <台> <波> [seed]   # 第356期: 1戦のログ（台 play ／ now ／ wall ／ 並びの名前「ウツ・ワタ・ネル・ムド・ツギ」・play は第356期までの「試遊・呪い」・now は第357期からの「試遊・呪い」）
    dotnet run --project BattleSim -c Release 0 db356 s357              # 第357期: いまの「試遊・呪い」（ネル中央）× ボス ／ 近衛 ／ 大隊 ／ 強 第2〜5波・seed 0..99 が第356期 §5 の C の列と同じか（1 秒）
    dotnet run --project BattleSim -c Release 0 db356 check             # 第356期 自己検査（母集団・段0 の駒・器具の有無で勝敗が変わらない・試遊の台・PickOne）
    dotnet run --project BattleSim -c Release 0 kari407 all             # 第407期: いまの「試遊・呪い」× ボス ／ 近衛 ／ 大隊 ／ 強 第4波・seed 0..99 の確かめ（第357期 §2）＋ Q1 鎖の実態（ターンごと・誰が鳴らしたか・ウツの発）／ Q2 強第4波の中身（死因・列ごとの敵・勝ち負け）／ Q3 カリの行（compare ／ elite・素体との差）／ Q4 ムド（札を1枚ずつ抜いた版）（2 秒）
    dotnet run --project BattleSim -c Release 0 kari407 check           # 第407期: 確かめだけ（第357期 §2 と違えば exit 1）
    dotnet run --project BattleSim -c Release 0 kari407 cum             # 第408期 段0: いまの「試遊・呪い」× 4 波・seed 0..99 の敵ごとの弱体の累計（`Dull` が実際に下げた量の和）のターンごとの推移 ＋ 尻尾の1体の累計（1 秒）
    dotnet run --project BattleSim -c Release 0 kari408 seats           # 第408期 §3-2: 「試遊・呪い」の1席をカリ（K-k ／ K-d ／ 素体 攻6 ／ 素体 攻4）に替えた 5 並び × ボス ／ 近衛 ／ 大隊 ／ 強 第4波・seed 0..99（尻尾の直 ／T・K-k の刻み・K-d の引きずり出し・最良の席）（3 秒）
    dotnet run --project BattleSim -c Release 0 kari408 mixed           # 第408期 §3-3: compare のカリの2行のカリを版に差し替えた写し × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199（3 秒）
    dotnet run --project BattleSim -c Release 0 kari408 log <kk|kd> <外す駒> <波> [seed]   # 第408期: 1戦のログ（外す駒 wata ／ mudo ／ nel ／ kubi ／ utsu・波 boss ／ guard ／ bat ／ s4）
    dotnet run --project BattleSim -c Release 0 kari408 check           # 第408期 自己検査（版の定義・保持者 0・刻みの発の数・verbose の差 0・PickOne なし・試遊の台）
    dotnet run --project BattleSim -c Release 0 kari409 seats           # 第409期 §2-2: 「試遊・呪い」から1枚を外し × カリを挿す位置 5 ＝ 25 並び × {K-d, K-d1, K-d0, 素体 攻4} × 4 波・seed 0..99（強4 ／ ボスは全並び・近衛 ／ 大隊のまとめ・引きずり出しの寄与・席の効き・往復）（10 秒）
    dotnet run --project BattleSim -c Release 0 kari409 mixed           # 第409期 §2-4: compare のカリの2行のカリを K-d ／ K-d1 ／ K-d0 に差し替えた写し × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199（3 秒）
    dotnet run --project BattleSim -c Release 0 kari409 log <kd|kd1|kd0|p4> <外す駒> <位置 0〜4> <波> [seed]   # 第409期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 kari409 check           # 第409期 自己検査（版の定義・保持者 0・25 並びに第408期の5並び・K-d1 の往復 0・K-d0 は引きずり出さない・verbose の差 0・PickOne なし・試遊の台）
    dotnet run --project BattleSim -c Release 0 kari410 seats           # 第410期 §2-2: 祟りのカーズ KZ-62 ／ KZ-90 × 第409期の 25 並び × 4 波・seed 0..99（確かめの K-d0・KZ-90 − KZ-62・ワタを残した並び・体か札か（素体 HP 62 ／ 90））（6 秒）
    dotnet run --project BattleSim -c Release 0 kari410 mixed           # 第410期 §2-4: compare のカリの2行のカリを KZ-90 ／ 素体 HP 90 攻 4（参考 KZ-62 ／ 素体 HP 62）に差し替えた写し × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199（2 秒）
    dotnet run --project BattleSim -c Release 0 kari410 check           # 第410期 自己検査（版の定義・保持者 0・KZ-62 ＝ K-d0 の戦・試遊の台「版・カーズ 呪い」）
    dotnet run --project BattleSim -c Release 0 kari410 s411            # 第411期: 「試遊・カーズ 呪い」（規定のカーズ）× ボス ／ 近衛 ／ 大隊 ／ 強 第4波・seed 0..99 が第410期 §3-6 の KZ-90 の行と同じか（違えば exit 1）（2 秒）
    dotnet run --project BattleSim -c Release 0 mudo412 phase0          # 第412期 §2-1 (b): 規定のムドの2台（試遊・呪い ／ 試遊・カーズ 呪い）× 4 波で、呪われた敵に入った味方の一撃（ムド除く）／ターン（1 秒）
    dotnet run --project BattleSim -c Release 0 mudo412 boards          # 第412期 §2-3: 2台 × {規定, M-u, M-d, M-ud} × ボス ／ 近衛 ／ 大隊 ／ 強 第4波・seed 0..99（予測 `.tmp/p412/predict.md` が無ければ走らない）（2 秒）
    dotnet run --project BattleSim -c Release 0 mudo412 mixed           # 第412期 §2-4: `compare` のムドを含む 9 行のムドを版に替えた写し × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199（8 秒）
    dotnet run --project BattleSim -c Release 0 mudo412 log <0|u|d|ud> <play|karz> <boss|guard|bat|s4> [seed]   # 第412期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 mudo412 check           # 第412期: 自己検査（版の札・台・一覧の鎖の終端・保持者のいない戦で鳴らない）（1 秒）
    dotnet run --project BattleSim -c Release 0 wata413 s0             # 第413期 段0: 規定のムド（M-ud）の「試遊・呪い」「試遊・カーズ 呪い」× 4 波・seed 0..99 が第412期 §4-1 の M-ud の行と同じか（違えば exit 1）（2 秒）
    dotnet run --project BattleSim -c Release 0 wata413 hang [行名]     # 第413期: compare の1行 × 近衛 ／ 大隊 × seed 0..999 を verbose で回し、5 秒で決着しない戦を探す（既定は速攻 (ボルグ×ムド)・止まれば exit 3）（5 秒）
    dotnet run --project BattleSim -c Release 0 wata413 boards          # 第413期 §3-2: 「試遊・呪い」× {規定, W-u, W-m} × ボス ／ 近衛 ／ 大隊 ／ 強 第4波・seed 0..99（予測 `.tmp/p413/predict.md` が無ければ走らない）（1 秒）
    dotnet run --project BattleSim -c Release 0 wata413 seats           # 第413期 §3-3: ワタの席だけ 5 通り × {規定, W-u, W-m} × 4 波（2 秒）
    dotnet run --project BattleSim -c Release 0 wata413 mixed           # 第413期 §3-4: compare のワタを含む行のワタを版に替えた写し × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199（2 秒）
    dotnet run --project BattleSim -c Release 0 wata413 log <0|u|m> <boss|guard|bat|s4> [seed]   # 第413期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 wata413 check           # 第413期: 自己検査（版の札・手番・台・鎖の終端・規定の台で鳴らない・ワタ自身は殴らない）（1 秒）
    dotnet run --project BattleSim -c Release 0 inv414 all              # 第414期: 軸の横並び（第348期 §3 の形・いまの規定・第348期の表との差）＋ デバフの速さの中身 ＋ ムドを他の軸に入れた台 ＋ カーズ ／ ワタの材料（q1 ／ q2 ／ q3 ／ q4 で分けても回る）（12 秒）
    dotnet run --project BattleSim -c Release 0 script415 check         # 第415期: 台本の出来事 3 つ（karz_mark ／ utsu_hits ／ wata_take の FromId）の自己検査・verbose の有無で勝敗 ／ T が変わらない（1 秒）
    dotnet run --project BattleSim -c Release 0 lili416 p0              # 第416期 Phase 0 §1: リリの台 × {LK-1, LK-2} × ボス ／ 近衛 ／ 大隊 ／ 強4 ＋ 本編 第2波・seed 0..9 の引き金の数 ／ 上限で切られた ／ 粛（1 秒）
    dotnet run --project BattleSim -c Release 0 lili416 boards          # 第416期 §4-2: 8 台（台・呪い ／ 台・紅 ／ 試遊・自傷 ／ compare のリリの5行 ＋ 交差帯の傷×被弾）× {規定, LK-1, LK-2, LK-1m} × 4 波 ＋ 本編 5 波・seed 0..99（予測 `.tmp/p416/predict.md` が無ければ走らない）（5 秒）
    dotnet run --project BattleSim -c Release 0 lili416 seats           # 第416期 §4-3: 台・呪い ／ 反撃改 × リリの席 5 通り × {規定, LK-1} × 4 波（2 秒）
    dotnet run --project BattleSim -c Release 0 lili416 log <0|1|2|1m> <台の鍵> <波の鍵> [seed]   # 第416期: 1戦のログ（台の鍵 curse / guren / self / taikyu / hangeki / hangeki2 / kizu / nensho・波の鍵 boss / guard / bat / s4 / m1..m5）
    dotnet run --project BattleSim -c Release 0 lili416 check           # 第416期: 自己検査（版の札・All の外・試遊の台と鎖の終端・規定で帳簿が空・上限 1 ／ 2・LK-1m は手番で移さない・verbose の有無・PickOne を使わない）（1 秒）
    dotnet run --project BattleSim -c Release 0 lili417 p0              # 第417期 Phase 0 §3: 引き金の減り（主目標だけ）・儀式の基準値・差し引きの見込み（8 台 × 4 波 ＋ 本編 第2波・seed 0..9）（1 秒）
    dotnet run --project BattleSim -c Release 0 lili417 boards          # 第417期 §4-2: 8 台 × {規定, LK-1m, LK-1m-d, LK-1m-s, LK-1m-p, LK-2m} × 4 波 ＋ 本編 5 波・seed 0..99（予測 `.tmp/p417/predict.md` が無ければ走らない）（6 秒）
    dotnet run --project BattleSim -c Release 0 lili417 seats           # 第417期 §4-3: 台・呪い × リリの席 5 通り × {規定, LK-1m, LK-1m-p} × 4 波（2 秒）
    dotnet run --project BattleSim -c Release 0 lili417 log <0|1m|d|s|p|2m> <台の鍵> <波の鍵> [seed]   # 第417期: 1戦のログ（台の鍵・波の鍵は lili416 と同じ）
    dotnet run --project BattleSim -c Release 0 lili417 check           # 第417期: 自己検査（版の札・All の外・試遊の台の入れ替えと鎖の終端・差し引き後の重なり 0・聖痕なし・主目標だけ・上限 2・verbose の有無・PickOne を使わない）（1 秒）
    dotnet run --project BattleSim -c Release 0 lili418 settle          # 第418期 段0: 「試遊・リリ 呪い」「試遊・リリ 紅」× 4 波・seed 0..99 が第417期の LK-1m-s（`LiliLk1ms`）と一致するか（1 秒）
    dotnet run --project BattleSim -c Release 0 lili418 boards          # 第418期 本体 §3-2: 8 台 × {規定, LK-2m-s} × 4 波 ＋ 本編 5 波・seed 0..99（予測 `.tmp/p418/predict.md` が無ければ走らない）（4 秒）
    dotnet run --project BattleSim -c Release 0 lili418 log <0|2> <台の鍵> <波の鍵> [seed]   # 第418期: 1戦のログ（台の鍵・波の鍵は lili416 と同じ）
    dotnet run --project BattleSim -c Release 0 lili418 check           # 第418期: 自己検査（規定のリリの札と文面・旧 `LiliH417`・`PinL418`・試遊の台の入れ替えと鎖の終端）（1 秒）
    dotnet run --project BattleSim -c Release 0 lili420 settle          # 第420期 段0: 規定のリリ（受け取られた駆け寄りだけ差し引く）× 旧（`LiliH419`）× 試遊・リリ 呪い ／ 紅 ＋ elite の分かち×逆しま × 4 波（1 秒）
    dotnet run --project BattleSim -c Release 0 lili420 check           # 第420期 段0: 自己検査（札は増やさない・旧の写し・`PinL420`・重なり 0・差し引かなかった回数・verbose の有無）（1 秒）
    dotnet run --project BattleSim -c Release 0 sekki419 p0            # 第419期 Phase 0 (a)(b): 手番の台 2 つ × 4 波・規定のセッキ・seed 0..99（倒れる一撃の数と型・包み ／ 弾き返し・ターン頭の「動かなかった味方」・号令の +8）（1 秒）
    dotnet run --project BattleSim -c Release 0 sekki419 p0c [seed]    # 第419期 Phase 0 (c): elite 分かち×逆しま (ドハ×ウツ) × 近衛 の旧のリリ ／ 規定のリリ（旧で勝ち規定で負ける seed と、1 戦の 2 本のログ）
    dotnet run --project BattleSim -c Release 0 sekki419 boards        # 第419期 §3-2 ／ 3-3: 台 3 つ（手番 包み ／ 手番 芯4枚 ／ 呪い（クビ → セッキ））× {規定, SW-a, SW-e, SW-ae} × 4 波・seed 0..99（予測 `.tmp/p419/predict.md` が無ければ走らない）（1 秒）
    dotnet run --project BattleSim -c Release 0 sekki419 mixed         # 第419期 §3-4: `compare` のセッキを含む 3 行 × {規定, SW-a, SW-e, SW-ae} × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199（4 秒）
    dotnet run --project BattleSim -c Release 0 sekki419 log <0|a|e|ae> <台の鍵|row:行名の頭> <波の鍵> [seed]   # 第419期: 1戦のログ（台 wrap ／ core4 ／ curse・波 boss ／ guard ／ bat ／ s4 ／ m1〜m5）
    dotnet run --project BattleSim -c Release 0 sekki419 check         # 第419期: 自己検査（版の定義・SW-a が鳴る ／ 2 回まで・SW-e は勇者を呑まない・決定的・計数の規則が盤面を動かさない・試遊の台と鎖の終端）（1 秒）
    dotnet run --project BattleSim -c Release 0 sekki420 boards         # 第420期 §3-2: 台 3 つ × {規定, SW-a, SW-n, SW-nd} × 4 波・seed 0..99（予測 `.tmp/p420/predict.md` が無ければ走らない）（1 秒）
    dotnet run --project BattleSim -c Release 0 sekki420 mixed          # 第420期 §3-3: `compare` のセッキを含む行 × {規定, SW-a, SW-n, SW-nd} × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199
    dotnet run --project BattleSim -c Release 0 sekki420 log <0|a|n|nd> <台の鍵 ／ row:行名の頭> <波の鍵> [seed]   # 第420期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 sekki420 check          # 第420期: 自己検査（版の札と文面・SW-a は第419期と同じ・預かり ／ 消化の和・verbose の有無・乱数を引かない）
    dotnet run --project BattleSim -c Release 0 sekki421 p0             # 第421期 Phase 0: 代表台 20（`inv414`）＋ セッキ入りの台 3 × {旧の規定, SW-n} × 13 波・seed 0..99（止める線の判定つき）（10 秒）
    dotnet run --project BattleSim -c Release 0 sekki421 settle         # 第421期 段0 の確かめ: 試遊・手番 芯4枚 ／ 試遊・呪い（クビ → セッキ）× 4 波が `SekkiSWn` と同じ（1 秒）
    dotnet run --project BattleSim -c Release 0 sekki421 nomi           # 第421期 §4: ノミを含む `compare` ／ 交差帯の行 × 4 波・ノミの与ダメ ／ 一振り ／ 再行動・ノミ → ミサの勝率（2 秒）
    dotnet run --project BattleSim -c Release 0 sekki421 check          # 第421期: 自己検査（規定 ＝ SW-n・旧 `SekkiH420`・`PinS420`・「版・呑み セッキ」を外した）
    dotnet run --project BattleSim -c Release 0 nomi422 boards          # 第422期 §3: ノミを含む 4 行 × {規定, NM-c, NM-cs, NM-cb} × 4 波・seed 0..99 ＋ ノミ → ミサの勝率（予測 `.tmp/p422/predict.md` が無ければ走らない）（3 秒）
    dotnet run --project BattleSim -c Release 0 nomi422 mixed           # 第422期 §2-4: 残りの 5 行 × {規定, NM-c} × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199
    dotnet run --project BattleSim -c Release 0 nomi422 bomb            # 第422期 次の下見: 試遊・燃焼 ポンの台 ／ 試遊・自傷 × 4 波・燃焼の刻み ／ 被弾の回数（新駒「爆弾」の起爆の口）（1 秒）
    dotnet run --project BattleSim -c Release 0 nomi422 log <0|c|cs|cb> <行名の頭> <波の鍵> [seed]   # 第422期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 nomi422 check           # 第422期: 自己検査（版の札・連打しない・彫りが深まる・首は 1 戦 1 回・verbose の有無・乱数を引かない・試遊の台と鎖の終端）
    dotnet run --project BattleSim -c Release 0 nomi423 p0              # 第423期 Phase 0: 傷の上限 ／ 書き手ごとの傷の最大（5 行 × 4 波）・ボスの傷とノミの与ダメの推移（ノミ単騎）（1 秒）
    dotnet run --project BattleSim -c Release 0 nomi423 boards          # 第423期 §4: ノミを含む 5 行 × {規定, NM-w, NM-w3} × 4 波・seed 0..99 ＋ ノミ → ミサ ＋ ボスの推移（予測 `.tmp/p423/predict.md` が無ければ走らない）（4 秒）
    dotnet run --project BattleSim -c Release 0 nomi423 mixed           # 第423期 §2-5: 残りの 4 行 × {規定, NM-w} × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199
    dotnet run --project BattleSim -c Release 0 nomi423 seats           # 第423期 次の下見: 試遊・燃焼 ポンの台 ／ 試遊・自傷 × 4 波・席ごとの被弾（爆弾を置く席の候補）（1 秒）
    dotnet run --project BattleSim -c Release 0 nomi423 log <0|w|w3> <行名の頭> <波の鍵> [seed]   # 第423期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 nomi423 check           # 第423期: 自己検査（版の札と文面・毎発刻む・傷の計数の有無・verbose の有無・試遊の台と鎖の終端）
    dotnet run --project BattleSim -c Release 0 nomi424 boards          # 第424期 §3: ノミを含む 5 行 × {規定, NM-w, NM-wa, NM-wc, NM-w1} × 4 波・seed 0..99 ＋ ミサの列 ＋ 第414期の軸の最良との横並び ＋ ボスの推移（版ごと）（予測 `.tmp/p424/predict.md` が無ければ走らない）（4 秒）
    dotnet run --project BattleSim -c Release 0 nomi424 mixed           # 第424期 §2-4: 残りの 4 行 × {規定, NM-wa, NM-wc（参考）} × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199 ＋ ミサの列（4 秒）
    dotnet run --project BattleSim -c Release 0 nomi424 log <0|w|wa|wc|w1> <行名の頭> <波の鍵> [seed]   # 第424期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 nomi424 check           # 第424期: 自己検査（版の札と文面・NM-wa は一振りに 1 回読む・NM-wc の 1 発の上限・計数の有無・verbose の有無・試遊の台と鎖の終端）
    dotnet run --project BattleSim -c Release 0 nomi425 expect          # 第425期 §1-3 ／ §1-4: ノミを含む 9 行（compare ＋ 交差帯）× {旧, NM-wc} × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199（期待値を .tmp/p425/expect.tsv に・4 秒）
    dotnet run --project BattleSim -c Release 0 nomi425 verify          # 第425期: 段0 の後の docs/balance.md ／ elite.md を期待値と段0 の前の写しに突き合わせる（ノミのいない行で動いたセルが 0 の門）
    dotnet run --project BattleSim -c Release 0 nomi425 confirm         # 第425期 §1-8: 「試遊・刻み ノミ」ほか 3 台 × 4 波・seed 0..99
    dotnet run --project BattleSim -c Release 0 nomi425 bomb            # 第425期 §3: 爆弾の新駒の材料（3 台 × 4 波・浴びた量 ／ 周りの傷＋燃焼・席ごとのばらつき）
    dotnet run --project BattleSim -c Release 0 bomb426 boards          # 第426期 §3-3: 台 4 つ（自傷 ／ 燃焼 ポンの台 ／ 手番 芯4枚 ／ 刻み ノミ）× 席 {中央, 後1} × {BM-h, BM-f, BM-hc, 素体} × 4 波・seed 0..99（勝率 ／ 爆弾の数 ／ 重さ ／ 起爆した一撃 ／ 受けた量）（予測 `.tmp/p426/predict.md` が無ければ走らない）（4 秒）
    dotnet run --project BattleSim -c Release 0 bomb426 rows            # 第426期 §3-4: 寄せ集めの候補（compare の行のうちツギ ／ ササ ／ ゴルム ／ ガルドを含む行・戦闘0回）
    dotnet run --project BattleSim -c Release 0 bomb426 mixed           # 第426期 §3-4: 寄せ集め 3 行 × {元の行, 素体, BM-h} × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199（3 秒）
    dotnet run --project BattleSim -c Release 0 bomb426 log <h|f|hc|0> <台の頭> <中央|後1> <波の鍵> [seed]   # 第426期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 bomb426 check           # 第426期: 自己検査（版の札 ／ 数値 ／ `All` の外・compare に保持者なし・verbose の有無・BM-hc は誘爆しない・素体は爆弾 0・試遊の台と鎖の終端）
    dotnet run --project BattleSim -c Release 0 chiri427 boards         # 第427期 §3-2 ／ §3-3: 台 4 つ（刻み ノミ ／ 燃焼 ポンの台 ／ 呪い ／ 標 守り型・後1）＋ 参考（標 守り型の中央）× {BM-e, BM-ex, BM-em, 素体} × 4 波・seed 0..99（勝率 ／ 爆弾の数 ／ 重さ ／ 起爆の主 ／ ボス）（予測 `.tmp/p427/predict.md` が無ければ走らない）（4 秒）
    dotnet run --project BattleSim -c Release 0 chiri427 mixed          # 第427期 §3-4: 寄せ集め 3 行（第426期と同じ行と席）× {元の行, 素体, BM-e} × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199（3 秒）
    dotnet run --project BattleSim -c Release 0 chiri427 log <e|ex|em|0> <台の頭> <後1|中央> <波の鍵> [seed]   # 第427期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 chiri427 check          # 第427期: 自己検査（版の札 ／ 数値 ／ `All` の外・BM-e は味方に置かない・ボスにも置ける・BM-ex は刻みで縮まない・縮めた主はこちらの駒・試遊の台と鎖の終端）
    dotnet run --project BattleSim -c Release 0 chiri428 mixed          # 第428期 §2-2（主）: 寄せ集め 6 行（チリの隣に盾役）× {BM-emx, BM-em, 素体} × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199（予測 `.tmp/p428/predict.md` が無ければ走らない）（5 秒）
    dotnet run --project BattleSim -c Release 0 chiri428 boards         # 第428期 §2-3（従）: 第427期の 4 台（後1）× {BM-emx, BM-em} × 4 波・seed 0..99（1 秒）
    dotnet run --project BattleSim -c Release 0 chiri428 uro            # 第428期 §3: ウロを引く compare ／ 交差帯の行 × {ウロ, ウロの素体} × 本編 5 波 ＋ 近衛 ／ 大隊・seed 0..199（4 秒）
    dotnet run --project BattleSim -c Release 0 chiri428 log <emx|em|0> <行名の頭> <波の鍵> [seed]   # 第428期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 chiri428 check          # 第428期: 自己検査（BM-emx の札と数値・主 6 行のチリの隣に盾役・刻みでは縮まない・向かいへ爆ぜる・試遊の台と鎖の終端）
    dotnet run --project BattleSim -c Release 0 chiri429 verify         # 第429期 §1-8: 「試遊・導火線 チリ」と耐久（中央）× 7 波・seed 0..199 を規定のチリと BM-emx で回し、全戦一致を確かめる（1 秒）
    dotnet run --project BattleSim -c Release 0 chiri429 events         # 第429期 §2: 台本の爆弾の出来事（bomb_plant ／ fuse ／ blast ／ mirror ／ dud）の件数と計数の突き合わせ・verbose の有無
    dotnet run --project BattleSim -c Release 0 chiri429 check          # 第429期: 自己検査（規定のチリ ＝ BM-emx・`All` 52 枚・ウロは `Retired` の末尾・ウロの 5 行・試遊の台と鎖の終端）
    dotnet run --project BattleSim -c Release 0 som430 robe             # 第430期 §2: ソムを含む台 7 枚 × ボス ／ 近衛 ／ 大隊 ／ 本編 第2・4波 × {規定, 衣なし, 上限なし}・seed 0..199（衣の出入り・受け止めた一撃の主・背きの雷の落ち先・6 秒）
    dotnet run --project BattleSim -c Release 0 som430 check            # 第430期: 自己検査（衣なしの対照・台・verbose の有無・内訳の合計）
    dotnet run --project BattleSim -c Release 0 som431 boards           # 第431期: 第430期の 7 台 × {規定, RB-1, RB-b, RB-c} × ボス ／ 近衛 ／ 大隊 ／ 本編 第2・4波・seed 0..199（勝率・返しと輪・RB-c の放電・倒れた味方・§4 の線・7 秒）
    dotnet run --project BattleSim -c Release 0 som431 log <0|1|b|c> <台 1..7> <boss|guard|bat|m2|m4> [seed]   # 第431期: 1 戦のログ
    dotnet run --project BattleSim -c Release 0 som431 check            # 第431期: 自己検査（3 版の札・保持者 0 枚・試遊の台と鎖の終端・verbose の有無・規定は返さない）
    dotnet run --project BattleSim -c Release 0 som432 boards           # 第432期: 第430〜431期の 7 台 × {規定, RB-b, RBb-t, RBb-n, RBb-x} × 5 波 ＋ 組み合わせ RBb-tx ／ RBb-nx（台1 ボス・台6 ／ 7 の精鋭）・seed 0..199（勝率・返しと歯止めと輪・倒れた味方・§4 の線・8 秒）
    dotnet run --project BattleSim -c Release 0 som432 log <0|b|t|n|x|tx|nx> <台 1..7> <boss|guard|bat|m2|m4> [seed]   # 第432期: 1 戦のログ
    dotnet run --project BattleSim -c Release 0 som432 check            # 第432期: 自己検査（3 版の札・保持者 0 枚・試遊の台 ＝ 台1 × RBb-x・verbose の有無・歯止めの計数は札を持つ版だけ・歯止めが効かない戦は RB-b と同じ・台1 ボスで x が全部止める）
    dotnet run --project BattleSim -c Release 0 som433 boards           # 第433期: 第430〜432期の 7 台 × {規定, RBb-tx, RBb-nx, RBb-gx, RBb-lx} × 5 波 ＋ 組み合わせ RBb-glx（台1 ・台6 ／ 7 の精鋭）・seed 0..199（勝率・返しと歯止めと輪（砕いた敵 ／ 両隣の内訳）・倒れた味方・§4 の線・9 秒）
    dotnet run --project BattleSim -c Release 0 som433 log <0|tx|nx|gx|lx|glx> <台 1..7> <boss|guard|bat|m2|m4> [seed]   # 第433期: 1 戦のログ
    dotnet run --project BattleSim -c Release 0 som433 check            # 第433期: 自己検査（2 版の札・保持者 0 枚・X 字の左右の表・試遊の台 ＝ 台1 × RBb-gx・verbose の有無・歯止めの計数・gx の返し ≦ ターン数・台1 ボスで x が全部止める）
    dotnet run --project BattleSim -c Release 0 som434 verify           # 第434期: 第430〜433期の 7 台 × 5 波・seed 0..199 で規定のソムが第433期の RBb-gx と全戦一致・試遊の台も（6 秒）
    dotnet run --project BattleSim -c Release 0 som434 check            # 第434期: 自己検査（規定 ＝ 旧 SomH433 ＋ 札 3 枚・文面 ＝ RBb-gx・版の土台は旧・保持者は規定のソムだけ・試遊の台・Pin434）
    dotnet run --project BattleSim -c Release 0 boss435 run             # 第435期: 3 軸（反撃 ／ 破片 ／ 自傷）× 2 台 ＋ 対照 3 台 × ボス ／ 本編 第4波 ／ 近衛 ／ 大隊・seed 0..199（勇者に入れた量と回復・手番ごと・起点・倒れ方・数秒）
    dotnet run --project BattleSim -c Release 0 boss435 probe [seed]    # 第435期: 勇者の HP を台本で追い、量と HpAfter が食い違う出来事を出す（最大 HP の削りの調べ）
    dotnet run --project BattleSim -c Release 0 boss435 check           # 第435期: 自己検査（台の顔ぶれ・勇者は 1 体・開始時の最大 HP 3,000・台本と駒の HP の帳尻・verbose の有無）
    dotnet run --project BattleSim -c Release 0 utsu436 p0              # 第436期: ウツに萎縮が乗る出どころ（クビの漏れ ／ 敵のクビ ／ 感電の萎縮 ／ 痺れ慣れ ／ バネ）× 台 1〜4 ＋ `compare` のウツの行 × 6 波・seed 0..99（1 秒）
    dotnet run --project BattleSim -c Release 0 utsu436 boards          # 第436期: 4 台 × {規定, U-d1, U-d2, U-d3} × ボス ／ 近衛 ／ 大隊 ／ 本編 第2・4・5波・seed 0..99（勝率・萎縮の一撃と倍の量・軛・ボスの 1 手番の最大・倒れた味方・席替えの差・§5 の線・3 秒）
    dotnet run --project BattleSim -c Release 0 utsu436 log <0|d1|d2|d3> <台 1..4> <boss|guard|bat|m2|m4|m5> [seed]   # 第436期: 1 戦のログ
    dotnet run --project BattleSim -c Release 0 utsu436 check           # 第436期: 自己検査（3 版の札・保持者 0 枚・試遊の台 ＝ 台4 × U-d2・隣の表・verbose の有無・規定は計数 0・U-d2 の一振り・U-d3 はちょうど 3・台3 は読まない）
    dotnet run --project BattleSim -c Release 0 utsu437 seats           # 第437期: 「試遊・呪い」の 5 枚の 120 並び × {規定 U-d2, 旧 UtsuH435} × ボス ／ 近衛 ／ 大隊 ／ 本編 第4・5波（粗 seed 0..19 → 上位 10 ＋ 隣り合う上位 5 ＋ 今の台を seed 0..99）・§4 の線（5 秒）
    dotnet run --project BattleSim -c Release 0 utsu437 verify          # 第437期: 規定のウツ ＝ U-d2（`UtsuUd2`）を第436期の 4 台 × 6 波 × seed 0..99 で全戦照合
    dotnet run --project BattleSim -c Release 0 utsu437 check           # 第437期: 自己検査（規定 ＝ 旧 ＋ 札・版の土台は旧・保持者・`PinU435`・120 並び ／ 隣り合う 72・試遊の台「試遊・呪い 萎縮」）
    dotnet run --project BattleSim -c Release 0 nomi425 check           # 第425期: 自己検査（規定 ＝ 旧 − CarveOnce ＋ CarveReadCap・PinN424・試遊の台と鎖の終端・verbose の有無）
    dotnet run --project BattleSim -c Release 0 sh358 p0                # 第358期 §2 Phase 0: 破片の流れ（書いた ／ 敵の一撃で割れた ／ 読んだ ／ 残った）・ツギの板の返し（1回 ／ 同じ主へ集まった塊）・ヒビの砕けと倒れた T・ボスの1ターンの与ダメ ／ 回復（規定・代表台 3 × 5 波・seed 0..99・1 秒）
    dotnet run --project BattleSim -c Release 0 sh358 seats [版]        # 第358期 §4: ヒビ ／ ガレ ＋ 6枚（ウロ ／ ツギ ／ ササ ／ ガルド ／ ドルガ ／ ゴルム）から3枚 × 席の全並び ＝ 2,400 並び × ボス（seed 0..4）／ 近衛 ／ 大隊（seed 0..19）・版（既定 hbgr）と規定の両方（16 秒）
    dotnet run --project BattleSim -c Release 0 sh358 flow [版,…]       # 第358期 §6 の 1・2: 破片の流れ ／ 返し ／ 礫 ／ ボスへの届き方（1ターンの与ダメを 欠片の返し ／ 礫 ／ 板の返し ／ ほか に分ける）× 版・代表台 4 × ボス ／ 大隊
    dotnet run --project BattleSim -c Release 0 sh358 boards [版,…]     # 第358期 §6 の 3・6: 代表台 4 × 11 波 × 版（base ／ hb ／ gr ／ hbgr）・seed 0..99・壊れの兆し（3 秒）
    dotnet run --project BattleSim -c Release 0 sh358 axes              # 第358期 §6 の 4: 軸の横並び（第348期 §3）の破片の行 × 版と、物差しごとの順位（9 秒）
    dotnet run --project BattleSim -c Release 0 sh358 compare [版,…]    # 第358期 §6 の 5: `compare` 64 行 × 版（seed 0..199・17 秒）
    dotnet run --project BattleSim -c Release 0 sh358 log <版> <台> <波> [seed]   # 第358期: 1戦のログ（台 gare ／ uro ／ wall ／ 並びの名前「ドルガ・ササ・ゴルム・ヒビ・ガレ」・版 base ／ hb ／ gr ／ hbgr）
    dotnet run --project BattleSim -c Release 0 sh358 check             # 第358期 自己検査（版の定義・HB-r ／ GR-r を盤面を直に組んで・ツギの板と二重に返さない・台の上の帳簿・verbose・試遊の台・PickOne）。第359期: 「規定」の列と HB-r の版はガレを `GareH358` に固定・第358期の「版・」の台は器具の中に固定
    dotnet run --project BattleSim -c Release 0 sh359 p0                # 第359期 §3 Phase 0: 段0 入りの規定の上で HB-r のヒビが受けたダメージ（範囲 ／ 単体 ／ ほか・ターンごとの累計・倒れた T）・脆弱なしで T5 に立つ HP（机上）・開戦の配りで勇者の T1 を何本で受けるか（1 秒）
    dotnet run --project BattleSim -c Release 0 sh359 seats             # 第359期 §5: ヒビ ／ ガレ ＋ 7枚（ウロ ／ ツギ ／ ササ ／ ガルド ／ ドルガ ／ ゴルム ／ ネル）から3枚 × 席の全並び ＝ 4,200 並び × 規定 ／ HB-s ／ HB-f × ボス（seed 0..4）／ 近衛 ／ 大隊（seed 0..19）（44 秒）
    dotnet run --project BattleSim -c Release 0 sh359 flow [版,…]       # 第359期 §7 の 1・2: ヒビの生存と配り（倒れた T ／ 最初に倒れる駒）／ 返しと礫 ／ ボスの1ターンの与ダメ（返し ／ 礫 ／ 板 ／ ほか）と回復 × 版（base ／ hbr ／ hbs ／ hbf）・代表台 6 × ボス ／ 大隊
    dotnet run --project BattleSim -c Release 0 sh359 boards [版,…]     # 第359期 §7 の 3・6: 代表台 6 × 11 波 × 版・seed 0..99・壊れの兆し（返しで削った量が名目の 5 倍を超える台を含む）
    dotnet run --project BattleSim -c Release 0 sh359 axes              # 第359期 §7 の 4: 軸の横並び（第348期 §3）の破片の行 × 版と、物差しごとの順位
    dotnet run --project BattleSim -c Release 0 sh359 compare [版,…]    # 第359期 §7 の 5: `compare` 64 行 × 版（seed 0..199）＋ 段0 の前（`Pin358`）とのセルの差
    dotnet run --project BattleSim -c Release 0 sh359 log <版> <台> <波> [seed]   # 第359期: 1戦のログ（台 gare ／ uro ／ a ／ b ／ 並びの名前「ササ・ゴルム・ドルガ・ガレ・ヒビ」・版 base ／ hbr ／ hbs ／ hbf）
    dotnet run --project BattleSim -c Release 0 sh359 check             # 第359期 自己検査（段0 のガレ・版の定義・HB-s ／ HB-f を盤面を直に組んで・ツギの板と全量の返し・ツギの宛先・verbose・試遊の台・PickOne）。第360期: 「規定」の列のヒビを `HibiH359` に固定・第359期の「版・」の台は器具の中に固定（`Boards359`）
    dotnet run --project BattleSim -c Release 0 sh359 seatdiff          # 第359期 §5 の追い: 規定で精鋭 90% 以上 → 版で落ちる並びの内訳（ヒビの席 ／ 落ちた波 ／ 組）（38 秒）
    dotnet run --project BattleSim -c Release 0 sh360 p0                # 第360期 §3 Phase 0: ササの構え（固めていた ／ いなかった一撃・切り落とした ／ 配った ／ 消えた）・倒れた T・ツギなしの台の1ターンの与ダメ ／ 勇者の最大HP（1 秒）
    dotnet run --project BattleSim -c Release 0 sh360 seats             # 第360期 §5: ササ ／ ヒビ ／ ガレ ＋ 8枚（ウロ ／ ガルド ／ ドルガ ／ ゴルム ／ ネル ／ バン ／ クビ ／ ソム）から2枚 × 席の全並び ＝ 3,360 並び × 規定 ／ SS-k ／ SS-w・ソムを含む ／ 含まないに分ける
    dotnet run --project BattleSim -c Release 0 sh360 flow [版,…]       # 第360期 §7 の 1・2: ササの構え × 版（ボス ／ 大隊）・破片の流れ・ボスの1ターンの与ダメ ／ 勇者の最大HP（ネルの台）
    dotnet run --project BattleSim -c Release 0 sh360 boards [版,…]     # 第360期 §7 の 3・6: 代表台 5 × 11 波 × 版（base ／ ssk ／ ssw）・壊れの兆し（30T の打ち切り 5% 以上を含む）（5 秒）
    dotnet run --project BattleSim -c Release 0 sh360 axes              # 第360期 §7 の 4: 軸の横並び（第348期 §3）の破片の行 × 版（10 秒）
    dotnet run --project BattleSim -c Release 0 sh360 compare [版,…]    # 第360期 §7 の 5: `compare` 64 行 × 版 ＋ 段0 の前（`Pin359`）とのセルの差（16 秒）
    dotnet run --project BattleSim -c Release 0 sh360 log <版> <台> <波> [seed]   # 第360期: 1戦のログ（台 c ／ cn ／ d ／ 並びの名前・版 base ／ ssk ／ ssw）
    dotnet run --project BattleSim -c Release 0 sh360 check             # 第360期 自己検査（段0 のヒビ ／ ツギの駆け込み ／ 出撃前の板・SS-k ／ SS-w を盤面を直に組んで・光の衣が礫になる・verbose・試遊の台・PickOne）。第361期: 「規定」の列のササを `SasaH360` に固定・第360期の「版・」の台は器具の中に固定（`Boards360`）
    dotnet run --project BattleSim -c Release 0 sh361 p0                # 第361期 Phase 0: 割れた破片を読む札の一覧（ソースの走査）・規定（SS-w）の切り落としの行き先（代表台 × ボス ／ 大隊・seed 0..19）（1 秒）
    dotnet run --project BattleSim -c Release 0 sh361 seats             # 第361期 §5: 第360期 §5 と同じ母集団（3,360 並び）× 規定 ／ SS-s ／ SS-n・ソムなし ／ あり・ネルなし・両立・勝ち並びのササの席（45 秒）
    dotnet run --project BattleSim -c Release 0 sh361 flow [版,…]       # 第361期 §6 の 1・2: 切り落としの行き先（隣 ／ 遠くへ ／ 散った（礫 ／ 瓦礫が拾った）／ 消えた）× 版・ボスの1ターンの与ダメ ／ 勇者の最大HP
    dotnet run --project BattleSim -c Release 0 sh361 boards [版,…]     # 第361期 §6 の 3・5: 代表台 5 × 11 波 × 版（base ／ sss ／ ssn）・打ち切り %・壊れの兆し（5 秒）
    dotnet run --project BattleSim -c Release 0 sh361 compare [版,…]    # 第361期 §6 の 4: `compare` 64 行 × 版 ＋ 段0 の前（`Pin360`）とのセルの差（17 秒）
    dotnet run --project BattleSim -c Release 0 sh361 log <版> <台> <波> [seed]   # 第361期: 1戦のログ（台 c ／ f ／ g ／ 並びの名前・版 base ／ sss ／ ssn）
    dotnet run --project BattleSim -c Release 0 sh361 check             # 第361期 自己検査（段0 のササ・SS-s の散る ／ 読み手が拾う ／ 読み手なしで消える ／ 返しを起こさない・SS-n の遠くへ ／ 隣がいれば今どおり・verbose・試遊の台・PickOne）
    dotnet run --project BattleSim -c Release 0 sh362 p0                # 第362期 Phase 0: 自傷の流れ（味方が味方に与えた傷の書き手 ／ 読み手・compare 64 行 ＋ 試遊の台 × 本編5 ／ 近衛 ／ ボス・seed 0..19）・カドの診断（カドの行 10 × ボス ／ 近衛 ／ 大隊・素体との差）・勇者戦の傷の推移（数秒）
    dotnet run --project BattleSim -c Release 0 sh362 seats             # 第362期 §5: カド ／ アカ ＋ リィカ・ミサ・グザ・ボルグ・ヒサ・ドハ・ムド・リリから3枚（56 組）× 120 ＝ 6,720 並び × 規定 ／ KD-t ／ KD-r・リリなし ／ あり・両立・カドの席・剥いた T
    dotnet run --project BattleSim -c Release 0 sh362 flow [版,…]       # 第362期 §7 の 1・2: カドの一撃（反撃 ／ 殴りかかりの回数と1回の量・剥いた T・倒れた T）× 版・ボスの1ターンの与ダメ（カド ／ アカ ／ ほか）と勇者の回復・カドの傷
    dotnet run --project BattleSim -c Release 0 sh362 boards [版,…]     # 第362期 §7 の 3・6: 代表台 4 × 11 波 × 版（base ／ kdt ／ kdr）・打ち切り %・壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh362 axes              # 第362期 §7 の 4: 軸の横並び（第348期 §3 の物差し・`inv348` の台から「反撃」を除いた軸 ＋ 自傷（カド）の行 × 版）
    dotnet run --project BattleSim -c Release 0 sh362 compare [版,…]    # 第362期 §7 の 5: `compare` 64 行 × 版 ＋ 段0 の前（`Pin361`）とのセルの差
    dotnet run --project BattleSim -c Release 0 sh362 log <版> <台> <波> [seed]   # 第362期: 1戦のログ（台 ＝ 並びの名前「リィカ・ミサ・カド・アカ・ボルグ」か compare の行名の頭・版 base ／ kdt ／ kdr）
    dotnet run --project BattleSim -c Release 0 sh362 check             # 第362期 自己検査（段0 のササ（遠くへ ／ 旧は消える）・KD-t の重さ（傷 ／ 傷 0 ／ 削られた最大HP）・KD-r（剥く前 ／ 5割の境 ／ 次の手番から殴る ／ 最も手強い敵 ／ 巻き込み ／ 戻らない ／ 反撃は続く）・verbose・出来事・試遊の台・PickOne）
    dotnet run --project BattleSim -c Release 0 sh363 p0                # 第363期 Phase 0: 味方が受けた傷（実際に減った HP・ターンごと・敵 ／ 味方 ／ 自分 ／ 刻み・うち惨禍・累計）・今の傷の合計・勇者の残りHP（回復の前 ／ 後）・アカの手番 ／ 倒れた T（S ／ N ／ 反撃 (ヒサ×カド) × ボス ／ 近衛 ／ 大隊・seed 0..19・1 秒）
    dotnet run --project BattleSim -c Release 0 sh363 seats             # 第363期 §5: カド ／ アカ ＋ リィカ・ミサ・グザ・ボルグ・ヒサ・ドハ・ムド・リリから3枚（56 組）× 120 ＝ 6,720 並び × 規定 ／ AK-n ／ AK-s・リリなし ／ あり・両立・アカの席・アカの一撃（70 秒）
    dotnet run --project BattleSim -c Release 0 sh363 flow [版,…]       # 第363期 §7 の 1・2: アカの一撃（撃った回数 ／ 1回の量 ／ 最初の T・血の出どころ・倒れた T ／ 降りかかった血）× 版・ボスの1ターンの与ダメ（カド ／ アカ ／ ほか）と勇者の回復 ／ 残りHP ／ アカの血
    dotnet run --project BattleSim -c Release 0 sh363 boards [版,…]     # 第363期 §7 の 3・6: 代表台 6 × 11 波 × 版（base ／ akn ／ aks）・打ち切り %・壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh363 axes              # 第363期 §7 の 4: 軸の横並び（第348期 §3 の物差し・`inv348` の台から「反撃」を除いた軸 ＋ 自傷の行 × 版）
    dotnet run --project BattleSim -c Release 0 sh363 compare [版,…]    # 第363期 §7 の 5: `compare` 64 行 × 版 ＋ 段0 の前（`Pin362`）とのセルの差・(G2)
    dotnet run --project BattleSim -c Release 0 sh363 log <版> <台> <波> [seed]   # 第363期: 1戦のログ（台 ＝ 並びの名前「ボルグ・ミサ・ヒサ・カド・アカ」か compare ／ 試遊の行名の頭・版 base ／ akn ／ aks）
    dotnet run --project BattleSim -c Release 0 sh363 check             # 第363期 自己検査（段0 のカド（剥く ／ 旧は剥かない ／ 固定の口）・AK-n（撃つ量 ／ 治すと減る ／ 倒れた味方は入らない ／ 無傷は素の一撃 ／ 倒れたとき降る量）・AK-s（敵 ／ 味方 ／ 自分 ／ 刻みが溜まる ／ 破片は入らない ／ 治しても減らない ／ 過剰分は入らない ／ 閾に届かない手番は溜め ／ 届いたら全部）・verbose・出来事・試遊の台・PickOne）
    dotnet run --project BattleSim -c Release 0 sh364 p0                # 第364期 §2 Phase 0: 台 B（ボルグ・ミサ・ヒサ・カド・アカ）の後3 を R0 AK-n ／ R1 規定のアカ ／ R2 素体・全体 ／ R3 素体・単体 ／ R4 何もしない ／ R5（5 枚から選ぶ）に替える × ボス ／ 近衛 ／ 大隊・seed 0..99（1 秒）
    dotnet run --project BattleSim -c Release 0 sh364 seats [aka|gare]  # 第364期 §4: アカ 6,720 並び × AK-n ／ AKn-A ／ AKn-B（ミサ＋ボルグ＋ヒサを含む ／ 含まない）・ガレ 3,360 並び × 規定 ／ GR-A ／ GR-B（ネルを含む ／ 含まない）（127 秒）
    dotnet run --project BattleSim -c Release 0 sh364 reach             # 第364期 §6 の 2: 勇者への届き方（代表台 × 版・見る駒の勇者への与ダメ ／ 1回 ／ 回数・1ターンの最大と出どころ・勇者への一撃 T1〜T3）
    dotnet run --project BattleSim -c Release 0 sh364 boards            # 第364期 §6 の 3・5: 代表台 8 × 11 波 × 版（アカ base ／ akn ／ akna ／ aknb・ガレ gare ／ gra ／ grb）・壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh364 compare           # 第364期 §6 の 4: `compare` 64 行 × 版（規定との差・(G2)）
    dotnet run --project BattleSim -c Release 0 sh364 log <版> <台> <波> [seed]   # 第364期: 1戦のログ（台 ＝ 並びの名前か compare ／ 試遊の行名の頭）
    dotnet run --project BattleSim -c Release 0 sh364 check             # 第364期 自己検査（版の定義・形 A（5 ／ 1 ／ 2 ／ 9 体）・形 B（5 発 ／ 半分 ／ 1 体 ／ 3 体で 2 ／ 2 ／ 1 ／ 倒れた敵を飛ばす ／ 1発ずつ一撃）・規定は今どおり・R4・verbose・試遊の台・PickOne）
    dotnet run --project BattleSim -c Release 0 sh365 trace [seed]      # 第365期 §4-2: 台 B（ボルグ・ミサ・ヒサ・カド・アカ）× 勇者 × seed の T1〜T3 を出来事の順に（羽 ／ 層 ／ 玉 ／ 叫びの推移・後3 ＝ 規定のアカ ／ 何もしない素体）
    dotnet run --project BattleSim -c Release 0 sh365 count             # 第365期 §4-3: 台 B × 勇者・seed 0..99・T1〜T5 の輪の数え上げ（羽の入口 ／ 羽の一撃 ／ 叫び ／ 溢れ ／ 玉 ／ 号令 ／ 上限 ／ 層 ／ ミサの与ダメ）（1 秒）
    dotnet run --project BattleSim -c Release 0 sh365 cuts              # 第365期 §4-4: 計測専用の切り C0〜C6（engine の `ChainCut365`・既定 0）× 台 B × 勇者 ／ 近衛 ／ 大隊・seed 0..99（1 秒）
    dotnet run --project BattleSim -c Release 0 sh365 check             # 第365期 自己検査（段0 のアカ ／ ガレ（集まる全体が働く ／ 旧では働かない ／ 固定の口）・計測のスイッチが盤面を変えない・verbose・切りが効く・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh366 boards            # 第366期 §2-2: 代表台（台 B ／ 標の守り型 ／ 標経済 ／ 試遊・標 三人組 ／ 反撃 (ヒサ×カド)）× 11 波 × 版（規定 ／ P-t ／ P-60 ／ P-180）・seed 0..99・台 B × 勇者の輪の数え上げ（羽 ／ 号令 ／ 玉 ／ 持ち越し ／ 捨てた）・壊れの兆し（12 秒）
    dotnet run --project BattleSim -c Release 0 sh366 compare           # 第366期 §2-2 の 4: `compare` 64 行 × 版（ヒサのいる行だけを版で回す・(G2)）（33 秒）
    dotnet run --project BattleSim -c Release 0 sh366 flow              # 第366期 §3-2: 毒の流れ（`compare` の毒 ／ 澱みの行 8 台 × 本編 第5波 ／ 近衛 ／ 大隊 ／ ボス・seed 0..19・書いた層 ／ 減らした層（`CounterProbe`）・刻み・与ダメ・勇者の蝕み・蝕みなしの勇者の対照）（3 秒）
    dotnet run --project BattleSim -c Release 0 sh366 swap              # 第366期 §3-3: 毒の駒を同じ席の素体に替えた差（毒の行 × 4 波・seed 0..99）（7 秒）
    dotnet run --project BattleSim -c Release 0 sh366 check             # 第366期 自己検査（版の定義・P-t はターンの終わりに 0 ／ T1 までは規定と同じ・P-60 ／ P-180 は上限を超えない・verbose ／ 計数のスイッチ・素体の替え ／ 蝕みなしは器具の中だけ・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh367 pick              # 第367期 §3-2: 毒特化・勇者の守り（毒爆弾のラウの席にゴルム ／ ドルガ ／ ササ）を GV の勇者（seed 0..19）で選ぶ
    dotnet run --project BattleSim -c Release 0 sh367 poison            # 第367期 §3-3: 毒の4台 × 版（規定 ／ G ／ V ／ GV）× 6 波（ボス ／ 近衛 ／ 大隊 ／ 本編 第2 ／ 5波 ／ 蝕みなしの勇者）・seed 0..99・勇者の層 ／ 書き手 ／ 刻みの割合 ／ 漏れと吸い ／ 誰が何Tに倒れたか ／ 壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh367 yoke              # 第367期 §4-2: 軛は刻みを切らない（Y）—— 8 台 × 第4波 ／ 強い条件の第4波 × 規定 ／ Y・切られた ／ 通った刻み
    dotnet run --project BattleSim -c Release 0 sh367 hisa              # 第367期 §5-2: ヒサ H1（羽の一撃では叫ばない）—— 標軸の5台 × 9 波 × 規定 ／ H1・叫びと癒し
    dotnet run --project BattleSim -c Release 0 sh367 compare <G|V|GV|Y|H1>  # 第367期: `compare` 64 行 × 版（版の駒のいる行だけを版で回す・Y は全行・(G2)）
    dotnet run --project BattleSim -c Release 0 sh367 check             # 第367期 自己検査（版の定義・規定は今どおり・G ／ V ／ Y を直に・H1 は第365期の切り 1 と全戦同じ・verbose・器具の中だけ・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh368 boards            # 第368期 §3-3: 6 台（試遊・毒 ／ 毒特化・集団 ／ 澱み喰い ／ 毒 (グザ×ミオ×ラウ) ／ 反転の2台）× 版（規定 ／ R ／ RC ／ RCS）× 6 波・seed 0..99・誰が何Tに倒れたか・漏れの行き先・スィドの層と衣・消えた刻みと反転・勇者の層・壊れの兆し（5 秒）
    dotnet run --project BattleSim -c Release 0 sh368 compare <R|RC|RCS>  # 第368期: `compare` 64 行 × 版（スィド ／ グザ ／ ヴィオのいる行だけを版で回す・(G2)）（10 秒）
    dotnet run --project BattleSim -c Release 0 sh368 check             # 第368期 自己検査（段0 の規定 ／ 旧の定義 ／ 固定の口 ／ 第367期の版と勝敗が同じ・毒に強い ／ 毒の衣 ／ 吸い分けを直に・verbose・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh369 boards              # 第369期 §4: 5 台（試遊・毒 ／ 毒特化・集団 ／ 澱み喰い ／ 毒+ベニ+ラウ ／ 毒 (グザ×ミオ×ラウ)）× 版（規定 ／ RCS ／ Z1 ／ Z2 ／ Z3）× 6 波・seed 0..99・誰が何Tに倒れたか・ループ（段 ／ 返り毒 ／ 勇者の層と書き手）・味方の毒の行き先・壊れの兆し（3 秒）
    dotnet run --project BattleSim -c Release 0 sh369 compare <RCS|Z1|Z2|Z3>  # 第369期: `compare` 64 行 × 版（スィド ／ グザ ／ ヴィオのいる行だけを版で回す・(G2)）（7 秒）
    dotnet run --project BattleSim -c Release 0 sh369 check               # 第369期 自己検査（規定は今どおり・噴き出しの段 ／ 返り毒 ／ ヴィオ Z ／ スィド Z を直に・verbose と再現性・試遊の台・`Roll(` +1）
    dotnet run --project BattleSim -c Release 0 sh370 boards              # 第370期 §4: 6 台（試遊・毒 ／ 攻撃力の台（ガン）／ 毒特化・集団 ／ 澱み喰い ／ 毒+ベニ+ラウ ／ 毒 (グザ×ミオ×ラウ)）× 版（規定 ／ RCS ／ W1 ／ W2 ／ W3）× 6 波・seed 0..99・誰が何Tに倒れたか・ループのターンごと（跳ねた ／ ヴィオの攻撃力 ／ 毒 ／ スィドの衣と返し ／ 勇者の層）・勇者へ書いた層・跳ねた毒の行き先・壊れの兆し（3 秒）
    dotnet run --project BattleSim -c Release 0 sh370 beni                # 第370期 §4-1: 毒+ベニ+ラウ × 第369期の Z1 から1つずつ戻す切り分け（(a)〜(e) ＋ 対照 (f)・勇者 ／ 蝕みなし・seed 0..99）（1 秒）
    dotnet run --project BattleSim -c Release 0 sh370 compare <W1|W2|W3>  # 第370期: `compare` 64 行 × 版（スィド ／ グザ ／ ヴィオのいる行だけを版で回す・(G2)）（7 秒）
    dotnet run --project BattleSim -c Release 0 sh370 check               # 第370期 自己検査（規定は今どおり・返り毒 ／ 段 ／ ヴィオ W を直に・軛の波・verbose と再現性・器具の中だけ・`checkup` の札の表を読んで確かめる・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh371 boards              # 第371期 §3-1: 5 台（試遊・毒 ／ 毒特化・集団 ／ 澱み喰い ／ 毒+ベニ+ラウ ／ 毒 (グザ×ミオ×ラウ)）× 版（規定 ／ W1 ／ W2 ／ W4 ／ W5）× 6 波・seed 0..99・誰が何Tに倒れたか・ループの表・勇者へ書いた層・跳ねた毒の行き先・ヴィオの攻撃力の最大・壊れの兆し（3 秒）
    dotnet run --project BattleSim -c Release 0 sh371 seats               # 第371期 §3-2: 試遊・毒の5枚の並べ替え 120 通り × W2 ／ W5 × 勇者 ／ 蝕みなし ／ 近衛（seed 0..19）・上位5並び・スィドの隣の組ごとの吸い（2 秒）
    dotnet run --project BattleSim -c Release 0 sh371 compare <W4|W5>     # 第371期: `compare` 64 行 × 版（スィド ／ グザ ／ ヴィオのいる行だけを版で回す・(G2)）（7 秒）
    dotnet run --project BattleSim -c Release 0 sh371 check               # 第371期 自己検査（規定は今どおり・スィド Y ／ W4 の上限なしを直に・verbose と再現性・器具の中だけ・`checkup` の札がそろう・試遊の台（席替えの台は1位を組み直す）・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh372 boards              # 第372期 §3-2: 5 台（試遊・毒 ／ 試遊・毒 席替え ／ 毒特化・集団 ／ 澱み喰い ／ 攻撃力の台）× 版（規定 ／ Va ／ Vb ／ Vc）× 6 波・seed 0..99・誰が何Tに倒れたか・ループの表（撃った数つき）・ヴィオの毒の行き先（敵の数 ／ 最も深い敵）・段に上がったターン・壊れの兆し（3 秒）
    dotnet run --project BattleSim -c Release 0 sh372 compare <Va|Vb|Vc>  # 第372期: `compare` 64 行 × 版（ヴィオのいる行だけを版で回す）（12 秒）
    dotnet run --project BattleSim -c Release 0 sh372 check               # 第372期 自己検査（段0 の規定 ＝ W5・旧 ／ 固定の口・規定の台と W5 の駒の台が一致・連撃の段 ／ 的 ／ 途中で倒れる・規定のヴィオは1発・verbose と再現性・`checkup` の札・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh373 boards              # 第373期 §3-2: 4 台（試遊・毒 ／ 席替え ／ 毒特化・集団 ／ 澱み喰い）× 版（規定 ／ A1 ／ A2）× 6 波・seed 0..99・誰が何Tに倒れたか・スィドが倒れた戦とターン（精鋭）・吐いた毒の行き先・ヴィオの攻撃力 ／ 段・スィドの層 ／ 衣・壊れの兆し（2 秒）
    dotnet run --project BattleSim -c Release 0 sh373 seats               # 第373期 §3-3: 試遊・毒の5枚の並べ替え 120 通り × 規定 ／ A1 × ボス ／ 蝕みなし ／ 近衛（seed 0..19）・上位5並び・ヴィオの隣の組ごと（2 秒）
    dotnet run --project BattleSim -c Release 0 sh373 guren               # 第373期 §4: 試遊・毒 紅 × 7 波（seed 0..99）＋ ポンの試遊の条件の1戦（第4波・HP 1000% ／ 攻 300%・seed 7）＋ あふれの見積り（HP 1,000,000%・30T）（1 秒）
    dotnet run --project BattleSim -c Release 0 sh373 compare <A1|A2>     # 第373期: `compare` 64 行 × 版（ヴィオのいる行だけを版で回す）（7 秒）
    dotnet run --project BattleSim -c Release 0 sh373 check               # 第373期 自己検査（段0 の規定 ＝ Va・旧 ／ 固定の口・規定の台と第372期の Va の台が一致・吐き戻しの量 ／ 等分 ／ 衣の持ち主 ／ 隣なし ／ 倒れていた・規定のヴィオは吐かない・経路と添字・verbose と再現性・`checkup` の札・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh374 boards                     # 第374期 §4: 6 台（試遊・毒 ／ 席替え ／ 毒特化・集団 ／ 澱み喰い ／ 試遊・毒 紅 ／ 傷の台）× 版（規定 ／ S10 ／ S20 ／ C ／ S10C）× 6 波（紅の台は強い第4波も）・seed 0..99・誰が何Tに倒れたか・スィドの層 ／ 衣 ／ 返し・ヴィオの攻撃力 ／ 段 ／ 血を啜った・アカの撃った血・紅の台・壊れの兆し（3 秒）
    dotnet run --project BattleSim -c Release 0 sh374 compare <S10|S20|C|S10C>  # 第374期: `compare` 64 行 × 版（スィド ／ ヴィオのいる行だけを版で回す）（7 秒）
    dotnet run --project BattleSim -c Release 0 sh374 check                      # 第374期 自己検査（版の定義・規定は今どおり・経路と添字・開戦の衣（T1 の層・刻まれない・衣と返しが読む・会戦の次の戦）・血を啜る（起きる条件・量・HP 1 未満にしない・被弾の札が起きない・隣なし）・verbose と再現性・`checkup` の札・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh375 boards              # 第375期 §4-3: 4 台（試遊・自傷 ／ 自傷 ＋ ヴィオ ／ 台 B ／ 台 B ＋ ヴィオ）× 版（規定のヴィオ ／ C）× 5 波・seed 0..99・誰が何Tに倒れたか・飢えたターン ／ 啜った HP ／ ヴィオの攻撃力 ／ 段・アカ ／ カドの量・壊れの兆し（1 秒）
    dotnet run --project BattleSim -c Release 0 sh375 summary             # 第375期 §3 の 5: 毒軸の代表の台 × 勇者 ／ 蝕みなし ／ 近衛 ／ 大隊（段0 の後の規定・seed 0..99）（1 秒）
    dotnet run --project BattleSim -c Release 0 sh375 check               # 第375期 自己検査（段0 の規定 ＝ S10・旧 ／ 固定の口・規定の台と第374期の S10 の台が一致・C の台に毒の供給役がいない・並び・verbose と再現性・`checkup` の札・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh376 check               # 第376期 自己検査（段0 の規定 ＝ C・旧 ／ 固定の口・規定の台と第375期の台の差は啜りが起きた戦だけ・試遊・ヴィオ 台B ＝ 第375期の版の台・出来事 `BloodSip` の数 ／ 量 ／ HP・verbose と再現性・`checkup` の札・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh376 summary             # 第376期: 毒の代表の台 ＋ 試遊・ヴィオ 台B × 4 波の段0 の動き（第375期の規定 → 規定）と1戦の啜り（seed 0..99・1 秒）
    dotnet run --project BattleSim -c Release 0 sh377 inv                # 第377期 §2-2: 死の台 5（ツギ入りは参考）× 本編 第5波 ／ 近衛 ／ 大隊 ／ ボス（seed 0..19・verbose）——誰が何Tに倒れたか（分布・倒した敵）・死の数・リィカの層 ／ 最大層 ／ 3 層 ／ 倒れたT・出た量・ボスで受けた一撃と HP の推移・勝ち方の質・リィカの火力の頭打ち（ボス ／ 的・一 ／ 的・九のターンごとの与ダメ）
    dotnet run --project BattleSim -c Release 0 sh377 attrib             # 第377期 §2-3: ツギなしの死の台 4 × 各駒を素体（器具の中だけ）に替えた差 × 4 波（seed 0..99）＋ `docs/roster_audit.md` の理想台の帰属
    dotnet run --project BattleSim -c Release 0 sh377 vers               # 第377期 §3-4: 死の台 5 × 版（規定 ／ R-繋 ／ R-積 ／ M ／ R-積M）× 8 物差し（seed 0..99）＋ 火力（的・一 ／ 的・九 8T・他の軸と並べる）——湧いた体 ／ 層 ／ 勝ち方の質 ／ 壊れの兆し（層 10 超・あふれ）
    dotnet run --project BattleSim -c Release 0 sh377 mix                # 第377期 §3-4: 寄せ集めの台 50（リィカ ＋ 死の札を持たない4枚・席もランダム・`new Random(377)`）× 素体 ／ 規定 ／ R-繋 ／ R-積 × 8 物差し（seed 0..19）
    dotnet run --project BattleSim -c Release 0 sh377 compare <R-繋|R-積|M|R-積M>   # 第377期: `compare` 64 行 × 版（その版が替える駒のいる行だけを回す・seed 0..199）
    dotnet run --project BattleSim -c Release 0 sh377 row <行名>          # 第377期: `compare` の1行 × 版 × 本編 第2〜5波（動いた理由を見る・seed 0..199・verbose）
    dotnet run --project BattleSim -c Release 0 sh377 check              # 第377期 自己検査（亡者 ／ 版の定義・朽ち・亡者起こし ／ 芽吹きの回数 ／ 儚い駒 ／ 空き ／ 湧く枠（既定の召喚は今どおり）・ムグが倒れた後は芽吹かない・R-繋 は層が増えず繋ぐ ／ R-積 は 1 増える・代償・台の上の湧いた数 ／ 蘇生・規定のリィカ ／ ムグの行が `docs/balance.md` と一致・素体 ／ 寄せ集めは器具の中だけ・verbose と再現性・`checkup` の札・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh378 vers               # 第378期 §3-2: 死の台 5 × 版（規定 ／ 土台 R-積M ／ E ／ L ／ EL ／ ELU）× 8 物差し（seed 0..99・verbose）——誰が何Tに倒れたか・リィカ（1人になったT ／ 6 ／ 9 層 ／ 1ターンの最大）・湧いた体（味方 ／ 敵の亡骸 ／ 芽吹き）・勇者の HP の推移 ／ 1,200 超のターン・壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh378 mix                # 第378期: 寄せ集めの台 50（第377期と同じ）× 素体 ／ 規定 ／ 土台 ／ E ／ L ／ EL ／ ELU × 8 物差し（seed 0..19）
    dotnet run --project BattleSim -c Release 0 sh378 axes               # 第378期 §3-3: 近衛 ／ 大隊 ／ ボスの1ターンの最大の与ダメ（隊の合計）とボスの倒しT——死の台 × 規定 ／ 土台 ／ ELU と他の軸の試遊の台（seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh378 compare <土台|E|L|EL|ELU>   # 第378期: `compare` 64 行 × 版（リィカ ／ ムグのいる行だけを回す・seed 0..199）
    dotnet run --project BattleSim -c Release 0 sh378 row <行名>          # 第378期: `compare` の1行 × 版 × 本編 第2 ／ 4 ／ 5波（seed 0..199）
    dotnet run --project BattleSim -c Release 0 sh378 check              # 第378期 自己検査（版の定義・E: 3 層未満では起きない ／ 起きる ／ 空き ／ 代償 ／ 亡者の死で層 +1・L: 層 5/6/9 の発数 ／ 的の巡り ／ ボスで連撃・U: 4 体目が湧く ／ 儚い駒からは湧かない・土台 ＝ 第377期の R-積M・規定のリィカ ／ ムグの行が `docs/balance.md` と一致・寄せ集め ／ 素体は器具の中だけ・verbose と再現性・`checkup` の札・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh379 stage0             # 第379期 §2-3 段0: `compare` 64 行 旧（`Pin378`）→ 新（目覚めたリィカ）・死の4台 × 5 波 旧 → 新（seed 0..99）・寄せ集め 50 台 × 8 物差し（seed 0..19）
    dotnet run --project BattleSim -c Release 0 sh379 vers               # 第379期 §3-3: 4 台（死の連鎖 ／ 継ぎ当て ／ 死・ソム ／ 死・ゾト抜き）× ムグ（規定 ／ 撒き1 ／ 撒き全 ／ 育つ）× 8 物差し（seed 0..99・verbose）——ボスの層 ／ 9 層 ／ 1人 ／ 与ダメ ／ 勇者の HP・湧いた体・層の出どころ・隊の1ターンの最大・壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh379 compare <撒き1|撒き全|育つ>   # 第379期: `compare` 64 行 × ムグの版（ムグのいる行だけ版で変わる・seed 0..199）
    dotnet run --project BattleSim -c Release 0 sh379 check              # 第379期 自己検査（段0 の規定 ／ 旧 ／ 固定の口・撒き1 ／ 撒き全 ／ 育つ（育つことは死ではない・若いムグ）・胞子 ／ 若いムグの死で層 +1・分裂は今どおり・verbose と再現性・`checkup` の札・試遊の台・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh380 stage0             # 第380期 §2-3 段0: `compare` 64 行 旧（`Pin379`）→ 新（ムグ 撒き全）・ムグのいる代表台 5 × ボス ／ 近衛 ／ 大隊 ／ 第5波 ／ 強い条件 旧 → 新（seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh380 seats              # 第380期 §3: 死の台の席の探索（リィカ ／ ヴェル ／ ムグ ＋ 2枠・全 120 並び）段1 → 段2 → 段3・本体（2枠にヒーラー無し）と参考（ヒーラー2枚）・約1時間
    dotnet run --project BattleSim -c Release 0 sh380 check              # 第380期 自己検査（段0 の規定 ／ 旧 `MugH379` ／ 固定の口・規定のムグ ＝ 撒き全の動き・探索の母集団（ツギ ／ リリ無し・ヒーラー）・試遊の台・verbose と再現性・`checkup` の札・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh381 dead               # 第381期 §3-1 の 1: 死の台（第380期の上位 10 ＋ 死の連鎖）× ヴェル（規定 ／ S2 ／ S2n ／ S10）× 8 物差し（seed 0..99）——勝率・誰が何Tに（本当の死 ／ 起き上がり）・起き上がり・層の出どころ・勇者の HP・壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh381 heal               # 第381期 §3-1 の 2: 上位 3 台の耐久役 → ヒサ ／ シオ ／ ベニ（9 台）× ヴェル 4 列 × 8 物差し
    dotnet run --project BattleSim -c Release 0 sh381 outside            # 第381期 §3-1 の 3: 死の外の4台で1枚をヴェルに替えた最良（seed 0..19 で選び最良だけ seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh381 compare            # 第381期: `compare` 64 行 × ヴェルの版 S2 ／ S2n ／ S10（ヴェルのいない行が動いたら「止める」）
    dotnet run --project BattleSim -c Release 0 sh381 check              # 第381期 自己検査（版の駒・開戦時の分け方・起き上がり（死の出来事 ／ 層 ／ 同じ席 ／ 自分の死の札を起こさない）・手番の選び方・ヒーラーの定義・規定の `compare` ・試遊の台・verbose・`checkup`・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh382 stage0             # 第382期 §2-3 段0: `compare` 64 行 旧（`Pin381`）→ 新（魂を分けるヴェル）・第381期の S2 の列と同じか・死の台の代表 5 × 5 波 旧 → 新（seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh382 cmp                # 第382期 §3: 4 台（スィド ／ ゴルム ／ ボルグ ＋ 候補・死の連鎖のゾトの席）× 候補 6（楽士 D1 ／ D1n ／ トモ ／ ドハ ／ ガン ／ 素体）× 8 物差し（1〜3 は 120 並びを探す）——補助の回数と受けた駒・誰が何Tに
    dotnet run --project BattleSim -c Release 0 sh382 check              # 第382期 自己検査（段0 の規定 ／ 旧 `VelH381` ／ 固定の口・規定のヴェル ＝ S2 の動き・ヒーラーの一覧（旧 ／ 今）・楽士（倒れていれば最も強い味方が1回 ／ 倒れていなければ殴る ／ 自分は選ばれない ／ 起き上がる死も数える ／ D1 の敵の再行動 ／ D1n は無し）・試遊の台・verbose・`checkup`・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh383 dead               # 第383期 §3-1: 第382期の4台 × 候補（楽士 D2 ／ D1n ／ 素体 ／ 参考 D1）× 8 物差し（1〜3 は並びを探し直す）——敵の再行動の中で倒れた味方 ／ 積もった層・誰が何Tに
    dotnet run --project BattleSim -c Release 0 sh383 outside            # 第383期 §3-2: 死の外の6台で1枚を楽士（D2 ／ D1n）に替えた最良（seed 0..19 で選び最良だけ seed 0..99）——奏でた回数
    dotnet run --project BattleSim -c Release 0 sh383 check              # 第383期 自己検査（D2: 奏でた手番では必ず味方の後に最も強い敵が1回 ／ 殴った手番は動かない ／ 控えた敵が倒れていれば動かない・D1n は第382期の列と一致・試遊の台・verbose・`checkup`・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh384 dead               # 第384期 §3-1 の 1: 第383期の4台 × 候補（楽士 G1 ／ G2 ／ D2 ／ 素体）× 8 物差し（1〜3 は並びを探し直す）——奏でた回数と音の出どころ（傷 ／ 倒れた ／ 捨てた）
    dotnet run --project BattleSim -c Release 0 sh384 outside            # 第384期 §3-1 の 2: 死の外の6台で1枚を楽士（G1 ／ G2 ／ D2）に替えた最良——波ごとの奏でた回数・「版・楽士 外」の選び
    dotnet run --project BattleSim -c Release 0 sh384 check              # 第384期 自己検査（音: 傷の量 ／ はみ出しを数えない ／ 倒れるたび ／ 起き上がる死 ／ 儚い駒 ／ 上限・奏でる: 閾値ぶん ／ 届かなければ殴る ／ 余り・マイナス・D2 は第383期の列と一致・試遊の台・verbose・`checkup`・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh385 stage0             # 第385期 §2-5 段0: `compare` 64 → 66 行（足した2行・ウケの行）・エレの台 × 5 波 旧（版の楽士 G1）→ 新（エレ）
    dotnet run --project BattleSim -c Release 0 sh385 axes               # 第385期 §3-1 の 4: 死の台 6 ＋ 他の軸の試遊の台 8 × ボス ／ 近衛 ／ 大隊 ／ 本編 第5波 ／ 強い条件・倒しT・隊の1ターンの最大（死軸のまとめの表）
    dotnet run --project BattleSim -c Release 0 sh385 mix                # 第385期 §3-1 の 5: 寄せ集めの台 50（第377期と同じ台）× 素体 ／ 今のリィカ（seed 0..19）
    dotnet run --project BattleSim -c Release 0 sh385 check              # 第385期 自己検査（エレの札 ／ 文面 ／ `Id`・ロスター（ウケは `Retired`）・エレ ＝ G1 の動き・`compare` の2行・試遊の台・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh386 vers               # 第386期 §3: 死の台 6 ＋ 試遊・毒（ドルガ → ムグ）× 胞子の版（規定 ／ S0 殴らない ／ P 弾けて毒 ／ Q 寄生 ／ PQ）× 8 物差し（seed 0..99）——§3-3 の 1〜8（胞子 ／ 毒 ／ 寄生 ／ 層 ／ 誰が何Tに ／ 壊れの兆し）
    dotnet run --project BattleSim -c Release 0 sh386 compare [S0|P|Q|PQ] # 第386期 §3-1 の 3: `compare` のムグのいる行だけ × 胞子の版（seed 0..199・ムグのいない行は版の写像で変わらないことだけ確かめる）
    dotnet run --project BattleSim -c Release 0 sh386 check              # 第386期 自己検査（版の胞子 ／ ムグの定義・撒く ／ 分裂で版の胞子・殴らない・弾けて毒（撃破者が敵だけ）・寄生（消える ／ 死なない ／ 層 ／ 音 ／ 枠）・寄生の食い（撃ち手）・亡骸から湧く（空いた枠まで）・規定の `compare` 全行・試遊の台・verbose・毒の経路・`checkup`・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh387 zero               # 第387期 §3-2: 段0（胞子の弾けて毒 P を規定に）の `compare` の動き（第386期の規定 ↔ 今・seed 0..199）／ ムグのいる試遊の台 4 × 5 物差し（seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh387 use                # 第387期 §4-2: 残りの 10 枚（カリ ／ ウロ ／ トモ ／ ノミ ／ セッキ ／ ハギ ／ クビ ／ バン ／ ドルガ ／ ガン）のいる `compare` の行と素体に替えた差（本編 第2〜5波・seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh387 swap               # 第387期 §4-3: 試遊の台 × 1枚を 10 枚に替えた台（段1 seed 0..9 → 段2 駒ごとの上位 3 台 × 8 物差し seed 0..99・札の働き ／ 誰が何Tに）
    dotnet run --project BattleSim -c Release 0 sh387 overlap            # 第387期 §4-4: ロスター 52 枚を試遊の台の席に替えた差の並びで近い駒 ／ 替え合いの差
    dotnet run --project BattleSim -c Release 0 sh387 dolga              # 第387期 §4-5: ドルガ ／ ガンのいる `compare` の行 ／ 試遊の台 × ボス ／ 近衛 ／ 大隊 ／ 強い条件（seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh387 check              # 第387期 自己検査（規定の胞子 ／ ムグの札と文面・出す胞子（旧のムグは旧の胞子）・規定のムグ ＝ 第386期の MugP・固定の口 `Pin386` ／ `VersionsH386`・過去の器具の胞子の固定・`checkup` の札の表・素体 ／ 替えた台は器具の中だけ・`compare` 全行・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh388 cmp                # 第388期 §3-1 の 1: 今のハギのいる `compare` の行（5 行）× 版（今 ／ H1 ／ H2 ／ H3 ／ H3s ／ 素体・第1〜5波・seed 0..199）とハギの働き（本編 第2〜5波・seed 0..19）
    dotnet run --project BattleSim -c Release 0 sh388 swap               # 第388期 §3-1 の 2: 試遊の台 × 1枚をハギ（版）に替えた台（段1 seed 0..9 → 版ごとの上位 3 台 × 8 物差し seed 0..99・同じ席に素体 ／ 今のハギ）
    dotnet run --project BattleSim -c Release 0 sh388 atk                # 第388期 §3-1 の 3: アタッカーの1枚（ホタ ／ ミサ ／ シガ ／ ヴィオ ／ ボルグ）をハギ（版）に替えた台 5 × 列 7 × 8 物差し（seed 0..99）——§3-3 の 1〜6 と壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh388 rica               # 第388期 §3-1 の 4: リィカと並べる台 2（死の連鎖のゾトの席 ／ 死 エレのスィドの席）× 列 7 × 8 物差し（seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh388 log <台> <列> <物差し 0..7> <seed>   # 第388期: §3-1 の 3 ／ 4 の台の1戦のログ（列 ＝ 元 ／ 今のハギ ／ H1 ／ H2 ／ H3 ／ H3s ／ 素体）
    dotnet run --project BattleSim -c Release 0 sh388 check              # 第388期 自己検査（版の札と文面・刈り取り（狙い ／ 2 割以下 ／ 軛に切られない ／ 再行動 2 回まで）・追撃（5 割を上から ／ 攻 ＋ 1 割 ／ 1ターン1回 ／ 自分の一撃では起きない ／ 刈り取らない）・魂（死 +2 ／ 割る +1 ／ 三角数 ／ 3・6・9 ／ 薄れる ／ 会戦）・加速・巻き込み・規定のハギ ／ `compare` 全行・試遊の台 2 台 ／ `VersionsH387`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh389 cmp                # 第389期 §3-1 の 1: 今のハギのいる `compare` の行 × 列（今 ／ 素体 ／ H2 ／ R5 ／ R4 ／ R5n ／ R5m・第1〜5波・seed 0..199）
    dotnet run --project BattleSim -c Release 0 sh389 swap               # 第389期 §3-1 の 2: 試遊の台 × 1枚をハギ（版）に替えた台（段1 seed 0..9 → 台ごとのアタッカー以外の席の最良 ／ 版ごとの上位 3 台 × 8 物差し seed 0..99・同じ席に素体）
    dotnet run --project BattleSim -c Release 0 sh389 rica               # 第389期 §3-1 の 3: リィカと並べる台 2 × 列 8 × 8 物差し（seed 0..99）——§3-3 の 1〜7・刈りの印・壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh389 best               # 第389期 §5: 「版・R5 ハギ」の台（試遊・ヴィオ 台B のカドの席）× 列 8 × 8 物差し（seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh389 log <台> <列> <物差し 0..7> <seed>   # 第389期: 1戦のログ（台 ＝ 試遊・死の連鎖 ／ 試遊・死 エレ ／ 版・R5（台B）・列 ＝ 元 ／ 今のハギ ／ 素体 ／ H2 ／ R5 ／ R4 ／ R5n ／ R5m）
    dotnet run --project BattleSim -c Release 0 sh389 check              # 第389期 自己検査（版の札と文面・魂（死 ／ 3 本の線 ／ 1ターン1回 ／ 上限 9 ／ 薄れる ／ 攻撃力は上がらない）・線（R5 ／ R4）・動き（薙ぎ ／ 2 連 ／ 列ごと ／ R5n は無し）・刈りの印・固定の巻き込み・H2 が第388期と同じ・規定の `compare` 全行・試遊の台 ／ `VersionsH388`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh390 zero               # 第390期 §2-3 段0: `compare` の動き（第389期の HEAD の balance と比べる・主判定の第五波 ／ 95% 超の行 ／ 情報セル）／ 規定のハギの2台 × 規定 ／ 旧 ／ 元 × 5 物差し（seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh390 cmp                # 第390期 §5-3 の 8: ハギのいる `compare` の行 × 列（旧 ／ 規定 ／ V1 ／ V2 ／ V3 ／ VA・第1〜5波・seed 0..199）
    dotnet run --project BattleSim -c Release 0 sh390 swap               # 第390期 §5-1: 試遊の台 × 1枚をハギ（版）に替えた台（段1 seed 0..9 → 台ごとのアタッカー以外の席の最良 ／ 版ごとの上位 3 台 × 8 物差し seed 0..99・同じ席に素体）
    dotnet run --project BattleSim -c Release 0 sh390 boards             # 第390期 §5-1 ／ §5-3: 試遊・ハギ 台B ／ 試遊・死神と墓守 ／ 試遊・死 エレ（スィドの席）× 列（元 ／ 規定 ／ V1 ／ V2 ／ V3 ／ VA）× 8 物差し——止めの内訳 ／ 勇者へのダメージの内訳・壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh390 move               # 第390期 §4: 移動軸の `compare` の 3 行 × 1枚を規定のハギに × 5 席（段1 seed 0..19）→ 行ごとの最良 2 台 × 列（元 ／ 素体 ／ 旧 ／ 規定 ／ VA）× 8 物差し・シオ ／ 線を割った主 ／ 巻き込み → 緊急退避
    dotnet run --project BattleSim -c Release 0 sh390 log <台> <列> <物差し 0..7> <seed>   # 第390期: 1戦のログ（台 ＝ 名前の頭・列 ＝ 元 ／ 規定 ／ V1 ／ V2 ／ V3 ／ VA ／ 素体 ／ 旧）
    dotnet run --project BattleSim -c Release 0 sh390 check              # 第390期 自己検査（段0 の規定のハギ ／ 旧 ／ 固定の口 ／ 試遊の台 ／ `VersionsH389`・規定 ＝ R5m の動き・第388 ／ 389期の版が変わらない・V1 ／ V2 ／ V3 の動き・刈り取りの撃破の数え・版の札と文面・`docs/`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh391 cmp                # 第391期 §3-3 の 8: ハギのいる `compare` の行 × 列（規定 ／ P1 ／ P1w ／ P1h・第1〜5波・seed 0..199）
    dotnet run --project BattleSim -c Release 0 sh391 swap               # 第391期 §3-1 の 3: 試遊の台 × 1枚をハギ（版）に替えた台（段1 seed 0..9 → 台ごとのアタッカー以外の席の最良 ／ 版ごとの上位 3 台 × 8 物差し seed 0..99・同じ席に素体）
    dotnet run --project BattleSim -c Release 0 sh391 boards             # 第391期 §3-1 の 1: 試遊・ハギ 台B ／ 試遊・死神と墓守 ／ 試遊・死 エレ（スィドの席）× 列（元 ／ 素体 ／ 規定 ／ P1 ／ P1w ／ P1h）× 8 物差し——手番 ／ 追撃の刈り取り・止めの内訳・壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh391 move               # 第391期 §3-1 の 2: 版・移動 ハギの台 × 列 ／ 移動軸の 3 行 × 版ごとに席を選び直した最良（段1 seed 0..19）× 8 物差し・シオ ／ 追撃 ／ 追撃の刈り取り
    dotnet run --project BattleSim -c Release 0 sh391 log <台> <列> <物差し 0..7> <seed>   # 第391期: 1戦のログ（台 ＝ 試遊・ハギ 台B ／ 試遊・死神と墓守 ／ 試遊・死 エレ ／ 版・移動 ハギ・列 ＝ 元 ／ 素体 ／ 規定 ／ P1 ／ P1w ／ P1h）
    dotnet run --project BattleSim -c Release 0 sh391 check              # 第391期 自己検査（版の札と文面・P1 ／ P1w ／ P1h の動き・規定のハギと `compare` 全行・試遊の台 ／ `VersionsH390`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh392 zero               # 第392期 §2 段0: `compare` の動き（第391期の HEAD の balance と比べる）／ ハギの台 3（台B ／ 死神と墓守 ／ 版・移動）× 規定 ／ 旧 × 5 物差し（seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh392 flow               # 第392期 §3-2 ／ 3-3: 手番の軸の行 9 × 本編 第5波 ／ 近衛 ／ 大隊 ／ ボス（seed 0..19）——誰が何Tに倒れたか・動かなかった手番・ガンの +8 ／ 叩き起こし・トモの灯（持ち主 ／ 消えた理由）・ドルガ（休み ／ 積まれた力 ／ 全体）
    dotnet run --project BattleSim -c Release 0 sh392 plain              # 第392期 §3-4: 手番の軸の行 × トモ ／ ドルガ ／ ガン ／ バン ／ クグを同じ席の素体に替えた差（本編 第2〜5波 ／ 近衛 ／ 大隊 ／ ボス・seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh392 search             # 第392期 §3-5: 芯の組（トモ ＋ ガン ＋ ドルガ ／ トモ ＋ ドルガ ／ ガン ＋ ドルガ）＋ 残りの枠の席の探索 → 上位 5 台 × 8 物差し・札の働き・他の軸の試遊の台（数分）
    dotnet run --project BattleSim -c Release 0 sh392 log <行の頭> <物差し 0..3> <seed>   # 第392期: 1戦のログ（物差し ＝ 第5波 ／ 近衛 ／ 大隊 ／ ボス）
    dotnet run --project BattleSim -c Release 0 sh392 check              # 第392期 自己検査（段0 の規定のハギ ／ 旧 ／ 固定の口 ／ `VersionsH391`・規定 ＝ P1h の動き・第388〜391期の版が変わらない・`docs/` と手番の軸の駒の行・`checkup`・素体 ／ 探索の台は器具の中だけ・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh393 boards             # 第393期 §3-1 の 1〜3: 台 5（灯×薙ぎ ／ 縛め収入型・溜め改のバンの席にトモ ／ 芯 3 枚 ／ 試遊・手番 探索1位）× 列（規定 ／ T1 ／ T2 ／ T3 ／ 素体）× 8 物差し——灯 ／ ドルガ ／ 流れ（ループ）／ ガン ／ 止め ／ 倒れた T
    dotnet run --project BattleSim -c Release 0 sh393 cmp                # 第393期 §3-3 の 8: トモ ／ ガンのいる `compare` の行 × 列（規定 ／ T1 ／ T2 ／ T3・第1〜5波・seed 0..199）
    dotnet run --project BattleSim -c Release 0 sh393 search <版>        # 第393期 §3-1 の 4: 芯 3 枚（トモの版 ＋ ガン ＋ ドルガ）＋ 2枠の席の探索 → 上位 3 台 × 8 物差し・1位の台の札の働きとトモ ／ ドルガ ／ ガンを素体にした差（数分）
    dotnet run --project BattleSim -c Release 0 sh393 log <台の頭> <列> <物差し 0..7> <seed>   # 第393期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 sh393 check              # 第393期 自己検査（版の札と文面・T1 ／ T2 ／ T3 の動き・規定の `compare` 全行・試遊の台 ／ `VersionsH392`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh394 zero               # 第394期 §2 段0: 3 台（試遊・手番 芯3枚 ／ 探索1位 ／ 灯×薙ぎ）× トモ（規定 ／ 第393期の T3 ／ 旧 H393）× ボス ／ 近衛 ／ 大隊 ／ 第5波 ／ 強い条件（seed 0..99）
    dotnet run --project BattleSim -c Release 0 sh394 boards             # 第394期 §4-3: ドルガのいる台（試遊の 2 台 ／ 灯×薙ぎ ／ 縛め収入型・溜め改（バンの席にトモ ／ 元）／ そのほかの `compare` の行）× 列（規定 ／ D0 ／ D1 ／ D2 ／ 素体）× 8 物差し——素体との差 ／ 壁 ／ 倒れた T ／ ドルガ ／ ガン・トモ ／ 止め ／ 壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh394 cmp                # 第394期 §4-3 の 8: ドルガのいる `compare` の行 × 列（規定 ／ D0 ／ D1 ／ D2・第1〜5波・seed 0..199）
    dotnet run --project BattleSim -c Release 0 sh394 log <台の頭> <列> <物差し 0..7> <seed>   # 第394期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 sh394 check              # 第394期 自己検査（段0 の規定のトモ ／ 旧 ／ 固定の口・D0 の休み番のずれと号令 ／ 叩き起こし ／ 灯の起こし・D1 の壁の規則・規定の `compare` 全行・試遊の台・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh395 boards             # 第395期 §3-3: 第394期と同じ 28 台 × 列（規定 ／ D2 ／ E1 ／ E2 ／ E12 ／ 素体）× 8 物差し——素体との差 ／ 壁と下がった回数 ／ 振らずに倒れた戦 ／ 倒れた T ／ 止め ／ 壊れの兆し（20 秒）
    dotnet run --project BattleSim -c Release 0 sh395 cmp                # 第395期 §3-3 の 7: `compare` 全 66 行 × 列（規定 ／ D2 ／ E1 ／ E2 ／ E12・seed 0..199・ドルガだけ替える）＋ −10pt 以上落ちた行の (G2) の分け
    dotnet run --project BattleSim -c Release 0 sh395 log <台の頭> <列> <物差し 0..7> <seed>   # 第395期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 sh395 check              # 第395期 自己検査（版の札と文面・E1 の下がる ／ 戻る・E2 の 3 割・E12・D2 の壁の規則は今どおり・規定の `compare` 全行・試遊の台 ／ `VersionsH394`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh396 zero               # 第396期 §2 段0: `compare` の動き（第395期の HEAD の表と ／ 第395期の E1 の列と）＋ 3 台 × ドルガ（規定 ／ E1 ／ 旧）× 5 物差し
    dotnet run --project BattleSim -c Release 0 sh396 boards             # 第396期 §4-1 の 1: 手番の軸の 3 台 × 1枚をセッキに（席は全通り・列ごとに最良）× 列（元 ／ 旧セッキ ／ S1 ／ S2 ／ S2h ／ 素体）× 8 物差し——包む ／ 弾き返す ／ 倒れた T ／ ドルガ ／ 止め ／ 壊れの兆し（10 秒）
    dotnet run --project BattleSim -c Release 0 sh396 search <版>        # 第396期 §4-1 の 2: 芯（トモ ＋ ガン ＋ ドルガ ＋ セッキの版）＋ 1枠 × 並び全通り → 上位 3 台 × 8 物差し（10 秒）
    dotnet run --project BattleSim -c Release 0 sh396 mix                # 第396期 §4-1 の 3: 試遊の台すべて × アタッカー以外の席の最良にセッキ（版ごと・同じ席に素体）
    dotnet run --project BattleSim -c Release 0 sh396 cmp                # 第396期 §4-3 の 7: `compare` 全 66 行 × 列（旧セッキ ／ S1 ／ S2 ／ S2h・seed 0..199）＋ (G2)
    dotnet run --project BattleSim -c Release 0 sh396 log <台の頭> <列> <物差し 0..7> <seed> [席]   # 第396期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 sh396 check              # 第396期 自己検査（段0 の規定のドルガ ／ 旧 ／ 固定の口 ／ 試遊の台・包む ／ 溜める ／ 弾き返す ／ 手番・`IdleTurn` と号令・規定の `compare`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh397 zero               # 第397期 §2 段0: `compare` の動き（第396期の HEAD の表と ／ 第396期の S2h の列と・(G2)）＋ 試遊・手番 芯3枚 ／ 包み × 5 物差し
    dotnet run --project BattleSim -c Release 0 sh397 sboards            # 第397期 §4-1 の 1: 試遊・手番 芯3枚 ／ 包み ／ 縛め × セッキの席（全通り・包みはセッキの席）× 列（規定 ／ B ／ R ／ 素体）× 8 物差し——包む ／ 膨らむ ／ 弾き返す ／ R の手番（失った手番 ／ +8 ／ 与ダメの差）
    dotnet run --project BattleSim -c Release 0 sh397 smix               # 第397期 §4-1 の 2: 寄せ集め 21 台 × アタッカー以外の席の最良にセッキ（規定 ／ B ／ R・段2 seed 0..49）
    dotnet run --project BattleSim -c Release 0 sh397 dboards            # 第397期 §4-1 の 4: ドルガのいる台 10 × 列（規定 ／ G1 ／ G2 ／ G12 ／ 素体）× 8 物差し——勇者の止め ／ 勇者への与ダメの内訳 ／ 一振りの量 ／ 精鋭 ／ 本編
    dotnet run --project BattleSim -c Release 0 sh397 cmp                # 第397期 §4-3 の 10: `compare` 全 66 行 × セッキの版 ／ ドルガの版（seed 0..199）＋ (G2)
    dotnet run --project BattleSim -c Release 0 sh397 log <s|d> <台の頭> <列> <物差し 0..7> <seed>   # 第397期: 1戦のログ（s ＝ セッキの台 ／ d ＝ ドルガの台）
    dotnet run --project BattleSim -c Release 0 sh397 check              # 第397期 自己検査（段0 の規定のセッキ ／ 旧 ／ 固定の口 ／ 試遊の台・B ／ R ／ G1 ／ G2 ／ G12 の規則・ボスで分岐していない・規定の `compare`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh398 zero               # 第398期 §2 段0: `compare` の動き（第397期の HEAD の表と ／ 第397期の B ＋ G12 の列と・(G2)）＋ 試遊の 4 台 × 5 物差し（規定 ／ 第397期）
    dotnet run --project BattleSim -c Release 0 sh398 boards             # 第398期 §3 ／ §5-1 の 1・2: 燃焼のいない手番の軸の 4 台 ＋ 燃焼のいる 2 台 × 列（規定 ／ K1 ／ K2 ／ K12 ／ 素体）× 8 物差し——勇者の規則・ボス戦の T1〜T8（一撃 ／ 吸った ／ HP ／ 帳簿 ／ 立っている数 ／ ドルガの振り）・セッキが倒れたT ／ 崩れ ／ T6 に立つ数・勇者の止め ／ 内訳・T6 のドルガの攻撃力
    dotnet run --project BattleSim -c Release 0 sh398 smix               # 第398期 §5-1 の 3: 寄せ集め 21 台 × アタッカー以外の席の最良にセッキ（規定 ／ K1 ／ K2 ／ K12・段2 seed 0..49）
    dotnet run --project BattleSim -c Release 0 sh398 cmp                # 第398期 §5-1 の 4: `compare` 全 66 行 × セッキの版（seed 0..199）＋ (G2)
    dotnet run --project BattleSim -c Release 0 sh398 log <台の頭> <列> <物差し 0..7> <seed> [席]   # 第398期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 sh398 check              # 第398期 自己検査（段0 の規定のセッキ ／ ドルガ ／ 旧 ／ 固定の口 ／ 試遊の台・K1 ／ K2 の規則・ボスで分岐していない・規定の `compare`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh399 zero               # 第399期 §2 段0: `compare` の動き（第398期の HEAD の表と ／ 第398期の K1 の列と・(G2)）＋ 試遊の 4 台 × 5 物差し（規定 ／ 第398期）
    dotnet run --project BattleSim -c Release 0 sh399 boards             # 第399期 §4-1 の 1・2: 燃焼のいない手番の軸の 4 台 ＋ 燃焼のいる 3 台 × 列（規定 ／ L1 ／ X1 ／ X2 ／ L1+X1 ／ L1+X2 ／ ドルガの素体）× 8 物差し——放つターン（振りの出どころ ／ 勇者への与ダメ ／ 3,000 に届いた戦）・トモの譲り・ドルガの休み明け・止め・誰が何Tに倒れたか
    dotnet run --project BattleSim -c Release 0 sh399 cmp                # 第399期 §4-1 の 3: `compare` 全 66 行 × 列（seed 0..199）＋ (G2)
    dotnet run --project BattleSim -c Release 0 sh399 log <台の頭> <列> <物差し 0..7> <seed>   # 第399期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 sh399 check              # 第399期 自己検査（段0 の規定のセッキ ／ 旧 ／ 固定の口 ／ 試遊の台・L1 ／ X1 ／ X2 の規則・ボスで分岐していない・規定の `compare`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh400 zero               # 第400期 §2 段0: `compare` の動き（第399期の HEAD の表と ／ 第399期の L1 の列と）＋ 試遊の 4 台 × 5 物差し（規定 ／ 第399期）
    dotnet run --project BattleSim -c Release 0 sh400 events             # 第400期 §4: 手番の軸の試遊の 5 台 × ボス ／ 近衛 ／ 本編 第5波 × seed 0..19 の1戦あたりの出来事（`Slime` ／ `Wall` ／ `Lamp` ／ ガンの `Whet` ／ `Reveille`）の回数 ＋ 単発の例（seed 0）
    dotnet run --project BattleSim -c Release 0 sh400 check              # 第400期 自己検査（段0 の規定のトモ ／ 旧 ／ 固定の口 ／ 試遊の台・足した出来事が出る ／ 帳簿と同じ回数 ／ 並び・灯が消える（1手の盤面）・盤面を変えない（`compare` ／ verbose）・`checkup`・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh401 p0                 # 第401期 §3-1: トモの灯はハギに付くか（W1 ／ 灯の回数）・規定のハギの与ダメの内訳（斬撃 ／ 薙ぎ ／ 追撃 ／ 手番の刈り取り ／ 追撃の刈り取り）・再行動の前の振り
    dotnet run --project BattleSim -c Release 0 sh401 boards             # 第401期 §3-2 の 2 ／ 3: 今の止め役の台 3 ／ キャリーの手組み 3 × 列（元 ／ 素体 ／ 規定 ／ H1 ／ H2 ／ H3 ／ H123 ／ H123L）× 8 物差し——与ダメの内訳 ／ 最初の一体 ／ 魂 ／ 勇者 ／ 誰が何Tに倒れたか ／ 壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh401 search [H123|H123L] # 第401期 §3-2 の 1: ハギ（版）＋ 4 枚の席の探索（段0 で候補 16 枚 → 組 × 120 並び → 上位 10 組 × 8 物差し）・上位 5 台とハギの与ダメの割合
    dotnet run --project BattleSim -c Release 0 sh401 swap               # 第401期 §3-2 の 4: 試遊の台 × アタッカー以外の席の最良にハギ（版・段1 seed 0..9 → 段2 seed 0..49）・同じ席に素体
    dotnet run --project BattleSim -c Release 0 sh401 cmp                # 第401期 §3-2 の 5: ハギのいる `compare` の行 × 版（第1〜5波・seed 0..199）
    dotnet run --project BattleSim -c Release 0 sh401 log <台の頭> <列> <物差し 0..7> <seed>   # 第401期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 sh401 check              # 第401期 自己検査（版の札と文面・H1 ／ H2 ／ H3 ／ H123 ／ H123L の規則・規定のハギと `compare` 全行・試遊の台 ／ `VersionsH400`・`checkup`・verbose・H2 ＝ 規定・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh402 zero               # 第402期 §2 段0: `compare` の動き（第401期の HEAD の表と ／ 第401期の H123 の列と）＋ 試遊の 4 台 × 規定 ／ 旧 × 5 物差し
    dotnet run --project BattleSim -c Release 0 sh402 p0                 # 第402期 前提の確かめ: ボスの勇者の HP ／ 魂 ／ 魂の出どころ（T1〜T8）・波ごとの最大 HP 1,000 以上の敵
    dotnet run --project BattleSim -c Release 0 sh402 boards             # 第402期 §4-1 の 1〜3: キャリーの手組み 3 ／ 止め役 ／ キャリーの 4 ／ 死の台 2 × 列（規定 ／ A ／ D ／ AD ／ B）× 8 物差し——魂の推移と出どころ ／ 魂 9 の T ／ 勇者 ／ D の刻み切り ／ B の味方の死 ／ 誰が何Tに倒れたか ／ 壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh402 cmp                # 第402期 §4-1 の 4: ハギのいる `compare` の行 × 版（seed 0..199）＋ (G2)
    dotnet run --project BattleSim -c Release 0 sh402 log <台の頭> <列> <物差し 0..7> <seed>   # 第402期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 sh402 check              # 第402期 自己検査（段0 の規定のハギ ／ 旧 ／ 固定の口 ／ H123 と同じ動き・A ／ D ／ AD ／ B の規則・ボスで分岐していない・規定の `compare`・試遊の台 ／ `VersionsH401`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh403 zero               # 第403期 §2 段0: `compare` の動き（第402期の HEAD の表と ／ 第402期の B の列と）＋ 試遊の 4 台 × 規定 ／ 旧 × 5 物差し
    dotnet run --project BattleSim -c Release 0 sh403 boards             # 第403期 §4-1 の 1〜2: キャリーの手組み 3 ／ 試遊の 4 台 × 列（規定 ／ T1 ／ T2 ／ T12 ／ T12A）× 8 物差し——ボスの1ターン ／ 勇者の HP ／ 8 割を割った T・二度斬り・印・魂・誰が何Tに倒れたか・壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh403 cmp                # 第403期 §4-1 の 3: ハギのいる `compare` の行 × 版（seed 0..199）＋ (G2)
    dotnet run --project BattleSim -c Release 0 sh403 log <台の頭> <列> <物差し 0..7> <seed>   # 第403期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 sh403 check              # 第403期 自己検査（段0 の規定のハギ ／ 旧 ／ 固定の口 ／ B と同じ動き・T1 ／ T2 ／ T12A の規則・ボスで分岐していない・規定の `compare`・試遊の台 ／ `VersionsH402`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh404 zero               # 第404期 §2 段0: `compare` の動き（第403期の HEAD の表と ／ 第403期の T1 の列と）＋ 試遊の 5 台 × 規定 ／ 旧 × 5 物差し
    dotnet run --project BattleSim -c Release 0 sh404 boards             # 第404期 §4-1: 試遊の 5 台 ／ キャリーの手組み 2 × 列（規定 ／ L45 ／ R50 ／ R45）× 8 物差し——1手番の撃破数 ／ 当たった後の刈り取り ／ ボス（倒しT ／ 刈った種類と線）／ 刈り取りの割合 ／ 誰が何Tに倒れたか ／ 壊れの兆し
    dotnet run --project BattleSim -c Release 0 sh404 cmp                # 第404期 §4-1 の 4: ハギのいる `compare` の行 × 版（seed 0..199）＋ (G2)
    dotnet run --project BattleSim -c Release 0 sh404 log <台の頭> <列> <物差し 0..7> <seed>   # 第404期: 1戦のログ
    dotnet run --project BattleSim -c Release 0 sh404 check              # 第404期 自己検査（段0 の規定のハギ ／ 旧 ／ 固定の口 ／ T1 と同じ動き・L45 ／ R50 ／ R45 の規則・ボスで分岐していない・規定の `compare`・試遊の台 ／ `VersionsH403`・`checkup`・verbose・PickOne ／ Roll）
    dotnet run --project BattleSim -c Release 0 sh405 zero               # 第405期 §2 段0: `compare` の動き（第404期の HEAD の表と ／ 第404期の R50 の列と・情報セル）＋ ハギの試遊の 6 台 × 規定 ／ 旧 × 5 物差し
    dotnet run --project BattleSim -c Release 0 sh405 events             # 第405期 §4: ハギの試遊の 6 台 × ボス ／ 近衛 ／ 大隊 ／ 本編 第5波 × seed 0..19 の1戦あたりの出来事（`Reap` 刈る（種類）／ 二度斬る ／ 再行動 ／ 追撃 ／ 印 ／ 線 ／ 魂 ／ 段 ／ 重み・巻き込み）の回数 ＋ 単発の例（台 × ボス ／ 近衛 × seed 0）
    dotnet run --project BattleSim -c Release 0 sh405 log <台の頭> <物差し 0..7> <seed>   # 第405期: 1戦のログと、ハギの出来事（`Reap` と Attack ／ Damage）の並び
    dotnet run --project BattleSim -c Release 0 sh405 check              # 第405期 自己検査（段0 の規定のハギ ／ 旧 `HagiH404` ／ 固定の口 ／ R50 と同じ動き・規定の `compare`・出来事が出る ／ 帳簿と合う ／ 並び・盤面を変えない（verbose）・ボスで分岐していない・試遊の台 ／ `VersionsH404`・`checkup`・PickOne ／ Roll）
    powershell -File tools/digest_cache.ps1 list|save|light|full|promote [-Units tou,kata]   # 第327期: 過去の器具の照合（台本の指紋）の保存と使い回し（design/MEASURE_LIGHT.md §2）。light は変えた駒が名前で出てくる器具だけ（器具 → 駒の対応はソースから自動）・期の最後（コミットの後）に promote
    dotnet run --project BattleSim -c Release 0 shiga316 dboards     # 第316期 段0 G-b: ドハ DP-s × 代表台（第315期の5台）× 8 波（守り型2台は【強】500/300 × 4 波も）× 版（規定 ／ DP-b ／ DQ-b ／ DP-s ／ ドルガ）（6 秒）。本体は `Modes/Shiga316.cs`
    dotnet run --project BattleSim -c Release 0 shiga316 dcompare    # 第316期 段0 G-a: `compare` 64 行 × DP-b ／ DP-s（基準は規定のドハ）・(G2)（14 秒）
    dotnet run --project BattleSim -c Release 0 shiga316 dgrid <boss|guard> [ps]   # 第316期 段0 G-c: 第297期の「ドハが要る台」の格子（第315期と同じ作り・基準は規定のドハ・1本 6〜9 分）
    dotnet run --project BattleSim -c Release 0 shiga316 p0          # 第316期 Phase 0: 規定のシガ × 代表台 5 × 10 波・手番を失った原因（怖気 ／ 感電の痺れ ／ ほか）・直前の手番の形・各版で消える見込み・ボスでのシガ
    dotnet run --project BattleSim -c Release 0 shiga316 boards [版…]  # 第316期 §5-2: 代表台 5 × 10 波 × 版（規定 ／ SF-A ／ SF-B ／ SF-C ／ SF-D ＋ 組み合わせ ad など）・シガの手番の内訳・対照（シガ → ドルガ）。**予測のファイル `.tmp/p316/predict.md` が無ければ走らない**（R397）
    dotnet run --project BattleSim -c Release 0 shiga316 compare [版…] # 第316期 §5-3: `compare` 64 行 × 版・(G2)（同上）
    dotnet run --project BattleSim -c Release 0 shiga316 grid <boss|guard> <版> [<Id>|no<Id>]   # 第316期 §5-4: シガの格子（固定枠 シガ ＋ カタ ＋ ソム・探索枠2・席 120・規定 ／ 版・3つ目はその駒を含む ／ 含まない組だけ）（ボス 7〜9 分・近衛 15〜21 分・同上）
    dotnet run --project BattleSim -c Release 0 shiga316 memo <台の一部> <boss|guard|bat|nine|nine2|1..5> <seed> <版> [log]   # 第316期 シガの台本の並び（怖気 ／ 怖くない ／ 痺れ）
    dotnet run --project BattleSim -c Release 0 shiga316 find [noprev]   # 第316期 台本の例を探す（noprev ＝ 怖気で失った手番の直前が手番の鞭でなかった戦——号令で叩き起こされた鞭）
    dotnet run --project BattleSim -c Release 0 shiga316 check       # 第316期 自己検査（DP-s の飛ばし ／ 相手なし ／ 上乗せ ／ ギフト・SF-A 〜 SF-D の挙動・失った手番の計数・verbose・PickOne ／ Roll なし・版の定義）
    dotnet run --project BattleSim -c Release 0 som314 p0          # 第314期 Phase 0: 規定のソム（E2 ＋ 群れ ＋ 緊急 K-a）で計数器 `StandCensus` を立て、SB-a なら獣ごとに立つ ／ 隣が帯電で弾ける ／ 枠なしで弾けるか・空いた召喚枠・いまの弾けの回数（代表台 7 × 10 波・3 秒）。本体は `Modes/Som314.cs`
    dotnet run --project BattleSim -c Release 0 som314 boards [版,…]  # 第314期 §4-2: 代表台 7 × 10 波 × 版（規定 ／ SB-a ／ SB-b）・獣（立った ／ 同時に立つ最大と平均 ／ 立っていたT ／ 一撃 ／ 弾けさせた駒 ／ 暴発）・シガ ・光・ボスの火力・格子の門（10 秒）。**予測のファイル `.tmp/p314/predict.md` が無ければ走らない**（R397）
    dotnet run --project BattleSim -c Release 0 som314 compare     # 第314期 §4-3: `compare` 64 行 × 版・(G2)（15 秒・同上）
    dotnet run --project BattleSim -c Release 0 som314 swap        # 第314期 §4-4: ソム ↔ ツギ（第309期の入れ替えを規定の駒で組み直した 8 台 × 8 波）× 版（同上）
    dotnet run --project BattleSim -c Release 0 som314 grid <規定|base|SB-a|SB-b> <boss|guard|bat>   # 第314期 §4-4: ソムの格子（第311期と同じ作り・駒は規定・`base` ＝ 規定）（ボス 数分・精鋭 10〜20 分・同上）
    dotnet run --project BattleSim -c Release 0 som314 find        # 第314期 立った獣 ／ 暴発のある seed（台本の例）
    dotnet run --project BattleSim -c Release 0 som314 hole        # 第314期 雷の代わりの一撃が、雷を纏って立つ獣に落ちていた回数（第309〜310期の規定 `SomH310` の台・R402）
    dotnet run --project BattleSim -c Release 0 som314 memo <版> <台の一部> <boss|guard|bat|nine|nine2|1..5> <seed> <最初のT> <最後のT>   # 第314期 台本の抜粋（`PHASE291_CODEX_MEMO.md` §14-10）
    dotnet run --project BattleSim -c Release 0 som314 check       # 第314期 自己検査（版の定義・SB-a の立つ ／ 弾ける ／ 枠なし ／ 2体目・群れの1つの連鎖・SB-b の暴発・緊急は弾ける・雷は落ちない・計数器・verbose・PickOne ／ Roll なし）
    dotnet run --project BattleSim -c Release 0 tome281 run       # 第281期 トメの転生: 台5つ（止めの2行・64 行目 標経済・標台S＝止めの中央 ノミ → ザン・読み手台＝毒→被弾強化の後3 セロ → トメ）× 版 T0 ／ T1 ／ T2 ／ T1-s ／ T1-c × 本編第2〜5波・ボス × seed 0..199。本体は `Modes/Tome281.cs`
    dotnet run --project BattleSim -c Release 0 tome281 bandb     # 第281期 帯B（seed 200..599）の追試: 台 × 版 × 本編第2〜5波の勝率
    dotnet run --project BattleSim -c Release 0 tome281 boss      # 第281期 ボスの到達度（ターン別の爪痕・回復・与ダメ・生存）と律速の分解（倍率 × 寿命の格子）
    dotnet run --project BattleSim -c Release 0 tome281 mult      # 第281期 倍率の掃引（`FinisherRule.Multiplier` 1..4 ／ T1）。張り付きは T0 でも張り付く台と分けて書く
    dotnet run --project BattleSim -c Release 0 tome281 seat [a|b|c]   # 第281期 新行の席（120 通り × T1 × 帯A → 上位8を帯B）。b ＝ `仇討ち (ヒサ×ザン)` のドルガ → トメ（採った顔ぶれ）
    dotnet run --project BattleSim -c Release 0 tome281 check     # 第281期 自己検査（T0 の写し・診断の口・層の分布・消費・乱射の宛先・爪痕と最大HP・決定性・verbose・12 項目）
    dotnet run --project BattleSim -c Release 0 tome281 log <台 0..4> <版 T0|T1|T2|T1-s|T1-c> <波 2..5|ボス> [seed]   # 第281期 1戦のログ
    dotnet run --project BattleSim -c Release 0 tome282 run       # 第282期 段1: トメ在席の `compare` 3 行 ＋ 標台S ＋ 新台（標経済の前3 ガルド → ドハ）× 版 T0 ／ T1（規定）／ T1n（消費廃止）× 本編第2〜5波・ボス × seed 0..199。本体は `Modes/Tome282.cs`
    dotnet run --project BattleSim -c Release 0 tome282 bandb     # 第282期 段1: 帯B（seed 200..599）の追試
    dotnet run --project BattleSim -c Release 0 tome282 wall      # 第282期 段2 の Phase 0: 標経済の前3 → 壁の候補 8 枚 × ボス・本編（ザンの仇指しが立つか・採る条件は固定）
    dotnet run --project BattleSim -c Release 0 tome282 boss      # 第282期 段2: ボスの到達度 2×2（{旧台 ガルド, 新台 ドハ} × {T1, T1n}）＋ 標台S ＋ 寿命だけを伸ばした仮想の版
    dotnet run --project BattleSim -c Release 0 tome282 feed      # 第282期 段3: 乱射の餌化（ムド・ドハ・ウツ同席・ソラの供給が途中で断たれる台・帯B）
    dotnet run --project BattleSim -c Release 0 tome282 check     # 第282期 自己検査（規定 ＝ T1n（第283期に直した・第282期は T1）・T1n ＝ T1-c の台本一致・層化のゲート・`CompareT0`・9 項目）
    dotnet run --project BattleSim -c Release 0 tome282 log <台 0..4> <版 T0|T1|T1n> <波 2..5|ボス> [seed]   # 第282期 1戦のログ
    dotnet run --project BattleSim -c Release 0 boss283 p0        # 第283期 Phase 0: 回復・破片・味方の標の書き手（Traits.cs を走査）と保持者・ヒーラーの機械的定義・第282期の新台の後1 → 候補でボスに働くか（ドルガ対照つき）・格子の所要（17 秒）。本体は `Modes/Boss283.cs`
    dotnet run --project BattleSim -c Release 0 boss283 grid      # 第283期 段1: 固定枠（トメ T1n ＋ ザン）＋ 探索枠3（寿命側 11 ＋ ヒーラー 7・ヒーラー ≦ 1）× 席 120 ＝ 66,000 台 × ボス・足切り（seed 0..19）→ seed 0..199 → 届いた台の帯B とドルガ対照（約 11 分）
    dotnet run --project BattleSim -c Release 0 boss283 ctl       # 第283期 代表の台 × トメの版（T1n ／ T1 ／ T1-s ／ T0 ／ ドルガ）・中身（崩れ・トメの死亡・回復）・余裕（隊の全員の最大HP × 0.5〜2.0）（5 秒）
    dotnet run --project BattleSim -c Release 0 boss283 check     # 第283期 自己検査（書き手の分類の漏れ 0・ヒーラー 2 枚の組 0・ツギとリリ・席 120・規定 T1n・軽い口と詳しい口の一致・第282期の爪痕 1,400 の再現・決定性・9 項目）
    dotnet run --project BattleSim -c Release 0 boss283 log <Id×5 をカンマで（前1,前3,中央,後1,後3）> [seed]   # 第283期 ボス戦1戦のログ（例 `golm,hisa,zan,tome,ban`）
    dotnet run --project BattleSim -c Release 0 elite > docs/elite.md   # 第284期 精鋭波（HP 1000% ／ 攻 300%）: `compare` 全行 × {近衛（新兵×5）, 大隊（農兵×9）}（第285期に 精鋭・五 ／ 精鋭・九 から改名） × seed 0..199（勝率・決着T・打ち切り・全員生存）＋ 本編第5波との r・解法の軸・五と九の割れ ＋ 参考の刻み 1000/200・1000/250（約 10 秒）。本体は `Modes/Elite.cs`・**`docs/` の標準の生成物**
    dotnet run --project BattleSim -c Release 0 elite p0          # 第284期 Phase 0: 桁と写しのキャッシュ・打ち切りの値・決定性（seed 0..19）・乱射の累積（見境改 × 近衛/大隊 × seed 0）
    dotnet run --project BattleSim -c Release 0 elite poison [seed]   # 第284期 §5-3: 毒 (グザ×ミオ×ラウ) × 大隊 の1本（ターンごとの層・毒の刻み・崩れ）と 115/115・近衛 の対照
    dotnet run --project BattleSim -c Release 0 elite check       # 第284期 自己検査（構成 ＝ TestStages・100/100 と 115/115 で `nine` の口と全戦一致・§7 の照合 17 行 × 2 列・既定の写しが不変・TestStages は3本のまま）
    dotnet run --project BattleSim -c Release 0 misa285 p0        # 第285期 Phase 0: 羽の器具（標を追う発 ＝ 標持ちに当たった発・列越え・再行動・乱射の引き・ボスでの等価 F ≈ 層）（1 秒）。本体は `Modes/Misa285.cs`
    dotnet run --project BattleSim -c Release 0 misa285 compare   # 第285期: `compare` 64 行 × 5 波 × 版 T1n ／ M-a ／ M-b（ミサのいない 305 セルのずれ・主判定・歯止め・情報セル）（12 秒）
    dotnet run --project BattleSim -c Release 0 misa285 run       # 第285期: ミサ在席の3行 × 本編第1〜5波・ボス × 3版の中身（羽・追った発・流れた発・乱射・化けた回数・乱射の味方への害・爪痕）
    dotnet run --project BattleSim -c Release 0 misa285 boss      # 第285期: `boss283 ctl` の代表 8 台 × 3版 × 帯A ／ 帯B ＋ 中身
    dotnet run --project BattleSim -c Release 0 misa285 elite     # 第285期: 精鋭（近衛 ／ 大隊）× ミサ在席の3行 × 3版
    dotnet run --project BattleSim -c Release 0 misa285 check     # 第285期 自己検査（改名・羽の保持者 0・T1n の compare ＝ balance.md・羽の下限と増え方・追った発 ＝ 標持ちに当たった発・PickOne の数）
    dotnet run --project BattleSim -c Release 0 misa285 log <行の頭|boss:n> <T1n|Ma|Mb> <1..5|ボス|近衛|大隊> [seed]   # 第285期 1戦のログ
    dotnet run --project BattleSim -c Release 0 relic log <台> <札> <規則> [seed]   # 第270期 1戦のログ（札は日本語名・規則は 攻 ／ 前）
    dotnet run --project BattleSim -c Release 0 checkwave check      # 自己検査（写しの台本一致・癒し手 ＝ 従軍司祭＋札1枚・保持者 0・回復は状態を消さない・刻みの後・軛に切られない・ボスの攻撃力・verbose・乱数・動じない札・重装兵の体の癒し手・全体のボス・400/300 の癒し手・天井 +11・割合の回復・7台目の毒台・規定の組・26 項目）
    dotnet run --project BattleSim -c Release 0 checkwave log <台> <波> [seed]   # 1戦のログ（台は 燃焼 T3-244 ／ 燃焼 T3-255 ／ 移動 ／ 雷 ／ 毒 ／ 混ぜ-255・波は B3-桁 ／ W3-割合 ／ W2-対照 ／ W2-50後 ／ W2-50奥 ／ B2-全4 ／ B2-半4、第261期の版は `261:`・第260期の版は `260:` を前に付ける）
    dotnet run --project BattleSim -c Release 0 shockdigest s232 # 第232期の台（前段の規定・固定なし）
    dotnet run --project BattleSim -c Release 0 shockdigest a231 # 第231期の台（V0＝前段の規定の台本が実装の前後で一致すること）
    dotnet run --project BattleSim -c Release 0 shockdigest w230 # 第230期の台（W0＝前段の規定の台本が実装の前後で一致すること・今の既定の規則で回す唯一のモード）
    dotnet run --project BattleSim -c Release 0 shockdigest r225 # 第225期の台（J0＝規定のシオ・規定のセロの台本が実装の前後で一致すること）
    dotnet run --project BattleSim -c Release 0 shockdigest f224 # 第224期の台（F0＝第223期 E2・H0＝規定のシオの台本が実装の前後で一致すること・第223期の出来事も指紋に入れる）
    dotnet run --project BattleSim -c Release 0 shockdigest d222 # 第222期の台（V0＝今のシオ・ヨミの台本が実装の前後で一致すること）
    dotnet run --project BattleSim -c Release 0 debuff [モード]   # デバッファー3枚の転生（第189期・ネル／クビ／ハネ）。本体は `Modes/Debuff.cs` / `Debuff.Run.cs`
    dotnet run --project BattleSim -c Release 0 debuff phase0    # Q0-1（3枚の在席行・隣の駒・同席の相手。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 debuff run       # 8版（旧／1枚ずつ新／新／マイナスだけ外した3版）× 在席行・(G2)・勝ち方・全体の指標（20 秒）
    dotnet run --project BattleSim -c Release 0 debuff ledger    # 帳簿（呪い・萎縮・突き返し・入れ替えと読み手）
    dotnet run --project BattleSim -c Release 0 debuff bench     # 診断台3つ（台N・台K・台H）× 素体／旧／新／マイナスなし
    dotnet run --project BattleSim -c Release 0 debuff rows      # 表F（事後）: クビを毒の行へ・ハネを移動の行へ入れる
    dotnet run --project BattleSim -c Release 0 debuff check [採用前のbalance.md]  # 自己検査（(a) 53 行 0 件・(b) 旧に戻すと 305 セル 0 件・(c) 乱数なし・(d) 台本・(e) 旧の札の保持者 0）
    dotnet run --project BattleSim -c Release 0 beni [モード]     # 毒喰らいのベニの転生（第190期・反転の結界）。本体は `Modes/Beni.cs` / `Beni.Run.cs`
    dotnet run --project BattleSim -c Release 0 beni phase0      # Q0-1〜Q0-7（在席と隣・`Heal` の口と宛先・`OnDamaged` の門・行動順・名前。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 beni phase191    # 第191期 Q0-1〜Q0-3（周期と燃焼の持続の机上の表・燃焼を読む札・ベニの隣のホタ／ヒヨ）
    dotnet run --project BattleSim -c Release 0 beni phase192    # 第192期 Q0-2 / Q0-3（ベニ自身に入った毒・火・回復を台本から書き手別に・被ダメ総量）
    dotnet run --project BattleSim -c Release 0 beni ledger192   # 第192期 ベニ自身の帳簿（倒れた戦の割合・倒れたT・自身の反転と裏・溢れた回復）。**`IncludesSelf` はビルドで切り替える**
    dotnet run --project BattleSim -c Release 0 beni phase193    # 第193期 Q0-3 / Q0-4（`OverflowToHolder = false` のビルドで溢れと受け取れた上限を数える）
    dotnet run --project BattleSim -c Release 0 beni ledger193   # 第193期 啜りの帳簿（書き手あり／なし・隣の枚数・流れ込んだ量・倒れた戦）。**`OverflowToHolder` はビルドで切り替える**
    dotnet run --project BattleSim -c Release 0 beni run         # 表A 在席行 × 5版（旧／新／マイナスなし／手番なし／素体）＋ 表B 差し替え表（毒・燃焼の 25 行・主表）
    dotnet run --project BattleSim -c Release 0 beni ledger      # 帳簿（反転の回復・延べ人数・最大同時・澱み分け・裏の出どころ・離れた後の刻み・旧との回復総量）
    dotnet run --project BattleSim -c Release 0 beni bench       # 診断台3つ（台P 毒・台F 燃焼・台H 回復役）× 5版 ＋ 駒ごとの生存T
    dotnet run --project BattleSim -c Release 0 beni check [採用前のbalance.md]  # 自己検査（(a) 59 行 0 件・(b) **第190期に戻すと** 305 セル 0 件・(c) 乱数なし・(d) 再反転 0・(e)〜(h)・(i)(j) 啜り）
    dotnet run --project BattleSim -c Release 0 mio [モード]      # 澱みのミオの転生（第194期・濃縮の印＝刻みの追加回数）。本体は `Modes/Mio.cs` / `Mio.Run.cs`
    dotnet run --project BattleSim -c Release 0 mio phase0       # Q0-1〜Q0-11（在席と隣・`Thicken`・層の型・毒と燃焼の読み手・起爆・刻みごとに走るもの。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 mio run          # 表A 在席行 × 4版（旧／新／マイナスなし／素体）＋ 表B 差し替え表（主表）
    dotnet run --project BattleSim -c Release 0 mio ledger       # 帳簿（毒と燃焼を分けた刻み・2回目以降・印の最大・1回の刻みの発火回数の最大・味方の側・波ごと）
    dotnet run --project BattleSim -c Release 0 mio check [採用前のbalance.md]  # 自己検査（(a) 56 行 0 件・(b) 旧に戻すと 305 セル 0 件・(c) 乱数なし・(d)(e)(g) 刻みが 1+n 回・(f)）
    dotnet run --project BattleSim -c Release 0 galdlast [モード] # ガルドの剣の段（第198期）。本体は `Modes/GaldLast*.cs`
    dotnet run --project BattleSim -c Release 0 galdlast phase0  # Q0-1（ガルドが最後の1体になる戦・第197期の盤面・計数だけ）
    dotnet run --project BattleSim -c Release 0 galdlast phase199 # 第199期 Q0-2 / Q0-3（抜く瞬間の受け流した刃の累計・在庫の分布。第198期の盤面で読む）
    dotnet run --project BattleSim -c Release 0 galdlast run     # 版（無／198／199／傷は旧／在庫なし／相打ち負け／盾剣）× ガルドの在席 35 行・入った戦・上乗せ・ダメージの内訳
    dotnet run --project BattleSim -c Release 0 galdlast ledger  # 帳簿（波ごと・行ごと・傷の累計と加えた攻撃力）
    dotnet run --project BattleSim -c Release 0 galdlast check [採用前のbalance.md]  # 自己検査（第199期: (a) 198 の版 305 セル・ガルドなし 130 セル 0 件・(b) 入るTが版に依らない・(c) 抜いた後の構え直し 0・受け流した一撃に返さない・(d) 生存 0 の勝ちは相打ち勝ちだけ・(e) 会戦・(f) 乱数なし）
    dotnet run --project BattleSim -c Release 0 form2 [モード]    # 味方の陣形パターン2（ひし形・前衛1枚・第200期）。本体は `Modes/Formation2*.cs`
    dotnet run --project BattleSim -c Release 0 form2 phase0    # Q0-1〜Q0-7（`FormationRules` の呼び出しの数・列・召喚・席を読む札・表B の行・敵の攻撃型。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 form2 run       # 表A（毒パ 7 行 × 元／X・スィド／P2）・表B（タンク 6 行 × X／P2 × ガルド・ゴルム・ササ・スィド）・帳簿（7 秒）
    dotnet run --project BattleSim -c Release 0 form2 log "<行名>" <波> <seed> [x]  # 表B の P2・ガルド（x で X 字）の1戦のログ
    dotnet run --project BattleSim -c Release 0 form2 check [採用前のbalance.md]  # 自己検査（表の全セル・X 字の表の一致・`compare` 0 件・乱数なし・召喚の重なり）
    dotnet run --project BattleSim -c Release 0 form2 phase201  # 第201期 Q0-1〜Q0-4（編成画面の入口・席の総当たりの道具・戦闘数・鏡像。**戦闘0回**）。本体は `Modes/Formation2.P201.cs`
    dotnet run --project BattleSim -c Release 0 form2 run201    # 第201期 表A・表B・表C・帳簿・最良の並び（**選ぶ** 120 通り × 第2〜5波 × seed 0..49 ／ **測る** seed 100..299・52 秒）
    dotnet run --project BattleSim -c Release 0 form2 check201 [採用前のbalance.md]  # 第201期 自己検査（選び方の決定性・席名・第200期の検査を丸ごと）
    dotnet run --project BattleSim -c Release 0 form2 phase202  # 第202期 Q0-1〜Q0-4（貫きの入口・敵の貫き持ちのレーン・スィドの在席・席札の出どころ。**戦闘0回**）。本体は `Modes/Formation2.P202.cs`
    dotnet run --project BattleSim -c Release 0 form2 run202    # 第202期 表A・表B のパターン2の列を新しい貫きで選び直す・上下の入れ替え・帳簿（109 秒）
    dotnet run --project BattleSim -c Release 0 form2 check202 [第201期のbalance.md]  # 第202期 自己検査（スィドなし 0 件・S に戻すと一致・乱数なし・**台本で貫きの経路を突き合わせ**・席名）
    dotnet run --project BattleSim -c Release 0 lili [モード]     # 施しのリリ（第204期・ノノの転生）。本体は `Modes/Lili*.cs`
    dotnet run --project BattleSim -c Release 0 lili phase0    # Q0-1 在席行と状態の書き手・読み手／Q0-3 状態キーの分類（抜けがあれば名指しで落ちる。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 lili run       # 在席行 × 5版（旧／新／移さない／吸うだけ／新・30）・情報セル・膠着
    dotnet run --project BattleSim -c Release 0 lili ledger    # 帳簿（吸い取り・儀式・還る・倒れ方・負け戦の回復/T・破片の最大値・移した状態 × 受け取り手）
    dotnet run --project BattleSim -c Release 0 lili check [第203期のbalance.md]  # 自己検査（(a) 53 行 0 件・旧で一致／(c) 台本で 儀式で移らない・聖痕が味方に付かない・渇きで破片にならない・儀式の後に聖痕が消える）
    dotnet run --project BattleSim -c Release 0 lili phase205  # 第205期 Q0-2・Q0-3・Q0-5（味方が失った HP の出どころ・1手番の痛み・吸った敵の AtkBonus）。本体は `Modes/Lili.P205*.cs`
    dotnet run --project BattleSim -c Release 0 lili run2      # 第205期 在席行 ＋ 診断行 × 梯子 V0〜V4（第2〜5波）
    dotnet run --project BattleSim -c Release 0 lili ledger2   # 第205期 第四波・第五波を別々に（痛み・吸った量・与ダメ:回復・段・破片・カド・強弱の移し）
    dotnet run --project BattleSim -c Release 0 lili check2 [第204期のbalance.md]  # 第205期 自己検査（53 行 0 件・V0 で一致／台本で 痛み ＝ Damage から組み直した値・段は下がらない・儀式で移らない ほか）
    dotnet run --project BattleSim -c Release 0 lili phase206  # 第206期 Q0-1〜Q0-4（儀式の頭の敵の数・儀式で決着・施した累計が 40/120/240/400 を越えたターン・敵1体の編成）。本体は `Modes/Lili.P206*.cs`
    dotnet run --project BattleSim -c Release 0 lili run3      # 第206期 在席行 × W0〜W2（第2〜5波）
    dotnet run --project BattleSim -c Release 0 lili ledger3   # 第206期 第四波・第五波を別々に（儀式で決着・敵の数・1体最大・段・与ダメ:回復）
    dotnet run --project BattleSim -c Release 0 lili check3 [第205期のbalance.md]  # 第206期 自己検査（段の閾値・総量 ＝ 吸う量 × 5・残り HP を超えない・儀式で移らない）
    dotnet run --project BattleSim -c Release 0 tsugi [モード]    # 継ぎ当てのツギ（第207期・ナラの転生）。本体は `Modes/Tsugi*.cs`
    dotnet run --project BattleSim -c Release 0 tsugi phase0   # Q0-1 在席行・火の書き手・破片／Q0-6 被弾で動く駒（リフレクション・戦闘0回）
    dotnet run --project BattleSim -c Release 0 tsugi run      # 在席行 × 版 T0〜T3（勝率・全員生存勝ち・倒れた数・決着T・膠着）
    dotnet run --project BattleSim -c Release 0 tsugi swap     # リリの席にツギ（8 行 × 波）＋ 火の診断（燃焼の行）＋ ベニの診断
    dotnet run --project BattleSim -c Release 0 tsugi ledger   # 帳簿（貼った・厚さ・在庫・受け止めた・拾い・倍・ツギ倒れ・ガルドに貼った割合）
    dotnet run --project BattleSim -c Release 0 tsugi phase208 # 第208期 Q0-1 敵の範囲攻撃／Q0-4 ドハと破片の書き手（戦闘0回）
    dotnet run --project BattleSim -c Release 0 tsugi run2     # 第208期 在席 3 行 × U0〜U3（反射・燃えやすさの差し替え・分かちの後置）
    dotnet run --project BattleSim -c Release 0 tsugi swap2    # 第208期 リリの席にツギ（L / U0〜U3）＋ 火（U1/U2）＋ ベニ（U1/U2）
    dotnet run --project BattleSim -c Release 0 tsugi ledger2  # 第208期 反射の帳簿（回・量・倒した・1回の攻撃で返った本数と主が倒れた割合）・分かちの後置
    dotnet run --project BattleSim -c Release 0 tsugi check2 [第207期のbalance.md]  # 第208期 自己検査（U0 一致・印の無い駒は返さない・返す先は敵・量は失った破片まで・軛 25・倍は印のときだけ・分かちの後置）
    dotnet run --project BattleSim -c Release 0 tsugi check [第206期のbalance.md]  # 自己検査（T0 一致・verbose 非依存・渇き／支援拒否でも貼る・印は破片 0 で消える・倍は印のときだけ・在庫・倒れた後は拾わない）
    dotnet run --project BattleSim -c Release 0 ep3 [モード]      # 敵のパターン3（前衛1枚・第203期）。本体は `Modes/EnemyP3*.cs`
    dotnet run --project BattleSim -c Release 0 ep3 phase0     # Q0-1〜Q0-6（敵の陣形の入口・敵の札が席を読むか・召喚・味方の攻撃型の群・敵の席を動かす札・再生。**戦闘0回**）
    dotnet run --project BattleSim -c Release 0 ep3 run        # 主表（61 行 × 第三波・第五波 × 元／写し）・攻撃の型で分けた読み・帳簿（5 秒）
    dotnet run --project BattleSim -c Release 0 ep3 check [balance.md]  # 自己検査（§2 の表・`compare` 0 件・乱数なし・背かれの餌が湧いて編成の席に立たない）
    dotnet run --project BattleSim -c Release 0 rebirth2 [モード] # B群の転生 3〜5枚目（第180期・ムド／ヴィオ／ガン）。本体は `Modes/Rebirth2.cs`
    dotnet run --project BattleSim -c Release 0 rebirth2 phase0  # Q0-1〜Q0-10 を実装から引き直す（在席・被弾内訳・窓口・隣接）
    dotnet run --project BattleSim -c Release 0 rebirth2 run     # 1枚ずつの対照と3枚同時（**線は置かない**）＋ **表B' 読み手を隣に置いた台**
    dotnet run --project BattleSim -c Release 0 rebirth2 ledger  # 3枚の帳簿（暴発・泥散り・吐き戻し・叩き起こし）
    dotnet run --project BattleSim -c Release 0 rebirth2 check   # 自己検査（(a)〜(h)。**42 行 0 件差分**とカドが起こされないこと）
    dotnet run --project BattleSim -c Release 0 susu [モード]    # A群の転生1枚目（第179期・拾い屋のスス）。本体は `Modes/Susu.cs`
    dotnet run --project BattleSim -c Release 0 susu phase0      # Q0-1〜Q0-5 を実装から引き直す（＋味方由来ダメージの供給量の実測）
    dotnet run --project BattleSim -c Release 0 susu run         # §2-2 ススを入れた行の変化表（**線は置かない**）
    dotnet run --project BattleSim -c Release 0 susu foes        # §2-3 敵の体数への反応（3体／4体／5体）
    dotnet run --project BattleSim -c Release 0 susu check        # 自己検査（(a')〜(g')。**灰の収支が閉じるか**）
    dotnet run --project BattleSim -c Release 0 rebirth phase0   # Q0-1〜Q0-5 を実装から引き直す（戦闘0回）
    dotnet run --project BattleSim -c Release 0 rebirth hota     # §1-1 の数え物（V0 ＝ `EmberRule.Charred` 対 V1 ＝ 既定）
    dotnet run --project BattleSim -c Release 0 rebirth utsu     # ウツの帳簿（手数・出力・寿命 ＋ **台本に `Attack` が何件並ぶか**）
    dotnet run --project BattleSim -c Release 0 rebirth rows     # 動いた行の全表（`docs/balance.md` との差・拒否権・歯止め）
    dotnet run --project BattleSim -c Release 0 rebirth check [balance.md]  # 自己検査（(a)(a')(b)(c)(d)(e)）

`DemoApp` の検証用マップ 1-1（第169期・**`BattleSim` ではなく Godot で回す**）。
本体は `DemoApp/Map11.cs`（進行の規則）と `Map11Main.cs`（画面。判定は持たない）。

    Godot_console.exe --path DemoApp --headless -- --map11-phase0
        # **第170期**: 説明文の出どころ・帳簿・§4 の材料を**実装から引く**（戦闘は12回だけ）。
        # **第173期に門の相手が移った**——手書きの札の表ではなく、
        # **このマップに出る敵 18 体の `UnitDef.PlusText`** に抜けがあれば名指しで落ちる（R260）
    Godot_console.exe --path DemoApp --headless -- --map11-time[=N[,起点]]
        # **第174期 段B1 / 第175期 §3**: 時間を器具で当てる（`Map11Time.cs`）。**画面を1つも作らない。**
        # **第175期に K を振るのをやめ**（採用値 1）、**迎撃の回復（`InterceptRecover`）あり/なし ×
        # 方針4つ**（貪欲／全快／籠城／即出し ＋ 参考の「**籠城・控えから出す**」「即出し・控えは南」）
        # × seed N（既定 800）
        # ＋ `TimeOn=false` の対照にした。**4.8 秒**。起点を渡すと帯B の追試（`--map11-time=800,800`）。
        # **方針が持つのは「行き先」だけ**で、そこから命令を作るのは遊ぶ側と同じ `Map11Orders`（R259）
    Godot_console.exe --path DemoApp --headless --quit-after 90000 res://Map11Main.tscn -- --map11-time-smoke
        # **第174期 自己検査 (d)**: seed 0 を全快方針で通す（**「休む」と「迎撃」を1回ずつ以上含む**）。
        # 合否は `MAP11_FLOW_SMOKE_COMPLETE` と `MAP11_TIME_SMOKE rests=… intercepts=…` で読む
    Godot_console.exe --path DemoApp --headless -- --map11-verify[=N]
        # **遊ぶ側と同じ `Map11State`** を器具と同じ自動規則で N seed 回す（既定 800）。
        # 第168期 部B の5つの量と **差 0.0pt で一致する**のが受け入れ条件（R259）
    Godot_console.exe --path DemoApp --headless -- --map11-graph-smoke
        # **第438期 §5-2**: 盤（`MapGraph`・マスのグラフ）の門。画面なし・約 2 秒。(a) N2 → S1 の最短路が拠点を通り敵の拠点を通らない ／
        # (b) N1 の敵で止まって戦闘 ／ (c) 南の先頭が 2 歩で拠点に着き迎撃 ＋ 玩具の盤（N1–S1）× 貪欲 100 seed（報告のみ）。合否は `MAP11_GRAPH_SMOKE_COMPLETE ok=`
    Godot_console.exe --path DemoApp --headless --quit-after 240000 res://Map11Main.tscn -- --map11-clock-smoke
        # **第439期 §5-2**: 時計の門。間隔 0 で `ClockStep` を手で回す・約 2 秒。(a) 1 刻で 1 作戦ターン ／ (b) 接敵で止まり戦闘の最中は刻まない ／
        # (c) 一時停止中は動かない ／ (d) 誰も出さずに刻むと迎撃 ／ (d') 1 枚も配らずに ▶ で陥落 ＋ 待つ代金の表（報告のみ）。合否は `MAP11_CLOCK_SMOKE_COMPLETE ok=`
        # `--map11-no-clock`（どの Map11Main の起動にも付けられる）で時計を切る——▶ は第438期の「▶ 進める」と同じく出来事まで一気に回す
    Godot_console.exe --path DemoApp --headless -- --map12-smoke
        # **第440期 §5-2**: 1-2（`MapStage.Stage12`・経路 3 本 ＋ 横の辺 2 本）の門。画面なし・約 10 秒。(a) 盤 10 マス ＋ 敵の拠点・横の辺が両方向 ／
        # (b) N1 → S1 が N1 → C1 → S1 ／ (c) 中の先頭が 2 刻で拠点に着き迎撃 ／ (d) 貪欲 100 seed で落ちない（数字は報告のみ）／ (e) 待ち伏せ
        # ＋ 敵の矢印の予定（`PlannedFoeSteps`）と実際の前進の照合。合否は `MAP12_SMOKE_COMPLETE ok=`
        # `--map-stage=1-2`（Map11Main の起動に付けられる）で編成画面を通らずに 1-2 を選ぶ（絵を撮る口）
        # **第441期から `--map12-smoke` は第440期の 1-2（`MapStage.Stage12H440`）で回す**（回帰の基準）
    Godot_console.exe --path DemoApp --headless -- --map12-change-smoke
        # **第441期 §5-3**: 1-2（`Stage12`・途中到着 ＋ 敵の予備隊 ＋ 湧き S=2）の門。画面なし・約 30 秒。(a) 開始 10 枚が保証 3 条件・到着の列 5 枚 ／
        # (b) 2 刻ごとに届き 5 枚で止まる ／ (c) 最初の接敵の後に予備隊が味方のいない経路へ出て 1 刻 1 マス ／ (d) 拠点に着いて迎撃 ／ (e) 湧きが制圧より先 ／
        # (f) 貪欲 2 つ × 100 seed で落ちない ＋ 3 つの変更の分解（数字は報告のみ）。合否は `MAP12_CHANGE_SMOKE_COMPLETE ok=`
        # 絵: `res://Map11Main.tscn -- --map-stage=1-2 --map11-capture=<png>,reserve`（予備隊が出発した直後）
        # **第442期 §1**: (a)〜(f) と分解は第441期の 1-2（`MapStage.Stage12H441`・3 隊）で回す（(a') だけ「既定は到着の列を残す」に作り替え）。
        # 遊ぶ 1-2（`Stage12`・隊 2 つ・中の先頭は 1 マス奥）に (g) 既定の組み方で 10 枚が 2 隊へ・列 5 枚 ／ (h) 3 隊目が作れない ／
        # (i) 中の先頭が拠点に着くのは 3 刻目 ＋ 貪欲 2 つ × 100 seed（報告のみ）。約 40 秒
        # **第443期 §1-3**: (g)〜(i) と第442期の表は第442期の 1-2（`Stage12H442`）で回す。遊ぶ 1-2（`Stage12`・隊 3・到着 2 刻ごと 2 枚・S=3・予備隊は第二波・先遣）に
        # (j) 同じ刻の 2 連続の迎撃で 1 戦目の後は合間（`Map11Session.InterceptBreak`）・手札から入れ替えて 2 戦目へ（`Map11Session` の流れをそのまま回す）／
        # (k) 3 隊目は空で始まり届いた駒で組める ／ (l) 既定の値 ＋ 5 つの盤 × 3 方針 × 100 seed（報告のみ）。約 15 秒
        # 絵: `res://Map11Main.tscn -- --map-stage=1-2 --map11-capture=<png>,break`（迎撃の合間の窓・`--headless` を外す）
        # **第444期 §1-2**: (j)〜(l) と第443期の表は第443期の 1-2（`Stage12H443`）で回す。遊ぶ 1-2（`Stage12`・中間拠点・見返りの増援・刻の上限 14）に
        # (m) 北の砦を取る・組み直す・休む ／ (n) 隊のいない砦に敵が入ると取り返される ／ (o) 抜くと 1 枚・取ると 2 枚・届く先 ／
        # (p) 刻 14 で勇者が着いて負け・予告が減る ／ (q) 籠城の踏破 0% の予測（外れても門は落とさない）＋ 4 方針 × 3 盤 × 100 seed（報告のみ）。約 25 秒
        # 絵: `res://Map11Main.tscn -- --map-stage=1-2 --map-seed=0 --map11-capture=<png>,outpost`（中間拠点を取った直後・`--headless` を外す・
        # `--map-seed=N` は絵の口と一緒のときだけ読む）
        # **第445期 §1-2**: (m)〜(q) と第444期の表は第444期の 1-2（`Stage12H444`）で回す。遊ぶ 1-2（`Stage12`・ゴールド・制圧で勝ち・勇者の予告 12）に
        # (r) 抜くと金・呼ぶと減り手札が増え候補が補充 ／ (s) 候補に盤上・手札の駒が出ない ／ (t) 3 隊目の枠 ／ (u) 制圧の刻に勝ち ／
        # (v) 記録の HP が 100% を超えない ＋ 4 方針 × 3 盤 × 100 seed（器具は候補の先頭を呼ぶ・報告のみ）。約 40 秒
        # 絵: `res://Map11Main.tscn -- --map-stage=1-2 --map-seed=0 --map11-capture=<png>,shop`（組み直しの窓に呼ぶ候補 3 枚・`--headless` を外す）
        # **第446期**: (r)〜(v) と第445期の表は第445期の 1-2（`Stage12H445`）で回す。遊ぶ 1-2（`Stage12`・開始 8・呼ぶ 4・枠 8（無料で 1 枚）・リロール 1・売る ＋2）に
        # (w) 開始の金 ／ (x) リロールで候補 3 枚が入れ替わり金が 1 減る ／ (y) 枠を買うと無料の 1 枚が入り 3 隊目に置ける ＋
        # 呼ぶ {3,4,5} × 枠 {6,8} × 3 方針 × 100 seed（器具はリロールしない・報告のみ）。約 60 秒
        # 絵: `res://Map11Main.tscn -- --map-stage=1-2 --map-seed=0 --map11-capture=<png>,freepick`（枠を買った直後の「無料で 1 枚」）
        # **第447期**: (w)〜(y) と第446期の表は第446期の 1-2（`Stage12H446`）で回す。遊ぶ 1-2（`Stage12`・呼び戻す 6・リロール 2・隊の枠 4 つ（8 → 12）・12 作戦ターン以内に制圧）に
        # (z) 倒れた駒は候補に出ない・呼び戻すと HP 50% で手札へ ／ (aa) 4 隊目の枠 12 と無料の 1 枚 ／ (ab) 刻 12 で時間切れ（勇者の予告は出ない）＋
        # 3 方針 × 100 seed（器具は穴があれば先に呼び戻す・報告のみ）。約 70 秒
        # 絵: `res://Map11Main.tscn -- --map-stage=1-2 --map-seed=0 --map11-capture=<png>,revive`（呼び戻しの窓）・`,outpost` で敵の札の「＋6」が出た地図
        # **第448期**: (z)〜(ab) と第447期の表は第447期の 1-2（`Stage12H447`）で回す。遊ぶ 1-2（`Stage12`・道中を帯 A（`EnemyCatalog.MapSquads`）に）に
        # (ac) 7 部隊と湧き 3 種の中身が表どおり ／ (ad) 波ルール持ちは北の中間拠点の 1 部隊だけ ＋ 3 方針 × 100 seed と部隊ごとの 1 戦あたりの失った枚数（報告のみ）。約 90 秒
        # 絵: `res://Map11Main.tscn -- --map-stage=1-2 --map-seed=0 --map11-capture=<png>,bands`（1-2 の開始時・敵部隊の一覧に部隊の 1 行）
        # **第449期**: (ac)(ad) と第448期の表は第448期の 1-2（`Stage12H448`）で回す。遊ぶ 1-2（`Stage12`・帯 B と本陣の守り・候補の 1 枚目を噛む駒に）に
        # (ae) 火の魔術師の全体攻撃で味方 5 体に燃焼・火矢の貫きで付く数 ／ (af) 毒霧の司祭で毎ターン前列 2 体だけに毒 ／
        # (ag) 本陣の守りは動かず・先頭にならず・生きている間は制圧できない（直に歩かせた隊で確かめる・抜くと ＋10）／
        # (ah) 候補の 1 枚目が手持ちと同じ `Presets.Compare` の行の駒（開始とリロール）＋ 3 方針 × 100 seed と守備隊との戦い（報告のみ）。約 40 秒
        # **第450期**: (ae)〜(ah) と第449期の表は第449期の 1-2（`Stage12H449`・火は燃え移る版）で回す。遊ぶ 1-2（`Stage12`）に
        # (ai) 火の魔術師・火矢の射手の火が自分の部隊へ燃え移らない ／ (aj) 52 枚すべてに軸 1〜2 個と役割 1 個 ＋ 3 方針 × 100 seed と火の魔術師の部隊の重さ（報告のみ）。約 50 秒
        # **第451期**: (ai)(aj) と第450期の表は第450期の 1-2（`Stage12H450`・門なし）で回す。遊ぶ 1-2（`Stage12`・本陣の門 2）に
        # (ak) 中間拠点 1 つでは敵の拠点へ入れず 2 つで入れる（直に歩かせた隊で制圧まで）／ (al) 取り返されて 1 つに戻ると門が閉じる ／
        # (am) ハネ・エレ・「活用」とタグの 1 行 ＋ 3 方針 × 100 seed と帯 B と戦った率（報告のみ）。約 60 秒
        # **第452期**: (ak)〜(am) と第451期の表は第451期の 1-2（`Stage12H451`・レリックなし）で回す。遊ぶ 1-2（`Stage12`・レリック）に
        # (an) 中間拠点で候補 3 枚・同じ札は 2 度出ない ／ (ao) 持たせた札が戦闘に入る ／ (ap) 倒れたら手持ちに戻る・呼び戻した駒には無い ／
        # (aq) 次の通しに持ち越さない・1-1 には出ない ＋ 3 方針 × 100 seed と札ごとの出た回数（報告のみ）。約 70 秒
        # 絵: `res://Map11Main.tscn -- --map-stage=1-2 --map-seed=0 --map11-capture=<png>,outpost`（候補の窓）・`,relic`（持たせた駒の札）
        # **第453期**: (an)〜(aq) と第452期の表は第452期の 1-2（`Stage12H452`・両端の規則なし）で回す。遊ぶ 1-2（`Stage12`・1 枚目を両端の札から）に
        # (ar) 移動と燃焼がいる seed で 1 枚目が両端 ／ (as) 1 枚目はいちばん噛む札・残りはそれより噛まない ／ (at) 持たせる・外す ＋ 1 枚目の種類の表（報告のみ）。約 80 秒
        # 絵: `,relic` は「つまむ → 駒の札を押す」（`OnSquadSlot`）で持たせる・`,relic,book` で一覧の窓
        # **第454期**: (ar)〜(at) と第453期の表は第453期の 1-2（`Stage12H453`・勇者なし）で回す。遊ぶ 1-2（`Stage12`・勇者）に
        # (au) 門の 2 刻後に勇者が現れ 2 刻に 1 マス ／ (av) 勇者の HP の持ち越しと ＋20 ／ (aw) 拠点に着かれて陥落 ／ (ax) 札の出来事が持ち主に積まれる ＋ 3 方針 × 100 seed（報告のみ）。約 100 秒
        # 絵: `,hero`（勇者が現れた直後の地図）。戦闘側の編成画面のレリックは `--demo-autoplay … --demo-relic=<席>:<札の TraitId>` で `DEMO_RELIC` の行（行に記録しないことも出す）
        # **第455期**: (au)〜(ax) と第454期の表は第454期の 1-2（`Stage12H454`・門の 2 刻後の勇者）で回す。遊ぶ 1-2（`Stage12`・制圧の直後の勇者）に
        # (az) 制圧した刻に本陣の手前へ・2 刻に 1 マス・残りは退く ／ (ba) 制圧では勝たず期限も過ぎて続き、倒すと勝ち ／ (bb) 迎撃に負けて陥落 ／ (bc) 制圧の後の第2拠点で組み直し・呼ぶ・休む ／
        # (bd) 0 回の札の行と戦闘側の戦績の札の行 ＋ 3 方針 ＋「制圧後は第2拠点に集めて順に当てる」× 100 seed（報告のみ）。約 50 秒
        # 絵: `,hero`（制圧した直後の地図）・`,greedy[,<下へ送る px>]`（器具の分担＋戻り番で通しを最後まで回した結果画面・戦闘は画面の通しの口に台本つきで渡す）。
        # 戦闘側の席の札の「◆名前」は `--demo-relic=…` の頭なしの戦闘で `DEMO_RELIC_SEAT` の行
        # **第456期**: (az)〜(bd) と第455期の表は第455期の 1-2（`Stage12H455`・制圧の直後の勇者）で回す。遊ぶ 1-2（`Stage12`・門番の勇者）に
        # (be) 門が開いた刻に敵の拠点に立ち動かない ／ (bf) 守り → 勇者の順・立っている間は制圧にならない ／ (bg) 倒して制圧で Won・＋20 ／ (bh) 門が閉じ直しても残る
        # ＋ 4 方針 × 100 seed（勇者なしの第453期の盤と並べて・12 刻で間に合った率）（報告のみ）。約 55 秒。絵: `,hero`（門が開いた直後）
        # **第457期**: (be)〜(bh) と第456期の表は第456期の 1-2（`Stage12H456`・1 刻 1 戦）で回す。遊ぶ 1-2（`Stage12`・本陣の連戦）に
        # (bi) 守りに勝つと同じ刻に `Siege` の窓・「続けて」で勇者 ／ (bj) 「引く」で中間拠点へ・勇者の HP は持ち越し ／ (bk) 本陣では回復が乗らない ＋ 器具 2 方針 × 100 seed（報告のみ）。約 60 秒
        # (bl) は絵の口 `,hero` の `MAP11_CAPTURE_PORTAL cards=n inside=True`（敵の拠点の札が画面の内側）。絵: `,siege`（連戦の合間の窓）
    Godot_console.exe --path DemoApp --headless -- --map13-smoke
        # **第458期**: 1-3（`MapStage.Stage13`・`Map13Smoke.cs`・画面なし）。(a) 盤 14 マス ＋ 拠点 ＋ 本陣・経路 3 本・横の辺 2 本（中間拠点どうし）・分かれ道を通り抜ける
        # ／ (b) 北の砦 → 野営地を横の辺で 1 歩 ／ (c) 雷杖の部隊で感電・槍兵の部隊で押される ／ (d) C3 の大群（徴募兵 × 3）で連戦の窓・引けば野営地・大群では回復なし
        # ／ (e) 本陣の守り（重）で ＋12 ／ (f) 期限 18 で時間切れ ＋ 1-2 と 1-3 × 3 方針 × 100 seed（報告のみ）。約 2 分
        # 絵: `--map-stage=1-3 --map-seed=1 --map11-capture=<png>,default`（開始時）・`,horde`（大群の連戦の窓）
        # **第459期**: 第458期の 1-3（`MapStage.Stage13H458`・門番の勇者）で回す（遊ぶ 1-3 は追ってくる勇者）。
    Godot_console.exe --path DemoApp --headless -- --map13-hero-smoke
        # **第459期**: 1-3 の追ってくる勇者（`MapStage.Stage13`・`HeroRule.V459`・`Map13HeroSmoke.cs`・画面なし）。(a) 門が開いた刻に拠点から 3 歩のマスに現れる・経路の選び方
        # ／ (b) 3 作戦ターンで拠点に着く（矢印の予告と同じ）／ (c) 拠点に隊がいれば迎撃・勝てば ＋20 ／ (d) 拠点が空なら `HomeLost`（負けではない）・拠点では組み直し・休む・戻るが断られ
        # 中間拠点では通る・新しい隊は中間拠点から（(d') 中間拠点が無ければ出せない）／ (e) 落ちた後に本陣の守りを抜けば勝ち（勇者が本陣にいても守りが先）
        # ／ (f) 拠点を落とした勇者はいちばん近い隊を追う・(f') 落ちた拠点に着いた敵は止まる ／ (g) 勇者が現れる前の陥落は今と同じ
        # ／ (h) 戦闘の記録の T と画面の作戦ターン（`Map11Session.ShownTurn`）が一致・期限 18 で 18
        # ＋ 1-3（門番）× 3 方針と 1-3（追う勇者）× 5 方針（守る・逃げるを足す）× 100 seed（報告のみ）。`--map13-hero-quick` は表を省く（約 20 秒）
        # 絵: `res://Map11Main.tscn -- --map-stage=1-3 --map-seed=0 --map11-capture=<png>,chase`（勇者が現れた刻）・`,chase-lost`（拠点が落ちた刻）
        #     ——どちらも画面の時計と同じ `StopReason` で止める（`MAP11_CAPTURE_CHASE stopped=True` が出来事で止まった印）
        # **第460期**: 第459期の 1-3（`MapStage.Stage13H459`）で回す（遊ぶ 1-3 は横の辺の直しが入った）。
    Godot_console.exe --path DemoApp --headless -- --chapter1-smoke
        # **第460期**: 1 章の連なり ＋ 横の辺の穴（`Chapter1Smoke.cs`・画面なし）。(a) 札の回り方 1-1 → 1-2 → 1-3 → 1 章 → 1-1
        # ／ (b) 1 章で勝つと次のステージが単発と同じ始め方 ／ (c) 1 章の各ステージの通しが同じ seed の単発の通しと 1 刻ずつ一致（やり直しを含む）
        # ／ (d) 負けて「やり直す」（新しい seed・回数 ＋1）・「やめる」で 1 章の結果 ／ (e) 1-3 の後に 1 章の結果（3 行 ＋ 合計・勇者の列）
        # ／ (f) 先頭でない敵のいるマスへ横の辺で入ると戦闘（1-3 ／ 1-2・第459期の版は素通り）／ (g) 同じマスに 2 部隊で連戦の窓（1-3）
        # ／ (h) 直しは遊ぶ 1-2 ／ 1-3 だけ ＋ B の前後の方針の表・戦闘の並びが分かれた通し・1 章の通し（2 方針）・勇者が取っている中間拠点を通った回数（報告のみ）。
        # 約 4 分。`--chapter1-quick` は表を省く（約 20 秒）
        # 絵: `res://Map11Main.tscn -- --map-chapter=<seed> --map11-capture=<png>,intro`（1-1 の頭の札）
        #     ・`--map-chapter-play=<seed> --map11-capture=<png>,chapter-result`（1 章を器具で回して 1 章の結果）
        # **第461期**: 第460期の 1 章（`ChapterRule.V460`・持ち越し無し）に固定して回す（遊ぶ 1 章は持ち越しのある V461）。
    Godot_console.exe --path DemoApp --headless -- --chapter1-carry-smoke
        # **第461期**: 1 章の持ち越し（`ChapterRule.V461`・`Chapter1CarrySmoke.cs`・画面なし）。(a) 1 章の 1-1 は手札 6・隊の枠 2・金 8（`MapStage.Stage11Ch`）・単発の 1-1 はそのまま
        # ／ (b) 1 章の 1-1 で金が入る ／ (c) 1-1 → 1-2 の持ち越し（手札・隊と席・枠・金の余り ＋8・レリック・全快・死者も戻る・すべて拠点）／ (d) 1-2 → 1-3（レリックは駒に付いたまま）
        # ／ (e) 1-2 で負けて「やり直す」と入った時点の写しへ ／ (f) 持ち越した駒は呼ぶ候補に出ない ／ (g) 1 章の結果に終わりの手札・隊の枠・金・レリック
        # ＋ 1 章の通し（持ち越しあり ／ 第460期）× 2 方針 × 100 seed・ステージの始めの手札 ／ 駒 ／ 枠 ／ 金 ／ レリック・1-3 の終わりの手札と駒（報告のみ）。`--chapter1-carry-quick` は表を省く
        # 絵: `res://Map11Main.tscn -- --map-chapter-play=<seed> --map-chapter-stop=1 --map11-capture=<png>,intro`（1-2 に持ち越して入った組み直しの窓）
        # **第462期**: 第461期の 1 章（`ChapterRule.V461`・倍率なし）に固定して回す（遊ぶ 1 章は敵の倍率のある V462）。
    Godot_console.exe --path DemoApp --headless -- --chapter1-scale-smoke
        # **第462期**: 1 章の敵の倍率（`ChapterRule.V462`・`Chapter1ScaleSmoke.cs`・画面なし）。(a) 1 章の 1-1 は ×1.0 ／ (b) 1-2 は道の部隊・中間拠点・湧き・予備隊・本陣の守り・勇者の
        # 最大HP と攻撃が ×1.3（四捨五入）・勇者の固定回復 300 → 390 ／ (c) 1-3 は ×1.6（大群も・回復 480）／ (d) 単発は今のまま ／ (e) 頭の札と上の帯に「敵の強さ ×n」／ (f) 速さ・札・金は掛けない
        # ＋ §3 ポンの 1-3 の第2隊（ハギあり ／ 抜き）× 作戦マップの勇者 ×1.0 ／ ×1.3 ／ ×1.6 × 20 seed（刈り取りの回数）＋ §6 1 章の通し（第462期 ／ 第461期）× 2 方針 × 100 seed・負けた配りの切り分け・
        # 1-2 ／ 1-3 の戦闘の終わりの HP（報告のみ）。`--chapter1-scale-quick` は §6 の表を省く（§3 は出す）
        # 絵: `res://Map11Main.tscn -- --map-chapter-play=<seed> --map-chapter-stop=K --map11-capture=<png>,card`（ステージ K の頭の札）／ `,map`（組み直しの窓を閉じた作戦の画面・上の帯）
        # **第463期**: 第462期の 1 章（`ChapterRule.V462`）を名指しで回す（遊ぶ 1 章は☆のある V463）。
    Godot_console.exe --path DemoApp --headless -- --chapter1-star-smoke
        # **第463期**: ☆の重ね（`ChapterRule.V463` ／ `StarRule.V463`・`Chapter1StarSmoke.cs`・画面なし・約 30 秒）。(a) 1 章の 1-1 の 6 枚は☆1（×0.6）／ (b) 候補に持っている駒が出る・☆3 は出ない
        # ／ (c) ☆1 に 2 枚で☆2（×0.8）・☆2 に 3 枚で☆3（今の定義）・途中の数が札に ／ (d) ☆が上がると HP は割合を保つ ／ (e) 倒れた駒に重なる ／ (f) 売ると ＋2 × 重ねた枚数
        # ／ (g) ☆と途中の数を持ち越す・やり直すと入った時点の☆ ／ (h) ハギの刈り取りの線の上限 ☆1 25% ・☆2 35% ・☆3 今のまま ／ (i) 1 章の 1-1 の敵 ×0.6 ／ (j) 単発と第462期までの 1 章は☆なし
        # ＋ §5 重ねの値段（手札の 1 枚を狙って☆2 ／ ☆3）・ハギ☆1 ／ ☆2 ／ ☆3 × 作戦マップの勇者 ×1.0 ／ ×1.3 ／ ×1.6 × 20 seed・1 章の通し（第463期 ／ 第462期）× 2 方針 × 100 seed
        # （負けの切り分け・ステージの終わりの☆と金・重ねの札の割合・戦闘の終わりの HP・報告のみ）。`--chapter1-star-quick` は 1 章の通しを省く
        # 絵: `res://Map11Main.tscn -- --map-chapter-play=<seed> --map-chapter-stop=1 --map11-capture=<png>`（1-2 に持ち越して入った組み直しの窓・手札と候補と席の図に☆）
        # **第464期**: 第463期の 1 章（`ChapterRule.V463`）を名指しで回す（遊ぶ 1 章は強化の V464）。
    Godot_console.exe --path DemoApp --headless -- --chapter1-star2-smoke
        # **第464期**: ☆を金で直に重ねる（`ChapterRule.V464` ／ `StarRule.V464` ／ `DealRule.V464`・`Chapter1Star2Smoke.cs`・画面なし）。(a) 呼ぶ候補に持っているキャラが出ない・呼んだキャラは列から外れ、売ったキャラは戻る
        # ／ (b) 強化 4 金で 1 枚・☆3 まで 20 金・☆3 では押せない ／ (c) 強化は拠点・取っている中間拠点でだけ・道の上と金が足りないときは押せない ／ (d) 倒れた駒も強化できる
        # ／ (e) 敵の倍率 1-1 ×0.6 ・1-2 ×0.9 ・1-3 ×1.3（勇者も）／ (f) 1-1 の 6 枚に同じ軸 3 枚以上（52 枚から・3 つの保証も）／ (g) 単発と第460〜463期の 1 章は今のまま
        # ＋ §5 1-1 の始めの軸の内訳（100 配り）・ハギ☆1 ／ ☆2 ／ ☆3 × 勇者 ×0.9 ／ ×1.3 × 20 seed・1 章の通し（第464期 ／ 第463期）× 2 方針 × 100 seed（報告のみ）。`--chapter1-star2-quick` は 1 章の通しを省く
        # 絵: `res://Map11Main.tscn -- --map-chapter-play=<seed> --map-chapter-stop=1 --map11-capture=<png>,enhance`（組み直しの窓で手札の 1 枚目（空なら第1隊 前1）を選んだところ・強化のボタン）
        # **第465期**: 第464期の 1 章（`ChapterRule.V464`）を名指しで回す（遊ぶ 1 章は勇者の回復なしの V465）。
    Godot_console.exe --path DemoApp --headless -- --chapter1-nomend-smoke
        # **第465期**: 1 章の勇者の回復を外す（`ChapterRule.V465`・`MapFoeScale.HeroMends`・`Chapter1NomendSmoke.cs`・画面なし）。(a) 1-2 ・ 1-3 の勇者は回復の札なし・HP ／ 攻撃は倍率どおり
        # ／ (b) 勇者の HP は戦闘をまたいで持ち越し、戦闘の中で増えない（第465期と第464期の 1-2 × 40 配りで比べる）／ (c) 1-3 ×1.6 ／ (d) 単発と第460〜464期の勇者は回復を持つ ／ (e) 説明文に回復の行なし
        # ＋ §5 1 章の通し（第465期 ／ 第464期）× 2 方針 × 100 seed・勇者との戦闘（数・負け・倒すまでに当てた隊・1 戦目の後の HP）（報告のみ）。`--chapter1-nomend-quick` は通しを省く
    Godot_console.exe --path DemoApp --headless -- --tuning-tools-smoke
        # **第466期**: 試遊を減らす道具の門（`TuningToolsSmoke.cs`・画面なし・約 1 分）。(a) 1 章を器具で 1 回通すと 3 ステージ × 始め ／ 1 刻目の前 ／ 終わりの写しが出て、読み直すと持ち越しと同じ中身
        # ／ (b) 1-2 ・ 1-3 の始めの写しから始めると、1-1 から通したときと 1 刻ずつ一致 ／ (c) 写しの版 ／ 今の版の切替 ／ (d) `--foe-weight` の表と第462期 §3 の「ハギ × 勇者」6 行の再現
        # ／ (e) 手で写した第461〜464期の写し（`design/plays/manual`）が読める ／ (f) 写しを書いても書かなくても通しは同じ。写しは `.tmp/p466/smoke/plays` に書く（`design/plays` は汚さない）。
        # `--tuning-tools-quick` は (d) の表を 1-2 ・☆「写しのまま」だけにする
    Godot_console.exe --path DemoApp --headless -- --foe-weight [--plays=<dir>] [--stage=1-2,1-3] [--scale=1.0,1.3,1.6] [--rule=V465] [--seeds=20] [--stars=as,1,2,3] [--no-relics] [--from=<文字>] [--out=<dir>] [--bands=<path>]
        # **第466期**: 敵の重さの表（`FoeWeight.cs`・約 10 秒）。遊びの写しの隊 × そのステージの敵部隊 1 つずつ（道・中間拠点・大群の 1 部隊・湧き・予備隊・本陣の守り・勇者）× 倍率 × ☆（写しのまま ／ 全員☆1 ／ ☆2 ／ ☆3）を単発の戦闘で回し、
        # `design/weights/<日付>_<ステージ>.md` に出す（`docs/` には載せない・同じ日は上書き）。先頭に「帯から外れた組」・勇者は強い順に 1 隊ずつ当てる通し（HP は持ち越す）。帯は `design/weights/BANDS.md`（ポンが直す）。
        # 既定は design/plays の写し全部（同じ 1 章・同じステージは「1 刻目の前」、無ければ「入った時点」）・今の 1 章の版と倍率。相対パスはリポジトリの根から。Git Bash では `/` で始まる値（`--from=/4661/`）がパスに書き換えられる——`--plays=` でフォルダを絞る
    Godot.exe --path DemoApp res://Map11Main.tscn -- --map-chapter-from=<写しの .json> [--map-chapter-rule=snap]
        # **第466期**: 写しのステージから 1 章を始める（既定は今の版・`--map-chapter-rule=snap` で写しに記録された版）。遊ぶ起動は「1 章」の最初の窓の「写しから始める」で一覧から選ぶ（第468期まで札の 5 番目「1 章（写しから）」）。
        # 遊ぶ起動（引数なし）だけが 1 章の写しを `design/plays/<1 章の seed>/<ステージ>_start|first|end.json` に書く（写しから始めた 1 章は `<seed>_from<ステージ>_<時刻>`）。
        # 絵: `res://Map11Main.tscn -- --map-snap-picker --map11-capture=<png>`（写しの一覧の窓・読むだけで書かない）
    Godot_console.exe --path DemoApp --headless -- --chapter1-invest-smoke
        # **第467期**: 軸への投資の門（`Chapter1InvestSmoke.cs`・画面なし）。(a) 各ステージの始めに 10 軸から重複なしの 3 枚・同じ seed ／ やり直しでも同じ ／ (b) 選んだ軸が持ち越されて重なる（写しにも残る）
        # ／ (c) 呼ぶ候補 1000 枚で投資の枠が 25% ／ 50% ／ 上限 60%・2 軸は回数で按分 ／ (d) 軸の駒を全部持っていれば今の引き方 ／ (e) ☆ ・強化は第465期のまま（押し方は下の絵の口）
        # ／ (f) 写し 70307 の感電の隊 × 雷杖の部隊で「味方の雷で n 枚」（`Map11Info.DownsOf`）／ (g) 単発と第460〜465期の 1 章は投資なし
        # ＋ §7 1 章の通し（第467期 ／ 第465期）× 2 方針 × 100 seed・4 枚以上そろった軸の数・札に燃焼が出た割合（報告のみ）。`--chapter1-invest-quick` は通しを省く
    Godot.exe --path DemoApp --quit-after 3000 res://Map11Main.tscn -- "--map11-capture=<png>,enhance-press" --map-chapter-play=4670 --map-chapter-stop=1
        # **第467期 §2**: 強化の後の押し方を画面の口（`OnBenchPressed` ／ `OnSquadSlot` ／ `PressEnhance`）で押して確かめる。合否は `MAP11_CAPTURE_ENHANCE_PRESS ok=`（金は絵の口だけで足す）。
        # 投資の札の窓は `,invest`（`--map-chapter=N` なら 1-1・`--map-chapter-play=N --map-chapter-stop=K` ならステージ K）・投資の後の組み直しの窓は `,invested`
    Godot_console.exe --path DemoApp --headless -- --chapter1-doctrine-smoke
        # **第468期**: 盤の札・金の札の門（`Chapter1DoctrineSmoke.cs`・画面なし）。(a) 3 枚が「軸 1 ＋ 盤か金 1 ＋ どれでも 1」・同じ seed ／ やり直しでも同じ
        # ／ (b) 盤・金の札は選んだ後の札に出ない・軸は重なる ／ (c) 前のめり ／ 後詰め ／ 要 が開戦時の席で表のとおり（☆の後・全駒 × ☆1〜3・器具の通しで戦闘の後は元の定義）
        # ／ (d) 略奪 ／ 蓄え ／ 倹約 の金の出入り ／ (e) 単発と第460〜467期は今のまま ／ (f) `--foe-weight` の「守り → 勇者」の通しと上限なしの帯
        # ＋ §3 1 章の通し（第468期 ／ 第467期）× 2 方針 × 100 seed・1-1 で札を固定した通し・盤の札 × 手で写した写しの隊（報告のみ）。`--chapter1-doctrine-quick` は通しを省く
    Godot.exe --path DemoApp --quit-after 1500 res://Map11Main.tscn -- "--map11-capture=<png>,snap-button" --map-chapter=4680
        # **第468期 §2-3**: 1 章の最初の窓の「写しから始める」を押して写しの一覧が開くか（`MAP11_CAPTURE_SNAP_BUTTON ok=`・写しは読むだけ）。
        # 盤 ／ 金の札を選んだ後の組み直しの窓は `,doctrine`（`--map-chapter-play=N --map-chapter-stop=K`・盤の札を優先して選ぶ・席の図に「開戦 HP75 攻13」）
    Godot_console.exe --path DemoApp --headless -- --chapter1-roster-smoke
        # **第469期**: 体験版の加入の表の門（`Chapter1RosterSmoke.cs`・画面なし）。(a) 1-1 は決まった 6 枚（☆1・seed ／ やり直しでも同じ）／ (b) 呼ぶ候補はそのステージまでの表の駒だけ（1-1 6 ／ 1-2 20 ／ 1-3 27 体）
        # ／ (c) 呼べる駒 2 体 ／ 0 体の候補 ／ (d) 軸の札は呼べる駒のいる軸だけ・10 軸なら第468期と同じ札 ／ (e) ステージの規則・持ち越し ／ 強化 ／ やり直しは第468期のまま ／ (f) 単発と第460〜468期は表なし
        # ＋ §6 1 章の通し（第469期 ／ 第468期）× 2 方針 × 100 seed・始めに 4 枚以上の軸・1-1 で呼び切った配り・「あと n 体」・入った時点の駒（報告のみ・表の外の駒が手持ちに入った回数 0 は門）。`--chapter1-roster-quick` は通しを省く。約 3 分
        # 絵: `res://Map11Main.tscn -- "--map11-capture=<png>,intro" --map-chapter=N`（1-1 の頭の札）／ `,card` ／ `,invested` と `--map-chapter-play=N --map-chapter-stop=K`——`MAP11_CAPTURE_ROSTER` の 1 行（顔の数・あと n 体・候補・手札）
    Godot_console.exe --path DemoApp --headless -- --foe-weight --plays=design/weights/p469_start6 --stage=1-1 --rule=V469 --stars=1 --scale=0.6,1.0
        # **第469期 §2**: 始めの 6 枚から手で組んだ 5 隊（5 枚 × 3・3 枚 × 2）× 1-1 の敵（×0.6 ／ 参考 ×1.0）の重さの表（出力は `design/weights/<日付>_1-1.md`・`--out=` で替える）
    Godot_console.exe --path DemoApp --headless -- --chapter1-polish-smoke
        # **第470期**: 1 章の手直しの門（`Chapter1PolishSmoke.cs`・画面なし）。(a) 1-1 は投資の札なし・1-2 ／ 1-3 に出る ／ (b) 取った軸は以後の札に出ず選べない・2 軸で 25% ずつ（1-3 の候補 4000 枚を覗く）
        # ／ (c) 1 章の 1-1 の先頭が 第一波／物見の兵（北）・徴募兵（南）・奥 ／ 湧き ／ 倍率は今のまま・単発と第461〜469期の 1-1 も今のまま ／ (d) 頭の札の文が指示書 §1-4 のとおり・1-2 の顔が 2 段（流れ着いた者）／ (e) 第460〜469期・単発は今のまま
        # ＋ §3 1 章の通し（第470期 ／ 第469期）× 2 方針 × 100 seed（1-1 を制圧した作戦ターン・投資の回数・1-2 で取った軸の手持ち）＋ §2 の調べ（`design/plays/120065` の 1-1 の 1 戦目 ／ 2 戦目を台本つきで回し直す・攻撃の写し・付いた状態・全文は `.tmp/p470/trace_battle*.txt`）。報告のみ
        # `--chapter1-polish-quick` は通しと §2 を省く（約 2 秒）。`--chapter1-polish-iso` は通しに切り分けの 2 版（第469期 ＋ 1-1 の先頭だけ ／ ＋ 投資の札だけ）を足す。全部で約 4 分（iso は約 7 分）
        # 絵: `res://Map11Main.tscn -- --map-chapter-play=N --map-chapter-stop=1 "--map11-capture=<png>,card"`（1-2 の頭の札・`MAP11_CAPTURE_ROSTER` の groups=2）
    Godot_console.exe --path DemoApp --headless -- --foe-weight --plays=design/weights/p469_start6 --stage=1-1 --rule=V470 --stars=1 --scale=0.6
        # **第470期 §1-3**: 始めの 6 枚の 5 隊 × 新しい 1 章の 1-1（`--rule=` の版が 1-1 を替えていればその盤を読む・`FoeWeight.StageAt` の first）。出力 `design/weights/2026-11-11_1-1.md`
    Godot_console.exe --path DemoApp --headless -- --chapter1-stage11-smoke
        # **第471期**: 1-1 を教習の重さにする門（`Chapter1Stage11Smoke.cs`・画面なし）。(a) 始めの 6 枚 リィカ・ムグ・ドルガ・ガン・リリ・ムド（seed 0〜199）・ネルは 1-1 で呼べる・ガンは候補に出ない
        # ／ (b) 1 章の 1-1 の敵 北 物見の兵 → 盾の列 ／ 南 徴募兵 → 騎士の小隊 ／ 湧き 徴募兵・傭兵崩れ・波ルールの駒 0・×0.6 ／ (c) 単発と第461〜470期の 1-1 は今のまま
        # ／ (d) 棚卸しの表が 33 行（写しを 1 本足すとステージの終わりが 1 本増えて数が動く・`.tmp/p471/smoke_plays` に写して試す）。`--chapter1-stage11-quick` は (d) を省く。約 3 秒
    Godot_console.exe --path DemoApp --headless -- --roster33-audit [--plays=<dir>] [--out=<path>] [--rule=V470] [--seeds=100] [--no-bots] [--no-weights]
        # **第471期 §2**: 体験版の 33 体の棚卸しの表（`Roster33Audit.cs` → `design/ROSTER33_AUDIT.md`・軸 ／ 役割・写しと器具の 隊 ／ 余り ／ 無し・1 枚抜いた終わりの HP の差・マイナスと受け手の候補・☆1 での問題・浮いている見込みの駒）。約 30 秒
    Godot_console.exe --path DemoApp --headless -- --foe-weight --plays=design/weights/p471_start6 --stage=1-1 --rule=V471 --stars=1 --scale=0.6
        # **第471期 §1-2**: 新しい始めの 6 枚の 5 隊 × 新しい 1 章の 1-1（出力 `design/weights/2026-11-12_1-1.md`）。別案 ネル → ハギは `--plays=design/weights/p471_alt_hagi`
    Godot_console.exe --path DemoApp --headless -- --chapter1-asym-smoke
        # **第474期**: 1-1 の盤を非対称にする門（`Chapter1AsymSmoke.cs`・画面なし）。(a) 1 章（V474）の 1-1 は北 2 マス（物見の兵 → 盾の列）・南 4 マス（徴募兵 → 空 → 騎士の小隊 → 空）・峠の関は動かない ／ 250% ／ 200% ／ 抜くと金 +6 ／ 制圧したら勝ち
        # ／ (b) 湧きは北が先（拠点まで 3 歩）・南は 5 歩 ／ (c) 行き先までの作戦ターン数（盤の最短路の歩数）が長さの違う道で正しい ／ (d) 単発と第461〜471期の 1-1 は今のまま
        # ＋ 報告だけ: 峠の関（北の 2 マス目）の候補の重さ（雑兵 7 部隊 × その区画だけの 最大HP ／ 攻撃の倍率 × 始めの 6 枚の 5 隊）と、通し 100 seed（北だけ ／ 南だけ ／ 2 隊に分ける ／ 迎え撃つ × 隊の組み方 2 通り
        # × 決めた盤 ／ 比べる相手「関も歩く ／ 全部抜いて勝ち」／ 第471期の盤・勝ち ／ 制圧の刻 ／ 失った枚数 ／ 金の余り ／ 関を抜いた数）。約 2 分。`--chapter1-asym-quick` は門だけ（約 2 秒）
    Godot.exe --path DemoApp -- --chapter1-rule=<版のキー>
        # **第474期**: 既定でない版の 1 章を画面で遊ぶ（例 `--chapter1-rule=V471`）（`Chapter1.ReadPlayRuleArg`・版のキーは `ChapterRule.Versions`）。`res://Map11Main.tscn` から開く絵の口（`--map-chapter=N`）でも読む。引数が無ければ何も変わらない
    Godot_console.exe --path DemoApp --headless -- --axis-diag [--seeds=20] [--axes=毒,生贄] [--stars=1,2,3] [--rule=V471] [--plays=<dir>] [--cap=2] [--out=<path>]
        # **第472期**: 弱い 4 軸の診断（`AxisDiag.cs` → `design/weights/axis_diag.md`・報告だけ）。10 軸の代表の隊（その軸の駒 ＋ `compare` の同じ行に多く載る駒・席は `compare` の行）＋ 写しのその軸の隊（軸ごとに 2 隊まで）
        # × 1 章の 1-2 ／ 1-3 の敵部隊の全部・勇者・本陣の守り → 勇者 × ☆1 ／ ☆2 ／ ☆3 × seed 20。決着T・看板の効果が初めて働いたターン・与えたダメージの内訳（素の殴り ／ 上乗せ ／ 呼んだ駒 ／ 殴り以外）・受けた（敵から ／ 味方から）・破片の減り・攻撃の下がり
        # ・続けて 3 戦（倒れた駒を持ち越す・道中の回復 50%）・雑兵の最大HP だけ ×2 ／ ×3 の順位・軸の駒がいつ手に入るか。約 35 秒。`--axis-diag-quick` は seed 2 ・軸 2 つ（毒・手番）・写しなし（約 2 秒・`.tmp/p472/axis_diag_quick.md`）
        # **第473期**: `--stars-rule=V464|NL-f|NL-s|NL-1`（☆の表を替える）・`--swap=移動:ガルド>ハギ;生贄:ゾト>-`（代表の隊の駒を入れ替える・「-」は抜くだけ・同じ駒が隊にいれば止まる）。版の既定は第471期の 1 章に固定
    Godot_console.exe --path DemoApp --headless -- --nel-leak [--seeds=20] [--out=<path>]
        # **第473期**: ネルの漏れの測り（`AxisDiag.Nel.cs` → `design/weights/nel_leak.md`・報告だけ）。呪いの代表の隊 ＋ 写しの呪いの隊 2 つ × 第471期の 1 章の 1-2 ／ 1-3 の雑兵の全部と勇者 × ☆1 ／ ☆2 ／ ☆3 × seed 20
        # × ☆の表 7 つ（今 ／ 対照 開戦の漏れなし ／ 呪うたびの漏れなし ／ 漏れなし ／ 版 NL-f ／ NL-s ／ NL-1）。味方の攻撃の下がりを経路に分ける・漏れを軽くすると誰の殴りが減るか・選ぶ線。約 20 秒。`--nel-leak-quick` は seed 2 ・☆1 ・代表の隊だけ（約 2 秒）
    Godot_console.exe --path DemoApp --headless -- --chapter1-roster35-smoke
        # **第475期**: 加入の表の直しの門（`Chapter1Roster35Smoke.cs`・画面なし・`ChapterRule.V475` ／ `RosterRule.V475`）。(a) 1-1 で呼べるのは 5 体・ハギは 1-1 ／ 1-2 の候補に出ず 1-3 で出る ／ (b) ウツ・ワタは 1-2 から
        # ／ (c) 体験版は 35 体・棚卸しの表が 35 行 ／ (d) 第461〜474期の 1 章・単発は今のまま ＋ 5 体の表でも候補が 3 枚そろう・頭の札の顔の段。報告だけ: ハギ抜きの 1-1 の通し（第474期の通し × 第475期 ／ 第474期の表）。約 3 分。`--chapter1-roster35-quick` は通しと棚卸しの表を省く（約 3 秒）
        # **第475期の道具の口**: `--axis-diag --roster=V475`（35 体から代表の隊）・`--seats=呪い:ワタ=前1,ムド=前3,ウツ=中央,リリ=後1,ネル=後3`（代表の隊の席を名指しで）・`--by-unit`（駒ごとの与えたダメージ・倒れた駒とターン・漏れ ／ 渡しの量の節）。
        # `--roster33-audit --roster=V475 --rule=V475` は 35 体の棚卸し（`design/ROSTER35_AUDIT.md`）。どれも付けなければ出力は今のまま
    Godot_console.exe --path DemoApp --headless -- --chapter1-reason-smoke
        # **第476期**: 1-1 に「道を選ぶ理由」の門（`Chapter1ReasonSmoke.cs`・画面なし・`ChapterRule.V476` ／ `MapStage.Stage11Ch476`）。(a) 金 雑兵 ＋4・峠の関 ＋14・本陣の守り ＋4 ／ (b) 始めの 4 部隊は動かない・湧きは 6 刻目から歩く・空の拠点は 1 刻目に落ちない
        # ／ (c) 本陣の守りに勝つと制圧 ／ (d) 「峠の関」と頭の札の 3 行 ／ (e) 1-2・1-3・単発・第461〜475期の 1 章は今のまま ／ 既定の組み方が 1 章の手札で落ちない。測り（線つき）: 重さ（本陣の守り × 4 枚・HP 60% ／ 湧く部隊の候補 × 拠点の 3 枚 ／ 1 枚）・
        # 通し（北だけ ／ 南だけ ／ 2 隊に分ける × 組 A ／ B × 100 seed・勝ち ／ 制圧の刻 ／ 失った枚数 ／ 金の余り ／ 湧きと戦った回数）・賞金 12／14／16 × 湧き 5／6／7 刻目・比べる相手。約 2 分。`--chapter1-reason-quick` は測りを省く（約 3 秒）
    Godot_console.exe --path DemoApp --headless -- --chapter1-stage12-smoke
        # **第477期**: 1-2 の盤の作り直しの門（`Chapter1Stage12Smoke.cs`・画面なし・`ChapterRule.V477` ／ `MapStage.Stage12Ch477`）。(a) 道の長さ 4 ／ 3 ／ 6・横の辺 1 本 ／ (b) 中間拠点ごとの見返り ／
        # (c) どの 2 つでも門が開く ／ (d) 予備隊と湧きの道・歩くのは中だけ ／ (e) 単発と第461〜476期は今のまま。測りつき（約 1 分）: 重さ・基準（今の 1-2）と新しい盤の通し（方針 4 つ × 留守番 × 組 A ／ B × 100 seed）・
        # 人が組んだ隊（`design/plays` の写し）・振った表。`--chapter1-stage12-quick` は測りを省く・`--chapter1-stage12-sweep` は振った表だけ。報告 `design/PHASE477_STAGE12_BOARD.md`
    Godot_console.exe --path DemoApp --headless -- --chapter1-nohero-smoke
        # **第478期**: 1-2 から勇者を外す門（`Chapter1NoheroSmoke.cs`・画面なし・`ChapterRule.V478` ／ `MapStage.Stage12Ch478`・**遊ぶ 1 章の既定**・守将 ＝ 本陣の守り（重）×0.8 ／ ×0.8・期限 16）。(a) 門が開いても勇者が出ない・本陣は 守り → 砦の守将 ／ (b) 守将を抜いた刻に制圧・踏破の窓の 1 行 ／
        # (c) 1-3 は今のまま ／ (d) 単発と V461〜V477 は今のまま。測りつき（約 1 分）: 守将の重さ・通し（組 B ／ 写し・引く ／ 続ける器具）と線・守将の候補 × 期限 14 ／ 16 の表。`--chapter1-nohero-quick` は門だけ。報告は `design/PHASE478_STAGE12_NOHERO.md`
    Godot_console.exe --path DemoApp --headless -- --chapter1-keep-smoke
        # **第479期**: 本陣を重くする版の門（`Chapter1KeepSmoke.cs`・画面なし・`ChapterRule.V479` ／ `MapStage.Stage12Ch479`）。(a) V479 の本陣の中身と重さ ／ (b) 連戦で引いた隊の行き先は引いた先のマス（`SiegeRetreatHolds`・V478 の盤では今のまま）／
        # (c) V461〜V478・単発は今のまま。測りつき（約 30 秒）: 守将 ／ 本陣の守りの候補（指示書の 10 個 ＋ 参考 9 個）× ポンの写しの隊（満タン ／ 守りを抜いた直後）と通し（組 B・引く ／ 続ける器具 × 100 seed）・線 A〜F。
        # `--chapter1-keep-quick` は門だけ。報告は `design/PHASE479_LESS_WINDOWS.md`
    Godot_console.exe --path DemoApp --headless -- --chapter1-hunter-smoke
        # **第480期**: 1-3「狩る者」の門（`Chapter1HunterSmoke.cs`・画面なし・`ChapterRule.V480` ／ `MapStage.Stage13Ch480` ／ `MapGraph.Build13F480` ／ `HeroRule.V480`）。
        # (a) 盤の形・前半の敵・勇者の重さ（HP ×8 ／ 攻 ×2.5）・期限 12・足止め 4 ターン ／ (b) 門が開いた刻の終わりに勇者・現れた刻は動かない ／ (c) 目標が替わる・野営地へ入れない・湧かない ／
        # (d) 2 歩・いちばん近い隊・足止めは戦闘が 4 ターン以上続いたときだけ・拠点へ入らない・「引き返す」なし ／ (e) 勝ち A（生還）・勝ち B（退かせた）・負け（全滅）／ (f) V479 の 1-3 の引き戻し ／
        # (g) 単発と V461〜V479 は今のまま ／ (h) 撤退の局面では手札との出し入れが閉じる。測りつき（約 3 分）: 前半・勇者の重さ・方針 a〜f × 100 seed と線・3 ターン ／ 4 ターン立てる駒・火の隊。
        # `--chapter1-hunter-quick` は門だけ（約 5 秒）・`--chapter1-hunter-sweep` は振った表だけ。合否は `CHAPTER1_HUNTER_SMOKE_COMPLETE ok=`。報告 `design/PHASE480_STAGE13_HUNTER.md`
        # **追記 4**: 門に (C)（行き先が勇者のマスの隊は勇者の番に当たっても殿）と、きっかけの候補 (イ)(ウ) の規則の検査。`--chapter1-hunter-sweep` は勇者の現れるきっかけ (ア)(イ)(ウ) の表（約 15 分）。
        # 環境変数 `HUNTER_TRACE=<候補の番号>,<方針（Home ／ Rear ／ RearDeep ／ Solo …）>,<seed>,<組 B なら 1>` を付けると 1 通しのログだけ出す。追記 4 の線（きっかけを選ぶ線）は門の合否に数えない
    Godot_console.exe --path DemoApp --headless -- --story-smoke
        # **第481期**: 台本の門（`StoryScript.Check`・画面なし・約 2 秒）。`DemoApp/story/chapter1.txt` が全部読める・話者が引ける（引けない名前の一覧）・
        # 1 行が全角 46 字以内・1 場面が 14 行以内（演出の行はまとめて 1・`?` の行はまとめて 1）・`?` の 3 つがそろっている。場面ごとの「ふつうに読んで n 秒」の見積もりも出す。
        # 合否は `STORY_SMOKE_COMPLETE ok=`。報告は `design/PHASE481_STORY_PART.md`
        # **追記 2・3**: 1 場面は 16 行以内・条件つきの行（`?生存:` ／ `?倒れた:` ／ 結果 ／ `?生還率`）は対がそろっている・どの組み合わせでも 1 行以上出る。
        # `,story-all` は条件の組み合わせごとに全部の行を出して「顔が帯・名札・スキップに重ならない」ほかを見る。3D のレイアウトの検査に `--map3d-place-trace`（名札の候補ごとの重なり）
    Godot_console.exe --path DemoApp res://Map11Main.tscn --resolution 1920x1080 -- --map3d --map-chapter=7 [--map-chapter-play=7 --map-chapter-stop=1|2] "--map11-capture=<置き場>/s.png,story-all"
        # **第481期**: 会話の場面を 1 回の起動で順に撮って確かめる（`Map11Main.Story.cs`）。いまの盤に当たる場面（1-1 ＝ 場面 0・1 ／ 1-2 ＝ 場面 2 ／ 1-3 ＝ 場面 3）を
        # 題の帯・左が話す・右が話す・内心・影 ＋ 暗転 ＋ 締めの帯 の順に撮り、全部の行で「本文は 2 行まで・帯からはみ出さない・立ち絵が帯と名札に重ならない・話す側だけが明るい」を見る。
        # 2560×1080 は `--resolution 2560x1080`。3 盤 × 2 画面をまとめて回すのは `DemoApp/.tmp/p481/story_all.sh <置き場>`。合否は `STORY_SCENES_COMPLETE ok=`
    Godot_console.exe --path DemoApp --headless res://Map11Main.tscn -- --form-hint-smoke
        # **第483期**: 得・損の光の門（`Map11Main.FormShots.cs`・頭なし・約 2 秒）。全 52 枚を手札に入れ、60 通りの並びで「手札 → 各席」「席 → ほかの席」を本当に置いて、
        # 光の答え（`Map11FormHints`）と、会戦の台と同じ読み方の線（`Map11Relations.Of`）を比べる。関係の表（`FORM_HINT_RULE`）も吐く。合否は `FORM_HINT_SMOKE_COMPLETE ok=`。
    Godot_console.exe --path DemoApp res://Map11Main.tscn --resolution 1920x1080 -- --map3d --map-chapter=7 [--map-chapter-play=7 --map-chapter-stop=1|2] "--map11-capture=<置き場（絶対パス）>/f.png,form-all"
        # **第483期**: 編成の札の場面の検査（本物のクリック・自分で終わる）。1-1 ＝ 始め・置く・駒を選んだ（光）・引いて離す・置いた後（線とひとこと）・入れ替える・外す・駒の札・既定の組み方・作戦中の拠点 ／
        # 1-2 ＝ 金の札・呼ぶ・強化・レリック・作戦中の中間拠点 ／ 1-3 ＝ 手札 25 枚。写しごとに置き方（盤の隠れ 50% まで・下 1／3・重なり）。合否は `FORM_SCENES_COMPLETE ok=`。3 盤 × 2 画面は `DemoApp/.tmp/p483/form_all.sh <置き場>`。
        # `,form-ops`（`--map-chapter-play=7 --map-chapter-stop=1` と使う）は操作の門: 外す・置く・入れ替える・呼ぶ・強化・レリックを、新しい札と今の 2D の口で 1 通しずつ行い隊と金を比べる（`FORM_OPS_COMPLETE ok=`）。
        # `,form-swap` は測りの口（損の線がいちばん少ない並べ替えと、今の並びの勝ち目 20 回）。`,form-old` ／ `,form-old-mid` は今の編成画面の写し（`--form-old` と使う）。`--map3d-layout-smoke` に「編成の札」の 2 場面を足した。
        # 今の編成画面に戻す口は `--form-old`。報告は `design/PHASE483_FORMATION.md`
    Godot_console.exe --path DemoApp --headless res://Map11Main.tscn -- --form-relation-smoke
        # **第484期**: 関係の門（`Map11Main.FormShots.cs`・頭なし・約 2 秒・第483期の `--form-hint-smoke` はこの門の別名）。
        # (a) 52 体の持つ特性がどれも `Map11Carry` の 線を出す ／ 運ばれたものを使う ／ 列で変わる ／ 席に関係しない（か `Map11Relations.Unresolved`）に分けてある——**分けていない特性を駒に付けると落ちる**
        # (b) 線を出す札と運ぶものの表の鍵が同じ・矢印の語は全角 6 字以内・「使う特性」に持ち主がいる・呪いを隣へ運ぶ駒の隣の「呪いを使う駒」に印 (c) 52 体 × 60 通りの並びで、置く前に見せる矢印 ＝ 本当に置いた後の台の線。
        # 表（`FORM_RELATION_LINE` ／ `_USE` ／ `_ROW`）も吐く。合否は `FORM_RELATION_SMOKE_COMPLETE ok=`。場面 `,form-all` は第484期に 4 列・矢印・「活きる」・呼ぶカード・並び替えに直した（3 盤 × 2 画面は `DemoApp/.tmp/p484/form_all.sh <置き場>`）。報告は `design/PHASE484_FORMATION2.md`
        # **第484期 追記 1**: (d) 要約の文 `DemoApp/story/unit_lines.txt`（`駒の id｜マイナス｜プラス`・1 行は全角 24 字まで）が読める・知らない id ／ 2 度書き ／ 長い行が無い、も同じ門が見る。場面 `,form-all` は 盤の隠れ 45% まで・駒の札の「くわしく」・立ち絵の顔が切れていない・呼ぶカードは腰から上 を見る。
    Godot_console.exe --path DemoApp res://Map11Main.tscn --resolution 1920x1080 -- --map3d --map-chapter=7 "--map11-capture=<絶対パス>/portrait_check.png,form-portraits"
        # **第484期 追記 4**: 編成の札は 押す ＝ 選ぶだけ・動かす ＝ ドラッグだけ——`,form-ops` は札の側をドラッグで動かし、「押す → 押す（何も動かない）」の行を持つ。
        # **第484期 追記 2**: 1 章で使う 35 体の 駒の札の立ち絵 ／ 呼ぶカード を 1 枚に並べる（置き場は `design/phase484/portrait_check.png`）。顔の四角が切れた駒・要約のプラスが 2 段に入らない駒を数える。合否は `FORM_PORTRAITS_COMPLETE ok=`。
    Godot_console.exe --path DemoApp --headless -- --unit-text-export[=<書き出し先>]
        # **第484期 追記 1**: 1 章で使う 35 体（遊ぶ 1 章の加入の表）の id・名前・二つ名・軸・マイナス ／ プラスの全文・今出る 1 行 を `design/phase484/unit_text_35.md` に表で書く（要約の下書きの元・約 2 秒）。合否は `UNIT_TEXT_EXPORT_COMPLETE ok=`。
    Godot_console.exe --path DemoApp res://Map11Main.tscn -- --map3d --story --map-chapter=7 "--map3d-play=split|p1|hb1,<写しの置き場>"
        # **第481期**: 遊ぶ口に `--story` を付けると会話の場面を出す（既定は飛ばす）。会話はふつうに読む速さで自動で送り、勝ったら結果のボタンを押して
        # 次の場面まで見てから終わる（`MAP3D_PLAY_COMPLETE … story_after=`）。場面ごとの秒数は `STORY_DONE 場面 n … 秒` の行。`--no-story` は遊ぶ起動でも必ず飛ばす
    Godot_console.exe --path DemoApp res://Map11Main.tscn -- --map3d --chapter1-rule=V480 "--map-chapter-from=<1-3 の始めの写し>" "--map11-capture=<置き場>/h.png,m3d-h-all"
        # **第480期**: 3D の 1-3「狩る者」の場面を 1 回の起動で順に撮って確かめる（`Map11Main.HunterShots.cs`・14 枚: 始め → 門が開く直前 → 登場（落雷・扉・歩み出る・帯・セリフ 2 行・目標）→
        # 追われている → 殿の会戦の台 → 殿の結果の帯 → 結果の窓）。盤は器具が進め、登場の演出だけは画面の本物の流れ。合否は `MAP3D_HUNTER_SCENES_COMPLETE ok=`（`MAP3D_HUNTER_CHECK ○／×` の行）。
        # 絵の口 `,m3d-at:<x>:<z>` は視点を盤の座標へ寄せただけの絵（地形の確かめ）。`--headless` は付けない・`--quit-after` も付けない
    Godot_console.exe --path DemoApp res://Map11Main.tscn -- --map3d --chapter1-rule=V480 "--map-chapter-from=<1-3 の始めの写し>" "--map3d-play=ha|hb1|hb2|hb3|hc,<写しの置き場>"
        # **第480期**: 3D の 1-3「狩る者」を本物のクリックで通す口（ha ＝ 全員まっすぐ帰る ／ hb1 ＝ 硬い 1 枚の殿 ／ hb2 ＝ 弱い 1 枚の殿 ／ hb3 ＝ 3 枚の殿 ／ hc ＝ 隊を順に当てる）。
        # **追記 4**: `hr` ＝ 殿を 1 隊（留守番の隊をそのまま）。殿の隊は勇者の駒に触れて「殿に出す」を押す（間合いは数えない）。
        # 殿の隊を作る所と金を使う所だけ器具の口。登場の演出の節目ごとに 1 枚撮る。`MAP3D_PLAY_HUNTER` の行（現れた刻・隊の札の印・会戦の台の印・終わり方）と `MAP3D_PLAY_COMPLETE`。約 3〜5 分
    Godot_console.exe --path DemoApp res://Map11Main.tscn -- --map3d --chapter1-rule=V479 --map-chapter=7 "--map3d-play=p1|p2|p3,<写しの置き場>" ["--map3d-end-shot=<置き場>"]
        # 第479期の続き: `p1r|p2r|p3r` は勝ち目の印を読む遊び方（劣勢なら引き返す ／ 引いて待つ・期限の 3 刻前からは戦う）。`MAP3D_PLAY decline`・`back-hint` の行と `declines=`。
        # **第479期**: 遊ぶ口の `MAP3D_PLAY_COMPLETE` の行に `covers=`（時計を止めて盤を隠す窓の数・頭の札と結果は数えない）・`sides=`（横の札）・`says=`（セリフ）・`rest_clicks=`（隊の札の上の「休む」）。
        # `--map3d-end-shot=` は 3D の作戦マップから来た戦闘の終わりの札を、勝ち ／ 負け 1 枚ずつ写す。セリフは `MAP3D_SAY` の行。`--map3d-layout-smoke` は 引いた視点 ／ セリフ ／ 横の札 の 3 場面を足した
    Godot_console.exe --path DemoApp res://Map11Main.tscn -- --map3d --chapter1-rule=V477 --map-chapter=7 "--map3d-play=p1|p2|p3,<写しの置き場>"
        # **第477期**: 3D の 1-2 を本物のクリックで通す口（p1 ＝ 中＋北 ／ p2 ＝ 中＋南 ／ p3 ＝ 北＋南・1-1 は器具が通す）。`MAP3D_PLAY_COMPLETE` の行。p3 は 5 刻目で止まる不具合が残っている（報告 §13-3）
    Godot.exe --path DemoApp res://Map11Main.tscn -- --map3d "--map3d-play=north|south|split,<写しの置き場>"
        # **第476期**: 3D の 1 章の 1-1 を本物のクリック（駒 → マス → 「1 刻」→ 窓の「戦う」）で制圧まで通し、場面ごとに写しを撮る（`Map11Main.Map3DPlay.cs`・戦闘は早回し）。合否は `MAP3D_PLAY_COMPLETE` の行。
        # `split` の「2 枚呼んで第2隊へ」だけは器具の口。写しの口に `,m3d-south`（南の道を進む場面）を足し、`--map3d-layout-smoke` は 4 場面（＋ 南の道）・`,m3d-click` は本陣の台と「敵部隊」も押す
    Godot_console.exe --path DemoApp --headless -- --map11-phase176
        # **第176期 Phase 0**: Q0-1〜Q0-5（`PortalOn = false` が第175期の 18 量と一致するか ／
        # 重なりと同点の割り方 ／ 湧いた部隊を満タンで作る口 ／ 方針の手順 ／ 走行時間）。約 1 秒
    Godot_console.exe --path DemoApp --headless -- --map11-portal[=N[,起点]]
        # **第176期 段1**: 敵の拠点（`Map11Portal.cs`）。**湧きの間隔 S（2/3/4/6）× 方針 7 つ** ×
        # seed N（既定 800）＋ `PortalOn = false` の対照 ＋ **湧き 0（S = 9999）の点**。約 11 秒。
        # **画面を1つも作らない**（`Map11Time` の方針に `Seize` 系を足しただけで、器具は1本のまま）。
        # **完全一致か `=` 付きだけ**を受ける（`--map11-portal-scan` は別物・R231）
    Godot_console.exe --path DemoApp --headless -- --map11-portal-scan
        # **第176期 §6-3**: 湧きの間隔を 1 刻みで掃引する診断（**線には使わない**）。
        # 参考方針が **S = 3 と 6（制圧T 3.0 の倍数）で凹む**のを見るためだけの表。約 25 秒
    Godot_console.exe --path DemoApp --headless -- --map11-portal-seed[=本数]
        # **第177期 自己検査 (c)**: 「制圧 → ワープ → 第2拠点で組み直し → 勝利」の4つが
        # 全部立つ seed を**頭なしで探す**（既定 64 本・約 20 秒）。方針は `Map11Smoke.Orders` で、
        # **画面の通し（`--map11-portal-smoke`）とまったく同じ1本**を通る（R259）。
        # **`--map11-portal` より先に見る**——札を増やすたびに前後関係を確かめること（R231）
    Godot_console.exe --path DemoApp --headless --quit-after 60000 res://Map11Main.tscn -- --map11-flow-smoke
        # 画面とシーン遷移を通して1マップを最後まで（戦闘の再生も本物を通る）。**数字を作る道具ではない**。
        # **合否は `MAP11_FLOW_SMOKE_COMPLETE` の有無で読む**——終了コードは 0 にならない
        # （`RunFinalizers` の Fatal error。**第169期から同じ**で、第170期が入れたものではない）
    Godot_console.exe --path DemoApp --headless -- --map11-phase171
        # **第171期 Phase 0**: Q0-1〜Q0-5 ＋ **自己検査 (c)**（帳簿の数 ＝ 台本の封じイベントの数）。
        # `Traits.cs` / `BattleEngine.cs` を走査し、手書きの `Map11Relations.Rules` と
        # `BoardRuleTags` に抜けがあれば**名指しで落ちる**（R260）。戦闘は 240 戦
    Godot_console.exe --path DemoApp --headless -- --map11-phase172
        # **第172期 Phase 0**: Q0-1〜Q0-6 ＋ 自己検査 (d)（組み直しの規則が破れないこと）。
        # 控えの駒 7 枚を**規則で選び直して**表にし、手書きの
        # `Map11Relations.Rules` の**意味の1行・得／損の印・説明文に出る語**に欠けがあれば
        # **名指しで落ちる**（R260）。
        # **関係の門は 52 枚（`UnitCatalog.All`）**で、第171期の「このマップに出る札」より広い
    Godot_console.exe --path DemoApp --headless -- --map11-phase173
        # **第173期 Phase 0**: Q0-1（`Unresolved` を (a) 席から引けない ／ (b) 条件が席の外 に仕分ける）
        # Q0-2（得／損／両方 の内訳）／**Q0-3（線の1語と説明文の語を 52 枚の全保持者に当てる）**／
        # Q0-4（敵 18 体の説明文）／Q0-5（文字列を変えても門が動かないこと）＋
        # **自己検査 (d)（拠点へ戻す規則）と (e)（ボルグをリィカの隣に置くと損の点線が 2 本出る）**
    Godot_console.exe --path DemoApp --headless --quit-after 60000 res://Map11Main.tscn -- --map11-flow-smoke --map11-reform-smoke
        # **第172期 自己検査 (c)**: **1 回組み直してから**通す（席／隊どうし／控えの 3 操作を1回ずつ）。
        # 合否は `MAP11_FLOW_SMOKE_COMPLETE` の有無（終了コードは第169期から 0 にならない）
    Godot_console.exe --path DemoApp --headless --quit-after 60000 res://Map11Main.tscn -- --map11-flow-smoke --map11-recall-smoke
        # **第173期 自己検査 (d)**: **道へ出した隊を拠点へ戻し、組み直してから**通す。
        # 合否は `MAP11_RECALL_SMOKE`（4 つとも True）と `MAP11_FLOW_SMOKE_COMPLETE` の有無
    Godot_console.exe --path DemoApp --headless --quit-after 240000 res://Map11Main.tscn -- --map11-portal-smoke
        # **第177期 自己検査 (c)**: **制圧 → ワープ → 第2拠点で組み直し → 勝利**を通す（seed 20 固定）。
        # 合否は `MAP11_PORTAL_SMOKE_COMPLETE ok=True`。
        # **方針はわざと「湧きが 1 部隊出るまで道の奥で待つ」**——そうしないと
        # **制圧した瞬間に盤上の敵が 0 になって勝ってしまい**、ワープを1度も通せない（R280）
    Godot_console.exe --path DemoApp --headless --quit-after 240000 res://Map11Main.tscn -- --map11-draft-smoke
        # **第177期 自己検査 (d)**: **空の手札から3隊を組んで出撃する**（15 枚を1枚ずつ3隊へ回す）。
        # **既定の3隊とは別の編成になる**のが要点。合否は `MAP11_DRAFT_SMOKE_COMPLETE ok=True`
    Godot_console.exe --path DemoApp --headless --quit-after 240000 res://Map11Main.tscn -- --map11-run-smoke
        # **第177期（ポンの2巡目を受けて足した）**: **人が押す経路**（`RunUntilEvent`）を通す。
        # **他の通しは全部 `AutoStep` という別のループ**なので、ボタンの経路には門が1つも無かった（R283）。
        # 見るのは1つだけ——**終わっているのに結果画面が出ていない状態を作らないこと**。
        # 合否は `MAP11_RUN_SMOKE_COMPLETE ok=True`
    Godot_console.exe --path DemoApp --resolution 1440x900 res://Map11Main.tscn -- --map-layout-smoke [--map-stage=1-2] [--map-layout-capture=<ディレクトリ>]
        # 編成／作戦の切替。実際のマウス入力で手札→5席→出撃→行き先→時計→組み直し→再プレイを確認。
        # 編成・HP・命令の保持、道の上では編成不可、敵の詳細、長い結果のスクロールと固定ボタンも検査。
        # 1-aの顔の札：前1の交換・空席・戦死後の代表、枚数・HP帯、画像なしの頭文字、敵の波印、接敵・結果での共用も確認。
        # 保存先の 00-faces.png は既存立ち絵の切り出し一覧、05b-encounter.png は接敵ダイアログ。
        # `MAP_LAYOUT_SMOKE_COMPLETE stage=... ok=True` が門。1-1 / 1-2 と --resolution 1280x720 で確認する。
    Godot_console.exe --path DemoApp --headless res://Map11Main.tscn -- --map-guide-smoke [--map-stage=1-2]
        # 作戦マップの操作案内。手札→席→余り→出撃→隊→行き先→▶・確認から組み直す・出来事・停止。
        # `MAP_GUIDE_SMOKE_COMPLETE stage=... ok=True` が門。画面保存は --headless を外して
        # --map-guide-capture=<ディレクトリ> を付ける。1-1 と 1-2 を別々に確認する。
    Godot_console.exe --path DemoApp --headless --quit-after 120000 -- --demo-autoplay --demo-quit --demo-fast --demo-preset=<行名の部分一致> --demo-stage=<0始まり> --demo-seed=<n>
        # 単発の戦闘を頭なしで最後まで再生する。**合否は `DEMO_SMOKE_COMPLETE` の行で読む**（終了コードではない）。
        # **第178期に計数を2つ足した**——`attackPlays`（`Attack` の絵を流した回数）と
        # `maxRun`（**同じ駒が `TurnStart` を挟まずに連続で振った最大回数**）。**表示専用**で、
        # 連撃（ウツ）が1発ずつ別の絵・別の音になっていることの確認に使う
    Godot_console.exe --path DemoApp --headless --quit-after 120000 -- --demo-autoplay --demo-quit --demo-fast --demo-preset=<行名> --demo-stage=<n> --demo-seed=<n> --demo-shape=p2 [--demo-p2-front=<駒Id>]
    Godot_console.exe --path DemoApp --headless --quit-after 120000 -- --demo-autoplay --demo-quit --demo-fast --demo-setup-shape=p2 --demo-preset=<行名> --demo-stage=<n> --demo-seed=<n>
        # **第201期**: 編成画面の陣形の切り替え（ボタンと同じ `SetShape`）を通して出撃する。`DEMO_SHAPE ... source=setup` の行に並びが出る
        # **第200期**: 組んだ X 字の編成をパターン2（D ＝ 前1 の駒か指定の駒・残りを X 字の席の順で A・C・E・B）に詰め替えて出撃する。
        # **再生の確認用**（編成画面は X 字の5枠のまま）。`DEMO_SHAPE` の行に並びが出る。本体は `Main.Shape.cs`
    Godot_console.exe --path DemoApp --headless --quit-after 120000 -- --demo-autoplay --demo-quit --demo-fast --demo-enemy-p3 --demo-preset=<行名> --demo-stage=2|4 --demo-seed=<n>
        # **第203期**: 第三波・第五波を敵のパターン3の写しで始める（`DEMO_ENEMY_SHAPE` の行に並びが出る）。写しの無い波では元の波のまま
    Godot.exe --path DemoApp --quit-after 900 -- "--demo-setup-capture=out.png[,<席>]"
        # **編成画面**の絵を1枚撮る（第172期 部B の見た目の確認だけ）。席を渡すとその駒を選んだ絵
    Godot_console.exe --path DemoApp --headless -- --map11-artgap
        # **第171期 部C**: 演出の穴の棚卸し（**手書き 0 行**）。240 戦の台本の実数 ＋
        # `Main.cs` の `case BattleEventKind.X:` の走査から、駒 × 出来事 × 絵の表を作る
    Godot.exe --path DemoApp --quit-after 400 res://Map11Main.tscn -- "--map11-capture=out.png[,detail|encounter|pick|reform]"
        # 画面の当たりを1枚撮る（見た目の確認だけ）。`pick` は**図の札を1枚選んだ絵**、
        # `reform` は**組み直し中（札をつまんで控えの駒が見えている）の絵**

`BattleSim` の表に戻る。

作戦マップ追記の確認（`design/MAP_SCREEN_ADDENDUM_IMPLEMENTATION.md`）:

    Godot_console.exe --path DemoApp --headless res://Map11Main.tscn -- --map-addendum-smoke --map-stage=1-2
        # 経路のホバー・敵の顔・中間拠点・無料の候補・稼ぎの表示。1-1 は --map-stage を省略。
        # 絵も保存: --headless を外して --map-addendum-capture=<保存先> を追加。
    Godot_console.exe --path DemoApp --headless res://RuleChainCheck.tscn
        # 黄・緑の鎖: 複数保持者、停止、2倍速、移動、死亡、蘇生、再戦。
        # 絵も保存: --headless を外して --capture-dir=<保存先> を追加。

    dotnet run --project BattleSim -c Release 0 gust scan probe  # **第152期 段0**: 埋め草の強さを掃引して台を帯（40〜95%）へ戻す
    dotnet run --project BattleSim -c Release 0 sweep [上限秒] [絞り込み]  # **全診断の exit 検査**（第141期・本体は `Sweep.cs`）。この表を自分で読んで引数の穴の無い本を子プロセスで回す。引数なしは `full`（規約 (G17)）
    dotnet run --project BattleSim -c Release 0 sweep full      # 第278期 全量（指紋照合あり・直列）。鍵が動かなかった本は走らせず前回の結果を `（照合）` で返す。**第280期から「全量」は現役網（`SweepDiag.Active`・57 本）**——ほかは凍結庫。作法は「日中は fast・full は夜間（`sweep nightly`）」
    dotnet run --project BattleSim -c Release 0 sweep fast      # 第278期 主判定系の系統だけ（`SweepDiag.FastFamilies`: compare ／ dump ／ audit ／ derive ／ spread ／ chain ／ cross ／ checkup ／ checkwave ／ bosswave ／ relic・58 本 → 第280期から現役網のうち 22 本）。**期中の判定用**
    dotnet run --project BattleSim -c Release 0 sweep full nocache   # 第278期 指紋照合を使わず全部走らせる（キャッシュ `.sweep/cache.tsv` は更新する）。`j=N`（または環境変数 SWEEP_JOBS）で並列（**早見用・上限の判定が直列と揃わない**。既定は `j=1` の直列）
    dotnet run --project BattleSim -c Release 0 sweep check     # 第278期 自己検査（鍵の作り方: 同じ入力で同じ鍵・BattleCore 1文字で全本・器具1本で辿る系統だけ・design で読む本だけ・振り分け1行で生ソースを読む本だけ）。子プロセス0本
    dotnet run --project BattleSim -c Release 0 sweep list      # 走らせる一覧だけ（戦闘0回・子プロセス0本）
    dotnet run --project BattleSim -c Release 0 sweep frozen    # 第279期 凍結庫の一覧と封印（`design/SWEEP_FREEZER.md`・子プロセス0本）。凍結 70 本 ／ audit が正の生成器 2 本（layout ／ reseat）／ 煙試験に置き換えた relic 5 本は sweep の一覧から外れる。既定の上限は 150 秒・`roster audit` は 600 秒・**上限は異常に数える**
    dotnet run --project BattleSim -c Release 0 sweep seal [上限秒] [j=N] [群か絞り込み]   # 第279期 凍結した本を上限つきで完走させ、出力の指紋を `design/freezer/seals.tsv` に封印する（完走した出力は `design/freezer/out/`）
    dotnet run --project BattleSim -c Release 0 sweep thaw <絞り込み> [上限秒]  # 第279期 解凍: 凍結した本を走らせて封印と照合（既定の上限 7200 秒・出力は `.sweep/thaw/`）。不一致なら git bisect で原因のコミットを探す
    dotnet run --project BattleSim -c Release 0 sweep roster    # 第280期 現役網の台帳（本・層 a ／ b・所要・理由）と検算を markdown で出す（`design/SWEEP_ROSTER.md` に貼る・子プロセス0本）。一覧の本体は `SweepDiag.Active`
    dotnet run --project BattleSim -c Release 0 sweep nightly   # 第280期 夜間の full: 現役網・指紋照合なし・直列。前回の指紋と比べた朝のサマリを `.sweep/nightly/<日付>.md` に書く（指紋の差分の本の名・異常終了 ／ 打ち切りの本数・所要・前回との差・末尾に `<!-- nightly minutes=… -->`）。無人で回すのは `tools/sweep_nightly.ps1`（DemoApp の門も足す・手順は design/SWEEP_NIGHTLY.md）
