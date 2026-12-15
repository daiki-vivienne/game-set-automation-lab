using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class PlayerMovementPlayModeTests
{
    // Dを1回押すと、プレイヤーが右に1マス進む。
    [UnityTest]
    public IEnumerator PressingDMovesPlayerOneTileRight()
    {
        yield return SceneManager.LoadSceneAsync("SampleScene");
        // シーンを開いたあと、Start() がプレイヤーの開始位置を設定する時間を取る。
        yield return null;

        // 入力前の状態を確認し、箱が見つからない場合はその場でテストを失敗させる。
        GameObject player = GameObject.Find("PlayerPreview");
        Keyboard keyboard = null;
        // テスト後に元の入力設定へ戻せるよう、変更前の値を控える。
        InputSettings.EditorInputBehaviorInPlayMode originalInputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
        InputSettings.BackgroundBehavior originalBackgroundBehavior = InputSystem.settings.backgroundBehavior;
        Assert.That(player, Is.Not.Null);
        Assert.That(player.transform.position.x, Is.EqualTo(2f));
        Assert.That(player.transform.position.y, Is.EqualTo(1f));
        try
        {
            // GameビューにフォーカスがないCIでも、仮想キーボードのD入力が届くか検証する。
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>();
            Debug.Log($"入力確認 keyboard={keyboard.enabled}, InputSystem.setting={InputSystem.settings.backgroundBehavior}");
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
            // Unityが入力を処理して箱の位置を更新できるよう、1フレーム待つ。
            yield return null;
            Debug.Log($"入力確認 focus={Application.isFocused}, dPressed={keyboard.dKey.isPressed}");
            Assert.That(player.transform.position.x, Is.EqualTo(3f));
            Assert.That(player.transform.position.y, Is.EqualTo(1f));
        }
        finally
        {
            // 後続のテストに影響しないよう、失敗した場合も元の入力設定へ戻す。
            InputSystem.settings.backgroundBehavior = originalBackgroundBehavior;
            InputSystem.settings.editorInputBehaviorInPlayMode = originalInputBehavior;
            // 座標の確認で失敗しても、テスト用に追加したキーボードを片づける。
            if (keyboard != null)
            {
                InputSystem.RemoveDevice(keyboard);
            }
        }
    }

    // 右の壁に向けてDを押すと、プレイヤーは壁の手前に留まる。
    [UnityTest]
    public IEnumerator PressingDTowardRightWallKeepsPlayerInPlace()
    {
        yield return SceneManager.LoadSceneAsync("SampleScene");
        // シーンを開いたあと、Start() がプレイヤーの開始位置を設定する時間を取る。
        yield return null;

        // 入力前の状態を確認し、箱が見つからない場合はその場でテストを失敗させる。
        GameObject player = GameObject.Find("PlayerPreview");
        Assert.That(player, Is.Not.Null);
        Assert.That(player.transform.position.x, Is.EqualTo(2f));
        Assert.That(player.transform.position.y, Is.EqualTo(1f));
        Keyboard keyboard = null;
        // テスト後に元の入力設定へ戻せるよう、変更前の値を控える。
        InputSettings.EditorInputBehaviorInPlayMode originalInputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
        InputSettings.BackgroundBehavior originalBackgroundBehavior = InputSystem.settings.backgroundBehavior;
        try
        {
            // GameビューにフォーカスがないCIでも、仮想キーボードのD入力が届くか検証する。
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>();
            // 座標だけでは2回目の入力が届かなくても合格するため、Dを押すたびにログを1件期待する。
            LogAssert.Expect(LogType.Log, "Dキーを押した");
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
            // Unityが入力を処理して箱の位置を更新できるよう、1フレーム待つ。
            yield return null;
            Assert.That(player.transform.position.x, Is.EqualTo(3f));
            Assert.That(player.transform.position.y, Is.EqualTo(1f));

            // 一度Dを離して、次のDを押した瞬間として認識させる。
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;

            LogAssert.Expect(LogType.Log, "Dキーを押した");
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
            yield return null;
            Assert.That(player.transform.position.x, Is.EqualTo(3f));
            Assert.That(player.transform.position.y, Is.EqualTo(1f));
        }
        finally
        {
            // 後続のテストに影響しないよう、失敗した場合も元の入力設定へ戻す。
            InputSystem.settings.backgroundBehavior = originalBackgroundBehavior;
            InputSystem.settings.editorInputBehaviorInPlayMode = originalInputBehavior;
            // 座標の確認で失敗しても、テスト用に追加したキーボードを片づける。
            if (keyboard != null)
            {
                InputSystem.RemoveDevice(keyboard);
            }
        }
    }
}
