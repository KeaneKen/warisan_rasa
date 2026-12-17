using UnityEngine;
using UnityEngine.UI;

public class BottomNavAspectSync : MonoBehaviour
{
    public Image targetImage;
    public RectTransform targetRect;
    public float referenceWidth = 1080f;

    public void SetMenuSprite(Sprite newSprite)
    {
        if (newSprite == null || targetImage == null || targetRect == null) return;
        targetImage.sprite = newSprite;
        targetImage.preserveAspect = true;
        float exactHeight = Mathf.Round(referenceWidth * (newSprite.rect.height / newSprite.rect.width));
        targetRect.sizeDelta = new Vector2(0f, exactHeight);
    }
}