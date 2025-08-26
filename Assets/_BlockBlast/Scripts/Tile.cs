using UnityEngine;

public class Tile : MonoBehaviour
{
    public bool isFilled = false;

    public void Fill()
    {
        isFilled = true;
        // Đổi màu hoặc bật sprite.
    }

    public void Clear()
    {
        isFilled = false;
        // Reset màu hoặc tắt sprite.
    }
}
