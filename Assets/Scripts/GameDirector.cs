
using UnityEngine;
using TMPro;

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

    [Header("遊戲物件")]
    public PlayerController player;
    public CoinFactory coinFactory;

    [Header("遊戲設定")]
    public float gameTime = 60f;

    [Header("結局金額門檻")]
    public int goodScore = 3000;
    public int greatScore = 6000;
    public int excellentScore = 10000;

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

    [Header("遊戲狀態")]
    public bool isPlaying = false;
    public bool isGameOver = false;

    private int money = 0;
    private float remainingTime;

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

        // 初始畫面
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

        // 切換介面
        startPanel.SetActive(false);
        gamePanel.SetActive(true);
        endPanel.SetActive(false);

        // 重設角色及生成器
        if (player != null)
        {
            player.ResetPlayer();
        }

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

    // 接收玩家通知，更新金額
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

    // 更新遊戲畫面
    void UpdateUI()
    {
        moneyText.text =
            "Money: $" + money.ToString("N0");

        timerText.text =
            "Time: " + Mathf.CeilToInt(remainingTime);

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

        // 清除尚未接取的硬幣
        if (coinFactory != null)
        {
            coinFactory.ClearCoins();
        }

        // 切換至結算畫面
        gamePanel.SetActive(false);
        endPanel.SetActive(true);

        // 根據金額判斷結局
        if (money >= excellentScore)
        {
            gameOverText.text = "EXCELLENT!";
            gameOverText.color =
                new Color32(255, 215, 0, 255);
        }
        else if (money >= greatScore)
        {
            gameOverText.text = "GREAT JOB!";
            gameOverText.color =
                new Color32(192, 192, 192, 255);
        }
        else if (money >= goodScore)
        {
            gameOverText.text = "GOOD JOB!";
            gameOverText.color =
                new Color32(205, 127, 50, 255);
        }
        else
        {
            gameOverText.text = "KEEP TRYING!";
            gameOverText.color = Color.white;
        }

        // 顯示最後金額
        resultMoneyText.text =
            "Total Money: $" + money.ToString("N0");

        // 停止背景音樂
        if (bgmSource != null)
        {
            bgmSource.Stop();
        }

        // 播放結束音效
        PlaySound(endSound);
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
