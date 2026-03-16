using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
public class NewTestScript
{
    // A Test behaves as an ordinary method
    [Test]
    public void TestAddScore()
    {
        // Create an instance of DetectPlayer
        DetectPlayer detectPlayer = new DetectPlayer();

        detectPlayer.AddScore();


        
        // Assert that the score has been incremented to 1
        Assert.AreEqual(1, DetectPlayer.score);
    }

    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
}
