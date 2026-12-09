using UnityEngine;
using UnityEngine.UI;

public class SpritesFall : MonoBehaviour
{
    [SerializeField] Sprite[] sprites;
    [SerializeField, Min(0)] int count = 10;
    [SerializeField] float speed = 100f;
    [SerializeField] float size = 40f;

    RectTransform area;
    Image[] images;

    void Start()
    {
        area = (RectTransform)transform;
        images = new Image[count];

        if (sprites.Length == 0)
        {
            enabled = false;
            return;
        }

        for (int i = 0; i < count; i++)
        {
            GameObject obj = new GameObject("Falling Sprite", typeof(Image));
            Image image = obj.GetComponent<Image>();
            image.transform.SetParent(area, false);
            image.raycastTarget = false;
            image.preserveAspect = true;
            image.rectTransform.sizeDelta = new Vector2(size, size);

            images[i] = image;
            ResetImage(image, Random.Range(0f, area.rect.height) + size);
        }
    }

    void Update()
    {
        foreach (Image image in images)
        {
            RectTransform rect = image.rectTransform;
            rect.anchoredPosition += Vector2.down * speed * Time.unscaledDeltaTime;

            if (rect.anchoredPosition.y < -area.rect.height - size)
                ResetImage(image, size);
        }
    }

    private void ResetImage(Image image, float y)
    {
        image.sprite = sprites[Random.Range(0, sprites.Length)];

        RectTransform rect = image.rectTransform;
        rect.anchorMin = rect.anchorMax = Vector2.up;
        rect.anchoredPosition = new Vector2(Random.Range(0f, area.rect.width), y);
    }
}
