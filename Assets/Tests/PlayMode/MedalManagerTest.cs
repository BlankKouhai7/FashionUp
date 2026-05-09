using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

public class MedalManagerTest
{
    private MedalManager medalManager;
    private Image testImage;

    [SetUp]
    public void Setup()
    {
        // Create MedalManager GameObject
        var medalObj = new GameObject("MedalManager");
        medalManager = medalObj.AddComponent<MedalManager>();

        // Create test Image
        var imageObj = new GameObject("TestImage");
        testImage = imageObj.AddComponent<Image>();

        // Create dummy sprite
        var dummyTexture = new Texture2D(32, 32);
        var dummySprite = Sprite.Create(dummyTexture, new Rect(0, 0, 32, 32), Vector2.zero);

        // Assign all medals to dummy
        medalManager.diamondMedalSprite = dummySprite;
        medalManager.goldMedalSprite = dummySprite;
        medalManager.silverMedalSprite = dummySprite;
        medalManager.bronzeMedalSprite = dummySprite;
        medalManager.rustyMedalSprite = dummySprite;
    }

    [Test]
    public void SetMedalImage_NoBestScoreKey_SetsNullSprite()
    {
        PlayerPrefs.DeleteKey("Level1BestScore");

        medalManager.SetMedalByLevel(testImage, "Level1BestScore");

        Assert.IsNull(testImage.sprite);
        Assert.AreEqual(0f, testImage.color.a); // fully transparent
    }

    [Test]
    public void SetMedalImageByTime_NoBestTimeKey_SetsNullSprite()
    {
        PlayerPrefs.DeleteKey("Level1BestTime");

        medalManager.SetMedalByTime(testImage, "Level1BestTime");

        Assert.IsNull(testImage.sprite);
        Assert.AreEqual(0f, testImage.color.a); // fully transparent
    }

    [Test]
    public void SetMedalByLevel_WithValidScore_SetsCorrectMedal()
    {
        PlayerPrefs.SetInt("Level2BestScore", 9);

        medalManager.SetMedalByLevel(testImage, "Level2BestScore");

        Assert.AreEqual(medalManager.goldMedalSprite, testImage.sprite);
        Assert.AreEqual(Color.white, testImage.color);
    }


    [Test]
    public void SetMedalByTime_WithValidTime_SetsCorrectMedal()
    {
        PlayerPrefs.SetFloat("Level2BestTime", 14f);

        medalManager.SetMedalByTime(testImage, "Level2BestTime");

        Assert.AreEqual(medalManager.diamondMedalSprite, testImage.sprite);
        Assert.AreEqual(Color.white, testImage.color);
    }



    [Test]
    public void SetMedalImage_Score10_SetsDiamondMedal()
    {
        medalManager.SetMedalImage(testImage, 10);
        Assert.AreEqual(medalManager.diamondMedalSprite, testImage.sprite);
    }

    [Test]
    public void SetMedalImage_Score9_SetsGoldMedal()
    {
        medalManager.SetMedalImage(testImage, 9);
        Assert.AreEqual(medalManager.goldMedalSprite, testImage.sprite);
    }

    [Test]
    public void SetMedalImage_Score7_SetsSilverMedal()
    {
        medalManager.SetMedalImage(testImage, 7);
        Assert.AreEqual(medalManager.silverMedalSprite, testImage.sprite);
    }

    [Test]
    public void SetMedalImage_Score5_SetsBronzeMedal()
    {
        medalManager.SetMedalImage(testImage, 5);
        Assert.AreEqual(medalManager.bronzeMedalSprite, testImage.sprite);
    }

    [Test]
    public void SetMedalImage_Score3_SetsRustyMedal()
    {
        medalManager.SetMedalImage(testImage, 3);
        Assert.AreEqual(medalManager.rustyMedalSprite, testImage.sprite);
    }

    [Test]
    public void SetMedalImage_NegativeScore_SetsNullSprite()
    {
        medalManager.SetMedalImage(testImage, -1);
        Assert.IsNull(testImage.sprite);
        Assert.AreEqual(0f, testImage.color.a); // hidden
    }

    [Test]
    public void SetMedalImage_ScoreGreaterThan10_SetsNullSprite()
    {
        medalManager.SetMedalImage(testImage, 15);
        Assert.IsNull(testImage.sprite);
        Assert.AreEqual(0f, testImage.color.a); // hidden
    }

    [Test]
    public void SetMedalImageByTime_Time15f_SetsDiamondMedal()
    {
        medalManager.SetMedalImageByTime(testImage, 15f);
        Assert.AreEqual(medalManager.diamondMedalSprite, testImage.sprite);
    }

    [Test]
    public void SetMedalImageByTime_Time20f_SetsGoldMedal()
    {
        medalManager.SetMedalImageByTime(testImage, 20f);
        Assert.AreEqual(medalManager.goldMedalSprite, testImage.sprite);
    }

    [Test]
    public void SetMedalImageByTime_Time25f_SetsSilverMedal()
    {
        medalManager.SetMedalImageByTime(testImage, 25f);
        Assert.AreEqual(medalManager.silverMedalSprite, testImage.sprite);
    }

    [Test]
    public void SetMedalImageByTime_Time30f_SetsBronzeMedal()
    {
        medalManager.SetMedalImageByTime(testImage, 30f);
        Assert.AreEqual(medalManager.bronzeMedalSprite, testImage.sprite);
    }

    [Test]
    public void SetMedalImageByTime_Time31f_SetsRustyMedal()
    {
        medalManager.SetMedalImageByTime(testImage, 31f);
        Assert.AreEqual(medalManager.rustyMedalSprite, testImage.sprite);
    }

    [Test]
    public void SetMedalImageByTime_NegativeTime_SetsNullSprite()
    {
        medalManager.SetMedalImageByTime(testImage, -1f);
        Assert.IsNull(testImage.sprite);
        Assert.AreEqual(0f, testImage.color.a); // hidden
    }

    [Test]
    public void SetMedalByTimeLevel3_WithValidTime_SetsCorrectMedal()
    {
        medalManager.SetMedalImageByTime_Level3(testImage, 79f);
        Assert.AreEqual(medalManager.diamondMedalSprite, testImage.sprite);
    }

    [Test]
    public void SetMedalImage_NullTargetImage_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => medalManager.SetMedalImage(null, 10));
    }
}