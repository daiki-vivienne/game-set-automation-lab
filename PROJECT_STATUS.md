# game-set-automation-lab 現在の状況

最終更新 2026-12-23

## 現在地と次の一手

Milestone 3は [PR #4](https://github.com/daiki-vivienne/game-set-automation-lab/pull/4) で完了。Milestone 4は右向きの通常攻撃と、攻撃範囲外の敵にダメージを与えないことの実装・検証まで完了。次は攻撃方向の拡張に向けた仕様確認とテスト設計を行う。

## 実装済みと設計上の前提

- 固定マップの壁・床を表示し、WASDで移動できる。Coreが地形判定と状態更新を担い、Unity側が入力と表示を担う。移動入力は `GameState.Move` に直接渡す。攻撃入力の設計時に移動と攻撃の共通の入口を検討する。
- `GameState.Attack` は右向きのときに右隣の敵へダメージを与え、`Enemy` がHPを更新する。EditModeで `(2, 1)` から `(3, 1)` の敵を攻撃し、HPが3から2になり、右斜め上 `(3, 2)`、左隣 `(1, 1)`、右2マス `(4, 1)` ではHPが3のままであることを確認済み。初期HP 3とダメージ1は検証用の仮値。

## 最新の確認結果

- **ローカル（Day54、2026-12-22、Rider、実行報告）**。`GameStateTests` 13件、EditMode全体19件、PlayMode全体2件が成功。失敗・スキップ数の内訳は報告なし。
- **CI（Push、2026-12-23 JST）**。戦闘ブランチ `895097e` はEditMode 16件・PlayMode 2件、`main` のPR #6マージ `4d2ab01` はEditMode 15件・PlayMode 2件が成功。両実行とも各モードの失敗・スキップは0件。PlayModeの対象は右移動と壁停止。Day54の追加3件のCIは未実行。[戦闘ブランチのCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/51092595808)・[mainのCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/51090157852)

## Gitと未確認事項

- `feature/milestone-4-combat` は `895097e` までPush済み。通常攻撃と右隣のテストは `220f836` に保存済み。追加3件のテストはローカル検証済み。PR #6の文書整理ルールは `a17bd58` で取り込み済み。`ProjectSettings/SceneTemplateSettings.json` はGit管理済み。[PR #6](https://github.com/daiki-vivienne/game-set-automation-lab/pull/6)
- 右以外を向いた攻撃、敵がいない場合の空振り、攻撃によるターン消費は未検証。外部forkからのPRでUnityジョブをスキップする設定は実イベントで未検証。[Workflow](.github/workflows/editmode-tests.yml)
- 右移動以外の方向のPlayMode自動確認は未実施。

## 参照先

- [仕様・設計資料](https://drive.google.com/drive/folders/1JPWF1LwqBv_yED0qeqgQlT1r14COcE1Q)・[制作ログ](https://drive.google.com/drive/folders/18TJtEXtzkT8-hLh6TFMAtqBlVua3gk5F)・[整理前の記録（Git履歴）](https://github.com/daiki-vivienne/game-set-automation-lab/blob/ba33cc8cdbf7bbe739de173fa72115b7c592816c/PROJECT_STATUS.md)
