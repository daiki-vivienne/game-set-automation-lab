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
    [UnityTest]
    public IEnumerator PressingDMovesPlayerOneTileRight()
    {
        yield return SceneManager.LoadSceneAsync("SampleScene");
        // シーンを開いたあと、Start() がプレイヤーの開始位置を設定する時間を取る。
        yield return null;

        // 入力前の状態を確認し、箱が見つからない場合はその場でテストを失敗させる。
        GameObject player = GameObject.Find("PlayerPreview");
        Assert.That(player, Is.Not.Null);
        Assert.That(player.transform.position.x, Is.EqualTo(2f));
        Assert.That(player.transform.position.y, Is.EqualTo(1f));
        Keyboard keyboard = InputSystem.AddDevice<Keyboard>();
        try
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
            yield return null;
            Assert.That(player.transform.position.x, Is.EqualTo(3f));
            Assert.That(player.transform.position.y, Is.EqualTo(1f));
        }
        finally
        {
            InputSystem.RemoveDevice(keyboard);
        }
    }
}
