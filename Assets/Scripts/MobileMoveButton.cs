using UnityEngine;
using UnityEngine.EventSystems;

public class MobileMoveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public PlayerController player;
    public bool moveLeft = true;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player == null) return;

        if (moveLeft)
        {
            player.MoveLeftDown();
        }
        else
        {
            player.MoveRightDown();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (player == null) return;

        player.MoveUp();
    }
}