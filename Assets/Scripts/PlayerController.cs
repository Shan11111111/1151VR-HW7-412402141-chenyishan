using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float minX = -7f;
    public float maxX = 7f;

    private Vector3 startPosition;

    // 手機按鈕控制用
    private float mobileInput = 0f;

    void Awake()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        // 尚未開始或遊戲結束時，不允許移動
        if (GameDirector.Instance == null ||
            !GameDirector.Instance.isPlaying)
        {
            return;
        }

        float horizontal = 0f;

        // 先讀取鍵盤輸入
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
            {
                horizontal = -1f;
            }

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
            {
                horizontal = 1f;
            }
        }

        // 如果有手機按鈕輸入，就覆蓋鍵盤輸入
        if (mobileInput != 0f)
        {
            horizontal = mobileInput;
        }

        Vector3 pos = transform.position;
        pos.x += horizontal * moveSpeed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;
    }

    // 接到硬幣後，通知 Director
    public void CollectCoin(int amount)
    {
        if (GameDirector.Instance != null)
        {
            GameDirector.Instance.AddMoney(amount);
        }
    }

    // 重新遊玩時回到起始位置
    public void ResetPlayer()
    {
        transform.position = startPosition;
    }

    // 手機按鈕：按住左邊
    public void MoveLeftDown()
    {
        mobileInput = -1f;
    }

    // 手機按鈕：按住右邊
    public void MoveRightDown()
    {
        mobileInput = 1f;
    }

    // 手機按鈕：放開按鈕
    public void MoveUp()
    {
        mobileInput = 0f;
    }
}