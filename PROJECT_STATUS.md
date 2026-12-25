# game-set-automation-lab 現在の状況

最終更新 2026-12-26

## 現在地と次の一手

Milestone 3は [PR #4](https://github.com/daiki-vivienne/game-set-automation-lab/pull/4) で完了。Milestone 4は上下左右の通常攻撃を実装し、ローカル検証済み。次の制作候補は攻撃時のターン消費。具体的な仕様・設計は次回ChatGPT Workで相談する。

## 実装済みと設計上の前提

- 固定マップの壁・床を表示し、WASDで移動できる。Coreが地形判定と状態更新を担い、Unity側が入力と表示を担う。移動入力は `GameState.Move` に直接渡す。攻撃入力の設計時に移動と攻撃の共通の入口を検討する。
- `GetNextPosition` は上下左右の1マス先を名前付きタプルで返し、`Move` と `Attack` が分解代入で受け取る。地形による移動可否と、敵の座標による攻撃命中は各処理で判定する。初期HP 3とダメージ1は検証用の仮値。

## 最新の確認結果

- **ローカル（Day55、2026-12-25、Rider実行報告）**。リファクタリング前後は各21件成功。Redで左・上・下の新規命中テスト3件が失敗し、Greenおよびレビュー指摘修正後の再実行でEditMode 22件・PlayMode 2件が成功。EditModeは四方向の命中と右向きの範囲外3件を含む。スキップ数は報告なし。
- **CI（Push、2026-12-23 JST）**。戦闘ブランチ `f9b3443` はEditMode 19件・PlayMode 2件、`main` のPR #6マージ `4d2ab01` はEditMode 15件・PlayMode 2件が成功。両実行とも各モードの失敗・スキップは0件。PlayModeの対象は右移動と壁停止。Day55差分のCIは未実行。[戦闘ブランチのCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/51114315821)・[mainのCI](https://github.com/daiki-vivienne/game-set-automation-lab/actions/runs/51090157852)

## Gitと未確認事項

- `feature/milestone-4-combat` は右向きの範囲外テストを含む `f9b3443` までPush済み。Day55の `GameState.cs` と `GameStateTests.cs`、現在地の更新は未コミット。
- 斜め方向の攻撃、敵がいない場合の空振り、攻撃によるターン消費、Unityからの攻撃入力は未検証。外部forkからのPRでUnityジョブをスキップする設定は実イベントで未検証。[Workflow](.github/workflows/editmode-tests.yml)
- 右移動以外の方向のPlayMode自動確認は未実施。

## 参照先

- [仕様・設計資料](https://drive.google.com/drive/folders/1JPWF1LwqBv_yED0qeqgQlT1r14COcE1Q)・[制作ログ](https://drive.google.com/drive/folders/18TJtEXtzkT8-hLh6TFMAtqBlVua3gk5F)・[整理前の記録（Git履歴）](https://github.com/daiki-vivienne/game-set-automation-lab/blob/ba33cc8cdbf7bbe739de173fa72115b7c592816c/PROJECT_STATUS.md)
