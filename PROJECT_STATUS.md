# game-set-automation-lab 現在の状況

最終更新 2026-12-22

## 現在地と次の一手

Milestone 3は [PR #4](https://github.com/daiki-vivienne/game-set-automation-lab/pull/4) で完了。Milestone 4は通常攻撃の基本ケースまで実装・検証済み。次は、右向きのプレイヤーが右隣以外の敵を攻撃しても敵のHPが減らないことを確認するEditModeテストを検討する。攻撃入力の設計相談は後続。

## 実装済みと設計上の前提

- 固定マップの壁・床を表示し、WASDで移動できる。Coreが地形判定と状態更新を担い、Unity側が入力と表示を担う。移動入力は `GameState.Move` に直接渡す。攻撃入力の設計時に移動と攻撃の共通の入口を検討する。
- `GameState.Attack` は右向きのときに右隣の敵へダメージを与え、`Enemy` がHPを更新する。EditModeで `(2, 1)` から `(3, 1)` の敵を攻撃し、HPが3から2になることを確認済み。初期HP 3とダメージ1は検証用の仮値。

## 最新の確認結果

- **ローカル（Day53、2026-12-21、Rider）**。攻撃テスト単体1件、`GameStateTests` 10件、EditMode全体16件、PlayMode全体2件が成功。EditMode・PlayMode全体の失敗は各0件。スキップ数は報告なし。
- **CI（Day53のPush、2026-12-22 JST、`ba33cc8`）**。EditMode 16件・PlayMode 2件が成功。失敗・スキップは各モードとも0件。PlayModeの対象は右移動と壁停止。[Unity Tests #35](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/50858833621)

## Gitと未確認事項

- `feature/milestone-4-combat` は `ba33cc8` までPush済み。通常攻撃とテストは `220f836` に保存し、`origin/main` のPR #5（`b0a58c2`）は `37ab88d` で取り込み済み。[PR #5](https://github.com/daiki-vivienne/game-set-automation-lab/pull/5)
- 右以外への攻撃、空振り、攻撃によるターン消費は未検証。外部forkからのPRでUnityジョブをスキップする設定は実イベントで未検証。[Workflow](.github/workflows/editmode-tests.yml)

- 未追跡の `SceneTemplateSettings.json` の管理方針は未決定。右移動以外の方向のPlayMode自動確認は未実施。

## 参照先

- [仕様・設計資料](https://drive.google.com/drive/folders/1JPWF1LwqBv_yED0qeqgQlT1r14COcE1Q)・[制作ログ](https://drive.google.com/drive/folders/18TJtEXtzkT8-hLh6TFMAtqBlVua3gk5F)・[整理前の記録（Git履歴）](https://github.com/daiki-vivienne/game-set-automation-lab/blob/ba33cc8cdbf7bbe739de173fa72115b7c592816c/PROJECT_STATUS.md)
