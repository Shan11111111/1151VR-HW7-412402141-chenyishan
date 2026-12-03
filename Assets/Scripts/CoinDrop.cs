
using UnityEngine;

public class CoinDrop : MonoBehaviour
{
    public int money = 10;
    public float speed = 4f;
    public float rotateSpeed = 120f;
    public float destroyY = -2f;

    [Header("接取特效")]
    public GameObject collectEffect;

    [Header("浮動金額文字")]
    public GameObject floatingMoneyPrefab;
    public float floatingHeight = 1f;

    private bool collected = false;

    void Update()
    {
        if (GameDirector.Instance == null ||
            !GameDirector.Instance.isPlaying)
        {
            return;
        }

        // 硬幣往下掉落
        transform.position +=
            Vector3.down * speed * Time.deltaTime;

        // 硬幣旋轉
        transform.Rotate(
            Vector3.up * rotateSpeed * Time.deltaTime,
            Space.World
        );

        // 超出畫面後銷毀
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (GameDirector.Instance == null ||
            !GameDirector.Instance.isPlaying)
        {
            return;
        }

        if (other.CompareTag("Player") && !collected)
        {
            PlayerController player =
                other.GetComponent<PlayerController>();

            if (player != null)
            {
                collected = true;

                // 通知玩家取得金額
                player.CollectCoin(money);

                // 播放粒子特效
                PlayCollectEffect();

                // 顯示浮動金額
                ShowFloatingMoney(player.transform.position);

                Debug.Log(
                    "接到硬幣：" + gameObject.name +
                    "，金額：" + money + " 元"
                );

                Destroy(gameObject);
            }
        }
    }

    // 硬幣接取粒子特效
    void PlayCollectEffect()
    {
        if (collectEffect == null)
            return;

        GameObject effect = Instantiate(
            collectEffect,
            transform.position,
            Quaternion.identity
        );

        ParticleSystem particle =
            effect.GetComponent<ParticleSystem>();

        if (particle != null)
        {
            var main = particle.main;

            main.stopAction = ParticleSystemStopAction.None;

            particle.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            Color effectColor;

            // 根據硬幣金額切換顏色
            if (money == 1000)
            {
                effectColor = new Color32(255, 193, 7, 255);
            }
            else if (money == 100)
            {
                effectColor = new Color32(112, 201, 255, 255);
            }
            else
            {
                effectColor = new Color32(255, 118, 36, 255);
            }

            main.startColor =
                new ParticleSystem.MinMaxGradient(effectColor);

            main.stopAction = ParticleSystemStopAction.Destroy;

            particle.Play();
        }
        else
        {
            Destroy(effect);
        }
    }

    // 顯示浮動金額文字
    void ShowFloatingMoney(Vector3 playerPosition)
    {
        if (floatingMoneyPrefab == null)
            return;

        // 設定文字出現位置
        Vector3 textPosition =
            playerPosition + new Vector3(0f, floatingHeight, -0.8f);

        GameObject floatingText = Instantiate(
            floatingMoneyPrefab,
            textPosition,
            Quaternion.identity
        );

        FloatingMoney floatingMoney =
            floatingText.GetComponent<FloatingMoney>();

        if (floatingMoney != null)
        {
            floatingMoney.SetMoney(money);
        }
        else
        {
            Destroy(floatingText);
        }
    }
}
