using System.Collections;
using System.Diagnostics.Contracts;
using System.Diagnostics.Tracing;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using NUnit.Framework;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine;
using UnityEngine.TestTools;

public class NewTestScript
{


    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
    [UnityTest]
    public IEnumerator LoadSceneTest()
    {
        string sceneName = "SampleScene";
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        yield return new WaitForSeconds(1); // Wait for the scene to load
        Assert.AreEqual(sceneName, UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        // Use the Assert class to test conditions.
        // Use yield to skip a frame.
        yield return null;
    }
    [UnityTest]
    public IEnumerator MovePlayerTest()
    {
        string sceneName = "SampleScene";
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        yield return new WaitForSeconds(1);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Vector3 initialPosition = player.transform.position;
        var keyboard = InputSystem.GetDevice<Keyboard>();
        if (keyboard != null)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.RightArrow));
            InputSystem.Update();
        }

        yield return new WaitForSeconds(0.5f); // Wait for the player to move
        Vector3 newPosition = player.transform.position;
        Assert.AreNotEqual(initialPosition, newPosition);
        yield return null;
    }
}
