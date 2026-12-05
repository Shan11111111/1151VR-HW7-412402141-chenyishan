
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance;

    [Header("遊戲介面")]
    public GameObject startPanel;
    public GameObject gamePanel;
    public GameObject endPanel;

    [Header("遊戲文字")]
    public TMP_Text moneyText;
    public TMP_Text timerText;
    public TMP_Text gameOverText;
    public TMP_Text resultMoneyText;

    [Header("禮物結局")]
    public Image giftImage;
    public TMP_Text giftNameText;
    public TMP_Text giftDescriptionText;

    [Header("四種禮物圖片")]
    public Sprite normalGift;
    public Sprite goodGift;
    public Sprite rareGift;
    public Sprite legendaryGift;

    [Header("禮物動畫")]
    public float giftAnimationTime = 0.8f;

    [Header("遊戲物件")]
    public PlayerController player;
    public CoinFactory coinFactory;

    [Header("遊戲設定")]
    public float gameTime = 60f;

    [Header("結局金額門檻")]
    public int goodScore = 2000;
    public int greatScore = 4000;
    public int excellentScore = 7000;

    [Header("音效播放器")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("音樂")]
    public AudioClip backgroundMusic;

    [Header("音效")]
    public AudioClip startSound;
    public AudioClip goldSound;
    public AudioClip silverSound;
    public AudioClip copperSound;
    public AudioClip endSound;
    public AudioClip buttonSound;

    [Header("四種結局音效")]
    public AudioClip normalGiftSound;
    public AudioClip goodGiftSound;
    public AudioClip rareGiftSound;
    public AudioClip legendaryGiftSound;

    [Header("遊戲狀態")]
    public bool isPlaying = false;
    public bool isGameOver = false;

    private int money = 0;
    private float remainingTime;
    private Coroutine giftAnimation;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        money = 0;
        remainingTime = gameTime;

        isPlaying = false;
        isGameOver = false;

        // 初始介面
        startPanel.SetActive(true);
        gamePanel.SetActive(false);
        endPanel.SetActive(false);

        UpdateUI();

        // 設定背景音樂
        if (bgmSource != null &&
            backgroundMusic != null)
        {
            bgmSource.clip = backgroundMusic;
            bgmSource.loop = true;
            bgmSource.Stop();
        }
    }

    void Update()
    {
        if (!isPlaying)
            return;

        // 倒數計時
        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;

            UpdateUI();
            EndGame();

            return;
        }

        UpdateUI();
    }

    // 開始遊戲
    public void StartGame()
    {
        if (isPlaying)
            return;

        // 重設遊戲資料
        money = 0;
        remainingTime = gameTime;

        isPlaying = true;
        isGameOver = false;

        // 停止上一局的禮物動畫
        if (giftAnimation != null)
        {
            StopCoroutine(giftAnimation);
            giftAnimation = null;
        }

        if (giftImage != null)
        {
            giftImage.transform.localScale = Vector3.one;
        }

        // 切換介面
        startPanel.SetActive(false);
        gamePanel.SetActive(true);
        endPanel.SetActive(false);

        // 重設角色
        if (player != null)
        {
            player.ResetPlayer();
            player.MoveUp();
        }

        // 重設硬幣生成器
        if (coinFactory != null)
        {
            coinFactory.ResetFactory();
        }

        UpdateUI();

        // 播放開始音效
        PlaySound(startSound);

        // 播放背景音樂
        if (bgmSource != null &&
            backgroundMusic != null)
        {
            bgmSource.clip = backgroundMusic;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    // 接收玩家通知，增加金額
    public void AddMoney(int amount)
    {
        if (!isPlaying)
            return;

        money += amount;

        UpdateUI();

        // 根據硬幣種類播放音效
        if (amount == 1000)
        {
            PlaySound(goldSound);
        }
        else if (amount == 100)
        {
            PlaySound(silverSound);
        }
        else if (amount == 10)
        {
            PlaySound(copperSound);
        }
    }

    // 更新遊戲 UI
    void UpdateUI()
    {
        moneyText.text =
            "Money: $" + money.ToString("N0");

        timerText.text =
            "Time: " +
            Mathf.CeilToInt(remainingTime) + " s";

        // 最後10秒顯示紅色
        if (remainingTime <= 10f)
        {
            timerText.color = Color.red;
        }
        else
        {
            timerText.color = Color.white;
        }
    }

    // 遊戲結束
    void EndGame()
    {
        isPlaying = false;
        isGameOver = true;

        // 停止角色移動
        if (player != null)
        {
            player.MoveUp();
        }

        // 清除剩餘硬幣
        if (coinFactory != null)
        {
            coinFactory.ClearCoins();
        }

        // 切換至結算介面
        gamePanel.SetActive(false);
        endPanel.SetActive(true);

        // 顯示最終金額
        resultMoneyText.text =
            "Total Money: $" + money.ToString("N0");

        // 停止背景音樂
        if (bgmSource != null)
        {
            bgmSource.Stop();
        }

        // 判斷解鎖的禮物
        ShowGift();
    }

    // 根據金額顯示不同禮物
    void ShowGift()
    {
        Sprite selectedGift;
        AudioClip selectedSound;

        if (money >= excellentScore)
        {
            // 結局四：傳說禮物
            gameOverText.text = "CHRISTMAS LEGEND";

            gameOverText.color =
                new Color32(255, 215, 0, 255);

            giftNameText.text =
                "Unlocked: Legendary Gift";

            giftDescriptionText.text =
                "You made Christmas truly magical!";

            selectedGift = legendaryGift;
            selectedSound = legendaryGiftSound;
        }
        else if (money >= greatScore)
        {
            // 結局三：稀有禮物
            gameOverText.text = "WINTER MIRACLE";

            gameOverText.color =
                new Color32(112, 201, 255, 255);

            giftNameText.text =
                "Unlocked: Rare Gift";

            giftDescriptionText.text =
                "You made a winter miracle happen!";

            selectedGift = rareGift;
            selectedSound = rareGiftSound;
        }
        else if (money >= goodScore)
        {
            // 結局二：精緻禮物
            gameOverText.text = "CHRISTMAS SURPRISE";

            gameOverText.color =
                new Color32(128, 220, 145, 255);

            giftNameText.text =
                "Unlocked: Special Gift";

            giftDescriptionText.text =
                "You brought joy to the children!";

            selectedGift = goodGift;
            selectedSound = goodGiftSound;
        }
        else
        {
            // 結局一：普通禮物
            gameOverText.text = "CHRISTMAS WISH";

            gameOverText.color = Color.white;

            giftNameText.text =
                "Unlocked: Common Gift";

            giftDescriptionText.text =
                "Every little gift brings joy!";

            selectedGift = normalGift;
            selectedSound = normalGiftSound;
        }

        // 更換禮物圖片
        if (giftImage != null)
        {
            giftImage.sprite = selectedGift;
            giftImage.enabled = selectedGift != null;
            giftImage.preserveAspect = true;

            if (selectedGift != null)
            {
                giftAnimation =
                    StartCoroutine(PlayGiftAnimation());
            }
        }

        // 播放對應的結局音效
        if (selectedSound != null)
        {
            PlaySound(selectedSound);
        }
        else
        {
            PlaySound(endSound);
        }
    }

    // 禮物放大及彈跳動畫
    IEnumerator PlayGiftAnimation()
    {
        float timer = 0f;
        float duration = Mathf.Max(0.01f, giftAnimationTime);

        giftImage.transform.localScale = Vector3.zero;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            float progress =
                Mathf.Clamp01(timer / duration);

            float scale;

            if (progress < 0.7f)
            {
                scale = Mathf.Lerp(
                    0f,
                    1.2f,
                    progress / 0.7f
                );
            }
            else
            {
                scale = Mathf.Lerp(
                    1.2f,
                    1f,
                    (progress - 0.7f) / 0.3f
                );
            }

            giftImage.transform.localScale =
                Vector3.one * scale;

            yield return null;
        }

        giftImage.transform.localScale = Vector3.one;

        giftAnimation = null;
    }

    // 再玩一次
    public void RestartGame()
    {
        PlaySound(buttonSound);

        StartGame();
    }

    // 播放音效
    void PlaySound(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
