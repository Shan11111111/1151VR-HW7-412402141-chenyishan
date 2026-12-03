
using UnityEngine;
using TMPro;

public class FloatingMoney : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public float lifeTime = 1.2f;

    private TMP_Text moneyText;
    private float timer = 0f;
    private Color textColor;

    void Awake()
    {
        moneyText = GetComponent<TMP_Text>();
    }

    public void SetMoney(int amount)
    {
        moneyText.text = "+" + amount.ToString("N0");

        // 根據金額設定文字顏色
        if (amount == 1000)
        {
            textColor = new Color32(217, 154, 0, 255);
        }
        else if (amount == 100)
        {
            textColor = new Color32(37, 137, 209, 255);
        }
        else
        {
            textColor = new Color32(215, 106, 36, 255);
        }

        moneyText.color = textColor;

        // 讓文字朝向攝影機
        if (Camera.main != null)
        {
            transform.rotation = Camera.main.transform.rotation;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;

        // 文字向上浮動
        transform.position +=
            Vector3.up * moveSpeed * Time.deltaTime;

        // 文字逐漸淡出
        Color color = textColor;

        color.a = Mathf.Clamp01(1f - timer / lifeTime);

        moneyText.color = color;

        // 時間結束後自動銷毀
        if (timer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }
}
