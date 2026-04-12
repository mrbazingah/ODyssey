using UnityEngine;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    [SerializeField] Sprite[] sprites;
    [SerializeField] Image image;
    
    public void LoadSprite(int spriteID)
    {
        image.sprite = sprites[spriteID];
    }
}
