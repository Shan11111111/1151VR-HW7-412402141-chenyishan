
using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    // 三種硬幣 Prefab
    public GameObject goldCoin;
    public GameObject silverCoin;
    public GameObject copperCoin;

    // 生成時間間隔
    public float interval = 0.6f;

    // 生成位置
    public float minX = -7f;
    public float maxX = 7f;
    public float spawnY = 10f;

    // 掉落速度
    public float minSpeed = 3f;
    public float maxSpeed = 5f;

    // 生成權重
    public float goldRate = 10f;
    public float silverRate = 30f;
    public float copperRate = 60f;

    private float timer = 0f;

    void Update()
    {
        // 尚未開始或遊戲結束時停止生成
        if (GameDirector.Instance == null ||
            !GameDirector.Instance.isPlaying)
        {
            return;
        }

        timer += Time.deltaTime;

        if (timer >= interval)
        {
            SpawnCoin();
            timer = 0f;
        }
    }

    void SpawnCoin()
    {
        float totalRate =
            goldRate + silverRate + copperRate;

        if (totalRate <= 0f)
            return;

        float randomRate =
            Random.Range(0f, totalRate);

        GameObject selectedCoin;

        // 隨機選擇硬幣種類
        if (randomRate < goldRate)
        {
            selectedCoin = goldCoin;
        }
        else if (randomRate < goldRate + silverRate)
        {
            selectedCoin = silverCoin;
        }
        else
        {
            selectedCoin = copperCoin;
        }

        if (selectedCoin == null)
            return;

        // 隨機生成位置
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition =
            new Vector3(randomX, spawnY, 0f);

        // 生成硬幣，統一放在 Factory 下方
        GameObject newCoin = Instantiate(
            selectedCoin,
            spawnPosition,
            selectedCoin.transform.rotation,
            transform
        );

        // 隨機設定掉落速度
        CoinDrop coinDrop =
            newCoin.GetComponent<CoinDrop>();

        if (coinDrop != null)
        {
            coinDrop.speed =
                Random.Range(minSpeed, maxSpeed);
        }
    }

    // 清除場景中剩餘的硬幣
    public void ClearCoins()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);

            if (child.GetComponent<CoinDrop>() != null)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
        }

        timer = 0f;
    }

    // 重新初始化生成器
    public void ResetFactory()
    {
        ClearCoins();
        timer = 0f;
    }
}
