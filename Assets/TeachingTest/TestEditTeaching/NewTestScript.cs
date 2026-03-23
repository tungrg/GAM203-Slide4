using System.Collections;
using System.Reflection;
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
    public void AddScoreTest(){
        DetectPlayer detectPlayer = new DetectPlayer();
        int initialScore = DetectPlayer.score;
        detectPlayer.AddScore();
        Assert.AreEqual(initialScore + 1, DetectPlayer.score);
    }
    [Test]
    public void MayTinhCongTest()
    {
        MayTinh mayTinh = new MayTinh();
        int result = mayTinh.Cong(2, 3);
        Assert.AreEqual(5.5, result);
    }
    [Test]
    public void MayTinhTruTest()
    {
        MayTinh mayTinh = new MayTinh();
        int result = mayTinh.Tru(5, 2);
        Assert.AreEqual(3, result);
    }
    [Test]
    public void MayTinhNhanTest()
    {
        MayTinh mayTinh = new MayTinh();
        int result = mayTinh.Nhan(4, 3);
        Assert.AreEqual(12, result);
    }
    [Test]
    public void MayTinhChiaTest()
    {
        MayTinh mayTinh = new MayTinh();
        int result = mayTinh.Chia(10, 2);
        Assert.AreEqual(5, result);
    }
}