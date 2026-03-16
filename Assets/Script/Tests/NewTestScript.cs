using System.Collections;
using System.ComponentModel.DataAnnotations;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class NewTestScript
{
    // A Test behaves as an ordinary method
    [Test]
    public void NewTestScriptSimplePasses()
    {
        // Use the Assert class to test conditions
    }
    [Test]
    public void TestAddScore()
    {
        // Reset static score before test
        DetectPlayer.score = 0;

        // MonoBehaviours must be added via AddComponent, not new
        GameObject go = new GameObject();
        DetectPlayer detectPlayer = go.AddComponent<DetectPlayer>();

        detectPlayer.AddScore();

        // Assert that the score has been incremented to 1
        Assert.AreEqual(1, DetectPlayer.score);

        Object.DestroyImmediate(go);
    }

    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
    [UnityTest]
    public IEnumerator NewTestScriptWithEnumeratorPasses()
    {
        // Use the Assert class to test conditions.
        // Use yield to skip a frame.
        yield return null;
    }
}
