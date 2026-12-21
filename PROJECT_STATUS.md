# game-set-automation-lab 現在の状況

最終更新 2026-12-21

## 現在地と次の一手

Milestone 3「Unityへ表示する動く骨組み」はPR #4をmainに通常マージして完了。マージコミット `b930ce6` のmainのCIでPlayMode 2件・EditMode 15件がすべて成功した。戦闘用の `feature/milestone-4-combat` を同コミットから作成した。[PR #4](https://github.com/daiki-vivienne/game-set-automation-lab/pull/4)・[mainのCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/49815387772)

Milestone 4は `feature/milestone-4-combat` で進行中。右向きのプレイヤーが右隣の敵を通常攻撃するとHPが減るケースを、CoreのEditModeテストで確認した。

次は、ステージ済みの戦闘機能とテストをコミットし、最新の `main` を戦闘ブランチに取り込む。

## 実装済みと設計上の前提

- **Core**（`Assets/_Project/Core`）の `GameState.Move(direction, map)` は、入力方向を向き、歩ける場合にだけ位置を更新してターンを1増やす。壁・地図外への入力や `ChangeFacing` では位置とターン数を維持する。地形判定は `FixedMap`、状態の更新は `GameState` が担当する。既存のコンストラクターと初期状態テストを維持して移動を追加できるよう、呼び出し側で用意した同じ地図を移動時に渡す設計を採用した。[TECH_ARCHITECTURE §4.2](https://drive.google.com/file/d/10wfhZBM1yn0YHzlrLL0v2yc-4tp5_Ab0/view?usp=drivesdk)
- **移動結果**。`Move` は、移動できたときに `ActorMoved` を作って返し、壁や地図外で止まったときは `null` を返す。成功時は、座標を更新する前に控えた移動元と、地形判定を通った移動先のX・Yを `ActorMoved` に持たせる。[TECH_ARCHITECTURE §5–6](https://drive.google.com/file/d/10wfhZBM1yn0YHzlrLL0v2yc-4tp5_Ab0/view?usp=drivesdk)
- **座標と地形**は左下が原点で、右へX、上へYが増える。文字地図は上から保存するため、`FixedMap` は範囲内か確認してから `Height - 1 - y` で行を選ぶ。`IsWalkable` は床で `true`、壁と地図外で `false` を返す。複数マスの表示でこの判定を使う場合は、対象座標が地図内であることを確認する。
- **Unity表示と入力**（`Assets/_Project/Presentation`）はCoreを参照し、CoreはUnityに依存しない。`WallPositionPreview` は `Start()` で `FixedMap` を1つ作り、各マスの `IsWalkable` の結果に応じて壁と青い床を地図と同じX・Y、Z=0に表示する。`PlayerPositionPreview` は `Start()` で `GameState` を初期化する。W・A・S・Dを押した瞬間に `GameState.Move` を呼び、更新後の `GameState.X` と `Y` を `transform.position` に反映する。表示のZは `-0.5f`、箱のScaleはシーンで `(0.5, 0.5, 0.5)`。入力には `Unity.InputSystem` を使う。
- **通常攻撃**。今回の期待動作は、右向きのプレイヤーが右隣の敵を攻撃すると敵のHPが減ること。実装では `GameState.Attack` が右向きと対象の座標を判定し、`Enemy.TakeDamage` がHPを更新する。テストはプレイヤーを `(2, 1)`、敵を `(3, 1)` に置き、HPが3から2になることを確認する。初期HP 3とダメージ 1は検証用の仮値。
- **開発環境**はUnity 6.3 LTS（6000.3.24f1、Universal 3D／URP）、Rider、Unity Test Framework 1.6.0。CoreのEditModeテストは `GameStateTests` 10件（初期状態・移動・向き・移動結果・通常攻撃）、`FixedMapTest` 6件（寸法・範囲・歩行可否）。

## 最新の確認結果

Day53（2026-12-21）のRider実行報告では、`AttackRightAdjacentEnemyReducesHp` 単体で1件、`GameStateTests` で10件、EditMode全体で16件、PlayMode全体で2件が成功。EditMode全体とPlayMode全体の失敗は各0件。スキップ数は報告なし。文書更新時の再実行は未実施。

### Milestone 3までの確認記録

| 確認 | 対象と結果 |
|---|---|
| GitHub Actions（main、2026-12-16、マージ後の `b930ce6`） | PlayModeは成功2件・失敗0件・スキップ0件、EditModeは成功15件・失敗0件・スキップ0件。壁停止の出力にD入力ログ2件を確認。[mainのCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/49815387772) |
| Unity Test RunnerのPlayMode（2026-12-16） | 右移動の調査用ログ2行を削除した状態で右移動と壁停止を実行し、成功2件・失敗0件・スキップ0件。調査用の「入力確認」は0件。壁停止はD入力ログ2件が出て、2回目のDのあとも `(3, 1)` の座標チェックを通過した。 |
| GitHub Actions（Pull Request、2026-12-16、PR #4のhead `8472762`） | mainとの統合を検証するコミット `e6d5789` で、PlayModeは成功2件・失敗0件・スキップ0件、EditModeは成功15件・失敗0件・スキップ0件。壁停止はD入力ログ2件と2回目のDのあとの座標 `(3, 1)` を確認。[PRのCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/49802075972) |
| GitHub Actions（Push、2026-12-16、作業ブランチの `8472762`） | PlayModeは成功2件・失敗0件・スキップ0件、EditModeは成功15件・失敗0件・スキップ0件。[PushのCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/49802031008) |
| GitHub Actions（調査ログ削除前、2026-12-15、`2b55d0f`） | PlayMode 2件とEditMode 15件が成功。右移動では `focus=False` でも `keyboard.enabled=True`、`dPressed=True` を確認した。[調査ログ削除前のCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/49568493332) |
| GitHub Actions（比較元、2026-12-11、`43016cb`） | EditModeは15件成功。PlayModeは右移動1件が成功し、壁停止はD入力ログが出ず失敗。右移動に限って `backgroundBehavior` を一時的に `IgnoreFocus` に変更していた。[比較元のCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/48794394331) |
| GitHub Actions（比較元、2026-12-08、`cdfe526`） | EditModeは15件成功。PlayModeは2件とも失敗。右移動は `backgroundBehavior=ResetAndDisableNonBackgroundDevices`、D入力直前の `keyboard.enabled=False`、入力後の `dPressed=False`、最終Xは `2`。[比較元のCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/48069117741) |
| Unityの手動Play（Day43、2026-11-27） | 開始位置 `(2, 1)` から、元の地図ではDで `(3, 1)`、Aで `(1, 1)` の移動結果をConsoleで確認。確認用地図ではWで `(2, 2)`、Sで `(2, 0)`。同じ方向への再入力では入力ログだけが増えた。確認用の地図は元に戻し、地図のスクリプトとシーンに差分がないことを確認した。 |
| UnityのコマンドラインEditMode（Day42、2026-11-25） | Unity 6000.3.24f1を `-batchmode -nographics -runTests -testPlatform EditMode` で起動し、`Vivienne.EditModeTests.dll` の15件がすべて成功。失敗0件・スキップ0件。壁・地図外の既存テストで、1回の `Move` に対し `null` の戻り値、位置維持、向きの更新、ターン数0を確認した。 |
| Unityの手動Play（Day40、2026-11-20） | 上下の中央を床にした確認用の文字地図で、本人が同じ開始位置 `(2, 1, -0.5)` から、Wで `(2, 2, -0.5)`、Sで `(2, 0, -0.5)` へ1マス進むことと、地図外に出ないことを確認した。確認後は元の文字地図に戻し、シーンと文字地図の差分が残っていないことをGitで確認した。 |
| Coreのコンパイル（Day40、2026-11-20） | Unity付属のC#コンパイラーと.NET Standard 2.1の参照アセンブリを使い、`ActorMoved.cs` を含むCoreの4ファイルをライブラリとしてコンパイルした。終了コード0。 |
| Unityの手動Play（Day39、2026-11-19〜20） | 本人が、表示調整後も青い床と箱を見分けられることをGameビューで確認した。Dで右の床 `(3, 1, -0.5)` に移ったことはInspectorの画像で確認した。本人は次のDで右壁に対して停止し、Aでは左の床へ進んでから次のAで左壁に対して停止することも確認した。新しく再生してW・Sをそれぞれ押すと、Consoleに入力ログが出て、開始座標 `(2, 1, -0.5)` に留まった。 |
| Unityの手動Play（Day38、2026-11-19） | 本人が `SampleScene` を再生し、Dキーで `PlayerPreview` を右へ1マス移動。提示画像のInspectorで、開始位置 `(2, 1, 0)` に対して更新後の `Position` が `(3, 1, 0)` であることを確認した。Gameビューでは箱と床が重なるため、移動は座標で判定した。 |
| Unityの手動Play（Day37、2026-11-16） | 本人が `SampleScene` を再生し、DキーでConsoleに「Dキーを押した」が出ることを確認。画像にも表示あり。再生直後に出た `False` は、地図の生成時に `IsWalkable` の結果を表示する既存ログ。 |
| Unityの手動Play（Day36、2026-11-13） | 本人がGameビューで中央3マスの青い床を確認（再生中に仮プレイヤーのMesh Rendererを一時オフ）。文字地図の上段だけを `#.###` に変えると、予想どおり画面の上段左から2番目が青くなり、下段は壁のまま。上段を `#####` に戻して再生し、青い床が中央3マスだけに戻ることを確認した。 |
| Unityの手動Play（Day35、2026-11-12） | 本人がConsoleで全3段それぞれのXが0〜4と出ることを確認。中央段は `False, True, True, True, False` で `#...#` と一致。Gameビューの画像で、外周の壁と中央のプレイヤー、床表示をまだ入れていない左右の空きマスを確認した。上下の向きはDay36に確認した。 |
| Unityの手動Play（Day34、2026-11-11分） | 本人が `SampleScene` を再生し、GameビューとInspectorで `PlayerPreview` が `(2, 1, 0)`、`WallPreview` が `(4, 1, 0)` に表示されることを確認。シーン内の両スクリプト参照と対応する `.meta` のGUIDも一致。[Day34制作ログ](https://docs.google.com/document/d/19pUtebgwESrCnsTunv1FVOKEEPr782qDvYTyKHCb9uE/edit) |
| GitHub ActionsのEditMode（Day41の作業ブランチ） | 移動結果を返す処理と成功ケースを追加した `3ae4ab1` で、`Vivienne.EditModeTests.dll` が成功15件・失敗0件・スキップ0件。[Day41のCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/44900551511) |
| GitHub ActionsのEditMode（Day39のmain、2026-11-19） | 学習支援ルールを追記した `main` の `2e9b009` で、`Vivienne.EditModeTests.dll` が成功14件・失敗0件・スキップ0件。[mainのCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/44526897728) |
| GitHub ActionsのEditMode（Day40の作業ブランチ、2026-11-20） | 移動結果データの準備を保存した `8a686cc` で、`Vivienne.EditModeTests.dll` が成功14件・失敗0件・スキップ0件。[Day40のCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/44751528859) |
| GitHub ActionsのEditMode（Day39の作業ブランチ、2026-11-20） | 表示調整とWASD入力をつないだ `6042808` で、`Vivienne.EditModeTests.dll` が成功14件・失敗0件・スキップ0件。[Day39のCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/44553476769) |
| GitHub ActionsのEditMode（Day38の作業ブランチ、2026-11-19） | 右移動を追加した `10df40e` で、`Vivienne.EditModeTests.dll` が成功14件・失敗0件・スキップ0件。[Day38のCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/44353898109) |
| ローカルのEditMode（Day25、2026-10-26分） | 本人がUnity Test RunnerでCoreの14件を実行し、成功14・失敗0・スキップ0。提示画像と保存済みXMLで確認した記録。[当時の結果を含むDay33版](https://github.com/daiki-vivienne/game-set-automation-lab/blob/d9714518d0bbfedcd62eeedf69aabe4a3b382b96/PROJECT_STATUS.md) |

作業ブランチのDay43の `24a6af8` とDay42の `1ee3976` は、CIのEditModeでそれぞれ15件成功・失敗0件・スキップ0件。[Day43のCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/45847698118)・[Day42のCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/45628870465)

## Gitと保存状態

- Day52の学習ルール更新は、GitHubでPR #5の `main` への通常マージ（`b0a58c2`）を確認。手元の `main`、`origin/main`、戦闘ブランチのHEADはすべて `b930ce6` で、PR #5の変更は戦闘ブランチに未取り込み。[PR #5](https://github.com/daiki-vivienne/game-set-automation-lab/pull/5)
- 戦闘機能とテストは未コミット。`Enemy.cs`、対応する `Enemy.cs.meta`、`GameState.cs`、`GameStateTests.cs` はステージ済みで、作業ツリーと一致。ステージ済みの `Enemy.cs` に座標・HP・ダメージ処理が含まれることを確認した。`PROJECT_STATUS.md` は未ステージ。
- Day39に `AGENTS.md` の学習支援ルール1項目を `main` の `2e9b009` としてPushした。
- Unityが生成した `ProjectSettings/SceneTemplateSettings.json` は未追跡。

## 未確認・後続作業

- 右以外への攻撃、空振り、攻撃によるターン消費はDay53の検証範囲外。今回の戦闘差分のCIと、最新の `main` を取り込んだ状態での動作は未確認。

- 入力の設計はChatGPT Workと合意済み。Milestone 3ではWASDの `Direction` を `GameState.Move` に直接渡す。`MoveCommand` の導入は後続に回し、Milestone 4で攻撃入力を設計するときに移動と攻撃の共通の入口を検討する。
- PlayModeの自動確認は右移動と壁停止の2件。他方向のPlayMode自動確認は未実施。
- 作業ブランチへのPushと同一リポジトリからのPRで、EditModeとPlayModeが実行された。外部fork PRではUnityジョブをスキップする設定で、実イベントは未検証。[Workflow](.github/workflows/editmode-tests.yml)
- Day34の保存済み差分には、Unityのシーン出力とプレビュースクリプトの行末空白が残っている。

## 設計資料と過去の記録

- 開発順序と決定済みの仕様・設計・テスト方針。[ROADMAP](https://drive.google.com/file/d/1jaU-5QqbKx3NrHswDS7wCpg1-ttMNNW7/view?usp=drivesdk)・[仕様・設計資料フォルダ](https://drive.google.com/drive/folders/1JPWF1LwqBv_yED0qeqgQlT1r14COcE1Q)・[TEST_STRATEGY §16・§23](https://drive.google.com/file/d/1FCNIBfNum6iua3B7nrhqTkZYCA-alcMy/view)
- Milestone 2「最初のCI」は完了。向き変更に意図的な誤りを入れた実行で1件の失敗を検出し、復旧後に14件成功した。導入の経緯と確認内容は制作ログから追える。[Day33制作ログ](https://docs.google.com/document/d/1if7VTwKOo9Y5NqrglwYs_MqtObemm1pD_VEJb6zqOyk/edit)・[誤り検出のCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/42377597976)・[復旧後のCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/42377660368)
- 過去の制作ログ、復習資料、作業時間表。[Vivienne QA Labの記録フォルダ](https://drive.google.com/drive/folders/18TJtEXtzkT8-hLh6TFMAtqBlVua3gk5F)・[作業時間表](https://docs.google.com/spreadsheets/d/1He70CnsMwKe-eGSXBvuIYKwaueKuBBzZpusN-AjDOOc/edit)
